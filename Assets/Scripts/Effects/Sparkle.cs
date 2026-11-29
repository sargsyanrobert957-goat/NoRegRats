using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// The drawn sparkle behind a pickup: switches between its drawings, turns slowly and pulses, so
    /// items stand out from the level.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Sparkle : MonoBehaviour
    {
        [SerializeField] Sprite[] frames;
        [Tooltip("Seconds each drawing shows.")]
        [SerializeField] float frameTime = 0.22f;
        [Tooltip("Degrees per second.")]
        [SerializeField] float spin = 25f;
        [Tooltip("How much it grows and shrinks, as a fraction of its size.")]
        [SerializeField] float pulse = 0.12f;
        [SerializeField] float pulseSpeed = 4f;

        SpriteRenderer spriteRenderer;
        Vector3 baseScale;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            baseScale = transform.localScale;
        }

        void Update()
        {
            if (frames != null && frames.Length > 0)
                spriteRenderer.sprite = frames[Mathf.FloorToInt(Time.time / frameTime) % frames.Length];
            transform.Rotate(0f, 0f, spin * Time.deltaTime);
            transform.localScale = baseScale * (1f + Mathf.Sin(Time.time * pulseSpeed) * pulse);
        }
    }
}
