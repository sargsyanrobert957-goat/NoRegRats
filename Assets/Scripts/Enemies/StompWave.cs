using System.Collections.Generic;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// The shockwave of the Rat King's stomp: a low cloud of dust that runs along the floor one way.
    /// It hurts the hero once if their feet are below its top as it passes, so it is jumped over. It
    /// stops at a wall or after its range.
    /// </summary>
    public class StompWave : MonoBehaviour
    {
        [Tooltip("Hearts lost when it catches the hero.")]
        [SerializeField] int damage = 1;
        [Tooltip("Units per second along the floor.")]
        [SerializeField] float speed = 7f;
        [Tooltip("How far it runs before fading, in world units.")]
        [SerializeField] float range = 14f;
        [Tooltip("How high above the floor it reaches; the hero's feet must be above this to clear it. Well under the 3.5 jump.")]
        [SerializeField] float height = 0.7f;
        [Tooltip("Half its width, for the hit check.")]
        [SerializeField] float halfWidth = 0.45f;
        [Tooltip("Dust left behind as it runs.")]
        [SerializeField] Color dustColor = new Color(0.5f, 0.45f, 0.36f, 0.85f);
        [Tooltip("Seconds between dust puffs.")]
        [SerializeField] float puffInterval = 0.05f;

        static readonly List<StompWave> running = new List<StompWave>();

        int direction = 1;
        float floorY;
        float travelled;
        float puffTimer;
        bool hit;
        Collider2D heroCollider;
        Health heroHealth;
        ContactFilter2D wallFilter;
        readonly Collider2D[] overlaps = new Collider2D[4];

        void OnEnable() => running.Add(this);
        void OnDisable() => running.Remove(this);

        /// <summary>Every wave still running puffs away (the Rat King roars or is beaten).</summary>
        public static void ClearAll()
        {
            for (int i = running.Count - 1; i >= 0; i--)
            {
                StompWave wave = running[i];
                PuffSpawner.Burst(wave.transform.position + Vector3.up * 0.3f, 3, 0.6f, 1.5f, wave.dustColor);
                wave.gameObject.SetActive(false);
                Destroy(wave.gameObject);
            }
        }

        /// <summary>Starts at <paramref name="from"/> (on the floor) running in <paramref name="dir"/> (-1 or 1).</summary>
        public void Launch(Vector2 from, int dir)
        {
            direction = dir >= 0 ? 1 : -1;
            floorY = from.y;
            transform.position = from;
            Vector3 scale = transform.localScale;
            transform.localScale = new Vector3(Mathf.Abs(scale.x) * direction, scale.y, scale.z);
            var hero = FindAnyObjectByType<PlayerMovement>();
            if (hero != null)
            {
                heroCollider = hero.GetComponent<Collider2D>();
                heroHealth = hero.GetComponent<Health>();
            }
            wallFilter = new ContactFilter2D { useTriggers = false };
        }

        void Update()
        {
            float step = speed * Time.deltaTime;
            Vector2 next = (Vector2)transform.position + new Vector2(direction * step, 0f);
            travelled += step;
            if (travelled >= range || HitsWall(next))
            {
                PuffSpawner.Burst(transform.position + Vector3.up * 0.3f, 4, 0.7f, 1.8f, dustColor);
                Destroy(gameObject);
                return;
            }
            transform.position = next;

            puffTimer -= Time.deltaTime;
            if (puffTimer <= 0f)
            {
                puffTimer = puffInterval;
                PuffSpawner.Spawn(next + new Vector2(0f, Random.Range(0.1f, height)), Random.Range(0.35f, 0.6f), new Vector2(-direction * 0.6f, 0.8f), dustColor);
            }

            if (!hit && heroCollider != null)
            {
                Bounds hero = heroCollider.bounds;
                bool feetLow = hero.min.y < floorY + height;
                bool overlapping = hero.max.x > next.x - halfWidth && hero.min.x < next.x + halfWidth;
                if (feetLow && overlapping)
                {
                    RunLog.Hit("Rat King stomp");
                    hit = heroHealth.TakeDamage(damage, next);
                }
            }
        }

        // A solid, unmoving collider just ahead at knee height (the arena's walls), not the hero or a rat.
        bool HitsWall(Vector2 next)
        {
            Vector2 probe = next + new Vector2(direction * halfWidth, height * 0.5f);
            int count = Physics2D.OverlapPoint(probe, wallFilter, overlaps);
            for (int i = 0; i < count; i++)
            {
                Rigidbody2D body = overlaps[i].attachedRigidbody;
                if (body == null || body.bodyType == RigidbodyType2D.Static)
                    return true;
            }
            return false;
        }
    }
}
