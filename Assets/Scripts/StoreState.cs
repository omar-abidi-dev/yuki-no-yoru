using System;
using System.Collections.Generic;

public enum StoreItem { None, Coin, FKey, Ice, Key, Card }
public enum StoreGoal { Card, Atm, Capsule, Freezer, Melt, Monitor, Door, Letter, Done }

/// Puzzle rules of the snowy convenience store, with no graphics, so every order of play can be tested automatically.
[Serializable]
public class StoreState
{
    public const string Code = "3581";                              // shelves of the four drinks on the receipt: grape, green tea, coffee, water
    public static readonly int[] Order = { 1, 3, 2, 0 };            // oden stick in the old video: triangle, egg, bar, circle
    public static readonly int[] Seasons = { 3, 1, 0, 2 };          // box buttons bear, bird, cat, rabbit. Magazines: spring rabbit, summer bird, autumn bear, winter cat
    public enum Result { Ignored, Next, Wrong, Solved }

    public string typed = "";
    public List<int> signs = new List<int>(), mags = new List<int>();
    public bool boxOpen, cardTaken, cardUsed, started, atmSolved, coinTaken, coinUsed, turned, fkeyTaken, freezerOpen, iceTaken, iceUsed, keyTaken, monitorOn, doorOpen, finished;
    public int[] hintLevel = new int[(int)StoreGoal.Done + 1];

    public StoreState Repaired()
    {
        typed = typed ?? ""; signs = signs ?? new List<int>();
        const int goals = (int)StoreGoal.Done + 1; mags = mags ?? new List<int>();
        if (hintLevel != null && hintLevel.Length == goals - 1) { var h = new List<int>(hintLevel); h.Insert(0, 0); hintLevel = h.ToArray(); }      // saves from before the card
        if (hintLevel == null || hintLevel.Length != goals) hintLevel = new int[goals];
        if (atmSolved) boxOpen = cardTaken = cardUsed = true;
        if (!cardUsed) typed = "";
        if (mags.Count >= Seasons.Length && !boxOpen) mags.Clear();
        if (typed.Length >= Code.Length && !atmSolved) typed = "";
        if (signs.Count >= Order.Length && !doorOpen) signs.Clear();
        return this;
    }

    public bool Has(StoreItem i)
    {
        switch (i)
        {
            case StoreItem.Card: return cardTaken && !cardUsed;
            case StoreItem.Coin: return coinTaken && !coinUsed;
            case StoreItem.FKey: return fkeyTaken && !freezerOpen;
            case StoreItem.Ice: return iceTaken && !iceUsed;
            case StoreItem.Key: return keyTaken && !monitorOn;
        }
        return false;
    }

    public Result PressKey(int digit)
    {
        if (atmSolved || !cardUsed) return Result.Ignored;
        typed += digit;
        if (typed.Length < Code.Length) return Result.Next;
        if (typed == Code) { atmSolved = true; return Result.Solved; }
        typed = ""; return Result.Wrong;
    }
    public bool ClearKeys() { if (atmSolved || typed == "") return false; typed = ""; return true; }

    public Result PressSign(int sign)
    {
        if (doorOpen || signs.Contains(sign)) return Result.Ignored;
        signs.Add(sign);
        if (signs.Count < Order.Length) return Result.Next;
        for (int i = 0; i < Order.Length; i++) if (signs[i] != Order[i]) { signs.Clear(); return Result.Wrong; }
        doorOpen = true; return Result.Solved;
    }

    public Result PressSeason(int button)
    {
        if (boxOpen || mags.Contains(button)) return Result.Ignored;
        mags.Add(button);
        if (mags.Count < Seasons.Length) return Result.Next;
        for (int i = 0; i < Seasons.Length; i++) if (mags[i] != Seasons[i]) { mags.Clear(); return Result.Wrong; }
        boxOpen = true; return Result.Solved;
    }
    public bool TakeCard() { if (!boxOpen || cardTaken) return false; return cardTaken = true; }
    public bool InsertCard(StoreItem held) { if (held != StoreItem.Card || !Has(held)) return false; return cardUsed = true; }

    public bool TakeCoin() { if (!atmSolved || coinTaken) return false; return coinTaken = true; }
    public bool InsertCoin(StoreItem held) { if (held != StoreItem.Coin || !Has(held)) return false; return coinUsed = true; }
    public bool TurnHandle() { if (!coinUsed || turned) return false; return turned = true; }
    public bool TakeCapsule() { if (!turned || fkeyTaken) return false; return fkeyTaken = true; }
    public bool OpenFreezer(StoreItem held) { if (held != StoreItem.FKey || !Has(held)) return false; return freezerOpen = true; }
    public bool TakeIce() { if (!freezerOpen || iceTaken) return false; return iceTaken = true; }
    public bool MeltIce(StoreItem held) { if (held != StoreItem.Ice || !Has(held)) return false; return iceUsed = true; }
    public bool TakeKey() { if (!iceUsed || keyTaken) return false; return keyTaken = true; }
    public bool StartMonitor(StoreItem held) { if (held != StoreItem.Key || !Has(held)) return false; return monitorOn = true; }
    public bool Finish() { if (!doorOpen) return false; return finished = true; }

    public StoreGoal Next => finished ? StoreGoal.Done : doorOpen ? StoreGoal.Letter : monitorOn ? StoreGoal.Door : keyTaken ? StoreGoal.Monitor : iceTaken ? StoreGoal.Melt : fkeyTaken ? StoreGoal.Freezer : coinTaken ? StoreGoal.Capsule : cardUsed ? StoreGoal.Atm : StoreGoal.Card;
}
