using UnityEngine;

/// Small sounds made by code, so there are no files to license.
public class Sfx : MonoBehaviour
{
    AudioSource source;
    AudioClip tap, tick, get, open, wrong, shutter, bell;
    public bool On { get => PlayerPrefs.GetInt("sound", 1) == 1; set { PlayerPrefs.SetInt("sound", value ? 1 : 0); source.mute = !value; } }

    void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        gameObject.AddComponent<AudioListener>();
        source.mute = !On;
        tap = Make(.06f, t => Noise() * Fall(t, 90) * .25f + Tone(t, 520) * Fall(t, 70) * .2f);
        tick = Make(.07f, t => Noise() * Fall(t, 140) * .4f + Tone(t, 1500) * Fall(t, 110) * .2f);
        get = Make(.9f, t => (Tone(t, 880) * Fall(t, 5) + Late(t, .10f, 1318.5f, 5) + Late(t, .20f, 1760, 5)) * .2f);
        open = Make(.5f, t => Noise() * Fall(t, 60) * .5f + Tone(t, 150) * Fall(t, 14) * .5f + Late(t, .12f, 210, 18) * .5f);
        wrong = Make(.35f, t => (Tone(t, 165) + Tone(t, 174)) * Fall(t, 10) * .25f);
        shutter = Make(.25f, t => Noise() * (Fall(t, 70) + (t > .11f ? Fall(t - .11f, 60) : 0)) * .45f);
        bell = Make(2.4f, t => (Tone(t, 392) * Fall(t, 1.8f) + Tone(t, 786) * Fall(t, 2.6f) * .5f + Tone(t, 1181) * Fall(t, 4) * .25f) * .35f);
    }

    static float Tone(float t, float hz) => Mathf.Sin(2 * Mathf.PI * hz * t);
    static float Fall(float t, float speed) => Mathf.Exp(-t * speed);
    static float Late(float t, float from, float hz, float speed) => t < from ? 0 : Tone(t - from, hz) * Fall(t - from, speed);
    static float Noise() => Random.value * 2 - 1;

    static AudioClip Make(float seconds, System.Func<float, float> wave)
    {
        const int rate = 44100;
        var data = new float[(int)(seconds * rate)];
        for (int i = 0; i < data.Length; i++) data[i] = wave(i / (float)rate) * Mathf.Min(1, i / 60f) * Mathf.Min(1, (data.Length - i) / 400f);
        var clip = AudioClip.Create("sfx", data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public void Tap() => source.PlayOneShot(tap);
    public void Tick() => source.PlayOneShot(tick);
    public void Get() => source.PlayOneShot(get);
    public void Open() => source.PlayOneShot(open);
    public void Wrong() => source.PlayOneShot(wrong);
    public void Shutter() => source.PlayOneShot(shutter);
    public void Bell() => source.PlayOneShot(bell);
}
