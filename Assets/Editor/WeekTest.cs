using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// Ten years of weekly rooms: every room is played in random orders, and the clues alone must give exactly one answer.
public static class WeekTest
{
    [MenuItem("Sakura/Test the weekly room")]
    public static void Run()
    {
        void Need(bool ok, string s) { if (!ok) throw new Exception("WEEK " + s); }
        var watch = System.Diagnostics.Stopwatch.StartNew(); int start = Weekly.Number(new DateTime(2026, 12, 28)), n = 0; var seen = new HashSet<string>(); var shapes = new HashSet<string>(); int twins = 0; string last = "";
        var data = JsonUtility.FromJson<RoomData>(Resources.Load<TextAsset>("Rooms/tale_wk_data").text); bool Has(string v, string a) => data.views.Exists(x => x.name == "wk_" + v && x.spots.Exists(s => s.name == a));
        foreach (var q in new[] { "main s0", "shelf s14", "main l0", "chest l2", "main b3", "main slate", "board slate", "main dial", "clock dial", "main glass", "mirror glass", "back f3", "frames f0", "back r3", "ribbons r0", "back n3", "lantern n0", "back page", "cal page", "chestin in", "cabin in", "trunkin in", "cab cab_led3" }) Need(Has(q.Split(' ')[0], q.Split(' ')[1]), "no drawing place " + q);
        for (int i = 0; i < Town.Things; i++) Need(Resources.Load<Texture2D>("Rooms/tw_find" + i) != null, "thing " + i); Need(Resources.Load<Texture2D>("Rooms/item_wk_band") != null, "band");
        Need(Texts.WeekNotes.Length == 52 && Texts.WeekLetters.All(w => w.Length == 4 && w.Distinct().Count() == 4), "texts");
        for (int w = start; w < start + 520; w++, n++)
        {
            Need(Weekly.Monday(w).DayOfWeek == DayOfWeek.Monday, "monday"); for (int d = 0; d < 7; d++) Need(Weekly.Number(Weekly.Monday(w).AddDays(d)) == w, "week number");
            var p = Weekly.Plan(w); var again = Weekly.Plan(w); Need(p.code.SequenceEqual(again.code) && p.order.SequenceEqual(again.order) && p.slots.SequenceEqual(again.slots), "not the same on two phones");
            // chest: count the shelf again, or solve the sums again
            if (p.clue["chest"] == "shelf") for (int i = 0; i < 3; i++) Need(p.slots.Count(x => x == p.legend[i]) == p.count[i], "shelf"); else { int hits = 0; for (int a = 0; a < 10; a++) for (int b = 0; b < 10; b++) for (int c = 0; c < 10; c++) { var v = new[] { a, b, c }; if (p.sums.All(q => v[q.a] + v[q.b] == q.sum)) { hits++; Need(v.SequenceEqual(p.count), "sums"); } } Need(hits == 1, "sums " + hits); }
            // cab: all amounts differ, buttons show the same four things
            Need(p.amount.Distinct().Count() == 4 && p.places.Distinct().Count() == 4 && p.buttons.OrderBy(x => x).SequenceEqual(p.places.OrderBy(x => x)), "cab"); var o = Weekly.Order(p).Select(x => p.amount[Array.IndexOf(p.places, x)]).ToArray(); for (int i = 1; i < 4; i++) Need(p.up ? o[i] > o[i - 1] : o[i] < o[i - 1], "order");
            Need(p.word.Distinct().Count() == 4 && p.hour >= 1 && p.hour <= 11 && p.minute % 5 == 0 && p.minute < 60 && p.day1 < p.day2 && p.day2 <= 28, "door"); int x0 = p.code[0] * 10 + p.code[1], y0 = p.code[2] * 10 + p.code[3]; Need(p.clue["door"] == "clock" ? x0 == p.hour && y0 == p.minute : x0 == p.day1 && y0 == p.day2, "code");
            var t = Weekly.Make(w); TaleTest.Check(t, 12);
            string key = string.Concat(p.count) + string.Concat(p.word) + string.Concat(p.code) + string.Concat(p.buttons), shape = string.Join("", p.order) + string.Join("", p.clue.Values); Need(seen.Add(key), "same answers as an older week"); shapes.Add(shape); if (shape == last) twins++; last = shape;
            foreach (var s in t.ends.Append(t.intro)) Need(s.Split('\n').Max(l => l.Length) <= 21, "line too long: " + s); foreach (var g in t.goals) foreach (var h in g.hints) Need(h.Split('\n').Length <= 5 && h.Split('\n').Max(l => l.Length) <= 18, "hint too long: " + h);
        }
        Debug.Log("WEEKS OK: " + n + " weekly rooms, " + shapes.Count + " different room plans, same plan two weeks in a row " + twins + " times, " + watch.ElapsedMilliseconds + " ms");
    }
}
