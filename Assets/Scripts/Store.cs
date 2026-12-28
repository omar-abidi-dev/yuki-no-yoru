using System;
using UnityEngine;
using UnityEngine.UI;

/// The snowy convenience store: one room to look around in, played like the photo studio.
public partial class Game
{
    const string StoreKey = "store1";
    public StoreState Shop { get; private set; }
    public StoreItem Hand { get; private set; }
    bool InStore => View.StartsWith("cs_");
    static readonly Color Glow = new Color(.62f, 1f, .78f);

    static StoreState LoadShop()
    {
        var json = PlayerPrefs.GetString(StoreKey, "");
        try { return ((json == "" ? null : JsonUtility.FromJson<StoreState>(json)) ?? new StoreState()).Repaired(); }
        catch (ArgumentException) { return new StoreState(); }
    }
    void SaveShop() { PlayerPrefs.SetString(StoreKey, JsonUtility.ToJson(Shop)); PlayerPrefs.Save(); }
    void RestartShop() { Shop = new StoreState { started = true }; Hand = StoreItem.None; SaveShop(); Go("cs_main", false); }
    void LeaveStore() { if (InStore || InTale) Go(Home, false); }

    void ShowStoreTitle()
    {
        if (Shop == null) Shop = LoadShop();
        Held = Item.None; Hand = StoreItem.None; Go("cs_main", false);
        Backdrop("home", new Color(.05f, .03f, .02f, .45f));
        Ui.Label(Ui.Node("Sub", overlay).Fill(0, .91f, 1, .94f), Texts.SubTitle, 54, Ui.Cream);
        Ui.Label(Ui.Node("Title1", overlay).Fill(0, .845f, 1, .905f), Texts.AppTitle1, 140, Ui.Cream);
        Ui.Label(Ui.Node("Title2", overlay).Fill(0, .765f, 1, .845f), Texts.AppTitle2, 180, Ui.Cream);
        void B(string name, string s, float y, Action a) => Ui.Button(name, overlay, s, 58, () => { sfx.Tap(); Ui.Clear(overlay); a(); }).GetComponent<RectTransform>().At(.5f, y, 620, 160);
        bool going = Shop.started && !Shop.finished;
        if (going) B("Continue", Texts.Continue, .36f, () => { });
        B("Start", Texts.Start, going ? .28f : .33f, () => { RestartShop(); Card(Texts.StoreIntro, Texts.Next, () => Say(Texts.WalkTip)); });
        Ui.Button("Home", overlay, Texts.ToHome, 48, () => { sfx.Tap(); ShowHome(); }).GetComponent<RectTransform>().At(.5f, .12f, 420, 130);
    }

