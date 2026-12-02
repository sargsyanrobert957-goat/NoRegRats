using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Tools > NoRegRats > Set Up Sewer Backdrop: the artist's Level3 backdrop behind the sewers and
    /// the boss arena (`Level/Sewers/Backdrop`, `ParallaxLayers`), covering the paper between the
    /// floor and the rock ceiling. Four layers, back to front: the murky wall, the dark pillars and
    /// drips, the trash heaps, and the bricks and pipes along the top. Each picture in
    /// Assets/Art/Sewers/Background/ is the artist's two options (opt1 and opt2) side by side, so
    /// along the sewers they alternate instead of one repeating; each layer is tiled across the
    /// whole sewers and drifts with the camera at its own speed. Adds it only if it isn't there.
    /// </summary>
    public static class SewerBackdropSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";
        const string Folder = "Assets/Art/Sewers/Background/";
        // The pictures are 2080 pixels tall (shrunk to 800 on import; Unity counts pixels per unit
        // on the original), filling the sewer's height.
        const float Height = 10.4f;
        const float PixelsPerUnit = 2080f / Height;
        // From just under the floor's top (hidden behind the planks) up to the rock ceiling at -10.
        const float Bottom = -20.4f;
        // Placed as they should look with the camera at the sewers' middle, tiled wide enough that
        // no layer runs out anywhere between the shaft and the arena's end.
        const float ReferenceX = 156f;
        const float TiledWidth = 132f;

        static readonly (string name, float parallax, int order)[] Layers =
        {
            ("Wall", 0.6f, 1),
            ("Pillars", 0.45f, 2),
            ("Heaps", 0.3f, 3),
            ("Pipes", 0.2f, 4),
        };

        [MenuItem("Tools/NoRegRats/Set Up Sewer Backdrop")]
        public static void Run()
        {
            var sprites = new Sprite[Layers.Length];
            for (int i = 0; i < Layers.Length; i++)
                sprites[i] = Import(Folder + Layers[i].name + ".png");

            var scene = EditorSceneManager.OpenScene(ScenePath);
            Transform sewers = GameObject.Find("Level").transform.Find("Sewers");
            if (sewers.Find("Backdrop") == null)
            {
                SpriteRenderer background = GameObject.Find("Background").GetComponent<SpriteRenderer>();
                var root = new GameObject("Backdrop").transform;
                root.SetParent(sewers, false);
                var parallax = root.gameObject.AddComponent<ParallaxLayers>();
                var so = new SerializedObject(parallax);
                SerializedProperty list = so.FindProperty("layers");
                list.arraySize = Layers.Length;
                for (int i = 0; i < Layers.Length; i++)
                {
                    var go = new GameObject(Layers[i].name);
                    go.transform.SetParent(root, false);
                    go.transform.position = new Vector3(ReferenceX, Bottom, 0f);
                    var renderer = go.AddComponent<SpriteRenderer>();
                    renderer.sprite = sprites[i];
                    renderer.sharedMaterial = background.sharedMaterial;
                    renderer.sortingLayerID = background.sortingLayerID;
                    // Just in front of the paper, behind everything else (like the station's).
                    renderer.sortingOrder = background.sortingOrder + Layers[i].order;
                    renderer.drawMode = SpriteDrawMode.Tiled;
                    renderer.tileMode = SpriteTileMode.Continuous;
                    renderer.size = new Vector2(TiledWidth, Height);
                    list.GetArrayElementAtIndex(i).FindPropertyRelative("transform").objectReferenceValue = go.transform;
                    list.GetArrayElementAtIndex(i).FindPropertyRelative("parallax").floatValue = Layers[i].parallax;
                }
                so.FindProperty("referenceX").floatValue = ReferenceX;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("SewerBackdropSetup: done.");
        }

        static Sprite Import(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = new Vector2(0.5f, 0f);
            importer.SetTextureSettings(settings);
            TextureImporterPlatformSettings platform = importer.GetDefaultPlatformTextureSettings();
            platform.maxTextureSize = 4096;
            importer.SetPlatformTextureSettings(platform);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
