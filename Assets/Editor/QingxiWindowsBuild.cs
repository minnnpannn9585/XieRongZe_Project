using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Qingxi.Editor
{
    public static class QingxiWindowsBuild
    {
        [MenuItem("Clearbrook/Build Windows x64 Player")]
        public static void Build()
        {
            const string output = "Builds/Clearbrook-Windows-x64/Clearbrook.exe";
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Windows build {report.summary.result} with {report.summary.totalErrors} errors.");

            Debug.Log($"Built Windows player at {report.summary.outputPath}");
        }
    }
}
