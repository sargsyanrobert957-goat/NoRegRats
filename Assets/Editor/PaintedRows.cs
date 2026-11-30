using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace NoRegRats
{
    /// <summary>
    /// Controls painted onto the level, as on the start wall: a world-space canvas with, per row, the
    /// player's own keys in the hand-drawn capitals (ControlsWall rewrites them when the keys change),
    /// the artist's arrow, then the action: one of the artist's drawn words from StartWall/, or a word
    /// written once in the drawn capitals. Used by StartWallSetup and StreetPolishSetup.
    /// </summary>
    static class PaintedRows
    {
        internal const string Folder = "Assets/Art/Level/StartWall/";
        // The paint is laid out in canvas units, 100 to a world unit.
        internal const float CanvasScale = 0.01f;

        /// <summary>One row: the keys of `keys`, the arrow, then the drawn word `picture` (a PNG in
        /// Folder) or, without one, `written` in the drawn capitals.</summary>
        internal struct Row
        {
            public KeyBindings.Control[] keys;
            public string picture;
            public string written;

            public static Row Drawn(string picture, params KeyBindings.Control[] keys) => new Row { keys = keys, picture = picture };
            public static Row Writing(string written, params KeyBindings.Control[] keys) => new Row { keys = keys, written = written };
        }

        /// <summary>The paint's colour and layout, in canvas units.</summary>
        internal struct Style
        {
            public Color paint;
            public float capHeight;
            // The keys are right-aligned and end here; the arrow starts here.
            public float keysRight;
            public float arrowLeft;
            public float arrowHeight;
            // Between the arrow and the word.
            public float wordGap;
            // The middle of the first row, from the bottom, and the step down to the next.
            public float firstRowY;
            public float rowStep;
            // Degrees, for each row in turn, as if painted by hand.
            public float[] tilt;
        }

        /// <summary>Paints the rows on a new world-space canvas called `name`, `size` canvas units big,
        /// its bottom-left corner at `position` in the parent.</summary>
        internal static RectTransform Paint(Transform parent, string name, Vector3 position, Vector2 size, int sortingOrder, Row[] rows, Style style, DrawnAlphabet alphabet)
        {
            var paint = new GameObject(name, typeof(RectTransform));
            var area = (RectTransform)paint.transform;
            area.SetParent(parent, false);
            area.pivot = Vector2.zero;
            area.sizeDelta = size;
            area.localPosition = position;
            area.localScale = Vector3.one * CanvasScale;
            var canvas = paint.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = sortingOrder;
            var controlsWall = paint.AddComponent<ControlsWall>();
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Sprite arrowArt = Import("Arrow", 100f, SpriteAlignment.Center, 1024);
            // The words are drawn with capitals about 200 px tall; scaled so theirs match the keys'.
            float wordScale = style.capHeight * 1.25f / 200f;
            // The start wall's keys line is 70 tall with 44-point fallback text for 46-unit capitals.
            float lineHeight = style.capHeight * 70f / 46f;

            var so = new SerializedObject(controlsWall);
            SerializedProperty list = so.FindProperty("rows");
            list.arraySize = rows.Length;
            for (int i = 0; i < rows.Length; i++)
            {
                Row r = rows[i];
                // A row, tilted a little as if painted by hand.
                RectTransform row = Rect("Row " + (i + 1), area, new Vector2(0f, 0f), new Vector2(0f, style.firstRowY - i * style.rowStep), new Vector2(area.sizeDelta.x, style.rowStep), new Vector2(0f, 0.5f));
                row.localRotation = Quaternion.Euler(0f, 0f, style.tilt[i % style.tilt.Length]);

                RectTransform keysRect = Rect("Keys", row, new Vector2(0f, 0.5f), new Vector2(style.keysRight, 0f), new Vector2(style.keysRight - 10f, lineHeight), new Vector2(1f, 0.5f));
                var fallback = keysRect.gameObject.AddComponent<Text>();
                fallback.font = font;
                fallback.fontSize = Mathf.RoundToInt(style.capHeight * 44f / 46f);
                fallback.fontStyle = FontStyle.Bold;
                fallback.color = style.paint;
                fallback.alignment = TextAnchor.MiddleRight;
                fallback.horizontalOverflow = HorizontalWrapMode.Overflow;
                fallback.raycastTarget = false;
                fallback.enabled = false;
                DrawnText drawn = Drawn(keysRect, alphabet, style.capHeight, style.paint, DrawnText.Align.Right, fallback);

                Vector2 arrowSize = arrowArt.rect.size * (style.arrowHeight / arrowArt.rect.height);
                Picture(Rect("Arrow", row, new Vector2(0f, 0.5f), new Vector2(style.arrowLeft, 0f), arrowSize, new Vector2(0f, 0.5f)), arrowArt, style.paint);
                float wordLeft = style.arrowLeft + arrowSize.x + style.wordGap;
                if (!string.IsNullOrEmpty(r.picture))
                {
                    Sprite wordArt = Import(r.picture, 100f, SpriteAlignment.Center, 1024);
                    Vector2 wordSize = wordArt.rect.size * wordScale;
                    // A little high, as the words' tails (J, P) hang below the line.
                    Picture(Rect(r.picture, row, new Vector2(0f, 0.5f), new Vector2(wordLeft, wordSize.y * 0.05f), wordSize, new Vector2(0f, 0.5f)), wordArt, style.paint);
                }
                else
                {
                    // Written once here, as the menus write SKATE and EAT.
                    RectTransform wordRect = Rect(r.written, row, new Vector2(0f, 0.5f), new Vector2(wordLeft, 0f), new Vector2(area.sizeDelta.x - wordLeft, lineHeight), new Vector2(0f, 0.5f));
                    Drawn(wordRect, alphabet, style.capHeight, style.paint, DrawnText.Align.Left, null).SetText(r.written);
                }

                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                SerializedProperty controls = entry.FindPropertyRelative("controls");
                controls.arraySize = r.keys.Length;
                for (int k = 0; k < r.keys.Length; k++)
                    controls.GetArrayElementAtIndex(k).enumValueIndex = (int)r.keys[k];
                entry.FindPropertyRelative("keys").objectReferenceValue = drawn;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return area;
        }

        static DrawnText Drawn(RectTransform rect, DrawnAlphabet alphabet, float capHeight, Color color, DrawnText.Align alignment, Text fallback)
        {
            var drawn = rect.gameObject.AddComponent<DrawnText>();
            var so = new SerializedObject(drawn);
            so.FindProperty("alphabet").objectReferenceValue = alphabet;
            so.FindProperty("capHeight").floatValue = capHeight;
            so.FindProperty("color").colorValue = color;
            so.FindProperty("alignment").enumValueIndex = (int)alignment;
            so.FindProperty("fallback").objectReferenceValue = fallback;
            so.ApplyModifiedPropertiesWithoutUndo();
            return drawn;
        }

        internal static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Vector2 pivot)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        static void Picture(RectTransform rect, Sprite sprite, Color color)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.preserveAspect = true;
            image.raycastTarget = false;
        }

        /// <summary>Imports one of the start wall's pictures as a sprite with these settings.</summary>
        internal static Sprite Import(string name, float pixelsPerUnit, SpriteAlignment pivot, int maxSize)
        {
            string path = Folder + name + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)pivot;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            TextureImporterPlatformSettings platform = importer.GetDefaultPlatformTextureSettings();
            platform.maxTextureSize = maxSize;
            importer.SetPlatformTextureSettings(platform);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
