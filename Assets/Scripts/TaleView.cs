using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// Shows a story from the list Tales.All: the room, its close-ups, items, hints and ending.
public partial class Game
{
    public Tale Story { get; private set; }
    public TaleState Told { get; private set; }
    public string Hold { get; private set; } = "";
    bool InTale => Story != null && View.StartsWith(Story.id + "_");
    string Near => View.Substring(Story.id.Length + 1);

    static TaleState LoadTale(Tale t)
    {
        try { return JsonUtility.FromJson<TaleState>(PlayerPrefs.GetString("tale_" + (t.save ?? t.id), "")) ?? new TaleState(); }
        catch (ArgumentException) { return new TaleState(); }
    }
    void SaveTale() { PlayerPrefs.SetString("tale_" + (Story.save ?? Story.id), JsonUtility.ToJson(Told)); PlayerPrefs.Save(); }
    void RestartTale() { Told = new TaleState { started = true, finished = Told.finished }; Hold = ""; SaveTale(); Go(Story.id + "_main", false); }

    void ShowTaleTitle(Tale t)
    {
        Story = t; Told = LoadTale(t); Hold = ""; Held = Item.None; Hand = StoreItem.None; Go(t.id + "_main", false);
        Backdrop(t.id + "_main", new Color(.05f, .03f, .02f, .55f));
        Ui.Label(Ui.Node("Sub", overlay).Fill(0, .80f, 1, .83f), Texts.SubTitle, 54, Ui.Cream);
        Ui.Label(Ui.Node("Title", overlay).Fill(.02f, .60f, .98f, .79f), t.title, 128, Ui.Cream);
        void B(string name, string s, float y, Action a) => Ui.Button(name, overlay, s, 58, () => { sfx.Tap(); Ui.Clear(overlay); a(); }).GetComponent<RectTransform>().At(.5f, y, 620, 160);
        bool going = Told.started && !t.Finished(Told);
        if (going) B("Continue", Texts.Continue, .36f, () => { });
        B("Start", Texts.Start, going ? .28f : .33f, () => { RestartTale(); Card(t.intro, Texts.Next, () => { if (t.walls.Length > 1) Say(Texts.WalkTip); }); });
        Ui.Button("Home", overlay, Texts.ToHome, 48, () => { sfx.Tap(); ShowHome(); }).GetComponent<RectTransform>().At(.5f, .12f, 420, 130);
    }

    void TaleRefresh()
    {
        foreach (var l in Story.layers) Layer(Story.id + "_" + l.name, Told.When(l.when));
        if (Story.week != null) WeekArt();
        foreach (var l in Story.locks)
        {
            if (l.view != Near) continue;
            bool open = Told.Is(l.set); var typed = Told.Typed(l.name);
            if (l.dials)
                for (int i = 0; i < l.spots.Length; i++)
                {
                    var a = Find(l.spots[i]); var face = l.faces[open ? l.answer[i] : l.Dial(Told, i)]; float w = (a.x1 - a.x0) * 1290, h = (a.y1 - a.y0) * 2796;
                    var t = Ui.Label(Ui.Node("face", layers).Fill(a.x0, a.y0, a.x1, a.y1), face, (int)(Mathf.Min(w, h) * .78f), new Color(.08f, .055f, .045f, .95f)); t.verticalOverflow = VerticalWrapMode.Overflow; t.horizontalOverflow = HorizontalWrapMode.Overflow;
                }
            else
                for (int i = 0; i < l.answer.Length; i++)
                {
                    var a = Find(l.name + "_led" + i); if (a == null || !open && i >= typed.Length) break;
                    float s = Mathf.Max(34, (a.x1 - a.x0) * 1290); Shine(layers, (a.x0 + a.x1) / 2, (a.y0 + a.y1) / 2, s * 3.2f, new Color(1f, .74f, .30f, .7f)); var p = Ui.Panel("led", layers, new Color(1f, .88f, .55f), Ui.Disc); p.raycastTarget = false; p.rectTransform.At((a.x0 + a.x1) / 2, (a.y0 + a.y1) / 2, s, s);
                }
        }
        foreach (var name in Story.views[Near]) Spot(name);
        if (Near == Story.endView) Ui.Button("Read", controls, Texts.Next, 50, TaleEnding).GetComponent<RectTransform>().At(.82f, .160f, 330, 120);
        int wall = Array.IndexOf(Story.walls, Near), walls = Story.walls.Length;
        if (wall < 0) { var home = Story.id + "_" + Story.Wall(Near); BackArrow(() => Go(home, false)); }
        else if (walls > 1)
        {
            void To(string name, int kind, int step, int dir) => FloorArrow(name, kind, () => Turn(Story.id + "_" + Story.walls[(wall + step) % walls], dir));
            To(Tale.TurnLeft, 0, walls - 1, -1); To(Tale.TurnRight, 2, 1, 1); if (walls == 4) To("TurnBack", 1, 2, 1);
        }
        Ui.Button("Menu", controls, Texts.Menu, 42, ShowMenu).GetComponent<RectTransform>().At(.15f, .915f, 270, 105);
        Ui.Button("Hint", controls, Texts.Hint, 42, ShowTaleHint).GetComponent<RectTransform>().At(.85f, .915f, 270, 105);
        TaleItems();
    }

