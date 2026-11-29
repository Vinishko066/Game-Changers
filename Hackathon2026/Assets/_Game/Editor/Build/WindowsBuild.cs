using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GameChangers.EditorTools
{
    // One-click Windows builds for the demo laptop. Output goes to Builds/ next to Assets/ (ignored by git).
    public static class WindowsBuild
    {
        public const string GameName = "The Hackathon Effect";
        public const string ReleasePath = "Builds/" + GameName + "/" + GameName + ".exe";
        public const string DevelopmentPath = "Builds/" + GameName + " (Dev)/" + GameName + ".exe";

        [MenuItem("GameChangers/Build/Windows Release")]
        public static void BuildReleaseMenu() => Report(BuildRelease());

        [MenuItem("GameChangers/Build/Windows Development (F1, F9)")]
        public static void BuildDevelopmentMenu() => Report(Build(DevelopmentPath, BuildOptions.Development));

        public static BuildReport BuildRelease() => Build(ReleasePath, BuildOptions.None);

        public static BuildReport Build(string path, BuildOptions options)
        {
            string[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (scenes.Length == 0)
                throw new InvalidOperationException("No enabled scenes in Build Settings.");

            ApplyDemoPlayerSettings();
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
            var buildOptions = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = path,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = options
            };
            return BuildPipeline.BuildPlayer(buildOptions);
        }

        // The demo runs full screen at the laptop's native resolution, Alt+Enter still toggles a window,
        // and a second launch focuses the running game instead of opening another copy.
        public static void ApplyDemoPlayerSettings()
        {
            // The window title and the taskbar name.
            PlayerSettings.productName = GameName;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultIsNativeResolution = true;
            PlayerSettings.allowFullscreenSwitch = true;
            PlayerSettings.forceSingleInstance = true;
            PlayerSettings.visibleInBackground = true;
        }

        private static void Report(BuildReport report)
        {
            var summary = report.summary;
            string message = $"Windows build {summary.result}: {summary.outputPath}, {summary.totalSize / (1024 * 1024)} MB, " +
                $"{summary.totalErrors} errors, {summary.totalWarnings} warnings, {summary.totalTime.TotalSeconds:0} s";
            if (summary.result == BuildResult.Succeeded)
                Debug.Log(message);
            else
                Debug.LogError(message);
        }
    }
}
