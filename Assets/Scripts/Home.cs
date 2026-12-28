using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// The daily puzzle's stamp, the calendar and small pieces. The home screen itself is the town: Town.cs.
public partial class Game
{
    static readonly Color Ink = new Color(.16f, .10f, .07f), Soft = new Color(.43f, .33f, .25f), Teal = new Color(.055f, .27f, .25f), Sun = new Color(.95f, .72f, .30f), Paper = new Color(.98f, .94f, .85f), Tile = new Color(.92f, .86f, .73f), Coral = new Color(.70f, .16f, .12f), Night = new Color(.05f, .03f, .02f, .50f);
    public DayPuzzle Puzzle { get; private set; }
    public DateTime PuzzleDay { get; private set; }
    DateTime month;
    int hintStep, hintsSeen;
    RectTransform board;
    Text note;
    bool done;

    // ---------------------------------------------------------------- stamps
    static HashSet<int> Stamps() => new HashSet<int>(PlayerPrefs.GetString("stamps", "").Split(',').Where(s => s != "").Select(int.Parse));
    static bool Stamped(DateTime d) => Stamps().Contains(Daily.Number(d));
    static void Stamp(DateTime d) { var s = Stamps(); s.Add(Daily.Number(d)); PlayerPrefs.SetString("stamps", string.Join(",", s.OrderBy(x => x))); PlayerPrefs.Save(); }
    static bool Playable(DateTime d) => d <= Daily.Today && d > Daily.Today.AddDays(-7);

    // ---------------------------------------------------------------- small pieces
    static Text Write(Transform parent, string s, int size, Color color, TextAnchor align = TextAnchor.MiddleCenter)
    {
        var t = Ui.Label(parent, s, size, color, align); t.font = Ui.Rounded; t.lineSpacing = 1.15f; return t;
    }

    static Button Push(string name, Transform parent, string s, int size, Color back, Color ink, Action click)
    {
        var b = Ui.Button(name, parent, s, size, click); b.image.color = back; var t = b.GetComponentInChildren<Text>(); t.font = Ui.Rounded; t.fontStyle = FontStyle.Bold; t.color = ink; return b;
    }

    RawImage Pic(string name, Transform parent, float x, float y, float size)
    {
        var r = Raw(name, parent); r.texture = Tex("dp_" + name + "_front"); r.rectTransform.At(x, y, size, size); return r;
    }

    void Backdrop(string picture, Color veil)
    {
        Ui.Clear(overlay); messageUntil = 0;
        var bg = Raw("Bg", overlay); bg.texture = Tex(picture); bg.raycastTarget = true;
        if (veil.a > 0) Ui.Panel("Veil", overlay, veil).rectTransform.Fill();
    }

    // ---------------------------------------------------------------- stories
    void HomeButton() => Push("Home", overlay, Texts.ToHome, 50, Teal, Paper, () => { sfx.Tap(); ShowHome(); }).GetComponent<RectTransform>().At(.5f, .105f, 460, 140);

