using UnityEditor;
using UnityEngine;

namespace PAP.EditorTools
{
    /// <summary>Audio 폴더의 음원을 들여올 때, 오래 깔리는 것은 흘려 읽고 짧은 효과음은 미리 풀어 두게 한다.</summary>
    public class SoundImport : AssetPostprocessor
    {
        private const float Quality = 0.6f;

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(SoundBuilder.Folder)) return;
            string name = System.IO.Path.GetFileName(assetPath);
            bool isLong = assetPath.Contains("/BGM/") || name.StartsWith("Bed_");
            var importer = (AudioImporter)assetImporter;
            importer.loadInBackground = isLong;
            importer.defaultSampleSettings = new AudioImporterSampleSettings
            {
                loadType = isLong ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad,
                compressionFormat = AudioCompressionFormat.Vorbis,
                quality = Quality,
                sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate
            };
        }
    }
}
