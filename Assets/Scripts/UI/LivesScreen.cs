using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// The full-screen "hero × 3" shown when a run starts and after each death, with the game frozen
    /// behind it. After a death the old number is struck out and the new one pops in; the last life
    /// is red and shakes. It goes after a couple of seconds, or sooner on any key or click once the
    /// number is up: the drawn hero flies down onto the playable hero and becomes it, "× 3" flies
    /// into the lives count under the hearts (which stays there during play), and the grey fades
    /// slowly. Not shown over the title, after Continue, or when the last life is lost (You Lost
    /// shows instead).
    /// </summary>
    public class LivesScreen : MonoBehaviour
    {
        [SerializeField] GameObject panel;
        [Tooltip("The drawn hero on the screen; it flies onto the playable hero.")]
        [SerializeField] RectTransform hero;
        [Tooltip("The \"×\" on the screen; it flies into the corner's.")]
        [SerializeField] RectTransform times;

        [Header("Lives Count Under The Hearts")]
        [Tooltip("The lives count shown during play (\"× 3\" under the hearts).")]
        [SerializeField] GameObject cornerCount;
        [SerializeField] RectTransform cornerTimes;
        [SerializeField] Image cornerDigit;
        [Tooltip("The lives count.")]
        [SerializeField] Image digit;
        [Tooltip("The count before the death, struck out, in the same place.")]
        [SerializeField] Image oldDigit;
        [Tooltip("The stroke drawn across the old count (a Filled image).")]
        [SerializeField] Image strike;
        [Tooltip("Drawn numbers: element 0 is 1, element 1 is 2, and so on.")]
        [SerializeField] Sprite[] numbers;
        [SerializeField] Color ink = new Color(0.1f, 0.1f, 0.1f);
        [Tooltip("Colour of the number on the last life.")]
        [SerializeField] Color lastLifeColor = new Color(0.75f, 0.16f, 0.16f);

        [Header("Timing (seconds)")]
        [Tooltip("How long the screen stays once the number is up.")]
        [SerializeField] float showTime = 2f;
        [Tooltip("How long the old count shows before it is struck out.")]
        [SerializeField] float oldCountTime = 0.5f;
        [SerializeField] float strikeTime = 0.25f;
        [Tooltip("The old count shrinking away and the new one popping in.")]
        [SerializeField] float popTime = 0.3f;
        [Tooltip("How long the last-life number shakes.")]
        [SerializeField] float shakeTime = 0.45f;
        [Tooltip("The hero and the count flying to their places.")]
        [SerializeField] float flyTime = 0.75f;
        [Tooltip("The grey fading away (from when the flight starts). Longer than flyTime, so it fades slowly.")]
        [SerializeField] float backgroundFadeTime = 1.4f;

        static LivesScreen instance;
        // The count the player last saw, so a death can show it going down.
        static int shownLives;

        CanvasGroup group;
        Image background;
        Color backgroundColor;
        Vector3 heroHome, timesHome, digitHome;
        Coroutine running;
        SpriteRenderer hiddenPlayer;
        bool skipped;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLaunch() => shownLives = 0;

        /// <summary>A run starting without a reload (Start on the title at launch, the story intro's
        /// end); false if there is no lives screen.</summary>
        public static bool ShowNewRun()
        {
            if (instance == null)
                return false;
            instance.Begin(0);
            return true;
        }

        void Awake()
        {
            instance = this;
            group = panel.GetComponent<CanvasGroup>();
            background = panel.GetComponent<Image>();
            backgroundColor = background.color;
            if (hero != null)
                heroHome = hero.localPosition;
            if (times != null)
                timesHome = times.localPosition;
            digitHome = digit.transform.localPosition;
            panel.SetActive(false);
            ShowCorner(GameSession.Lives);
        }

        // The lives count under the hearts; hidden when there is no life to show.
        void ShowCorner(int lives)
        {
            if (cornerCount == null)
                return;
            cornerCount.SetActive(Number(lives) != null);
            cornerDigit.sprite = Number(lives);
            cornerDigit.color = lives == 1 ? lastLifeColor : ink;
            cornerCount.transform.localScale = Vector3.one;
        }

        void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        // After a reload: a death (the count went down) or a restart. Waits a frame so the title
        // has decided whether it is up; it never shows over the title.
        IEnumerator Start()
        {
            yield return null;
            // The story intro starts a new game itself, calling ShowNewRun when it's done.
            if (TitleMenu.IsShowing || GameSession.HasLost || IntroComic.IsPlaying)
                yield break;
            int before = shownLives > GameSession.Lives ? shownLives : 0;
            Begin(before);
        }

        // Only one showing at a time: a new one cuts an old one short, putting back the hero it hid.
        void Begin(int before)
        {
            if (running != null)
                StopCoroutine(running);
            if (hiddenPlayer != null)
                hiddenPlayer.enabled = true;
            hiddenPlayer = null;
            running = StartCoroutine(Play(before));
        }

        IEnumerator Play(int before)
        {
            int lives = GameSession.Lives;
            shownLives = lives;
            panel.SetActive(true);
            group.alpha = 1f;
            background.color = backgroundColor;
            background.raycastTarget = true;
            ResetPiece(hero, heroHome);
            ResetPiece(times, timesHome);
            ResetPiece((RectTransform)digit.transform, digitHome);
            if (cornerCount != null)
                cornerCount.SetActive(false);
            GamePause.Freeze();
            skipped = false;
            IDisposable listener = null;

            digit.enabled = false;
            strike.enabled = false;
            oldDigit.enabled = false;
            if (before > lives && Number(before) != null)
            {
                oldDigit.enabled = true;
                oldDigit.sprite = Number(before);
                oldDigit.color = ink;
                oldDigit.transform.localScale = Vector3.one;
                yield return new WaitForSecondsRealtime(oldCountTime);

                strike.enabled = true;
                strike.color = lastLifeColor;
                strike.fillAmount = 0f;
                strike.transform.localScale = Vector3.one;
                for (float t = 0f; t < strikeTime; t += Time.unscaledDeltaTime)
                {
                    strike.fillAmount = t / strikeTime;
                    yield return null;
                }
                strike.fillAmount = 1f;
                yield return new WaitForSecondsRealtime(0.15f);
            }

            digit.enabled = Number(lives) != null;
            digit.sprite = Number(lives);
            bool last = lives == 1;
            digit.color = last ? lastLifeColor : ink;
            Vector3 home = digit.transform.localPosition;
            // From here a key or click sends the screen away.
            listener = InputSystem.onAnyButtonPress.Call(_ => skipped = true);

            for (float t = 0f; t < popTime; t += Time.unscaledDeltaTime)
            {
                float k = t / popTime;
                // Pops in past full size and settles; the old count shrinks and fades as it does.
                digit.transform.localScale = Vector3.one * Overshoot(k);
                Shrink(oldDigit, k);
                Shrink(strike, k);
                yield return null;
            }
            digit.transform.localScale = Vector3.one;
            oldDigit.enabled = false;
            strike.enabled = false;

            float shown = popTime;
            if (last)
            {
                for (float t = 0f; t < shakeTime && !skipped; t += Time.unscaledDeltaTime)
                {
                    float strength = 1f - t / shakeTime;
                    digit.transform.localPosition = home + new Vector3(Mathf.Sin(t * 70f) * 9f, Mathf.Sin(t * 53f) * 4f, 0f) * strength;
                    digit.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 61f) * 7f * strength);
                    yield return null;
                }
                shown += shakeTime;
                digit.transform.localPosition = home;
                digit.transform.localRotation = Quaternion.identity;
            }

            for (float t = shown; t < showTime && !skipped; t += Time.unscaledDeltaTime)
                yield return null;
            listener.Dispose();
            yield return FlyAway(lives);
        }

        // The drawn hero flies onto the playable one, "× N" into the count under the hearts, and
        // the grey fades slowly. The game goes on once the hero has landed.
        IEnumerator FlyAway(int lives)
        {
            background.raycastTarget = false;
            var space = (RectTransform)panel.transform;
            var digitRect = (RectTransform)digit.transform;

            // The playable hero's drawing, hidden while its double flies onto it.
            SpriteRenderer player = null;
            var animator = FindAnyObjectByType<HeroAnimator>();
            if (animator != null)
                player = animator.GetComponent<SpriteRenderer>();
            bool heroFlies = hero != null && player != null && Camera.main != null && player.enabled;
            Vector3 heroTo = Vector3.zero, heroScaleTo = Vector3.one;
            if (heroFlies)
            {
                Bounds bounds = player.bounds;
                Vector2 bottom = ToPanel(space, new Vector3(bounds.center.x, bounds.min.y, bounds.center.z));
                Vector2 top = ToPanel(space, new Vector3(bounds.center.x, bounds.max.y, bounds.center.z));
                heroTo = (bottom + top) * 0.5f;
                float scale = Mathf.Abs(top.y - bottom.y) / Mathf.Max(hero.rect.height, 1f);
                bool facesLeft = player.transform.lossyScale.x < 0f != player.flipX;
                heroScaleTo = new Vector3(facesLeft ? -scale : scale, scale, 1f);
                player.enabled = false;
                hiddenPlayer = player;
            }

            bool countFlies = cornerCount != null && times != null && digit.enabled;
            Vector3 timesTo = Vector3.zero, digitTo = Vector3.zero;
            float timesScaleTo = 1f, digitScaleTo = 1f;
            if (countFlies)
            {
                Image cornerTimesImage = cornerTimes.GetComponent<Image>();
                timesTo = space.InverseTransformPoint(cornerTimes.position);
                digitTo = space.InverseTransformPoint(cornerDigit.rectTransform.position);
                timesScaleTo = HeightOf(cornerTimes) / Mathf.Max(HeightOf(times), 0.001f);
                digitScaleTo = HeightOf(cornerDigit.rectTransform) / Mathf.Max(HeightOf(digitRect), 0.001f);
                if (cornerTimesImage != null)
                    cornerTimesImage.color = ink;
            }

            bool landed = false;
            for (float t = 0f; t < backgroundFadeTime; t += Time.unscaledDeltaTime)
            {
                float fade = Mathf.Clamp01(t / backgroundFadeTime);
                Color c = backgroundColor;
                // Slow at first, so the grey lingers while the hero is on the way.
                c.a = backgroundColor.a * (1f - fade * fade);
                background.color = c;

                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / flyTime));
                if (heroFlies && !landed)
                {
                    hero.localPosition = Vector3.Lerp(heroHome, heroTo, k);
                    hero.localScale = Vector3.Lerp(Vector3.one, heroScaleTo, k);
                }
                if (countFlies && !landed)
                {
                    // A little arc up on the way to the corner.
                    Vector3 lift = Vector3.up * (Mathf.Sin(k * Mathf.PI) * 60f);
                    times.localPosition = Vector3.Lerp(timesHome, timesTo, k) + lift;
                    times.localScale = Vector3.one * Mathf.Lerp(1f, timesScaleTo, k);
                    digitRect.localPosition = Vector3.Lerp(digitHome, digitTo, k) + lift;
                    digitRect.localScale = Vector3.one * Mathf.Lerp(1f, digitScaleTo, k);
                }
                if (!landed && t >= flyTime)
                {
                    landed = true;
                    Land(player, heroFlies, lives);
                }
                yield return null;
            }
            if (!landed)
                Land(player, heroFlies, lives);
            panel.SetActive(false);
            background.color = backgroundColor;
        }

        // The doubles are swapped for the real thing: the playable hero, the count under the hearts.
        void Land(SpriteRenderer player, bool heroFlew, int lives)
        {
            if (heroFlew)
            {
                hero.gameObject.SetActive(false);
                player.enabled = true;
            }
            hiddenPlayer = null;
            if (times != null)
                times.gameObject.SetActive(false);
            digit.enabled = false;
            ShowCorner(lives);
            GamePause.Unfreeze();
        }

        static Vector2 ToPanel(RectTransform space, Vector3 world)
        {
            Vector2 screen = Camera.main.WorldToScreenPoint(world);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(space, screen, null, out Vector2 local);
            return local;
        }

        static float HeightOf(RectTransform rect) => rect.rect.height * rect.lossyScale.y;

        static void ResetPiece(RectTransform piece, Vector3 home)
        {
            if (piece == null)
                return;
            piece.gameObject.SetActive(true);
            piece.localPosition = home;
            piece.localScale = Vector3.one;
            piece.localRotation = Quaternion.identity;
        }

        Sprite Number(int count) => count >= 1 && count <= numbers.Length ? numbers[count - 1] : null;

        static float Overshoot(float k)
        {
            // 0 -> 1.25 -> 1.
            return k < 0.6f ? Mathf.Lerp(0f, 1.25f, k / 0.6f) : Mathf.Lerp(1.25f, 1f, (k - 0.6f) / 0.4f);
        }

        static void Shrink(Image image, float k)
        {
            if (!image.enabled)
                return;
            image.transform.localScale = Vector3.one * (1f - k);
            Color c = image.color;
            c.a = 1f - k;
            image.color = c;
        }
    }
}
