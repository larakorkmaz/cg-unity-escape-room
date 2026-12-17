using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Editor only. Use the batch command in the README to build a clean Windows release.
public static class WindowsRelease
{
    public static void Build()
    {
        string folder = Environment.GetEnvironmentVariable("LOCKED_ROOM_OUTPUT");
        if (string.IsNullOrEmpty(folder) || !Path.IsPathRooted(folder))
            throw new ArgumentException("Set LOCKED_ROOM_OUTPUT to an absolute folder path.");
        if (Directory.Exists(folder) && Directory.GetFileSystemEntries(folder).Length > 0)
            throw new IOException("Choose an empty output folder to avoid mixing releases.");

        string product = PlayerSettings.productName;
        string version = PlayerSettings.bundleVersion;
        try
        {
            PlayerSettings.productName = "The Locked Room";
            PlayerSettings.bundleVersion = "1.0";
            string[] scenes = { "Assets/Scenes/EscapeRoom.unity" };
            string exe = Path.Combine(folder, "The Locked Room.exe");
            BuildReport report = BuildPipeline.BuildPlayer(scenes, exe,
                BuildTarget.StandaloneWindows64, BuildOptions.None);
            Debug.Log($"Windows release {report.summary.result}, errors {report.summary.totalErrors}");
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Windows release failed. Check the Unity build log.");
        }
        finally
        {
            PlayerSettings.productName = product;
            PlayerSettings.bundleVersion = version;
        }
    }
}
