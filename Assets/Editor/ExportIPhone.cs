using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// Makes the Xcode project in one click, next to the Unity project folder.
public static class ExportIPhone
{
    const string BundleId = "com.abidigame.yukinoyoru", Title = "Export for iPhone", Folder = "yukinoyoru-xcode";

    static void Say(string text) => EditorUtility.DisplayDialog(Title, text, "OK");

    [MenuItem("Sakura/Export for iPhone")]
    public static void Export()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS, BuildTarget.iOS))
        {
            Say("iOS Build Support is missing. Add it in Unity Hub (Installs > this version > Add modules), then restart Unity."); return;
        }
        // The ad library's iPhone steps are only compiled once the project is switched to iOS, so the export has to wait for that.
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
        {
            Say("Unity will now switch the project to iOS. This can take a while.\n\nWhen it has finished, click Sakura > Export for iPhone again.");
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS); return;
        }
        if (PlayerSettings.productName == "escape") AppSetup.Apply();
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);
        AssetDatabase.SaveAssets();

        string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", Folder));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" }, locationPathName = path,
            targetGroup = BuildTargetGroup.iOS, target = BuildTarget.iOS, options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
        {
            Say("The export did not work. Please send a photo of the red messages in the Console window."); return;
        }
        string plist = Path.Combine(path, "Info.plist");
        if (!File.Exists(plist) || !File.ReadAllText(plist).Contains("GADApplicationIdentifier"))
        {
            Say("The export finished, but the AdMob app ID is missing from it. Please send a photo of the Console window."); return;
        }
        EditorUtility.RevealInFinder(plist);
        Say("Done. Zip this whole folder and send it:\n\n" + path);
    }
}
