using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// The story intro: the artist's comic pages, shown one after another before a new game (only from
    /// the title's Start; not Restart, Play Again or Continue). Each page slides in over the last, a
    /// little tilted, on the title's grey. A page of one picture is shown in camera framings (a
    /// close-up, then the whole); a page of panels shows whole with the later panels under blank
    /// paper (`covers`), uncovered one by one like a comic being read. Enter, Space, a click or
    /// gamepad South goes on to the next step (or finishes one that's still moving). The drawn Enter
    /// key bobs in the corner while it waits.
    /// The pause key (Esc) or the drawn SKIP button skips the rest. The game is frozen meanwhile; at
    /// the end the lives screen comes up underneath and the last page fades away over it, so the
    /// game only shows once the lives screen opens it. Built by IntroSetup.
    /// </summary>
    public class IntroComic : MonoBehaviour
    {
        [Serializable]
        public struct View
        {
            [Tooltip("The part of the page to frame: x, y from the page's top-left, width and height, all 0 to 1 of the page.")]
            public Rect area;
            [Tooltip("The page gives a jolt when the camera gets here (the \"?!\").")]
            public bool shake;
        }

        [Serializable]
        public struct Cover
        {
            [Tooltip("Corners of the blank paper over a panel not shown yet: x, y from the page's top-left, 0 to 1, clockwise from the top-left one.")]
            public Vector2 a, b, c, d;
            [Tooltip("The page gives a jolt when this panel is uncovered (the \"?!\").")]
            public bool shake;
        }

        [Serializable]
        public struct Page
        {
            public Sprite picture;
            [Tooltip("What the camera frames, in order; each Enter goes to the next. The page slides in on the first.")]
            public View[] views;
            [Tooltip("Panels hidden under paper when the page comes in, uncovered in this order (after the views).")]
            public Cover[] covers;
            [Tooltip("The page's tilt, in degrees.")]
            public float tilt;
        }

        [SerializeField] Page[] pages;
        [Tooltip("The two page images, used in turn (the new one slides in over the old).")]
        [SerializeField] Image pageA;
        [SerializeField] Image pageB;
        [Tooltip("The whole intro (background, pages, Enter key, Skip), faded out at the end.")]
        [SerializeField] CanvasGroup group;
        [SerializeField] RectTransform enterHint;
        [SerializeField] Button skipButton;
        [Tooltip("The word on the Skip button, in the drawn capitals.")]
        [SerializeField] DrawnText skipLabel;

        [Header("Framing (canvas units)")]
        [Tooltip("Space kept round a framed part, so the page's edges and the buttons have room.")]
        [SerializeField] float margin = 70f;

        [Header("Timing (seconds)")]
        [SerializeField] float moveTime = 0.8f;
        [SerializeField] float slideInTime = 0.55f;
        [Tooltip("How much the camera keeps creeping in while waiting, per second (a slow push, so the page never stands dead still).")]
        [SerializeField] float drift = 0.01f;
        [SerializeField] float driftLimit = 0.04f;
        [SerializeField] float shakeStrength = 16f;
        [SerializeField] float shakeTime = 0.35f;
        [SerializeField] float fadeOutTime = 0.5f;
        [Tooltip("A panel's paper fading away.")]
        [SerializeField] float revealTime = 0.3f;
        [Tooltip("Paper colour of the covers (the pages' white).")]
        [SerializeField] Color paper = Color.white;
        [Tooltip("Presses are ignored this long after the first page is in, so the press on Start can't skip it.")]
        [SerializeField] float inputDelay = 0.4f;

        static IntroComic instance;
        static bool playAfterReload;

        /// <summary>The intro is on screen (the lives screen waits for it).</summary>
        public static bool IsPlaying { get; private set; }

        InputAction pauseAction;
        Image current, previous;
        Rect view;           // what the camera frames now
        float zoomDrift;
        Vector2 shake;
        bool finishing;
        float startedAt;
        int usedPressFrame = -1;
        Coroutine running;
        readonly System.Collections.Generic.Dictionary<Image, PaperCover[]> covers = new System.Collections.Generic.Dictionary<Image, PaperCover[]>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLaunch()
        {
            playAfterReload = false;
            IsPlaying = false;
        }

        /// <summary>Plays the intro now; false if there is none (then the caller starts the run).</summary>
        public static bool Play()
        {
            if (instance == null || instance.pages == null || instance.pages.Length == 0)
                return false;
            instance.Begin();
            return true;
        }

        /// <summary>Plays the intro when the level has reloaded (Start over a run in progress).</summary>
        public static void PlayAfterReload() => playAfterReload = true;

        void Awake()
        {
            instance = this;
            pauseAction = InputSystem.actions.FindAction("UI/Pause", throwIfNotFound: true);
            if (skipButton != null)
                skipButton.onClick.AddListener(Finish);
            if (skipLabel != null)
                skipLabel.SetText("SKIP");
            int most = 0;
            foreach (Page page in pages)
                most = Mathf.Max(most, page.covers != null ? page.covers.Length : 0);
            foreach (Image image in new[] { pageA, pageB })
            {
                var list = new PaperCover[most];
                for (int i = 0; i < most; i++)
                {
                    var go = new GameObject("Cover", typeof(RectTransform));
                    var rect = (RectTransform)go.transform;
                    rect.SetParent(image.transform, false);
                    rect.anchorMin = Vector2.zero;
                    rect.anchorMax = Vector2.one;
                    rect.offsetMin = rect.offsetMax = Vector2.zero;
                    list[i] = go.AddComponent<PaperCover>();
                    list[i].raycastTarget = false;
                    go.SetActive(false);
                }
                covers[image] = list;
            }
            if (playAfterReload)
            {
                playAfterReload = false;
                Begin();
            }
            else
                gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
                IsPlaying = false;
            }
        }

        void Begin()
        {
            IsPlaying = true;
            finishing = false;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            group.alpha = 1f;
            group.blocksRaycasts = true;
            pageA.gameObject.SetActive(false);
            pageB.gameObject.SetActive(false);
            current = previous = null;
            enterHint.gameObject.SetActive(false);
            GamePause.Freeze();
            // Nothing selected, so Enter can't press the Skip button.
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
            startedAt = Time.unscaledTime;
            if (running != null)
                StopCoroutine(running);
            running = StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            for (int p = 0; p < pages.Length; p++)
            {
                Page page = pages[p];
                previous = current;
                current = current == pageA ? pageB : pageA;
                current.sprite = page.picture;
                current.gameObject.SetActive(true);
                current.transform.SetAsLastSibling();
                // The enter key and Skip stay on top of the pages.
                enterHint.SetAsLastSibling();
                skipButton.transform.SetAsLastSibling();
                Vector2 size = page.picture.rect.size;
                current.rectTransform.sizeDelta = new Vector2(1000f * size.x / size.y, 1000f);
                PaperCover[] pageCovers = covers[current];
                int coverCount = page.covers != null ? page.covers.Length : 0;
                for (int i = 0; i < pageCovers.Length; i++)
                {
                    pageCovers[i].gameObject.SetActive(i < coverCount);
                    if (i < coverCount)
                    {
                        Cover c = page.covers[i];
                        pageCovers[i].SetCorners(c.a, c.b, c.c, c.d);
                        pageCovers[i].color = paper;
                    }
                }

                // The page slides in from the right, already framed on its first part. (The first
                // page always slides in whole, so the press on Start can't skip it.)
                view = page.views[0].area;
                zoomDrift = 0f;
                for (float t = 0f; t < slideInTime; t += Time.unscaledDeltaTime)
                {
                    if (p > 0 && Advanced())
                        break;
                    float k = 1f - Mathf.Pow(1f - t / slideInTime, 3f);
                    float offset = (1f - k) * (Frame().width + 400f);
                    Place(current, page.tilt + (1f - k) * 8f, new Vector2(offset, 0f));
                    yield return null;
                }
                Place(current, page.tilt, Vector2.zero);
                if (previous != null)
                    previous.gameObject.SetActive(false);
                if (page.views[0].shake)
                    yield return Shake(page);

                int steps = page.views.Length + coverCount;
                for (int step = 0; step < steps; step++)
                {
                    if (step > 0 && step < page.views.Length)
                    {
                        yield return Move(page, page.views[step].area);
                        if (page.views[step].shake)
                            yield return Shake(page);
                    }
                    else if (step >= page.views.Length)
                    {
                        int c = step - page.views.Length;
                        yield return Reveal(pageCovers[c]);
                        if (page.covers[c].shake)
                            yield return Shake(page);
                    }
                    if (p == 0 && step == 0)
                        startedAt = Time.unscaledTime;
                    // Wait for a press, the camera creeping in meanwhile.
                    enterHint.gameObject.SetActive(true);
                    float waitStart = Time.unscaledTime;
                    while (!Advanced())
                    {
                        zoomDrift = Mathf.Min(driftLimit, drift * (Time.unscaledTime - waitStart));
                        float bob = Mathf.Sin((Time.unscaledTime - waitStart) * 5f) * 5f;
                        enterHint.localScale = Vector3.one * (1f + 0.04f * Mathf.Sin((Time.unscaledTime - waitStart) * 5f));
                        enterHint.anchoredPosition = new Vector2(enterHint.anchoredPosition.x, enterHome + bob);
                        Place(current, page.tilt, Vector2.zero);
                        yield return null;
                    }
                    enterHint.gameObject.SetActive(false);
                }
            }
            Finish();
        }

        float enterHome;

        void Start()
        {
            enterHome = enterHint.anchoredPosition.y;
        }

        // From the frame now to the next part; a press finishes the move at once.
        IEnumerator Move(Page page, Rect target)
        {
            Rect from = view;
            float fromDrift = zoomDrift;
            for (float t = 0f; t < moveTime; t += Time.unscaledDeltaTime)
            {
                if (Advanced())
                    break;
                float k = Mathf.SmoothStep(0f, 1f, t / moveTime);
                view = Lerp(from, target, k);
                zoomDrift = Mathf.Lerp(fromDrift, 0f, k);
                Place(current, page.tilt, Vector2.zero);
                yield return null;
            }
            view = target;
            zoomDrift = 0f;
            Place(current, page.tilt, Vector2.zero);
        }

        // A panel's paper fades away; a press finishes it at once.
        IEnumerator Reveal(PaperCover cover)
        {
            for (float t = 0f; t < revealTime; t += Time.unscaledDeltaTime)
            {
                if (Advanced())
                    break;
                Color c = paper;
                c.a = 1f - t / revealTime;
                cover.color = c;
                yield return null;
            }
            cover.gameObject.SetActive(false);
        }

        IEnumerator Shake(Page page)
        {
            for (float t = 0f; t < shakeTime; t += Time.unscaledDeltaTime)
            {
                float fade = 1f - t / shakeTime;
                shake = UnityEngine.Random.insideUnitCircle * shakeStrength * fade;
                Place(current, page.tilt, Vector2.zero);
                yield return null;
            }
            shake = Vector2.zero;
            Place(current, page.tilt, Vector2.zero);
        }

        // Centres and scales the page so its framed part fills the frame (keeping its shape).
        void Place(Image page, float tilt, Vector2 offset)
        {
            Rect frame = Frame();
            Vector2 size = page.rectTransform.sizeDelta;
            float scale = Mathf.Min(frame.width / (view.width * size.x), frame.height / (view.height * size.y));
            scale *= 1f + zoomDrift;
            var centre = new Vector2((view.x + view.width * 0.5f - 0.5f) * size.x, (0.5f - (view.y + view.height * 0.5f)) * size.y);
            page.rectTransform.localScale = Vector3.one * scale;
            page.rectTransform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            page.rectTransform.anchoredPosition = frame.center - (Vector2)(Quaternion.Euler(0f, 0f, tilt) * (centre * scale)) + offset + shake;
        }

        Rect Frame()
        {
            Rect area = ((RectTransform)transform).rect;
            return new Rect(area.xMin + margin, area.yMin + margin, area.width - 2f * margin, area.height - 2f * margin);
        }

        static Rect Lerp(Rect a, Rect b, float k) => new Rect(
            Mathf.Lerp(a.x, b.x, k), Mathf.Lerp(a.y, b.y, k), Mathf.Lerp(a.width, b.width, k), Mathf.Lerp(a.height, b.height, k));

        // A press that goes on (Enter, Space, a click away from Skip, gamepad South), after the
        // short delay at the start. The pause key skips everything.
        bool Advanced()
        {
            // One press counts once: the frame it finished a step on, the next step (a page sliding
            // in, a move) mustn't see it too.
            if (finishing || Time.frameCount == usedPressFrame)
                return false;
            if (Pressed())
            {
                usedPressFrame = Time.frameCount;
                return true;
            }
            return false;
        }

        bool Pressed()
        {
            if (pauseAction.WasPressedThisFrame())
            {
                Finish();
                return false;
            }
            if (Time.unscaledTime - startedAt < inputDelay)
                return false;
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
                return true;
            Gamepad gamepad = Gamepad.current;
            if (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame)
                return true;
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                var skip = (RectTransform)skipButton.transform;
                Canvas canvas = GetComponentInParent<Canvas>().rootCanvas;
                Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
                return !RectTransformUtility.RectangleContainsScreenPoint(skip, mouse.position.ReadValue(), cam);
            }
            return false;
        }

        // Skip, or the last page done: fade out, then the lives screen starts the run.
        void Finish()
        {
            if (finishing || !IsPlaying)
                return;
            finishing = true;
            if (running != null)
                StopCoroutine(running);
            running = StartCoroutine(FadeOut());
        }

        // The lives screen starts at once underneath (the same grey), and the last page fades away
        // over it, so the game never shows in between; the lives screen then opens the game.
        IEnumerator FadeOut()
        {
            enterHint.gameObject.SetActive(false);
            group.blocksRaycasts = false;
            bool livesShowing = LivesScreen.ShowNewRun();
            transform.SetAsLastSibling();
            for (float t = 0f; t < fadeOutTime; t += Time.unscaledDeltaTime)
            {
                group.alpha = 1f - t / fadeOutTime;
                yield return null;
            }
            group.alpha = 0f;
            IsPlaying = false;
            running = null;
            gameObject.SetActive(false);
            if (!livesShowing)
                GamePause.Unfreeze();
        }
    }
}
