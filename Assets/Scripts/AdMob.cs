using System;
using System.Collections;
using System.Collections.Concurrent;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

/// Google AdMob. Put your own ad unit numbers in the two lines below. While they are empty, Google's test ads are shown, which are safe to tap.
public class AdMob : MonoBehaviour, IAdSource
{
    const string MyVideo = "ca-app-pub-3633271666253179/7104312358";      // iPhone rewarded ad unit, looks like ca-app-pub-1234567890123456/1234567890
    const string MyBreak = "ca-app-pub-3633271666253179/4182635542";      // iPhone interstitial ad unit
    const string TestVideo = "ca-app-pub-3940256099942544/1712485313", TestBreak = "ca-app-pub-3940256099942544/4411468910";
    static string VideoId => Debug.isDebugBuild || MyVideo == "" ? TestVideo : MyVideo;
    static string BreakId => Debug.isDebugBuild || MyBreak == "" ? TestBreak : MyBreak;
    public static bool HasOwnIds => MyVideo != "" && MyBreak != "";

    readonly ConcurrentQueue<Action> later = new ConcurrentQueue<Action>();    // Google answers on other threads
    RewardedAd video; InterstitialAd page; bool started; int videoTries, pageTries;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (Application.platform != RuntimePlatform.IPhonePlayer) return;
        var g = new GameObject("AdMob"); DontDestroyOnLoad(g); Ads.Source = g.AddComponent<AdMob>();
    }

    void Update() { while (later.TryDequeue(out var a)) a(); }

    void Start()
    {
        // The privacy question is only shown where the law needs it (Europe, for example). In Japan nothing appears.
        ConsentInformation.Update(new ConsentRequestParameters(), error => later.Enqueue(() =>
        {
            if (error != null) { Debug.LogWarning("Consent: " + error.Message); Go(); return; }
            ConsentForm.LoadAndShowConsentFormIfRequired(e => later.Enqueue(Go));
        }));
        Go();
    }

    void Go()
    {
        if (started || !ConsentInformation.CanRequestAds()) return;
        started = true; MobileAds.Initialize(_ => later.Enqueue(() => { LoadVideo(); LoadPage(); }));
    }

    static float Wait(int tries) => Mathf.Min(300, 5 * Mathf.Pow(2, Mathf.Min(tries, 6)));
    IEnumerator Again(float seconds, Action a) { yield return new WaitForSecondsRealtime(seconds); a(); }

    void LoadVideo()
    {
        video?.Destroy(); video = null;
        RewardedAd.Load(VideoId, new AdRequest(), (ad, error) => later.Enqueue(() =>
        {
            if (error != null || ad == null) { StartCoroutine(Again(Wait(videoTries++), LoadVideo)); return; }
            videoTries = 0; video = ad;
        }));
    }

    void LoadPage()
    {
        page?.Destroy(); page = null;
        InterstitialAd.Load(BreakId, new AdRequest(), (ad, error) => later.Enqueue(() =>
        {
            if (error != null || ad == null) { StartCoroutine(Again(Wait(pageTries++), LoadPage)); return; }
            pageTries = 0; page = ad;
        }));
    }

    public bool Ready(AdKind kind) => kind == AdKind.Video ? video != null && video.CanShowAd() : page != null && page.CanShowAd();

    public void Show(AdKind kind, Action<bool?> closed)
    {
        if (kind == AdKind.Video)
        {
            bool watched = false;
            video.OnAdFullScreenContentClosed += () => later.Enqueue(() => { closed(watched); LoadVideo(); });
            video.OnAdFullScreenContentFailed += _ => later.Enqueue(() => { closed(null); LoadVideo(); });
            video.Show(_ => watched = true);
        }
        else
        {
            page.OnAdFullScreenContentClosed += () => later.Enqueue(() => { closed(true); LoadPage(); });
            page.OnAdFullScreenContentFailed += _ => later.Enqueue(() => { closed(null); LoadPage(); });
            page.Show();
        }
    }
}
