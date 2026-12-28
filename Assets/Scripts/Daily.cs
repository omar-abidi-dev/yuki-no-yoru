using System;
using System.Collections.Generic;
using System.Linq;

/// The same numbers for everybody on the same date, on every phone.
public class Dice
{
    uint s;
    public Dice(int seed) { s = (uint)seed * 2654435761u ^ 0x9E3779B9u; if (s == 0) s = 1; for (int i = 0; i < 8; i++) Next(2); }
    public int Next(int n) { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return (int)(s % (uint)n); }
    public int Range(int a, int b) => a + Next(b - a + 1);
    public List<T> Mix<T>(IEnumerable<T> list) { var l = list.ToList(); for (int i = l.Count - 1; i > 0; i--) { int k = Next(i + 1); (l[i], l[k]) = (l[k], l[i]); } return l; }
}

/// One small puzzle. The screen draws it; Tap changes it. Answer gives the taps that solve it from here.
public abstract class DayPuzzle
{
    public int Level;
    public abstract bool Solved { get; }
    public abstract void Tap(string name);
    public abstract void Reset();
    public abstract List<string> Answer();
    public abstract bool OneAnswer();                 // counted again from the clues alone, used by the test
    public abstract string Hint(int step);
    public static int Num(string name) => name[1] - '0' + (name.Length > 2 ? (name[1] - '0') * 9 + name[2] - '0' : 0);
}

public static class Daily
{
    public const int Goods = 8;
    public static readonly string[] Icon = { "onigiri", "nikuman", "tea", "coffee", "milk", "pudding", "mikan", "dorayaki" };
    public static Func<DateTime> Clock = () => DateTime.Now;
    public static DateTime Today => Clock().Date;
    public static int Number(DateTime d) => (int)(d.Date - new DateTime(2026, 1, 1)).TotalDays;
    /// Four levels, one week each, then it starts again.
    public static int LevelOf(DateTime d) => (Number(d) + 3) / 7 % 4;

    public static DayPuzzle For(DateTime day)
    {
        var r = new Dice(Number(day) + 77); int level = LevelOf(day);
        DayPuzzle p;
        switch (day.DayOfWeek)
        {
            case DayOfWeek.Monday: p = new ShelfPuzzle(r, level); break;
            case DayOfWeek.Tuesday: p = new LampPuzzle(r, level); break;
            case DayOfWeek.Wednesday: p = new ReceiptPuzzle(r, level); break;
            case DayOfWeek.Thursday: p = new BentoPuzzle(r, level); break;
            case DayOfWeek.Friday: p = new LockPuzzle(r, level); break;
            case DayOfWeek.Saturday: p = new IcePuzzle(r, level); break;
            default: p = new ShoppingPuzzle(r, level); break;
        }
        p.Level = level;
        return p;
    }

    public static IEnumerable<int[]> Orders(int n)
    {
        IEnumerable<int[]> Go(int[] a, int k)
        {
            if (k == n) { yield return (int[])a.Clone(); yield break; }
            for (int i = k; i < n; i++) { (a[k], a[i]) = (a[i], a[k]); foreach (var x in Go(a, k + 1)) yield return x; (a[k], a[i]) = (a[i], a[k]); }
        }
        return Go(Enumerable.Range(0, n).ToArray(), 0);
    }
}

