using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Editor utility để auto-configure audio import settings
/// </summary>
public class AudioImportConfig : EditorWindow
{
    private const string BGM_PATH = "Assets/Audio/BGM";
    private const string SFX_PATH = "Assets/Audio/SFX";

    [MenuItem("Tools/2048 Balls/Audio/Configure Audio Import Settings")]
    public static void ConfigureAllAudio()
    {
        int bgmConfigured = 0;
        int sfxConfigured = 0;

        // Configure BGM
        if (Directory.Exists(BGM_PATH))
        {
            bgmConfigured = ConfigureBGM();
        }
        else
        {
            Debug.LogWarning($"BGM folder not found: {BGM_PATH}");
        }

        // Configure SFX
        if (Directory.Exists(SFX_PATH))
        {
            sfxConfigured = ConfigureSFX();
        }
        else
        {
            Debug.LogWarning($"SFX folder not found: {SFX_PATH}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "Audio Import Configuration Complete",
            $"Configured {bgmConfigured} BGM files\n" +
            $"Configured {sfxConfigured} SFX files\n\n" +
            "BGM: Streaming, Vorbis 70%\n" +
            "SFX: Decompress On Load, PCM",
            "OK"
        );

        Debug.Log($"Audio import settings configured: {bgmConfigured} BGM, {sfxConfigured} SFX");
    }

    [MenuItem("Tools/2048 Balls/Audio/Configure BGM Only")]
    public static void ConfigureBGMOnly()
    {
        int count = ConfigureBGM();
        EditorUtility.DisplayDialog("BGM Configured", $"Configured {count} BGM files", "OK");
    }

    [MenuItem("Tools/2048 Balls/Audio/Configure SFX Only")]
    public static void ConfigureSFXOnly()
    {
        int count = ConfigureSFX();
        EditorUtility.DisplayDialog("SFX Configured", $"Configured {count} SFX files", "OK");
    }

    [MenuItem("Tools/2048 Balls/Audio/Create Audio Folders")]
    public static void CreateAudioFolders()
    {
        // Create main Audio folder
        if (!Directory.Exists("Assets/Audio"))
        {
            Directory.CreateDirectory("Assets/Audio");
        }

        // Create BGM folder
        if (!Directory.Exists(BGM_PATH))
        {
            Directory.CreateDirectory(BGM_PATH);
        }

        // Create SFX folders
        string[] sfxFolders = new string[]
        {
            "Assets/Audio/SFX",
            "Assets/Audio/SFX/UI",
            "Assets/Audio/SFX/Gameplay",
            "Assets/Audio/SFX/Merge",
            "Assets/Audio/SFX/Special"
        };

        foreach (string folder in sfxFolders)
        {
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
        }

        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "Audio Folders Created",
            "Audio folder structure created:\n\n" +
            "✓ Assets/Audio/BGM/\n" +
            "✓ Assets/Audio/SFX/\n" +
            "  ✓ UI/\n" +
            "  ✓ Gameplay/\n" +
            "  ✓ Merge/\n" +
            "  ✓ Special/\n\n" +
            "Now place your audio files in these folders!",
            "OK"
        );
    }

    private static int ConfigureBGM()
    {
        string[] audioFiles = Directory.GetFiles(BGM_PATH, "*.*", SearchOption.AllDirectories);
        int count = 0;

        foreach (string filePath in audioFiles)
        {
            if (IsAudioFile(filePath))
            {
                string assetPath = filePath.Replace("\\", "/");
                AudioImporter importer = AssetImporter.GetAtPath(assetPath) as AudioImporter;

                if (importer != null)
                {
                    // BGM Settings: Streaming, Vorbis, Stereo
                    importer.forceToMono = false; // Keep stereo
                    importer.loadInBackground = true;

                    // Default sample settings
                    AudioImporterSampleSettings sampleSettings = importer.defaultSampleSettings;
                    sampleSettings.loadType = AudioClipLoadType.Streaming;
                    sampleSettings.compressionFormat = AudioCompressionFormat.Vorbis;
                    sampleSettings.quality = 0.7f; // 70% quality
                    sampleSettings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                    sampleSettings.preloadAudioData = false; // Don't preload streaming audio

                    importer.defaultSampleSettings = sampleSettings;
                    importer.SaveAndReimport();

                    count++;
                    Debug.Log($"Configured BGM: {Path.GetFileName(filePath)}");
                }
            }
        }

        return count;
    }

    private static int ConfigureSFX()
    {
        string[] audioFiles = Directory.GetFiles(SFX_PATH, "*.*", SearchOption.AllDirectories);
        int count = 0;

        foreach (string filePath in audioFiles)
        {
            if (IsAudioFile(filePath))
            {
                string assetPath = filePath.Replace("\\", "/");
                AudioImporter importer = AssetImporter.GetAtPath(assetPath) as AudioImporter;

                if (importer != null)
                {
                    // SFX Settings: Decompress On Load, PCM, Mono
                    importer.forceToMono = true; // Convert to mono
                    importer.loadInBackground = false;

                    // Default sample settings
                    AudioImporterSampleSettings sampleSettings = importer.defaultSampleSettings;
                    sampleSettings.loadType = AudioClipLoadType.DecompressOnLoad;
                    sampleSettings.compressionFormat = AudioCompressionFormat.PCM;
                    sampleSettings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                    sampleSettings.preloadAudioData = true; // Preload SFX for instant playback

                    importer.defaultSampleSettings = sampleSettings;
                    importer.SaveAndReimport();

                    count++;
                    Debug.Log($"Configured SFX: {Path.GetFileName(filePath)}");
                }
            }
        }

        return count;
    }

    private static bool IsAudioFile(string filePath)
    {
        string ext = Path.GetExtension(filePath).ToLower();
        return ext == ".wav" || ext == ".mp3" || ext == ".ogg" || ext == ".aiff" || ext == ".aif";
    }
}
