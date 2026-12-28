using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// The weekly small room. The same workshop changes every Monday: which clues are used, the answers, the order of the boxes, and who left the letter.
/// Everybody gets the same room in the same week, with no internet and no update.
public class WeekPlan
{
    public int number; public DateTime monday;
    public string[] order;                                     // the three boxes in the order they open; the door is always last
    public readonly Dictionary<string, string> clue = new Dictionary<string, string>();   // lock -> the place that tells its answer
    public int[] legend, count, slots;                         // chest: three things, their numbers, and what stands on the shelf (-1 is empty)
    public (int a, int b, int sum)[] sums;                     // chest: the lines on the blackboard, a and b are places in legend
    public int[] buttons, places, amount; public bool up; public int gap;   // cab: things on the buttons, things in the frames or on the ribbons, dots or length, smallest first or not, the missing one
    public string[] faces; public int[] word;                  // trunk: four letters and the answer
    public int hour, minute, day1, day2; public int[] code;    // door
    public int who; public string note, letter;

    public bool Uses(string place) => clue.ContainsValue(place);
    string LockOf(string place) => clue.FirstOrDefault(c => c.Value == place).Key;
    /// A clue that is missing something has a flag; the first box's clue is complete from the start.
    public string Fix(string place) { var l = LockOf(place); return l == null || l == order[0] ? null : "fix_" + place; }
    public bool Ready(TaleState s, string place) => Fix(place) == null || s.Is(Fix(place));
}

public static class Weekly
{
    public static bool AnyDay;                                 // only the tests set this
    public static int Number(DateTime d) => Mathf.FloorToInt((Daily.Number(d) + 3) / 7f);
    public static DateTime Monday(int week) => new DateTime(2026, 1, 1).AddDays(week * 7 - 3);
    public static int DaysLeft => 7 - (Daily.Number(Daily.Today) - Daily.Number(Monday(Number(Daily.Today))));
    static readonly Dictionary<string, string> Tool = new Dictionary<string, string> { { "shelf", "key" }, { "board", "chalk" }, { "frames", "pic" }, { "ribbons", "ribbon" }, { "lantern", "match" }, { "mirror", "cloth" }, { "clock", "hands" }, { "cal", "page" } };
    static readonly string[] Digits = Enumerable.Range(0, 10).Select(i => i.ToString()).ToArray();
    public static readonly string[] Boxes = { "chest", "cab", "trunk" };

    static List<int> Read() => PlayerPrefs.GetString("weeks", "").Split(',').Where(s => s != "").Select(int.Parse).ToList();
    public static bool Done(int week) => Read().Contains(week);
    public static int DoneCount => Read().Count;
    public static void Finish(int week) { var l = Read(); if (l.Contains(week)) return; l.Add(week); PlayerPrefs.SetString("weeks", string.Join(",", l)); PlayerPrefs.Save(); }

    static Tale now;
    public static Tale Now
    {
        get
        {
            int n = Number(Daily.Today); if (now != null && now.week.number == n) return now;
            int old = PlayerPrefs.GetInt("week_open", n); if (old != n) PlayerPrefs.DeleteKey("tale_wk" + old); PlayerPrefs.SetInt("week_open", n);
            return now = Make(n);
        }
    }

