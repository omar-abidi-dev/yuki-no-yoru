using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// Reminds you when an iPhone build still shows Google's test ads, which earn nothing.
public class AdCheck : IPostprocessBuildWithReport
{
    public int callbackOrder => 100;
    public void OnPostprocessBuild(BuildReport report)
    {
        if (report.summary.platform == BuildTarget.iOS && !AdMob.HasOwnIds)
            Debug.LogWarning("ADS: this build shows Google's TEST ads. Before the App Store, put your own ad unit numbers in Assets/Scripts/AdMob.cs and your app ID in Assets > Google Mobile Ads > Settings.");
    }
}
