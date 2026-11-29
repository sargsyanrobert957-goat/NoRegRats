using System.Collections.Generic;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// A blob the Rat King throws up: it flies in an arc to a point on the floor and leaves a
    /// VomitPuddle there. It hurts the hero if it lands on them on the way.
    /// </summary>
    public class VomitBlob : MonoBehaviour
    {
        [Tooltip("Hearts lost if it lands on the hero.")]
        [SerializeField] int damage = 1;
        [SerializeField] VomitPuddle puddlePrefab;
        [Tooltip("Gravity on the arc, in units per second squared.")]
        [SerializeField] float gravity = 18f;
        [Tooltip("Half its size, for the hit check.")]
        [SerializeField] float radius = 0.25f;
        [SerializeField] Color dripColor = new Color(0.55f, 0.68f, 0.2f, 0.9f);

        static readonly List<GameObject> spawned = new List<GameObject>();

        Vector2 velocity;
        float floorY;
        Collider2D heroCollider;
        Health heroHealth;

        /// <summary>Every blob and puddle puffs away (the Rat King roars or is beaten).</summary>
        public static void ClearAll()
        {
            for (int i = spawned.Count - 1; i >= 0; i--)
            {
                GameObject go = spawned[i];
                if (go != null)
                {
                    PuffSpawner.Burst(go.transform.position, 3, 0.5f, 1.2f, new Color(0.55f, 0.68f, 0.2f, 0.8f));
                    go.SetActive(false);
                    Destroy(go);
                }
            }
            spawned.Clear();
        }

        internal static void Track(GameObject go) => spawned.Add(go);
        internal static void Untrack(GameObject go) => spawned.Remove(go);

        void OnEnable() => Track(gameObject);
        void OnDisable() => Untrack(gameObject);

        /// <summary>Flies from <paramref name="from"/> to land on the floor at <paramref name="landX"/> (floor height <paramref name="floor"/>) after <paramref name="time"/> seconds.</summary>
        public void Launch(Vector2 from, float landX, float floor, float time)
        {
            floorY = floor;
            transform.position = from;
            velocity = new Vector2((landX - from.x) / time, (floor - from.y + 0.5f * gravity * time * time) / time);
            var hero = FindAnyObjectByType<PlayerMovement>();
            if (hero != null)
            {
                heroCollider = hero.GetComponent<Collider2D>();
                heroHealth = hero.GetComponent<Health>();
            }
        }

        void Update()
        {
            velocity.y -= gravity * Time.deltaTime;
            Vector2 position = (Vector2)transform.position + velocity * Time.deltaTime;
            transform.position = position;
            transform.Rotate(0f, 0f, 400f * Time.deltaTime);
            if (Random.value < 0.3f)
                PuffSpawner.Spawn(position, 0.2f, -velocity * 0.1f, dripColor);

            if (heroCollider != null && heroCollider.bounds.Intersects(new Bounds(position, Vector3.one * radius * 2f)))
            {
                RunLog.Hit("Rat King vomit");
                heroHealth.TakeDamage(damage, position);
                Land(new Vector2(position.x, floorY));
                return;
            }
            if (velocity.y < 0f && position.y <= floorY)
                Land(new Vector2(position.x, floorY));
        }

        void Land(Vector2 at)
        {
            PuffSpawner.Burst(at + Vector2.up * 0.15f, 3, 0.4f, 1.5f, dripColor);
            if (puddlePrefab != null)
                Instantiate(puddlePrefab, at, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
