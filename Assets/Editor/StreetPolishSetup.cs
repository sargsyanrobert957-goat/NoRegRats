using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Tools > NoRegRats > Polish Street, Guides And Skyline. In Level1, each part only if it isn't
    /// there yet:
    /// - The road strip back under the sidewalk (`Level/Subway/Road`), from off the level's left edge
    ///   to the SUBWAY hole, so the street no longer floats over plain ink.
    /// - Painted guides in the start wall's style, with the player's own keys: "D → PUSH" sprayed on
    ///   the dumpster (it moves with it) and "S → Crouch" chalked on the rock over the sewers' crouch
    ///   gap.
    /// - Two small optional climbs with a cheese at the top: `Rooftop Hop`, two sidewalk chunks up from
    ///   the wall power box (only the pushed dumpster reaches the box, so the climb can't skip the
    ///   puzzle), and `Barrel Climb`, two plank tiles over the landing after the toxic gap, as in the
    ///   artist's sewer mockup.
    /// - The knuckles pit's way out, `Pit Step`, drawn as a concrete ledge with yellow edge paint
    ///   (`Track Bed/Step Ledge`): a dark block in the track bed's dark trench, it made the hero look
    ///   as if standing on air.
    /// And each time: the size and height of the city skyline, for the redrawn pictures.
    /// </summary>
    public static class StreetPolishSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";
        const string StreetPrefabs = "Assets/Prefabs/Level/Street/";
        const string SewerPrefabs = "Assets/Prefabs/Level/Sewers/";

        // The road: Street.png pieces (pivot at the top centre) at the height StreetDressing first
        // laid them, now from past the level's left edge (-6) to the SUBWAY hole (62).
        const float RoadTop = -0.52f, RoadLeft = -8f, RoadRight = 62f;
        // A little further from the camera than the sidewalk (the same sorting order): it stays in front.
        const float RoadDepth = 0.05f;

        // The street climb starts on the wall power box (x 40.09-43.71, top 4.2). The chunks' walking
        // lines: gaps of 2.9 and 2.6, each 2.2 up (a jump is 3.5 up, 4.5 across). Both are more than a
        // jump above the street and the pipe chunk (x 54, top 3), so only the box leads up.
        static readonly Vector2 RooftopFirst = new Vector2(47.7f, 6.4f);
        static readonly Vector2 RooftopSecond = new Vector2(51.9f, 8.6f);
        // The sewer climb over the landing after the toxic gap (floor -20, ceiling -10): a triple tile
        // 3 up with the barrel at its far end, then a double tile 2.8 higher to the left. Clear of the
        // run-up to the crate stack (x 141), and a dash over the gap (never higher than a jump: head at
        // -14.7) passes under the double.
        static readonly Vector2 ClimbFirst = new Vector2(136f, -17f);
        static readonly Vector2 ClimbSecond = new Vector2(133f, -14.2f);
        static readonly Vector2 ClimbBarrel = new Vector2(136.55f, -16.88f);
        static readonly (string id, Vector2 position)[] Cheeses =
        {
            ("cheese_street_3", RooftopSecond + new Vector2(0f, 0.6f)),
            ("cheese_sewers_2", ClimbSecond + new Vector2(0f, 0.6f)),
        };

        // The guides, laid out in canvas units (100 to a world unit) like the start wall's: "D → PUSH"
        // across the dumpster's front (local x -1.27..1.27, y 0.3..1.35), centred on it.
        static readonly Vector3 PushSpot = new Vector3(-1.2f, 0.3f, 0f);
        static readonly Vector2 PushSize = new Vector2(240f, 100f);
        static readonly PaintedRows.Style Spray = new PaintedRows.Style
        {
            paint = new Color(0.97f, 0.97f, 0.97f, 0.92f),
            capHeight = 30f,
            keysRight = 52f,
            arrowLeft = 65f,
            arrowHeight = 15f,
            wordGap = 13f,
            firstRowY = 55f,
            rowStep = 100f,
            tilt = new[] { -3f },
        };
        // "S → Crouch" on the rock just above the crouch gap's pipes, at its left end (rock x 151-157.4,
        // from y -17.6 up).
        static readonly Vector3 CrouchSpot = new Vector3(151.2f, -17.5f, 0f);
        static readonly Vector2 CrouchSize = new Vector2(300f, 120f);
        static readonly PaintedRows.Style Chalk = new PaintedRows.Style
        {
            paint = new Color(0.95f, 0.95f, 0.92f, 0.85f),
            capHeight = 40f,
            keysRight = 52f,
            arrowLeft = 69f,
            arrowHeight = 20f,
            wordGap = 17f,
            firstRowY = 65f,
            rowStep = 120f,
            tilt = new[] { 1.5f },
        };

        // The pit step: concrete, with the yellow paint of the platform edges along its top.
        static readonly Color Concrete = new Color(0.45f, 0.45f, 0.49f);
        static readonly Color EdgePaint = new Color(0.93f, 0.76f, 0.2f);

        // The redrawn skyline pictures (2400 x 975): this wide in world units, their bottom this low,
        // so the buildings' doors stand just behind the sidewalk's top edge (y 0.47).
        const float SkylineWidth = 30f;
        const float SkylineBottom = -0.3f;

        [MenuItem("Tools/NoRegRats/Polish Street, Guides And Skyline")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            // After opening the scene: opening one unloads assets nothing is holding yet.
            DrawnAlphabet alphabet = AlphabetSetup.Get();
            Transform level = GameObject.Find("Level").transform;
            Transform street = level.Find("Subway");
            Transform sewers = level.Find("Sewers");

            if (street.Find("Road") == null)
                Road(street);

            Transform dumpster = street.Find("Dumpster");
            if (dumpster.Find("Push Paint") == null)
                PaintedRows.Paint(dumpster, "Push Paint", PushSpot, PushSize, 3, new[] { PaintedRows.Row.Writing("PUSH", KeyBindings.Control.RunRight) }, Spray, alphabet);
            if (sewers.Find("Crouch Paint") == null)
                PaintedRows.Paint(sewers, "Crouch Paint", sewers.InverseTransformPoint(CrouchSpot), CrouchSize, 1, new[] { PaintedRows.Row.Drawn("Crouch", KeyBindings.Control.Crouch) }, Chalk, alphabet);

            if (street.Find("Rooftop Hop") == null)
            {
                Transform hop = Group(street, "Rooftop Hop");
                Place(StreetPrefabs + "SidewalkChunk_Double", hop, RooftopFirst);
                Place(StreetPrefabs + "SidewalkChunk_Small", hop, RooftopSecond);
            }
            if (sewers.Find("Barrel Climb") == null)
            {
                Transform climb = Group(sewers, "Barrel Climb");
                Place(SewerPrefabs + "SewerTile_Triple", climb, ClimbFirst);
                Place(SewerPrefabs + "SewerTile_Double", climb, ClimbSecond);
                Place(SewerPrefabs + "Barrel", climb, ClimbBarrel);
            }
            PlaceCheeses(level);

            Transform station = level.Find("Subway Station");
            Transform step = station.Find("Pit Step");
            Transform bed = station.Find("Track Bed");
            if (step != null && bed != null && bed.Find("Step Ledge") == null)
            {
                Bounds b = step.GetComponent<Renderer>().bounds;
                // Above the trench (0) and the rail (1), behind everything that moves.
                Box(bed, "Step Ledge", b.min.x, b.max.x, b.min.y, b.max.y, Concrete, 2);
                Box(bed, "Step Paint", b.min.x, b.max.x, b.max.y - 0.1f, b.max.y, EdgePaint, 3);
            }
            Skyline();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("StreetPolishSetup: done.");
        }

        static void Road(Transform street)
        {
            Transform road = Group(street, "Road");
            var piece = AssetDatabase.LoadAssetAtPath<GameObject>(StreetPrefabs + "Road.prefab");
            float width = piece.GetComponent<SpriteRenderer>().sprite.bounds.size.x;
            // End to end from the hole leftwards, so the lane marks keep their spacing, overlapping a
            // hair so no seam shows.
            float step = width - 0.02f;
            for (float right = RoadRight; right > RoadLeft; right -= step)
                Place(StreetPrefabs + "Road", road, new Vector3(right - width * 0.5f, RoadTop, RoadDepth));
        }

        static void PlaceCheeses(Transform level)
        {
            Transform group = level.Find("Cheese");
            if (group == null)
            {
                Debug.LogWarning("StreetPolishSetup: no Level/Cheese; run Tools > NoRegRats > Set Up Items first.");
                return;
            }
            var cheese = AssetDatabase.LoadAssetAtPath<ItemPickup>("Assets/Prefabs/Items/Cheese.prefab");
            foreach ((string id, Vector2 position) in Cheeses)
            {
                if (group.Find(id) != null)
                    continue;
                var go = (GameObject)PrefabUtility.InstantiatePrefab(cheese.gameObject, group);
                go.name = id;
                go.transform.position = position;
                // Its id keeps it gone after a death once taken, like the other cheeses.
                var so = new SerializedObject(go.GetComponent<ItemPickup>());
                so.FindProperty("id").stringValue = id;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        static void Skyline()
        {
            var background = Object.FindAnyObjectByType<ParallaxBackground>();
            var so = new SerializedObject(background);
            so.FindProperty("skylineWidth").floatValue = SkylineWidth;
            so.FindProperty("skylineBottom").floatValue = SkylineBottom;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // A plain coloured rectangle without a collider, drawn like the level's blocks.
        static void Box(Transform parent, string name, float left, float right, float bottom, float top, Color color, int order)
        {
            var block = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Level/Block.prefab").GetComponent<SpriteRenderer>();
            var r = new GameObject(name).AddComponent<SpriteRenderer>();
            r.sprite = block.sprite;
            r.sharedMaterial = block.sharedMaterial;
            r.color = color;
            r.sortingOrder = order;
            r.transform.SetParent(parent, false);
            r.transform.position = new Vector3((left + right) * 0.5f, (bottom + top) * 0.5f, 0f);
            r.transform.localScale = new Vector3(right - left, top - bottom, 1f);
        }

        static Transform Group(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        static void Place(string prefab, Transform parent, Vector3 at)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefab + ".prefab"), parent);
            go.transform.position = at;
        }
    }
}
