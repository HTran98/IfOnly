#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace IfOnly.EditorTools
{
    public static class IfOnlyBuildTool
    {
        private const string BootstrapScenePath = "Assets/_Game/Scenes/Bootstrap.unity";
        private const string OutputPath = "Builds/Android/IfOnly_MVP.apk";

        [MenuItem("IfOnly/Build/Build Android Development APK")]
        public static void BuildAndroidDevelopmentApk()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.development = true;

            var options = new BuildPlayerOptions
            {
                scenes = new[] { BootstrapScenePath },
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.Development
            };

            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[IfOnly Build] Android APK built: {OutputPath} ({summary.totalSize} bytes)");
                return;
            }

            Debug.LogError($"[IfOnly Build] Android build failed: {summary.result}");
        }
    }
}
#endif
