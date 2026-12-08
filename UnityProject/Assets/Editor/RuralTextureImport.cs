using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public sealed class RuralTextureImport : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        bool props = assetPath.StartsWith("Assets/Resources/RuralProps/", StringComparison.Ordinal);
        bool trees = assetPath.StartsWith("Assets/Resources/RuralTrees/", StringComparison.Ordinal);
        bool architecture = assetPath.StartsWith("Assets/Resources/RuralArchitecture/", StringComparison.Ordinal);
        bool materials = assetPath.StartsWith("Assets/Resources/RuralRealism/", StringComparison.Ordinal)
            || assetPath.StartsWith("Assets/Resources/RuralStreet/", StringComparison.Ordinal)
            || assetPath.StartsWith("Assets/Resources/RuralSetDressing/", StringComparison.Ordinal);
        if (!props && !trees && !materials && !architecture)
            return;

        var importer = (TextureImporter)assetImporter;
        string map = Path.GetFileNameWithoutExtension(assetPath);
        bool surfaceMap = map == "Surface";
        bool sky = map == "Sky" || map == "RainSky";
        bool detailedBuilding = architecture && assetPath.StartsWith("Assets/Resources/RuralArchitecture/Detailed/", StringComparison.Ordinal)
            || assetPath.StartsWith("Assets/Resources/RuralRealism/Plaster/", StringComparison.Ordinal)
            || assetPath.StartsWith("Assets/Resources/RuralRealism/Timber/", StringComparison.Ordinal)
            || assetPath.StartsWith("Assets/Resources/RuralRealism/Roof/", StringComparison.Ordinal)
            || assetPath.StartsWith("Assets/Resources/RuralRealism/Masonry/", StringComparison.Ordinal);
        bool foliageAlbedo = map == "FernAlbedo" || map == "CanopyAlbedo" || map == "GrassAlbedo";
        importer.maxTextureSize = detailedBuilding ? 4096 : sky ? 2048 : 1024;
        importer.sRGBTexture = map == "BaseColor" || foliageAlbedo || (trees || architecture) && map.EndsWith("Color", StringComparison.Ordinal);
        importer.mipmapEnabled = !sky;
        importer.filterMode = sky ? FilterMode.Bilinear : FilterMode.Trilinear;
        importer.anisoLevel = sky ? 0 : 8;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.textureCompression = sky ? TextureImporterCompression.Uncompressed : TextureImporterCompression.Compressed;
        if (sky)
            importer.wrapModeV = TextureWrapMode.Clamp;

        if (map == "Normal" || map == "FernNormal" || (trees || architecture) && map.EndsWith("Normal", StringComparison.Ordinal))
            importer.textureType = TextureImporterType.NormalMap;
        if (foliageAlbedo)
        {
            importer.alphaIsTransparency = true;
            importer.mipMapsPreserveCoverage = true;
            importer.alphaTestReferenceValue = .4f;
        }
        if (surfaceMap)
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
    }
}
