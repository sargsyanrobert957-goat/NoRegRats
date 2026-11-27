using System;
using System.Collections.Generic;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// What survives a death or reload: lives left, death count, whether the Heart was taken, the last
    /// checkpoint reached, the conversations already played, and the win/lose state and run time.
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

        static readonly HashSet<string> seenConversations = new HashSet<string>();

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
        }

        public static void Win()
        {
            endTime = Time.time;
            HasWon = true;
            GameWon?.Invoke();
        }

        public static void Lose()
        {
            HasLost = true;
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
            HasWon = false;
            HasLost = false;
            startTime = Time.time;
        }

        // Static values would otherwise carry over between Play sessions in the editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLaunch() => StartNewRun();
    }
}
