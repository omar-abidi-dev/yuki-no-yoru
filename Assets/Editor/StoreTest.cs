using System;
using UnityEditor;
using UnityEngine;

/// Plays the store rules in random orders: nobody may get stuck, and the hint must always point at something that can be done.
public static class StoreTest
{
    [MenuItem("Sakura/Test the store puzzles")]
    public static void Run()
    {
        var items = (StoreItem[])Enum.GetValues(typeof(StoreItem));
        for (int game = 0; game < 5000; game++)
        {
            var r = new System.Random(game); var s = new StoreState();
            for (int m = r.Next(0, 600); m > 0; m--)
            {
                var it = items[r.Next(items.Length)];
                switch (r.Next(15))
                {
                    case 0: s.PressKey(r.Next(10)); break; case 1: s.PressSign(r.Next(4)); break; case 2: s.TakeCoin(); break; case 3: s.InsertCoin(it); break; case 4: s.TurnHandle(); break; case 5: s.TakeCapsule(); break;
                    case 6: s.OpenFreezer(it); break; case 7: s.TakeIce(); break; case 8: s.MeltIce(it); break; case 9: s.TakeKey(); break; case 10: s.StartMonitor(it); break; case 11: s.PressSeason(r.Next(4)); break; case 12: s.TakeCard(); break; case 13: s.InsertCard(it); break; default: if (r.Next(8) == 0) s.ClearKeys(); break;
                }
                if (r.Next(60) == 0) s = JsonUtility.FromJson<StoreState>(JsonUtility.ToJson(s)).Repaired();
            }
            for (int step = 0; s.Next != StoreGoal.Done; step++)
            {
                var before = s.Next;
                switch (before)
                {
                    case StoreGoal.Card: while (s.mags.Count > 0 && !s.boxOpen) for (int k = 0; k < 4 && s.mags.Count > 0; k++) s.PressSeason(k); foreach (var k in StoreState.Seasons) s.PressSeason(k); s.TakeCard(); s.InsertCard(StoreItem.Card); break;
                    case StoreGoal.Atm: s.ClearKeys(); foreach (var c in StoreState.Code) s.PressKey(c - '0'); s.TakeCoin(); break;
                    case StoreGoal.Capsule: s.InsertCoin(StoreItem.Coin); s.TurnHandle(); s.TakeCapsule(); break;
                    case StoreGoal.Freezer: s.OpenFreezer(StoreItem.FKey); s.TakeIce(); break;
                    case StoreGoal.Melt: s.MeltIce(StoreItem.Ice); s.TakeKey(); break;
                    case StoreGoal.Monitor: s.StartMonitor(StoreItem.Key); break;
                    case StoreGoal.Door: while (s.signs.Count > 0 && !s.doorOpen) for (int k = 0; k < 4 && s.signs.Count > 0; k++) s.PressSign(k); foreach (var k in StoreState.Order) s.PressSign(k); break;
                    case StoreGoal.Letter: s.Finish(); break;
                }
                if (s.Next == before || step > 9) throw new Exception("STORE STUCK in game " + game + " at " + before);
            }
            foreach (var i in items) if (i != StoreItem.None && s.monitorOn && s.Has(i)) throw new Exception("STORE item left over: " + i);
        }
        if (Texts.StoreHints.Length != 9) throw new Exception("STORE hints");
        var old = JsonUtility.FromJson<StoreState>("{\"started\":true,\"atmSolved\":true,\"coinTaken\":true,\"typed\":\"3581\",\"hintLevel\":[3,1,0,0,0,0,0,0]}").Repaired();
        if (old.Next != StoreGoal.Capsule || !old.Has(StoreItem.Coin) || old.Has(StoreItem.Card) || old.hintLevel.Length != 9 || old.hintLevel[(int)StoreGoal.Atm] != 3) throw new Exception("STORE old save");
        Debug.Log("STORE OK: 5000 random games, nobody stuck");
    }
}
