using System;
using System.Collections.Generic;
using System.Linq;

/// What the player has done in one story. Items: "got_x" when taken, "used_x" when spent.
[Serializable]
public class TaleState
{
    public bool started, finished;
    public List<string> flags = new List<string>(), locks = new List<string>(), typed = new List<string>();
    public List<int> hints = new List<int>();

    public bool Is(string f) => flags.Contains(f);
    public void Set(string f) { if (!string.IsNullOrEmpty(f) && !flags.Contains(f)) flags.Add(f); }
    public bool Has(string item) => Is("got_" + item) && !Is("used_" + item);
    /// "a !b" is true when a has happened and b has not.
    public bool When(string all) => string.IsNullOrEmpty(all) || all.Split(' ').All(w => w[0] == '!' ? !Is(w.Substring(1)) : Is(w));
    public string Typed(string name) { int i = locks.IndexOf(name); return i < 0 ? "" : typed[i]; }
    public void Type(string name, string s) { int i = locks.IndexOf(name); if (i < 0) { locks.Add(name); typed.Add(s); } else typed[i] = s; }
}

public class TaleRule { public string view, spot, when, item, say, set, give, go; }
public class TaleItem { public string id, name, about; }
public class TaleGoal { public string done; public string[] hints, taps; }

/// A lock is a row of dials (each tap turns one) or a set of buttons pressed in order.
public class TaleLock
{
    public string name, view, when, set, say, wrong, go; public string[] spots, faces; public int[] answer; public bool dials;
    public int Dial(TaleState s, int i) { var t = s.Typed(name); return t.Length == spots.Length ? t[i] - 'a' : 0; }
}

public class TaleTap { public bool did, wrong, opened, got, ticked; public string say, go; }

/// One story: places, things and texts. It has no graphics, so every order of play can be tested automatically.
public class Tale
{
    public string save;                           // where progress is kept, when it is not the id
    public WeekPlan week;                         // only the weekly small room has one
    public string id, title, about, intro; public string[] ends; public string endView;
    public const string TurnLeft = "TurnLeft", TurnRight = "TurnRight";
    /// The walls of the room, in the order the player sees them when turning right.
    public string[] walls = { "main" };
    public readonly Dictionary<string, string[]> views = new Dictionary<string, string[]>();
    public readonly List<TaleRule> rules = new List<TaleRule>(); public readonly List<TaleItem> items = new List<TaleItem>(); public readonly List<TaleGoal> goals = new List<TaleGoal>();
    public readonly List<TaleLock> locks = new List<TaleLock>(); public readonly List<(string name, string when)> layers = new List<(string, string)>();

    // ---------------------------------------------------------------- writing a story
    public void View(string view, params string[] spots) => views[view] = spots;
    public void Item(string item, string name, string text) => items.Add(new TaleItem { id = item, name = name, about = text });
    public void Look(string view, string spot, string say, string when = null) => rules.Add(new TaleRule { view = view, spot = spot, say = say, when = when });
    public void Go(string spot, string to, string say = null, string when = null, string from = "main") => rules.Add(new TaleRule { view = from, spot = spot, go = to, say = say, when = when });
    public void Take(string view, string spot, string item, string when = null) => rules.Add(new TaleRule { view = view, spot = spot, give = item, when = ((when ?? "") + " !got_" + item).Trim() });
    public void Use(string view, string spot, string item, string set, string say, string go = null, string when = null) => rules.Add(new TaleRule { view = view, spot = spot, item = item, set = set, say = say, go = go, when = ((when ?? "") + " !" + set).Trim() });
    public void Buttons(string name, string view, string prefix, int[] answer, string set, string say, string wrong, string go = null, int count = 4, string when = null) => locks.Add(new TaleLock { name = name, view = view, answer = answer, set = set, say = say, wrong = wrong, go = go, when = when, spots = Enumerable.Range(0, count).Select(i => prefix + i).ToArray() });
    public void Dials(string name, string view, string prefix, string[] faces, int[] answer, string set, string say, string go = null, string when = null) => locks.Add(new TaleLock { name = name, view = view, answer = answer, set = set, say = say, go = go, when = when, dials = true, faces = faces, spots = Enumerable.Range(0, answer.Length).Select(i => prefix + i).ToArray() });
    /// Taps are "view spot", "view spot item" or "lock name".
    public void Goal(string done, string[] hints, params string[] taps) => goals.Add(new TaleGoal { done = done, hints = hints, taps = taps });
    public void Layer(string name, string when) => layers.Add((name, when));

