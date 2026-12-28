using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// Plays every story in random orders: nobody may get stuck, and following the hints must always finish it.
public static class TaleTest
{
    [MenuItem("Sakura/Test the stories")]
    public static void Run()
    {
        foreach (var t in Tales.All) Check(t, 1500);
        Debug.Log("TALES OK: " + Tales.All.Count + " stories, 1500 random games each, nobody stuck");
    }

    public static void Check(Tale t, int games)
    {
        {
            var data = JsonUtility.FromJson<RoomData>(Resources.Load<TextAsset>("Rooms/tale_" + t.id + "_data").text);
            void Need(bool ok, string s) { if (!ok) throw new Exception("TALE " + t.id + ": " + s); }
            foreach (var v in t.views) { var d = data.views.Find(x => x.name == t.id + "_" + v.Key); Need(d != null, "no picture " + v.Key); foreach (var s in v.Value) { Need(d.spots.Exists(x => x.name == s), "no spot " + v.Key + "/" + s); Need(t.rules.Exists(r => r.view == v.Key && r.spot == s) || t.locks.Exists(l => l.view == v.Key && l.spots.Contains(s)), "dead spot " + v.Key + "/" + s); } }
            foreach (var r in t.rules) { Need(t.views.ContainsKey(r.view) && t.views[r.view].Contains(r.spot), "rule without spot " + r.view + "/" + r.spot); Need(r.go == null || t.views.ContainsKey(r.go), "go " + r.go); foreach (var i in new[] { r.item, r.give }) Need(i == null || t.items.Exists(x => x.id == i), "item " + i); }
            foreach (var l in t.layers) Need(data.layers.Exists(x => x.name == t.id + "_" + l.name) && Resources.Load<Texture2D>("Rooms/" + t.id + "_" + l.name) != null, "layer " + l.name);
            foreach (var l in data.layers) Need(t.layers.Exists(x => t.id + "_" + x.name == l.name), "unused layer " + l.name);
            foreach (var i in t.items) Need(Resources.Load<Texture2D>("Rooms/item_" + t.id + "_" + i.id) != null, "icon " + i.id);
            foreach (var g in t.goals) Need(g.hints.Length == 3, "hints " + g.done);
            var views = t.views.Keys.ToArray(); var spots = t.rules.Where(r => r.view != null).Select(r => (r.view, r.spot)).Concat(t.locks.SelectMany(l => l.spots.Select(s => (l.view, s)))).Distinct().ToArray(); var rnd = new System.Random(7);
            for (int game = 0; game < games; game++)
            {
                var s = new TaleState();
                for (int m = rnd.Next(0, 500); m > 0; m--)
                {
                    var p = spots[rnd.Next(spots.Length)]; if (t.Way(s, p.Item1) == null) continue; string hand = rnd.Next(2) == 0 ? null : t.items[rnd.Next(t.items.Count)].id;
                    t.Tap(s, p.Item1, p.Item2, hand); if (rnd.Next(80) == 0) s = JsonUtility.FromJson<TaleState>(JsonUtility.ToJson(s));
                }
                for (int step = 0; t.Next(s).done != "end"; step++)
                {
                    var g = t.Next(s); Need(step < 20, "stuck at " + g.done);
                    foreach (var tap in g.taps)
                    {
                        var w = tap.Split(' '); if (w[0] == "lock") { var l = t.locks.Find(x => x.name == w[1]); if (s.Is(l.set)) continue; Need(t.Way(s, l.view) != null, "no way to " + l.view); foreach (var q in t.Solve(s, l)) t.Tap(s, l.view, q, null); Need(s.Is(l.set), "lock " + l.name); }
                        else { Need(t.Way(s, w[0]) != null, "no way to " + w[0]); t.Tap(s, w[0], w[1], w.Length > 2 ? w[2] : null); }
                    }
                    Need(s.Is(g.done), "hint does not work: " + g.done);
                }
                Need(t.Way(s, t.endView) != null, "no way to the end"); Need(!t.items.Any(i => s.Has(i.id)), "item left over");
            }
        }
    }
}
