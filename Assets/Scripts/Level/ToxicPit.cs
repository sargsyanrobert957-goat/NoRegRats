using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// The toxic water at the bottom of the sewers' skateboard gap. The hero falling in loses a heart
    /// and is put back on the edge they jumped from (not killed outright, unless that was their last
    /// heart); a rat knocked in is gone with a green splash. The edges are where the hero's position
    /// (the middle of their body) goes.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ToxicPit : MonoBehaviour
    {
        [Tooltip("Hearts lost per fall.")]
        [SerializeField] int damage = 1;
        [Tooltip("Where the hero is put back on the left side of the gap (feet).")]
        [SerializeField] Transform leftEdge;
        [Tooltip("Where the hero is put back on the right side of the gap (feet).")]
        [SerializeField] Transform rightEdge;
        [SerializeField] Color splashColor = new Color(0.55f, 0.75f, 0.2f, 0.9f);

        Transform hero;
        Bounds pit;
        // The side of the gap the hero was last on: a fall puts them back there, not across it.
        bool cameFromLeft = true;

        void Start()
        {
            pit = GetComponent<Collider2D>().bounds;
            var movement = FindAnyObjectByType<PlayerMovement>();
            if (movement != null)
                hero = movement.transform;
        }

        void Update()
        {
            if (hero == null)
                return;
            if (hero.position.x < pit.min.x)
                cameFromLeft = true;
            else if (hero.position.x > pit.max.x)
                cameFromLeft = false;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            Rigidbody2D body = other.attachedRigidbody;
            if (body == null)
                return;
            if (body.TryGetComponent(out PlayerMovement hero))
            {
                Splash(body.position);
                Transform edge = cameFromLeft ? leftEdge : rightEdge;
                body.position = edge.position;
                hero.transform.position = edge.position;
                body.linearVelocity = Vector2.zero;
                Sfx.Play(Sfx.Sound.Hurt);
                // The hit comes from the pit, so the knockback throws the hero away from it.
                if (hero.TryGetComponent(out Health health))
                {
                    RunLog.Hit("Toxic water");
                    health.TakeDamage(damage, transform.position);
                }
            }
            else if (body.GetComponent<RatEnemy>() != null || body.GetComponent<RatShooter>() != null)
            {
                Splash(body.position);
                body.gameObject.SetActive(false);
            }
        }

        void Splash(Vector2 at) => PuffSpawner.Burst(at, 8, 0.8f, 3f, splashColor);
    }
}