/// Monday: put the goods in the order the clues describe. Tap two to swap them.
public class ShelfPuzzle : DayPuzzle
{
    public readonly int[] goods; public int[] now; public int picked = -1; public readonly List<string> clues = new List<string>();
    readonly int[] first, right; readonly List<Func<int[], bool>> rules = new List<Func<int[], bool>>();
    readonly int n;
    public ShelfPuzzle(Dice r, int level)
    {
        n = level < 2 ? 4 : 5; goods = r.Mix(Enumerable.Range(0, Daily.Goods)).Take(n).ToArray(); right = r.Mix(Enumerable.Range(0, n)).ToArray();
        string G(int i) => Texts.Goods[goods[i]];
        int At(int[] o, int g) => Array.IndexOf(o, g);
        var pool = new List<(string, Func<int[], bool>)>();
        for (int a = 0; a < n; a++)
        {
            int x = a;
            if (level < 2) { pool.Add((G(x) + "は、いちばん左。", o => At(o, x) == 0)); pool.Add((G(x) + "は、いちばん右。", o => At(o, x) == n - 1)); }
            pool.Add((G(x) + "は、はしではない。", o => At(o, x) > 0 && At(o, x) < n - 1));
            if (n == 5) pool.Add((G(x) + "は、まんなか。", o => At(o, x) == 2));
            for (int b = 0; b < n; b++)
            {
                int y = b; if (x == y) continue;
                pool.Add((G(x) + "は、" + G(y) + "より左。", o => At(o, x) < At(o, y)));
                pool.Add((G(x) + "は、" + G(y) + "のすぐ右。", o => At(o, x) == At(o, y) + 1));
                if (x < y) { pool.Add((G(x) + "と" + G(y) + "は、となりどうし。", o => Math.Abs(At(o, x) - At(o, y)) == 1)); pool.Add((G(x) + "と" + G(y) + "は、となりではない。", o => Math.Abs(At(o, x) - At(o, y)) != 1)); }
            }
        }
        var left = Daily.Orders(n).ToList(); var used = new List<(string, Func<int[], bool>)>();
        foreach (var c in r.Mix(pool.Where(c => c.Item2(right))))
        {
            if (left.Count == 1) break;
            var next = left.Where(c.Item2).ToList();
            if (next.Count < left.Count) { left = next; used.Add(c); }
        }
        for (int i = used.Count - 1; i >= 0; i--) { var less = used.Where((_, k) => k != i).ToList(); if (Daily.Orders(n).Count(o => less.All(c => c.Item2(o))) == 1) used = less; }
        foreach (var c in used) { clues.Add(c.Item1); rules.Add(c.Item2); }
        do first = r.Mix(Enumerable.Range(0, n)).ToArray(); while (first.Where((g, i) => g == right[i]).Count() > 1);
        now = (int[])first.Clone();
    }
    public override bool Solved => now.SequenceEqual(right);
    public override void Tap(string name) { int i = Num(name); if (picked < 0) picked = i; else { (now[i], now[picked]) = (now[picked], now[i]); picked = -1; } }
    public override void Reset() { now = (int[])first.Clone(); picked = -1; }
    public override List<string> Answer()
    {
        var t = new List<string>(); var a = (int[])now.Clone(); if (picked >= 0) t.Add("c" + picked);
        for (int i = 0; i < n; i++) if (a[i] != right[i]) { int k = Array.IndexOf(a, right[i]); t.Add("c" + i); t.Add("c" + k); (a[i], a[k]) = (a[k], a[i]); }
        return t;
    }
    public override bool OneAnswer() => Daily.Orders(n).Count(o => rules.All(f => f(o))) == 1 && rules.All(f => f(right));
    public override string Hint(int step) => step == 0 ? "「すぐ右」や「となり」の文から考えよう。" : step == 1 ? "いちばん左は、" + Texts.Goods[goods[right[0]]] + "。" : "左から、" + string.Join("、", right.Select(g => Texts.Goods[goods[g]])) + "。";
}

/// Tuesday: a lamp changes itself and its neighbours. Light them all.
public class LampPuzzle : DayPuzzle
{
    public readonly int size; public bool[] on; public HashSet<int> marks = new HashSet<int>(); readonly bool[] first;
    public LampPuzzle(Dice r, int level)
    {
        size = level < 2 ? 3 : 4; int presses = 3 + level;
        do { on = Enumerable.Repeat(true, size * size).ToArray(); foreach (var i in r.Mix(Enumerable.Range(0, size * size)).Take(presses)) Press(on, i); } while (Best(on).Count < Math.Min(3 + level / 2, 4));
        first = (bool[])on.Clone();
    }
    void Press(bool[] b, int i)
    {
        int x = i % size, y = i / size; b[i] = !b[i];
        if (x > 0) b[i - 1] = !b[i - 1]; if (x < size - 1) b[i + 1] = !b[i + 1]; if (y > 0) b[i - size] = !b[i - size]; if (y < size - 1) b[i + size] = !b[i + size];
    }
    /// The shortest answer: try every first row; the rows below then have no choice.
    List<int> Best(bool[] from)
    {
        List<int> best = null;
        for (int m = 0; m < 1 << size; m++)
        {
            var b = (bool[])from.Clone(); var p = new List<int>();
            for (int i = 0; i < size * size; i++) if (i < size ? (m >> i & 1) == 1 : !b[i - size]) { Press(b, i); p.Add(i); }
            if (b.All(v => v) && (best == null || p.Count < best.Count)) best = p;
        }
        return best;
    }
    public override bool Solved => on.All(v => v);
    public override void Tap(string name) { int i = Num(name); Press(on, i); if (marks.Count > 0) { marks.Remove(i); } }
    public override void Reset() { on = (bool[])first.Clone(); marks.Clear(); }
    public override List<string> Answer() => Best(on).Select(i => "c" + i).ToList();
    public override bool OneAnswer() => Best(first) != null;      // many ways are fine here: the goal itself is the check
    public override string Hint(int step)
    {
        if (step == 0) return "同じ明かりを二度押すと、元にもどる。\n押す順番は、関係ない。";
        if (step == 1) return "あと" + Best(on).Count + "回で、全部つけられる。";
        marks = new HashSet<int>(Best(on)); return "赤い印の明かりを、一回ずつ押そう。";
    }
}

