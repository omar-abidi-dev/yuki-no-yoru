using System;
using UnityEngine;
using UnityEngine.UI;

/// Helpers for building the screen in code. All sizes are in pixels of a 1290 x 2796 picture.
public static class Ui
{
    public static readonly Color Dark = new Color(.075f, .045f, .035f, .88f), Cream = new Color(.97f, .90f, .76f), Gold = new Color(.86f, .62f, .28f);
    static Font font;
    static Font rounded;
    static Sprite round, disc;
    public static Font Font => font != null ? font : font = Font.CreateDynamicFontFromOSFont(new[] { "Hiragino Mincho ProN", "HiraMinProN-W6", "Hiragino Sans" }, 48);
    public static Font Rounded => rounded != null ? rounded : rounded = Font.CreateDynamicFontFromOSFont(new[] { "Hiragino Maru Gothic ProN", "HiraMaruProN-W4", "Hiragino Sans" }, 48);
    public static Sprite Round => round != null ? round : round = Shape(64, 20);
    public static Sprite Disc => disc != null ? disc : disc = Shape(128, 64);

    static Sprite Shape(int size, float radius)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        float h = size / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(0, Mathf.Abs(x + .5f - h) - (h - radius)), dy = Mathf.Max(0, Mathf.Abs(y + .5f - h) - (h - radius));
                t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy))));
            }
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect, Vector4.one * Mathf.Min(radius, h - 1));
    }

    public static RectTransform Node(string name, Transform parent, params Type[] parts)
    {
        var go = new GameObject(name, typeof(RectTransform));
        foreach (var p in parts) go.AddComponent(p);
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    /// Fill part of the parent, given in fractions from the bottom left.
    public static RectTransform Fill(this RectTransform r, float x0 = 0, float y0 = 0, float x1 = 1, float y1 = 1)
    {
        r.anchorMin = new Vector2(x0, y0); r.anchorMax = new Vector2(x1, y1); r.offsetMin = r.offsetMax = Vector2.zero;
        return r;
    }

    public static RectTransform At(this RectTransform r, float x, float y, float w, float h)
    {
        r.anchorMin = r.anchorMax = new Vector2(x, y); r.sizeDelta = new Vector2(w, h); r.anchoredPosition = Vector2.zero;
        return r;
    }

    public static Image Panel(string name, Transform parent, Color color, Sprite sprite = null)
    {
        var i = Node(name, parent, typeof(Image)).GetComponent<Image>();
        i.color = color;
        if (sprite != null) { i.sprite = sprite; i.type = sprite == Disc ? Image.Type.Simple : Image.Type.Sliced; }
        return i;
    }

    public static Text Label(Transform parent, string s, int size, Color color, TextAnchor align = TextAnchor.MiddleCenter)
    {
        var t = Node("Label", parent, typeof(Text)).Fill().GetComponent<Text>();
        t.font = Font; t.fontSize = size; t.color = color; t.alignment = align; t.text = s; t.raycastTarget = false; t.lineSpacing = 1.25f;
        t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    public static Button Button(string name, Transform parent, string s, int size, Action click)
    {
        var i = Panel(name, parent, Dark, Round);
        var b = i.gameObject.AddComponent<Button>();
        b.targetGraphic = i;
        b.onClick.AddListener(() => click());
        Label(b.transform, s, size, Cream);
        return b;
    }

    public static void Clear(Transform t) { for (int i = t.childCount - 1; i >= 0; i--) { t.GetChild(i).gameObject.SetActive(false); UnityEngine.Object.Destroy(t.GetChild(i).gameObject); } }
}
