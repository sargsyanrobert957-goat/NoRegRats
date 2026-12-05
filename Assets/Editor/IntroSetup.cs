using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// Tools > NoRegRats > Set Up Intro: the story intro before a new game. Imports the artist's comic
    /// pages (Assets/Art/UI/Intro/Slide1..8.png: full size, mipmapped, no alpha), and adds the HUD's
    /// `Intro` (IntroComic) to Level1 if it isn't there: the title's grey, two page images, the drawn
    /// Enter key bottom right and a drawn SKIP button top right. Each run puts the pages, what the
    /// camera frames on each (`Views`) and the panels' paper covers (`Covers`) into it. Safe to run
    /// again.
    /// </summary>
    public static class IntroSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";
        const string Folder = "Assets/Art/UI/Intro/";
        static readonly Color Ink = new Color(0.1f, 0.1f, 0.1f);
        static readonly Color Grey = new Color32(187, 187, 187, 255);

        static readonly Rect Whole = new Rect(0f, 0f, 1f, 1f);

        // What the camera frames on each page, in order (x, y from the page's top-left, width,
        // height, 0 to 1 of the page): the whole page for all of them. Pages of panels: the
        // later panels under paper, uncovered in order (each cover's corners, clockwise from its
        // top-left, just past the drawn divider so the divider stays), and whether the page jolts.
        static readonly Rect[][] Views =
        {
            // Every page is shown whole, so the drawing is never cut off.
            new[] { Whole }, new[] { Whole }, new[] { Whole }, new[] { Whole },
            new[] { Whole }, new[] { Whole }, new[] { Whole }, new[] { Whole },
        };

        static readonly (Vector2[] corners, bool shake)[][] Covers =
        {
            new (Vector2[], bool)[0], new (Vector2[], bool)[0], new (Vector2[], bool)[0],
            // 4 Fridge (DO NOT TOUCH), then bed (ZZZZ).
            new[] { (Quad(0.514f, 0f, 1f, 0f, 1f, 1f, 0.462f, 1f), false) },
            // 5 THE NEXT DAY asleep, then the alarm.
            new[] { (Quad(0.489f, 0f, 1f, 0f, 1f, 1f, 0.495f, 1f), false) },
            // 6 Sleepy at the fridge, then "?!" at the crumbs (the page jolts).
            new[] { (Quad(0.452f, 0f, 1f, 0f, 1f, 1f, 0.537f, 1f), true) },
            // 7 Staggering, then the tail out of the window, then climbing out.
            new[]
            {
                (Quad(0.437f, 0f, 1f, 0f, 1f, 1f, 0.582f, 1f), false),
                (Quad(0.500f, 0.437f, 1f, 0.437f, 1f, 1f, 0.582f, 1f), false),
            },
            // 8 The rat with the cheese, then Jeremy at the window.
            new[] { (Quad(0.818f, 0f, 1f, 0f, 1f, 1f, 0.338f, 1f), false) },
        };

        static Vector2[] Quad(float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy) =>
            new[] { new Vector2(ax, ay), new Vector2(bx, by), new Vector2(cx, cy), new Vector2(dx, dy) };

        static readonly float[] Tilts = { -1.2f, 1f, -0.8f, 1.3f, -1f, 0.8f, -1.3f, 1f };

        [MenuItem("Tools/NoRegRats/Set Up Intro")]
        public static void Run()
        {
            var pictures = new Sprite[Views.Length];
            for (int i = 0; i < Views.Length; i++)
                pictures[i] = ImportPage(i + 1);

            var scene = EditorSceneManager.OpenScene(ScenePath);
            Transform hud = GameObject.Find("HUD").transform;
            Transform intro = hud.Find("Intro");
            if (intro == null)
                intro = Build(hud);

            var comic = intro.GetComponent<IntroComic>();
            var so = new SerializedObject(comic);
            SerializedProperty pages = so.FindProperty("pages");
            pages.arraySize = Views.Length;
            for (int i = 0; i < Views.Length; i++)
            {
                SerializedProperty page = pages.GetArrayElementAtIndex(i);
                page.FindPropertyRelative("picture").objectReferenceValue = pictures[i];
                page.FindPropertyRelative("tilt").floatValue = Tilts[i];
                SerializedProperty views = page.FindPropertyRelative("views");
                views.arraySize = Views[i].Length;
                for (int v = 0; v < Views[i].Length; v++)
                {
                    views.GetArrayElementAtIndex(v).FindPropertyRelative("area").rectValue = Views[i][v];
                    views.GetArrayElementAtIndex(v).FindPropertyRelative("shake").boolValue = false;
                }
                SerializedProperty covers = page.FindPropertyRelative("covers");
                covers.arraySize = Covers[i].Length;
                for (int c = 0; c < Covers[i].Length; c++)
                {
                    SerializedProperty cover = covers.GetArrayElementAtIndex(c);
                    cover.FindPropertyRelative("a").vector2Value = Covers[i][c].corners[0];
                    cover.FindPropertyRelative("b").vector2Value = Covers[i][c].corners[1];
                    cover.FindPropertyRelative("c").vector2Value = Covers[i][c].corners[2];
                    cover.FindPropertyRelative("d").vector2Value = Covers[i][c].corners[3];
                    cover.FindPropertyRelative("shake").boolValue = Covers[i][c].shake;
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            // Over everything else on the HUD.
            intro.SetAsLastSibling();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("IntroSetup: done.");
        }

        static Transform Build(Transform hud)
        {
            var intro = Rect("Intro", hud, Vector2.zero, Vector2.one);
            var background = intro.gameObject.AddComponent<Image>();
            background.color = Grey;
            var group = intro.gameObject.AddComponent<CanvasGroup>();

            Image pageA = Page("Page A", intro);
            Image pageB = Page("Page B", intro);

            // The drawn Enter key, bottom right, a little bigger than on the bubbles.
            Sprite enterArt = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Dialogue/Enter.png");
            RectTransform enter = Rect("Enter Hint", intro, new Vector2(1f, 0f), new Vector2(1f, 0f));
            enter.pivot = new Vector2(0.5f, 0.5f);
            enter.sizeDelta = enterArt.rect.size / 2f * 1.6f;
            enter.anchoredPosition = new Vector2(-90f, 80f);
            enter.localRotation = Quaternion.Euler(0f, 0f, -4f);
            var enterImage = enter.gameObject.AddComponent<Image>();
            enterImage.sprite = enterArt;
            enterImage.raycastTarget = false;

            // SKIP, top right: the drawn key box with the word in the drawn capitals.
            Sprite box = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Menus/Controls/Key.png");
            RectTransform skip = Rect("Skip", intro, Vector2.one, Vector2.one);
            skip.pivot = new Vector2(0.5f, 0.5f);
            const float height = 72f;
            skip.sizeDelta = new Vector2(190f, height);
            skip.anchoredPosition = new Vector2(-130f, -70f);
            var skipImage = skip.gameObject.AddComponent<Image>();
            skipImage.sprite = box;
            skipImage.type = Image.Type.Sliced;
            skipImage.pixelsPerUnitMultiplier = 100f / box.pixelsPerUnit * box.rect.height / height;
            var button = skip.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = colors.selectedColor = new Color(1f, 0.95f, 0.78f);
            colors.pressedColor = new Color(0.9f, 0.84f, 0.68f);
            button.colors = colors;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var feedback = skip.gameObject.AddComponent<MenuButtonFeedback>();
            var feedbackSo = new SerializedObject(feedback);
            // Never selected, so Enter can't press it.
            feedbackSo.FindProperty("selectOnHover").boolValue = false;
            feedbackSo.ApplyModifiedPropertiesWithoutUndo();

            RectTransform word = Rect("Word", skip, Vector2.zero, Vector2.one);
            var fallback = word.gameObject.AddComponent<Text>();
            fallback.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            fallback.text = "SKIP";
            fallback.fontSize = 34;
            fallback.fontStyle = FontStyle.Bold;
            fallback.color = Ink;
            fallback.alignment = TextAnchor.MiddleCenter;
            fallback.raycastTarget = false;
            fallback.enabled = false;
            var drawn = word.gameObject.AddComponent<DrawnText>();
            var drawnSo = new SerializedObject(drawn);
            drawnSo.FindProperty("alphabet").objectReferenceValue = AlphabetSetup.Get();
            drawnSo.FindProperty("capHeight").floatValue = height * 0.4f;
            drawnSo.FindProperty("color").colorValue = Ink;
            drawnSo.FindProperty("alignment").enumValueIndex = (int)DrawnText.Align.Centre;
            drawnSo.FindProperty("fallback").objectReferenceValue = fallback;
            drawnSo.ApplyModifiedPropertiesWithoutUndo();

            var comic = intro.gameObject.AddComponent<IntroComic>();
            var so = new SerializedObject(comic);
            so.FindProperty("pageA").objectReferenceValue = pageA;
            so.FindProperty("pageB").objectReferenceValue = pageB;
            so.FindProperty("group").objectReferenceValue = group;
            so.FindProperty("enterHint").objectReferenceValue = enter;
            so.FindProperty("skipButton").objectReferenceValue = button;
            so.FindProperty("skipLabel").objectReferenceValue = drawn;
            so.ApplyModifiedPropertiesWithoutUndo();
            return intro;
        }

        static Image Page(string name, RectTransform parent)
        {
            RectTransform rect = Rect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
            rect.pivot = new Vector2(0.5f, 0.5f);
            var image = rect.gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            // A soft shadow under the page, as if lying on the grey.
            var shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.3f);
            shadow.effectDistance = new Vector2(8f, -10f);
            rect.gameObject.SetActive(false);
            return image;
        }

        static RectTransform Rect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        static Sprite ImportPage(int number)
        {
            string path = Folder + "Slide" + number + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            // Shown at about a third of their size, so mipmaps keep the thin lines from shimmering.
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.alphaSource = TextureImporterAlphaSource.None;
            importer.alphaIsTransparency = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            importer.SetTextureSettings(settings);
            // Full size (3508 x 2480), so the close-ups stay sharp.
            TextureImporterPlatformSettings platform = importer.GetDefaultPlatformTextureSettings();
            platform.maxTextureSize = 4096;
            importer.SetPlatformTextureSettings(platform);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