/// Wednesday: work out the secret number of each thing from the sums.
public class ReceiptPuzzle : DayPuzzle
{
    public class Line { public int[] plus; public int minus = -1; public int sum; public int Of(int[] v) => plus.Sum(i => v[i]) - (minus >= 0 ? v[minus] : 0); }
    public readonly int[] goods; public int[] now; public List<Line> lines; readonly int[] right; readonly int n;
    public ReceiptPuzzle(Dice r, int level)
    {
        n = level < 2 ? 3 : 4; goods = r.Mix(Enumerable.Range(0, Daily.Goods)).Take(n).ToArray();
        while (true)
        {
            right = r.Mix(Enumerable.Range(1, 9)).Take(n).ToArray(); var pool = new List<Line>();
            for (int a = 0; a < n; a++)
            {
                if (level < 2) pool.Add(new Line { plus = new[] { a, a } });
                for (int b = a + 1; b < n; b++) { pool.Add(new Line { plus = new[] { a, b } }); if (level > 0) for (int c = b; c < n; c++) pool.Add(new Line { plus = new[] { a, b, c } }); }
                if (level > 0) for (int b = 0; b < n; b++) if (right[a] > right[b]) pool.Add(new Line { plus = new[] { a }, minus = b });
            }
            lines = new List<Line>(); int left = 99999;
            foreach (var l in r.Mix(pool)) { if (left == 1) break; l.sum = l.Of(right); lines.Add(l); int c = Count(lines); if (c < left) left = c; else lines.Remove(l); }
            for (int i = lines.Count - 1; i >= 0; i--) { var less = lines.Where((_, k) => k != i).ToList(); if (Count(less) == 1) lines = less; }
            if (Count(lines) == 1 && lines.Count >= n && lines.Count <= 5) break;
        }
        Reset();
    }
    int Count(List<Line> ls)
    {
        int c = 0, all = (int)Math.Pow(9, n); var v = new int[n];
        for (int k = 0; k < all; k++) { for (int i = 0, q = k; i < n; i++, q /= 9) v[i] = q % 9 + 1; if (ls.All(l => l.Of(v) == l.sum)) c++; }
        return c;
    }
    public override bool Solved => now.SequenceEqual(right);
    public override void Tap(string name) { int i = Num(name); now[i] = now[i] % 9 + 1; }
    public override void Reset() => now = Enumerable.Repeat(1, n).ToArray();
    public override List<string> Answer() { var t = new List<string>(); for (int i = 0; i < n; i++) for (int k = now[i]; k != right[i]; k = k % 9 + 1) t.Add("d" + i); return t; }
    public override bool OneAnswer() => Count(lines) == 1 && lines.All(l => l.Of(right) == l.sum);
    public override string Hint(int step) => step == 0 ? "二つの式をくらべて、ちがうところを見よう。" : step == 1 ? Texts.Goods[goods[0]] + "は「" + right[0] + "」。" : string.Join("、", right.Select((v, i) => Texts.Goods[goods[i]] + "は" + v)) + "。";
}

