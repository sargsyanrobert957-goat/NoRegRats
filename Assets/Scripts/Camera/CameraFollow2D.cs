using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// A calm camera in the style of Hollow Knight. It follows a focus point that only moves when the
    /// hero leaves a dead zone around it: walking within the zone, turning round and ordinary jumps
    /// leave the view still; walking past its left or right edge, or going too high or too low, pushes
    /// it along. On landing, the focus settles on the new floor height. It looks further down while
    /// the hero falls fast (dropping down a shaft), stays inside the level bounds, can be locked onto
    /// a spot (the boss arena) and can shake (ShakeActive), scaled down by <c>shakeScale</c>.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] Transform target;
        [Tooltip("Offset from the focus. A little upward shows more of what is above the player.")]
        [SerializeField] Vector2 offset = new Vector2(0f, 1.5f);
        [Tooltip("Roughly how many seconds the camera takes to catch up with its focus. Higher is calmer.")]
        [SerializeField] float followTime = 0.3f;

        [Header("Dead Zone")]
        [Tooltip("How far the hero can move left or right of the focus before the camera follows, in world units.")]
        [SerializeField] float deadZoneHalfWidth = 1.5f;
        [Tooltip("How far above the focus the hero can go before the camera follows up. Above a full jump (3.5), so jumping leaves the view still.")]
        [SerializeField] float deadZoneUp = 3.8f;
        [Tooltip("How far below the focus the hero can go before the camera follows down (stepping off a ledge, falling).")]
        [SerializeField] float deadZoneDown = 1f;
        [Tooltip("Seconds the focus takes to settle on a new floor height once the hero stands on it.")]
        [SerializeField] float floorSettleTime = 0.45f;

        [Header("Falling")]
        [Tooltip("How far further down the camera looks while the player falls fast.")]
        [SerializeField] float fallLookDown = 2.5f;
        [Tooltip("Falling faster than this (units per second) counts as falling fast.")]
        [SerializeField] float fallLookSpeed = 8f;

        [Header("Bounds")]
        [Tooltip("The view never shows anything outside this area (world units). Width 0 = no limit.")]
        [SerializeField] Rect bounds;

        [Header("Shake")]
        [Tooltip("How fast the camera jitters while shaking.")]
        [SerializeField] float shakeFrequency = 30f;
        [Tooltip("Every shake is multiplied by this. 1 = as strong as asked, 0 = no shaking.")]
        [SerializeField, Range(0f, 1f)] float shakeScale = 0.35f;

        static CameraFollow2D active;

        Camera cam;
        PlayerMovement movement;
        Vector2 focus;
        float focusYVelocity;
        Vector3 followPosition;
        Vector3 velocity;
        float fallOffset;
        float fallVelocity;
        float shakeStrength;
        float shakeTime;
        float shakeDuration;
        bool locked;
        Vector2 lockCenter;

        void Awake()
        {
            cam = GetComponent<Camera>();
            if (target != null)
            {
                movement = target.GetComponent<PlayerMovement>();
                focus = target.position;
            }
            followPosition = transform.position;
            active = this;
        }

        void OnDestroy()
        {
            if (active == this)
                active = null;
        }

        /// <summary>Shakes the scene's camera by up to <paramref name="strength"/> units (times its shakeScale), fading out over <paramref name="duration"/> seconds.</summary>
        public static void ShakeActive(float strength, float duration)
        {
            if (active == null)
                return;
            strength *= active.shakeScale;
            if (strength < active.shakeStrength * (active.shakeTime / Mathf.Max(active.shakeDuration, 0.0001f)))
                return;
            active.shakeStrength = strength;
            active.shakeTime = active.shakeDuration = duration;
        }

        /// <summary>Holds the camera on a fixed point until Unlock, e.g. while fighting the boss.</summary>
        public void LockTo(Vector2 center)
        {
            locked = true;
            lockCenter = center;
        }

        public void Unlock()
        {
            locked = false;
            // Follow on from where the hero is, not from where they entered the arena.
            if (target != null)
                focus = target.position;
        }

        /// <summary>Jumps the scene's camera straight to the target, e.g. after respawning at a checkpoint.</summary>
        public static void SnapActive()
        {
            if (active == null || active.target == null)
                return;
            active.focus = active.target.position;
            active.focusYVelocity = 0f;
            active.fallOffset = 0f;
            active.fallVelocity = 0f;
            active.velocity = Vector3.zero;
            Vector2 goal = active.ClampToBounds(active.focus + active.offset);
            active.followPosition = new Vector3(goal.x, goal.y, active.transform.position.z);
            active.transform.position = active.followPosition;
        }

        void LateUpdate()
        {
            if (target == null)
                return;

            Vector2 goal;
            if (locked)
            {
                goal = lockCenter;
            }
            else
            {
                MoveFocus(target.position);
                bool fallingFast = movement != null && movement.Velocity.y < -fallLookSpeed;
                fallOffset = Mathf.SmoothDamp(fallOffset, fallingFast ? -fallLookDown : 0f, ref fallVelocity, 0.25f);
                goal = focus + offset + new Vector2(0f, fallOffset);
            }

            goal = ClampToBounds(goal);
            var goal3 = new Vector3(goal.x, goal.y, transform.position.z);
            followPosition = Vector3.SmoothDamp(followPosition, goal3, ref velocity, followTime);

            // The shake is added on top of the smoothed position so it never builds up.
            Vector3 shake = Vector3.zero;
            if (shakeTime > 0f)
            {
                shakeTime -= Time.deltaTime;
                float strength = shakeStrength * Mathf.Clamp01(shakeTime / shakeDuration);
                float t = Time.time * shakeFrequency;
                shake = new Vector3(Mathf.PerlinNoise(t, 0f) - 0.5f, Mathf.PerlinNoise(0f, t) - 0.5f, 0f) * (2f * strength);
            }
            transform.position = followPosition + shake;
        }

        // The focus is pushed along only by the hero leaving the dead zone; standing on a floor, it
        // eases to that floor's height.
        void MoveFocus(Vector2 hero)
        {
            if (hero.x > focus.x + deadZoneHalfWidth)
                focus.x = hero.x - deadZoneHalfWidth;
            else if (hero.x < focus.x - deadZoneHalfWidth)
                focus.x = hero.x + deadZoneHalfWidth;

            if (movement == null || movement.IsGrounded)
                focus.y = Mathf.SmoothDamp(focus.y, hero.y, ref focusYVelocity, floorSettleTime);
            if (hero.y > focus.y + deadZoneUp)
                focus.y = hero.y - deadZoneUp;
            else if (hero.y < focus.y - deadZoneDown)
                focus.y = hero.y + deadZoneDown;
        }

        Vector2 ClampToBounds(Vector2 center)
        {
            if (bounds.width <= 0f || !cam.orthographic)
                return center;
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            center.x = bounds.width < 2f * halfWidth ? bounds.center.x : Mathf.Clamp(center.x, bounds.xMin + halfWidth, bounds.xMax - halfWidth);
            center.y = bounds.height < 2f * halfHeight ? bounds.center.y : Mathf.Clamp(center.y, bounds.yMin + halfHeight, bounds.yMax - halfHeight);
            return center;
        }
    }
}
