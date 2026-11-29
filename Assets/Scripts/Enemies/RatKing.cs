using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// The boss, in two phases of `phaseHealth` each. After BossArena starts the fight he walks toward
    /// the hero and, after each rest, picks an attack by weight, each shown by the artist's drawings
    /// before it hurts: the bin throw (a bin thrown on an arc), the stomp (a dust shockwave runs both
    /// ways along the floor: jump it) and, in phase 2, throwing up (blobs that leave puddles). Phase 2
    /// rests less and walks faster. Between the phases he roars and can't be hurt (punches are
    /// blocked). When phase 2 runs out he doesn't die: he is tired, the punch key shows over him with a
    /// bar running out, and a punch before it does is the finishing blow (slow motion, his explosion,
    /// the Heart). Too late, and he gets up roaring with `comebackHealth` and phase 2 goes on.
    /// He bites on contact, except while tired.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Health))]
    public class RatKing : MonoBehaviour
    {
        enum State { Idle, Walking, Attacking, Roaring, Tired, Defeated }
        enum Move { Bin, Stomp, Vomit }

        [Header("Walking")]
        [SerializeField] float walkSpeed = 1.2f;
        [Tooltip("He stops walking when this close to the hero, horizontally. Keep it a little over half his width plus half the hero's (about 1.1), so he stops just short of biting and the hero has to step in to punch.")]
        [SerializeField] float stopDistance = 1.7f;
        [Tooltip("Seconds he walks between attacks (phase 1).")]
        [SerializeField] float restTime = 2f;

        [Header("Phases")]
        [Tooltip("Health of each phase; his Health's max should be twice this.")]
        [SerializeField] int phaseHealth = 12;
        [Tooltip("Phase 2 rests are this times phase 1's.")]
        [SerializeField] float phase2RestScale = 0.7f;
        [Tooltip("Phase 2 walking is this times phase 1's.")]
        [SerializeField] float phase2WalkScale = 1.3f;
        [Tooltip("Chance of each attack in phase 1: bin, stomp, vomit.")]
        [SerializeField] Vector3 phase1Weights = new Vector3(3f, 2f, 0f);
        [Tooltip("Chance of each attack in phase 2: bin, stomp, vomit.")]
        [SerializeField] Vector3 phase2Weights = new Vector3(2f, 2f, 2f);
        [Tooltip("Seconds he roars between the phases, unhurt.")]
        [SerializeField] float roarTime = 1.5f;

        [Header("Drawings")]
        [Tooltip("Standing (also walking, with a waddle, and tired, squashed and panting).")]
        [SerializeField] Sprite standingFrame;
        [Tooltip("Seconds each drawing of an attack shows.")]
        [SerializeField] float frameTime = 0.09f;
        [SerializeField] Sprite[] binFrames;
        [Tooltip("The bin leaves his hand on this drawing (0 = the first).")]
        [SerializeField] int binReleaseFrame = 5;
        [SerializeField] Sprite[] stompFrames;
        [Tooltip("His foot hits the floor on this drawing.")]
        [SerializeField] int stompImpactFrame = 6;
        [SerializeField] Sprite[] vomitFrames;
        [Tooltip("The vomit comes out from this drawing on.")]
        [SerializeField] int vomitSpitFrame = 9;
        [Tooltip("The open-mouthed drawings looped while he roars (first and last, from vomitFrames).")]
        [SerializeField] Vector2Int roarFrames = new Vector2Int(9, 12);

        [Header("Bin Throw")]
        [SerializeField] TrashProjectile trashPrefab;
        [Tooltip("Where the bin leaves his hand, from his feet. x points the way he faces.")]
        [SerializeField] Vector2 throwOrigin = new Vector2(0.8f, 2.4f);
        [Tooltip("Shortest and longest time the bin is in the air; longer for far throws, which also means higher arcs.")]
        [SerializeField] Vector2 flightTime = new Vector2(0.9f, 1.4f);
        [Tooltip("Throw distance covered per second of flight before the time is clamped; lower = higher, slower arcs.")]
        [SerializeField] float throwPace = 6f;

        [Header("Stomp")]
        [SerializeField] StompWave wavePrefab;
        [Tooltip("The dust cloud where his foot lands.")]
        [SerializeField] SpriteFlipbook stompDustPrefab;
        [Tooltip("Where the waves start, from his feet, forward.")]
        [SerializeField] float stompReach = 0.9f;
        [SerializeField] float stompShake = 0.35f;

        [Header("Throwing Up")]
        [SerializeField] VomitBlob blobPrefab;
        [Tooltip("Blobs per attack, landing spread around the hero.")]
        [SerializeField] int blobCount = 3;
        [Tooltip("How far apart the blobs land, in world units.")]
        [SerializeField] float blobSpread = 1.6f;
        [Tooltip("Where the vomit leaves his mouth, from his feet, forward.")]
        [SerializeField] Vector2 mouth = new Vector2(1.1f, 2.6f);
        [Tooltip("Seconds a blob is in the air.")]
        [SerializeField] float blobFlightTime = 0.8f;

        [Header("Tired And The Finishing Blow")]
        [Tooltip("Seconds the hero has to land the finishing punch.")]
        [SerializeField] float finishWindow = 3f;
        [Tooltip("Health he gets back if the window runs out (half a phase).")]
        [SerializeField] int comebackHealth = 6;
        [Tooltip("Seconds he takes getting up, unhurt.")]
        [SerializeField] float getUpTime = 1.2f;
        [Tooltip("Time scale during the finishing blow, and for how many real seconds.")]
        [SerializeField] Vector2 slowMotion = new Vector2(0.2f, 0.6f);
        [Tooltip("The box drawn round the key name (the controls window's key box).")]
        [SerializeField] Sprite keyBox;
        [SerializeField] DrawnAlphabet alphabet;
        [Tooltip("Height of the prompt's middle above his feet.")]
        [SerializeField] float promptHeight = 3.7f;
        [SerializeField] Color ink = new Color(0.1f, 0.1f, 0.1f);

        [Header("Defeat")]
        [SerializeField] HeartPickup heartPrefab;
        [Tooltip("Where the Heart appears, from his feet.")]
        [SerializeField] Vector2 heartOffset = new Vector2(0f, 1.2f);
        [Tooltip("Seconds the defeat poof takes.")]
        [SerializeField] float defeatTime = 0.5f;

        [Header("Look")]
        [Tooltip("Child holding the sprite. Mirrored to face the hero.")]
        [SerializeField] Transform visual;
        [Tooltip("Tick if the drawing faces right; the drawings face left.")]
        [SerializeField] bool artFacesRight;
        [SerializeField] float waddleBob = 0.08f;
        [SerializeField] float waddleTilt = 4f;
        [SerializeField] float waddleSpeed = 6f;

        public Health Health => health;
        public bool IsFighting { get; private set; }
        /// <summary>Where phase 2 starts, as a fraction of his full health (for the health bar's notch).</summary>
        public float PhaseLine => health.Max > 0 ? (float)phaseHealth / health.Max : 0.5f;
        /// <summary>Raised once he has been beaten and the Heart has dropped.</summary>
        public event Action Defeated;
        /// <summary>Raised when phase 2 starts (the health bar flashes).</summary>
        public event Action PhaseTwo;

        Rigidbody2D body;
        Collider2D bodyCollider;
        Health health;
        ContactDamage bite;
        SpriteRenderer spriteRenderer;
        Transform player;
        Vector3 visualPosition;
        Vector3 visualScale;
        float waddlePhase;
        int facing = -1;
        int phase = 1;
        State state = State.Idle;
        Coroutine routine;
        bool finished;
        GameObject prompt;
        RectTransform promptBar;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            health = GetComponent<Health>();
            bite = GetComponent<ContactDamage>();
            spriteRenderer = visual.GetComponent<SpriteRenderer>();
            visualPosition = visual.localPosition;
            visualScale = visual.localScale;
            if (standingFrame != null)
                spriteRenderer.sprite = standingFrame;
        }

        void Start()
        {
            if (GameSession.HasHeart)
            {
                gameObject.SetActive(false);
                return;
            }
            var movement = FindAnyObjectByType<PlayerMovement>();
            if (movement == null)
                return;
            player = movement.transform;
            foreach (Collider2D playerCollider in movement.GetComponents<Collider2D>())
                Physics2D.IgnoreCollision(bodyCollider, playerCollider);
        }

        void OnEnable()
        {
            health.Died += OnDied;
            health.Changed += OnHealthChanged;
            health.Damaged += OnDamaged;
        }

        void OnDisable()
        {
            health.Died -= OnDied;
            health.Changed -= OnHealthChanged;
            health.Damaged -= OnDamaged;
            // Never leave the game in slow motion.
            if (Time.timeScale > 0f && Time.timeScale < 1f)
                Time.timeScale = 1f;
        }

        public void StartFight()
        {
            IsFighting = true;
            health.HoldAtZero = true;
            Run(Fight(restTime * 0.5f));
        }

        void Run(IEnumerator next)
        {
            if (routine != null)
                StopCoroutine(routine);
            routine = StartCoroutine(next);
        }

        float Rest => phase == 1 ? restTime : restTime * phase2RestScale;
        float Walk => phase == 1 ? walkSpeed : walkSpeed * phase2WalkScale;

        // Walk toward the hero for a rest, attack, repeat.
        IEnumerator Fight(float firstRest)
        {
            float rest = firstRest;
            while (true)
            {
                state = State.Walking;
                Show(standingFrame);
                yield return new WaitForSeconds(rest);
                rest = Rest;
                FaceHero();
                state = State.Attacking;
                switch (PickMove())
                {
                    case Move.Bin: yield return BinThrow(); break;
                    case Move.Stomp: yield return Stomp(); break;
                    default: yield return ThrowUp(); break;
                }
            }
        }

        Move PickMove()
        {
            Vector3 w = phase == 1 ? phase1Weights : phase2Weights;
            float roll = UnityEngine.Random.value * (w.x + w.y + w.z);
            if (roll < w.x)
                return Move.Bin;
            return roll < w.x + w.y ? Move.Stomp : Move.Vomit;
        }

        IEnumerator BinThrow()
        {
            for (int i = 0; i < binFrames.Length; i++)
            {
                Show(binFrames[i]);
                if (i == binReleaseFrame)
                    ThrowBin();
                yield return new WaitForSeconds(frameTime);
            }
            Show(standingFrame);
        }

        void ThrowBin()
        {
            if (player == null)
                return;
            Vector2 origin = body.position + new Vector2(throwOrigin.x * facing, throwOrigin.y);
            Vector2 target = player.position;
            float time = Mathf.Clamp(Mathf.Abs(target.x - origin.x) / throwPace, flightTime.x, flightTime.y);
            Instantiate(trashPrefab).Launch(origin, target, time);
            Sfx.Play(Sfx.Sound.KingThrow);
        }

        IEnumerator Stomp()
        {
            for (int i = 0; i < stompFrames.Length; i++)
            {
                Show(stompFrames[i]);
                if (i == stompImpactFrame)
                {
                    Vector2 foot = body.position + new Vector2(stompReach * facing, 0f);
                    if (stompDustPrefab != null)
                        Instantiate(stompDustPrefab, foot, Quaternion.identity);
                    Instantiate(wavePrefab).Launch(foot + new Vector2(0.3f, 0f), 1);
                    Instantiate(wavePrefab).Launch(foot - new Vector2(0.3f, 0f), -1);
                    CameraFollow2D.ShakeActive(stompShake, 0.3f);
                    Sfx.Play(Sfx.Sound.Land);
                    Sfx.Play(Sfx.Sound.Gate);
                }
                // The raised foot holds a little longer: the warning.
                yield return new WaitForSeconds(i == stompImpactFrame - 1 ? frameTime * 3f : frameTime);
            }
            Show(standingFrame);
        }

        IEnumerator ThrowUp()
        {
            for (int i = 0; i < vomitFrames.Length; i++)
            {
                Show(vomitFrames[i]);
                if (i == vomitSpitFrame)
                    Spit();
                yield return new WaitForSeconds(frameTime);
            }
            Show(standingFrame);
        }

        void Spit()
        {
            if (player == null)
                return;
            Vector2 from = body.position + new Vector2(mouth.x * facing, mouth.y);
            float floor = body.position.y;
            for (int i = 0; i < blobCount; i++)
            {
                float offset = blobCount == 1 ? 0f : (i / (blobCount - 1f) - 0.5f) * 2f * blobSpread;
                Instantiate(blobPrefab).Launch(from, player.position.x + offset, floor, blobFlightTime + i * 0.08f);
            }
            Sfx.Play(Sfx.Sound.KingThrow);
        }

        void OnHealthChanged()
        {
            if (!IsFighting || finished)
                return;
            if (phase == 1 && health.Current <= phaseHealth && state != State.Roaring)
            {
                phase = 2;
                Run(Roar(roarTime, () => { PhaseTwo?.Invoke(); RunLog.BossPhaseTwo(); }, 0));
            }
            else if (health.Current <= 0 && state != State.Tired)
            {
                Run(Tired());
            }
        }

        // Unhurt, he staggers back and roars with his mouth open; then (after a heal, when getting up)
        // the fight goes on.
        IEnumerator Roar(float time, Action atStart, int heal)
        {
            state = State.Roaring;
            health.Shielded = true;
            ClearAttacks();
            atStart?.Invoke();
            body.linearVelocity = new Vector2(-facing * 3f, body.linearVelocity.y);
            Sfx.Play(Sfx.Sound.Roar);
            CameraFollow2D.ShakeActive(0.5f, time * 0.8f);
            PuffSpawner.Burst(bodyCollider.bounds.center, 10, 1.6f, 3.5f, new Color(0.55f, 0.5f, 0.53f, 0.9f));
            if (heal > 0)
                health.Heal(heal);
            for (float t = 0f; t < time; t += frameTime)
            {
                int span = Mathf.Max(1, roarFrames.y - roarFrames.x + 1);
                int index = roarFrames.x + Mathf.FloorToInt(t / frameTime) % span;
                Show(index < vomitFrames.Length ? vomitFrames[index] : standingFrame);
                yield return new WaitForSeconds(frameTime);
            }
            health.Shielded = false;
            yield return Fight(Rest * 0.5f);
        }

        // Out of health: tired, the prompt over him, waiting for the finishing punch.
        IEnumerator Tired()
        {
            state = State.Tired;
            ClearAttacks();
            if (bite != null)
                bite.enabled = false;
            Show(standingFrame);
            ShowPrompt(true);
            RunLog.BossTired();
            for (float t = 0f; t < finishWindow; t += Time.deltaTime)
            {
                if (promptBar != null)
                    promptBar.localScale = new Vector3(1f - t / finishWindow, 1f, 1f);
                yield return null;
            }
            // Too late: he gets up with half a phase.
            RunLog.BossFinisherMissed();
            ShowPrompt(false);
            if (bite != null)
                bite.enabled = true;
            yield return Roar(getUpTime, null, comebackHealth);
        }

        // A punch that lands while he's tired is the finishing blow.
        void OnDamaged(int amount, Vector2 source)
        {
            if (state != State.Tired || finished)
                return;
            finished = true;
            if (routine != null)
                StopCoroutine(routine);
            ShowPrompt(false);
            StartCoroutine(SlowMotion());
            health.Kill();
        }

        IEnumerator SlowMotion()
        {
            Time.timeScale = slowMotion.x;
            yield return new WaitForSecondsRealtime(slowMotion.y);
            // Unless a menu has frozen the game meanwhile.
            if (Time.timeScale > 0f)
                Time.timeScale = 1f;
        }

        void ClearAttacks()
        {
            TrashProjectile.PuffAll();
            StompWave.ClearAll();
            VomitBlob.ClearAll();
        }

        void FaceHero()
        {
            if (player != null)
                facing = player.position.x >= body.position.x ? 1 : -1;
        }

        void Show(Sprite sprite)
        {
            if (sprite != null)
                spriteRenderer.sprite = sprite;
        }

        void FixedUpdate()
        {
            Vector2 velocity = body.linearVelocity;
            if (state == State.Roaring)
            {
                // The stagger slides to a stop.
                velocity.x = Mathf.MoveTowards(velocity.x, 0f, 12f * Time.fixedDeltaTime);
                body.linearVelocity = velocity;
                return;
            }
            velocity.x = 0f;
            if (state == State.Walking && player != null && !health.IsDead)
            {
                float dx = player.position.x - body.position.x;
                facing = dx >= 0f ? 1 : -1;
                if (Mathf.Abs(dx) > stopDistance)
                    velocity.x = facing * Walk;
            }
            body.linearVelocity = velocity;
        }

        void LateUpdate()
        {
            if (health.IsDead)
                return;

            Vector2 scale = Vector2.one;
            float tilt = 0f, bob = 0f;
            if (state == State.Tired)
            {
                // Slumped and panting.
                float pant = Mathf.Sin(Time.time * 9f) * 0.03f;
                scale = new Vector2(1.05f - pant, 0.88f + pant);
                tilt = -facing * 6f;
            }
            else if (state == State.Walking && Mathf.Abs(body.linearVelocity.x) > 0.1f)
            {
                waddlePhase += Time.deltaTime * waddleSpeed;
                float step = Mathf.Sin(waddlePhase);
                bob = Mathf.Abs(step) * waddleBob;
                tilt = step * waddleTilt;
            }
            int mirror = artFacesRight ? facing : -facing;
            visual.localPosition = visualPosition + Vector3.up * bob;
            visual.localRotation = Quaternion.Euler(0f, 0f, tilt);
            visual.localScale = new Vector3(Mathf.Abs(visualScale.x) * scale.x * mirror, visualScale.y * scale.y, visualScale.z);

            if (prompt != null && prompt.activeSelf)
            {
                // Bobs gently so it catches the eye.
                prompt.transform.localPosition = new Vector3(0f, promptHeight + Mathf.Sin(Time.time * 6f) * 0.08f, 0f);
                prompt.transform.localScale = new Vector3(0.01f, 0.01f, 1f);
            }
        }

        // The punch key in its drawn box, with a bar under it that runs out.
        void ShowPrompt(bool show)
        {
            if (!show)
            {
                if (prompt != null)
                    prompt.SetActive(false);
                return;
            }
            if (prompt == null)
                BuildPrompt();
            prompt.SetActive(true);
            var label = prompt.GetComponentInChildren<DrawnText>(true);
            label.SetText(KeyBindings.KeyName(KeyBindings.Control.Punch, 0));
            var box = (RectTransform)label.transform.parent;
            box.sizeDelta = new Vector2(Mathf.Max(120f, label.Width + 80f), box.sizeDelta.y);
            promptBar.localScale = Vector3.one;
        }

        void BuildPrompt()
        {
            prompt = new GameObject("Finish Prompt", typeof(RectTransform));
            prompt.transform.SetParent(transform, false);
            var canvas = prompt.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 50;
            ((RectTransform)prompt.transform).sizeDelta = new Vector2(300f, 200f);
            // 100 canvas units to a world unit, like the start wall's paint.
            prompt.transform.localScale = new Vector3(0.01f, 0.01f, 1f);

            RectTransform box = UiRect("Key", prompt.transform, new Vector2(0f, 20f), new Vector2(120f, 100f));
            var boxImage = box.gameObject.AddComponent<Image>();
            boxImage.sprite = keyBox;
            boxImage.type = Image.Type.Sliced;
            // The frame drawn at the box's height, as if the whole drawing were scaled to it (as MenuSetup does).
            if (keyBox != null)
                boxImage.pixelsPerUnitMultiplier = canvas.referencePixelsPerUnit / keyBox.pixelsPerUnit * keyBox.rect.height / box.sizeDelta.y;
            RectTransform label = UiRect("Name", box, Vector2.zero, Vector2.zero);
            label.anchorMin = Vector2.zero;
            label.anchorMax = Vector2.one;
            label.gameObject.AddComponent<DrawnText>().Configure(alphabet, 44f, ink, DrawnText.Align.Centre);

            RectTransform back = UiRect("Bar Back", prompt.transform, new Vector2(0f, -50f), new Vector2(130f, 14f));
            back.gameObject.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 0.6f);
            promptBar = UiRect("Bar", back, Vector2.zero, Vector2.zero);
            promptBar.anchorMin = Vector2.zero;
            promptBar.anchorMax = Vector2.one;
            promptBar.pivot = new Vector2(0f, 0.5f);
            promptBar.offsetMin = new Vector2(2f, 2f);
            promptBar.offsetMax = new Vector2(-2f, -2f);
            promptBar.gameObject.AddComponent<Image>().color = new Color(1f, 0.85f, 0.3f, 1f);
        }

        static RectTransform UiRect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        void OnDied()
        {
            IsFighting = false;
            RunLog.BossDefeated();
            state = State.Defeated;
            if (routine != null)
                StopCoroutine(routine);
            ShowPrompt(false);
            Vector2 center = bodyCollider.bounds.center;
            bodyCollider.enabled = false;
            body.simulated = false;
            Sfx.Play(Sfx.Sound.KingDefeated);
            ClearAttacks();
            PuffSpawner.Burst(center, 14, 2.2f, 4f, new Color(0.55f, 0.5f, 0.53f, 0.95f));
            CameraFollow2D.ShakeActive(0.35f, 0.4f);
            StartCoroutine(Defeat());
        }

        IEnumerator Defeat()
        {
            Vector3 startScale = visual.localScale;
            Color startColor = spriteRenderer.color;
            for (float t = 0f; t < defeatTime; t += Time.deltaTime)
            {
                float k = t / defeatTime;
                visual.localScale = Vector3.Lerp(startScale, Vector3.zero, k * k);
                spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, 1f - k);
                yield return null;
            }
            Instantiate(heartPrefab, (Vector2)transform.position + heartOffset, Quaternion.identity);
            Defeated?.Invoke();
            gameObject.SetActive(false);
        }
    }
}
