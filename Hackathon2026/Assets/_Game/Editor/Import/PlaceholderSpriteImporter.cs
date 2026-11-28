using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GameChangers.EditorTools
{
    public sealed class PlaceholderSpriteImporter : AssetPostprocessor
    {
        private const string PlaceholderFolder = "Assets/_Game/Art/Sprites/Placeholders/V3/";

        // Match the shared sprite scale in ARCHITECTURE §4.
        private const int PixelsPerUnit = 32;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(PlaceholderFolder, StringComparison.Ordinal)
                || !assetImporter.importSettingsMissing
                || !(assetImporter is TextureImporter importer))
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;

            string stem = Path.GetFileNameWithoutExtension(assetPath);
            bool bottomCenter = (stem.StartsWith("Obj_", StringComparison.Ordinal)
                || stem.StartsWith("Fut_", StringComparison.Ordinal))
                && !stem.EndsWith("Overlay", StringComparison.Ordinal);

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)(bottomCenter ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
            importer.SetTextureSettings(settings);
        }
    }
}