    // ---------------------------------------------------------------- screen
    void StoreRefresh()
    {
        Layer("cs_boxin_none", Shop.cardTaken);
        Layer("cs_main_monitor", Shop.monitorOn); Layer("cs_main_door", Shop.doorOpen); Layer("cs_monitor_on", Shop.monitorOn);
        Layer("cs_atm_coin", Shop.atmSolved && !Shop.coinTaken); Layer("cs_gacha_capsule", Shop.turned && !Shop.fkeyTaken); Layer("cs_inside_noice", Shop.iceTaken); Layer("cs_oden_key", Shop.iceUsed && !Shop.keyTaken);
        if (View == "cs_atm")
            for (int i = 0; i < 4; i++)
            {
                string s = Shop.atmSolved ? StoreState.Code : Shop.typed; if (i >= s.Length) break;
                var a = Find("num" + i); var t = Ui.Label(Ui.Node("digit", layers).Fill(a.x0, a.y0, a.x1, a.y1), s[i].ToString(), 92, Glow); t.verticalOverflow = VerticalWrapMode.Overflow; t.horizontalOverflow = HorizontalWrapMode.Overflow;
            }
        if (View == "cs_lock")
            for (int i = 0; i < 4; i++)
            {
                if (!Shop.doorOpen && i >= Shop.signs.Count) break;
                var a = Find("led" + i); var p = Ui.Panel("led", layers, new Color(.35f, 1f, .45f), Ui.Disc); p.raycastTarget = false; p.rectTransform.At((a.x0 + a.x1) / 2, (a.y0 + a.y1) / 2, 58, 58);
            }
        foreach (var name in Spots[View]) Spot(name);
        if (View == "cs_lock" && !Shop.doorOpen || View == "cs_box" && !Shop.boxOpen)
            foreach (var k in View == "cs_box" ? Shop.mags : Shop.signs)
            {
                var a = Find((View == "cs_box" ? "m" : "sg") + k); var p = Ui.Panel("pressed", layers, new Color(.35f, 1f, .45f, .28f), Ui.Disc); p.raycastTarget = false; float d = (a.x1 - a.x0) * 1290 * .92f; p.rectTransform.At((a.x0 + a.x1) / 2, (a.y0 + a.y1) / 2, d, d);
            }
        if (View == "cs_letter") Ui.Button("Read", controls, Texts.Next, 50, StoreEnding).GetComponent<RectTransform>().At(.82f, .160f, 330, 120);
        if (!WallArrows(StoreWalls)) BackArrow(() => Go(View == "cs_mags" ? "cs_left" : View == "cs_box" || View == "cs_boxin" ? "cs_right" : "cs_main", false));
        Ui.Button("Menu", controls, Texts.Menu, 42, ShowMenu).GetComponent<RectTransform>().At(.15f, .915f, 270, 105);
        Ui.Button("Hint", controls, Texts.Hint, 42, ShowStoreHint).GetComponent<RectTransform>().At(.85f, .915f, 270, 105);
        StoreItems();
    }

    void StoreItems()
    {
        Ui.Clear(bar);
        Ui.Panel("Back", bar, new Color(.075f, .045f, .035f, .72f), Ui.Round).rectTransform.Fill();
        for (int k = 0; k < 5; k++) Ui.Panel("Slot", bar, new Color(1, .9f, .7f, .07f), Ui.Round).rectTransform.Fill(.012f + k * .1976f, .07f, .1976f + k * .1976f, .93f);
        int slot = 0;
        foreach (var item in new[] { StoreItem.Card, StoreItem.Coin, StoreItem.FKey, StoreItem.Ice, StoreItem.Key })
        {
            if (!Shop.Has(item)) continue;
            var it = item;
            var b = Ui.Panel("Item" + item, bar, Hand == item ? new Color(.86f, .62f, .28f, .75f) : new Color(1, 1, 1, .02f), Ui.Round); b.rectTransform.Fill(.012f + slot * .1976f, .07f, .1976f + slot * .1976f, .93f);
            b.gameObject.AddComponent<Button>().onClick.AddListener(() =>
            {
                sfx.Tap();
                if (Hand == it) { ShowStoreItem(it); return; }
                Hand = it; StoreItems(); Say(Texts.Name(it) + "\n" + Texts.About(it));
            });
            StoreIcon(it, b.transform); slot++;
        }
    }

    void StoreIcon(StoreItem item, Transform parent)
    {
        var icon = Raw("Icon", parent); icon.texture = Tex("item_s" + item.ToString().ToLower());
        var f = icon.gameObject.AddComponent<AspectRatioFitter>(); f.aspectMode = AspectRatioFitter.AspectMode.FitInParent; f.aspectRatio = 1;
    }

    void ShowStoreItem(StoreItem item)
    {
        var w = Window(.27f, .77f);
        Ui.Label(Ui.Node("Name", w).Fill(0, .88f, 1, .98f), Texts.Name(item), 60, Ui.Cream);
        StoreIcon(item, Ui.Node("Frame", w).Fill(.06f, .27f, .94f, .88f));
        Ui.Label(Ui.Node("About", w).Fill(.05f, .15f, .95f, .27f), Texts.About(item), 50, Ui.Cream);
        Ui.Button("Close", w, Texts.Close, 48, () => { Hand = StoreItem.None; CloseWindow(); StoreItems(); }).GetComponent<RectTransform>().At(.5f, .075f, 380, 120);
    }

