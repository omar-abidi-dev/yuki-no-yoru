using System;
using UnityEngine;

public enum AdKind { Video, Break }

/// Whatever shows the ads: AdMob on the phone, a stand-in for tests, or nothing.
public interface IAdSource
{
    bool Ready(AdKind kind);
    /// Shows the ad, then calls closed once: true when a video was watched to the end, false when it was closed early, null when it could not be shown.
    void Show(AdKind kind, Action<bool?> closed);
}

/// When ads appear. A player is never stuck because of an ad: with no internet or no ad, hints open for free.
public static class Ads
{
    public const float Rest = 180;              // seconds without a full-screen ad after any ad
    const float GiveUp = 150;                   // if an ad never reports back, stop waiting for it

    public static IAdSource Source;
    public static Func<float> Clock = () => Time.realtimeSinceStartup;
    static float quietUntil, waitingUntil;
    static int turn;

    public static bool VideoReady => Source != null && Source.Ready(AdKind.Video);

    /// Runs open after a video ad, or at once when there is no ad. Closing the video early does not open the hint.
    public static void Reward(Action open) => Play(AdKind.Video, watched => { if (watched != false) open(); });

    /// Call when a story or a daily puzzle is finished. The very first finish has no ad.
    public static void Break(Action then)
    {
        bool first = PlayerPrefs.GetInt("ad_finished", 0) == 0; PlayerPrefs.SetInt("ad_finished", 1);
        if (first || Clock() < quietUntil) then(); else Play(AdKind.Break, _ => then());
    }

    static void Play(AdKind kind, Action<bool?> then)
    {
        if (Clock() < waitingUntil) return;     // an ad is already on the screen
        if (Source == null || !Source.Ready(kind)) { then(null); return; }
        int mine = ++turn; waitingUntil = Clock() + GiveUp; AudioListener.pause = true;
        void Closed(bool? watched)
        {
            if (mine != turn) return; turn++;
            waitingUntil = 0; AudioListener.pause = false; if (watched != null) quietUntil = Clock() + Rest;
            then(watched);
        }
        try { Source.Show(kind, Closed); } catch (Exception e) { Debug.LogWarning("Ad failed: " + e.Message); Closed(null); }
    }

    /// Tests only.
    public static void Forget() { quietUntil = waitingUntil = 0; turn++; AudioListener.pause = false; PlayerPrefs.DeleteKey("ad_finished"); }
}
