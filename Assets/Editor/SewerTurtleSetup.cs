using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Tools > NoRegRats > Add Sewer Turtle: narrows the empty space at the bottom of the sewer shaft
    /// (the sewers' `Left Wall` is widened so its right edge is at x 115.5) and stands the turtle
    /// there, the artist's turtle with the red headband: an easter egg, no lines, no collider. Makes
    /// the `Turtle` prefab (Assets/Prefabs/Level/) if missing. Safe to run again.
    /// </summary>
    public static class SewerTurtleSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";
        const string ArtPath = "Assets/Art/NPCs/Turtle.png";
        const string PrefabPath = "Assets/Prefabs/Level/Turtle.prefab";
        // The sewer floor's top, and the wall's new right edge (it keeps its left edge, x 110).
        const float FloorTop = -20f;
        const float WallRight = 115.5f;
        // Where the turtle stands: between the wall and the shaft (x 118-122), facing the hero
        // landing to its right.
        const float TurtleX = 116.75f;
        const float TurtleHeight = 1.3f;

        [MenuItem("Tools/NoRegRats/Add Sewer Turtle")]
        public static void Run()
        {
            GameObject prefab = MakePrefab();
            var scene = EditorSceneManager.OpenScene(ScenePath);
            Transform sewers = GameObject.Find("Level").transform.Find("Sewers");

            Transform wall = sewers.Find("Left Wall");
            Vector3 p = wall.position, s = wall.localScale;
            float left = p.x - s.x * 0.5f;
            if (p.x + s.x * 0.5f < WallRight)
            {
                wall.localScale = new Vector3(WallRight - left, s.y, s.z);
                wall.position = new Vector3((left + WallRight) * 0.5f, p.y, p.z);
                Debug.Log($"SewerTurtleSetup: Left Wall now x {left} to {WallRight}.");
            }

            if (sewers.Find("Turtle") == null)
            {
                var turtle = (GameObject)PrefabUtility.InstantiatePrefab(prefab, sewers);
                turtle.name = "Turtle";
                turtle.transform.position = new Vector3(TurtleX, FloorTop, 0f);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("SewerTurtleSetup: done.");
        }

        static GameObject MakePrefab()
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(ArtPath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtPath);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            // Sized by height, like the rats.
            int height = texture != null ? texture.height : 597;
            settings.spritePixelsPerUnit = height / TurtleHeight;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtPath);

            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (existing != null)
                return existing;
            var go = new GameObject("Turtle");
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            // The drawing looks left; mirrored to look at the hero coming down the shaft.
            renderer.flipX = true;
            // In front of the background and the checkpoint sign, behind rats (5) and the hero (10).
            renderer.sortingOrder = 3;
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
            Object.DestroyImmediate(go);
            return saved;
        }
    }
}
