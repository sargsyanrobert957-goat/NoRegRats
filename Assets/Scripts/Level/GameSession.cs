using System;
using System.Collections.Generic;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// What survives a death or reload: lives left, death count, whether the Heart was taken, the last
    /// checkpoint reached, the conversations already played, the items taken (knuckles, skateboard,
    /// cheese carried, which pickups are gone), and the win/lose state and run time.
    /// </summary>
    public static class GameSession
    {
        /// <summary>Lives at the start of a run. Losing the last one ends the run.</summary>
        public const int StartingLives = 3;

        public static int Lives { get; private set; }
        public static int Deaths { get; private set; }
        public static bool HasHeart { get; set; }
        /// <summary>The furthest checkpoint reached this run (0 = the start); a death respawns there.</summary>
        public static int Checkpoint { get; set; }
        public static bool HasWon { get; private set; }
        public static bool HasLost { get; private set; }

        /// <summary>Seconds of play since the run started (game time, so pauses don't count).</summary>
        public static float RunTime => (HasWon ? endTime : Time.time) - startTime;

        /// <summary>Most cheese the hero can carry.</summary>
        public const int MaxCheese = 3;

        /// <summary>Brass knuckles taken: punches hit harder.</summary>
        public static bool HasKnuckles { get; private set; }
        /// <summary>Skateboard taken: the Skate key dashes.</summary>
        public static bool HasSkateboard { get; private set; }
        /// <summary>Cheese carried, eaten with the Eat key to heal a heart.</summary>
        public static int Cheese { get; private set; }
        /// <summary>Raised when an item is taken or cheese is eaten.</summary>
        public static event Action ItemsChanged;

        static readonly HashSet<string> seenConversations = new HashSet<string>();
        static readonly HashSet<string> takenItems = new HashSet<string>();

        /// <summary>Whether the pickup with this id was taken this run (so it isn't back after a death).</summary>
        public static bool WasTaken(string item) => takenItems.Contains(item ?? "");

        public static void TakeKnuckles(string item)
        {
            takenItems.Add(item ?? "");
            HasKnuckles = true;
            RunLog.Item("Brass knuckles");
            ItemsChanged?.Invoke();
        }

        public static void TakeSkateboard(string item)
        {
            takenItems.Add(item ?? "");
            HasSkateboard = true;
            RunLog.Item("Skateboard");
            ItemsChanged?.Invoke();
        }

        /// <summary>Picks up a piece of cheese unless the hero already carries the most they can. Returns whether it was taken.</summary>
        public static bool TakeCheese(string item)
        {
            if (Cheese >= MaxCheese)
                return false;
            takenItems.Add(item ?? "");
            Cheese++;
            RunLog.Item(item);
            ItemsChanged?.Invoke();
            return true;
        }

        /// <summary>Uses up a piece of cheese. Returns whether there was one.</summary>
        public static bool EatCheese()
        {
            if (Cheese <= 0)
                return false;
            Cheese--;
            RunLog.CheeseEaten();
            ItemsChanged?.Invoke();
            return true;
        }

        /// <summary>Whether the conversation with this id was played this run (so a death doesn't replay it).</summary>
        public static bool HasSeen(string conversation) => seenConversations.Contains(conversation ?? "");

        public static void MarkSeen(string conversation) => seenConversations.Add(conversation ?? "");

        static float startTime;
        static float endTime;

        /// <summary>Raised when the hero walks out of the arena's exit.</summary>
        public static event Action GameWon;
        /// <summary>Raised when the hero dies with no lives left.</summary>
        public static event Action GameLost;

        /// <summary>Counts a death and takes a life.</summary>
        public static void RecordDeath()
        {
            Deaths++;
            Lives = Mathf.Max(0, Lives - 1);
            RunLog.RecordDeath();
        }

        public static void Win()
        {
            endTime = Time.time;
            HasWon = true;
            RunLog.End("won");
            GameWon?.Invoke();
        }

        public static void Lose()
        {
            HasLost = true;
            RunLog.End("lost");
            GameLost?.Invoke();
        }

        /// <summary>Clears everything for a fresh run (e.g. Start or Restart from a menu).</summary>
        public static void StartNewRun()
        {
            Lives = StartingLives;
            Deaths = 0;
            HasHeart = false;
            Checkpoint = 0;
            seenConversations.Clear();
            takenItems.Clear();
            HasKnuckles = false;
            HasSkateboard = false;
            Cheese = 0;
            ItemsChanged?.Invoke();
            HasWon = false;
            HasLost = false;
            startTime = Time.time;
            RunLog.Begin();
        }

        // Static values would otherwise carry over between Play sessions in the editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLaunch() => StartNewRun();
    }
}
