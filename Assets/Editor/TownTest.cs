using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// Two years of hidden things, the list of gifts, and the pictures they need.
public static class TownTest
{
    [MenuItem("Sakura/Test the town")]
    public static void Run()
    {
        int bad = 0; void Bad(string s) { bad++; if (bad < 20) Debug.LogError("TOWN " + s); }
        var spots = new int[Town.Spots]; var last = (-1, -1); var first = new DateTime(2026, 12, 24); while ((Daily.Number(first) % 8) != 0) first = first.AddDays(1);
        for (int b = 0; b < 92; b++)
        {
            var seen = new HashSet<int>();
            for (int k = 0; k < 8; k++) { var h = Town.Hidden(first.AddDays(b * 8 + k)); if (h != Town.Hidden(first.AddDays(b * 8 + k))) Bad("not the same twice"); if (h.thing < 0 || h.thing >= Town.Things || h.spot < 0 || h.spot >= Town.Spots) Bad("out of range"); else spots[h.spot]++; if (h.thing == last.Item1) Bad("same thing two days in a row, block " + b); if (h.spot == last.Item2) Bad("same place two days in a row, block " + b + " day " + k); seen.Add(h.thing); last = (h.thing, h.spot); }
            if (seen.Count != 8) Bad("block " + b + " has only " + seen.Count + " things");
        }
        if (spots.Any(n => n == 0)) Bad("a place is never used");
        for (int i = 1; i < Town.Gifts.Length; i++) if (Town.Gifts[i].days <= Town.Gifts[i - 1].days) Bad("gift order");
        var data = JsonUtility.FromJson<ViewData>(Resources.Load<TextAsset>("Rooms/town_data").text); bool Has(string n) => data.spots.Any(a => a.name == n); bool Pic(string n) => Resources.Load<Texture2D>("Rooms/" + n) != null;
        foreach (var g in Town.Gifts) { if (g.id != "fire" && (!Has("g_" + g.id) || !Pic("tw_g_" + g.id))) Bad("gift " + g.id); if (g.id != "fire" && Texts.Gift(g.id) == Texts.Gift("fire")) Bad("gift name " + g.id); }
        foreach (var p in Town.Places) if (!Has("to_" + p) || p != "cs" && p != "wk" && (!Has("lit_" + p) || !Pic("tw_lit_" + p))) Bad("place " + p);
        for (int i = 0; i < Town.Spots; i++) if (!Has("p_f" + i.ToString("00"))) Bad("spot " + i); for (int i = 0; i < Town.Things; i++) if (!Pic("tw_find" + i)) Bad("thing " + i); for (int i = 0; i < 7; i++) if (!Pic("tw_person" + i)) Bad("person " + i);
        if (Texts.Thing.Length != Town.Things || Texts.ThingAbout.Length != Town.Things) Bad("texts"); foreach (var s in Town.Soon) if (!Town.Places.Contains(s)) Bad("soon " + s);
        Debug.Log("TOWN days 736, places used " + spots.Min() + " to " + spots.Max() + " times, bad " + bad);
    }
}
