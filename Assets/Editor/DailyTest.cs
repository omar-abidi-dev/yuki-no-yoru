using System;
using System.Diagnostics;
using System.Linq;
using UnityEditor;

/// Makes and solves the daily puzzle of every day for two years.
public static class DailyTest
{
    static string Sign(DayPuzzle p) => p.GetType().Name + (p is ShelfPuzzle a ? string.Join("", a.clues) : p is LampPuzzle b ? string.Join("", b.on) : p is ReceiptPuzzle c ? string.Join(",", c.goods) + string.Join(";", c.lines.Select(l => string.Join(",", l.plus) + "-" + l.minus + "=" + l.sum)) : p is BentoPuzzle e ? string.Join("", e.given) + string.Join("", e.goods) : p is LockPuzzle f ? string.Join(";", f.tries.Select(t => string.Join("", t.digits))) : p is IcePuzzle g ? string.Join("", g.rock) + g.at + "," + g.goal : p is ShoppingPuzzle h ? string.Join(",", h.price) : "");
    [MenuItem("Sakura/Test two years of daily puzzles")]
    public static void Run()
    {
        int again = 0, bad = 0, taps = 0; long worst = 0; string slow = ""; var seen = new System.Collections.Generic.HashSet<string>(); Daily.For(new DateTime(2027, 1, 7));
        for (int d = 0; d < 730; d++)
        {
            var day = new DateTime(2026, 12, 25).AddDays(d); var w = Stopwatch.StartNew(); var p = Daily.For(day); w.Stop();
            if (w.ElapsedMilliseconds > worst) { worst = w.ElapsedMilliseconds; slow = day.ToString("yyyy-MM-dd ") + p.GetType().Name; }
            void Bad(string s) { bad++; if (bad < 20) UnityEngine.Debug.LogError("DAILY " + day.ToString("yyyy-MM-dd ") + p.GetType().Name + ": " + s); }
            if (p.Solved) Bad("solved before the start"); if (!p.OneAnswer()) Bad("not exactly one answer");
            var a = p.Answer(); if (!a.SequenceEqual(Daily.For(day).Answer())) Bad("not the same twice"); if (!seen.Add(Sign(p)) && d < 365) again++;
            var r = new Random(d); p.Reset(); for (int k = 0; k < 25 && !p.Solved; k++) { p.Tap(p is IcePuzzle ? new[] { "up", "down", "left", "right" }[r.Next(4)] : p is ReceiptPuzzle || p is LockPuzzle ? "d" + r.Next(3) : "c" + r.Next(p is ShelfPuzzle ? 4 : 6)); for (int h = 0; h < 3; h++) if (string.IsNullOrEmpty(p.Hint(h))) Bad("no hint"); }
            if (p is IcePuzzle ice && ice.Stuck) p.Reset();
            a = p.Answer(); taps += a.Count; foreach (var t in a) p.Tap(t); if (!p.Solved) Bad("the answer does not solve it");
            p.Reset(); if (p.Solved) Bad("reset is solved");
        }
        for (int c = 0; c < 7; c++) for (int m = 0; m < 12; m++) if (string.IsNullOrEmpty(Texts.Visit[c][m])) bad++;
        UnityEngine.Debug.Log((bad == 0 ? "DAILY OK" : "DAILY BAD " + bad) + ": 730 days, " + seen.Count + " different, repeats in the first year: " + again + ", slowest " + worst + " ms (" + slow + "), " + taps / 730 + " taps on average");
    }
}
