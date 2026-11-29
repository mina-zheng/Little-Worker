using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public class WebGLLinkerFix : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform == BuildTarget.WebGL)
        {
            string currentArgs = PlayerSettings.WebGL.emscriptenArgs;
            if (!currentArgs.Contains("-lembind"))
            {
                PlayerSettings.WebGL.emscriptenArgs = (currentArgs + " -lembind").Trim();
            }
        }
    }
}