    void ShowStoreHint()
    {
        if (Shop.Next == StoreGoal.Done) { sfx.Tap(); return; }
        sfx.Tap(); int g = (int)Shop.Next, level = Mathf.Max(1, Shop.hintLevel[g]); Shop.hintLevel[g] = level; SaveShop();
        HintWindow(Texts.StoreHints[g], level, () => { Shop.hintLevel[g]++; ShowStoreHint(); });
    }

    // ---------------------------------------------------------------- taps
    void StoreTap(string spot)
    {
        if (Hand != StoreItem.None && StoreUse(spot)) return;
        char last = spot[spot.Length - 1]; int n = last - '0';
        switch (View)
        {
            case "cs_left": if (spot == "mags") { sfx.Tap(); Go("cs_mags", false); Say(Texts.StoreLook["mags"]); return; } break;
            case "cs_right": if (spot == "box") { sfx.Tap(); Go(Shop.boxOpen ? "cs_boxin" : "cs_box", false); return; } break;
            case "cs_box": if (spot != "box") { Season(n); return; } break;
            case "cs_boxin": if (Shop.TakeCard()) Got(StoreItem.Card); else { sfx.Tap(); Say(Texts.BoxEmpty); } return;
            case "cs_atm": if (!Shop.cardUsed) { sfx.Tap(); Say(Texts.NoCard); } else if (spot == "tray") Tray(); else Key(last); return;
            case "cs_gacha": Capsule(spot); return;
            case "cs_lock": Sign(n); return;
            case "cs_fridge": sfx.Tap(); Say("棚 " + n + "　" + Texts.Shelf[n]); return;
            case "cs_inside": if (Shop.TakeIce()) Got(StoreItem.Ice); else { sfx.Tap(); Say(Texts.FreezerEmpty); } return;
            case "cs_freezer": sfx.Tap(); Say(Texts.FreezerLocked); return;
            case "cs_monitor": sfx.Tap(); Say(Shop.monitorOn ? Texts.MonitorTip : Texts.MonitorOff); return;
            case "cs_oden":
                if (spot == "pot") { if (Shop.TakeKey()) Got(StoreItem.Key); else { sfx.Tap(); Say(Shop.iceUsed ? Texts.PotEmpty : Texts.PotWarm); } return; }
                break;
            case "cs_main":
                sfx.Tap();
                switch (spot)
                {
                    case "register": Go("cs_receipt", false); return;
                    case "freezer": Go(Shop.freezerOpen ? "cs_inside" : "cs_freezer", false); return;
                    case "door": if (Shop.doorOpen) Go("cs_letter", false); else { Go("cs_lock", false); Say(Texts.DoorShut); } return;
                    case "monitor": Go("cs_monitor", false); Say(Shop.monitorOn ? Texts.MonitorTip : Texts.MonitorOff); return;
                    case "fridge": case "atm": case "gacha": case "oden": Go("cs_" + spot, false); return;
                    case "board": Go("cs_board", false); Say(Texts.StoreLook["board"]); return;
                }
                break;
        }
        sfx.Tap(); if (Texts.StoreLook.TryGetValue(spot, out var s)) Say(s);

        void Tray() { if (Shop.TakeCoin()) Got(StoreItem.Coin); else { sfx.Tap(); Say(Texts.AtmEmpty); } }
    }

    void Got(StoreItem item) { sfx.Get(); SaveShop(); Refresh(); Say(Texts.Name(item) + "を手に入れた。"); }

