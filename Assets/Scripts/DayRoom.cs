using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// The daily puzzle inside the store: look around the room, find today's place, and solve it on the real object.
public partial class Game
{
    /// Sunday first: the close-up, its width in metres, and where the place is in the room.
    static readonly (string spot, string picture, float wide, float x, float y, float size)[] Places =
    {
        ("fridge", "shop", .56f, .483f, .490f, 420), ("shelves", "shelf", .62f, .925f, .540f, 300), ("lamp", "lamp3", .50f, .478f, .795f, 420), ("register", "slip", .42f, .925f, .470f, 300),
        ("oden", "bento", .44f, .820f, .478f, 270), ("door", "lock", .46f, .684f, .485f, 260), ("freezer", "ice", .46f, .205f, .420f, 320),
    };
    static readonly Color Pen = new Color(.09f, .06f, .05f, .94f), Warm = new Color(1f, .66f, .26f);
    string place; float metre;                     // the open close-up, and how many pixels one metre is in it
    int slidFrom = -1;
    static Sprite halo;

    static Sprite ringSprite;
    static Sprite Ring
    {
        get
        {
            if (ringSprite != null) return ringSprite;
            const int n = 256; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float d = Mathf.Abs(new Vector2(x - 127.5f, y - 127.5f).magnitude - 116); t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(5.5f - d))); }
            t.Apply(); return ringSprite = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f));
        }
    }

    /// A soft round light.
    static Sprite Halo
    {
        get
        {
            if (halo != null) return halo;
            const int n = 128; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float d = Mathf.Clamp01(1 - new Vector2(x - 63.5f, y - 63.5f).magnitude / 63.5f); t.SetPixel(x, y, new Color(1, 1, 1, d * d)); }
            t.Apply(); return halo = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f));
        }
    }

    Image Shine(Transform parent, float x, float y, float size, Color c) { var i = Ui.Panel("Shine", parent, c); i.sprite = Halo; i.raycastTarget = false; i.rectTransform.At(x, y, size, size); return i; }

    // ---------------------------------------------------------------- the room
    public void OpenDay(DateTime day)
    {
        PuzzleDay = day; Puzzle = Daily.For(day); hintStep = hintsSeen = 0; done = false; slidFrom = -1; board = null; Resources.UnloadUnusedAssets();
        ShowRoom();
    }

    void ShowRoom()
    {
        int w = (int)PuzzleDay.DayOfWeek; var p = Places[w]; Backdrop("cs_main", Color.clear); board = null;
        var say = Ui.Panel("Say", overlay, Ui.Dark, Ui.Round); say.raycastTarget = false; say.rectTransform.Fill(.05f, .135f, .95f, .285f);
        var who = Ui.Label(Ui.Node("Who", say.transform).Fill(.05f, .74f, .95f, .95f), Texts.Who[w], 42, Ui.Gold, TextAnchor.MiddleLeft);
        var line = Ui.Label(Ui.Node("Line", say.transform).Fill(.05f, .30f, .95f, .74f), "「" + Texts.Visit[w][PuzzleDay.Month - 1] + "」", 46, Ui.Cream, TextAnchor.MiddleLeft);
        foreach (var a in data.views.Find(v => v.name == "cs_main").spots)      // everything else can be looked at too
        {
            if (a.name == p.spot || !Texts.StoreLook.TryGetValue(a.name, out var look)) continue;
            var b = Ui.Panel("Look_" + a.name, overlay, Color.clear); b.rectTransform.Fill(Mathf.Clamp01(a.x0), Mathf.Clamp01(a.y0), Mathf.Clamp01(a.x1), Mathf.Clamp01(a.y1));
            b.gameObject.AddComponent<Button>().onClick.AddListener(() => { sfx.Tap(); who.text = ""; line.text = look; });
        }
        var shine = Shine(overlay, p.x, p.y, p.size * 1.7f, new Color(1f, .70f, .25f, .80f)); shine.gameObject.AddComponent<Pulse>();
        var ring = Ui.Panel("Ring", overlay, new Color(1f, .86f, .50f, .95f)); ring.sprite = Ring; ring.raycastTarget = false; ring.rectTransform.At(p.x, p.y, p.size * .62f, p.size * .62f); ring.gameObject.AddComponent<Pulse>();
        var spot = Ui.Panel("Place", overlay, Color.clear, Ui.Disc); spot.rectTransform.At(p.x, p.y, p.size, p.size);
        spot.gameObject.AddComponent<Button>().onClick.AddListener(() => { sfx.Tap(); ShowPlace(); });

        var top = Ui.Panel("Top", overlay, Ui.Dark, Ui.Round); top.raycastTarget = false; top.rectTransform.At(.5f, .905f, 900, 210);
        Ui.Label(Ui.Node("Day", top.transform).Fill(0, .60f, 1, .95f), Texts.Day(PuzzleDay), 42, Ui.Gold); Ui.Label(Ui.Node("Name", top.transform).Fill(0, .06f, 1, .62f), Texts.PuzzleName[w], 68, Ui.Cream);
        Ui.Label(Ui.Node("Find", say.transform).Fill(.05f, .05f, .95f, .28f), Texts.FindPlace, 44, Warm);
        Ui.Button("Home", overlay, Texts.ToHome, 50, () => { sfx.Tap(); ShowHome(); }).GetComponent<RectTransform>().At(.5f, .078f, 420, 130);
    }

    // ---------------------------------------------------------------- the close-up
    void ShowPlace()
    {
        int w = (int)PuzzleDay.DayOfWeek; place = "dp_" + Places[w].picture; if (Puzzle is LampPuzzle lp && lp.size == 4) place = "dp_lamp4"; metre = 1290 / Places[w].wide;
        Backdrop(place, Color.clear); board = Ui.Node("Board", overlay).Fill();
        var tip = Ui.Panel("Tip", overlay, Ui.Dark, Ui.Round); tip.raycastTarget = false; tip.rectTransform.Fill(.05f, .125f, .95f, .235f);
        note = Ui.Label(Ui.Node("Note", tip.transform).Fill(.03f, .06f, .97f, .94f), Texts.Rule[w], 50, Ui.Cream); note.resizeTextForBestFit = true; note.resizeTextMinSize = 30; note.resizeTextMaxSize = 50; note.verticalOverflow = VerticalWrapMode.Truncate;
        Button B(string name, string s, float x, float y, Action a) { var b = Ui.Button(name, overlay, s, 46, a); b.image.color = new Color(.075f, .045f, .035f, .97f); b.GetComponent<RectTransform>().At(x, y, 290, 115); return b; }
        B("Leave", Texts.Back, .15f, .925f, () => { if (done) return; sfx.Tap(); ShowRoom(); });
        B("Again", Texts.Again, .5f, .925f, () => { if (done) return; sfx.Tap(); Puzzle.Reset(); slidFrom = -1; Rule(); Draw(); });
        Text hint = null;
        void Label() => hint.text = hintStep >= hintsSeen && hintStep > 0 && Ads.VideoReady ? Texts.VideoHintShort : Texts.Hint;
        void Open() { if (done || note == null) return; note.text = Puzzle.Hint(hintStep); note.color = Warm; hintsSeen = Mathf.Max(hintsSeen, hintStep + 1); hintStep = Mathf.Min(2, hintStep + 1); Label(); Draw(); }
        hint = B("DayHint", Texts.Hint, .85f, .925f, () => { if (done) return; sfx.Tap(); if (hintStep == 0 || hintStep < hintsSeen) Open(); else Ads.Reward(Open); }).GetComponentInChildren<Text>(); Label();
        Draw();
    }

    void Rule() { note.text = Texts.Rule[(int)PuzzleDay.DayOfWeek]; note.color = Ui.Cream; }

    /// Tap one thing in the close-up.
    void Play(string name)
    {
        if (done) return;
        sfx.Tick(); if (Puzzle is IcePuzzle before) slidFrom = before.at;
        Puzzle.Tap(name); if (Puzzle is IcePuzzle ice && ice.Stuck) { note.text = Texts.IceStuck; note.color = Warm; } Draw(); slidFrom = -1;
        if (Puzzle.Solved) { done = true; StartCoroutine(After(.7f, () => { if (done && board != null) Win(); })); }
    }

    Area Part(string name) => data.views.Find(v => v.name == place).spots.Find(a => a.name == name);

    /// A loose thing standing or lying on the given point of the picture.
    RawImage Thing(string name, bool top, float x, float y, float scale = 1, float dx = 0, float dy = 0)
    {
        var r = Raw(name, board); r.texture = Tex("dp_" + name + (top ? "_top" : "_front")); float s = .17f * metre * scale; r.rectTransform.At(x, y, s, s);
        r.rectTransform.anchoredPosition = new Vector2(dx, dy + s * (top ? .045f : .280f)); return r;
    }

    Button Hot(string name, float x, float y, float w, float h, float dy = 0)
    {
        var i = Ui.Panel(name, board, Color.clear); i.rectTransform.At(x, y, w, h); i.rectTransform.anchoredPosition = new Vector2(0, dy); var b = i.gameObject.AddComponent<Button>(); b.onClick.AddListener(() => Play(name)); return b;
    }
    Button Hot(string name, Area a) => Hot(name, (a.x0 + a.x1) / 2, (a.y0 + a.y1) / 2, (a.x1 - a.x0) * 1290, (a.y1 - a.y0) * 2796);

    Text Inked(string s, float x, float y, float dx, float dy, float w, int size, Color c, TextAnchor align = TextAnchor.MiddleCenter)
    {
        var r = Ui.Node("Ink", board); r.At(x, y, w, size * 1.6f); r.anchoredPosition = new Vector2(dx, dy); var t = Ui.Label(r, s, size, c, align); t.horizontalOverflow = HorizontalWrapMode.Overflow; if (size < 60) t.fontStyle = FontStyle.Bold; return t;
    }

    void Draw()
    {
        Ui.Clear(board);
        switch (Puzzle)
        {
            case ShelfPuzzle p: DrawShelf(p); break;
            case LampPuzzle p: DrawLamps(p); break;
            case ReceiptPuzzle p: DrawSlip(p); break;
            case BentoPuzzle p: DrawBento(p); break;
            case LockPuzzle p: DrawLock(p); break;
            case IcePuzzle p: DrawIce(p); break;
            case ShoppingPuzzle p: DrawShop(p); break;
        }
    }

    void DrawShelf(ShelfPuzzle p)
    {
        var a = Part("paper"); var k = Part("plank"); int n = p.now.Length; float row = Mathf.Min(118, 800f / p.clues.Count), mid = (a.y0 + a.y1) / 2;
        for (int i = 0; i < p.clues.Count; i++) Inked("・" + p.clues[i], .5f, mid, 0, ((p.clues.Count - 1) / 2f - i) * row, 960, 54, Pen, TextAnchor.MiddleLeft);
        for (int i = 0; i < n; i++)
        {
            float x = Mathf.Lerp(k.x0, k.x1, (i + .5f) / n), up = p.picked == i ? 52 : 0; int g = p.goods[p.now[i]];
            if (up > 0) Shine(board, x, k.y0 + .045f, 380, new Color(1, .74f, .32f, .75f));
            Thing(Daily.Icon[g], false, x, k.y0, 1, 0, up); Thing("price", false, x, k.y0 - .041f); Inked(Texts.Goods[g], x, k.y0 - .041f, 0, .014f * metre, 220, 38, Pen);
            Hot("c" + i, x, k.y0, (k.x1 - k.x0) * 1290 / n, 420, 90);
        }
    }

    void DrawLamps(LampPuzzle p)
    {
        for (int i = 0; i < p.on.Length; i++)
        {
            var a = Part("c" + i); if (!p.on[i]) continue;
            var r = Raw("On", board); r.texture = Tex(place + "_on"); r.rectTransform.Fill(a.x0, a.y0, a.x1, a.y1); r.uvRect = new Rect(a.x0, a.y0, a.x1 - a.x0, a.y1 - a.y0);
        }
        for (int i = 0; i < p.on.Length; i++)
        {
            var a = Part("c" + i); float x = (a.x0 + a.x1) / 2, y = (a.y0 + a.y1) / 2, w = (a.x1 - a.x0) * 1290; if (p.on[i]) Shine(board, x, y, w * 1.75f, new Color(1f, .50f, .10f, .55f));
            if (p.marks.Contains(i)) { var m = Ui.Panel("Mark", board, new Color(.85f, .10f, .08f), Ui.Disc); m.raycastTarget = false; m.rectTransform.At(a.x1 - .035f, a.y1 - .016f, 58, 58); }
            Hot("c" + i, a);
        }
    }

    void DrawSlip(ReceiptPuzzle p)
    {
        var a = Part("paper"); var g = Part("goods"); var t = Part("tiles"); float h = Mathf.Min(176, 940f / p.lines.Count), mid = (a.y0 + a.y1) / 2; int n = p.now.Length;
        for (int i = 0; i < p.lines.Count; i++)
        {
            var l = p.lines[i]; float y = ((p.lines.Count - 1) / 2f - i) * h, x = -430;
            if (i > 0) { var rule = Ui.Panel("Rule", board, new Color(.45f, .10f, .08f, .35f)); rule.raycastTarget = false; rule.rectTransform.At(.5f, mid, 990, 3); rule.rectTransform.anchoredPosition = new Vector2(0, y + h / 2); }
            for (int k = 0; k < l.plus.Length; k++) { if (k > 0) { Stroke(x, y, 40, 7); Stroke(x, y, 7, 40); x += 112; } Small(l.plus[k], x, y); x += 112; }
            if (l.minus >= 0) { Stroke(x, y, 44, 8); x += 112; Small(l.minus, x, y); }
            Stroke(245, y + 9, 44, 7); Stroke(245, y - 9, 44, 7); Inked(l.sum.ToString(), .5f, mid, 390, y, 200, 84, Pen);
        }
        for (int i = 0; i < n; i++)
        {
            float x = Mathf.Lerp(g.x0, g.x1, (i + .5f) / n); Thing(Daily.Icon[p.goods[i]], true, x, g.y0, .88f); Thing("num", true, x, t.y0); Inked(p.now[i].ToString(), x, t.y0, 0, 14, 200, 128, Pen);
            Hot("d" + i, x, t.y0, 280, 255);
        }
        void Stroke(float x, float y, float w, float hh) { var b = Ui.Panel("Stroke", board, Pen); b.raycastTarget = false; b.rectTransform.At(.5f, mid, w, hh); b.rectTransform.anchoredPosition = new Vector2(x, y); }
        void Small(int k, float x, float y) => Thing(Daily.Icon[p.goods[k]], true, .5f, mid, Mathf.Min(.52f, h / 300), x, y - 8);
    }

    void DrawBento(BentoPuzzle p)
    {
        for (int i = 0; i < 16; i++)
        {
            var a = Part("c" + i); float x = (a.x0 + a.x1) / 2, y = (a.y0 + a.y1) / 2;
            if (p.given[i] > 0) { var s = Ui.Panel("Sheet", board, new Color(.80f, .72f, .56f, .92f), Ui.Round); s.raycastTarget = false; s.pixelsPerUnitMultiplier = 3; s.rectTransform.At(x, y, (a.x1 - a.x0) * 1290 - 26, (a.y1 - a.y0) * 2796 - 26); }
            if (p.now[i] > 0) Thing(Daily.Icon[p.goods[p.now[i] - 1]], true, x, y - .0065f, .87f);
            Hot("c" + i, a).interactable = p.given[i] == 0;
        }
        var g = Part("goods"); for (int i = 0; i < 4; i++) Thing(Daily.Icon[p.goods[i]], true, Mathf.Lerp(g.x0, g.x1, (i + .5f) / 4), g.y0, .86f);
    }

    void DrawLock(LockPuzzle p)
    {
        var a = Part("paper"); float row = Mathf.Min(150, 770f / p.tries.Count), mid = (a.y0 + a.y1) / 2; var red = new Color(.62f, .07f, .05f, .95f);
        for (int i = 0; i < p.tries.Count; i++)
        {
            var t = p.tries[i]; float y = ((p.tries.Count - 1) / 2f - i) * row;
            for (int k = 0; k < 3; k++) Inked(t.digits[k].ToString(), .5f, mid, -370 + k * 130, y, 130, 88, Pen);
            for (int k = 0; k < 3; k++)
            {
                bool full = k < t.place, ring = !full && k < t.place + t.number; float s = full || ring ? 66 : 14; var d = Ui.Panel("Dot", board, full ? red : ring ? Pen : new Color(.09f, .06f, .05f, .35f), Ui.Disc); d.raycastTarget = false; d.rectTransform.At(.5f, mid, s, s); d.rectTransform.anchoredPosition = new Vector2(130 + k * 110, y);
                if (ring) { var c = Ui.Panel("Hole", d.transform, new Color(.83f, .78f, .66f), Ui.Disc); c.raycastTarget = false; c.rectTransform.At(.5f, .5f, 46, 46); }
            }
        }
        for (int i = 0; i < 3; i++)
        {
            var w = Part("d" + i); float x = (w.x0 + w.x1) / 2, y = (w.y0 + w.y1) / 2; var hole = Ui.Node("Window", board, typeof(RectMask2D)); hole.At(x, y, 224, 222);
            for (int k = -1; k <= 1; k++) { var n = Ui.Label(Ui.Node("n", hole).At(.5f, .5f + k * .66f, 200, 200), ((p.now[i] - k + 10) % 10).ToString(), k == 0 ? 142 : 110, k == 0 ? Pen : new Color(.09f, .06f, .05f, .30f)); n.verticalOverflow = VerticalWrapMode.Overflow; }
            Hot("d" + i, w);
        }
    }

    void DrawIce(IcePuzzle p)
    {
        const int W = IcePuzzle.W; RawImage man = null; Vector2 At(int i) { var a = Part("i" + i); return new Vector2((a.x0 + a.x1) / 2, (a.y0 + a.y1) / 2 - .0135f); }
        for (int i = 0; i < W * W; i++)
        {
            var c = At(i); if (p.rock[i]) Thing("tree", true, c.x, c.y, .94f);
            if (i == p.goal) { Shine(board, c.x, c.y + .0135f, 300, new Color(1f, .62f, .18f, .85f)); Thing("lantern", true, c.x, c.y + .005f, 1.1f); Shine(board, c.x, c.y + .0135f, 150, new Color(1f, .70f, .25f, .45f)); }
            if (i == p.at) man = Thing("snowman", true, c.x, c.y, 1.02f);
        }
        if (slidFrom >= 0 && slidFrom != p.at) { man.transform.SetAsLastSibling(); StartCoroutine(Slide(man.rectTransform, At(slidFrom), At(p.at))); }
        foreach (var n in new[] { "left", "up", "down", "right" }) Hot(n, Part(n));
    }

    IEnumerator Slide(RectTransform r, Vector2 from, Vector2 to)
    {
        float time = .10f + (to - from).magnitude * .25f;
        for (float t = 0; t < time; t += Time.deltaTime) { if (r == null) yield break; r.anchorMin = r.anchorMax = Vector2.Lerp(from, to, t / time); yield return null; }
        if (r != null) r.anchorMin = r.anchorMax = to;
    }

    void DrawShop(ShoppingPuzzle p)
    {
        var card = Part("card"); Inked(p.count + "つで、ちょうど " + p.total + "円", .5f, (card.y0 + card.y1) / 2, 0, 0, 1080, 76, Pen);
        int n = p.goods.Length, first = (n + 1) / 2;
        for (int i = 0; i < n; i++)
        {
            int row = i < first ? 0 : 1, k = i - row * first, across = row == 0 ? first : n - first; var a = Part("row" + row); var t = Part("tag" + row); float x = Mathf.Lerp(a.x0, a.x1, (k + .5f) / across);
            var r = Thing(Daily.Icon[p.goods[i]], false, x, a.y0); if (p.now[i]) r.color = new Color(1, 1, 1, .22f);
            Thing("price", false, x, t.y0 - .014f, 1.05f); Inked(p.price[i] + "円", x, t.y0 - .014f, 0, .0145f * metre, 240, 56, Pen); Hot("c" + i, x, a.y0, 1240f / across, 480, 90);
        }
        var tray = Part("tray"); int m = 0; for (int i = 0; i < n; i++) if (p.now[i]) { int all = Mathf.Max(4, p.Chosen); Thing(Daily.Icon[p.goods[i]], false, Mathf.Lerp(tray.x0, tray.x1, (m + .5f) / all), tray.y0, all > 4 ? .5f : .64f); m++; }
        var s = Part("screen"); bool over = p.Money > p.total || p.Chosen > p.count; var c = over ? new Color(1f, .42f, .30f) : Glow; float sx = (s.x0 + s.x1) / 2, sy = (s.y0 + s.y1) / 2;
        Inked(p.Chosen + "つ", sx, sy, 0, 38, 290, 50, c); Inked(p.Money + "円", sx, sy, 0, -30, 290, 66, c);
    }
}

/// A light that slowly breathes.
public class Pulse : MonoBehaviour { void Update() { float s = 1 + .16f * Mathf.Sin(Time.time * 3.2f); transform.localScale = new Vector3(s, s, 1); } }
