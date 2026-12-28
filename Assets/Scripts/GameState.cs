using System;
using System.Collections.Generic;

public enum Item { None, Crank, Photo, Lens, Key, Bulb, Film, HalfA, Negative, HalfB, Grad, Wind }
public enum Goal { Drawer, Wind, Clock, Lens, Hats, Door, Backdrop, Trunk, Stools, Lights, Dark, Bulb, Trays, Develop, Safe, Tiles, Join, Last, Done }

/// All puzzle rules, with no graphics, so every order of play can be tested automatically.
[Serializable]
public class GameState
{
    public static readonly int[] DrawerCode = { 5, 8, 6 };      // petals on the three pressed flowers
    public const int ClosingHour = 5, ClosingMinute = 30;       // shown on the old photo
    public static readonly int[] ChartCode = { 6, 9, 4 };       // height chart: sun, moon, star
    // Buttons from top to bottom: 0 straw hat, 1 top hat, 2 beret, 3 bowler. Hooks 1 to 4 in the past: top hat, bowler, straw hat, beret.
    public static readonly int[] HatOrder = { 1, 3, 0, 2 };

    // The studio
    public const int Spring = 3;                                // summer, autumn, winter, spring
    public static readonly int[] Birds = { 1, 0, 3, 0 };        // 0 up, 1 right, 2 down, 3 left: how birds 1 to 4 fly
    public static readonly int[] StoolOrder = { 1, 0, 2 };      // heights from left to right in the family portrait
    public static readonly bool[] LampsOn = { true, false, true, true, false };     // stage lights in the past

    // The darkroom
    public static readonly int[] TrayOrder = { 1, 2, 0 };       // trays from left to right: square, circle, triangle. The glowing marks: circle, triangle, square
    public static readonly int[] SafeCode = { 3, 9, 7, 1 };     // backs of the photos 7 3 1 9, sorted from the smallest tree to the biggest
    public static bool TileLight(int i) => i % 2 == 0;          // the opposite of the negative

    public int[] digits = { 0, 0, 0 };
    public int hour = 10, minute = 10;
    public int[] chart = { 0, 0, 0 };
    public bool boxOpen, windTaken, wound;
    public bool started, drawerOpen, crankTaken, photoTaken, clockSolved, lensTaken, lensFitted, hatsSolved, doorOpen;
    public bool inStudio, crankFitted, trunkOpen, bulbTaken, stoolsSolved, filmTaken, lightsSolved, darkOpen;
    public bool inDark, bulbFitted, traysSolved, developed, safeOpen, halfATaken, negativeTaken, tilesSolved, halfBTaken, joined, framed, finished;
    public List<int> trays = new List<int>();
    public int[] safe = { 0, 0, 0, 0 };
    public bool[] tiles = new bool[9];
    public int season;
    public int[] arrows = { 0, 0, 0, 0 };
    public int[] stools = { 2, 1, 0 };
    public bool[] switches = new bool[5];
    public List<int> hats = new List<int>();
    public int[] hintLevel = new int[(int)Goal.Done];

    /// Makes a save from an older version fit this one.
    public GameState Repaired()
    {
        if (hintLevel.Length == (int)Goal.Done - 1) { var h = new List<int>(hintLevel); h.Insert(1, 0); hintLevel = h.ToArray(); }      // saves from before the winding key
        if (clockSolved) boxOpen = windTaken = wound = true;
        if (chart == null || chart.Length != 3) chart = new int[3];
        if (hintLevel.Length < (int)Goal.Done) Array.Resize(ref hintLevel, (int)Goal.Done);
        return this;
    }

    public bool TurnDial(int i)
    {
        if (drawerOpen) return false;
        digits[i] = (digits[i] + 1) % 10;
        for (int k = 0; k < 3; k++) if (digits[k] != DrawerCode[k]) return false;
        return drawerOpen = true;
    }

    public bool TurnChart(int i)
    {
        if (boxOpen) return false;
        chart[i] = (chart[i] + 1) % 10;
        for (int k = 0; k < 3; k++) if (chart[k] != ChartCode[k]) return false;
        return boxOpen = true;
    }
    public bool WindClock(Item held) => held == Item.Wind && Has(Item.Wind) && (wound = true);

    public bool TurnClock(int hours, int minutes)
    {
        if (!wound || clockSolved) return false;
        hour = (hour + hours) % 12;
        minute = (minute + minutes) % 60;
        return clockSolved = hour == ClosingHour && minute == ClosingMinute;
    }

    public enum HatResult { Ignored, Pressed, Wrong, Solved }

    public HatResult PressHat(int button)
    {
        if (hatsSolved || hats.Contains(button)) return HatResult.Ignored;
        hats.Add(button);
        if (hats.Count < HatOrder.Length) return HatResult.Pressed;
        for (int i = 0; i < HatOrder.Length; i++)
            if (hats[i] != HatOrder[i]) { hats.Clear(); return HatResult.Wrong; }
        hatsSolved = true;
        return HatResult.Solved;
    }

    /// The backdrop stops at spring once the trunk is open; it has done its job.
    public bool TurnBackdrop()
    {
        if (!crankFitted || trunkOpen && season == Spring) return false;
        season = (season + 1) % 4;
        return true;
    }

    public bool TurnArrow(int i)
    {
        if (trunkOpen) return false;
        arrows[i] = (arrows[i] + 1) % 4;
        for (int k = 0; k < 4; k++) if (arrows[k] != Birds[k]) return false;
        return trunkOpen = true;
    }

