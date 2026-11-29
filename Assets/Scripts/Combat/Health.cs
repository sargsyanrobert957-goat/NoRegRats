using System;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Hit points for the hero, rats and the Rat King. Other components react through its events.
    /// </summary>
    public class Health : MonoBehaviour
    {
        [Tooltip("Hit points when full.")]
        [SerializeField] int maxHealth = 3;
        [Tooltip("Seconds after a hit during which further hits are ignored. 0 for enemies.")]
        [SerializeField] float invulnerableTime;

        public int Current { get; private set; }
        public int Max => maxHealth;
        public bool IsDead { get; private set; }
        public bool IsInvulnerable => Time.time < invulnerableUntil;
        /// <summary>While set, hits don't land and raise Blocked instead (the Rat King between phases).</summary>
        public bool Shielded { get; set; }
        /// <summary>While set, reaching 0 doesn't kill: Current stays at 0 until Kill() or Heal (the tired Rat King).</summary>
        public bool HoldAtZero { get; set; }

        /// <summary>Raised after taking damage, with the amount and the world position the hit came from.</summary>
        public event Action<int, Vector2> Damaged;
        public event Action Died;
        /// <summary>Raised whenever Current or Max changes, e.g. for the hearts UI.</summary>
        public event Action Changed;
        /// <summary>Raised when a hit doesn't land because of the shield, with where it came from.</summary>
        public event Action<Vector2> Blocked;

        float invulnerableUntil;

        void Awake() => Current = maxHealth;

        /// <summary>Applies damage unless dead, shielded or still invulnerable. Returns whether it landed.</summary>
        public bool TakeDamage(int amount, Vector2 source)
        {
            if (amount <= 0 || IsDead || IsInvulnerable)
                return false;
            if (Shielded)
            {
                Blocked?.Invoke(source);
                return false;
            }

            Current = Mathf.Max(0, Current - amount);
            invulnerableUntil = Time.time + invulnerableTime;
            Damaged?.Invoke(amount, source);
            Changed?.Invoke();
            if (Current <= 0 && !HoldAtZero)
                Kill();
            return true;
        }

        /// <summary>Dies now, whatever is left (the finishing blow on the tired Rat King).</summary>
        public void Kill()
        {
            if (IsDead)
                return;
            IsDead = true;
            if (Current != 0)
            {
                Current = 0;
                Changed?.Invoke();
            }
            Died?.Invoke();
        }

        public void Heal(int amount)
        {
            if (IsDead)
                return;
            Current = Mathf.Min(maxHealth, Current + amount);
            Changed?.Invoke();
        }

        /// <summary>Changes the maximum, e.g. when the Heart item adds one.</summary>
        public void SetMax(int value, bool refill)
        {
            maxHealth = Mathf.Max(1, value);
            Current = refill ? maxHealth : Mathf.Min(Current, maxHealth);
            Changed?.Invoke();
        }

        /// <summary>Back to full health with no invulnerability, e.g. when respawning.</summary>
        public void Restore()
        {
            IsDead = false;
            Current = maxHealth;
            invulnerableUntil = 0f;
            Changed?.Invoke();
        }
    }
}