/// Thursday: every row, column and box holds each of the four things once.
public class BentoPuzzle : DayPuzzle
{
    static List<int[]> all;
    public readonly int[] goods, given; public int[] now; readonly int[] right;
    static List<int[]> All()
    {
        if (all != null) return all; all = new List<int[]>(); var g = new int[16];
        void Go(int i)
        {
            if (i == 16) { all.Add((int[])g.Clone()); return; }
            for (int v = 1; v <= 4; v++) { bool ok = true; for (int k = 0; k < i && ok; k++) if (g[k] == v && (k / 4 == i / 4 || k % 4 == i % 4 || k / 8 == i / 8 && k % 4 / 2 == i % 4 / 2)) ok = false; if (ok) { g[i] = v; Go(i + 1); } }
        }
        Go(0); return all;
    }
    static int Count(int[] g) => All().Count(a => { for (int i = 0; i < 16; i++) if (g[i] > 0 && g[i] != a[i]) return false; return true; });
    public BentoPuzzle(Dice r, int level)
    {
        goods = r.Mix(Enumerable.Range(0, Daily.Goods)).Take(4).ToArray(); right = All()[r.Next(All().Count)]; given = (int[])right.Clone(); int want = 8 - level;
        foreach (var i in r.Mix(Enumerable.Range(0, 16))) { if (given.Count(v => v > 0) <= want) break; int v0 = given[i]; given[i] = 0; if (Count(given) != 1) given[i] = v0; }
        Reset();
    }
    public override bool Solved => now.SequenceEqual(right);
    public override void Tap(string name) { int i = Num(name); if (given[i] == 0) now[i] = (now[i] + 1) % 5; }
    public override void Reset() => now = (int[])given.Clone();
    public override List<string> Answer() { var t = new List<string>(); for (int i = 0; i < 16; i++) for (int k = now[i]; k != right[i]; k = (k + 1) % 5) t.Add("c" + i); return t; }
    public override bool OneAnswer() => Count(given) == 1;
    string Row(int y) => string.Join("、", Enumerable.Range(0, 4).Select(x => Texts.Goods[goods[right[y * 4 + x] - 1]]));
    public override string Hint(int step) => step == 0 ? "三つそろっている列から、うめていこう。" : step == 1 ? "いちばん上の段は、左から\n" + Row(0) + "。" : "上から2段目：" + Row(1) + "\n3段目：" + Row(2) + "\n4段目：" + Row(3);
}

/// Friday: find the three-digit code from old tries.
public class LockPuzzle : DayPuzzle
{
    public readonly List<(int[] digits, int place, int number)> tries = new List<(int[], int, int)>(); public int[] now; readonly int[] right;
    static readonly List<int[]> Codes = (from a in Enumerable.Range(0, 10) from b in Enumerable.Range(0, 10) from c in Enumerable.Range(0, 10) where a != b && b != c && a != c select new[] { a, b, c }).ToList();
    static (int, int) Marks(int[] g, int[] code) { int p = 0, n = 0; for (int i = 0; i < 3; i++) if (g[i] == code[i]) p++; else if (code.Contains(g[i])) n++; return (p, n); }
    public LockPuzzle(Dice r, int level)
    {
        right = Codes[r.Next(Codes.Count)]; var left = Codes.ToList(); int want = 4 + level / 2;
        while (left.Count > 1)
        {
            // Easy weeks use the most helpful tries, hard weeks need one more step of thinking.
            int[] pick = null; int best = int.MaxValue, goal = tries.Count + 1 >= want ? 1 : (int)Math.Pow(720, 1 - (tries.Count + 1f) / want);
            for (int k = 0; k < 30; k++) { var g = Codes[r.Next(Codes.Count)]; if (g.SequenceEqual(right)) continue; int c = left.Count(x => Marks(g, x) == Marks(g, right)); if (c < left.Count && Math.Abs(c - goal) < best) { best = Math.Abs(c - goal); pick = g; } }
            if (pick == null) continue;
            var m = Marks(pick, right); tries.Add((pick, m.Item1, m.Item2)); left = left.Where(x => Marks(pick, x) == m).ToList();
        }
        for (int i = tries.Count - 1; i >= 0; i--) { var t = tries[i]; tries.RemoveAt(i); if (Count() != 1) tries.Insert(i, t); }
        Reset();
    }
    int Count() => Codes.Count(x => tries.All(t => Marks(t.digits, x) == (t.place, t.number)));
    public override bool Solved => now.SequenceEqual(right);
    public override void Tap(string name) { int i = Num(name); now[i] = (now[i] + 1) % 10; }
    public override void Reset() => now = new[] { 0, 0, 0 };
    public override List<string> Answer() { var t = new List<string>(); for (int i = 0; i < 3; i++) for (int k = now[i]; k != right[i]; k = (k + 1) % 10) t.Add("d" + i); return t; }
    public override bool OneAnswer() => Count() == 1;
    public override string Hint(int step) => step == 0 ? "同じ数字は、二度使われていない。\nまず、入っていない数字を消そう。" : step == 1 ? "左の数字は「" + right[0] + "」。" : "答えは「" + string.Join("", right) + "」。";
}