    /// True when the tap was about the item in hand.
    bool StoreUse(string spot)
    {
        bool cash = View == "cs_atm" && !Shop.cardUsed, machine = View == "cs_gacha" && (spot == "slot" || spot == "handle" || spot == "gacha"), box = View == "cs_freezer", pot = View == "cs_oden" && spot == "pot", screen = View == "cs_monitor" && !Shop.monitorOn;
        if (!cash && !machine && !box && !pot && !screen || machine && Shop.coinUsed || pot && Shop.iceUsed) return false;
        if (cash && Shop.InsertCard(Hand)) return Used(View, Texts.CardIn);
        if (machine && Shop.InsertCoin(Hand)) return Used(View, Texts.CoinIn);
        if (box && Shop.OpenFreezer(Hand)) return Used("cs_inside", Texts.FreezerOpens);
        if (pot && Shop.MeltIce(Hand)) return Used(View, Texts.Melted);
        if (screen && Shop.StartMonitor(Hand)) return Used(View, Texts.MonitorOns);
        sfx.Wrong(); Say(Texts.WrongItem); return true;

        bool Used(string view, string text) { Hand = StoreItem.None; SaveShop(); sfx.Open(); Go(view, false); Say(text); return true; }
    }

    void Key(char c)
    {
        if (Shop.atmSolved) { sfx.Tap(); Say(Texts.AtmDone); return; }
        sfx.Tick();
        if (c == 'c') { Shop.ClearKeys(); SaveShop(); Refresh(); return; }
        var r = Shop.PressKey(c - '0'); SaveShop(); Refresh();
        if (r == StoreState.Result.Wrong) { sfx.Wrong(); Say(Texts.AtmWrong); }
        if (r == StoreState.Result.Solved) { sfx.Open(); Say(Texts.AtmOpens); }
    }

    void Capsule(string spot)
    {
        if (spot == "outlet") { if (Shop.TakeCapsule()) Got(StoreItem.FKey); else { sfx.Tap(); Say(Texts.OutletEmpty); } return; }
        if (spot == "gacha") { sfx.Tap(); Say(Texts.StoreLook["gacha"]); return; }
        if (!Shop.coinUsed) { sfx.Tap(); Say(Texts.NoCoin); return; }
        if (spot == "slot" && !Shop.turned) { sfx.Tap(); Say(Texts.TurnFirst); return; }
        if (!Shop.TurnHandle()) { sfx.Tap(); Say(Texts.Again1); return; }
        sfx.Open(); SaveShop(); Refresh(); Say(Texts.Turned);
    }

    void Season(int i)
    {
        if (Shop.boxOpen) { sfx.Tap(); return; }
        var r = Shop.PressSeason(i); if (r == StoreState.Result.Ignored) return;
        sfx.Tick(); SaveShop(); Refresh();
        if (r == StoreState.Result.Wrong) { sfx.Wrong(); Say(Texts.SeasonWrong); }
        if (r == StoreState.Result.Solved) StartCoroutine(After(.6f, () => { sfx.Open(); Go("cs_boxin", false); Say(Texts.SeasonOpen); }));
    }

    void Sign(int i)
    {
        if (Shop.doorOpen) { sfx.Tap(); return; }
        var r = Shop.PressSign(i); if (r == StoreState.Result.Ignored) return;
        sfx.Tick(); SaveShop(); Refresh();
        if (r == StoreState.Result.Wrong) { sfx.Wrong(); Say(Texts.SignsWrong); }
        if (r == StoreState.Result.Solved) StartCoroutine(After(.6f, () => { sfx.Open(); Go("cs_main", false); Say(Texts.SignsOpen); }));
    }

    // ---------------------------------------------------------------- the ending
    void StoreEnding()
    {
        if (!Shop.Finish()) return;
        SaveShop(); sfx.Bell();
        Page("cs_letter", Texts.StoreEnd1, Texts.Next, () => Page("cs_letter", Texts.StoreEnd2, Texts.Next, () => { sfx.Open(); Page("home", Texts.StoreEnd3, Texts.ToHome, () => Ads.Break(ShowHome)); }));
    }

    void Page(string picture, string text, string button, Action then)
    {
        Backdrop(picture, new Color(.05f, .03f, .02f, .93f));
        Ui.Label(Ui.Node("Text", overlay).Fill(.05f, .35f, .95f, .75f), text, 60, Ui.Cream);
        NextButton(button, then);
    }
}
