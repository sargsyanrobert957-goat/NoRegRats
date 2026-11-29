using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// The items: import settings for their drawings (`Assets/Art/Items/`), the Knuckles, Skateboard
    /// and Cheese prefabs (and a sparkle on the Heart) if missing; the Player prefab's CheeseEater and
    /// the skateboard under its feet; and in Level1: the knuckles pit in the station, the skateboard
    /// gap over toxic water in the sewers, five pieces of cheese, and the cheese count on the HUD.
    /// Each part is only done if it isn't there yet.
    /// </summary>
    public static class ItemSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";
        const string ItemArt = "Assets/Art/Items/";
        const string ItemPrefabs = "Assets/Prefabs/Items/";
        const string BlockPrefab = "Assets/Prefabs/Level/Block.prefab";
        const string TilePrefab = "Assets/Prefabs/Level/Subway/PlatformTile_Single.prefab";
        const string PlatformPrefab = "Assets/Prefabs/Level/Subway/Platform.prefab";
        const string SpriteLitMaterialGuid = "a97c105638bdf8b4a8650670310a4cd3";
        static readonly Color Ink = new Color(0.1f, 0.1f, 0.1f);

        // The station's knuckles pit: the floor is cut from PitLeft to PitRight, PitDepth deep; a
        // step at its left end climbs back out; three tiles cross it, the knuckles on the last.
        const float PitLeft = 98.3f, PitRight = 109.85f, StationFloor = -8f, PitDepth = 4f;
        static readonly Vector2[] PitTiles = { new Vector2(100.9f, -6.8f), new Vector2(104.0f, -5.2f), new Vector2(107.6f, -6.2f) };

        // The sewers' skateboard gap, over toxic water.
        const float GapLeft = 124f, GapRight = 131f, SewerFloor = -20f;

        static readonly (string id, Vector2 position)[] Cheeses =
        {
            ("cheese_street_1", new Vector2(8.5f, 0.6f)),
            ("cheese_street_2", new Vector2(27.5f, 5.6f)),
            ("cheese_station_1", new Vector2(79.2f, -7.4f)),
            ("cheese_station_2", new Vector2(90.6f, -2.4f)),
            ("cheese_sewers", new Vector2(154f, -15.6f)),
        };

        [MenuItem("Tools/NoRegRats/Set Up Items")]
        public static void Run()
        {
            Sprite knuckles = Configure(ItemArt + "BrassKnuckles.png", 0.7f, new Vector2(0.5f, 0.5f));
            Sprite skateboard = Configure(ItemArt + "Skateboard.png", 0.8f, new Vector2(0.5f, 0.5f));
            Sprite cheese = Configure(ItemArt + "Cheese.png", 0.7f, new Vector2(0.5f, 0.5f));
            Sprite board = Configure(ItemArt + "SkateboardSide.png", 0.42f, new Vector2(0.5f, 0.85f));
            Sprite[] sparkles = { Configure(ItemArt + "Sparkle1.png", 1.5f, new Vector2(0.5f, 0.5f)), Configure(ItemArt + "Sparkle2.png", 1.5f, new Vector2(0.5f, 0.5f)) };
            Configure(ItemArt + "Heart.png", 0.81f, new Vector2(0.5f, 0.5f));
            Sprite toxic = ConfigureWide("Assets/Art/Sewers/ToxicWater.png", GapRight - GapLeft, new Vector2(0.5f, 1f));

            ItemPrefab("Knuckles", ItemPickup.Kind.Knuckles, "knuckles", knuckles, sparkles);
            ItemPrefab("Skateboard", ItemPickup.Kind.Skateboard, "skateboard", skateboard, sparkles);
            ItemPrefab("Cheese", ItemPickup.Kind.Cheese, "cheese", cheese, sparkles);
            HeartSparkle(sparkles);
            SetUpPlayer(board);

            var scene = EditorSceneManager.OpenScene(ScenePath);
            // Loaded again after opening the scene: references from before it don't survive it.
            var knucklesItem = AssetDatabase.LoadAssetAtPath<ItemPickup>(ItemPrefabs + "Knuckles.prefab");
            var skateboardItem = AssetDatabase.LoadAssetAtPath<ItemPickup>(ItemPrefabs + "Skateboard.prefab");
            var cheeseItem = AssetDatabase.LoadAssetAtPath<ItemPickup>(ItemPrefabs + "Cheese.prefab");
            Transform level = GameObject.Find("Level").transform;
            KnucklesPit(level.Find("Subway Station"), knucklesItem);
            SkateboardGap(level.Find("Sewers"), skateboardItem, toxic);
            PlaceCheese(level, cheeseItem);
            CheeseCount(GameObject.Find("HUD").transform, cheese);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("ItemSetup: done.");
        }

        // --- Art ---

        // A sprite `height` world units tall, reimported only when a setting is off.
        static Sprite Configure(string path, float height, Vector2 pivot)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.GetSourceTextureWidthAndHeight(out int _, out int pixels);
            return Apply(importer, path, pixels / height, pivot);
        }

        static Sprite ConfigureWide(string path, float width, Vector2 pivot)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.GetSourceTextureWidthAndHeight(out int pixels, out int _);
            return Apply(importer, path, pixels / width, pivot);
        }

        static Sprite Apply(TextureImporter importer, string path, float pixelsPerUnit, Vector2 pivot)
        {
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            bool ready = importer.textureType == TextureImporterType.Sprite
                && Mathf.Abs(importer.spritePixelsPerUnit - pixelsPerUnit) < 0.01f
                && importer.maxTextureSize == 512
                && settings.spriteAlignment == (int)SpriteAlignment.Custom
                && settings.spritePivot == pivot;
            if (!ready)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = pixelsPerUnit;
                importer.maxTextureSize = 512;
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

        // A pickup: trigger, the drawing bobbing in front of the sparkle.
        static ItemPickup ItemPrefab(string name, ItemPickup.Kind kind, string id, Sprite art, Sprite[] sparkles)
        {
            string path = ItemPrefabs + name + ".prefab";
            var existing = AssetDatabase.LoadAssetAtPath<ItemPickup>(path);
            if (existing != null)
                return existing;
            var root = new GameObject(name);
            var trigger = root.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = 0.5f;
            AddSparkle(root.transform, sparkles);
            var drawing = new GameObject("Art");
            drawing.transform.SetParent(root.transform, false);
            Renderer(drawing, art, 6);
            var pickup = root.AddComponent<ItemPickup>();
            Set(pickup, "kind", (int)kind);
            Set(pickup, "id", id);
            Set(pickup, "art", drawing.transform);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab.GetComponent<ItemPickup>();
        }

        static void AddSparkle(Transform parent, Sprite[] sparkles)
        {
            var go = new GameObject("Sparkle");
            go.transform.SetParent(parent, false);
            SpriteRenderer renderer = Renderer(go, sparkles[0], 5);
            renderer.color = new Color(1f, 1f, 1f, 0.75f);
            Set(go.AddComponent<Sparkle>(), "frames", sparkles);
        }

        // The Heart the Rat King drops gets the sparkle too.
        static void HeartSparkle(Sprite[] sparkles)
        {
            string path = ItemPrefabs + "Heart.prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            if (root.transform.Find("Sparkle") == null)
            {
                AddSparkle(root.transform, sparkles);
                root.transform.Find("Sparkle").SetAsFirstSibling();
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            PrefabUtility.UnloadPrefabContents(root);
        }

        // The hero eats cheese, and rides a skateboard (shown under the feet while dashing).
        static void SetUpPlayer(Sprite board)
        {
            const string path = "Assets/Prefabs/Player.prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            bool changed = false;
            if (!root.TryGetComponent(out CheeseEater _))
            {
                root.AddComponent<CheeseEater>();
                changed = true;
            }
            Transform visual = root.transform.Find("Visual");
            if (visual.Find("Skateboard") == null)
            {
                var go = new GameObject("Skateboard");
                go.transform.SetParent(visual, false);
                // The drawing leans; tilted back so the deck is level under the feet.
                go.transform.localRotation = Quaternion.Euler(0f, 0f, -16f);
                SpriteRenderer heroRenderer = visual.GetComponent<SpriteRenderer>();
                SpriteRenderer renderer = Renderer(go, board, heroRenderer.sortingOrder + 1);
                renderer.sortingLayerID = heroRenderer.sortingLayerID;
                renderer.enabled = false;
                Set(visual.GetComponent<HeroAnimator>(), "skateboard", renderer);
                changed = true;
            }
            if (changed)
                PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        // --- Level1 ---

        static void KnucklesPit(Transform station, ItemPickup knucklesItem)
        {
            if (station.Find("Pit Bottom") != null)
                return;
            // The floor, cut round the pit.
            Transform floor = station.Find("Floor");
            float floorBottom = floor.position.y - floor.localScale.y * 0.5f;
            float floorLeft = floor.position.x - floor.localScale.x * 0.5f;
            float floorRight = floor.position.x + floor.localScale.x * 0.5f;
            Fit(floor, floorLeft, PitLeft, floorBottom, StationFloor);
            Fit(Instance(BlockPrefab, station, "Floor Right of Pit", floor), PitRight, floorRight, floorBottom, StationFloor);
            Fit(Instance(BlockPrefab, station, "Pit Bottom", floor), PitLeft, PitRight, floorBottom, StationFloor - PitDepth);
            // The way back out at the start: a step half way up.
            Fit(Instance(BlockPrefab, station, "Pit Step", floor), PitLeft, PitLeft + 1.5f, StationFloor - PitDepth, StationFloor - 2.2f);

            // The floor drawings over the pit go; one is put back right of it.
            foreach (Transform child in station)
                if (child.name == "Platform" && child.position.x > PitLeft && child.position.x < PitRight + 1f)
                    child.gameObject.SetActive(false);
            var platform = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PlatformPrefab), station);
            platform.name = "Platform";
            platform.transform.position = new Vector3(PitRight + 3.15f, StationFloor, 0f);

            // The two floating tiles there become the crossing, with one more in between.
            Move(station, "PlatformTile_Single", 101f, PitTiles[0]);
            Transform extra = Instance(TilePrefab, station, "PlatformTile_Single", null);
            extra.position = PitTiles[1];
            Move(station, "PlatformTile_Triple", 106.5f, PitTiles[2]);
            // The rats that stood there move to the pit's edges.
            Move(station, "Rat_RedCap", 100f, new Vector2(93f, -7.98f));
            Move(station, "Rat_Jacket", 109f, new Vector2(110.8f, -7.98f));

            Place(knucklesItem, station, "Knuckles", PitTiles[2] + new Vector2(0f, 0.55f));
        }

        static void SkateboardGap(Transform sewers, ItemPickup skateboardItem, Sprite toxic)
        {
            Transform existing = sewers.Find("Toxic Pit");
            if (existing != null)
            {
                // Built before the return spots were at standing height: put them there.
                existing.Find("Left Edge").position = new Vector2(GapLeft - 0.8f, SewerFloor + 0.95f);
                existing.Find("Right Edge").position = new Vector2(GapRight + 0.8f, SewerFloor + 0.95f);
                return;
            }
            Transform floor = sewers.Find("Floor");
            float floorBottom = floor.position.y - floor.localScale.y * 0.5f;
            float floorLeft = floor.position.x - floor.localScale.x * 0.5f;
            float floorRight = floor.position.x + floor.localScale.x * 0.5f;
            Fit(floor, floorLeft, GapLeft, floorBottom, SewerFloor);
            Fit(Instance(BlockPrefab, sewers, "Floor Right of Gap", floor), GapRight, floorRight, floorBottom, SewerFloor);
            // Under the water, out of sight: catches anything that gets past the pit's trigger.
            Fit(Instance(BlockPrefab, sewers, "Gap Bottom", floor), GapLeft, GapRight, floorBottom - 2f, SewerFloor - 1.8f);

            var water = new GameObject("Toxic Water");
            water.transform.SetParent(sewers, false);
            water.transform.position = new Vector3((GapLeft + GapRight) * 0.5f, SewerFloor - 0.35f, 0f);
            Renderer(water, toxic, 3);

            var pit = new GameObject("Toxic Pit");
            pit.transform.SetParent(sewers, false);
            pit.transform.position = new Vector3((GapLeft + GapRight) * 0.5f, SewerFloor - 2.6f, 0f);
            var box = pit.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(GapRight - GapLeft, 3.6f);
            var toxicPit = pit.AddComponent<ToxicPit>();
            // The hero's position is the middle of their body: 0.9 above the feet.
            Set(toxicPit, "leftEdge", Spot(pit.transform, "Left Edge", new Vector2(GapLeft - 0.8f, SewerFloor + 0.95f)));
            Set(toxicPit, "rightEdge", Spot(pit.transform, "Right Edge", new Vector2(GapRight + 0.8f, SewerFloor + 0.95f)));

            // The brick ledge that stood in the gap moves past the rats.
            Move(sewers, "BrickLedge", 127f, new Vector2(137.5f, -18.16f));
            Place(skateboardItem, sewers, "Skateboard", new Vector2(GapLeft - 1.4f, SewerFloor + 0.6f));
        }

        static void PlaceCheese(Transform level, ItemPickup cheeseItem)
        {
            Transform group = level.Find("Cheese");
            if (group != null)
                return;
            group = new GameObject("Cheese").transform;
            group.SetParent(level, false);
            foreach ((string id, Vector2 position) in Cheeses)
            {
                Transform piece = Place(cheeseItem, group, id, position);
                Set(piece.GetComponent<ItemPickup>(), "id", id);
            }
        }

        // The cheese carried, under the lives count: the drawn cheese, "×" and the number.
        static void CheeseCount(Transform hud, Sprite cheese)
        {
            if (hud.Find("Cheese Count") != null)
                return;
            Transform lives = hud.Find("Lives Count");
            var livesRect = (RectTransform)lives;
            var root = new GameObject("Cheese Count", typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(hud, false);
            root.anchorMin = root.anchorMax = new Vector2(0f, 1f);
            root.pivot = new Vector2(0f, 1f);
            root.sizeDelta = livesRect.sizeDelta + new Vector2(livesRect.sizeDelta.y, 0f);
            root.anchoredPosition = livesRect.anchoredPosition + new Vector2(0f, -(livesRect.sizeDelta.y + 10f));
            root.SetSiblingIndex(lives.GetSiblingIndex() + 1);

            var group = new GameObject("Group", typeof(RectTransform)).GetComponent<RectTransform>();
            group.SetParent(root, false);
            group.anchorMin = Vector2.zero;
            group.anchorMax = Vector2.one;
            group.offsetMin = group.offsetMax = Vector2.zero;

            float h = livesRect.sizeDelta.y;
            Image icon = UiImage("Icon", group, cheese, new Vector2(h * 0.5f, -h * 0.5f), new Vector2(h, h));
            icon.preserveAspect = true;
            // "×" and the number copied from the lives count, moved right of the icon.
            foreach (Transform piece in lives)
            {
                var copy = (RectTransform)Object.Instantiate(piece.gameObject, group).transform;
                copy.name = piece.name;
                copy.anchoredPosition += new Vector2(h, 0f);
            }
            var display = root.gameObject.AddComponent<CheeseDisplay>();
            Set(display, "group", group.gameObject);
            Set(display, "digit", group.Find("Number").GetComponent<Image>());
            var livesScreen = hud.GetComponent<LivesScreen>();
            var numbers = new SerializedObject(livesScreen).FindProperty("numbers");
            var sprites = new Sprite[numbers.arraySize];
            for (int i = 0; i < sprites.Length; i++)
                sprites[i] = (Sprite)numbers.GetArrayElementAtIndex(i).objectReferenceValue;
            Set(display, "numbers", sprites);

            // The "+1 heart!" popup moves down under the cheese.
            MenuSetup.HeartsOnly(hud);
        }

        // --- Helpers ---

        // A Block (1 × 1, centred) stretched to fill x left..right, y bottom..top.
        static void Fit(Transform block, float left, float right, float bottom, float top)
        {
            block.position = new Vector3((left + right) * 0.5f, (bottom + top) * 0.5f, block.position.z);
            block.localScale = new Vector3(right - left, top - bottom, 1f);
        }

        static Transform Instance(string prefabPath, Transform parent, string name, Transform copyLookFrom)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath), parent);
            go.name = name;
            if (copyLookFrom != null && copyLookFrom.TryGetComponent(out SpriteRenderer from) && go.TryGetComponent(out SpriteRenderer to))
            {
                to.color = from.color;
                to.sortingOrder = from.sortingOrder;
                to.sortingLayerID = from.sortingLayerID;
            }
            return go.transform;
        }

        // The child called `name` nearest x, moved to `to`.
        static void Move(Transform parent, string name, float nearX, Vector2 to)
        {
            Transform best = null;
            foreach (Transform child in parent)
                if (child.name == name && (best == null || Mathf.Abs(child.position.x - nearX) < Mathf.Abs(best.position.x - nearX)))
                    best = child;
            if (best == null || Mathf.Abs(best.position.x - nearX) > 1.5f)
            {
                Debug.LogWarning($"ItemSetup: no {name} near x {nearX} under {parent.name}.");
                return;
            }
            best.position = new Vector3(to.x, to.y, best.position.z);
        }

        static Transform Place(ItemPickup prefab, Transform parent, string name, Vector2 at)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab.gameObject, parent);
            go.name = name;
            go.transform.position = at;
            return go.transform;
        }

        static Transform Spot(Transform parent, string name, Vector2 at)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = at;
            return go.transform;
        }

        static Image UiImage(string name, Transform parent, Sprite sprite, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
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

        static void Set(Object target, string field, object value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            switch (value)
            {
                case int i: property.intValue = i; break;
                case float f: property.floatValue = f; break;
                case string s: property.stringValue = s; break;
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