/// Saturday: the snowman slides until something stops it.
public class IcePuzzle : DayPuzzle
{
    public const int W = 7; public readonly bool[] rock = new bool[W * W]; public int at; public readonly int goal; readonly int start;
    static readonly string[] Ways = { "up", "right", "down", "left" }; static readonly int[] DX = { 0, 1, 0, -1 }, DY = { -1, 0, 1, 0 };
    public IcePuzzle(Dice r, int level)
    {
        for (int round = 0; ; round++)
        {
            Array.Clear(rock, 0, rock.Length); foreach (var i in r.Mix(Enumerable.Range(0, W * W)).Take(r.Range(8, 12))) rock[i] = true;
            var free = r.Mix(Enumerable.Range(0, W * W).Where(i => !rock[i])); start = free[0]; bool ok = false;
            foreach (var g in free.Skip(1).Take(14)) { goal = g; var p = Path(start); int want = round < 400 ? 4 + level : 3; if (p != null && p.Count >= want && p.Count <= want + 2) { ok = true; break; } }
            if (ok) break;
        }
        at = start;
    }
    int Slide(int p, int d) { int x = p % W, y = p / W; while (true) { int a = x + DX[d], b = y + DY[d]; if (a < 0 || b < 0 || a >= W || b >= W || rock[b * W + a]) return y * W + x; x = a; y = b; if (y * W + x == goal) return goal; } }
    List<string> Path(int from)
    {
        var back = new Dictionary<int, (int, int)> { { from, (-1, -1) } }; var q = new Queue<int>(); q.Enqueue(from);
        while (q.Count > 0) { int p = q.Dequeue(); if (p == goal) { var t = new List<string>(); while (back[p].Item1 >= 0) { t.Add(Ways[back[p].Item2]); p = back[p].Item1; } t.Reverse(); return t; } for (int d = 0; d < 4; d++) { int n = Slide(p, d); if (!back.ContainsKey(n)) { back[n] = (p, d); q.Enqueue(n); } } }
        return null;
    }
    public bool Stuck => Path(at) == null;
    public override bool Solved => at == goal;
    public override void Tap(string name) => at = Slide(at, Array.IndexOf(Ways, name));
    public override void Reset() => at = start;
    public override List<string> Answer() => Path(at) ?? new List<string>();
    public override bool OneAnswer() => Path(start) != null;
    static string Arrow(string w) => w == "up" ? "↑" : w == "right" ? "→" : w == "down" ? "↓" : "←";
    public override string Hint(int step)
    {
        if (step == 0) return "明かりの手前で止まれる場所を、\n先に探そう。";
        var a = Answer(); if (a.Count == 0) return "ここからは行けない。\n「最初から」を押そう。";
        return step == 1 ? "次は「" + Arrow(a[0]) + "」。" : "ここから、" + string.Join(" ", a.Select(Arrow)) + "。";
    }
}

/// Sunday: buy exactly this many things for exactly this much.
public class ShoppingPuzzle : DayPuzzle
{
    public readonly int[] goods, price; public readonly int count, total; public bool[] now; readonly int right; readonly int n;
    public ShoppingPuzzle(Dice r, int level)
    {
        n = Math.Min(8, 6 + level); count = level < 2 ? 3 : 4; goods = r.Mix(Enumerable.Range(0, Daily.Goods)).Take(n).ToArray();
        while (true)
        {
            price = r.Mix(Enumerable.Range(6, 33)).Take(n).Select(v => v * 10).ToArray(); right = r.Mix(Enumerable.Range(0, n)).Take(count).Aggregate(0, (m, i) => m | 1 << i); total = Sum(right);
            if (Ways() == 1) break;
        }
        Reset();
    }
    int Sum(int m) => Enumerable.Range(0, n).Where(i => (m >> i & 1) == 1).Sum(i => price[i]);
    static int Bits(int m) { int c = 0; for (; m > 0; m >>= 1) c += m & 1; return c; }
    int Ways() => Enumerable.Range(0, 1 << n).Count(m => Bits(m) == count && Sum(m) == total);
    int Mask => Enumerable.Range(0, n).Where(i => now[i]).Aggregate(0, (m, i) => m | 1 << i);
    public int Chosen => Bits(Mask); public int Money => Sum(Mask);
    public override bool Solved => Mask == right;
    public override void Tap(string name) { int i = Num(name); now[i] = !now[i]; }
    public override void Reset() => now = new bool[n];
    public override List<string> Answer() => Enumerable.Range(0, n).Where(i => now[i] != ((right >> i & 1) == 1)).Select(i => "c" + i).ToList();
    public override bool OneAnswer() => Ways() == 1;
    public override string Hint(int step) { var g = Enumerable.Range(0, n).Where(i => (right >> i & 1) == 1).Select(i => Texts.Goods[goods[i]]).ToList(); return step == 0 ? "十の位の数字だけを、先に足してみよう。" : step == 1 ? g[0] + "は、買い物に入っている。" : string.Join("、", g) + "。"; }
}