    public bool SwapStools(int a, int b)
    {
        if (stoolsSolved || a == b) return false;
        (stools[a], stools[b]) = (stools[b], stools[a]);
        for (int k = 0; k < 3; k++) if (stools[k] != StoolOrder[k]) return false;
        return stoolsSolved = true;
    }

    public bool FlipSwitch(int i)
    {
        if (lightsSolved) return false;
        switches[i] = !switches[i];
        for (int k = 0; k < 5; k++) if (switches[k] != LampsOn[k]) return false;
        return lightsSolved = true;
    }

    public bool FitBulb(Item held) => darkOpen && held == Item.Bulb && Has(Item.Bulb) && (bulbFitted = true);

    public HatResult PressTray(int tray)
    {
        if (!bulbFitted || traysSolved || trays.Contains(tray)) return HatResult.Ignored;
        trays.Add(tray);
        if (trays.Count < TrayOrder.Length) return HatResult.Pressed;
        for (int i = 0; i < TrayOrder.Length; i++)
            if (trays[i] != TrayOrder[i]) { trays.Clear(); return HatResult.Wrong; }
        traysSolved = true;
        return HatResult.Solved;
    }

    public bool Develop(Item held) => traysSolved && held == Item.Film && Has(Item.Film) && (developed = true);

    public bool TurnSafe(int i)
    {
        if (!bulbFitted || safeOpen) return false;
        safe[i] = (safe[i] + 1) % 10;
        for (int k = 0; k < 4; k++) if (safe[k] != SafeCode[k]) return false;
        return safeOpen = true;
    }

    public bool PressTile(int i)
    {
        if (!bulbFitted || tilesSolved) return false;
        tiles[i] = !tiles[i];
        for (int k = 0; k < 9; k++) if (tiles[k] != TileLight(k)) return false;
        return tilesSolved = true;
    }

    public bool Join(Item a, Item b) => (a == Item.HalfA && b == Item.HalfB || a == Item.HalfB && b == Item.HalfA) && Has(a) && Has(b) && (joined = true);
    public bool FramePhoto(Item held) => held == Item.Grad && Has(Item.Grad) && (framed = true);
    public bool LastPicture() => framed && !finished && (finished = true);

    public bool Take(Item item)
    {
        switch (item)
        {
            case Item.Crank when drawerOpen && !crankTaken: return crankTaken = true;
            case Item.Photo when drawerOpen && !photoTaken: return photoTaken = true;
            case Item.Wind when boxOpen && !windTaken: return windTaken = true;
            case Item.Lens when clockSolved && !lensTaken: return lensTaken = true;
            case Item.Bulb when trunkOpen && !bulbTaken: return bulbTaken = true;
            case Item.Film when stoolsSolved && !filmTaken: return filmTaken = true;
            case Item.HalfA when safeOpen && !halfATaken: return halfATaken = true;
            case Item.Negative when safeOpen && !negativeTaken: return negativeTaken = true;
            case Item.HalfB when tilesSolved && !halfBTaken: return halfBTaken = true;
            default: return false;
        }
    }

    public bool FitLens(Item held) => held == Item.Lens && Has(Item.Lens) && (lensFitted = true);
    public bool OpenDoor(Item held) => held == Item.Key && Has(Item.Key) && (doorOpen = true);
    public bool FitCrank(Item held) => doorOpen && held == Item.Crank && Has(Item.Crank) && (crankFitted = true);
    /// The lamp and the film are needed in the darkroom, so nobody can go in without them.
    public bool OpenDark() => lightsSolved && bulbTaken && filmTaken && (darkOpen = true);

    public bool Has(Item item)
    {
        switch (item)
        {
            case Item.Crank: return crankTaken && !crankFitted;
            case Item.Wind: return windTaken && !wound;
            case Item.Photo: return photoTaken && !clockSolved;
            case Item.Lens: return lensTaken && !lensFitted;
            case Item.Key: return hatsSolved && !doorOpen;
            case Item.Bulb: return bulbTaken && !bulbFitted;
            case Item.Film: return filmTaken && !developed;
            case Item.HalfA: return halfATaken && !joined;
            case Item.HalfB: return halfBTaken && !joined;
            case Item.Negative: return negativeTaken && !tilesSolved;
            case Item.Grad: return joined && !framed;
            default: return false;
        }
    }

    /// The next thing to do; hints follow it.
    public Goal Next =>
        finished ? Goal.Done :
        darkOpen ? (!bulbFitted ? Goal.Bulb :
                    !traysSolved ? Goal.Trays :
                    !developed ? Goal.Develop :
                    !(halfATaken && negativeTaken) ? Goal.Safe :
                    !halfBTaken ? Goal.Tiles :
                    !framed ? Goal.Join : Goal.Last) :
        doorOpen ? (!trunkOpen && (!crankFitted || season != Spring) ? Goal.Backdrop :
                    !bulbTaken ? Goal.Trunk :
                    !filmTaken ? Goal.Stools :
                    !lightsSolved ? Goal.Lights : Goal.Dark) :
        hatsSolved ? Goal.Door :
        !drawerOpen ? Goal.Drawer :
        !wound ? Goal.Wind :
        !clockSolved ? Goal.Clock :
        !lensFitted ? Goal.Lens : Goal.Hats;
}
