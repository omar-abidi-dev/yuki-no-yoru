using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

/// Gives a project that still has Unity's first settings its real name, version, icon and portrait screen. Runs once; later changes in Player Settings are kept.
public static class AppSetup
{
    const string Icon = "Assets/Icon/app_icon.png";
    [InitializeOnLoadMethod] static void Later() => EditorApplication.delayCall += () => { if (PlayerSettings.productName == "escape") Apply(); };

    [MenuItem("Sakura/Set app name, version and icon")]
    public static void Apply()
    {
        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(Icon); if (icon == null) { Debug.LogWarning("No icon at " + Icon); return; }
        PlayerSettings.productName = "雪の夜のコンビニ"; PlayerSettings.bundleVersion = "1.0.0"; if (PlayerSettings.iOS.buildNumber == "0") PlayerSettings.iOS.buildNumber = "1";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        foreach (var kind in new[] { IconKind.Application, IconKind.Settings, IconKind.Notification, IconKind.Spotlight, IconKind.Store })
        {
            var sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.iOS, kind); if (sizes.Length > 0) PlayerSettings.SetIcons(NamedBuildTarget.iOS, sizes.Select(_ => icon).ToArray(), kind);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("APP " + PlayerSettings.productName + " " + PlayerSettings.bundleVersion + " " + PlayerSettings.defaultInterfaceOrientation + ", iPhone icons " + PlayerSettings.GetIcons(NamedBuildTarget.iOS, IconKind.Application).Count(i => i != null) + " of " + PlayerSettings.GetIconSizes(NamedBuildTarget.iOS, IconKind.Application).Length + ", store icon " + PlayerSettings.GetIcons(NamedBuildTarget.iOS, IconKind.Store).Count(i => i != null));
    }
}
