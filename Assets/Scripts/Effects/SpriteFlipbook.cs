using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Steps a SpriteRenderer through drawn frames (the stomp's dust cloud): once, then the object is
    /// destroyed, or on a loop.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteFlipbook : MonoBehaviour
    {
        [SerializeField] Sprite[] frames;
        [Tooltip("Seconds each frame shows.")]
        [SerializeField] float frameTime = 0.08f;
        [Tooltip("Start again after the last frame instead of destroying the object.")]
        [SerializeField] bool loop;
        [Tooltip("Fade out over the last frame (only when not looping).")]
        [SerializeField] bool fadeOut = true;

        SpriteRenderer spriteRenderer;
        float time;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (frames.Length > 0)
                spriteRenderer.sprite = frames[0];
        }

        void Update()
        {
            if (frames.Length == 0)
                return;
            time += Time.deltaTime;
            int index = Mathf.FloorToInt(time / frameTime);
            if (index >= frames.Length)
            {
                if (!loop)
                {
                    Destroy(gameObject);
                    return;
                }
                time %= frameTime * frames.Length;
                index = Mathf.FloorToInt(time / frameTime);
            }
            spriteRenderer.sprite = frames[index];
            if (!loop && fadeOut && index == frames.Length - 1)
            {
                Color c = spriteRenderer.color;
                c.a = 1f - (time - index * frameTime) / frameTime;
                spriteRenderer.color = c;
            }
        }
    }
}
