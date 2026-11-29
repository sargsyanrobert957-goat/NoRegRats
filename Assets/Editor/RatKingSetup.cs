using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// The Rat King's drawn attacks: import settings for his frames (`Assets/Art/Rats/RatKing/`, cut
    /// from the artist's animations so his feet line up at 3 units tall), the drawn bin and the stomp's
    /// dust cloud; the StompWave, StompDust, VomitBlob and VomitPuddle prefabs if missing; the King
    /// prefab given his frames, attacks, 24 HP and the finishing-hit prompt's pieces; the Trash prefab
    /// given the drawn bin; and the Blocked and Roar sounds in Level1 and MovementTest. Safe to run
    /// again: what is already set up is left alone.
    /// </summary>
    public static class RatKingSetup
    {
        const string FramesFolder = "Assets/Art/Rats/RatKing/";
        const string DustFolder = "Assets/Art/Effects/";
        const string CombatFolder = "Assets/Prefabs/Combat/";
        const string KingPrefabPath = "Assets/Prefabs/Enemies/RatKing.prefab";
        const string TrashPrefabPath = CombatFolder + "Trash.prefab";
        const string PuffPath = "Assets/Art/Placeholder/Puff.png";
        const string KeyBoxPath = "Assets/Art/UI/Menus/Controls/Key.png";
        const string SpriteLitMaterialGuid = "a97c105638bdf8b4a8650670310a4cd3";

        // The frames were scaled so the standing drawing is 900 px tall: 300 px per unit = 3 units.
        const float FramePixelsPerUnit = 300f;
        // His feet in each animation's frames (from the standing drawing that starts each one).
        static readonly (string prefix, Vector2 pivot)[] FrameSets =
        {
            ("Stomp_", new Vector2(0.5332f, 0.0246f)),
            ("Bin_", new Vector2(0.5409f, 0f)),
            ("ThrowUp_", new Vector2(0.5f, 0f)),
        };
        const int HealthTotal = 24;
        static readonly Color VomitColor = new Color(0.55f, 0.7f, 0.18f, 0.95f);
        static readonly Color DustColor = new Color(0.55f, 0.5f, 0.4f, 0.9f);

        [MenuItem("Tools/NoRegRats/Set Up Rat King Attacks")]
        public static void Run()
        {
            foreach ((string prefix, Vector2 pivot) in FrameSets)
                foreach (string path in Pngs(FramesFolder, prefix))
                    Configure(path, FramePixelsPerUnit, pivot, 1024);
            Sprite bin = Configure(FramesFolder + "TrashBin.png", 320f / 0.7f, new Vector2(0.5f, 0.5f), 512);
            Sprite[] dust = Pngs(DustFolder, "StompDust_").Select(p => Configure(p, 512f / 1.8f, new Vector2(0.5f, 0f), 512)).ToArray();
            Sprite puff = AssetDatabase.LoadAssetAtPath<Sprite>(PuffPath);

            SpriteFlipbook dustCloud = DustPrefab(dust);
            StompWave wave = WavePrefab(dust);
            VomitPuddle puddle = PuddlePrefab(puff);
            VomitBlob blob = BlobPrefab(puff, puddle);
            DrawnBin(bin);
            SetUpKing(dustCloud, wave, blob);

            foreach (string scenePath in new[] { "Assets/Scenes/Level1.unity", "Assets/Scenes/MovementTest.unity" })
            {
                var scene = EditorSceneManager.OpenScene(scenePath);
                bool changed = AddSound(Sfx.Sound.Blocked, "Assets/Audio/SFX/Land.ogg", 0.9f, 0.6f);
                changed |= AddSound(Sfx.Sound.Roar, "Assets/Audio/SFX/KingDefeated.ogg", 1f, 0.55f);
                changed |= LowerArenaCamera();
                if (changed)
                {
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                }
            }
            AssetDatabase.SaveAssets();
            Debug.Log("RatKingSetup: done.");
        }

        static string[] Pngs(string folder, string prefix) =>
            AssetDatabase.FindAssets("t:Texture2D", new[] { folder.TrimEnd('/') })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => System.IO.Path.GetFileName(p).StartsWith(prefix) && p.EndsWith(".png"))
                .OrderBy(p => p, System.StringComparer.Ordinal)
                .ToArray();

        static Sprite[] Frames(string prefix) =>
            Pngs(FramesFolder, prefix).Select(AssetDatabase.LoadAssetAtPath<Sprite>).ToArray();

        // Sprite import settings, reimported only when one is off.
        static Sprite Configure(string path, float pixelsPerUnit, Vector2 pivot, int maxSize)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            bool ready = importer.textureType == TextureImporterType.Sprite
                && importer.spriteImportMode == SpriteImportMode.Single
                && Mathf.Approximately(importer.spritePixelsPerUnit, pixelsPerUnit)
                && importer.maxTextureSize == maxSize
                && !importer.mipmapEnabled
                && settings.spriteAlignment == (int)SpriteAlignment.Custom
                && settings.spritePivot == pivot;
            if (!ready)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = pixelsPerUnit;
                importer.maxTextureSize = maxSize;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = pivot;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // --- Prefabs ---

        // The cloud where his foot lands: the artist's 6 frames, once.
        static SpriteFlipbook DustPrefab(Sprite[] frames)
        {
            string path = CombatFolder + "StompDust.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<SpriteFlipbook>(path);
            if (existing != null)
                return existing;
            var go = new GameObject("StompDust");
            Renderer(go, frames[0], 14, Color.white);
            var book = go.AddComponent<SpriteFlipbook>();
            Set(book, "frames", frames);
            Set(book, "frameTime", 0.07f);
            return Save(go, path).GetComponent<SpriteFlipbook>();
        }

        // The shockwave: a low, squashed dust cloud (the middle frames, looped) running along the floor.
        static StompWave WavePrefab(Sprite[] dust)
        {
            string path = CombatFolder + "StompWave.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<StompWave>(path);
            if (existing != null)
                return existing;
            var go = new GameObject("StompWave");
            var art = new GameObject("Cloud");
            art.transform.SetParent(go.transform, false);
            art.transform.localScale = new Vector3(0.75f, 0.42f, 1f);
            Renderer(art, dust[2], 14, Color.white);
            var book = art.AddComponent<SpriteFlipbook>();
            Set(book, "frames", new[] { dust[1], dust[2], dust[3] });
            Set(book, "frameTime", 0.06f);
            Set(book, "loop", true);
            go.AddComponent<StompWave>();
            return Save(go, path).GetComponent<StompWave>();
        }

        // A green splat lying flat on the floor (the puff drawing, squashed and tinted).
        static VomitPuddle PuddlePrefab(Sprite puff)
        {
            string path = CombatFolder + "VomitPuddle.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<VomitPuddle>(path);
            if (existing != null)
                return existing;
            var go = new GameObject("VomitPuddle");
            go.transform.localScale = new Vector3(1.7f, 0.32f, 1f);
            // Centred on the floor line, drawn over the floor's edge.
            Renderer(go, puff, 13, VomitColor);
            go.AddComponent<VomitPuddle>();
            return Save(go, path).GetComponent<VomitPuddle>();
        }

        static VomitBlob BlobPrefab(Sprite puff, VomitPuddle puddle)
        {
            string path = CombatFolder + "VomitBlob.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<VomitBlob>(path);
            if (existing != null)
                return existing;
            var go = new GameObject("VomitBlob");
            go.transform.localScale = Vector3.one * 0.55f;
            Renderer(go, puff, 15, VomitColor);
            var blob = go.AddComponent<VomitBlob>();
            Set(blob, "puddlePrefab", puddle);
            return Save(go, path).GetComponent<VomitBlob>();
        }

        // The Rat King's trash is the artist's bin now.
        static void DrawnBin(Sprite bin)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(TrashPrefabPath);
            var renderer = root.GetComponent<SpriteRenderer>();
            if (renderer.sprite != bin)
            {
                renderer.sprite = bin;
                if (root.TryGetComponent(out CircleCollider2D circle))
                    circle.radius = 0.3f;
                PrefabUtility.SaveAsPrefabAsset(root, TrashPrefabPath);
            }
            PrefabUtility.UnloadPrefabContents(root);
        }

        static void SetUpKing(SpriteFlipbook dust, StompWave wave, VomitBlob blob)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(KingPrefabPath);
            var king = root.GetComponent<RatKing>();
            var so = new SerializedObject(king);
            if (so.FindProperty("standingFrame").objectReferenceValue == null)
            {
                Sprite[] stomp = Frames("Stomp_");
                Set(king, "standingFrame", stomp[0]);
                Set(king, "binFrames", Frames("Bin_"));
                Set(king, "stompFrames", stomp);
                Set(king, "vomitFrames", Frames("ThrowUp_"));
                Set(king, "wavePrefab", wave);
                Set(king, "stompDustPrefab", dust);
                Set(king, "blobPrefab", blob);
                Set(king, "keyBox", AssetDatabase.LoadAssetAtPath<Sprite>(KeyBoxPath));
                Set(king, "alphabet", AlphabetSetup.Get());
                root.transform.Find("Visual").GetComponent<SpriteRenderer>().sprite = stomp[0];
                Set(root.GetComponent<Health>(), "maxHealth", HealthTotal);
                PrefabUtility.SaveAsPrefabAsset(root, KingPrefabPath);
            }
            PrefabUtility.UnloadPrefabContents(root);
        }

        // --- Scenes ---

        static bool AddSound(Sfx.Sound sound, string clipPath, float volume, float pitch)
        {
            var sfx = Object.FindAnyObjectByType<Sfx>();
            if (sfx == null)
                return false;
            var so = new SerializedObject(sfx);
            SerializedProperty sounds = so.FindProperty("sounds");
            for (int i = 0; i < sounds.arraySize; i++)
                if (sounds.GetArrayElementAtIndex(i).FindPropertyRelative("sound").intValue == (int)sound)
                    return false;
            sounds.arraySize++;
            SerializedProperty entry = sounds.GetArrayElementAtIndex(sounds.arraySize - 1);
            entry.FindPropertyRelative("sound").intValue = (int)sound;
            SerializedProperty clips = entry.FindPropertyRelative("clips");
            clips.arraySize = 1;
            clips.GetArrayElementAtIndex(0).objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);
            entry.FindPropertyRelative("volume").floatValue = volume;
            entry.FindPropertyRelative("pitch").floatValue = pitch;
            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        // The arena's camera spot, lower: with the floor at the very bottom of the view, the boss bar
        // covered the stomp's dust and the vomit puddles. Now the floor sits above the bar.
        const float ArenaCameraY = -15.8f;

        static bool LowerArenaCamera()
        {
            var arena = Object.FindAnyObjectByType<BossArena>();
            if (arena == null)
                return false;
            var spot = (Transform)new SerializedObject(arena).FindProperty("cameraSpot").objectReferenceValue;
            if (spot == null || spot.position.y <= ArenaCameraY + 0.01f)
                return false;
            spot.position = new Vector3(spot.position.x, ArenaCameraY, spot.position.z);
            return true;
        }

        // --- Helpers ---

        static SpriteRenderer Renderer(GameObject go, Sprite sprite, int order, Color color)
        {
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            renderer.color = color;
            var material = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(SpriteLitMaterialGuid));
            if (material != null)
                renderer.sharedMaterial = material;
            return renderer;
        }

        static GameObject Save(GameObject go, string path)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        static void Set(Object target, string field, object value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            switch (value)
            {
                case int i: property.intValue = i; break;
                case float f: property.floatValue = f; break;
                case bool b: property.boolValue = b; break;
                case Object[] list:
                    property.arraySize = list.Length;
                    for (int n = 0; n < list.Length; n++)
                        property.GetArrayElementAtIndex(n).objectReferenceValue = list[n];
                    break;
                case Object o: property.objectReferenceValue = o; break;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
