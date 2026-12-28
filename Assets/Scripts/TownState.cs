using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// What the town remembers: which places shine, what was found, how many days were played, which gifts have come.
public static class Town
{
    public static readonly string[] Places = { "pl", "yu", "mt", "kf", "cs", "rc", "nt", "bs", "wk" };
    /// These buildings say "opening soon". To open one in an update, take its name out of this list.
    public static readonly string[] Soon = { };             // put an id here to close a building until an update
    public static bool AllOpen;                       // only the tests set this
    public static bool IsOpen(string id) => AllOpen || !Soon.Contains(id);

    /// A gift for the town after this many days of play.
    public static readonly (string id, int days)[] Gifts = { ("yuki", 1), ("bench", 3), ("post", 5), ("tree", 7), ("kamakura", 10), ("strings", 14), ("ramen", 20), ("boat", 30), ("terrace", 45), ("icestar", 60), ("balloon", 80), ("fire", 100) };
    public const int Things = 8, Spots = 24;

    static HashSet<int> Read(string key) => new HashSet<int>(PlayerPrefs.GetString(key, "").Split(',').Select(s => int.TryParse(s, out int n) ? n : int.MinValue).Where(n => n != int.MinValue));
    static void Write(string key, IEnumerable<int> set) { PlayerPrefs.SetString(key, string.Join(",", set)); PlayerPrefs.Save(); }

    // ---- days of play. Older saves have no such list: their stamps count.
    static HashSet<int> Played() => PlayerPrefs.HasKey("days") ? Read("days") : Read("stamps");
    public static int Days => Played().Count;
    public static void PlayedToday() { var d = Played(); d.Add(Daily.Number(Daily.Today)); Write("days", d.OrderBy(x => x)); }
    public static int GiftsFor(int days) => Gifts.Count(g => g.days <= days);
    public static int GiftsSeen { get => PlayerPrefs.GetInt("gifts", 0); set { PlayerPrefs.SetInt("gifts", value); PlayerPrefs.Save(); } }

    // ---- one hidden thing a day: all eight come once in every eight days, and the place changes every day
    public static (int thing, int spot) Hidden(DateTime day)
    {
        int n = Daily.Number(day), block = Mathf.FloorToInt(n / (float)Things), k = n - block * Things;
        return (Order(block)[k], SpotOf(n));
    }
    static int SpotOf(int n) => 2 * new Dice(n * 31 + 5).Next(Spots / 2) + (n & 1);     // even and odd days have their own places, so it always moves
    static List<int> Order(int block)
    {
        var l = new Dice(block * 53 + 11).Mix(Enumerable.Range(0, Things)); int last = new Dice((block - 1) * 53 + 11).Mix(Enumerable.Range(0, Things))[Things - 1];
        if (l[0] == last) (l[0], l[3]) = (l[3], l[0]);
        return l;
    }
    static List<string> Finds() => PlayerPrefs.GetString("finds", "").Split(',').Where(s => s.Contains(':')).ToList();
    public static bool FoundToday => Finds().Any(s => s.StartsWith(Daily.Number(Daily.Today) + ":"));
    public static void Find() { if (FoundToday) return; var l = Finds(); l.Add(Daily.Number(Daily.Today) + ":" + Hidden(Daily.Today).thing); PlayerPrefs.SetString("finds", string.Join(",", l)); PlayedToday(); }
    public static int Count(int thing) => Finds().Count(s => s.EndsWith(":" + thing));
    public static int FindCount => Finds().Count;

    // ---- places that shine, because their story was finished once
    static List<string> LitList() => PlayerPrefs.GetString("lit", "").Split(',').Where(s => s != "").ToList();
    public static bool Lit(string id) => LitList().Contains(id);
    public static void Light(string id) { var l = LitList(); if (l.Contains(id)) return; l.Add(id); PlayerPrefs.SetString("lit", string.Join(",", l)); PlayerPrefs.Save(); }
}