    // ---------------------------------------------------------------- calendar
    void ShowCalendar()
    {
        Backdrop("cs_main", Night);
        var card = Ui.Panel("Card", overlay, Paper, Ui.Round); card.rectTransform.Fill(.04f, .185f, .96f, .90f); var c = card.transform;
        Write(Ui.Node("Month", c).Fill(.2f, .88f, .8f, .97f), Texts.Month(month), 72, Ink).fontStyle = FontStyle.Bold;
        var low = new DateTime(2026, 12, 1);
        if (month > low) Push("Earlier", c, "＜", 60, Tile, Teal, () => { sfx.Tap(); month = month.AddMonths(-1); ShowCalendar(); }).GetComponent<RectTransform>().At(.11f, .925f, 150, 130);
        if (month.AddMonths(1) <= Daily.Today) Push("Later", c, "＞", 60, Tile, Teal, () => { sfx.Tap(); month = month.AddMonths(1); ShowCalendar(); }).GetComponent<RectTransform>().At(.89f, .925f, 150, 130);
        for (int i = 0; i < 7; i++) Write(Ui.Node("W" + i, c).Fill(.03f + i * .1343f, .815f, .03f + (i + 1) * .1343f, .86f), Texts.Week[i], 44, i == 0 ? Coral : Soft);
        var stamps = Stamps(); int first = (int)month.DayOfWeek;
        for (int d = 0; d < DateTime.DaysInMonth(month.Year, month.Month); d++)
        {
            var day = month.AddDays(d); int k = first + d; bool has = stamps.Contains(Daily.Number(day)), open = Playable(day);
            var b = Push("Day" + (d + 1), c, "", 44, day == Daily.Today ? Sun : open ? Tile : new Color(.94f, .90f, .81f), Ink, () => { sfx.Tap(); OpenDay(day); });
            b.interactable = open; var col = b.colors; col.disabledColor = Color.white; b.colors = col;
            b.GetComponent<RectTransform>().At(.03f + (k % 7 + .5f) * .1343f, .755f - k / 7 * .108f, 148, 200);
            Write(Ui.Node("N", b.transform).Fill(0, .66f, 1, .98f), (d + 1).ToString(), 40, open || has ? Ink : new Color(.62f, .54f, .45f));
            if (has) Pic("cat", b.transform, .5f, .36f, 128);
        }
        Write(Ui.Node("Count", c).Fill(0, .075f, 1, .135f), Texts.Stamps(stamps.Count), 58, Ink).fontStyle = FontStyle.Bold;
        Write(Ui.Node("Tip", c).Fill(0, .02f, 1, .07f), Texts.CalendarTip, 42, Soft);
        HomeButton();
    }

    // ---------------------------------------------------------------- the stamp
    void Win()
    {
        bool isNew = !Stamped(PuzzleDay); Town.PlayedToday(); Stamp(PuzzleDay); sfx.Open();
        var shade = Ui.Panel("Shade", overlay, new Color(.05f, .12f, .16f, .55f)); shade.rectTransform.Fill();
        var w = Ui.Panel("Win", overlay, Paper, Ui.Round); w.rectTransform.At(.5f, .54f, 1040, 1180); var c = w.transform;
        Write(Ui.Node("Yes", c).Fill(0, .80f, 1, .96f), Texts.Correct, 130, Coral).fontStyle = FontStyle.Bold;
        var disc = Ui.Panel("Disc", c, Sun, Ui.Disc); disc.raycastTarget = false; disc.rectTransform.At(.5f, .575f, 480, 480); Pic("cat", disc.transform, .5f, .5f, 400);
        Write(Ui.Node("Got", c).Fill(0, .25f, 1, .34f), isNew ? Texts.GotStamp : Texts.Stamps(Stamps().Count), 52, Ink);
        Push("WinCalendar", c, Texts.Calendar, 50, Tile, Teal, () => { sfx.Tap(); month = new DateTime(PuzzleDay.Year, PuzzleDay.Month, 1); Ads.Break(ShowCalendar); }).GetComponent<RectTransform>().At(.27f, .12f, 440, 150);
        Push("WinHome", c, Texts.ToHome, 50, Teal, Paper, () => { sfx.Tap(); Ads.Break(ShowHome); }).GetComponent<RectTransform>().At(.73f, .12f, 440, 150);
    }
}

/// Snow falling over the home picture.
public class Snow : MonoBehaviour
{
    const int Count = 26;
    readonly RectTransform[] flakes = new RectTransform[Count];
    void Awake() { for (int i = 0; i < Count; i++) { var f = Ui.Panel("Flake", transform, new Color(1, 1, 1, .8f), Ui.Disc); f.raycastTarget = false; flakes[i] = f.rectTransform; float s = 8 + i * 7 % 13; flakes[i].At(0, 0, s, s); } }
    void Update()
    {
        for (int i = 0; i < Count; i++)
        {
            float speed = .035f + i * 5 % 7 * .006f, y = 1 - Mathf.Repeat(Time.time * speed + i * .381f, 1), x = Mathf.Repeat(i * .618f, 1) + .025f * Mathf.Sin(Time.time * .7f + i);
            flakes[i].anchorMin = flakes[i].anchorMax = new Vector2(x, y);
        }
    }
}
