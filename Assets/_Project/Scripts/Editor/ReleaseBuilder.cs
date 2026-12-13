using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ReaperAndSouls.EditorTools
{
    /// <summary>
    /// Release settings (company, version, icon, WebGL options for itch.io) and one-click
    /// Windows / WebGL builds into the Builds folder at the project root.
    /// </summary>
    public static class ReleaseBuilder
    {
        private const string Company = "Qazmer_Company";
        private const string Product = "ReaperAndSouls";
        private const string Version = "1.0";
        private const string IconPath = "Assets/_Project/Art/GameIcon.png";
        private const string BuildFolder = "Builds";
        private const int WebWidth = 1280;
        private const int WebHeight = 720;

        [MenuItem("Tools/Reaper & Souls/Apply Release Settings")]
        public static void ApplyReleaseSettings()
        {
            PlayerSettings.companyName = Company;
            PlayerSettings.productName = Product;
            PlayerSettings.bundleVersion = Version;

            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            else EditorUtility.DisplayDialog("Release settings", $"Game icon not found at {IconPath}.", "OK");

            // itch.io does not send Content-Encoding headers: Gzip with the JS fallback always loads.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.defaultWebScreenWidth = WebWidth;
            PlayerSettings.defaultWebScreenHeight = WebHeight;

            AssetDatabase.SaveAssets();
        }

        [MenuItem("Tools/Reaper & Souls/Build Windows")]
        public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, Path.Combine("Windows", Product + ".exe"));

        [MenuItem("Tools/Reaper & Souls/Build WebGL")]
        public static void BuildWebGL() => Build(BuildTarget.WebGL, "WebGL");

        private static void Build(BuildTarget target, string relativePath)
        {
            ApplyReleaseSettings();

            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            string location = Path.Combine(BuildFolder, relativePath);
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = location,
                target = target,
                targetGroup = BuildPipeline.GetBuildTargetGroup(target),
                options = BuildOptions.None // release build: dev-only helpers stay off
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            string folder = Path.GetFullPath(Path.Combine(BuildFolder, Path.GetDirectoryName(relativePath) is { Length: > 0 } dir ? dir : relativePath));

            if (summary.result == BuildResult.Succeeded)
            {
                float megabytes = summary.totalSize / (1024f * 1024f);
                if (EditorUtility.DisplayDialog("Build", $"{target} build succeeded ({megabytes:0.0} MB).\n{folder}", "Open folder", "OK"))
                    EditorUtility.RevealInFinder(folder);
            }
            else
            {
                EditorUtility.DisplayDialog("Build", $"{target} build {summary.result}: {summary.totalErrors} error(s). See the Console.", "OK");
            }
        }
    }
}
