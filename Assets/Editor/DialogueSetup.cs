using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Tools > NoRegRats > Set Up Dialogue: the drawn speech bubbles (Assets/Art/UI/Dialogue/) on the
    /// HUD's Speech object in place of the old plain one, the punctuation in the drawn alphabet, and
    /// Level1's two conversations: Jeremy's cheese rant a few steps into the street, looking at the
    /// rat on the power box (a tall trigger, so it fires on the ground or in the air) and the Rat King's
    /// conversation before the boss fight. Adds a conversation if it isn't there yet, and puts the
    /// current lines into both. Also
    /// removes the old SUBWAY joke sign at the start (hidden behind the start wall) and its line.
    /// Safe to run again.
    /// </summary>
    public static class DialogueSetup
    {
        const string ScenePath = "Assets/Scenes/Level1.unity";
        const string Folder = "Assets/Art/UI/Dialogue/";
        // The rat the rant is about stands on the power box around here.
        static readonly Vector2 PowerBoxRat = new Vector2(12f, 3f);
        // The rant starts this far before the rat: a few steps from the start, before the low
        // floating chunk at x 6 (the rat is on screen from the start).
        const float RantDistance = 7f;
        const string Hero = "JEREMY";
        const string King = "RAT KING";

        // Jeremy's rant, one bubble per line as written.
        static readonly (string speaker, string text, bool shout)[] RantLines =
        {
            (Hero, "THAT HAIRY ARMENIAN KID IS EATING MY CHEESE", true),
            (Hero, "oh wait…", false),
            (Hero, "They are more into kebabs", false),
            (Hero, "THAT RAT IS EATING MY CHEESE", true),
            (Hero, "MY…", true),
            (Hero, "...CHEESE…", true),
            (Hero, "I'M DONE WITH THIS FILTHY RATS STEALING EVERYTHING. IT'S TIME FOR THEM TO PAY", true),
        };

        // As written; the fight starts after Jeremy's last line.
        static readonly (string speaker, string text, bool shout)[] KingLines =
        {
            (King, "How many times do I have to tell them, do not let the pizza couriers into my space.", false),
            (King, "Uhhhhh whatever. Amateurs", false),
            (Hero, "ARE YOU THE ONE STEALING MY CHEESE?", true),
            (King, "...Huh?", false),
            (Hero, "My… cheese…?", false),
            (King, "Cheese…?", false),
            (Hero, "Yeah, like a yellow thing with holes in it. You're a rat dude, isn't that like a delicacy for your kind?", false),
            (King, "NOT ALL RATS EAT CHEESE YOU RACIST PIECE OF CRAP", true),
            (King, "IN FACT I...", true),
            (King, "Nevermind, just get out of here kid before I smack you in the face", false),
            (Hero, "NUH UH, I WILL MAKE YOU PAY FOR THIS", true),
        };

        [MenuItem("Tools/NoRegRats/Set Up Dialogue")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            // After opening the scene: opening one unloads assets nothing is holding yet.
            DrawnAlphabet alphabet = AlphabetSetup.Get();

            var speech = Object.FindAnyObjectByType<SpeechBubble>(FindObjectsInactive.Include);
            UseDrawnBubble(speech, alphabet);

            var player = Object.FindAnyObjectByType<PlayerMovement>();
            float heroAbove = HeadHeight(player.transform);

            RemoveStartJokeSign();
            AddRant(speech, player.transform, heroAbove);
            AddKingIntro(speech, player.transform, heroAbove);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("DialogueSetup: done.");
        }

        /// <summary>Gives the SpeechBubble the drawn art, removing the old plain bubble under it.</summary>
        internal static void UseDrawnBubble(SpeechBubble speech, DrawnAlphabet alphabet)
        {
            Transform old = speech.transform.Find("Bubble");
            if (old != null)
                Object.DestroyImmediate(old.gameObject);

            var so = new SerializedObject(speech);
            so.FindProperty("alphabet").objectReferenceValue = alphabet;
            so.FindProperty("calmBody").objectReferenceValue = Import("Bubble", new Vector4(92, 92, 92, 92), null);
            so.FindProperty("calmTail").objectReferenceValue = Import("Tail", Vector4.zero, new Vector2(21f / 90f, 8f / 84f));
            so.FindProperty("shoutBody").objectReferenceValue = Import("Shout", new Vector4(140, 140, 140, 140), null);
            so.FindProperty("shoutTail").objectReferenceValue = Import("ShoutTail", Vector4.zero, new Vector2(14f / 80f, 6f / 100f));
            so.FindProperty("enterKey").objectReferenceValue = Import("Enter", Vector4.zero, null);
            so.FindProperty("nameTag").objectReferenceValue = Import("NameTag", new Vector4(44, 44, 44, 44), null);
            so.FindProperty("fallbackFont").objectReferenceValue = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // The SUBWAY sign at the start (x 0, behind the start wall since that was built) and its
        // "NO RATS ALLOWED" line, which the rant cut short. The sign at the subway entrance stays.
        static void RemoveStartJokeSign()
        {
            GameObject line = GameObject.Find("Joke Sign Line");
            if (line == null)
                return;
            var trigger = line.GetComponent<SpeechTrigger>();
            var sign = trigger != null ? new SerializedObject(trigger).FindProperty("speaker").objectReferenceValue as Transform : null;
            if (sign != null && sign.position.x < 10f)
            {
                Debug.Log($"DialogueSetup: removed {sign.name} at {sign.position}.");
                Object.DestroyImmediate(sign.gameObject);
            }
            Object.DestroyImmediate(line);
        }

        static void AddRant(SpeechBubble speech, Transform hero, float heroAbove)
        {
            Transform street = GameObject.Find("Level").transform.Find("Subway");
            Transform existing = street.Find("Cheese Rant");
            if (existing != null)
            {
                SetLines(existing.GetComponent<Conversation>(), RantLines);
                return;
            }
            RatEnemy rat = Object.FindObjectsByType<RatEnemy>(FindObjectsInactive.Include)
                .OrderBy(r => Vector2.Distance(r.transform.position, PowerBoxRat)).First();

            var go = new GameObject("Cheese Rant");
            go.transform.SetParent(street, false);
            go.transform.position = new Vector3(rat.transform.position.x - RantDistance, 5f, 0f);
            var area = go.AddComponent<BoxCollider2D>();
            area.isTrigger = true;
            // Tall: from below the sidewalk to well over anything the hero can jump onto.
            area.size = new Vector2(1f, 14f);
            var conversation = go.AddComponent<Conversation>();
            Fill(conversation, "cheese-rant", speech,
                new[] { (Hero, hero, heroAbove, -1) }, RantLines);
            var trigger = go.AddComponent<ConversationTrigger>();
            var so = new SerializedObject(trigger);
            so.FindProperty("conversation").objectReferenceValue = conversation;
            so.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log($"DialogueSetup: cheese rant at x {go.transform.position.x:0.0}, about {rat.name} at {rat.transform.position}.");
        }

        static void AddKingIntro(SpeechBubble speech, Transform hero, float heroAbove)
        {
            var arena = Object.FindAnyObjectByType<BossArena>();
            var arenaSo = new SerializedObject(arena);
            var intro = (Conversation)arenaSo.FindProperty("intro").objectReferenceValue;
            if (intro != null)
            {
                SetLines(intro, KingLines);
                return;
            }
            var king = (RatKing)arenaSo.FindProperty("king").objectReferenceValue;

            var go = new GameObject("Rat King Conversation");
            go.transform.SetParent(arena.transform, false);
            var conversation = go.AddComponent<Conversation>();
            Fill(conversation, "rat-king", speech,
                new[] { (Hero, hero, heroAbove, 1), (King, king.transform, HeadHeight(king.transform), -1) }, KingLines);
            arenaSo.FindProperty("intro").objectReferenceValue = conversation;
            arenaSo.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Fill(Conversation conversation, string id, SpeechBubble speech,
            (string name, Transform who, float above, int side)[] speakers, (string speaker, string text, bool shout)[] lines)
        {
            var so = new SerializedObject(conversation);
            so.FindProperty("id").stringValue = id;
            so.FindProperty("bubble").objectReferenceValue = speech;
            SerializedProperty list = so.FindProperty("speakers");
            list.arraySize = speakers.Length;
            for (int i = 0; i < speakers.Length; i++)
            {
                SerializedProperty s = list.GetArrayElementAtIndex(i);
                s.FindPropertyRelative("name").stringValue = speakers[i].name;
                s.FindPropertyRelative("who").objectReferenceValue = speakers[i].who;
                s.FindPropertyRelative("above").floatValue = speakers[i].above;
                s.FindPropertyRelative("side").intValue = speakers[i].side;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            SetLines(conversation, lines);
        }

        // Writes the lines into a conversation (replacing what it had).
        static void SetLines(Conversation conversation, (string speaker, string text, bool shout)[] lines)
        {
            var so = new SerializedObject(conversation);
            SerializedProperty list = so.FindProperty("lines");
            list.arraySize = lines.Length;
            for (int i = 0; i < lines.Length; i++)
            {
                SerializedProperty l = list.GetArrayElementAtIndex(i);
                l.FindPropertyRelative("speaker").stringValue = lines[i].speaker;
                l.FindPropertyRelative("text").stringValue = lines[i].text;
                l.FindPropertyRelative("shout").boolValue = lines[i].shout;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Just over the top of the drawing, from the object's position.
        static float HeadHeight(Transform who)
        {
            var renderer = who.GetComponentInChildren<SpriteRenderer>(true);
            return renderer.bounds.max.y - who.position.y + 0.12f;
        }

        static Sprite Import(string name, Vector4 border, Vector2? pivot)
        {
            string path = Folder + name + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = pivot.HasValue ? (int)SpriteAlignment.Custom : (int)SpriteAlignment.Center;
            if (pivot.HasValue)
                settings.spritePivot = pivot.Value;
            settings.spriteBorder = border;
            importer.SetTextureSettings(settings);
            TextureImporterPlatformSettings platform = importer.GetDefaultPlatformTextureSettings();
            platform.maxTextureSize = 1024;
            importer.SetPlatformTextureSettings(platform);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
