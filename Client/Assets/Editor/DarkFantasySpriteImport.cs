using UnityEditor;
using UnityEngine;

public sealed class DarkFantasySpriteImport : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!IsKitArt(assetPath))
        {
            return;
        }

        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 400f;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.maxTextureSize = 4096;
        importer.textureCompression = TextureImporterCompression.Compressed;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.filterMode = FilterMode.Bilinear;
    }

    private static bool IsKitArt(string path)
    {
        return path.Replace('\\', '/').Contains("/Resources/Ui/Art/");
    }
}
