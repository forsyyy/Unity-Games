using UnityEditor;
public static class WindowsBuild {
 public static readonly string[] Scenes = { "Assets/Scenes/Grove.unity", "Assets/Scenes/Grove2.unity", "Assets/Scenes/Grove3.unity", "Assets/Scenes/Grove4.unity", "Assets/Scenes/Grove5.unity" };
 public static void Run(){
  var result=BuildPipeline.BuildPlayer(Scenes,"Build/Scrolls.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(result.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