    public static WeekPlan Plan(int n)
    {
        var r = new Dice(n * 97 + 13); var p = new WeekPlan { number = n, monday = Monday(n) };
        p.order = r.Mix(Boxes).ToArray();
        // Each lock changes its clue about every second week, but never all in step.
        p.clue["chest"] = r.Next(2) == 0 ? "shelf" : "board"; p.clue["cab"] = r.Next(2) == 0 ? "frames" : "ribbons"; p.clue["trunk"] = r.Next(2) == 0 ? "lantern" : "mirror"; p.clue["door"] = r.Next(2) == 0 ? "clock" : "cal";

        var mix = r.Mix(Enumerable.Range(0, Town.Things)); p.legend = mix.Take(3).ToArray(); var rest = mix.Skip(3).ToList(); p.slots = Enumerable.Repeat(-1, 15).ToArray(); var things = new List<int>();
        if (p.clue["chest"] == "shelf") { p.count = new[] { r.Range(1, 5), r.Range(1, 5), r.Range(1, 4) }; for (int i = 0; i < 3; i++) things.AddRange(Enumerable.Repeat(p.legend[i], p.count[i])); if (things.Count < 14) things.Add(rest[0]); }
        else { p.count = r.Mix(Enumerable.Range(1, 9)).Take(3).ToArray(); things.AddRange(rest.Take(4)); }
        var at = r.Mix(Enumerable.Range(0, 15)); for (int i = 0; i < things.Count; i++) p.slots[at[i]] = things[i];
        var o = r.Mix(Enumerable.Range(0, 3)); p.sums = r.Mix(new[] { (o[0], o[0], 0), (o[0], o[1], 0), (o[1], o[2], 0) }).Select(s => (s.Item1, s.Item2, p.count[s.Item1] + p.count[s.Item2])).ToArray();

        var four = r.Mix(Enumerable.Range(0, Town.Things)).Take(4).ToArray(); p.places = four; p.buttons = r.Mix(four).ToArray(); p.up = r.Next(2) == 0; p.gap = r.Next(4);
        p.amount = p.clue["cab"] == "frames" ? r.Mix(Enumerable.Range(1, 6)).Take(4).ToArray() : r.Mix(Enumerable.Range(1, 4)).ToArray();

        p.faces = Texts.WeekLetters[r.Next(Texts.WeekLetters.Length)].Select(c => c.ToString()).ToArray(); do p.word = r.Mix(Enumerable.Range(0, 4)).ToArray(); while (p.word.SequenceEqual(new[] { 0, 1, 2, 3 }));

        p.hour = r.Range(1, 11); p.minute = r.Next(12) * 5; p.day1 = r.Range(1, 14); p.day2 = r.Range(p.day1 + 3, 28);
        int x = p.clue["door"] == "clock" ? p.hour : p.day1, y = p.clue["door"] == "clock" ? p.minute : p.day2; p.code = new[] { x / 10, x % 10, y / 10, y % 10 };

        int k = Mathf.Min(51, (p.monday.AddDays(3).DayOfYear - 1) / 7); p.who = (k < 25 ? k : k + 3) % 7;      // week 26 starts again with the first visitor
        (p.note, p.letter) = Texts.WeekNotes[k];
        return p;
    }

    /// The things in the order the buttons must be pressed.
    public static int[] Order(WeekPlan p) => (p.up ? p.places.OrderBy(t => p.amount[Array.IndexOf(p.places, t)]) : p.places.OrderByDescending(t => p.amount[Array.IndexOf(p.places, t)])).ToArray();

