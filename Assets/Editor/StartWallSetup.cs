using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// Tools > NoRegRats > Build Start Wall: the brick wall at the very start of the street with the
    /// controls written on it in black (the player's own keys in the hand-drawn capitals, then the
    /// artist's arrow and action words), in place of the old controls card in the corner. Builds the
    /// wall in Level1 under Level/Subway (the street) if it isn't there, removes the corner card,
    /// gives the menus' key boxes the drawn capitals, and moves the first checkpoint sign just past
    /// the hero's start. Safe to run again.
    /// </summary>
    public static class StartWallSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";
        // The wall picture is drawn at 160 pixels per world unit (5 x 4.6 units).
        const float WallPixelsPerUnit = 160f;
        // Its bottom-left corner: just right of the level's dark left edge, the bottom behind the
        // sidewalk. It ends at x 1.1, before the hero's start (x 2).
        static readonly Vector2 WallSpot = new Vector2(-3.9f, -0.25f);
        // The first checkpoint's sign moves from x 0.8 to just past the hero's start (x 2), clear of
        // the wall's writing; its board is above the hero's head.
        const float FirstCheckpointX = 2.7f;

        // Black, like the ink of the controls sheet.
        static readonly Color Paint = new Color(0.1f, 0.1f, 0.1f, 0.95f);
        // The paint, laid out in canvas units (100 to a world unit) from the wall's bottom-left.
        // Rows from the top; the bottom one stays clear of the sidewalk in front.
        static readonly PaintedRows.Style Style = new PaintedRows.Style
        {
            paint = Paint,
            capHeight = 46f,
            keysRight = 215f,
            arrowLeft = 235f,
            arrowHeight = 23f,
            wordGap = 20f,
            firstRowY = 371f,
            rowStep = 68f,
            tilt = new[] { -1.5f, 1f, -0.6f, 1.2f, -1f },
        };

        static readonly PaintedRows.Row[] Rows =
        {
            PaintedRows.Row.Drawn("Run", KeyBindings.Control.RunLeft, KeyBindings.Control.RunRight),
            PaintedRows.Row.Drawn("Jump", KeyBindings.Control.Jump),
            PaintedRows.Row.Drawn("Crouch", KeyBindings.Control.Crouch),
            PaintedRows.Row.Drawn("Punch", KeyBindings.Control.Punch),
            PaintedRows.Row.Drawn("Pause", KeyBindings.Control.Pause),
        };

        [MenuItem("Tools/NoRegRats/Build Start Wall")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            // After opening the scene: opening one unloads assets nothing is holding yet.
            DrawnAlphabet alphabet = AlphabetSetup.Get();

            Transform street = GameObject.Find("Level").transform.Find("Subway");
            if (street.Find("Start Wall") == null)
                BuildWall(street, alphabet);
            UsePaintColour(street.Find("Start Wall"));

            Transform hud = GameObject.Find("HUD").transform;
            MenuSetup.RemoveControlsHint(hud);
            MenuSetup.UseDrawnKeyNames(hud);

            Transform first = GameObject.Find("Level").transform.Find("Checkpoints/Checkpoint 0");
            if (first != null && first.position.x < FirstCheckpointX)
                first.position = new Vector3(FirstCheckpointX, first.position.y, first.position.z);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("StartWallSetup: done.");
        }

        static void BuildWall(Transform street, DrawnAlphabet alphabet)
        {
            var wall = new GameObject("Start Wall");
            wall.transform.SetParent(street, false);
            wall.transform.position = WallSpot;
            var bricks = wall.AddComponent<SpriteRenderer>();
            bricks.sprite = PaintedRows.Import("StartWall", WallPixelsPerUnit, SpriteAlignment.BottomLeft, 2048);
            // In front of the city, behind the sidewalk (1) and everything on it.
            bricks.sortingOrder = -1;

            // The paint: a world-space canvas over the wall.
            Vector2 size = bricks.sprite.rect.size / WallPixelsPerUnit / PaintedRows.CanvasScale;
            PaintedRows.Paint(wall.transform, "Paint", Vector3.zero, size, 0, Rows, Style, alphabet);
        }

        // Keeps a wall built earlier (in white) in the current colour: the keys, the arrows, the
        // words and the plain-font fallback.
        static void UsePaintColour(Transform wall)
        {
            foreach (DrawnText keys in wall.GetComponentsInChildren<DrawnText>(true))
            {
                var so = new SerializedObject(keys);
                so.FindProperty("color").colorValue = Paint;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            foreach (Graphic graphic in wall.GetComponentsInChildren<Graphic>(true))
            {
                graphic.color = Paint;
                EditorUtility.SetDirty(graphic);
            }
        }

    }
}
