using System;
using UnityEngine;
using UnityEngine.UI;

/// Walking: arrows that lie on the floor, and the picture that slides when the player turns to another wall.
public partial class Game
{
    float slide; int slideDir;                  // slide goes from 1 (just turned) to 0 (arrived)
    const float SlideTime = .34f;
    static readonly Sprite[] arrows = new Sprite[3];

    /// kind: 0 left, 1 towards the player, 2 right. Drawn once in code: a flat arrow seen from standing height.
    static Sprite FloorSprite(int kind)
    {
        if (arrows[kind] != null) return arrows[kind];
        const int w = 300, h = 190; var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var px = new Color[w * h];
        var shape = new[] { new Vector2(-.80f, -.25f), new Vector2(-.02f, -.25f), new Vector2(-.02f, -.70f), new Vector2(.86f, 0), new Vector2(-.02f, .70f), new Vector2(-.02f, .25f), new Vector2(-.80f, .25f) };
        var p = new Vector2[shape.Length];
        for (int i = 0; i < p.Length; i++)
        {
            float u = shape[i].x, v = shape[i].y; if (kind == 0) u = -u; else if (kind == 1) (u, v) = (v, -u);
            p[i] = new Vector2(w / 2f + u * (1 - .20f * v) * 118, h / 2f + 6 + v * 72);      // nearer parts are wider, depth looks shorter
        }
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float d = Edge(p, new Vector2(x + .5f, y + .5f)), s = Edge(p, new Vector2(x + .5f, y + 11.5f));      // inside is negative
                float fill = Mathf.Clamp01(6.5f - d), line = Mathf.Clamp01(13.5f - d), shade = Mathf.Clamp01((22 - s) / 16) * .38f;
                var c = Color.Lerp(new Color(.17f, .09f, .05f), Color.Lerp(new Color(1f, .80f, .42f), new Color(1f, .95f, .80f), y / (float)h), fill); float a = Mathf.Max(line * .96f, shade);
                px[y * w + x] = new Color(Mathf.Lerp(.05f, c.r, line), Mathf.Lerp(.02f, c.g, line), Mathf.Lerp(.01f, c.b, line), a);
            }
        t.SetPixels(px); t.Apply(false, true); return arrows[kind] = Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect);
    }

    /// Distance from a point to the outline of a shape, negative inside.
    static float Edge(Vector2[] p, Vector2 q)
    {
        float best = float.MaxValue; bool inside = false;
        for (int i = 0, j = p.Length - 1; i < p.Length; j = i++)
        {
            Vector2 a = p[j], e = p[i] - a, r = q - a; best = Mathf.Min(best, (r - e * Mathf.Clamp01(Vector2.Dot(r, e) / e.sqrMagnitude)).sqrMagnitude);
            if (p[i].y > q.y != p[j].y > q.y && q.x < (p[j].x - p[i].x) * (q.y - p[i].y) / (p[j].y - p[i].y) + p[i].x) inside = !inside;
        }
        return inside ? -Mathf.Sqrt(best) : Mathf.Sqrt(best);
    }

    void FloorArrow(string name, int kind, Action go)
    {
        var hit = Ui.Panel(name, controls, Color.clear); hit.rectTransform.At(kind == 0 ? .125f : kind == 1 ? .5f : .875f, .154f, 300, 190);      // a big invisible area is easy to hit
        var b = hit.gameObject.AddComponent<Button>(); b.onClick.AddListener(() => { if (slide <= 0) { sfx.Tap(); go(); } });
        var i = Ui.Panel("Arrow", hit.transform, Color.white); i.sprite = FloorSprite(kind); i.raycastTarget = false; i.rectTransform.Fill(); b.targetGraphic = i;
        i.gameObject.AddComponent<ArrowNudge>().way = kind == 0 ? new Vector2(-1, 0) : kind == 1 ? new Vector2(0, -.6f) : new Vector2(1, 0);
    }

    static readonly string[] StoreWalls = { "cs_main", "cs_right", "cs_back", "cs_left" }, HallWalls = { "main", "rc_right", "rc_back", "rc_left" };

    /// The three arrows of a room with four walls. False when the player is not looking at a wall.
    bool WallArrows(string[] walls)
    {
        int at = Array.IndexOf(walls, View); if (at < 0) return false;
        void To(string name, int kind, int step, int dir) => FloorArrow(name, kind, () => Turn(walls[(at + step) % 4], dir));
        To(Tale.TurnLeft, 0, 3, -1); To(Tale.TurnRight, 2, 1, 1); To("TurnBack", 1, 2, 1); return true;
    }

    /// The arrow that steps back from a close-up.
    void BackArrow(Action go) => FloorArrow("Back", 1, go);

    /// Turn to another wall: the old picture slides out on one side and the new one comes in on the other.
    void Turn(string view, int dir)
    {
        Ui.Clear(ghost.transform); while (layers.childCount > 0) layers.GetChild(0).SetParent(ghost.transform, false);
        Go(view, false); slide = 1; slideDir = dir; Slide();
    }

    void Slide()
    {
        float w = stage.rect.width, k = slide * slide * (3 - 2 * slide); void X(RectTransform r, float x) => r.anchoredPosition = new Vector2(x, 0);
        X(picture.rectTransform, slideDir * k * w); X(layers, slideDir * k * w); X(ghost.rectTransform, slideDir * (k - 1) * w);
    }

    void StopSlide() { slide = 0; slideDir = 0; Slide(); Ui.Clear(ghost.transform); }

    /// True while the picture is sliding.
    bool Sliding()
    {
        if (slideDir == 0) return false;
        slide = Mathf.MoveTowards(slide, 0, Mathf.Min(Time.deltaTime, .05f) / SlideTime); Slide(); if (slide > 0) return true;
        ghost.color = Color.clear; StopSlide(); return false;
    }
}

/// A small, slow movement so the eye finds the arrow.
public class ArrowNudge : MonoBehaviour
{
    public Vector2 way; RectTransform r;
    void Awake() => r = (RectTransform)transform;
    void Update() => r.anchoredPosition = way * (9 * Mathf.Max(0, Mathf.Sin(Time.time * 2.6f)));
}
