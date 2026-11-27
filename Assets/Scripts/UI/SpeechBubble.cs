using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// The speech bubble, drawn in the artist's dry-brush ink: a smooth bubble for calm lines, a
    /// spiky one for shouts, the tail pointing at the speaker's head, the line written in the
    /// hand-drawn capitals (letters pop in one by one), the speaker's name on a little tag, and in
    /// conversations a drawn Enter key in the corner once the line is written out. Lines too long
    /// for one bubble are split into pages. One bubble at a time; it follows the speaker on screen.
    /// <see cref="Say"/> shows a passing one-liner for a few seconds; <see cref="Conversation"/> uses
    /// <see cref="Show"/>, <see cref="FinishTyping"/> and <see cref="NextPage"/>. Runs on unscaled time,
    /// so it works while the game is frozen. Built by DialogueSetup.
    /// </summary>
    public class SpeechBubble : MonoBehaviour
    {
        [Header("Art")]
        [SerializeField] DrawnAlphabet alphabet;
        [Tooltip("The calm bubble (9-sliced).")]
        [SerializeField] Sprite calmBody;
        [Tooltip("The calm bubble's tail, drawn pointing down-left, pivot at its tip.")]
        [SerializeField] Sprite calmTail;
        [Tooltip("The shout bubble (9-sliced; its spiky edges are tiled).")]
        [SerializeField] Sprite shoutBody;
        [Tooltip("The shout bubble's long spike, drawn pointing down-left, pivot at its tip.")]
        [SerializeField] Sprite shoutTail;
        [SerializeField] Sprite enterKey;
        [Tooltip("The box the speaker's name is written in (9-sliced).")]
        [SerializeField] Sprite nameTag;
        [Tooltip("Writes anything the drawn alphabet can't (\":\", \"&\") in the plain font.")]
        [SerializeField] Font fallbackFont;
        [SerializeField] Color ink = new Color(0.06f, 0.05f, 0.05f);
        [Tooltip("The art is drawn at this many pixels per canvas unit.")]
        [SerializeField] float artScale = 2f;

        [Header("Layout (canvas units)")]
        [Tooltip("Height of a capital.")]
        [SerializeField] float capHeight = 30f;
        [SerializeField] float nameCapHeight = 19f;
        [Tooltip("Lines wrap at this width.")]
        [SerializeField] float maxTextWidth = 640f;
        [Tooltip("Baseline to baseline, as a multiple of the capital height.")]
        [SerializeField] float lineSpacing = 1.55f;
        [Tooltip("More lines than this go on to the next page.")]
        [SerializeField] int maxLines = 4;
        [Tooltip("Keeps the bubble this far inside the screen edges.")]
        [SerializeField] float screenMargin = 16f;
        [Tooltip("Where the tail meets the bubble, from its left (0) to its right (1), when the bubble hangs to the right of the speaker; mirrored when it hangs to the left.")]
        [SerializeField] float tailAlong = 0.25f;

        [Header("Typing")]
        [SerializeField] float lettersPerSecond = 45f;
        [Tooltip("How long a letter takes to pop in.")]
        [SerializeField] float popTime = 0.08f;
        [SerializeField] float popScale = 1.4f;
        [Tooltip("Each letter is tilted up to this many degrees, like handwriting.")]
        [SerializeField] float letterTilt = 3f;
        [Tooltip("Each letter sits up to this far off the line.")]
        [SerializeField] float letterJiggle = 1.2f;

        // Where things are in the drawings (canvas units, from the bottom-left of each picture).
        // Calm: outline 12 in from the left and top, 16 from the right and bottom; text inside that.
        const float CalmTextLeft = 46f, CalmTextRight = 50f, CalmTextTop = 38f, CalmTextBottom = 46f;
        // How far below the bubble's bottom edge the tail's tip is, and from its tip to where it joins.
        const float CalmTailDrop = 46f, CalmTailJoin = 24f;
        // Shout: corners and the edge period (the bubble is sized in whole periods), the outline's
        // valleys in from the edge, and the text's inset.
        const float ShoutCorner = 70f, ShoutPeriod = 84f, ShoutValley = 30f, ShoutTextInsetX = 58f, ShoutTextInsetY = 52f;
        const float ShoutTailDrop = 52f, ShoutTailJoin = 26f;
        const float NameTagPad = 22f, NameTagHeight = 50f;

        struct Letter
        {
            public Sprite sprite;   // null: written in the fallback font
            public char c;
            public Vector2 position;  // bottom-left, in the bubble
            public Vector2 size;
            public float tilt;
            public float revealAt;
        }

        Canvas canvas;
        RectTransform canvasRect;
        RectTransform root;
        Image body, tail, enter, nameBox;
        RectTransform textArea, nameArea;
        readonly List<Image> letterImages = new List<Image>();
        readonly List<Text> fallbackTexts = new List<Text>();
        readonly List<Image> nameImages = new List<Image>();
        readonly List<Letter> letters = new List<Letter>();
        readonly List<List<string>> pages = new List<List<string>>();

        Transform speaker;
        Vector3 speakerPosition;
        float above;
        int side;
        bool shout, waitForEnter;
        int page;
        float pageStart, hideTime;
        System.Random jitter;

        public bool IsShowing => root != null && root.gameObject.activeSelf;
        /// <summary>Letters are still popping in.</summary>
        public bool IsTyping => IsShowing && letters.Count > 0 && Time.unscaledTime < letters[letters.Count - 1].revealAt + popTime;

        void Awake()
        {
            canvas = GetComponentInParent<Canvas>().rootCanvas;
            canvasRect = (RectTransform)canvas.transform;
            Build();
            root.gameObject.SetActive(false);
        }

        /// <summary>A passing line (a sign, the King's last words): calm, no name, gone after <paramref name="seconds"/>.</summary>
        /// <param name="aboveSpeaker">Height above the speaker's position for the tail's tip, in world units.</param>
        public void Say(Transform speaker, float aboveSpeaker, string line, float seconds)
        {
            Show(speaker, aboveSpeaker, null, line, false, false, 1);
            hideTime = Time.unscaledTime + seconds;
        }

        /// <summary>Shows a line. With <paramref name="waitForEnter"/> it stays until hidden, and the
        /// Enter key shows once each page is written out.</summary>
        /// <param name="side">Which way the bubble hangs from the speaker's head: -1 left, 1 right.</param>
        public void Show(Transform speaker, float aboveSpeaker, string speakerName, string line, bool shout, bool waitForEnter, int side)
        {
            this.speaker = speaker;
            speakerPosition = speaker != null ? speaker.position : Vector3.zero;
            above = aboveSpeaker;
            this.shout = shout;
            this.waitForEnter = waitForEnter;
            this.side = side < 0 ? -1 : 1;
            hideTime = float.PositiveInfinity;
            jitter = new System.Random(line != null ? line.GetHashCode() : 0);

            Paginate(Normalise(line));
            SetName(speakerName);
            page = 0;
            root.gameObject.SetActive(true);
            ShowPage();
        }

        /// <summary>Writes out the rest of the page at once.</summary>
        public void FinishTyping()
        {
            float now = Time.unscaledTime - popTime;
            for (int i = 0; i < letters.Count; i++)
            {
                Letter l = letters[i];
                l.revealAt = Mathf.Min(l.revealAt, now);
                letters[i] = l;
            }
        }

        /// <summary>Goes on to the line's next page; false if this was the last one.</summary>
        public bool NextPage()
        {
            if (page + 1 >= pages.Count)
                return false;
            page++;
            ShowPage();
            return true;
        }

        public void Hide()
        {
            if (root != null)
                root.gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            if (!IsShowing)
                return;
            if (Time.unscaledTime >= hideTime)
            {
                Hide();
                return;
            }
            Animate();
            Place();
        }

        // --- Text ---

        // Capitals, and the typographer's marks the alphabet doesn't have turned into ones it does.
        static string Normalise(string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";
            return text.ToUpperInvariant()
                .Replace('’', '\'').Replace('‘', '\'').Replace('`', '\'')
                .Replace("…", "...").Replace('—', '-').Replace('–', '-')
                .Replace("“", "").Replace("”", "").Replace("\"", "")
                .Replace("\r", "");
        }

        float Scale => capHeight / alphabet.CapPixels;
        float Gap => capHeight * alphabet.LetterGap;
        float SpaceWidth => capHeight * alphabet.SpaceWidth;

        float CharWidth(char c, float cap)
        {
            if (alphabet.TryGet(c, out Sprite glyph))
                return glyph.rect.width * cap / alphabet.CapPixels;
            return cap * 0.6f;
        }

        float WordWidth(string word, float cap)
        {
            float w = 0f;
            for (int i = 0; i < word.Length; i++)
                w += CharWidth(word[i], cap) + (i > 0 ? cap * alphabet.LetterGap : 0f);
            return w;
        }

        float LineWidth(string line, float cap)
        {
            string[] words = line.Split(' ');
            float w = 0f;
            for (int i = 0; i < words.Length; i++)
                // A space, with the letter gap on both sides of it (as the layout places it).
                w += WordWidth(words[i], cap) + (i > 0 ? cap * (alphabet.SpaceWidth + 2f * alphabet.LetterGap) : 0f);
            return w;
        }

        // Wraps the text into lines no wider than maxTextWidth (a forced break at "\n"), then groups
        // them into pages of maxLines.
        void Paginate(string text)
        {
            var lines = new List<string>();
            foreach (string paragraph in text.Split('\n'))
            {
                string current = "";
                foreach (string word in paragraph.Split(' '))
                {
                    if (word.Length == 0)
                        continue;
                    string attempt = current.Length == 0 ? word : current + " " + word;
                    if (current.Length > 0 && LineWidth(attempt, capHeight) > maxTextWidth)
                    {
                        lines.Add(current);
                        current = word;
                    }
                    else
                        current = attempt;
                }
                lines.Add(current);
            }
            pages.Clear();
            for (int i = 0; i < lines.Count; i += Mathf.Max(1, maxLines))
                pages.Add(lines.GetRange(i, Mathf.Min(Mathf.Max(1, maxLines), lines.Count - i)));
        }

        void ShowPage()
        {
            List<string> lines = pages[page];
            float textWidth = 0f;
            foreach (string line in lines)
                textWidth = Mathf.Max(textWidth, LineWidth(line, capHeight));
            float textHeight = capHeight + capHeight * lineSpacing * (lines.Count - 1);

            // The bubble round the text.
            Vector2 size;
            Vector2 textOrigin;   // bottom-left of the text block, in the bubble
            if (shout)
            {
                float w = ShoutSize(textWidth + 2f * ShoutTextInsetX);
                float h = ShoutSize(textHeight + 2f * ShoutTextInsetY);
                size = new Vector2(w, h);
                textOrigin = new Vector2((w - textWidth) * 0.5f, (h - textHeight) * 0.5f);
            }
            else
            {
                size = new Vector2(textWidth + CalmTextLeft + CalmTextRight, textHeight + CalmTextTop + CalmTextBottom);
                textOrigin = new Vector2(CalmTextLeft, CalmTextBottom);
            }
            root.sizeDelta = size;
            body.sprite = shout ? shoutBody : calmBody;
            body.type = shout ? Image.Type.Tiled : Image.Type.Sliced;
            tail.sprite = shout ? shoutTail : calmTail;
            tail.rectTransform.sizeDelta = tail.sprite.rect.size / artScale;
            tail.rectTransform.pivot = tail.sprite.pivot / tail.sprite.rect.size;

            // Lay the letters out, each line centred, top line first.
            letters.Clear();
            float scale = Scale;
            float t = 0f;
            for (int li = 0; li < lines.Count; li++)
            {
                string line = lines[li];
                float x = textOrigin.x + (textWidth - LineWidth(line, capHeight)) * 0.5f;
                float baseline = textOrigin.y + textHeight - capHeight - capHeight * lineSpacing * li;
                for (int i = 0; i < line.Length; i++)
                {
                    char c = line[i];
                    if (i > 0)
                        x += Gap;
                    if (c == ' ')
                    {
                        x += SpaceWidth;
                        continue;
                    }
                    var letter = new Letter { c = c, tilt = Jitter(letterTilt), revealAt = 0f };
                    if (alphabet.TryGet(c, out Sprite glyph))
                    {
                        letter.sprite = glyph;
                        letter.size = glyph.rect.size * scale;
                        float drop = alphabet.Descends(c) ? (glyph.rect.height - alphabet.CapPixels) * scale : 0f;
                        letter.position = new Vector2(x, baseline - drop + Jitter(letterJiggle));
                    }
                    else
                    {
                        letter.size = new Vector2(capHeight * 0.6f, capHeight * 1.3f);
                        letter.position = new Vector2(x, baseline - capHeight * 0.15f);
                    }
                    letter.revealAt = t;
                    t += 1f / Mathf.Max(1f, lettersPerSecond);
                    letters.Add(letter);
                    x += letter.size.x;
                }
            }
            pageStart = Time.unscaledTime;
            for (int i = 0; i < letters.Count; i++)
            {
                Letter l = letters[i];
                l.revealAt += pageStart;
                letters[i] = l;
            }
            DrawLetters();
            PlaceExtras(size);
            Animate();
            Place();
        }

        float ShoutSize(float needed)
        {
            int periods = Mathf.Max(0, Mathf.CeilToInt((needed - 2f * ShoutCorner) / ShoutPeriod));
            return 2f * ShoutCorner + periods * ShoutPeriod;
        }

        float Jitter(float amount) => ((float)jitter.NextDouble() * 2f - 1f) * amount;

        void DrawLetters()
        {
            int images = 0, texts = 0;
            foreach (Letter l in letters)
            {
                if (l.sprite != null)
                {
                    Image image = Pooled(letterImages, images++, textArea);
                    image.sprite = l.sprite;
                    Place(image.rectTransform, l);
                }
                else
                {
                    Text text = PooledText(texts++);
                    text.text = l.c.ToString();
                    Place(text.rectTransform, l);
                }
            }
            for (int i = 0; i < letterImages.Count; i++)
                letterImages[i].gameObject.SetActive(i < images);
            for (int i = 0; i < fallbackTexts.Count; i++)
                fallbackTexts[i].gameObject.SetActive(i < texts);
        }

        static void Place(RectTransform r, Letter l)
        {
            r.anchoredPosition = l.position + l.size * 0.5f;
            r.sizeDelta = l.size;
            r.localRotation = Quaternion.Euler(0f, 0f, l.tilt);
        }

        // Pops letters in as their time comes, and bobs the Enter key.
        void Animate()
        {
            float now = Time.unscaledTime;
            int images = 0, texts = 0;
            foreach (Letter l in letters)
            {
                Graphic g = l.sprite != null ? letterImages[images++] : (Graphic)fallbackTexts[texts++];
                float k = popTime > 0f ? Mathf.Clamp01((now - l.revealAt) / popTime) : (now >= l.revealAt ? 1f : 0f);
                g.enabled = now >= l.revealAt;
                g.rectTransform.localScale = Vector3.one * Mathf.Lerp(popScale, 1f, k);
            }
            bool ready = waitForEnter && !IsTyping;
            enter.enabled = ready;
            if (ready)
            {
                float bob = Mathf.Sin((now - pageStart) * 6f) * 2.5f;
                enter.rectTransform.anchoredPosition = enterSpot + new Vector2(0f, bob);
            }
        }

        // --- Name tag and Enter key ---

        Vector2 enterSpot;

        void SetName(string speakerName)
        {
            string name = Normalise(speakerName);
            nameBox.gameObject.SetActive(name.Length > 0);
            int n = 0;
            if (name.Length > 0)
            {
                float scale = nameCapHeight / alphabet.CapPixels;
                float x = NameTagPad;
                float baseline = (NameTagHeight - nameCapHeight) * 0.5f;
                for (int i = 0; i < name.Length; i++)
                {
                    if (i > 0)
                        x += nameCapHeight * alphabet.LetterGap;
                    if (name[i] == ' ' || !alphabet.TryGet(name[i], out Sprite glyph))
                    {
                        x += nameCapHeight * alphabet.SpaceWidth;
                        continue;
                    }
                    Image image = Pooled(nameImages, n++, nameArea);
                    image.sprite = glyph;
                    image.rectTransform.sizeDelta = glyph.rect.size * scale;
                    image.rectTransform.anchoredPosition = new Vector2(x, baseline) + image.rectTransform.sizeDelta * 0.5f;
                    image.rectTransform.localRotation = Quaternion.identity;
                    x += glyph.rect.width * scale;
                }
                nameBox.rectTransform.sizeDelta = new Vector2(x + NameTagPad + 4f, NameTagHeight);
            }
            for (int i = 0; i < nameImages.Count; i++)
                nameImages[i].gameObject.SetActive(i < n);
        }

        void PlaceExtras(Vector2 size)
        {
            // The name tag over the top-left corner, the Enter key over the bottom-right one.
            nameBox.rectTransform.anchoredPosition = shout
                ? new Vector2(ShoutCorner * 0.8f, size.y - ShoutValley - 8f)
                : new Vector2(14f, size.y - 18f);
            enterSpot = shout
                ? new Vector2(size.x - ShoutCorner * 0.55f, ShoutCorner * 0.55f)
                : new Vector2(size.x - 22f, 18f);
            enter.rectTransform.anchoredPosition = enterSpot;
        }

        // --- On screen ---

        void Place()
        {
            if (speaker != null && speaker.gameObject.activeInHierarchy)
                speakerPosition = speaker.position;
            Camera cam = Camera.main;
            if (cam == null)
                return;
            Vector3 screenPoint = cam.WorldToScreenPoint(speakerPosition + Vector3.up * above);
            Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, uiCamera, out Vector2 tip);

            Vector2 size = root.sizeDelta;
            float drop = shout ? ShoutTailDrop : CalmTailDrop;
            float join = shout ? ShoutTailJoin : CalmTailJoin;
            float edge = shout ? ShoutCorner + 6f : 56f;
            Vector2 half = canvasRect.rect.size * 0.5f;
            float nameRoom = nameBox.gameObject.activeSelf ? NameTagHeight - 18f : 0f;

            // The bubble hangs to one side of the speaker's head, kept on screen.
            float along = side > 0 ? tailAlong : 1f - tailAlong;
            float left = tip.x - size.x * along;
            left = Mathf.Clamp(left, -half.x + screenMargin, half.x - screenMargin - size.x);
            float bottom = tip.y + drop;
            bottom = Mathf.Clamp(bottom, -half.y + screenMargin, half.y - screenMargin - size.y - nameRoom);
            root.anchoredPosition = new Vector2(left, bottom);

            // The tail leans toward the speaker: drawn leaning left, mirrored to lean right.
            bool leanLeft = tip.x < left + size.x * 0.5f;
            float joinX = Mathf.Clamp(tip.x + (leanLeft ? join : -join), left + edge, left + size.x - edge);
            float tipX = joinX + (leanLeft ? -join : join);
            tail.rectTransform.localScale = new Vector3(leanLeft ? 1f : -1f, 1f, 1f);
            tail.rectTransform.anchoredPosition = new Vector2(tipX - left, -drop);
        }

        // --- Building ---

        void Build()
        {
            root = NewRect("Bubble", transform);
            root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
            root.pivot = Vector2.zero;

            body = NewImage("Body", root, calmBody);
            body.rectTransform.anchorMin = Vector2.zero;
            body.rectTransform.anchorMax = Vector2.one;
            body.rectTransform.offsetMin = body.rectTransform.offsetMax = Vector2.zero;
            body.type = Image.Type.Sliced;

            tail = NewImage("Tail", root, calmTail);
            tail.rectTransform.anchorMin = tail.rectTransform.anchorMax = Vector2.zero;

            textArea = NewRect("Text", root);
            textArea.anchorMin = textArea.anchorMax = Vector2.zero;
            textArea.pivot = Vector2.zero;
            textArea.anchoredPosition = Vector2.zero;

            enter = NewImage("Enter", root, enterKey);
            enter.rectTransform.anchorMin = enter.rectTransform.anchorMax = Vector2.zero;
            enter.rectTransform.sizeDelta = enterKey != null ? enterKey.rect.size / artScale : new Vector2(66f, 50f);
            enter.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -4f);

            nameBox = NewImage("Name", root, nameTag);
            nameBox.type = Image.Type.Sliced;
            nameBox.rectTransform.anchorMin = nameBox.rectTransform.anchorMax = Vector2.zero;
            nameBox.rectTransform.pivot = Vector2.zero;
            nameBox.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 3f);
            nameArea = NewRect("Letters", nameBox.rectTransform);
            nameArea.anchorMin = nameArea.anchorMax = Vector2.zero;
            nameArea.pivot = Vector2.zero;
            nameArea.anchoredPosition = Vector2.zero;
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect;
        }

        Image NewImage(string name, Transform parent, Sprite sprite)
        {
            var image = NewRect(name, parent).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            image.pixelsPerUnitMultiplier = artScale;
            return image;
        }

        Image Pooled(List<Image> pool, int index, RectTransform parent)
        {
            while (pool.Count <= index)
            {
                Image image = NewImage("Letter", parent, null);
                image.color = ink;
                image.preserveAspect = true;
                image.rectTransform.anchorMin = image.rectTransform.anchorMax = Vector2.zero;
                image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                pool.Add(image);
            }
            pool[index].gameObject.SetActive(true);
            return pool[index];
        }

        Text PooledText(int index)
        {
            while (fallbackTexts.Count <= index)
            {
                var text = NewRect("Letter", textArea).gameObject.AddComponent<Text>();
                text.font = fallbackFont;
                text.fontSize = Mathf.RoundToInt(capHeight * 1.2f);
                text.fontStyle = FontStyle.Bold;
                text.color = ink;
                text.alignment = TextAnchor.LowerCenter;
                text.horizontalOverflow = HorizontalWrapMode.Overflow;
                text.verticalOverflow = VerticalWrapMode.Overflow;
                text.raycastTarget = false;
                text.rectTransform.anchorMin = text.rectTransform.anchorMax = Vector2.zero;
                fallbackTexts.Add(text);
            }
            fallbackTexts[index].gameObject.SetActive(true);
            return fallbackTexts[index];
        }
    }
}
