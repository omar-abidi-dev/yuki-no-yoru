using UnityEngine;
using UnityEngine.UI;

/// A few petals drifting slowly through the room. Very light for the phone.
public class Petals : MonoBehaviour
{
    const int Count = 6;
    readonly RectTransform[] petals = new RectTransform[Count];
    readonly float[] start = new float[Count];

    void Awake()
    {
        for (int i = 0; i < Count; i++)
        {
            var p = Ui.Panel("Petal", transform, new Color(1, .74f, .80f, 0), Ui.Disc);
            p.raycastTarget = false;
            petals[i] = p.rectTransform;
            start[i] = i * 13f / Count;
        }
    }

    void Update()
    {
        for (int i = 0; i < Count; i++)
        {
            float t = Mathf.Repeat(Time.time + start[i], 13f) / 13f, way = Time.time * .9f + i * 2.1f;
            petals[i].At(.06f + i * .17f + .05f * Mathf.Sin(way), .62f - .42f * t, 17, 17 * (.35f + .5f * Mathf.Abs(Mathf.Cos(way * 1.3f))));
            petals[i].localRotation = Quaternion.Euler(0, 0, way * 50);
            petals[i].GetComponent<Image>().color = new Color(1, .74f, .80f, .75f * Mathf.Clamp01(Mathf.Min(t, 1 - t) * 8));
        }
    }
}
