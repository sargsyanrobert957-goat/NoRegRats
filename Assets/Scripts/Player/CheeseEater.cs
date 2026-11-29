using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NoRegRats
{
    /// <summary>
    /// The Eat key (E by default) eats a piece of carried cheese to heal a heart. With full hearts the
    /// cheese is kept and the cheese count shakes with a dull sound, so the press still gets an answer.
    /// </summary>
    [RequireComponent(typeof(Health), typeof(PlayerMovement))]
    public class CheeseEater : MonoBehaviour
    {
        [Tooltip("Hearts one piece of cheese heals.")]
        [SerializeField] int heal = 1;
        [SerializeField] Color crumbColor = new Color(1f, 0.82f, 0.35f, 0.95f);

        /// <summary>Raised when Eat is pressed but nothing happens (full hearts, or no cheese).</summary>
        public static event Action Refused;

        Health health;
        PlayerMovement movement;
        InputAction eatAction;

        void Awake()
        {
            health = GetComponent<Health>();
            movement = GetComponent<PlayerMovement>();
            eatAction = InputSystem.actions.FindAction("Player/Eat", throwIfNotFound: true);
        }

        void Update()
        {
            if (eatAction.WasPressedThisFrame() && !movement.InputLocked && !health.IsDead)
                Eat();
        }

        /// <summary>Eats a piece of cheese if there is one and a heart to heal; otherwise the refusal.</summary>
        public void Eat()
        {
            if (GameSession.Cheese > 0 && health.Current < health.Max)
            {
                GameSession.EatCheese();
                health.Heal(heal);
                Sfx.Play(Sfx.Sound.Heart);
                Vector2 mouth = (Vector2)transform.position + new Vector2(0.2f * movement.FacingDirection, 1.4f);
                PuffSpawner.Burst(mouth, 6, 0.45f, 2f, crumbColor);
            }
            else
            {
                Sfx.Play(Sfx.Sound.Blocked);
                Refused?.Invoke();
            }
        }
    }
}
