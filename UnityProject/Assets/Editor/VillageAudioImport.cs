using System;
using UnityEditor;
using UnityEngine;

public sealed class VillageAudioImport : AssetPostprocessor
{
    private void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith("Assets/Resources/RuralAudio/", StringComparison.Ordinal))
            return;

        var importer = (AudioImporter)assetImporter;
        bool music = assetPath.StartsWith("Assets/Resources/RuralAudio/Music/", StringComparison.Ordinal);
        importer.forceToMono = !music;
        AudioImporterSampleSettings settings = importer.defaultSampleSettings;
        settings.loadType = music ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
        settings.compressionFormat = music ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM;
        settings.quality = music ? .72f : 1f;
        importer.defaultSampleSettings = settings;

        if (music)
        {
            settings.loadType = AudioClipLoadType.CompressedInMemory;
            importer.SetOverrideSampleSettings("WebGL", settings);
        }
    }
}
