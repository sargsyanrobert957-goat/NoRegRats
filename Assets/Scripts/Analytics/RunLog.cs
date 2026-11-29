using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// In-game analytics for playtests and the showcase. Every run (from Start, Restart or Play
    /// Again to You Won, You Lost, starting over or closing the game) is written as one JSON file in
    /// `Analytics/` under the game's save folder (Application.persistentDataPath; on Windows
    /// %USERPROFILE%\AppData\LocalLow\Rob\NoRegRats\Analytics). It records how it ended, its length,
    /// the time spent in each part of the level, each death (where, in which part, and what hit
    /// last), the checkpoints and items reached and when, cheese eaten, and the Rat King fight. The
    /// file is rewritten after each death and at the end, so a crash loses little. Nothing is sent
    /// anywhere. `Analytics/MakeReport.ps1` (in the project folder) turns a folder of these into a
    /// report with graphs.
    /// </summary>
    public static class RunLog
    {
        [Serializable]
        public class Death
        {
            public float time;
            public float x;
            public float y;
            public string section;
            public string cause;
        }

        [Serializable]
        public class Moment
        {
            public string name;
            public float time;
        }

        [Serializable]
        public class SectionTime
        {
            public string name;
            public float seconds;
        }

        [Serializable]
        public class Boss
        {
            public bool reached;
            public float reachedAt;
            public int fightsStarted;
            public bool phaseTwo;
            public int timesTired;
            public int finishersMissed;
            public bool defeated;
            public float defeatedAt;
        }

        [Serializable]
        public class Run
        {
            public string runId;
            public string gameVersion;
            public string started;
            public string ended;
            /// <summary>won, lost, quit (started over or closed the game) or playing (not ended yet).</summary>
            public string outcome = "playing";
            public float seconds;
            public int deaths;
            public int livesLeft;
            public int heartsLeft;
            public int maxHearts;
            public int cheeseEaten;
            public List<Death> deathList = new List<Death>();
            public List<Moment> checkpoints = new List<Moment>();
            public List<Moment> items = new List<Moment>();
            public List<SectionTime> sections = new List<SectionTime>();
            public Boss boss = new Boss();
        }

        /// <summary>The parts of the level, in order; see <see cref="SectionAt"/>.</summary>
        public static readonly string[] Sections = { "Street", "Station", "Sewers", "Arena" };

        static Run run;
        static string lastHit = "unknown";
        static Transform hero;
        static Health heroHealth;

        /// <summary>Where the files go. Play in the Unity editor writes to a folder of its own, so
        /// testing never mixes with real players' runs.</summary>
        public static string Folder => Path.Combine(Application.persistentDataPath, Application.isEditor ? "Analytics (Editor)" : "Analytics");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnLaunch()
        {
            run = null;
            hero = null;
            Application.quitting -= OnQuit;
            Application.quitting += OnQuit;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void CreateTracker()
        {
            var go = new GameObject("Run Log");
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideInHierarchy;
            go.AddComponent<Tracker>();
        }

        /// <summary>The part of the level at a world position (the street is above ground, the station between it and the sewers, the arena past x 168).</summary>
        public static string SectionAt(Vector2 p)
        {
            if (p.y > -1f)
                return Sections[0];
            if (p.y > -9.5f)
                return Sections[1];
            return p.x < 168f ? Sections[2] : Sections[3];
        }

        /// <summary>A new run starts (GameSession.StartNewRun). A run still going is saved as quit.</summary>
        public static void Begin()
        {
            End("quit");
            run = new Run
            {
                runId = DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + "_" + Guid.NewGuid().ToString("N").Substring(0, 6),
                gameVersion = Application.version,
                started = DateTime.Now.ToString("s", CultureInfo.InvariantCulture),
            };
            foreach (string name in Sections)
                run.sections.Add(new SectionTime { name = name });
            lastHit = "unknown";
        }

        /// <summary>Remembers what last hurt the hero, the cause if this hit kills.</summary>
        public static void Hit(string cause) => lastHit = Clean(cause);

        public static void RecordDeath()
        {
            if (run == null)
                return;
            Vector2 at = hero != null ? (Vector2)hero.position : Vector2.zero;
            run.deathList.Add(new Death { time = GameSession.RunTime, x = at.x, y = at.y, section = SectionAt(at), cause = lastHit });
            run.deaths = run.deathList.Count;
            Save();
        }

        public static void Checkpoint(int index) => Note(run?.checkpoints, "Checkpoint " + index);

        public static void Item(string name) => Note(run?.items, name);

        public static void CheeseEaten()
        {
            if (run != null)
                run.cheeseEaten++;
        }

        public static void BossStarted()
        {
            if (run == null)
                return;
            if (!run.boss.reached)
            {
                run.boss.reached = true;
                run.boss.reachedAt = GameSession.RunTime;
            }
            run.boss.fightsStarted++;
        }

        public static void BossPhaseTwo()
        {
            if (run != null)
                run.boss.phaseTwo = true;
        }

        public static void BossTired()
        {
            if (run != null)
                run.boss.timesTired++;
        }

        public static void BossFinisherMissed()
        {
            if (run != null)
                run.boss.finishersMissed++;
        }

        public static void BossDefeated()
        {
            if (run == null)
                return;
            run.boss.defeated = true;
            run.boss.defeatedAt = GameSession.RunTime;
            Save();
        }

        /// <summary>The run ends: won, lost or quit. Runs that never really started (under 2 s of play) are dropped.</summary>
        public static void End(string outcome)
        {
            if (run == null)
                return;
            run.outcome = outcome;
            run.ended = DateTime.Now.ToString("s", CultureInfo.InvariantCulture);
            Save();
            run = null;
        }

        /// <summary>Opens the folder with the files (the title's Playtest Data link).</summary>
        public static void OpenFolder()
        {
            Directory.CreateDirectory(Folder);
            Application.OpenURL("file:///" + Folder.Replace('\\', '/'));
        }

        static void Note(List<Moment> list, string name)
        {
            if (list == null)
                return;
            foreach (Moment m in list)
                if (m.name == name)
                    return;
            list.Add(new Moment { name = name, time = GameSession.RunTime });
            Save();
        }

        static void OnQuit() => End("quit");

        static void Save()
        {
            if (run == null)
                return;
            float played = 0f;
            foreach (SectionTime s in run.sections)
                played += s.seconds;
            if (played < 2f && run.deathList.Count == 0)
                return;
            run.seconds = GameSession.RunTime;
            run.livesLeft = GameSession.Lives;
            if (heroHealth != null)
            {
                run.heartsLeft = heroHealth.Current;
                run.maxHearts = heroHealth.Max;
            }
            try
            {
                Directory.CreateDirectory(Folder);
                File.WriteAllText(Path.Combine(Folder, "run_" + run.runId + ".json"), JsonUtility.ToJson(run, true));
            }
            catch (Exception e)
            {
                Debug.LogWarning("RunLog: couldn't save the run. " + e.Message);
            }
        }

        static string Clean(string name)
        {
            if (string.IsNullOrEmpty(name))
                return "unknown";
            int clone = name.IndexOf("(Clone)", StringComparison.Ordinal);
            return (clone >= 0 ? name.Substring(0, clone) : name).Trim();
        }

        // Follows the hero across scene reloads: the time spent in each part of the level.
        class Tracker : MonoBehaviour
        {
            void Update()
            {
                if (hero == null)
                {
                    var movement = FindAnyObjectByType<PlayerMovement>();
                    if (movement == null)
                        return;
                    hero = movement.transform;
                    heroHealth = movement.GetComponent<Health>();
                }
                if (run == null || Time.timeScale <= 0f || TitleMenu.IsShowing)
                    return;
                string name = SectionAt(hero.position);
                for (int i = 0; i < run.sections.Count; i++)
                    if (run.sections[i].name == name)
                    {
                        run.sections[i].seconds += Time.deltaTime;
                        break;
                    }
            }
        }
    }
}
