using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// A puddle of the Rat King's vomit on the floor: it hurts the hero while they stand in it (the
    /// hero's invulnerability after a hit limits it to one heart a second) and dries up after a few
    /// seconds.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class VomitPuddle : MonoBehaviour
    {
        [Tooltip("Hearts lost per touch.")]
        [SerializeField] int damage = 1;
        [Tooltip("Seconds it stays, the last half second fading.")]
        [SerializeField] float lifetime = 3f;
        [Tooltip("Half its width, for the hit check.")]
        [SerializeField] float halfWidth = 0.8f;
        [Tooltip("How far above the floor the hero's feet still count as standing in it.")]
        [SerializeField] float depth = 0.25f;
        [SerializeField] Color bubbleColor = new Color(0.6f, 0.75f, 0.25f, 0.8f);

        SpriteRenderer spriteRenderer;
        Color startColor;
        float age;
        Collider2D heroCollider;
        Health heroHealth;
        Vector3 fullScale;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            startColor = spriteRenderer.color;
            fullScale = transform.localScale;
            transform.localScale = new Vector3(fullScale.x * 0.3f, fullScale.y, fullScale.z);
            var hero = FindAnyObjectByType<PlayerMovement>();
            if (hero != null)
            {
                heroCollider = hero.GetComponent<Collider2D>();
                heroHealth = hero.GetComponent<Health>();
            }
        }

        void OnEnable() => VomitBlob.Track(gameObject);
        void OnDisable() => VomitBlob.Untrack(gameObject);

        void Update()
        {
            age += Time.deltaTime;
            if (age >= lifetime)
            {
                Destroy(gameObject);
                return;
            }
            // Splashes out wide in the first moment, fades at the end.
            float spread = Mathf.Min(1f, age / 0.15f);
            transform.localScale = new Vector3(fullScale.x * Mathf.Lerp(0.3f, 1f, spread), fullScale.y, fullScale.z);
            Color c = startColor;
            c.a *= Mathf.Clamp01((lifetime - age) / 0.5f);
            spriteRenderer.color = c;
            if (Random.value < 0.04f)
                PuffSpawner.Spawn(transform.position + new Vector3(Random.Range(-halfWidth, halfWidth) * 0.8f, 0.1f, 0f), 0.18f, new Vector2(0f, 0.6f), bubbleColor);

            if (heroCollider == null)
                return;
            Bounds hero = heroCollider.bounds;
            float y = transform.position.y;
            float x = transform.position.x;
            if (hero.min.y < y + depth && hero.max.x > x - halfWidth && hero.min.x < x + halfWidth)
            {
                RunLog.Hit("Rat King vomit puddle");
                heroHealth.TakeDamage(damage, transform.position);
            }
        }
    }
}
