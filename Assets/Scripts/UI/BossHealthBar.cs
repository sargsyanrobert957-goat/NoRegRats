using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// The boss health bar: hidden until the fight starts, then its fill shrinks with his health. A
    /// notch can mark where his next phase starts; Flash lights the bar up when it does.
    /// </summary>
    public class BossHealthBar : MonoBehaviour
    {
        [Tooltip("Shown during the fight, hidden otherwise.")]
        [SerializeField] GameObject panel;
        [SerializeField] RectTransform fill;
        [Tooltip("Colour of the notch at the phase line.")]
        [SerializeField] Color notchColor = new Color(0.1f, 0.1f, 0.1f, 0.9f);
        [Tooltip("Colour of the notch once that phase has started.")]
        [SerializeField] Color notchLitColor = new Color(1f, 0.85f, 0.3f, 1f);
        [Tooltip("Seconds the bar flashes when a new phase starts.")]
        [SerializeField] float flashTime = 0.6f;

        Health boss;
        Image notch;
        Image fillImage;
        Color fillColor;

        void Awake()
        {
            panel.SetActive(false);
            fillImage = fill.GetComponent<Image>();
            if (fillImage != null)
                fillColor = fillImage.color;
        }

        public void Show(Health health)
        {
            Hide();
            boss = health;
            boss.Changed += Refresh;
            panel.SetActive(true);
            if (notch != null)
                notch.gameObject.SetActive(false);
            Refresh();
        }

        public void Hide()
        {
            if (boss != null)
                boss.Changed -= Refresh;
            boss = null;
            panel.SetActive(false);
        }

        void OnDestroy() => Hide();

        /// <summary>A notch across the bar at <paramref name="fraction"/> of full health (the phase line).</summary>
        public void SetNotch(float fraction)
        {
            if (notch == null)
            {
                var go = new GameObject("Phase Notch", typeof(RectTransform));
                var rect = (RectTransform)go.transform;
                rect.SetParent(fill.parent, false);
                notch = go.AddComponent<Image>();
                notch.raycastTarget = false;
            }
            var r = notch.rectTransform;
            r.anchorMin = new Vector2(fraction, 0f);
            r.anchorMax = new Vector2(fraction, 1f);
            r.pivot = new Vector2(0.5f, 0.5f);
            r.sizeDelta = new Vector2(6f, 8f);
            r.anchoredPosition = Vector2.zero;
            notch.color = notchColor;
            notch.gameObject.SetActive(true);
            notch.transform.SetAsLastSibling();
        }

        /// <summary>The bar flashes and the notch lights up: the next phase has started.</summary>
        public void Flash()
        {
            if (notch != null)
                notch.color = notchLitColor;
            if (fillImage != null && isActiveAndEnabled)
                StartCoroutine(FlashFill());
        }

        IEnumerator FlashFill()
        {
            for (float t = 0f; t < flashTime; t += Time.unscaledDeltaTime)
            {
                float k = t / flashTime;
                // Three quick blinks to white, settling back.
                float blink = Mathf.Abs(Mathf.Sin(k * Mathf.PI * 3f)) * (1f - k);
                fillImage.color = Color.Lerp(fillColor, Color.white, blink);
                yield return null;
            }
            fillImage.color = fillColor;
        }

        void Refresh() => fill.anchorMax = new Vector2((float)boss.Current / boss.Max, 1f);
    }
}
