using UnityEditor;
using UnityEngine;

namespace NoRegRats
{
    /// <summary>
    /// Gives every image dropped into Assets/Art/ sprite import settings the first time it is
    /// imported: a single sprite with its pivot at the bottom centre, sized at the hero's drawing
    /// scale, and capped at 512 px so big drawings don't waste memory. Settings changed by hand later
    /// in the Inspector are kept, and replacing a PNG with a file of the same name keeps them too.
    /// </summary>
    class ArtImportSettings : AssetPostprocessor
    {
        const string ArtFolder = "Assets/Art/";

        // The hero is drawn about 1570 px tall and should be 1.8 units, the height of its collider.
        public const float PixelsPerUnit = 870f;
        const int MaxSize = 512;

        // Backgrounds fill the screen, so they keep more of their pixels.
        const string BackgroundFolder = ArtFolder + "Background/";
        const int BackgroundMaxSize = 2048;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtFolder) || !assetImporter.importSettingsMissing)
                return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.maxTextureSize = assetPath.StartsWith(BackgroundFolder) ? BackgroundMaxSize : MaxSize;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            settings.spriteMeshType = SpriteMeshType.Tight;
            importer.SetTextureSettings(settings);
        }

        // Unity can only compress a picture whose width and height (after any shrinking to its
        // max size) are multiples of 4; any other size is kept uncompressed, four times the memory.
        void OnPostprocessTexture(Texture2D texture)
        {
            if (!assetPath.StartsWith(ArtFolder))
                return;
            if (texture.width % 4 != 0 || texture.height % 4 != 0)
                Debug.LogWarning($"{assetPath} is {texture.width} x {texture.height} after import: not multiples of 4, so it can't be compressed and takes four times the memory. Add transparent pixels to make both sizes multiples of 4 (CLAUDE.md, \"Replacing art\").");
        }
    }
}
