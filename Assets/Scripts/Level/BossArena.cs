using System.Collections;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Runs the boss fight. Its trigger covers the arena floor past the entrance; when the hero walks
    /// in, the gate drops behind them and the camera locks onto the arena; the first time in a run the
    /// hero stops and the Rat King's conversation plays (the `intro`); then the Rat King starts, his
    /// health bar shows and the boss music begins. When he's beaten the
    /// exit grate opens and the camera is freed (the Heart he drops is optional). The goal text
    /// follows along. If the Heart was already taken earlier in the run, the exit is simply open.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BossArena : MonoBehaviour
    {
        [SerializeField] RatKing king;
        [SerializeField] SlidingGate entranceGate;
        [SerializeField] SlidingGate exitGrate;
        [SerializeField] CameraFollow2D cameraFollow;
        [Tooltip("Where the camera is held during the fight.")]
        [SerializeField] Transform cameraSpot;
        [SerializeField] BossHealthBar healthBar;

        [Header("Goals")]
        [SerializeField] GoalText goalText;
        [SerializeField] string fightGoal = "Defeat the Rat King";
        [SerializeField] string escapeGoal = "Escape through the grate!";
        [Tooltip("Goal after dying with the Heart already taken.")]
        [SerializeField] string returnGoal = "Get back to the arena and escape";

        [Header("Rat King's Conversation")]
        [Tooltip("Played before the fight the first time in a run; after a death the fight starts straight away.")]
        [SerializeField] Conversation intro;
        [Tooltip("Seconds after the gate drops before the conversation starts (the hero stands still), so the camera has reached the arena.")]
        [SerializeField] float introDelay = 0.9f;

        bool started;

        void Start()
        {
            if (GameSession.HasHeart)
            {
                started = true;
                exitGrate.Open();
                goalText.Show(returnGoal);
            }
        }

        void OnEnable()
        {
            king.Defeated += OnKingDefeated;
            king.PhaseTwo += OnPhaseTwo;
            king.GetComponent<Health>().Died += OnKingDied;
        }

        void OnDisable()
        {
            king.Defeated -= OnKingDefeated;
            king.PhaseTwo -= OnPhaseTwo;
            king.GetComponent<Health>().Died -= OnKingDied;
        }

        void OnPhaseTwo() => healthBar.Flash();

        // The boss song cuts out on the final punch, with the King's explosion; the escape is silent.
        void OnKingDied() => Music.Stop();

        void OnTriggerEnter2D(Collider2D other)
        {
            if (started || other.attachedRigidbody == null || !other.attachedRigidbody.TryGetComponent(out PlayerMovement _))
                return;
            started = true;
            entranceGate.Close();
            cameraFollow.LockTo(cameraSpot.position);
            if (intro != null && !intro.Played)
                StartCoroutine(IntroThenFight(other.attachedRigidbody.GetComponent<PlayerMovement>()));
            else
                StartFight();
        }

        IEnumerator IntroThenFight(PlayerMovement hero)
        {
            hero.InputLocked = true;
            yield return new WaitForSeconds(introDelay);
            bool done = false;
            void OnDone() => done = true;
            intro.Finished += OnDone;
            intro.Play();
            yield return new WaitUntil(() => done);
            intro.Finished -= OnDone;
            hero.InputLocked = false;
            StartFight();
        }

        void StartFight()
        {
            king.StartFight();
            RunLog.BossStarted();
            healthBar.Show(king.Health);
            healthBar.SetNotch(king.PhaseLine);
            goalText.Show(fightGoal);
            Music.PlayBoss();
        }

        void OnKingDefeated()
        {
            healthBar.Hide();
            exitGrate.Open();
            cameraFollow.Unlock();
            goalText.Show(escapeGoal);
        }
    }
}
