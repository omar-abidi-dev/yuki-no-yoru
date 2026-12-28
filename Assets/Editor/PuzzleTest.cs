using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// Plays the rules in thousands of random orders and checks that nobody can ever get stuck.
public static class PuzzleTest
{
    [MenuItem("Sakura/Test all puzzles")]
    public static void Run()
    {
        var items = (Item[])Enum.GetValues(typeof(Item));
        for (int game = 0; game < 5000; game++)
        {
            var r = new System.Random(game);
            var s = new GameState();
            int moves = r.Next(0, 1800);
            for (int m = 0; m < moves; m++)
            {
                switch (r.Next(22))
                {
                    case 0: s.TurnDial(r.Next(3)); break;
                    case 1: if (r.Next(2) == 0) s.TurnClock(1, 0); else s.TurnClock(0, 5); break;
                    case 2: s.PressHat(r.Next(4)); break;
                    case 3: s.Take(items[r.Next(items.Length)]); break;
                    case 4: s.FitLens(items[r.Next(items.Length)]); break;
                    case 5: s.OpenDoor(items[r.Next(items.Length)]); break;
                    case 6: s.FitCrank(items[r.Next(items.Length)]); break;
                    case 7: if (s.doorOpen) s.TurnBackdrop(); break;
                    case 8: if (s.doorOpen) s.TurnArrow(r.Next(4)); break;
                    case 9: if (s.doorOpen) s.SwapStools(r.Next(3), r.Next(3)); break;
                    case 10: if (s.doorOpen) s.FlipSwitch(r.Next(5)); break;
                    case 11: case 12: s.OpenDark(); break;
                    case 13: s.FitBulb(items[r.Next(items.Length)]); break;
                    case 14: s.PressTray(r.Next(3)); break;
                    case 15: s.Develop(items[r.Next(items.Length)]); break;
                    case 16: s.TurnSafe(r.Next(4)); break;
                    case 17: s.PressTile(r.Next(9)); break;
                    case 18: s.Join(items[r.Next(items.Length)], items[r.Next(items.Length)]); break;
                    case 19: s.TurnChart(r.Next(3)); break;
                    case 20: s.WindClock(items[r.Next(items.Length)]); break;
                    default: if (r.Next(2) == 0) s.FramePhoto(items[r.Next(items.Length)]); else s.LastPicture(); break;
                }
                if (r.Next(40) == 0) s = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(s));     // leave the app and come back
                Check(!s.clockSolved || s.wound && s.windTaken && s.boxOpen, "clock before the winding key", game);
                Check(!s.lensTaken || s.clockSolved, "lens before clock", game);
                Check(!s.lensFitted || s.lensTaken, "lens fitted but never taken", game);
                Check(!s.doorOpen || s.hatsSolved, "door before key", game);
                Check(!s.crankFitted || s.crankTaken && s.doorOpen, "crank fitted too early", game);
                Check(!s.darkOpen || s.lightsSolved && s.bulbTaken && s.filmTaken, "darkroom too early", game);
                Check(s.stools.OrderBy(x => x).SequenceEqual(new[] { 0, 1, 2 }), "a stool is lost", game);
                Check(items.Count(s.Has) <= 5, "too many items for the bar", game);
                Check(!s.bulbFitted || s.darkOpen, "bulb fitted too early", game);
                Check(!s.developed || s.traysSolved && s.filmTaken, "film developed too early", game);
                Check(!s.joined || s.halfATaken && s.halfBTaken, "joined too early", game);
                Check(!s.finished || s.framed && s.joined, "ending too early", game);
            }
            // From wherever the player is now, the game must still be possible to finish.
            for (int i = 0; i < 3; i++) for (int k = 0; k < 10 && !s.drawerOpen && s.digits[i] != GameState.DrawerCode[i]; k++) s.TurnDial(i);
            for (int i = 0; i < 3; i++) for (int k = 0; k < 10 && !s.boxOpen && s.chart[i] != GameState.ChartCode[i]; k++) s.TurnChart(i);
            s.Take(Item.Wind); s.WindClock(Item.Wind);
            for (int k = 0; k < 12 && !s.clockSolved && s.minute != GameState.ClosingMinute; k++) s.TurnClock(0, 5);
            for (int k = 0; k < 12 && !s.clockSolved; k++) s.TurnClock(1, 0);
            s.Take(Item.Crank); s.Take(Item.Photo); s.Take(Item.Lens); s.FitLens(Item.Lens);
            while (s.hats.Count > 0 && !s.hatsSolved) s.PressHat(Enumerable.Range(0, 4).First(b => !s.hats.Contains(b)));
            foreach (var h in GameState.HatOrder) s.PressHat(h);
            s.OpenDoor(Item.Key);
            Check(s.darkOpen || s.Next >= Goal.Backdrop, "hint goes back to the reception", game);
            s.FitCrank(Item.Crank);
            for (int k = 0; k < 4 && s.season != GameState.Spring; k++) s.TurnBackdrop();
            Check(s.season == GameState.Spring, "spring cannot be reached", game);
            for (int i = 0; i < 4; i++) for (int k = 0; k < 4 && !s.trunkOpen && s.arrows[i] != GameState.Birds[i]; k++) s.TurnArrow(i);
            s.Take(Item.Bulb);
            for (int i = 0; i < 3 && !s.stoolsSolved; i++) s.SwapStools(i, Array.IndexOf(s.stools, GameState.StoolOrder[i]));
            s.Take(Item.Film);
            for (int i = 0; i < 5; i++) if (!s.lightsSolved && s.switches[i] != GameState.LampsOn[i]) s.FlipSwitch(i);
            s.OpenDark();
            Check(s.trunkOpen && s.stoolsSolved && s.lightsSolved && s.darkOpen, "stuck in the studio: " + JsonUtility.ToJson(s), game);
            Check(s.finished || s.Next >= Goal.Bulb, "hint goes back to the studio", game);
            s.FitBulb(Item.Bulb);
            while (s.trays.Count > 0 && !s.traysSolved) s.PressTray(Enumerable.Range(0, 3).First(b => !s.trays.Contains(b)));
            foreach (var x in GameState.TrayOrder) s.PressTray(x);
            s.Develop(Item.Film);
            for (int i = 0; i < 4; i++) for (int k = 0; k < 10 && !s.safeOpen && s.safe[i] != GameState.SafeCode[i]; k++) s.TurnSafe(i);
            s.Take(Item.HalfA); s.Take(Item.Negative);
            for (int i = 0; i < 9; i++) if (!s.tilesSolved && s.tiles[i] != GameState.TileLight(i)) s.PressTile(i);
            s.Take(Item.HalfB); s.Join(Item.HalfB, Item.HalfA); s.FramePhoto(Item.Grad); s.LastPicture();
            Check(s.finished && s.safeOpen && s.tilesSolved && s.framed && !items.Any(s.Has), "stuck in the darkroom: " + JsonUtility.ToJson(s), game);
            Check(s.drawerOpen && s.crankTaken && s.photoTaken && s.lensFitted && s.doorOpen && s.Next == Goal.Done, "stuck: " + JsonUtility.ToJson(s), game);
        }
        var old = JsonUtility.FromJson<GameState>("{\"doorOpen\":true,\"hintLevel\":[1,2,3,0,1]}").Repaired();
        Check(old.doorOpen && old.hintLevel.Length == (int)Goal.Done && old.stools.Length == 3 && old.Next == Goal.Backdrop, "old save", 0);
        old = JsonUtility.FromJson<GameState>("{\"doorOpen\":true,\"inStudio\":true,\"darkOpen\":true,\"bulbTaken\":true,\"filmTaken\":true,\"hintLevel\":[1,2,3,0,1,0,0,0,0,0]}").Repaired();
        Check(old.Next == Goal.Bulb && old.Has(Item.Bulb) && old.tiles.Length == 9 && old.hintLevel.Length == (int)Goal.Done, "old studio save", 0);
        old = JsonUtility.FromJson<GameState>("{\"drawerOpen\":true,\"clockSolved\":true,\"lensTaken\":true,\"hintLevel\":[3,2,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0]}").Repaired();
        Check(old.wound && !old.Has(Item.Wind) && old.Next == Goal.Lens && old.hintLevel[(int)Goal.Clock] == 2, "save from before the winding key", 0);
        Check(Texts.Hints.Length == (int)Goal.Done && Texts.Hints.All(h => h.Length == 3), "hints missing", 0);
        Debug.Log("PUZZLES OK: 5000 random games, nobody stuck");
    }

    static void Check(bool ok, string what, int game) { if (!ok) throw new Exception("Game " + game + ": " + what); }
}