    // ---------------------------------------------------------------- playing
    public TaleGoal Next(TaleState s) => goals.Find(g => !s.Is(g.done));
    public bool Finished(TaleState s) => Next(s) == null;

    public TaleTap Tap(TaleState s, string view, string spot, string hand)
    {
        var here = rules.Where(r => r.view == view && r.spot == spot && s.When(r.when)).ToList();
        if (!string.IsNullOrEmpty(hand) && s.Has(hand))
        {
            var use = here.Find(r => r.item == hand);
            if (use != null) { s.Set("used_" + hand); s.Set(use.set); return new TaleTap { did = true, opened = true, say = use.say, go = use.go }; }
            if (here.Any(r => r.item != null)) return new TaleTap { wrong = true, did = true };
        }
        foreach (var l in locks) if (l.view == view && l.spots.Contains(spot) && !s.Is(l.set) && s.When(l.when)) return Press(s, l, Array.IndexOf(l.spots, spot));
        var rule = here.Find(r => r.item == null); if (rule == null) return new TaleTap();
        s.Set(rule.set); if (rule.give != null) { s.Set("got_" + rule.give); return new TaleTap { did = true, got = true, say = items.Find(i => i.id == rule.give).name + "を手に入れた。" }; }
        return new TaleTap { did = true, say = rule.say, go = rule.go };
    }

    static TaleTap Press(TaleState s, TaleLock l, int i)
    {
        bool right;
        if (l.dials)
        {
            var t = Enumerable.Range(0, l.spots.Length).Select(k => l.Dial(s, k)).ToArray(); t[i] = (t[i] + 1) % l.faces.Length; s.Type(l.name, new string(t.Select(v => (char)('a' + v)).ToArray())); right = t.SequenceEqual(l.answer);
            if (!right) return new TaleTap { did = true, ticked = true };
        }
        else
        {
            var t = s.Typed(l.name) + (char)('a' + i); s.Type(l.name, t); if (t.Length < l.answer.Length) return new TaleTap { did = true, ticked = true };
            right = t == new string(l.answer.Select(v => (char)('a' + v)).ToArray()); if (!right) { s.Type(l.name, ""); return new TaleTap { did = true, wrong = true, say = l.wrong }; }
        }
        s.Set(l.set); return new TaleTap { did = true, opened = true, say = l.say, go = l.go };
    }

    /// The taps in one view that open this lock from here.
    public List<string> Solve(TaleState s, TaleLock l)
    {
        var t = new List<string>();
        if (l.dials) for (int i = 0; i < l.spots.Length; i++) for (int k = l.Dial(s, i); k != l.answer[i]; k = (k + 1) % l.faces.Length) t.Add(l.spots[i]);
        else
        {
            var now = s.Typed(l.name); int n = l.answer.Length, wrong = Enumerable.Range(0, l.spots.Length).First(i => i != l.answer[n - 1]);
            if (now != "") while ((t.Count + now.Length) % n != 0) t.Add(l.spots[wrong]);
            t.AddRange(l.answer.Select(i => l.spots[i]));
        }
        return t;
    }

    /// The wall a close-up belongs to.
    public string Wall(string view)
    {
        for (int i = 0; i < 9 && !walls.Contains(view); i++) view = rules.Find(r => r.go == view && r.item == null)?.view ?? locks.Find(l => l.go == view)?.view ?? "main";
        return view;
    }

    /// The taps that lead from a wall to a close-up right now, or null.
    public List<(string view, string spot)> Way(TaleState s, string to, string from = "main")
    {
        var back = new Dictionary<string, (string, string)> { { from, (null, null) } }; var q = new Queue<string>(); q.Enqueue(from);
        while (q.Count > 0)
        {
            var v = q.Dequeue(); if (v == to) { var w = new List<(string, string)>(); while (back[v].Item1 != null) { w.Add(back[v]); v = back[v].Item1; } w.Reverse(); return w; }
            int at = Array.IndexOf(walls, v); if (at >= 0 && walls.Length > 1) foreach (var (step, name) in new[] { (1, TurnRight), (walls.Length - 1, TurnLeft) }) { var n = walls[(at + step) % walls.Length]; if (!back.ContainsKey(n)) { back[n] = (v, name); q.Enqueue(n); } }
            foreach (var spot in views[v]) { var r = rules.Find(x => x.view == v && x.spot == spot && x.item == null && s.When(x.when)); if (r?.go != null && !back.ContainsKey(r.go)) { back[r.go] = (v, spot); q.Enqueue(r.go); } }
        }
        return null;
    }
}
