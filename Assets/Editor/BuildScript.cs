using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BuildAutomation
{
    public static class BuildScript
    {
        private static string[] GetEnabledScenes()
        {
            return EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();
        }

        public static void BuildAndroid()
        {
            var scenes = GetEnabledScenes();
            if (scenes.Length == 0)
            {
                Debug.LogError("No scenes found in Build Settings!");
                EditorApplication.Exit(1);
                return;
            }

            // Determine output extension from environment or default to apk
            var useAab = Environment.GetEnvironmentVariable("ANDROID_APP_BUNDLE") == "true";
            var extension = useAab ? "aab" : "apk";
            var outputPath = $"build/Android/DinoSurf.{extension}";

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.CompressWithLz4HC
            };

            if (useAab)
            {
                EditorUserBuildSettings.buildAppBundle = true;
            }

            Debug.Log($"[BuildScript] Starting Android build → {outputPath}");
            Debug.Log($"[BuildScript] Scenes: {string.Join(", ", scenes)}");

            var report = BuildPipeline.BuildPlayer(options);

            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[BuildScript] Build succeeded: {report.summary.totalSize} bytes");
                EditorApplication.Exit(0);
            }
            else
            {
                Debug.LogError($"[BuildScript] Build failed: {report.summary.result}");
                foreach (var step in report.steps)
                {
                    foreach (var msg in step.messages)
                    {
                        if (msg.type == LogType.Error || msg.type == LogType.Warning)
                            Debug.LogError($"[BuildScript] {msg.type}: {msg.content}");
                    }
                }
                EditorApplication.Exit(1);
            }
        }
    }
}
