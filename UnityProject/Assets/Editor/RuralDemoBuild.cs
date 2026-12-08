using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed class RuralDemoBuild : IPreprocessBuildWithReport
{
    private const string DemoScene = "Assets/Scenes/Demo.unity";
    private const string Executable = "RuralCultureDemo.exe";

    public int callbackOrder => 0;

    [MenuItem("Rural Demo/Build Windows Demo")]
    public static void BuildWindowsFromMenu()
    {
        string folder = EditorUtility.OpenFolderPanel("Windows demo output", "", "");
        if (!string.IsNullOrEmpty(folder))
            BuildWindows(folder);
    }

    public static void BuildWindowsFromCommandLine()
    {
        BuildWindows(CommandLineOutput());
    }

    public static void BuildWebFromCommandLine()
    {
        string folder = CommandLineOutput();
        Directory.CreateDirectory(folder);
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.WebGL.dataCaching = false;
        PlayerSettings.WebGL.threadsSupport = false;

        var settings = new BuildPlayerOptions
        {
            scenes = new[] { DemoScene },
            locationPathName = folder,
            target = BuildTarget.WebGL
        };
        BuildReport report = BuildPipeline.BuildPlayer(settings);
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException($"Web player build: {report.summary.result}.");
    }

    private static string CommandLineOutput()
    {
        string[] args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, "-ruralBuildOutput");
        if (index < 0 || index + 1 >= args.Length)
            throw new BuildFailedException("Specify -ruralBuildOutput followed by an output directory.");

        return args[index + 1];
    }

    private static void BuildWindows(string folder)
    {
        Directory.CreateDirectory(folder);
        var settings = new BuildPlayerOptions
        {
            scenes = new[] { DemoScene },
            locationPathName = Path.Combine(folder, Executable),
            target = BuildTarget.StandaloneWindows64
        };
        BuildReport report = BuildPipeline.BuildPlayer(settings);
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException($"Windows player build: {report.summary.result}.");

        foreach (string document in new[] { "试玩说明.md", "素材来源.md" })
        {
            string destination = Path.GetFullPath(Path.Combine(folder, document));
            if (!string.Equals(Path.GetFullPath(document), destination, StringComparison.OrdinalIgnoreCase))
                File.Copy(document, destination, true);
        }
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        // The village generates materials at runtime, so the player needs their shaders explicitly.
        UnityEngine.Object[] settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
        if (settings.Length == 0)
            throw new BuildFailedException("Could not load the project graphics settings.");

        var graphics = new SerializedObject(settings[0]);
        SerializedProperty shaders = graphics.FindProperty("m_AlwaysIncludedShaders");
        if (shaders == null)
            throw new BuildFailedException("Could not access Always Included Shaders.");

        AddShader(shaders, "Standard");
        AddShader(shaders, "Unlit/Color");
        AddShader(shaders, "Skybox/Panoramic");
        AddShader(shaders, "Skybox/Procedural");
        graphics.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
    }

    private static void AddShader(SerializedProperty array, string name)
    {
        Shader shader = Shader.Find(name);
        if (shader == null)
            throw new BuildFailedException($"Missing built-in shader: {name}.");

        for (int i = 0; i < array.arraySize; i++)
        {
            if (array.GetArrayElementAtIndex(i).objectReferenceValue == shader)
                return;
        }

        int newIndex = array.arraySize;
        array.InsertArrayElementAtIndex(newIndex);
        array.GetArrayElementAtIndex(newIndex).objectReferenceValue = shader;
    }
}
