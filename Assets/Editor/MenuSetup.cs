using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// Builds Level1's menus from the team's drawings in Assets/Art/UI/Menus/: the title screen
    /// (Start, Continue, Controls, Exit and the hero leaning in from the right) with its Controls
    /// screen, the pause screen (Continue, Restart, Quit) with the controls window beside it, You Won
    /// (with the run's stats written next to the drawn labels, Play Again, Quit) and You Lost
    /// (Restart, Quit), and the full-screen lives count. Also makes the hearts in the corner bigger
    /// (and removes the old "Lives: 3" label), and adds the pause button in the top-right corner,
    /// the controls hint and the Click sound to the scene's sound list. Replaces
    /// the old plain menus if the drawn ones aren't there yet, and the old fixed picture of the
    /// controls with the changeable keys; adds each of the other pieces only if it's missing.
    ///
    /// Every drawing sits where it does in the artist's mockups: positions below are each PNG's
    /// top-left corner in pixels on its mockup (the 2160 x 1620 title board, or the 1613 x 1456
    /// window drawing), and the PNGs are used at the mockups' scale.
    /// </summary>
    public static class MenuSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";
        const string ArtFolder = "Assets/Art/UI/Menus/";
        const string FontFolder = "Assets/Art/Fonts";

        // The HUD scales from 1920 x 1080. The title board is shown at the screen's height; the
        // windows a bit smaller, and smaller still on the pause screen, which has two side by side.
        const float ReferenceHeight = 1080f;
        static readonly Vector2 TitleBoard = new Vector2(2160f, 1620f);
        static readonly Vector2 Window = new Vector2(1613f, 1456f);
        const float WindowScale = 0.6f;
        const float PauseWindowScale = 0.55f;
        const float PauseWindowGap = 40f;
        // The pause screen's two windows are drawn smaller by this and lowered by PauseWindowDrop, and
        // its stats strip starts PauseStatsTop from the top, so the windows clear the strip on wide
        // screens too (up to 21:9; the HUD matches width and height halfway, so a wider screen is a
        // shorter canvas, and the centred windows rise toward the strip, which keeps to the top).
        const float PauseWindowFit = 0.945f;
        const float PauseWindowDrop = 75f;
        const float PauseStatsTop = 24f;

        // The controls window, in pixels on the window drawing: one row per control, read like a
        // settings list: the drawn word on the left from WordLeft (cut from the artist's controls
        // sheet, Controls.png, at WordScale of its size), then the control's two key boxes (first
        // key, then second) ending at KeyRight. Run left and right each get a row, "Run" followed by
        // LEFT / RIGHT in the drawn capitals. Reset sits under the rows.
        static readonly (KeyBindings.Control control, string word, string detail)[] ControlRows =
        {
            (KeyBindings.Control.RunLeft, "Run", "Left"),
            (KeyBindings.Control.RunRight, "Run", "Right"),
            (KeyBindings.Control.Jump, "Jump", null),
            (KeyBindings.Control.Crouch, "Crouch", null),
            (KeyBindings.Control.Punch, "Punch", null),
            // No drawn words for these yet: written in the drawn capitals instead.
            (KeyBindings.Control.Skate, null, "Skate"),
            (KeyBindings.Control.Eat, null, "Eat"),
            (KeyBindings.Control.Pause, "Pause", null),
        };
        const float RowTop = 150f;
        const float RowStep = 120f;
        const float WordLeft = 190f;
        const float KeyRight = 1430f;
        const float KeyHeight = 106f;
        const float KeyGap = 24f;
        const float WordScale = 0.42f;
        // A whole word written in the drawn capitals (no drawn word for it), about as tall as the drawn words.
        const float WordCapHeight = 58f;
        const float DetailCapHeight = 50f;
        const float DetailGap = 26f;
        const float PromptY = 1130f;
        const float ResetY = 1278f;
        const float SmallButtonScale = 0.42f;
        // Key.png's frame, kept unstretched when a key box widens (left, bottom, right, top).
        static readonly Vector4 KeyFrame = new Vector4(120f, 97f, 116f, 140f);

        // The hearts in the corner, times their first size (their top is HeartsTop below the
        // canvas top, set by HudSetup), and the lives count under them (canvas units).
        const float HeartsScale = 1.6f;
        const float HeartsTop = 30f;
        const float LivesCountLeft = 48f;
        const float LivesCountTop = 168f;
        const float LivesCountHeight = 66f;
        // The lives screen, in canvas units (1080 high).
        const float LivesHeroHeight = 520f;
        const float LivesNumberHeight = 330f;
        const float LivesTimesScale = 0.9f;

        static readonly Color TitleBackground = new Color32(187, 187, 187, 255);
        static readonly Color Dim = new Color(0.17f, 0.17f, 0.2f, 0.6f);
        static readonly Color Ink = new Color(0.1f, 0.1f, 0.1f);

        static Font font;

        [MenuItem("Tools/NoRegRats/Set Up Menus")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            Transform hud = GameObject.Find("HUD").transform;
            if (hud.Find("Lose Screen") == null)
            {
                foreach (string old in new[] { "Title Menu", "Pause Menu", "Win Screen" })
                    for (Transform menu = hud.Find(old); menu != null; menu = hud.Find(old))
                        Object.DestroyImmediate(menu.gameObject);
                var playerHealth = Object.FindAnyObjectByType<PlayerMovement>().GetComponent<Health>();
                Build(hud, playerHealth);
            }
            HeartsOnly(hud);
            BuildLivesScreen(hud);
            AddLivesCount(hud);
            BuildPauseButton(hud);
            RemoveControlsHint(hud);
            BuildKeyControls(hud);
            AddPauseStats(hud);
            FitPauseLayout(hud);
            RemoveAnalyticsLink(hud);
            AddClickSound();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("MenuSetup: done.");
        }

        /// <summary>The title, pause, won and lost screens, drawn over everything else on the HUD.</summary>
        internal static void Build(Transform hud, Health playerHealth)
        {
            font = FindFont();
            BuildWin(hud, playerHealth);
            BuildLose(hud);
            BuildPause(hud);
            BuildTitle(hud);
            foreach (string menu in new[] { "Win Screen", "Lose Screen", "Pause Menu", "Title Menu" })
                hud.Find(menu).SetAsLastSibling();
        }

        /// <summary>
        /// The top-left corner: the hearts, HeartsScale times their old size, with the lives count
        /// (AddLivesCount) under them; the old "Lives: 3" label is removed, and the "+1 heart!"
        /// popup sits under the lives count at about its old text size.
        /// </summary>
        internal static void HeartsOnly(Transform hud)
        {
            Transform oldLabel = hud.Find("Lives");
            if (oldLabel != null)
                Object.DestroyImmediate(oldLabel.gameObject);
            Transform hearts = hud.Find("Hearts");
            hearts.localScale = Vector3.one * HeartsScale;
            var popup = (RectTransform)hearts.Find("Bonus Popup");
            if (popup != null)
            {
                // Its top 15 below the lives count, or below the cheese count under it (ItemSetup).
                float under = LivesCountTop + LivesCountHeight + 15f;
                if (hud.Find("Cheese Count") != null)
                    under += LivesCountHeight + 10f;
                popup.anchoredPosition = new Vector2(0f, -(under - HeartsTop) / HeartsScale);
                popup.localScale = Vector3.one * (1.2f / HeartsScale);
            }
        }

        /// <summary>
        /// The full-screen lives count (LivesScreen): the hero, "×" and the number, drawn from the
        /// artist's strokes, on the title's grey. Above the HUD and the other screens, under the title.
        /// </summary>
        internal static void BuildLivesScreen(Transform hud)
        {
            if (hud.Find("Lives Screen") != null)
                return;
            GameObject panel = FullScreen("Lives Screen", hud, TitleBackground);
            panel.AddComponent<CanvasGroup>();

            Sprite heroArt = Art("Lives/Hero");
            Sprite timesArt = Art("Lives/Times");
            Sprite strikeArt = Art("Lives/Strike");
            Sprite[] numbers = { Art("Lives/One"), Art("Lives/Two"), Art("Lives/Three") };

            // Hero, gap, ×, gap, number box: laid out left to right, centred as a group.
            Vector2 hero = heroArt.rect.size * (LivesHeroHeight / heroArt.rect.height);
            Vector2 times = timesArt.rect.size * LivesTimesScale;
            float number = 0f;
            foreach (Sprite n in numbers)
                number = Mathf.Max(number, n.rect.width);
            Vector2 numberBox = new Vector2(number * LivesNumberHeight / numbers[2].rect.height, LivesNumberHeight);
            float width = hero.x + 70f + times.x + 50f + numberBox.x;
            float x = -width * 0.5f;
            Picture(Rect("Hero", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(x + hero.x * 0.5f, 0f), hero, new Vector2(0.5f, 0.5f)), heroArt);
            x += hero.x + 70f;
            Image timesImage = Picture(Rect("Times", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(x + times.x * 0.5f, -20f), times, new Vector2(0.5f, 0.5f)), timesArt);
            timesImage.color = Ink;
            x += times.x + 50f;
            Vector2 numberCentre = new Vector2(x + numberBox.x * 0.5f, 0f);
            Image oldNumber = Picture(Rect("Old Number", panel.transform, new Vector2(0.5f, 0.5f), numberCentre, numberBox, new Vector2(0.5f, 0.5f)), numbers[2]);
            Image newNumber = Picture(Rect("Number", panel.transform, new Vector2(0.5f, 0.5f), numberCentre, numberBox, new Vector2(0.5f, 0.5f)), numbers[2]);
            Vector2 strikeSize = strikeArt.rect.size * (LivesNumberHeight * 1.15f / strikeArt.rect.height);
            Image strike = Picture(Rect("Strike", panel.transform, new Vector2(0.5f, 0.5f), numberCentre, strikeSize, new Vector2(0.5f, 0.5f)), strikeArt);
            // Drawn on from the top, like a pen stroke.
            strike.type = Image.Type.Filled;
            strike.fillMethod = Image.FillMethod.Vertical;
            strike.fillOrigin = (int)Image.OriginVertical.Top;

            var screen = Get<LivesScreen>(hud);
            SetObject(screen, "panel", panel);
            SetObject(screen, "digit", newNumber);
            SetObject(screen, "oldDigit", oldNumber);
            SetObject(screen, "strike", strike);
            var serialized = new SerializedObject(screen);
            SerializedProperty list = serialized.FindProperty("numbers");
            list.arraySize = numbers.Length;
            for (int i = 0; i < numbers.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = numbers[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Transform title = hud.Find("Title Menu");
            panel.transform.SetSiblingIndex(title != null ? title.GetSiblingIndex() : hud.childCount - 1);
        }

        /// <summary>
        /// The lives count under the hearts ("× 3", the lives screen's drawings made small), which
        /// the lives screen's "× 3" flies into, and the lives screen's links to it and to its own
        /// hero and "×". Only added if it isn't there yet.
        /// </summary>
        internal static void AddLivesCount(Transform hud)
        {
            Transform existing = hud.Find("Lives Count");
            if (existing != null)
            {
                PaperEdge(existing);
                return;
            }
            Sprite timesArt = Art("Lives/Times");
            Sprite[] numbers = { Art("Lives/One"), Art("Lives/Two"), Art("Lives/Three") };
            // The lives screen's proportions, LivesCountHeight high instead of LivesNumberHeight.
            float k = LivesCountHeight / LivesNumberHeight;
            Vector2 times = timesArt.rect.size * LivesTimesScale * k;
            float number = 0f;
            foreach (Sprite n in numbers)
                number = Mathf.Max(number, n.rect.width);
            Vector2 numberBox = new Vector2(number * LivesNumberHeight / numbers[2].rect.height * k, LivesCountHeight);
            float gap = 50f * k;

            RectTransform count = Rect("Lives Count", hud, new Vector2(0f, 1f), new Vector2(LivesCountLeft, -LivesCountTop), new Vector2(times.x + gap + numberBox.x, LivesCountHeight), new Vector2(0f, 1f));
            Image timesImage = Picture(Rect("Times", count, new Vector2(0f, 0.5f), new Vector2(times.x * 0.5f, -20f * k), times, new Vector2(0.5f, 0.5f)), timesArt);
            timesImage.color = Ink;
            timesImage.raycastTarget = false;
            Image digit = Picture(Rect("Number", count, new Vector2(0f, 0.5f), new Vector2(times.x + gap + numberBox.x * 0.5f, 0f), numberBox, new Vector2(0.5f, 0.5f)), numbers[2]);
            digit.color = Ink;
            digit.raycastTarget = false;
            // With the HUD, under the menus and the lives screen.
            count.SetSiblingIndex(hud.Find("Hearts").GetSiblingIndex() + 1);
            PaperEdge(count);

            var screen = Get<LivesScreen>(hud);
            Transform panel = hud.Find("Lives Screen");
            SetObject(screen, "hero", panel.Find("Hero"));
            SetObject(screen, "times", panel.Find("Times"));
            SetObject(screen, "cornerCount", count.gameObject);
            SetObject(screen, "cornerTimes", timesImage.rectTransform);
            SetObject(screen, "cornerDigit", digit);
        }

        // A pale paper-coloured edge round the lives count's ink, so it reads over the dark rock and
        // the level's dark edges as well as over the sky.
        static void PaperEdge(Transform count)
        {
            foreach (Image image in count.GetComponentsInChildren<Image>(true))
            {
                if (image.TryGetComponent(out Outline _))
                    continue;
                var edge = image.gameObject.AddComponent<Outline>();
                edge.effectColor = new Color(0.96f, 0.95f, 0.9f, 0.9f);
                edge.effectDistance = new Vector2(3f, -3f);
            }
        }

        /// <summary>
        /// Sizes and places the pause screen's windows and stats strip (see PauseWindowFit), so the
        /// strip never covers the controls window's top row.
        /// </summary>
        internal static void FitPauseLayout(Transform hud)
        {
            Transform pause = hud.Find("Pause Menu");
            if (pause == null)
                return;
            float halfStep = (Window.x * PauseWindowScale * PauseWindowFit + PauseWindowGap) * 0.5f;
            foreach ((string name, float side) in new[] { ("Window", -1f), ("Controls", 1f) })
            {
                var window = (RectTransform)pause.Find(name);
                if (window == null)
                    continue;
                window.localScale = Vector3.one * PauseWindowFit;
                window.anchoredPosition = new Vector2(side * halfStep, -PauseWindowDrop);
            }
            var stats = (RectTransform)pause.Find("Stats");
            if (stats != null)
                stats.anchoredPosition = new Vector2(stats.anchoredPosition.x, -PauseStatsTop);
        }

        /// <summary>
        /// The stats strip across the top of the pause screen (PauseStats): the artist's ATK, HP and
        /// ITEMS labels, the values in the drawn capitals, the item icons; on paper inside the drawn
        /// box frame, so the black ink reads over the dimmed game. Only added if it isn't there yet.
        /// </summary>
        internal static void AddPauseStats(Transform hud)
        {
            Transform pause = hud.Find("Pause Menu");
            if (pause == null || pause.Find("Stats") != null)
                return;
            const float width = 1300f, height = 120f, labelHeight = 70f, cap = 46f, icon = 70f;
            DrawnAlphabet alphabet = AlphabetSetup.Get();
            RectTransform strip = Rect("Stats", pause, new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(width, height), new Vector2(0.5f, 1f));
            var paper = strip.gameObject.AddComponent<Image>();
            paper.color = new Color(0.96f, 0.95f, 0.9f, 0.96f);
            paper.raycastTarget = false;
            Sprite keyArt = KeyArt();
            Image frame = Picture(Rect("Frame", strip, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f)), keyArt);
            frame.rectTransform.anchorMin = Vector2.zero;
            frame.rectTransform.anchorMax = Vector2.one;
            frame.rectTransform.offsetMin = new Vector2(-10f, -10f);
            frame.rectTransform.offsetMax = new Vector2(10f, 10f);
            frame.preserveAspect = false;
            frame.type = Image.Type.Sliced;
            float referencePixelsPerUnit = hud.GetComponent<CanvasScaler>().referencePixelsPerUnit;
            frame.pixelsPerUnitMultiplier = referencePixelsPerUnit / keyArt.pixelsPerUnit * keyArt.rect.height / (height * 1.15f);

            float x = 40f;
            RectTransform Label(string art)
            {
                Sprite sprite = Art("Stats/" + art);
                float w = sprite.rect.width * labelHeight / sprite.rect.height;
                Image image = Picture(Rect(art, strip, new Vector2(0f, 0.5f), new Vector2(x + w * 0.5f, 0f), new Vector2(w, labelHeight), new Vector2(0.5f, 0.5f)), sprite);
                x += w + 14f;
                return image.rectTransform;
            }
            DrawnText Value(string name, float w)
            {
                RectTransform rect = Rect(name, strip, new Vector2(0f, 0.5f), new Vector2(x, 0f), new Vector2(w, height), new Vector2(0f, 0.5f));
                var text = rect.gameObject.AddComponent<DrawnText>();
                text.Configure(alphabet, cap, Ink, DrawnText.Align.Left);
                x += w;
                return text;
            }
            RectTransform Icon(string name, string path)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                float w = sprite.rect.width * icon / sprite.rect.height;
                return Picture(Rect(name, strip, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(w, icon), new Vector2(0.5f, 0.5f)), sprite).rectTransform;
            }

            Label("Atk");
            DrawnText attack = Value("Attack", 110f);
            Label("Hp");
            DrawnText health = Value("Health", 190f);
            Label("Items");
            float itemsLeft = x;
            DrawnText none = Value("None", 200f);
            none.SetText("NONE");
            var stats = strip.gameObject.AddComponent<PauseStats>();
            var so = new SerializedObject(stats);
            so.FindProperty("attackValue").objectReferenceValue = attack;
            so.FindProperty("healthValue").objectReferenceValue = health;
            so.FindProperty("itemsLeft").floatValue = itemsLeft;
            so.FindProperty("knucklesIcon").objectReferenceValue = Icon("Knuckles", "Assets/Art/Items/BrassKnuckles.png");
            so.FindProperty("skateboardIcon").objectReferenceValue = Icon("Skateboard", "Assets/Art/Items/Skateboard.png");
            so.FindProperty("cheeseIcon").objectReferenceValue = Icon("Cheese", "Assets/Art/Items/Cheese.png");
            x = itemsLeft;
            so.FindProperty("cheeseCount").objectReferenceValue = Value("Cheese Count", 120f);
            so.FindProperty("none").objectReferenceValue = none;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Removes the title's old "Playtest data" link (it opened the run logs' folder for the
        /// showcase; the logs are still written, see RunLog).
        /// </summary>
        internal static void RemoveAnalyticsLink(Transform hud)
        {
            Transform link = hud.Find("Title Menu/Playtest Data");
            if (link != null)
                Object.DestroyImmediate(link.gameObject);
        }

        /// <summary>A drawn pause button in the top-right corner, opening the pause menu during play.</summary>
        internal static void BuildPauseButton(Transform hud)
        {
            if (hud.Find("Pause Button") != null)
                return;
            Sprite sprite = Art("PauseButton");
            // 40 px in from the right and 25 down, placed by its centre so it grows and tilts about its middle.
            RectTransform rect = Rect("Pause Button", hud, new Vector2(1f, 1f), new Vector2(-95f, -80f), new Vector2(110f, 110f), new Vector2(0.5f, 0.5f));
            Image image = Picture(rect, sprite);
            image.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.highlightedColor = colors.selectedColor = new Color(1f, 0.95f, 0.78f);
            colors.pressedColor = new Color(0.9f, 0.84f, 0.68f);
            button.colors = colors;
            // Never selected, so Space (attack, and the UI's submit) can't press it during play.
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var feedback = rect.gameObject.AddComponent<MenuButtonFeedback>();
            var serialized = new SerializedObject(feedback);
            serialized.FindProperty("selectOnHover").boolValue = false;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            // With the HUD, under the menus.
            rect.SetSiblingIndex(hud.Find("Hearts").GetSiblingIndex() + 1);
            SetObject(Get<PauseMenu>(hud), "pauseButton", button);
        }

        /// <summary>
        /// The controls card that used to sit in the bottom-left corner at the start; the controls
        /// are painted on the start wall now (StartWallSetup).
        /// </summary>
        internal static void RemoveControlsHint(Transform hud)
        {
            Transform hint = hud.Find("Controls Hint");
            if (hint != null)
                Object.DestroyImmediate(hint.gameObject);
        }

        /// <summary>
        /// Changeable keys: the title's Controls button and Controls screen, and the key boxes in
        /// the pause screen's controls window, in place of the old fixed picture of the controls.
        /// Each part is only added if it isn't there yet.
        /// </summary>
        internal static void BuildKeyControls(Transform hud)
        {
            font = FindFont();
            Transform title = hud.Find("Title Menu");
            if (title != null && title.Find("Board/Controls") == null)
                AddTitleControls(hud, title);
            Transform window = hud.Find("Pause Menu/Controls");
            Transform oldPicture = window != null ? window.Find("Keys") : null;
            if (oldPicture != null && oldPicture.TryGetComponent(out Image _))
            {
                Object.DestroyImmediate(oldPicture.gameObject);
                ControlsRows((RectTransform)window, PauseWindowScale);
            }
            AddSecondKeys(hud);
            UseDrawnKeyNames(hud);
        }

        /// <summary>
        /// Controls windows in an older layout are rebuilt as they are now (word on the left, then
        /// two key boxes): those built before controls had two keys (one row for Run with A and D),
        /// and those with the drawn arrow between the keys and the word. Windows already in the
        /// current layout are left alone.
        /// </summary>
        static void AddSecondKeys(Transform hud)
        {
            bool oneKey = !hud.GetComponentsInChildren<KeyButton>(true).Any(key => key.Slot > 0);
            foreach ((string path, float scale) in new[] { ("Title Menu/Controls Screen/Window", WindowScale), ("Pause Menu/Controls", PauseWindowScale) })
            {
                Transform window = hud.Find(path);
                bool noSkate = window != null && !window.GetComponentsInChildren<KeyButton>(true).Any(key => key.Control == KeyBindings.Control.Skate);
                if (window != null && (oneKey || noSkate || window.Find("Keys/Arrow") != null))
                    RebuildRows(window, scale);
            }
        }

        static void RebuildRows(Transform window, float s)
        {
            if (window == null)
                return;
            Transform old = window.Find("Keys");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);
            ControlsRows((RectTransform)window, s);
        }

        /// <summary>
        /// Key names in the hand-drawn capitals (DrawnText) on every key box that doesn't have them
        /// yet; the plain-font label stays as the fallback for characters the alphabet lacks.
        /// </summary>
        internal static void UseDrawnKeyNames(Transform hud)
        {
            DrawnAlphabet alphabet = AlphabetSetup.Get();
            foreach (KeyButton key in hud.GetComponentsInChildren<KeyButton>(true))
            {
                var so = new SerializedObject(key);
                if (so.FindProperty("drawnLabel").objectReferenceValue != null)
                    continue;
                var label = (Text)so.FindProperty("label").objectReferenceValue;
                so.FindProperty("drawnLabel").objectReferenceValue = AddDrawnLabel(label, alphabet, ((RectTransform)key.transform).sizeDelta.y);
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        static DrawnText AddDrawnLabel(Text label, DrawnAlphabet alphabet, float boxHeight)
        {
            var drawn = label.gameObject.AddComponent<DrawnText>();
            var so = new SerializedObject(drawn);
            so.FindProperty("alphabet").objectReferenceValue = alphabet;
            so.FindProperty("capHeight").floatValue = boxHeight * 0.4f;
            so.FindProperty("color").colorValue = Ink;
            so.FindProperty("alignment").enumValueIndex = (int)DrawnText.Align.Centre;
            so.FindProperty("fallback").objectReferenceValue = label;
            so.ApplyModifiedPropertiesWithoutUndo();
            return drawn;
        }

        // The title's buttons move to make room for Controls (between Continue and Exit, zig-zagging
        // like the others), and its Controls screen goes over the title.
        static void AddTitleControls(Transform hud, Transform title)
        {
            float k = ReferenceHeight / TitleBoard.y;
            var board = (RectTransform)title.Find("Board");
            MovePiece(board.Find("Start"), new Vector2(120f, 400f), k);
            MovePiece(board.Find("Continue"), new Vector2(680f, 640f), k);
            MovePiece(board.Find("Exit"), new Vector2(700f, 1100f), k);
            Button controls = ButtonPiece("Controls", board, Art("Title/Controls"), new Vector2(150f, 890f), k);
            controls.transform.SetSiblingIndex(board.Find("Exit").GetSiblingIndex());

            GameObject screen = FullScreen("Controls Screen", title, TitleBackground);
            float s = WindowScale;
            RectTransform window = Board("Window", screen.transform, Window * s, new Vector2(0f, 80f));
            Piece("Back", window, Art("Window"), Vector2.zero, s);
            ControlsRows(window, s);
            Sprite returnArt = Art("Controls/Return");
            RectTransform back = Rect("Return", screen.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -448f), returnArt.rect.size * 0.3f, new Vector2(0.5f, 0.5f));
            Button returnButton = MakeButton(Picture(back, returnArt), Navigation.Mode.Automatic);

            var menu = Get<TitleMenu>(hud);
            SetObject(menu, "controlsButton", controls);
            SetObject(menu, "controlsPanel", screen);
            SetObject(menu, "returnButton", returnButton);
        }

        static void MovePiece(Transform piece, Vector2 topLeft, float scale)
        {
            var rect = (RectTransform)piece;
            rect.anchoredPosition = new Vector2(topLeft.x * scale + rect.sizeDelta.x * 0.5f, -(topLeft.y * scale + rect.sizeDelta.y * 0.5f));
        }

        /// <summary>
        /// The rows of the controls window, at scale s of the window drawing: the word, then the key
        /// boxes (buttons that wait for a new key), with the "press a key" line and Reset under them.
        /// </summary>
        static RectTransform ControlsRows(RectTransform window, float s)
        {
            RectTransform sheet = Rect("Keys", window, new Vector2(0.5f, 0.5f), Vector2.zero, Window * s, new Vector2(0.5f, 0.5f));
            Sprite keyArt = KeyArt();
            DrawnAlphabet alphabet = AlphabetSetup.Get();
            float referencePixelsPerUnit = window.GetComponentInParent<CanvasScaler>().referencePixelsPerUnit;
            float top = RowTop;

            for (int row = 0; row < ControlRows.Length; row++)
            {
                (KeyBindings.Control control, string word, string detail) = ControlRows[row];
                float y = top + row * RowStep;
                // The second key's box ends at KeyRight; the first key's sits to its left.
                RectTransform rightBox = null;
                for (int slot = KeyBindings.SlotCount - 1; slot >= 0; slot--)
                {
                    RectTransform box = KeyBox(sheet, control, slot, keyArt, new Vector2(KeyRight, y), s, referencePixelsPerUnit, alphabet);
                    if (rightBox != null)
                    {
                        var serialized = new SerializedObject(box.GetComponent<KeyButton>());
                        serialized.FindProperty("leftOf").objectReferenceValue = rightBox;
                        serialized.FindProperty("gap").floatValue = KeyGap * s;
                        serialized.ApplyModifiedPropertiesWithoutUndo();
                    }
                    rightBox = box;
                }
                Vector2 wordSize = Vector2.zero;
                if (word != null)
                {
                    Sprite wordArt = Art("Controls/" + word);
                    wordSize = wordArt.rect.size * WordScale;
                    // A little high, as the words' tails (J, P) hang below the line.
                    AtCentre(word, sheet, wordArt, new Vector2(WordLeft + wordSize.x * 0.5f, y - wordSize.y * 0.05f), WordScale, s);
                }
                if (detail != null)
                {
                    // "Left" / "Right" after "Run", or the whole word when there's no drawn one, in
                    // the drawn capitals, written once here.
                    float left = word != null ? WordLeft + wordSize.x + DetailGap : WordLeft;
                    float cap = word != null ? DetailCapHeight : WordCapHeight;
                    RectTransform line = Rect(word != null ? "Direction" : detail, sheet, new Vector2(0f, 1f), new Vector2(left * s, -y * s), new Vector2(500f * s, cap * 2f * s), new Vector2(0f, 0.5f));
                    var drawn = line.gameObject.AddComponent<DrawnText>();
                    var so = new SerializedObject(drawn);
                    so.FindProperty("alphabet").objectReferenceValue = alphabet;
                    so.FindProperty("capHeight").floatValue = cap * s;
                    so.FindProperty("color").colorValue = Ink;
                    so.FindProperty("alignment").enumValueIndex = (int)DrawnText.Align.Left;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    drawn.SetText(detail);
                }
            }

            Text prompt = Label("Prompt", sheet, "", Mathf.RoundToInt(46f * s), Ink, TextAnchor.MiddleCenter);
            prompt.fontStyle = FontStyle.Bold;
            Place(prompt.rectTransform, new Vector2(0f, 1f), new Vector2(Window.x * 0.5f * s, -PromptY * s), new Vector2(Window.x * s, 70f * s), new Vector2(0.5f, 0.5f));
            Image reset = AtCentre("Reset", sheet, Art("Controls/Reset"), new Vector2(Window.x * 0.5f, ResetY), SmallButtonScale, s);
            Button resetButton = MakeButton(reset, Navigation.Mode.Automatic);

            var controlsSheet = sheet.gameObject.AddComponent<ControlsSheet>();
            SetObject(controlsSheet, "prompt", prompt);
            SetObject(controlsSheet, "resetButton", resetButton);
            return sheet;
        }

        // A key box for one of a control's keys (slot): the drawn START frame stretched to fit the
        // key's name (in the drawn capitals), right edge at rightMiddle.
        static RectTransform KeyBox(RectTransform sheet, KeyBindings.Control control, int slot, Sprite art, Vector2 rightMiddle, float s, float referencePixelsPerUnit, DrawnAlphabet alphabet)
        {
            float height = KeyHeight * s;
            RectTransform box = Rect($"{control} {slot + 1}", sheet, new Vector2(0f, 1f), new Vector2(rightMiddle.x * s, -rightMiddle.y * s), new Vector2(height * 1.25f, height), new Vector2(1f, 0.5f));
            Image image = Picture(box, art);
            image.preserveAspect = false;
            image.type = Image.Type.Sliced;
            // The frame drawn at the box's height, as if the whole drawing were scaled to it.
            image.pixelsPerUnitMultiplier = referencePixelsPerUnit / art.pixelsPerUnit * art.rect.height / height;

            Text label = Label("Key", box, "", Mathf.RoundToInt(KeyHeight * 0.55f * s), Ink, TextAnchor.MiddleCenter);
            label.fontStyle = FontStyle.Bold;
            Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -height * 0.03f), Vector2.zero, new Vector2(0.5f, 0.5f));
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            // Thickens the letters towards the drawn words' brush weight.
            var outline = label.gameObject.AddComponent<Outline>();
            outline.effectColor = Ink;
            outline.effectDistance = new Vector2(1f, -1f) * Mathf.Max(0.8f, 2f * s);

            var key = box.gameObject.AddComponent<KeyButton>();
            var serialized = new SerializedObject(key);
            serialized.FindProperty("control").intValue = (int)control;
            serialized.FindProperty("slot").intValue = slot;
            serialized.FindProperty("label").objectReferenceValue = label;
            serialized.FindProperty("drawnLabel").objectReferenceValue = AddDrawnLabel(label, alphabet, height);
            serialized.FindProperty("minWidth").floatValue = height * 1.25f;
            serialized.FindProperty("padding").floatValue = height * 0.75f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            MakeButton(image, Navigation.Mode.Automatic);
            return box;
        }

        static Sprite KeyArt()
        {
            Sprite art = Art("Controls/Key");
            var importer = (TextureImporter)AssetImporter.GetAtPath(ArtFolder + "Controls/Key.png");
            if (importer.spriteBorder != KeyFrame)
            {
                importer.spriteBorder = KeyFrame;
                importer.SaveAndReimport();
                art = AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + "Controls/Key.png");
            }
            return art;
        }

        // A drawing placed by its centre, in pixels on the window drawing, at artScale of its size.
        static Image AtCentre(string name, RectTransform sheet, Sprite sprite, Vector2 centre, float artScale, float s) =>
            Picture(Rect(name, sheet, new Vector2(0f, 1f), new Vector2(centre.x * s, -centre.y * s), sprite.rect.size * artScale * s, new Vector2(0.5f, 0.5f)), sprite);

        // --- Screens ---

        static void BuildTitle(Transform hud)
        {
            GameObject panel = FullScreen("Title Menu", hud, TitleBackground);
            float k = ReferenceHeight / TitleBoard.y;
            RectTransform board = Board("Board", panel.transform, TitleBoard * k, Vector2.zero);
            Piece("Title", board, Art("Title/Title"), new Vector2(148f, 124f), k);
            Button start = ButtonPiece("Start", board, Art("Title/Start"), new Vector2(120f, 379f), k);
            Button resume = ButtonPiece("Continue", board, Art("Title/Continue"), new Vector2(628f, 749f), k);
            Button exit = ButtonPiece("Exit", board, Art("Title/Exit"), new Vector2(233f, 1044f), k);

            // The hero leans in from the right edge of the screen, cut off by it as in the drawing
            // (the PNG runs 37 px past the board's edge), whatever the screen's width.
            Sprite heroSprite = Art("Title/Character");
            RectTransform hero = Rect("Character", panel.transform, new Vector2(1f, 0f), new Vector2(37f * k, 0f), heroSprite.rect.size * k, new Vector2(1f, 0f));
            Picture(hero, heroSprite);

            var menu = Get<TitleMenu>(hud);
            SetObject(menu, "panel", panel);
            SetObject(menu, "startButton", start);
            SetObject(menu, "continueButton", resume);
            SetObject(menu, "exitButton", exit);
        }

        static void BuildPause(Transform hud)
        {
            GameObject panel = FullScreen("Pause Menu", hud, Dim);
            float s = PauseWindowScale;
            float offset = (Window.x * s + PauseWindowGap) * 0.5f;

            RectTransform window = Board("Window", panel.transform, Window * s, new Vector2(-offset, 0f));
            Piece("Back", window, Art("Window"), Vector2.zero, s);
            Button resume = ButtonPiece("Continue", window, Art("Paused/Continue"), new Vector2(411f, 185f), s);
            Button restart = ButtonPiece("Restart", window, Art("Restart"), new Vector2(419f, 507f), s);
            Button quit = ButtonPiece("Quit", window, Art("Quit"), new Vector2(382f, 869f), s);

            RectTransform controls = Board("Controls", panel.transform, Window * s, new Vector2(offset, 0f));
            Piece("Back", controls, Art("Window"), Vector2.zero, s);
            ControlsRows(controls, s);

            var menu = Get<PauseMenu>(hud);
            SetObject(menu, "panel", panel);
            SetObject(menu, "continueButton", resume);
            SetObject(menu, "restartButton", restart);
            SetObject(menu, "quitButton", quit);
        }

        static void BuildWin(Transform hud, Health playerHealth)
        {
            GameObject panel = FullScreen("Win Screen", hud, Dim);
            float s = WindowScale;
            RectTransform window = Board("Window", panel.transform, Window * s, Vector2.zero);
            Piece("Back", window, Art("Window"), Vector2.zero, s);
            Piece("Title", window, Art("YouWon/YouWon"), new Vector2(224f, 140f), s);
            Piece("Stats", window, Art("YouWon/Stats"), new Vector2(284f, 446f), s);
            // Each value starts just right of its label's colon, on the label's middle line.
            Text time = Value("Time", window, new Vector2(840f, 590f), s);
            Text deaths = Value("Deaths", window, new Vector2(835f, 692f), s);
            Text hearts = Value("Hearts Left", window, new Vector2(1000f, 802f), s);
            Button again = ButtonPiece("Play Again", window, Art("YouWon/PlayAgain"), new Vector2(538f, 895f), s);
            Button quit = ButtonPiece("Quit", window, Art("YouWon/Quit"), new Vector2(503f, 1047f), s);

            var screen = Get<WinScreen>(hud);
            SetObject(screen, "panel", panel);
            SetObject(screen, "timeValue", time);
            SetObject(screen, "deathsValue", deaths);
            SetObject(screen, "heartsValue", hearts);
            SetObject(screen, "playAgainButton", again);
            SetObject(screen, "quitButton", quit);
            SetObject(screen, "playerHealth", playerHealth);
        }

        static void BuildLose(Transform hud)
        {
            GameObject panel = FullScreen("Lose Screen", hud, Dim);
            float s = WindowScale;
            RectTransform window = Board("Window", panel.transform, Window * s, Vector2.zero);
            Piece("Back", window, Art("Window"), Vector2.zero, s);
            Piece("Title", window, Art("YouLost/YouLost"), new Vector2(359f, 196f), s);
            Button restart = ButtonPiece("Restart", window, Art("Restart"), new Vector2(408f, 501f), s);
            Button quit = ButtonPiece("Quit", window, Art("Quit"), new Vector2(386f, 842f), s);

            var screen = Get<LoseScreen>(hud);
            SetObject(screen, "panel", panel);
            SetObject(screen, "restartButton", restart);
            SetObject(screen, "quitButton", quit);
        }

        static void AddClickSound()
        {
            var sfx = Object.FindAnyObjectByType<Sfx>();
            if (sfx == null)
                return;
            var serialized = new SerializedObject(sfx);
            SerializedProperty sounds = serialized.FindProperty("sounds");
            for (int i = 0; i < sounds.arraySize; i++)
                if (sounds.GetArrayElementAtIndex(i).FindPropertyRelative("sound").intValue == (int)Sfx.Sound.Click)
                    return;
            sounds.arraySize++;
            SerializedProperty entry = sounds.GetArrayElementAtIndex(sounds.arraySize - 1);
            entry.FindPropertyRelative("sound").intValue = (int)Sfx.Sound.Click;
            entry.FindPropertyRelative("clips").arraySize = 0;
            entry.FindPropertyRelative("volume").floatValue = 0.6f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // --- Pieces ---

        // A full-screen panel that also blocks clicks to anything behind it.
        static GameObject FullScreen(string name, Transform hud, Color color)
        {
            RectTransform rect = Rect(name, hud, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.gameObject.AddComponent<Image>().color = color;
            return rect.gameObject;
        }

        // An area the size of a mockup (already scaled), centred on the screen plus an offset.
        static RectTransform Board(string name, Transform parent, Vector2 size, Vector2 offset) =>
            Rect(name, parent, new Vector2(0.5f, 0.5f), offset, size, new Vector2(0.5f, 0.5f));

        // A drawing placed by its top-left corner on the board, in mockup pixels. Pivoted at its
        // centre so buttons grow and tilt about their middle.
        static Image Piece(string name, RectTransform board, Sprite sprite, Vector2 topLeft, float scale)
        {
            Vector2 size = sprite.rect.size * scale;
            var position = new Vector2(topLeft.x * scale + size.x * 0.5f, -(topLeft.y * scale + size.y * 0.5f));
            return Picture(Rect(name, board, new Vector2(0f, 1f), position, size, new Vector2(0.5f, 0.5f)), sprite);
        }

        static Image Picture(RectTransform rect, Sprite sprite)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        static Button ButtonPiece(string name, RectTransform board, Sprite sprite, Vector2 topLeft, float scale) =>
            MakeButton(Piece(name, board, sprite, topLeft, scale), Navigation.Mode.Vertical);

        // Up / down only on the menus (skipping buttons that can't be used, like Continue with no
        // run); any direction on the controls window, where keys sit side by side.
        static Button MakeButton(Image image, Navigation.Mode navigation)
        {
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = colors.selectedColor = new Color(1f, 0.95f, 0.78f);
            colors.pressedColor = new Color(0.9f, 0.84f, 0.68f);
            colors.disabledColor = new Color(1f, 1f, 1f, 0.35f);
            button.colors = colors;
            button.navigation = new Navigation { mode = navigation };
            image.gameObject.AddComponent<MenuButtonFeedback>();
            return button;
        }

        // A stat written in the window: left-aligned, centred on a mockup line, sized to the
        // drawn labels' letters.
        static Text Value(string name, RectTransform window, Vector2 leftMiddle, float scale)
        {
            Text label = Label(name, window, "", Mathf.RoundToInt(80f * scale), Ink, TextAnchor.MiddleLeft);
            label.fontStyle = FontStyle.Bold;
            Place(label.rectTransform, new Vector2(0f, 1f), new Vector2(leftMiddle.x * scale, -leftMiddle.y * scale),
                new Vector2((Window.x - leftMiddle.x - 100f) * scale, 110f * scale), new Vector2(0f, 0.5f));
            return label;
        }

        static Text Label(string name, Transform parent, string text, int size, Color color, TextAnchor alignment)
        {
            RectTransform rect = Rect(name, parent, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400f, 60f), new Vector2(0.5f, 0.5f));
            var label = rect.gameObject.AddComponent<Text>();
            label.font = font;
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = alignment;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            return label;
        }

        static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Vector2 pivot)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            Place(rect, anchor, position, size, pivot);
            return rect;
        }

        static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size, Vector2 pivot)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        static T Get<T>(Transform hud) where T : Component =>
            hud.TryGetComponent(out T component) ? component : hud.gameObject.AddComponent<T>();

        static void SetObject(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static Font FindFont()
        {
            if (AssetDatabase.IsValidFolder(FontFolder))
                foreach (string guid in AssetDatabase.FindAssets("t:Font", new[] { FontFolder }))
                    return AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(guid));
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        // Menu drawings are shown big, so they keep up to 2048 px (Assets/Art's default is 512).
        static Sprite Art(string name)
        {
            string path = ArtFolder + name + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            // Reimported only when a setting is off: reimporting every drawing on every run made
            // the tool slow and rewrote the .meta files for nothing.
            bool ready = importer.textureType == TextureImporterType.Sprite
                && importer.spriteImportMode == SpriteImportMode.Single
                && importer.maxTextureSize == 2048
                && !importer.mipmapEnabled
                && importer.alphaIsTransparency
                && settings.spriteAlignment == (int)SpriteAlignment.Center;
            if (!ready)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.maxTextureSize = 2048;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)SpriteAlignment.Center;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
