using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Tools > NoRegRats > Fill Station Pit And Add Climb. The station's knuckles pit (a trench where
    /// a fall cost nothing) is filled in and the knuckles go up near the ceiling instead, at the end
    /// of an optional climb in the station's own art (`Level/Subway Station/Knuckles Climb`):
    /// recycling bins, a long jump onto a small single tile, a jump onto a double tile held by the gun
    /// rat (it shoots across the climb; punch it off or out), and a short hop under the low ceiling to
    /// a triple tile with the knuckles. The machete rat that guarded the pit's far edge walks the
    /// floor under the climb, so a fall costs more than time. The pit's pieces (`Pit Bottom`, `Pit
    /// Step`, `Track Bed`, its crossing tiles) are switched off, not deleted, so ItemSetup,
    /// LevelPolishSetup and StreetPolishSetup still find them and don't build the pit again. Only
    /// done if the climb isn't there yet.
    /// </summary>
    public static class StationClimbSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";
        const string SubwayPrefabs = "Assets/Prefabs/Level/Subway/";

        // Where the pit was, and the station's floor (its ceiling's underside is at -0.5).
        const float PitLeft = 98.3f, PitRight = 109.85f, StationFloor = -8f;

        // The climb, by walking lines (a jump is 3.5 up and about 4.5 across; the hero is 1.8 tall, and
        // under the ceiling a full jump from -4.4 bumps it and drops, about 2.5 across):
        // - the bins (x 97.3-99.5, top -6.5), jumped onto from the floor;
        // - a long jump (2.8 across, 2.1 up) onto a single tile (x 102.3-103.1, top -4.4), 3.6 above the
        //   floor, so only the bins reach it; it's small, so the jump has to be stopped in the air;
        // - a jump (2 across) onto a double tile (x 105.2-106.9, top -4.4) where the gun rat stands: from
        //   the single tile its low shots are jumped and its high ones crouched under;
        // - a hop (1.5 across, 1.5 up) onto the triple tile (x 108.3-110.9, top -2.9) with the knuckles.
        // Nothing else reaches the triple: the bins past the pit (top -6.5) are 2 away but 3.6 below.
        static readonly Vector2 Bins = new Vector2(98.4f, StationFloor);
        static readonly Vector2 Single = new Vector2(102.7f, -4.4f);
        static readonly Vector2 Double = new Vector2(106f, -4.4f);
        static readonly Vector2 Triple = new Vector2(109.6f, -2.9f);
        static readonly Vector2 GunRat = new Vector2(106.4f, -4.38f);
        const float KnucklesLift = 0.55f;
        // The machete rat, on the floor under the climb.
        static readonly Vector2 RatSpot = new Vector2(103.5f, -7.98f);
        // The station's floor drawing mask before the pit now runs on past it (overlapping the one
        // after it a little, so no seam shows).
        const float MaskRight = 110.2f;

        [MenuItem("Tools/NoRegRats/Fill Station Pit And Add Climb")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            Transform level = GameObject.Find("Level").transform;
            Transform station = level.Find("Subway Station");
            if (station.Find("Knuckles Climb") != null)
            {
                Debug.Log("StationClimbSetup: the climb is already there.");
                return;
            }

            // The floor runs on to the floor right of the pit; the pit's pieces go.
            Transform floor = station.Find("Floor");
            float floorLeft = floor.position.x - floor.localScale.x * 0.5f;
            float floorBottom = floor.position.y - floor.localScale.y * 0.5f;
            Fit(floor, floorLeft, PitRight, floorBottom, StationFloor);
            foreach (string name in new[] { "Pit Bottom", "Pit Step", "Track Bed" })
            {
                Transform piece = station.Find(name);
                if (piece != null)
                    piece.gameObject.SetActive(false);
            }

            // The floor drawings over the pit come back; the one put in right of it goes again, so the
            // drawings are spaced as they were before the pit.
            foreach (Transform child in station)
            {
                if (child.name != "Platform")
                    continue;
                float x = child.position.x;
                if (x > PitLeft && x < PitRight + 1f)
                    child.gameObject.SetActive(true);
                else if (Mathf.Abs(x - (PitRight + 3.15f)) < 0.05f)
                    child.gameObject.SetActive(false);
            }
            Transform mask = level.Find("Floor Masks/Station Before Pit");
            if (mask != null)
            {
                float left = mask.position.x - mask.localScale.x * 0.5f;
                mask.position = new Vector3((left + MaskRight) * 0.5f, mask.position.y, mask.position.z);
                mask.localScale = new Vector3(MaskRight - left, mask.localScale.y, 1f);
            }

            // The pit's crossing tiles go; the climb takes their place.
            foreach (Transform child in station)
                if ((child.name == "PlatformTile_Single" || child.name == "PlatformTile_Triple") && child.position.x > PitLeft && child.position.x < PitRight)
                    child.gameObject.SetActive(false);
            var climb = new GameObject("Knuckles Climb").transform;
            climb.SetParent(station, false);
            Place(SubwayPrefabs + "RecycleBins", climb, Bins);
            Place(SubwayPrefabs + "PlatformTile_Single", climb, Single);
            Place(SubwayPrefabs + "PlatformTile_Double", climb, Double);
            Place(SubwayPrefabs + "PlatformTile_Triple", climb, Triple);
            Place("Assets/Prefabs/Enemies/Rat_Gunner", climb, GunRat);

            Transform knuckles = station.Find("Knuckles");
            if (knuckles != null)
                knuckles.position = Triple + new Vector2(0f, KnucklesLift);
            Transform rat = station.Find("Rat_Jacket");
            if (rat != null)
                rat.position = RatSpot;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("StationClimbSetup: done.");
        }

        // A Block (1 × 1, centred) stretched to fill x left..right, y bottom..top.
        static void Fit(Transform block, float left, float right, float bottom, float top)
        {
            block.position = new Vector3((left + right) * 0.5f, (bottom + top) * 0.5f, block.position.z);
            block.localScale = new Vector3(right - left, top - bottom, 1f);
        }

        static void Place(string prefab, Transform parent, Vector2 at)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefab + ".prefab"), parent);
            go.transform.position = at;
        }
    }
}
