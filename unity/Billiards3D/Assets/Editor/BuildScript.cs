using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildScript
{
    public static void BuildMacOS()
    {
        var scenePath = "Assets/Scenes/BilliardsMain.unity";
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };

        var outputDir = "Builds/macOS";
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        var outputPath = Path.Combine(outputDir, "Billiards3D.app");
        var report = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, outputPath, BuildTarget.StandaloneOSX, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new System.Exception($"Build failed: {report.summary.result}");
        }
    }
}
