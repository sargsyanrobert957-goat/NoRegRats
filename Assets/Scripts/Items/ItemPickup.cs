using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// An item in the level: brass knuckles (punches hit harder), the skateboard (the Skate key
    /// dashes) or a piece of cheese (carried, eaten with the Eat key to heal a heart). It bobs in
    /// front of a sparkle. Walking into it takes it, with a chime, a puff and a line over the hero
    /// saying what it does and which key uses it. Taken items stay taken after a death (GameSession);
    /// cheese is left lying if the hero already carries the most they can.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ItemPickup : MonoBehaviour
    {
        public enum Kind { Knuckles, Skateboard, Cheese }

        [SerializeField] Kind kind;
        [Tooltip("Unique in the level, so a taken item stays taken after a death.")]
        [SerializeField] string id = "item";
        [SerializeField] float bobHeight = 0.12f;
        [Tooltip("Bobs per second, times 2π.")]
        [SerializeField] float bobSpeed = 3f;
        [Tooltip("The bobbing drawing (the sparkle behind stays put).")]
        [SerializeField] Transform art;
        [SerializeField] Color puffColor = new Color(1f, 0.9f, 0.45f, 0.95f);

        [Header("Messages")]
        [SerializeField] string knucklesLine = "Brass knuckles! Punches hit twice as hard.";
        [Tooltip("{0} is the Skate key.")]
        [SerializeField] string skateboardLine = "A skateboard! Press {0} to dash - in the air too.";
        [Tooltip("{0} is the Eat key.")]
        [SerializeField] string cheeseLine = "Cheese! Press {0} to eat it and heal.";
        [SerializeField] string fullLine = "My pockets are full of cheese.";
        [SerializeField] float lineSeconds = 3.5f;
        [Tooltip("Height of the line's bubble above the hero.")]
        [SerializeField] float aboveHero = 2.2f;

        Vector3 artStart;
        float fullTold;

        void Start()
        {
            if (GameSession.WasTaken(id))
            {
                gameObject.SetActive(false);
                return;
            }
            if (art != null)
                artStart = art.localPosition;
        }

        void Update()
        {
            if (art != null)
                art.localPosition = artStart + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            Rigidbody2D body = other.attachedRigidbody;
            if (body == null || !body.TryGetComponent(out PlayerMovement hero))
                return;

            string line;
            switch (kind)
            {
                case Kind.Knuckles:
                    GameSession.TakeKnuckles(id);
                    line = knucklesLine;
                    break;
                case Kind.Skateboard:
                    GameSession.TakeSkateboard(id);
                    line = string.Format(skateboardLine, KeyBindings.KeyName(KeyBindings.Control.Skate, 0));
                    break;
                default:
                    if (!GameSession.TakeCheese(id))
                    {
                        // Full: say so once in a while, leave it lying.
                        if (Time.time > fullTold + lineSeconds)
                        {
                            fullTold = Time.time;
                            Say(hero.transform, fullLine);
                        }
                        return;
                    }
                    line = string.Format(cheeseLine, KeyBindings.KeyName(KeyBindings.Control.Eat, 0));
                    break;
            }
            Sfx.Play(Sfx.Sound.Heart);
            PuffSpawner.Burst(transform.position + Vector3.up * 0.3f, 8, 0.8f, 2.5f, puffColor);
            Say(hero.transform, line);
            Destroy(gameObject);
        }

        void Say(Transform hero, string line)
        {
            var bubble = FindAnyObjectByType<SpeechBubble>();
            if (bubble != null)
                bubble.Say(hero, aboveHero, line, lineSeconds);
        }
    }
}
