using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Level1 polish, each part only if not done yet:
    /// - The landing after the skateboard gap: everything past it moves right by `Lengthen` (11), so
    ///   the gap's far side is a clear landing, then a crate stack divides it from the two rats (which
    ///   a dash can also skip).
    /// - The floors end cleanly: SpriteMasks (`Level/Floor Masks`) cut the sidewalk, station platform
    ///   and sewer plank drawings exactly where the ground under them ends, instead of their slanted
    ///   ends hanging over holes; the sidewalk now runs off the left edge.
    /// - The sewers' toxic water is one canal under the whole floor, the gap just missing planks over it.
    /// - The station's knuckles pit is a subway track bed: a dark trench with a rail on sleepers.
    /// </summary>
    public static class LevelPolishSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";
        const float Lengthen = 11f;
        const float GapLeft = 124f, GapRight = 131f, SewerFloor = -20f;
        const float PitLeft = 98.3f, PitRight = 109.85f, PitBottom = -12f, StationFloor = -8f;
        static readonly Color Ink = new Color(0.17f, 0.17f, 0.2f);

        [MenuItem("Tools/NoRegRats/Polish Level1 Floors And Landing")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            Transform level = GameObject.Find("Level").transform;
            Transform sewers = level.Find("Sewers");
            float end = 192f;
            if (sewers.Find("Landing Divider") == null)
                LengthenLanding(level, sewers);
            end += Lengthen;
            if (level.Find("Floor Masks") == null)
            {
                OneCanal(sewers, end);
                Masks(level, end);
            }
            TrackBed(level.Find("Subway Station"));
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("LevelPolishSetup: done.");
        }

        // --- The landing after the gap ---

        static void LengthenLanding(Transform level, Transform sewers)
        {
            const float from = GapRight + 0.5f;
            // Everything past the gap moves right; the pieces running across that point get longer.
            var keep = new HashSet<string> { "Floor", "Floor Right of Gap", "Planks", "Toxic Water Under Floor", "Gap Bottom", "Toxic Pit", "Toxic Water", "Left Wall" };
            foreach (Transform child in sewers)
                if (!keep.Contains(child.name) && Bounds(child).center.x > from)
                    child.position += Vector3.right * Lengthen;
            level.Find("Arena").position += Vector3.right * Lengthen;
            MoveIfPast(GameObject.Find("Level/Checkpoints") ?? GameObject.Find("Checkpoints"), from);
            MoveIfPast(level.Find("Cheese")?.gameObject, from);
            Stretch(sewers.Find("Floor Right of Gap"));
            Stretch(level.Find("Shaft/Right Ground"));
            var follow = Object.FindAnyObjectByType<CameraFollow2D>();
            var so = new SerializedObject(follow);
            Rect bounds = so.FindProperty("bounds").rectValue;
            bounds.width += Lengthen;
            so.FindProperty("bounds").rectValue = bounds;
            so.ApplyModifiedPropertiesWithoutUndo();

            // The rats that stood right at the landing go past the divider.
            foreach (Transform child in sewers)
            {
                if (child.name == "Rat_Jacket" && Mathf.Abs(child.position.x - (133f + Lengthen)) < 1f)
                    child.position = new Vector3(146.5f, child.position.y, child.position.z);
                if (child.name == "Rat Thug" && Mathf.Abs(child.position.x - (134f + Lengthen)) < 1f)
                    child.position = new Vector3(149.5f, child.position.y, child.position.z);
            }

            // The divider: two crates stacked (2.5 high, jumped), a gas can beside them.
            var divider = new GameObject("Landing Divider").transform;
            divider.SetParent(sewers, false);
            GameObject crate = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Level/Sewers/Crate.prefab");
            float crateHeight = crate.GetComponent<SpriteRenderer>().sprite.bounds.size.y * 0.95f;
            Place(crate, divider, new Vector2(142f, SewerFloor));
            Place(crate, divider, new Vector2(142.1f, SewerFloor + crateHeight));
            Place(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Level/Sewers/GasCan.prefab"), divider, new Vector2(140.8f, SewerFloor));
        }

        static void MoveIfPast(GameObject group, float from)
        {
            if (group == null)
                return;
            foreach (Transform child in group.transform)
                if (child.position.x > from)
                    child.position += Vector3.right * Lengthen;
        }

        // A 1 × 1 block made longer to the right by Lengthen.
        static void Stretch(Transform block)
        {
            if (block == null)
                return;
            block.localScale += new Vector3(Lengthen, 0f, 0f);
            block.position += new Vector3(Lengthen * 0.5f, 0f, 0f);
        }

        // --- The canal and the floor cuts ---

        static void OneCanal(Transform sewers, float end)
        {
            // Planks and water laid again over the longer floor: planks past each edge (the masks cut them).
            Rebuild(sewers, "Planks", "Assets/Prefabs/Level/Sewers/SewerFloor.prefab", new[] { (114.6f, GapLeft + 0.9f), (GapRight - 0.9f, end + 1f) }, SewerFloor, 2);
            Transform under = sewers.Find("Toxic Water Under Floor");
            Sprite water = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Sewers/ToxicWater.png");
            if (under != null)
                Object.DestroyImmediate(under.gameObject);
            under = Group(sewers, "Toxic Water Under Floor");
            float w = water.bounds.size.x;
            foreach (float x in Spread(110f, end, w))
            {
                SpriteRenderer r = Renderer(new GameObject("Toxic Water"), water, 1);
                r.transform.SetParent(under, false);
                r.transform.position = new Vector3(x, SewerFloor - 0.85f, 0f);
            }
            // The gap: no water of its own, a dark recess down to the canal.
            Transform own = sewers.Find("Toxic Water");
            if (own != null)
                own.gameObject.SetActive(false);
            Box(sewers, "Gap Recess", GapLeft, GapRight, SewerFloor - 1.1f, SewerFloor, Ink, 0);
        }

        static void Rebuild(Transform parent, string groupName, string prefabPath, (float left, float right)[] stretches, float y, int order)
        {
            Transform old = parent.Find(groupName);
            if (old != null)
                Object.DestroyImmediate(old.gameObject);
            Transform group = Group(parent, groupName);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            float width = prefab.GetComponent<SpriteRenderer>().sprite.bounds.size.x;
            foreach ((float left, float right) in stretches)
                foreach (float x in Spread(left, right, width))
                    Place(prefab, group, new Vector2(x, y));
        }

        // Centres for pieces `width` wide covering left..right, the last ending exactly at right.
        static IEnumerable<float> Spread(float left, float right, float width)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt((right - left) / (width * 0.95f)));
            float step = n > 1 ? (right - left - width) / (n - 1) : 0f;
            for (int i = 0; i < n; i++)
                yield return left + width * 0.5f + i * step;
        }

        // Floor drawings show only inside these: each floor ends where the ground under it ends.
        static void Masks(Transform level, float end)
        {
            // The sidewalk runs off the left edge of the level instead of starting in the open.
            Transform street = level.Find("Subway");
            GameObject sidewalk = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Level/Street/Sidewalk.prefab");
            Place(sidewalk, street, new Vector2(-5f, 0f)).name = "Sidewalk";

            var masks = Group(level, "Floor Masks");
            Sprite square = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Level/Block.prefab").GetComponent<SpriteRenderer>().sprite;
            (string name, float left, float right, float bottom, float top)[] areas =
            {
                ("Street", -8f, 62f, -1.6f, 1.6f),
                ("Station Before Pit", 62f, PitLeft, StationFloor - 2f, StationFloor + 1.6f),
                ("Station After Pit", PitRight, 118f, StationFloor - 2f, StationFloor + 1.6f),
                ("Sewers Before Gap", 115.5f, GapLeft, SewerFloor - 1.6f, SewerFloor + 1f),
                ("Sewers After Gap", GapRight, end + 2f, SewerFloor - 1.6f, SewerFloor + 1f),
            };
            foreach ((string name, float left, float right, float bottom, float top) in areas)
            {
                var go = new GameObject(name);
                go.transform.SetParent(masks, false);
                go.transform.position = new Vector3((left + right) * 0.5f, (bottom + top) * 0.5f, 0f);
                go.transform.localScale = new Vector3(right - left, top - bottom, 1f);
                go.AddComponent<SpriteMask>().sprite = square;
            }
            foreach (SpriteRenderer r in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include))
                if (r.name == "Sidewalk" || r.name == "Platform" || r.name == "SewerFloor")
                    r.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        }

        // --- The knuckles pit as subway tracks ---

        static void TrackBed(Transform station)
        {
            if (station.Find("Track Bed") != null)
                return;
            Transform bed = Group(station, "Track Bed");
            // Dark down to the rails, not the station's light wall.
            Box(bed, "Trench", PitLeft, PitRight, PitBottom, StationFloor - 0.1f, Ink, 0);
            // A rail on sleepers, seen from the side.
            for (float x = PitLeft + 0.6f; x < PitRight - 0.3f; x += 1.1f)
                Box(bed, "Sleeper", x - 0.3f, x + 0.3f, PitBottom, PitBottom + 0.16f, new Color(0.36f, 0.27f, 0.2f), 1);
            Box(bed, "Rail", PitLeft, PitRight, PitBottom + 0.16f, PitBottom + 0.3f, new Color(0.62f, 0.62f, 0.66f), 1);
            // Yellow warning paint down the platform edges, as on a real platform.
            Box(bed, "Edge Paint", PitLeft - 0.08f, PitLeft, StationFloor - 0.9f, StationFloor, new Color(0.93f, 0.76f, 0.2f), 2);
            Box(bed, "Edge Paint", PitRight, PitRight + 0.08f, StationFloor - 0.9f, StationFloor, new Color(0.93f, 0.76f, 0.2f), 2);
        }

        // --- Helpers ---

        // A plain coloured rectangle, no collider (scenery).
        static void Box(Transform parent, string name, float left, float right, float bottom, float top, Color color, int order)
        {
            Sprite square = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Level/Block.prefab").GetComponent<SpriteRenderer>().sprite;
            SpriteRenderer r = Renderer(new GameObject(name), square, order);
            r.color = color;
            r.transform.SetParent(parent, false);
            r.transform.position = new Vector3((left + right) * 0.5f, (bottom + top) * 0.5f, 0f);
            r.transform.localScale = new Vector3(right - left, top - bottom, 1f);
        }

        static SpriteRenderer Renderer(GameObject go, Sprite sprite, int order)
        {
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = sprite;
            r.sortingOrder = order;
            var block = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Level/Block.prefab").GetComponent<SpriteRenderer>();
            r.sharedMaterial = block.sharedMaterial;
            return r;
        }

        static Transform Place(GameObject prefab, Transform parent, Vector2 at)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.position = at;
            return go.transform;
        }

        static Transform Group(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        static Bounds Bounds(Transform t)
        {
            var c = t.GetComponentInChildren<Collider2D>();
            if (c != null)
                return c.bounds;
            var r = t.GetComponentInChildren<Renderer>();
            return r != null ? r.bounds : new Bounds(t.position, Vector3.zero);
        }
    }
}
