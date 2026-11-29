using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// The sewers in the artist's Level3 drawings and the subway station's drawn backdrop. Import
    /// settings for `Assets/Art/Sewers/` and `Assets/Art/Subway/Background/`; the sewer prefabs
    /// (`Assets/Prefabs/Level/Sewers/`) if missing; and in Level1, each only if not there yet: the
    /// plank floor and the toxic water under it along the sewers, the drawn floating tiles in place of
    /// the AC units and brick ledges (same tops; the old ones switched off), a crate, a gas can and a
    /// barrel, and the station's backdrop (`ParallaxLayers`: wall, graffiti, train, arches).
    /// </summary>
    public static class ReskinSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";
        const string SewerArt = "Assets/Art/Sewers/";
        const string BackdropArt = "Assets/Art/Subway/Background/";
        const string SewerPrefabs = "Assets/Prefabs/Level/Sewers/";
        const string SpriteLitMaterialGuid = "a97c105638bdf8b4a8650670310a4cd3";

        // Sizes read off the artist's Level3 mockup (the hero 1.8 tall).
        const float SlabWidth = 5.88f;
        const float SewerFloor = -20f;
        // The backdrop: the station's wall from the floor to the ceiling, 8.3 units tall
        // (a little into both, which hide its edges).
        const float BackdropHeight = 8.3f;
        const float BackdropPixelsPerUnit = 795f / BackdropHeight;

        [MenuItem("Tools/NoRegRats/Reskin Sewers And Station")]
        public static void Run()
        {
            Sprite slab = Configure(SewerArt + "Ground.png", 1026f / SlabWidth, new Vector2(0.5f, 0.65f), false);
            Sprite water = AssetDatabase.LoadAssetAtPath<Sprite>(SewerArt + "ToxicWater.png");
            Sprite[] tiles =
            {
                ByWidth(SewerArt + "Tile1.png", 0.9f, new Vector2(0.5f, 0.625f)),
                ByWidth(SewerArt + "Tile2.png", 1.55f, new Vector2(0.5f, 0.625f)),
                ByWidth(SewerArt + "Tile3.png", 2.2f, new Vector2(0.5f, 0.625f)),
            };
            Sprite crate = Configure(SewerArt + "Crate.png", 400f / 1.3f, new Vector2(0.5f, 0f), false);
            Sprite barrel = Configure(SewerArt + "Barrel.png", 400f / 1.4f, new Vector2(0.5f, 0f), false);
            Sprite gasCan = Configure(SewerArt + "GasCan.png", 400f / 0.92f, new Vector2(0.5f, 0f), false);
            Sprite paper = Configure(BackdropArt + "Paper.png", BackdropPixelsPerUnit, new Vector2(0.5f, 0f), true);
            Sprite arches = Configure(BackdropArt + "Arches.png", BackdropPixelsPerUnit, new Vector2(0.5f, 0f), true);
            Sprite train = Configure(BackdropArt + "Train.png", BackdropPixelsPerUnit, new Vector2(0.5f, 0f), false);
            Sprite graffiti = Configure(BackdropArt + "Graffiti.png", BackdropPixelsPerUnit, new Vector2(0.5f, 0.5f), false);

            EnsureFolder(SewerPrefabs.TrimEnd('/'));
            Prefab("SewerFloor", slab, 2, null);
            string[] tileNames = { "SewerTile_Single", "SewerTile_Double", "SewerTile_Triple" };
            for (int i = 0; i < tiles.Length; i++)
            {
                Vector2 size = tiles[i].bounds.size;
                // Stood on at the pivot (the middle of the planks' top), a thin slab of collider below it.
                Prefab(tileNames[i], tiles[i], 2, new Rect(-size.x * 0.44f, -0.3f, size.x * 0.88f, 0.3f));
            }
            Prefab("Crate", crate, 3, Solid(crate, 0.9f));
            Prefab("GasCan", gasCan, 3, Solid(gasCan, 0.8f));
            Prefab("Barrel", barrel, 1, null);

            var scene = EditorSceneManager.OpenScene(ScenePath);
            Transform level = GameObject.Find("Level").transform;
            SewerFloorAndWater(level.Find("Sewers"), water);
            SewerTiles(level.Find("Sewers"));
            SewerProps(level.Find("Sewers"));
            StationBackdrop(level.Find("Subway Station"), paper, graffiti, train, arches);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("ReskinSetup: done.");
        }

        // --- Level1 ---

        static void SewerFloorAndWater(Transform sewers, Sprite water)
        {
            if (sewers.Find("Planks") != null)
                return;
            var planks = Group(sewers, "Planks");
            // The two stretches of floor either side of the skateboard gap, slabs ending exactly at their ends.
            Lay(planks, "SewerFloor", 115.5f, 124f, SlabWidth, SewerFloor);
            Lay(planks, "SewerFloor", 131f, 190f, SlabWidth, SewerFloor);

            var under = Group(sewers, "Toxic Water Under Floor");
            float waterWidth = water.bounds.size.x;
            foreach ((float left, float right) in new[] { (110f, 124f), (131f, 192f) })
            {
                int n = Mathf.Max(1, Mathf.CeilToInt((right - left) / (waterWidth * 0.95f)));
                float step = n > 1 ? (right - left - waterWidth) / (n - 1) : 0f;
                for (int i = 0; i < n; i++)
                {
                    var go = new GameObject("Toxic Water");
                    go.transform.SetParent(under, false);
                    go.transform.position = new Vector3(left + waterWidth * 0.5f + i * step, SewerFloor - 0.85f, 0f);
                    Renderer(go, water, 1);
                }
            }
        }

        // The drawn floating tiles in place of the AC units and brick ledges: same tops, the left
        // edges kept where the jumps need them.
        static void SewerTiles(Transform sewers)
        {
            if (sewers.Find("SewerTile_Double") != null)
                return;
            Swap(sewers, "ACUnit", 150f, "SewerTile_Double", 150f);
            Swap(sewers, "ACUnit", 154f, "SewerTile_Double", 154f);
            Swap(sewers, "BrickLedge", 137.5f, "SewerTile_Triple", 137.5f);
            Swap(sewers, "BrickLedge", 160f, "SewerTile_Triple", 158.25f + 1.1f);
            // The machete rat standing on that ledge stays on it.
            foreach (Transform child in sewers)
                if (child.name == "Rat_Jacket" && Mathf.Abs(child.position.x - 160f) < 1f)
                    child.position = new Vector3(159.4f, child.position.y, child.position.z);
        }

        static void SewerProps(Transform sewers)
        {
            if (sewers.Find("Crate") != null)
                return;
            Instance("Crate", sewers, new Vector2(157f, SewerFloor));
            Instance("GasCan", sewers, new Vector2(155.8f, SewerFloor));
            // Beside the turtle at the bottom of the shaft; decoration, not in the way.
            Instance("Barrel", sewers, new Vector2(117.9f, SewerFloor));
        }

        static void StationBackdrop(Transform station, Sprite paper, Sprite graffiti, Sprite train, Sprite arches)
        {
            if (station.Find("Backdrop") != null)
                return;
            SpriteRenderer background = GameObject.Find("Background").GetComponent<SpriteRenderer>();
            var root = new GameObject("Backdrop").transform;
            root.SetParent(station, false);
            // Each placed as it should look with the camera at x 92, the station's middle.
            Transform wall = Layer(root, "Wall", paper, new Vector2(92f, -8.4f), new Vector2(66f, BackdropHeight), background, 1);
            Transform tag = Layer(root, "Graffiti", graffiti, new Vector2(100f, -4.4f), Vector2.zero, background, 2);
            Transform carriage = Layer(root, "Train", train, new Vector2(84f, -8.15f), Vector2.zero, background, 3);
            Transform columns = Layer(root, "Arches", arches, new Vector2(92f, -8.4f), new Vector2(66f, BackdropHeight), background, 4);
            var parallax = root.gameObject.AddComponent<ParallaxLayers>();
            var so = new SerializedObject(parallax);
            SerializedProperty list = so.FindProperty("layers");
            (Transform t, float f)[] layers = { (wall, 0.55f), (tag, 0.55f), (carriage, 0.45f), (columns, 0.3f) };
            list.arraySize = layers.Length;
            for (int i = 0; i < layers.Length; i++)
            {
                list.GetArrayElementAtIndex(i).FindPropertyRelative("transform").objectReferenceValue = layers[i].t;
                list.GetArrayElementAtIndex(i).FindPropertyRelative("parallax").floatValue = layers[i].f;
            }
            so.FindProperty("referenceX").floatValue = 92f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // A backdrop drawing just in front of the paper background, lit like it; tiled sideways when given a size.
        static Transform Layer(Transform parent, string name, Sprite sprite, Vector2 at, Vector2 tiledSize, SpriteRenderer background, int orderAbovePaper)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = at;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = background.sharedMaterial;
            renderer.sortingLayerID = background.sortingLayerID;
            renderer.sortingOrder = background.sortingOrder + orderAbovePaper;
            if (tiledSize != Vector2.zero)
            {
                renderer.drawMode = SpriteDrawMode.Tiled;
                renderer.tileMode = SpriteTileMode.Continuous;
                renderer.size = tiledSize;
            }
            return go.transform;
        }

        // Prefab instances `width` wide covering left..right, the last ending exactly at right.
        static void Lay(Transform parent, string prefab, float left, float right, float width, float y)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt((right - left) / (width * 0.95f)));
            float step = n > 1 ? (right - left - width) / (n - 1) : 0f;
            for (int i = 0; i < n; i++)
                Instance(prefab, parent, new Vector2(left + width * 0.5f + i * step, y));
        }

        // The child called `oldName` nearest x switched off, the new prefab at its top, centred at newX.
        static void Swap(Transform parent, string oldName, float nearX, string prefab, float newX)
        {
            Transform best = null;
            foreach (Transform child in parent)
                if (child.name == oldName && child.gameObject.activeSelf && (best == null || Mathf.Abs(child.position.x - nearX) < Mathf.Abs(best.position.x - nearX)))
                    best = child;
            if (best == null || Mathf.Abs(best.position.x - nearX) > 2f)
            {
                Debug.LogWarning($"ReskinSetup: no {oldName} near x {nearX}.");
                return;
            }
            float top = best.GetComponent<Collider2D>().bounds.max.y;
            best.gameObject.SetActive(false);
            Instance(prefab, parent, new Vector2(newX, top));
        }

        // --- Prefabs ---

        static Rect? Solid(Sprite sprite, float widthShare)
        {
            Vector2 size = sprite.bounds.size;
            return new Rect(-size.x * widthShare * 0.5f, 0f, size.x * widthShare, size.y * 0.95f);
        }

        static void Prefab(string name, Sprite sprite, int order, Rect? collider)
        {
            string path = SewerPrefabs + name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
                return;
            var go = new GameObject(name);
            Renderer(go, sprite, order);
            if (collider is Rect box)
            {
                var c = go.AddComponent<BoxCollider2D>();
                c.size = box.size;
                c.offset = box.center;
            }
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
        }

        static Transform Instance(string prefab, Transform parent, Vector2 at)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(SewerPrefabs + prefab + ".prefab");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            go.transform.position = at;
            return go.transform;
        }

        static Transform Group(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        // --- Art ---

        static Sprite ByWidth(string path, float width, Vector2 pivot)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.GetSourceTextureWidthAndHeight(out int pixels, out int _);
            return Configure(path, pixels / width, pivot, false);
        }

        static Sprite Configure(string path, float pixelsPerUnit, Vector2 pivot, bool tiled)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            int maxSize = tiled ? 2048 : 1024;
            SpriteMeshType mesh = tiled ? SpriteMeshType.FullRect : SpriteMeshType.Tight;
            bool ready = importer.textureType == TextureImporterType.Sprite
                && Mathf.Abs(importer.spritePixelsPerUnit - pixelsPerUnit) < 0.01f
                && importer.maxTextureSize == maxSize
                && settings.spriteAlignment == (int)SpriteAlignment.Custom
                && settings.spritePivot == pivot
                && settings.spriteMeshType == mesh;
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
                settings.spriteMeshType = mesh;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static SpriteRenderer Renderer(GameObject go, Sprite sprite, int order)
        {
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            var material = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(SpriteLitMaterialGuid));
            if (material != null)
                renderer.sharedMaterial = material;
            return renderer;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;
            int slash = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }
    }
}
