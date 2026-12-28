using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// Draws this week's things, numbers and letters into the empty places of the workshop. The same code serves the wide pictures and the close-ups.
public partial class Game
{
    static readonly Color Chalk = new Color(.93f, .92f, .86f, .92f), RedInk = new Color(.72f, .13f, .10f, .92f), DarkInk = new Color(.10f, .07f, .055f, .92f);
    static readonly Color[] Bands = { new Color(.86f, .20f, .19f), new Color(.24f, .42f, .74f), new Color(.98f, .76f, .26f), new Color(.30f, .62f, .40f) };

    void WeekArt()
    {
        var p = Story.week; var s = Told; const float W = 1290, H = 2796;
        bool Ready(string place) => p.Ready(s, place);
        RawImage Pic(string tex, float x, float y, float size, bool stand = false, Color? tint = null)     // x, y in picture parts; size in pixels
        {
            var t = Tex(tex); float k = size / Mathf.Max(t.width, t.height); var r = Raw("art", layers); r.texture = t; r.color = tint ?? new Color(.96f, .93f, .88f); r.rectTransform.At(x, y, t.width * k, t.height * k); if (stand) r.rectTransform.pivot = new Vector2(.5f, 0); return r;
        }
        void Word(string w, float x, float y, float size, Color c, bool wheel = false) { if (size < 5) return; var t = Ui.Label(Ui.Node("art", layers).At(x, y, size * 12, size * 2), w, Mathf.RoundToInt(size), c); t.horizontalOverflow = HorizontalWrapMode.Overflow; if (!wheel) { t.font = Ui.Rounded; t.fontStyle = FontStyle.Bold; } }
        void Dot(float x, float y, float w, float h, Color c) { var i = Ui.Panel("art", layers, c, Ui.Disc); i.raycastTarget = false; i.rectTransform.At(x, y, w, h); }
        void For(string name, Action<Area, float, float, float, float> draw) { var a = Find(name); if (a != null) draw(a, (a.x0 + a.x1) / 2, (a.y0 + a.y1) / 2, (a.x1 - a.x0) * W, (a.y1 - a.y0) * H); }

        // the shelf
        if (Ready("shelf") && (Near == "main" || Near == "shelf")) for (int j = 0; j < 15; j++) if (p.slots[j] >= 0) For("s" + j, (a, x, y, w, h) => { Dot(x, a.y0 + .010f * h / H, w * .80f, h * .10f, new Color(.05f, .02f, .01f, .35f)); Pic("tw_find" + p.slots[j], x, a.y0, Mathf.Min(w, h) * .90f, true); });
        // small pictures on the red box and on the buttons of the blue one
        for (int i = 0; i < 3; i++) { int k = i; For("l" + k, (a, x, y, w, h) => Pic("tw_find" + p.legend[k], x, y, h * .92f)); }
        for (int i = 0; i < 4; i++) { int k = i; For("b" + k, (a, x, y, w, h) => Pic("tw_find" + p.buttons[k], x, y, w * .66f)); }
        // wheels that belong to another picture still show their numbers there
        bool drawer = Near.EndsWith("in") && Near != "main";      // seen from above, a wheel shows its upper part
        foreach (var l in Story.locks) if (l.dials && l.view != Near) for (int i = 0; i < l.spots.Length; i++) { int k = i; For(l.spots[k], (a, x, y, w, h) => Word(l.faces[s.Is(l.set) ? l.answer[k] : l.Dial(s, k)], x, y + (drawer ? .15f * h / H : 0), Mathf.Min(w, h) * (drawer ? .66f : .78f), DarkInk, true)); }

        For("slate", (a, x, y, w, h) =>
        {
            if (!p.Uses("board")) { Word("ようこそ", x, y + .16f * h / H, h * .20f, Chalk); Word("からくり小屋へ", x, y - .16f * h / H, h * .17f, Chalk); return; }
            if (!Ready("board")) { for (int i = 0; i < 9; i++) Dot(x + (i % 3 - 1) * .27f * w / W, y + (1 - i / 3) * .28f * h / H, w * .22f, h * .15f, new Color(.80f, .84f, .78f, .075f)); return; }
            for (int i = 0; i < 3; i++)
            {
                float yy = y + (1 - i) * .30f * h / H, u = w / W; var q = p.sums[i]; Pic("tw_find" + p.legend[q.a], x - .34f * u, yy, h * .25f); Word("＋", x - .19f * u, yy, h * .17f, Chalk); Pic("tw_find" + p.legend[q.b], x - .04f * u, yy, h * .25f); Word("＝", x + .12f * u, yy, h * .17f, Chalk); Word(q.sum.ToString(), x + .30f * u, yy, h * .23f, Chalk);
            }
        });

        For("dial", (a, x, y, w, h) =>
        {
            if (!Ready("clock")) return; float hh = p.hour, mm = p.minute; if (!p.Uses("clock")) { hh = Daily.Clock().Hour; mm = Daily.Clock().Minute; }
            void Hand(float turn, float length, float width) { for (int shadow = 1; shadow >= 0; shadow--) { var i = Ui.Panel("art", layers, shadow == 1 ? new Color(0, 0, 0, .20f) : DarkInk, Ui.Round); i.raycastTarget = false; i.pixelsPerUnitMultiplier = 6 * 400 / w; i.rectTransform.At(x, y, width * w, length * w); i.rectTransform.pivot = new Vector2(.5f, .10f); i.rectTransform.anchoredPosition = new Vector2(.006f, -.010f) * (shadow * w); i.rectTransform.localRotation = Quaternion.Euler(0, 0, -360 * turn); } }
            Hand((hh + mm / 60) / 12, .28f, .034f); Hand(mm / 60, .41f, .022f); Dot(x, y, w * .065f, w * .065f, new Color(.72f, .52f, .22f));
        });

        For("glass", (a, x, y, w, h) =>
        {
            if (!p.Uses("mirror")) return;
            if (!Ready("mirror")) { Dot(x, y, w * 1.02f, h * 1.02f, new Color(.86f, .88f, .88f, .80f)); Dot(x - .1f * w / W, y + .1f * h / H, w * .6f, h * .6f, new Color(1, 1, 1, .20f)); return; }
            for (int i = 0; i < 4; i++) Word(p.faces[p.word[i]], x, y + (1.5f - i) * .205f * h / H, h * .155f, RedInk);
        });

        for (int i = 0; i < 4; i++)
        {
            int k = i; bool all = !p.Uses("frames") || Ready("frames") || k != p.gap;
            For("f" + k, (a, x, y, w, h) =>
            {
                if (!all) return; bool dots = p.Uses("frames"); Pic("tw_find" + (dots ? p.places[k] : (p.legend[0] + k * 3) % Town.Things), x, y + (dots ? .10f : 0) * h / H, h * .58f);
                if (dots) for (int d = 0; d < p.amount[k]; d++) Dot(x + (d - (p.amount[k] - 1) / 2f) * .125f * w / W, y - .355f * h / H, w * .085f, w * .085f, RedInk);
            });
            For("r" + k, (a, x, y, w, h) =>
            {
                if (p.Uses("ribbons") && !Ready("ribbons") && k == p.gap) return; float len = p.Uses("ribbons") ? .26f + .165f * p.amount[k] : .60f, top = a.y1 + .005f;
                var r = Raw("art", layers); r.texture = Tex("item_wk_band"); r.uvRect = new Rect(.457f, .275f, .086f, .45f); r.color = Bands[k]; r.rectTransform.At(x, top, w * .27f, h * len); r.rectTransform.pivot = new Vector2(.5f, 1);
                if (p.Uses("ribbons")) Pic("tw_find" + p.places[k], x, top - (h * len + w * .36f) / H, w * .86f); else Dot(x, top - h * len / H, w * .30f, w * .10f, Bands[k]);
            });
            if (p.Uses("lantern") && Ready("lantern") && (Near == "back" || Near == "lantern")) For("n" + k, (a, x, y, w, h) => Word(p.faces[p.word[k]], x, y, h * .62f, new Color(.30f, .06f, .03f, .92f)));
        }

        For("page", (a, x, y, w, h) =>
        {
            if (!Ready("cal")) return; var m = new DateTime(p.monday.Year, p.monday.Month, 1); int first = (int)m.DayOfWeek; float u = w / W, v = h / H; Word(m.Month + "月", x, a.y1 - .10f * v, h * .115f, RedInk);
            for (int d = 0; d < DateTime.DaysInMonth(m.Year, m.Month); d++)
            {
                int c = first + d; float xx = a.x0 + (.085f + .1385f * (c % 7)) * u, yy = a.y1 - (.27f + .128f * (c / 7)) * v; bool ring = p.Uses("cal") && (d + 1 == p.day1 || d + 1 == p.day2);
                if (ring) { Dot(xx, yy, h * .135f, h * .135f, RedInk); Dot(xx, yy, h * .108f, h * .108f, new Color(.86f, .81f, .70f)); } Word((d + 1).ToString(), xx, yy, h * .068f, c % 7 == 0 ? RedInk : DarkInk);
            }
        });

        // the tool that waits in an open box
        int box = Array.FindIndex(p.order, b => Near == b + "in"); if (box >= 0) { var item = Story.items[box].id; if (!s.Is("got_" + item)) For("in", (a, x, y, w, h) => { bool low = Near == "trunkin"; Dot(x + .008f, y + (low ? .021f : .006f), w * .55f, h * (low ? .16f : .50f), new Color(.05f, .01f, .01f, .30f)); Pic("item_wk_" + item, x, y + (low ? .050f : .014f), w * .76f); }); }
    }
}
