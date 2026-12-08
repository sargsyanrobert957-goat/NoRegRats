using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// Tools > NoRegRats > Add Exit Hint. "EXIT" and the start wall's arrow, painted in chalk just left
    /// of the arena's exit (`Level/Arena/Exit Hint`), so after the fight the way out is clear. It starts
    /// switched off; BossArena switches it on when the exit grate opens. Only added if it isn't there yet.
    /// </summary>
    public static class ExitHintSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";

        // The middle of the paint, in the world: left of the exit opening (x 201-203, y -20..-16).
        static readonly Vector3 Spot = new Vector3(199.2f, -17.3f, 0f);
        // Canvas units (100 to a world unit).
        static readonly Vector2 Size = new Vector2(300f, 100f);
        const float CapHeight = 55f;
        const float ArrowHeight = CapHeight * 0.85f;
        const float Gap = 14f;
        const float Tilt = 2.5f;
        // The chalk of the sewers' painted guides, a touch brighter so it reads after the fight.
        static readonly Color Paint = new Color(0.96f, 0.96f, 0.93f, 0.92f);

        [MenuItem("Tools/NoRegRats/Add Exit Hint")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            Transform arena = GameObject.Find("Level/Arena").transform;
            if (arena.Find("Exit Hint") != null)
            {
                Debug.Log("ExitHintSetup: the hint is already there.");
                return;
            }

            var hint = new GameObject("Exit Hint", typeof(RectTransform));
            var area = (RectTransform)hint.transform;
            area.SetParent(arena, false);
            area.sizeDelta = Size;
            area.position = Spot;
            area.localScale = Vector3.one * PaintedRows.CanvasScale;
            area.localRotation = Quaternion.Euler(0f, 0f, Tilt);
            var canvas = hint.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            // As the sewers' painted guides: in front of the walls, behind the characters.
            canvas.sortingOrder = 1;

            // The word, then the arrow, the pair centred on the spot.
            RectTransform wordRect = PaintedRows.Rect("EXIT", area, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Size.x, CapHeight * 1.5f), new Vector2(0f, 0.5f));
            var word = wordRect.gameObject.AddComponent<DrawnText>();
            word.Configure(AlphabetSetup.Get(), CapHeight, Paint, DrawnText.Align.Left);
            word.SetText("EXIT");

            Sprite arrowArt = PaintedRows.Import("Arrow", 100f, SpriteAlignment.Center, 1024);
            Vector2 arrowSize = arrowArt.rect.size * (ArrowHeight / arrowArt.rect.height);
            float left = -(word.Width + Gap + arrowSize.x) * 0.5f;
            wordRect.anchoredPosition = new Vector2(left, 0f);
            // SetText placed the letters before the move; they're children, so they move with it.
            RectTransform arrowRect = PaintedRows.Rect("Arrow", area, new Vector2(0.5f, 0.5f), new Vector2(left + word.Width + Gap, 0f), arrowSize, new Vector2(0f, 0.5f));
            var arrow = arrowRect.gameObject.AddComponent<Image>();
            arrow.sprite = arrowArt;
            arrow.color = Paint;
            arrow.preserveAspect = true;
            arrow.raycastTarget = false;

            hint.SetActive(false);
            var bossArena = arena.Find("Boss Arena").GetComponent<BossArena>();
            var so = new SerializedObject(bossArena);
            so.FindProperty("exitHint").objectReferenceValue = hint;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"ExitHintSetup: done (word {word.Width:0} wide).");
        }
    }
}
