using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

public class BuildScripts
{
    [MenuItem("TurboTuga/Build/Build WebGL (Auto)")]
    public static void BuildWebGL()
    {
        string[] scenes = new string[] { "Assets/Scenes/ForestScene.unity", "Assets/Scenes/CityScene.unity" };
        string path = "Builds/WebGLBuild";
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);

        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = scenes;
        buildPlayerOptions.locationPathName = path;
        buildPlayerOptions.target = BuildTarget.WebGL;
        buildPlayerOptions.options = BuildOptions.None;

        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        if (report.summary.result == BuildResult.Succeeded) Debug.Log("WebGL build succeeded: " + path);
        else Debug.LogWarning("WebGL build failed: " + report.summary.result);
    }

    [MenuItem("TurboTuga/Build/Build Android (Auto)")]
    public static void BuildAndroid()
    {
        string[] scenes = new string[] { "Assets/Scenes/ForestScene.unity", "Assets/Scenes/CityScene.unity" };
        string path = "Builds/AndroidBuild";
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);

        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = scenes;
        buildPlayerOptions.locationPathName = Path.Combine(path, "TurboTuga.apk");
        buildPlayerOptions.target = BuildTarget.Android;
        buildPlayerOptions.options = BuildOptions.None;

        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        if (report.summary.result == BuildResult.Succeeded) Debug.Log("Android build succeeded: " + path);
        else Debug.LogWarning("Android build failed: " + report.summary.result);
    }
}