    public static Tale Make(int n)
    {
        var p = Plan(n); string who = Texts.Who[p.who];
        var t = new Tale { id = "wk", save = "wk" + n, week = p, title = Texts.WeekTitle, about = Texts.WeekAbout(who), endView = "end", walls = new[] { "main", "back" }, intro = Texts.WeekIntro(who, p.note), ends = new[] { Texts.WeekEnd1, "「" + p.letter + "」\n\n" + who + "より", Texts.WeekEnd3 } };
        t.View("main", "shelf", "clock", "board", "mirror", "chest", "cab"); t.View("back", "frames", "cal", "ribbons", "lantern", "door", "panel", "trunk"); t.View("end");
        foreach (var c in Tool.Keys) t.View(c, c);
        t.View("chest", "chest", "d0", "d1", "d2"); t.View("cab", "cab", "b0", "b1", "b2", "b3"); t.View("trunk", "trunk", "t0", "t1", "t2", "t3"); t.View("door", "panel", "p0", "p1", "p2", "p3"); foreach (var b in Boxes) t.View(b + "in", "in");
        string Next(string l) { int i = Array.IndexOf(p.order, l); return i == 2 ? "door" : p.order[i + 1]; }
        string Inside(string box) => Tool[p.clue[Next(box)]];
        foreach (var l in p.order) { var i = Inside(l); t.Item(i, Texts.WeekItem[i].name, Texts.WeekItem[i].about); }

        // looking around
        foreach (var c in new[] { "shelf", "clock", "board", "mirror" }) t.Go(c, c); foreach (var c in new[] { "frames", "cal", "ribbons", "lantern" }) t.Go(c, c, from: "back");
        foreach (var b in Boxes) { string from = b == "trunk" ? "back" : "main"; t.Go(b, b, null, "!open_" + b, from); t.Go(b, b + "in", null, "open_" + b, from); t.Take(b + "in", "in", Inside(b), "open_" + b); t.Look(b + "in", "in", Texts.WeekEmpty, "got_" + Inside(b)); }
        t.Go("panel", "door", null, "!out", "back"); t.Go("panel", "end", null, "out", "back"); t.Go("door", "door", Texts.WeekDoor, "!out", "back"); t.Go("door", "end", null, "out", "back");

        // the eight places
        foreach (var c in Tool.Keys)
        {
            string fix = p.Fix(c);
            if (!p.Uses(c)) { t.Look(c, c, Texts.WeekQuiet[c] + "\n" + Texts.WeekNotHere); continue; }
            if (fix != null) { t.Use(c, c, Tool[c], fix, Texts.WeekFixed[c]); t.Look(c, c, Texts.WeekBroken[c], "!" + fix); }
            t.Look(c, c, Texts.WeekClue[c], fix);
        }
        t.Layer("main_open", p.Fix("shelf")); t.Layer("shelf_open", p.Fix("shelf")); t.Layer("back_lit", p.Fix("lantern")); t.Layer("lantern_lit", p.Fix("lantern"));

        // the locks. A lock waits until its clue is complete, so a lucky guess cannot skip a tool.
        string F(string l) => p.Fix(p.clue[l]);
        void Wait(string view, string[] spots, string l) { if (F(l) != null) foreach (var s in spots) t.Look(view, s, Texts.WeekWait, "!" + F(l)); }
        t.Dials("chest", "chest", "d", Digits, p.count, "open_chest", Texts.WeekOpens, "chestin", F("chest")); Wait("chest", new[] { "d0", "d1", "d2" }, "chest");
        var press = Order(p).Select(x => Array.IndexOf(p.buttons, x)).ToArray(); t.Buttons("cab", "cab", "b", press, "open_cab", Texts.WeekOpens, Texts.WeekWrong, "cabin", 4, F("cab")); Wait("cab", new[] { "b0", "b1", "b2", "b3" }, "cab");
        t.Dials("trunk", "trunk", "t", p.faces, p.word, "open_trunk", Texts.WeekOpens, "trunkin", F("trunk")); Wait("trunk", new[] { "t0", "t1", "t2", "t3" }, "trunk");
        t.Dials("door", "door", "p", Digits, p.code, "out", Texts.WeekOut, "end", F("door")); Wait("door", new[] { "p0", "p1", "p2", "p3" }, "door");
        foreach (var b in Boxes) t.Look(b, b, Texts.WeekSign(p, b)); t.Look("door", "panel", Texts.WeekSign(p, "door"));

        // the way through, with three hints for every step
        foreach (var l in p.order.Append("door"))
        {
            var c = p.clue[l]; if (F(l) != null) { var i = Texts.WeekItem[Tool[c]]; t.Goal(F(l), new[] { Texts.WeekUse1(i.name), Texts.WeekUse2[c], i.name + "を選んで、\n" + Texts.WeekPlace[c] + "をタップする。" }, c + " " + c + " " + Tool[c]); }
            if (l == "door") t.Goal("out", new[] { Texts.WeekSolve1[l], Texts.WeekSolve2[c], Texts.WeekAnswer(p, l) }, "lock door");
            else t.Goal("got_" + Inside(l), new[] { Texts.WeekSolve1[l], Texts.WeekSolve2[c], Texts.WeekAnswer(p, l) + "\n中の物を取る。" }, "lock " + l, l + "in in");
        }
        t.Goal("end", new[] { "ドアが開いた。", "ドアの外を見よう。", "ドアをタップして、\n「つぎへ」を押す。" });
        return t;
    }
}
