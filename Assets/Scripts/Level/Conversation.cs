using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NoRegRats
{
    /// <summary>
    /// A conversation: lines said one after another in the SpeechBubble, each by one of the speakers,
    /// calm (smooth bubble) or shouted (spiky bubble). The game is frozen while it plays; Enter (or
    /// gamepad South) writes the line out at once, then goes on to the next page or line. Played once
    /// per run: a death doesn't replay it. Started by a ConversationTrigger or by BossArena.
    /// </summary>
    public class Conversation : MonoBehaviour
    {
        [Serializable]
        public struct Speaker
        {
            [Tooltip("The name on the bubble's tag, and what Lines use to say who is talking.")]
            public string name;
            public Transform who;
            [Tooltip("Height of the bubble's tail tip above `who`'s position (just over the head), in world units.")]
            public float above;
            [Tooltip("Which way the bubble hangs from the head: -1 left, 1 right.")]
            public int side;
        }

        [Serializable]
        public struct Line
        {
            [Tooltip("One of the speakers' names.")]
            public string speaker;
            [TextArea(2, 5)]
            public string text;
            [Tooltip("Shouted: the spiky bubble.")]
            public bool shout;
        }

        [Tooltip("Remembered for the run once played (GameSession), so it isn't played again after a death.")]
        [SerializeField] string id;
        [SerializeField] SpeechBubble bubble;
        [SerializeField] Speaker[] speakers;
        [SerializeField] Line[] lines;
        [Tooltip("Enter is ignored for this long after a page appears, so a double press can't skip one unread.")]
        [SerializeField] float minPageTime = 0.25f;

        public static bool IsPlaying { get; private set; }
        public bool Played => GameSession.HasSeen(id);
        public event Action Finished;

        bool running;

        public void Play()
        {
            if (IsPlaying || lines == null || lines.Length == 0)
                return;
            StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            running = true;
            IsPlaying = true;
            GamePause.Freeze();
            foreach (Line line in lines)
            {
                Speaker speaker = Find(line.speaker);
                bubble.Show(speaker.who, speaker.above, line.speaker, line.text, line.shout, true, speaker.side);
                float shownAt = Time.unscaledTime;
                while (true)
                {
                    yield return null;
                    if (!AdvancePressed())
                        continue;
                    if (bubble.IsTyping)
                    {
                        bubble.FinishTyping();
                        continue;
                    }
                    if (Time.unscaledTime - shownAt < minPageTime)
                        continue;
                    if (bubble.NextPage())
                    {
                        shownAt = Time.unscaledTime;
                        continue;
                    }
                    break;
                }
            }
            bubble.Hide();
            GameSession.MarkSeen(id);
            End();
            Finished?.Invoke();
        }

        void End()
        {
            running = false;
            IsPlaying = false;
            GamePause.Unfreeze();
        }

        void OnDisable()
        {
            if (running)
                End();
        }

        Speaker Find(string name)
        {
            foreach (Speaker s in speakers)
                if (s.name == name)
                    return s;
            Debug.LogWarning($"Conversation {id}: no speaker called {name}.", this);
            return speakers.Length > 0 ? speakers[0] : default;
        }

        static bool AdvancePressed()
        {
            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;
            return (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
                || (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLaunch() => IsPlaying = false;
    }
}