    void TaleItems()
    {
        Ui.Clear(bar); Ui.Panel("Back", bar, new Color(.075f, .045f, .035f, .72f), Ui.Round).rectTransform.Fill();
        for (int k = 0; k < 5; k++) Ui.Panel("Slot", bar, new Color(1, .9f, .7f, .07f), Ui.Round).rectTransform.Fill(.012f + k * .1976f, .07f, .1976f + k * .1976f, .93f);
        int slot = 0;
        foreach (var item in Story.items)
        {
            if (!Told.Has(item.id)) continue;
            var it = item; var b = Ui.Panel("Item_" + item.id, bar, Hold == item.id ? new Color(.86f, .62f, .28f, .75f) : new Color(1, 1, 1, .02f), Ui.Round); b.rectTransform.Fill(.012f + slot * .1976f, .07f, .1976f + slot * .1976f, .93f); slot++;
            b.gameObject.AddComponent<Button>().onClick.AddListener(() => { sfx.Tap(); if (Hold == it.id) { ShowTaleItem(it); return; } Hold = it.id; TaleItems(); Say(it.name + "\n" + it.about); });
            TaleIcon(it, b.transform);
        }
    }

    void TaleIcon(TaleItem item, Transform parent)
    {
        var icon = Raw("Icon", parent); icon.texture = Tex("item_" + Story.id + "_" + item.id); var f = icon.gameObject.AddComponent<AspectRatioFitter>(); f.aspectMode = AspectRatioFitter.AspectMode.FitInParent; f.aspectRatio = 1;
    }

    void ShowTaleItem(TaleItem item)
    {
        var w = Window(.27f, .77f); Ui.Label(Ui.Node("Name", w).Fill(0, .88f, 1, .98f), item.name, 60, Ui.Cream); TaleIcon(item, Ui.Node("Frame", w).Fill(.06f, .27f, .94f, .88f)); Ui.Label(Ui.Node("About", w).Fill(.05f, .15f, .95f, .27f), item.about, 50, Ui.Cream);
        Ui.Button("Close", w, Texts.Close, 48, () => { Hold = ""; CloseWindow(); TaleItems(); }).GetComponent<RectTransform>().At(.5f, .075f, 380, 120);
    }

    void ShowTaleHint()
    {
        sfx.Tap(); var g = Story.Next(Told); if (g == null) return;
        int n = Story.goals.IndexOf(g); while (Told.hints.Count <= n) Told.hints.Add(1); SaveTale();
        HintWindow(g.hints, Told.hints[n], () => { Told.hints[n] = Mathf.Min(3, Told.hints[n] + 1); ShowTaleHint(); });
    }

    void TaleTap(string spot)
    {
        var r = Story.Tap(Told, Near, spot, Hold); if (!r.did) { sfx.Tap(); return; }
        if (r.wrong) { sfx.Wrong(); SaveTale(); Refresh(); Say(r.say ?? Texts.WrongItem); return; }
        if (r.opened) { sfx.Open(); Hold = ""; } else if (r.got) sfx.Get(); else if (r.ticked) sfx.Tick(); else sfx.Tap();
        SaveTale();
        void Then() { if (r.go != null) Go(Story.id + "_" + r.go, false); else Refresh(); if (r.say != null) Say(r.say); }
        if (r.opened && r.go != null && Story.locks.Any(l => l.view == Near)) { Refresh(); var at = View; StartCoroutine(After(.7f, () => { if (InTale && View == at) Then(); })); }
        else Then();
    }

    void TaleEnding()
    {
        Told.Set("end"); Told.finished = true; SaveTale(); if (Story.week != null) { Weekly.Finish(Story.week.number); Town.PlayedToday(); } sfx.Bell(); Turn(0);
        void Turn(int i) => Page(Story.id + "_" + Story.endView, Story.ends[i], i == Story.ends.Length - 1 ? Texts.ToHome : Texts.Next, () => { if (i == Story.ends.Length - 1) Ads.Break(ShowHome); else Turn(i + 1); });
    }
}
