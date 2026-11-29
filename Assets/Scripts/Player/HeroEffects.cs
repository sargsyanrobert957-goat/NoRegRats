using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Movement feel: dust and sound on take-off and landing (with a small camera shake), skid puffs
    /// when turning, and footsteps while running.
    /// </summary>
    [RequireComponent(typeof(PlayerMovement))]
    public class HeroEffects : MonoBehaviour
    {
        [SerializeField] Color dustColor = new Color(0.42f, 0.42f, 0.47f, 0.9f);
        [Tooltip("Ground distance between footstep puffs and sounds while running.")]
        [SerializeField] float strideLength = 1.5f;
        [Tooltip("Falling at least this fast (units per second) makes a hard landing: more dust and a camera shake.")]
        [SerializeField] float hardLandingSpeed = 15f;
        [Tooltip("Camera shake after a hard landing, in world units. Kept small; it was 0.18.")]
        [SerializeField] float landingShake = 0.06f;
        [Tooltip("Seconds the landing shake lasts.")]
        [SerializeField] float landingShakeTime = 0.12f;

        PlayerMovement movement;
        Collider2D bodyCollider;
        bool wasGrounded = true;
        int lastFacing;
        float fallSpeed;
        float strideProgress;

        void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            bodyCollider = GetComponent<Collider2D>();
        }

        void OnEnable()
        {
            movement.Jumped += OnJumped;
            movement.Dashed += OnDashed;
        }

        void OnDisable()
        {
            movement.Jumped -= OnJumped;
            movement.Dashed -= OnDashed;
        }

        // The skateboard dash: a whoosh and a burst of dust left behind, then a trail while it lasts.
        void OnDashed()
        {
            Sfx.Play(Sfx.Sound.Punch);
            Sfx.Play(Sfx.Sound.Push);
            CameraFollow2D.ShakeActive(0.08f, 0.1f);
            Vector2 behind = new Vector2(-movement.FacingDirection, 0.2f);
            PuffSpawner.Burst(Feet, 4, 0.8f, 2f, dustColor);
            PuffSpawner.Spawn(Feet, 1f, behind * 3f, dustColor);
        }
        void Start() => lastFacing = movement.FacingDirection;

        Vector2 Feet => new Vector2(bodyCollider.bounds.center.x, bodyCollider.bounds.min.y + 0.1f);

        void OnJumped()
        {
            Sfx.Play(Sfx.Sound.Jump);
            PuffSpawner.Spawn(Feet + Vector2.left * 0.2f, 0.9f, new Vector2(-1.2f, 0.2f), dustColor);
            PuffSpawner.Spawn(Feet + Vector2.right * 0.2f, 0.9f, new Vector2(1.2f, 0.2f), dustColor);
        }

        void Update()
        {
            Vector2 velocity = movement.Velocity;
            bool grounded = movement.IsGrounded;

            if (!grounded)
                fallSpeed = Mathf.Max(fallSpeed, -velocity.y);
            else if (!wasGrounded)
                Land();

            // A dust trail behind the skateboard.
            if (movement.IsDashing && Random.value < 0.6f)
                PuffSpawner.Spawn(Feet + new Vector2(-0.4f * movement.FacingDirection, 0f), 0.5f, new Vector2(-movement.FacingDirection, 0.5f), dustColor);

            if (grounded && Mathf.Abs(velocity.x) > 1f && !movement.IsDashing)
            {
                if (movement.FacingDirection != lastFacing)
                    PuffSpawner.Spawn(Feet - Vector2.right * (0.3f * movement.FacingDirection), 1f, new Vector2(-2f * movement.FacingDirection, 0.4f), dustColor);
                strideProgress += Mathf.Abs(velocity.x) * Time.deltaTime;
                if (strideProgress >= strideLength)
                {
                    strideProgress = 0f;
                    Sfx.Play(Sfx.Sound.Step);
                    PuffSpawner.Spawn(Feet - Vector2.right * (0.25f * movement.FacingDirection), 0.65f, new Vector2(-0.8f * movement.FacingDirection, 0.3f), dustColor);
                }
            }

            wasGrounded = grounded;
            lastFacing = movement.FacingDirection;
        }

        void Land()
        {
            bool hard = fallSpeed >= hardLandingSpeed;
            Sfx.Play(Sfx.Sound.Land);
            int puffs = hard ? 4 : 2;
            float speed = hard ? 3f : 1.6f;
            for (int i = 0; i < puffs; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float spread = 0.15f + 0.15f * (i / 2);
                PuffSpawner.Spawn(Feet + Vector2.right * (side * spread), hard ? 1.4f : 0.9f, new Vector2(side * speed, 0.3f), dustColor);
            }
            if (hard)
                CameraFollow2D.ShakeActive(landingShake, landingShakeTime);
            fallSpeed = 0f;
        }
    }
}
