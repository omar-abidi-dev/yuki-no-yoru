using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable] public class Area { public string name, view; public float x0, y0, x1, y1; }
[Serializable] public class ViewData { public string name; public List<Area> spots; }
[Serializable] public class RoomData { public List<ViewData> views; public List<Area> layers; }

/// All three rooms: shows the pictures, takes the taps, and asks GameState what happens.
public partial class Game : MonoBehaviour
{
    const string SaveKey = "save1";
    const float Fade = .18f;

    /// Which tap areas each picture uses. Later names lie on top of earlier ones.
    static readonly Dictionary<string, string[]> Spots = new Dictionary<string, string[]>
    {
        { "main", new[] { "door", "notice", "prices", "hooks", "camera", "vase", "calendar", "phone", "stand", "flower0", "flower1", "flower2", "clock", "lock", "panel" } },
        { "rc_left", new[] { "window", "bench", "bear", "chart" } }, { "rc_right", new[] { "sofa", "photos", "mirror", "album", "box" } }, { "rc_back", new[] { "entrance", "coat", "branch", "name" } }, { "rc_chart", new[] { "chart" } }, { "rc_box", new[] { "box", "k0", "k1", "k2" } }, { "rc_boxin", new[] { "wind" } },
        { "cs_left", new[] { "shelf", "plant", "mags" } }, { "cs_right", new[] { "goods", "coffee", "cups", "box" } }, { "cs_back", new[] { "doors", "basket", "umb", "oden_p", "snow_p" } }, { "cs_mags", new[] { "mags" } }, { "cs_box", new[] { "box", "m0", "m1", "m2", "m3" } }, { "cs_boxin", new[] { "card" } },
        { "lock", new[] { "calendar", "stand", "phone", "book", "dial0", "dial1", "dial2" } },
        { "drawer", new[] { "book", "crank", "photo" } },
        { "clock", new[] { "face", "box" } },
        { "camera", new[] { "camera", "ring" } },
        { "hooks", new[] { "prices", "hooks" } },
        { "panel", new[] { "btn0", "btn1", "btn2", "btn3" } },
        { "flower0", new string[0] }, { "flower1", new string[0] }, { "flower2", new string[0] },
        { "st_main", new[] { "canvas", "dark", "column", "portrait", "lights", "stools", "trunk", "switch" } },
        { "st_backdrop", new[] { "canvas", "crankpost" } },
        { "st_trunk", new[] { "arrow0", "arrow1", "arrow2", "arrow3" } },
        { "st_box", new[] { "bulb" } },
        { "st_stools", new[] { "stool0", "stool1", "stool2", "tray" } },
        { "st_switch", new[] { "sw0", "sw1", "sw2", "sw3", "sw4" } },
        { "dk_main", new[] { "enlarger", "marks", "trays", "line", "safe", "tiles", "lamp" } },
        { "dk_trays", new[] { "tray0", "tray1", "tray2" } },
        { "dk_line", new[] { "photo0", "photo1", "photo2", "photo3" } },
        { "dk_safe", new[] { "num0", "num1", "num2", "num3" } },
        { "dk_inside", new[] { "half", "neg" } },
        { "dk_tiles", new[] { "tile0", "tile1", "tile2", "tile3", "tile4", "tile5", "tile6", "tile7", "tile8" } },
        { "dk_cabinet", new[] { "halfb" } },
        { "cs_main", new[] { "window", "snack", "clock", "door", "board", "fridge", "monitor", "atm", "freezer", "oden", "register", "cat", "gacha" } },
        { "cs_receipt", new[] { "receipt" } }, { "cs_fridge", new[] { "spot1", "spot2", "spot3", "spot4", "spot5", "spot6", "spot7", "spot8", "spot9" } },
        { "cs_atm", new[] { "k0", "k1", "k2", "k3", "k4", "k5", "k6", "k7", "k8", "k9", "kc", "tray" } }, { "cs_gacha", new[] { "gacha", "slot", "handle", "outlet" } },
        { "cs_freezer", new[] { "freezer", "zlock" } }, { "cs_inside", new[] { "ice" } }, { "cs_oden", new[] { "oden", "pot" } }, { "cs_monitor", new[] { "monitor", "mkey" } },
        { "cs_board", new[] { "board" } }, { "cs_lock", new[] { "sg0", "sg1", "sg2", "sg3" } }, { "cs_letter", new string[0] },
        { "st_portrait", new string[0] }, { "st_lights", new string[0] },
    };

    public GameState State { get; private set; }
    public string View { get; private set; } = "main";
    public bool Past { get; private set; }
    public Item Held { get; private set; }

    RoomData data;
    Sfx sfx;
    RawImage picture, ghost;
    RectTransform stage, layers, taps, bar, controls, overlay, petals;
    Text message;
    CanvasGroup messageGroup;
    float messageUntil;
    bool restartArmed;
    int stoolPicked = -1;
    readonly bool[] turned = new bool[4];       // photos on the line that show their back
    string Home => State.inDark ? "dk_main" : State.inStudio ? "st_main" : "main";
    static string Room(string view) => view.Length > 3 && view[2] == '_' ? view.Substring(0, 3) : "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() => new GameObject("Game").AddComponent<Game>();

    void Awake()
    {
        Application.targetFrameRate = 60;
        data = JsonUtility.FromJson<RoomData>(Resources.Load<TextAsset>("Rooms/reception_data").text);
        var rooms = new System.Collections.Generic.List<string> { "studio", "darkroom", "store", "days", "tale_cs", "tale_rc", "tale_wk" };
        foreach (var t in Tales.All) rooms.Add("tale_" + t.id);
        foreach (var name in rooms)
        {
            var room = JsonUtility.FromJson<RoomData>(Resources.Load<TextAsset>("Rooms/" + name + "_data").text);
            data.views.AddRange(room.views); data.layers.AddRange(room.layers);
        }
        foreach (var l in FindObjectsByType<AudioListener>(FindObjectsSortMode.None)) l.enabled = false;
        sfx = gameObject.AddComponent<Sfx>();
        State = Load().Repaired();
        View = Home;
        BuildScreen();
        Refresh();
        ShowHome();
    }

    // ---------------------------------------------------------------- saving
    static GameState Load()
    {
        var json = PlayerPrefs.GetString(SaveKey, "");
        if (json == "") return new GameState();
        try { return JsonUtility.FromJson<GameState>(json) ?? new GameState(); }
        catch (ArgumentException) { return new GameState(); }
    }

    void Save() { PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(State)); PlayerPrefs.Save(); }

    public void Restart()
    {
        State = new GameState { started = true };
        Held = Item.None; Past = false; View = "main"; Array.Clear(turned, 0, 4);
        Save(); Refresh();
    }

    // ---------------------------------------------------------------- screen
    void BuildScreen()
    {
        var cam = Camera.main;
        if (cam == null) { cam = new GameObject("Camera").AddComponent<Camera>(); cam.tag = "MainCamera"; }
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.045f, .028f, .022f); cam.cullingMask = 0;

        var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var s = canvas.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1290, 2796); s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        if (UnityEngine.EventSystems.EventSystem.current == null)
            new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));

        // The stage has the shape of the picture. It is always shown whole, on every device.
        stage = Ui.Node("Stage", canvas.transform, typeof(AspectRatioFitter), typeof(RectMask2D));
        var fit = stage.GetComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent; fit.aspectRatio = 1290f / 2796f;

        picture = Raw("Picture", stage);
        layers = Ui.Node("Layers", stage).Fill();
        ghost = Raw("Ghost", stage); ghost.color = Color.clear;
        petals = Ui.Node("Petals", stage).Fill(); petals.gameObject.AddComponent<Petals>();
        taps = Ui.Node("Taps", stage).Fill();
        controls = Ui.Node("Controls", stage).Fill();
        bar = Ui.Node("Items", stage).Fill(.03f, .035f, .97f, .115f);

        var m = Ui.Panel("Message", stage, Ui.Dark, Ui.Round); m.raycastTarget = false;
        m.rectTransform.Fill(.05f, .188f, .95f, .258f);
        message = Ui.Label(m.transform, "", 50, Ui.Cream);
        messageGroup = m.gameObject.AddComponent<CanvasGroup>(); messageGroup.alpha = 0; messageGroup.blocksRaycasts = false;
        overlay = Ui.Node("Overlay", stage).Fill();
    }

    static RawImage Raw(string name, Transform parent)
    {
        var r = Ui.Node(name, parent, typeof(RawImage)).Fill().GetComponent<RawImage>();
        r.raycastTarget = false;
        return r;
    }

    static Texture2D Tex(string name)
    {
        var t = Resources.Load<Texture2D>("Rooms/" + name);
        if (t == null) Debug.LogError("Missing picture: " + name);
        return t;
    }

    void Update()
    {
        if (!Sliding() && ghost.color.a > 0) ghost.color = new Color(1, 1, 1, Mathf.MoveTowards(ghost.color.a, 0, Time.deltaTime / (Past ? .5f : Fade)));
        messageGroup.alpha = Mathf.MoveTowards(messageGroup.alpha, Time.time < messageUntil ? 1 : 0, Time.deltaTime * 6);
    }

    void Say(string s) { message.text = s; ((RectTransform)message.transform.parent).Fill(.05f, .188f, .95f, .188f + Mathf.Max(.070f, .035f * s.Split('\n').Length)); messageUntil = Time.time + 1.6f + s.Length * .07f; messageGroup.alpha = 1; }

    void Go(string view, bool past)
    {
        if (Room(view) != Room(View)) Resources.UnloadUnusedAssets();
        stoolPicked = -1;
        if (slideDir != 0) StopSlide();
        ghost.texture = picture.texture; ghost.color = Color.white;
        View = view; Past = past; messageUntil = 0;
        Refresh();
    }

    Area Find(string spot) => data.views.Find(v => v.name == View)?.spots.Find(a => a.name == spot);

    void Refresh()
    {
        bool hasPast = View == "main" || View == "hooks" || View == "st_main" || View == "st_lights";
        picture.texture = Tex(View + (Past && hasPast ? "_past" : View == "dk_main" && !State.bulbFitted ? "_dim" : ""));
        petals.gameObject.SetActive(View == "main");
        Ui.Clear(layers); Ui.Clear(taps); Ui.Clear(controls);
        if (InStore) { StoreRefresh(); return; }
        if (InTale) { TaleRefresh(); return; }

        if (!Past)
        {
            Layer("main_drawer", State.drawerOpen); Layer("main_clock", State.clockSolved); Layer("main_lens", State.lensFitted); Layer("main_grad", State.framed);
            Layer("drawer_nocrank", State.crankTaken); Layer("drawer_nophoto", State.photoTaken);
            Layer("clock_box", State.clockSolved && !State.lensTaken); Layer("clock_empty", State.lensTaken); Layer("camera_lens", State.lensFitted);
            if (View.StartsWith("st_")) StudioLayers();
            if (View.StartsWith("dk_")) DarkLayers();
            if (View == "lock") for (int i = 0; i < 3; i++) Digit("dial" + i, State.digits[i], 118);
            if (View == "rc_box") for (int i = 0; i < 3; i++) Digit("k" + i, State.chart[i], 118);
            if (View == "rc_boxin") for (int i = 0; i < 3; i++) if (Find("k" + i) != null) Digit("k" + i, State.chart[i], 70);
            Layer("rc_boxin_none", State.windTaken);
            if (View == "clock") Hands();
        }
        foreach (var name in Spots[View]) Spot(name);

        if (!Past && WallArrows(HallWalls)) { }
        else if (View != "main" && View != "st_main" && View != "dk_main")
            BackArrow(() => Go(View == "rc_chart" ? "rc_left" : View == "rc_box" || View == "rc_boxin" ? "rc_right" : Home, Past));
        if (View == "dk_main")
            Ui.Button("ToStudio", controls, Texts.ToStudio, 50, () => { sfx.Tap(); State.inDark = false; Save(); Go("st_main", false); }).GetComponent<RectTransform>().At(.18f, .160f, 330, 120);
        if (View == "st_main")
            Ui.Button("ToReception", controls, Texts.ToReception, 50, () => { sfx.Tap(); State.inStudio = false; Save(); Go("main", Past); }).GetComponent<RectTransform>().At(.18f, .160f, 330, 120);
        if (View == "clock" && State.wound && !State.clockSolved)
        {
            Ui.Button("Hour", controls, Texts.Hour, 64, () => Clock(1, 0)).GetComponent<RectTransform>().At(.33f, .245f, 300, 160);
            Ui.Button("Minute", controls, Texts.Minute, 64, () => Clock(0, 5)).GetComponent<RectTransform>().At(.67f, .245f, 300, 160);
        }
        if (View.StartsWith("flower"))
        {
            int n = View[6] - '0';
            if (n > 0) Ui.Button("Left", controls, "◀", 56, () => { sfx.Tap(); Go("flower" + (n - 1), false); }).GetComponent<RectTransform>().At(.12f, .160f, 160, 120);
            if (n < 2) Ui.Button("Right", controls, "▶", 56, () => { sfx.Tap(); Go("flower" + (n + 1), false); }).GetComponent<RectTransform>().At(.88f, .160f, 160, 120);
        }
        if (State.lensFitted && hasPast)
        {
            var b = Ui.Button("CameraButton", controls, Texts.Camera, 50, () => { if (State.framed && View == "main") { LastPicture(); return; } sfx.Shutter(); Go(View, !Past); });
            if (View == "main") b.GetComponent<RectTransform>().At(.5f, .915f, 330, 105); else b.GetComponent<RectTransform>().At(.82f, .160f, 330, 120);      // the floor arrows need the bottom corners
            if (Past || State.framed && View == "main") { b.image.color = Ui.Gold; b.GetComponentInChildren<Text>().color = new Color(.1f, .05f, .03f); }
        }
        Ui.Button("Menu", controls, Texts.Menu, 42, ShowMenu).GetComponent<RectTransform>().At(.15f, .915f, 270, 105);
        Ui.Button("Hint", controls, Texts.Hint, 42, () => ShowHint(State.Next)).GetComponent<RectTransform>().At(.85f, .915f, 270, 105);
        RefreshItems();
    }

    void Layer(string name, bool show)
    {
        var a = data.layers.Find(l => l.name == name);
        if (!show || a == null || a.view != View) return;
        var r = Raw(name, layers); r.rectTransform.Fill(a.x0, a.y0, a.x1, a.y1); r.texture = Tex(name);
    }

    /// The studio can be in many states, so its picture is built from the season, the stools, and small layers on top.
    void StudioLayers()
    {
        string v = View, perm = string.Concat(State.stools);
        if (State.season != 0 || perm != "210") { Layer(v + "_season" + State.season, true); Layer(v + "_perm" + perm, true); }
        Layer(v + "_fit", State.crankFitted);
        for (int k = 0; k < 5; k++) { Layer(v + "_lamp" + k, State.switches[k]); Layer(v + "_up" + k, State.switches[k]); }
        Layer("st_main_trunk", State.trunkOpen); Layer("st_main_tray", State.stoolsSolved);
        Layer("st_stools_tray", State.stoolsSolved && !State.filmTaken); Layer("st_stools_empty", State.filmTaken);
        Layer("st_box_empty", State.bulbTaken);
        if (v == "st_trunk") for (int i = 0; i < 4; i++) Arrow(i);
    }

    void Arrow(int i)
    {
        var a = Find("arrow" + i);
        var n = Ui.Node("arrow", layers).Fill(a.x0, a.y0, a.x1, a.y1);
        n.localRotation = Quaternion.Euler(0, 0, -90 * State.arrows[i]);
        var ink = new Color(.55f, .09f, .07f);
        var stem = Ui.Panel("stem", n, ink); stem.raycastTarget = false; stem.rectTransform.At(.5f, .36f, 18, 46);
        var head = Ui.Label(n, "▲", 64, ink); head.rectTransform.Fill(-.5f, .1f, 1.5f, 1.1f);
    }

    void DarkLayers()
    {
        Layer("dk_main_photos", State.developed); Layer("dk_main_safe", State.safeOpen); Layer("dk_main_tiles", State.tilesSolved);
        for (int i = 0; i < 4; i++) Layer("dk_line_back" + i, turned[i]);
        Layer("dk_inside_nohalf", State.halfATaken); Layer("dk_inside_noneg", State.negativeTaken); Layer("dk_inside_none", State.halfATaken && State.negativeTaken); Layer("dk_cabinet_empty", State.halfBTaken);
        for (int i = 0; i < 9; i++) Layer("dk_tiles_lit" + i, State.tiles[i]);
        if (View == "dk_safe") for (int i = 0; i < 4; i++) Digit("num" + i, State.safe[i], 72);
    }

    void Digit(string spot, int value, int size)
    {
        var a = Find(spot);
        var t = Ui.Label(Ui.Node(spot + "digit", layers).Fill(a.x0, a.y0, a.x1, a.y1), value.ToString(), size, new Color(.07f, .05f, .045f));
        t.verticalOverflow = VerticalWrapMode.Overflow; t.horizontalOverflow = HorizontalWrapMode.Overflow;
    }

    void Hands()
    {
        var a = Find("face");
        float metre = (a.x1 - a.x0) * 1290 / .29f;     // the clock face is 0.29 m wide in the 3D model
        void Hand(float turn, float length, float width)
        {
            for (int shadow = 1; shadow >= 0; shadow--)
            {
                var i = Ui.Panel("hand", layers, shadow == 1 ? new Color(0, 0, 0, .22f) : new Color(.05f, .04f, .04f), Ui.Round); i.raycastTarget = false; i.pixelsPerUnitMultiplier = 6;
                i.rectTransform.At((a.x0 + a.x1) / 2, (a.y0 + a.y1) / 2, width * metre, length * metre);
                i.rectTransform.pivot = new Vector2(.5f, .10f); i.rectTransform.anchoredPosition = new Vector2(shadow * 5, -shadow * 8); i.rectTransform.localRotation = Quaternion.Euler(0, 0, -360 * turn);
            }
        }
        Hand((State.hour + State.minute / 60f) / 12, .078f, .0095f);
        Hand(State.minute / 60f, .118f, .0065f);
        var pin = Ui.Panel("pin", layers, Ui.Gold, Ui.Disc); pin.raycastTarget = false;
        pin.rectTransform.At((a.x0 + a.x1) / 2, (a.y0 + a.y1) / 2, 34, 34);
    }

    void Spot(string name)
    {
        var a = Find(name);
        if (a == null) { Debug.LogError("No tap area " + View + "/" + name); return; }
        float x0 = Mathf.Clamp01(a.x0), y0 = Mathf.Clamp01(a.y0), x1 = Mathf.Clamp01(a.x1), y1 = Mathf.Clamp01(a.y1);
        const float minW = 120f / 1290, minH = 120f / 2796;     // never smaller than a fingertip
        float gx = Mathf.Max(0, minW - (x1 - x0)) / 2, gy = Mathf.Max(0, minH - (y1 - y0)) / 2;
        var i = Ui.Panel(name, taps, Color.clear);
        i.rectTransform.Fill(x0 - gx, y0 - gy, x1 + gx, y1 + gy);
        i.gameObject.AddComponent<Button>().onClick.AddListener(() => Tap(name));
        if (Pins && !Past)
        {
            var p = Ui.Panel("pin", i.transform, new Color(1, .93f, .75f, .85f), Ui.Disc); p.raycastTarget = false; p.rectTransform.At(.5f, .5f, 30, 30);
            var q = Ui.Panel("dot", p.transform, new Color(.75f, .16f, .18f), Ui.Disc); q.raycastTarget = false; q.rectTransform.At(.5f, .5f, 16, 16);
        }
        if (name.StartsWith("stool") && stoolPicked == name[5] - '0')
        {
            var g = Ui.Label(i.transform, "▼", 90, Ui.Gold); g.rectTransform.Fill(0, .95f, 1, 1.25f);
        }
        if (View == "dk_trays" && !State.traysSolved && State.trays.Contains(name[4] - '0'))
        {
            var g = Ui.Panel("pressed", i.transform, new Color(.55f, .95f, .72f, .9f), Ui.Disc); g.raycastTarget = false; g.rectTransform.At(.5f, .55f, 92, 92);
            Ui.Label(g.transform, (State.trays.IndexOf(name[4] - '0') + 1).ToString(), 60, new Color(.10f, .05f, .04f));
        }
        if (name.StartsWith("btn") && State.hats.Contains(name[3] - '0'))
        {
            var g = Ui.Panel("pressed", i.transform, new Color(1, .40f, .05f, .16f), Ui.Disc); g.raycastTarget = false; g.rectTransform.At(.5f, .5f, (a.x1 - a.x0) * 1290 * .80f, (a.x1 - a.x0) * 1290 * .80f);
        }
    }

    static bool Pins { get => PlayerPrefs.GetInt("pins", 0) == 1; set => PlayerPrefs.SetInt("pins", value ? 1 : 0); }

    // ---------------------------------------------------------------- taps
    void Tap(string spot)
    {
        if (InStore) { StoreTap(spot); return; }
        if (InTale) { TaleTap(spot); return; }
        if (Past)
        {
            if (View == "main" && spot == "hooks") { sfx.Tap(); Go("hooks", true); }
            else if (View == "st_main" && spot == "lights") { sfx.Tap(); Go("st_lights", true); }
            else Say(Texts.PastTouch);
            return;
        }
        if (Held != Item.None && UseHeld(spot)) return;
        if (View.StartsWith("st_")) { StudioTap(spot); return; }
        if (View.StartsWith("dk_")) { DarkTap(spot); return; }
        sfx.Tap();
        if (View == "main")
            switch (spot)
            {
                case "lock": Go(State.drawerOpen ? "drawer" : "lock", false); return;
                case "clock": Go("clock", false); if (!State.wound) Say(Texts.ClockStopped); return;
                case "camera": case "hooks": case "panel": case "flower0": case "flower1": case "flower2": Go(spot, false); return;
                case "door": if (State.doorOpen) EnterStudio(); else Say(Texts.DoorLocked); return;
            }
        if (View == "rc_left" && spot == "chart") { Go("rc_chart", false); return; }
        if (View == "rc_right" && spot == "box") { Go(State.boxOpen ? "rc_boxin" : "rc_box", false); return; }
        if (View == "rc_box" && spot != "box") { Step(State.TurnChart(spot[1] - '0'), "rc_boxin", Texts.ChartOpens); return; }
        if (View == "rc_boxin") { if (State.windTaken) Say(Texts.ChartEmpty); else Take(Item.Wind); return; }
        if (spot.StartsWith("dial")) { Dial(spot[4] - '0'); return; }
        if (spot.StartsWith("btn")) { Hat(spot[3] - '0'); return; }
        if (View == "drawer" && spot != "book") { Take(spot == "crank" ? Item.Crank : Item.Photo); return; }
        if (View == "clock") { if (State.wound) Take(Item.Lens); else Say(Texts.ClockStopped); return; }
        if (View == "camera") { Say(State.lensFitted ? Texts.CameraReady : Texts.LensMissing); return; }
        if (spot == "stand" && State.framed) { Say(Texts.FrameDone); return; }
        if (Texts.Look.TryGetValue(spot, out var s)) Say(s);
    }

    /// True when the tap was about the item in hand.
    bool UseHeld(string spot)
    {
        if (Held == Item.Wind && (View == "clock" || spot == "clock"))
        {
            if (!State.WindClock(Held)) return false;
            Held = Item.None; Save(); sfx.Open(); Go("clock", false); Say(Texts.ClockWound); return true;
        }
        if (spot == "camera" || spot == "ring")
        {
            if (!State.FitLens(Held)) return false;
            Held = Item.None; Save(); sfx.Open(); Go("camera", false); Say(Texts.LensFits);
            return true;
        }
        if (View.StartsWith("dk_"))
        {
            if (spot == "lamp" && !State.bulbFitted)
            {
                if (!State.FitBulb(Held)) { sfx.Wrong(); Say(Texts.WrongItem); return true; }
                Held = Item.None; Save(); sfx.Open(); Go("dk_main", false); Say(Texts.BulbFits);
                return true;
            }
            if (!spot.StartsWith("tray") || Held != Item.Film || !State.bulbFitted) return false;
            if (!State.Develop(Held)) { if (View != "dk_main") return false; sfx.Tap(); Go("dk_trays", false); Say(Texts.TraysFirst); return true; }
            Held = Item.None; Save(); sfx.Open(); Go("dk_line", false); Say(Texts.Developed);
            return true;
        }
        if (spot == "stand" && View == "main" && State.FramePhoto(Held))
        {
            Held = Item.None; Save(); sfx.Get(); Refresh(); Say(Texts.Framed);
            return true;
        }
        if (View.StartsWith("st_"))
        {
            if (spot != "crankpost" || State.crankFitted) return false;
            if (!State.FitCrank(Held)) { sfx.Wrong(); Say(Texts.WrongItem); return true; }
            Held = Item.None; Save(); sfx.Open(); Refresh(); Say(Texts.CrankFits);
            return true;
        }
        if (spot != "door" || State.doorOpen) return false;
        if (!State.OpenDoor(Held)) { sfx.Wrong(); Say(Texts.WrongItem); return true; }
        Held = Item.None; EnterStudio(); Say(Texts.DoorOpens);
        return true;
    }

    void EnterStudio() { State.inStudio = true; Save(); sfx.Open(); Go("st_main", false); }

    void StudioTap(string spot)
    {
        if (spot.StartsWith("arrow")) { Step(State.TurnArrow(spot[5] - '0'), "st_box", Texts.TrunkOpens); return; }
        if (spot.StartsWith("sw") && View == "st_switch")
        {
            if (State.lightsSolved) { Say(Texts.LightsDone); return; }
            Step(State.FlipSwitch(spot[2] - '0'), "st_main", Texts.LightsOpen); return;
        }
        if (View == "st_stools" && spot != "tray") { Stool(spot[5] - '0'); return; }
        if (spot == "crankpost") { Crank(); return; }
        sfx.Tap();
        switch (spot)
        {
            case "canvas": if (View == "st_main") Go("st_backdrop", false); else Say(Texts.Canvas); return;
            case "portrait": case "lights": case "stools": case "switch": Go("st_" + spot, false); return;
            case "trunk": Go(State.trunkOpen ? "st_box" : "st_trunk", false); return;
            case "bulb": if (State.bulbTaken) Say(Texts.TrunkEmpty); else Take(Item.Bulb); return;
            case "tray": if (State.stoolsSolved) Take(Item.Film); return;
            case "dark": Dark(); return;
        }
        if (Texts.Look.TryGetValue(spot, out var s)) Say(s);
    }

    /// One click of a lock. When it was the right one, the next view opens after a short pause.
    void Step(bool solved, string view, string text)
    {
        sfx.Tick(); Save(); Refresh();
        if (solved) StartCoroutine(After(.6f, () => { sfx.Open(); Go(view, false); Say(text); }));
    }

    void Crank()
    {
        if (!State.crankFitted) { sfx.Tap(); Say(Texts.CrankMissing); return; }
        if (!State.TurnBackdrop()) { sfx.Tap(); Say(Texts.BackdropDone); return; }
        sfx.Tick(); Save(); Go(View, false);
    }

    void Stool(int i)
    {
        if (State.stoolsSolved) { sfx.Tap(); Say(Texts.StoolsDone); return; }
        if (stoolPicked < 0) { stoolPicked = i; sfx.Tap(); Refresh(); Say(Texts.StoolPick); return; }
        int from = stoolPicked; stoolPicked = -1; messageUntil = 0;
        if (from == i) { sfx.Tap(); Refresh(); return; }
        Step(State.SwapStools(from, i), "st_stools", Texts.StoolsOpen);
    }

    void Dark()
    {
        if (!State.lightsSolved) { Say(Texts.DarkLocked); return; }
        bool first = !State.darkOpen;
        if (first && !State.OpenDark()) { Say(Texts.DarkNotReady); return; }
        State.inDark = true; Save(); if (first) sfx.Open(); Go("dk_main", false);
        if (first) Say(Texts.DarkOpens);
    }

    void DarkTap(string spot)
    {
        if (!State.bulbFitted) { sfx.Tap(); Say(spot == "lamp" ? Texts.LampEmpty : Texts.TooDark); return; }
        int n = spot[spot.Length - 1] - '0';
        switch (View)
        {
            case "dk_trays": Tray(n); return;
            case "dk_line": sfx.Tap(); turned[n] = !turned[n]; Refresh(); return;
            case "dk_safe": Step(State.TurnSafe(n), "dk_inside", Texts.SafeOpens); return;
            case "dk_tiles": Step(State.PressTile(n), "dk_cabinet", Texts.TilesOpen); return;
            case "dk_inside": case "dk_cabinet":
                var item = spot == "half" ? Item.HalfA : spot == "neg" ? Item.Negative : Item.HalfB;
                if (!State.Take(item)) { sfx.Tap(); if (View == "dk_cabinet") Say(Texts.CabinetEmpty); else if (State.halfATaken && State.negativeTaken) Say(Texts.SafeEmpty); return; }
                sfx.Get(); Save(); Refresh(); Say(Texts.Got(item));
                return;
        }
        sfx.Tap();
        switch (spot)
        {
            case "lamp": Say(Texts.LampOn); return;
            case "marks": case "trays": if (State.developed) Say(Texts.TraysUsed); else Go("dk_trays", false); return;
            case "line": if (State.developed) { Go("dk_line", false); Say(Texts.LineTip); } else Say(Texts.LineEmpty); return;
            case "safe": Go(State.safeOpen ? "dk_inside" : "dk_safe", false); return;
            case "tiles": Go(State.tilesSolved ? "dk_cabinet" : "dk_tiles", false); return;
        }
        if (Texts.Look.TryGetValue(spot, out var s)) Say(s);
    }

    void Tray(int i)
    {
        if (State.traysSolved) { sfx.Tap(); Say(State.developed ? Texts.TraysUsed : Texts.TraysDone); return; }
        var r = State.PressTray(i);
        if (r == GameState.HatResult.Ignored) return;
        sfx.Tick(); Save(); Refresh();
        if (r == GameState.HatResult.Wrong) { sfx.Wrong(); Say(Texts.TraysWrong); }
        if (r == GameState.HatResult.Solved) { sfx.Open(); Say(Texts.TraysReady); }
    }

    // ---------------------------------------------------------------- the ending
    void LastPicture()
    {
        if (!State.LastPicture()) return;
        Save(); sfx.Shutter(); Held = Item.None; Past = false; Refresh();
        StoryPhoto(Texts.End1, () => StoryPhoto(Texts.End2, () => StoryPhoto(Texts.End3, () => { sfx.Open(); LastView(Texts.End4, Texts.Next, () => LastView(Texts.End5, Texts.ToTitle, () => Ads.Break(ShowHome))); })));
        var flash = Ui.Panel("Flash", overlay, Color.white); flash.raycastTarget = false; flash.rectTransform.Fill();
        StartCoroutine(FadeOut(flash));
    }

    static IEnumerator FadeOut(Image i)
    {
        while (i != null && i.color.a > 0) { i.color = new Color(1, 1, 1, i.color.a - Time.deltaTime / 1.1f); yield return null; }
        if (i != null) Destroy(i.gameObject);
    }

    void NextButton(string text, Action then) => Ui.Button("Next", overlay, text, 52, () => { sfx.Tap(); then(); }).GetComponent<RectTransform>().At(.5f, .10f, 460, 140);

    /// The graduation photo with a line of the story under it.
    void StoryPhoto(string text, Action then)
    {
        Ui.Clear(overlay); messageUntil = 0;
        var shade = Ui.Panel("Shade", overlay, new Color(.045f, .028f, .022f, 1)); shade.rectTransform.Fill();
        var photo = Raw("Photo", overlay); photo.texture = Tex("grad_photo"); photo.rectTransform.At(.5f, .655f, 960, 1280);
        Ui.Label(Ui.Node("Text", overlay).Fill(.06f, .16f, .94f, .42f), text, 60, Ui.Cream);
        NextButton(Texts.Next, then);
    }

    /// The open door and the spring outside.
    void LastView(string text, string button, Action then)
    {
        Ui.Clear(overlay); messageUntil = 0;
        var view = Raw("View", overlay); view.texture = Tex("ending"); view.raycastTarget = true;
        var fall = Ui.Node("Petals", overlay).Fill(); fall.gameObject.AddComponent<Petals>();
        var band = Ui.Panel("Band", overlay, new Color(.075f, .045f, .035f, .90f), Ui.Round); band.raycastTarget = false; band.rectTransform.Fill(.05f, .165f, .95f, .325f);
        Ui.Label(band.transform, text, 56, Ui.Cream);
        NextButton(button, then);
    }

    void Dial(int i)
    {
        sfx.Tick();
        bool solved = State.TurnDial(i);
        Save(); Refresh();
        if (solved) StartCoroutine(After(.35f, () => { sfx.Open(); Go("drawer", false); Say(Texts.DrawerOpens); }));
    }

    void Clock(int h, int m)
    {
        sfx.Tick();
        bool solved = State.TurnClock(h, m);
        Save(); Refresh();
        if (solved) { sfx.Bell(); Say(Texts.ClockOpens); }
    }

    void Hat(int i)
    {
        var r = State.PressHat(i);
        if (r == GameState.HatResult.Ignored) return;
        sfx.Tick(); Save(); Refresh();
        if (r == GameState.HatResult.Wrong) { sfx.Wrong(); Say(Texts.HatsWrong); }
        if (r == GameState.HatResult.Solved) { sfx.Open(); Say(Texts.HatsOpen); }
    }

    void Take(Item item)
    {
        if (!State.Take(item)) return;
        sfx.Get(); Save(); Refresh(); Say(Texts.Got(item));
    }

    IEnumerator After(float seconds, Action then)
    {
        var block = Ui.Panel("Wait", overlay, Color.clear); block.rectTransform.Fill();
        yield return new WaitForSeconds(seconds);
        Destroy(block.gameObject);
        then();
    }

    // ---------------------------------------------------------------- items
    void RefreshItems()
    {
        Ui.Clear(bar);
        var back = Ui.Panel("Back", bar, new Color(.075f, .045f, .035f, .72f), Ui.Round); back.rectTransform.Fill();
        int slot = 0;
        for (int k = 0; k < 5; k++)
            Ui.Panel("Slot", bar, new Color(1, .9f, .7f, .07f), Ui.Round).rectTransform.Fill(.012f + k * .1976f, .07f, .1976f + k * .1976f, .93f);
        foreach (Item item in new[] { Item.Crank, Item.Photo, Item.Wind, Item.Lens, Item.Key, Item.Bulb, Item.Film, Item.HalfA, Item.HalfB, Item.Negative, Item.Grad })
        {
            if (!State.Has(item)) continue;
            var it = item;
            var b = Ui.Panel("Item" + item, bar, Held == item ? new Color(.86f, .62f, .28f, .75f) : new Color(1, 1, 1, .02f), Ui.Round);
            b.rectTransform.Fill(.012f + slot * .1976f, .07f, .1976f + slot * .1976f, .93f);
            b.gameObject.AddComponent<Button>().onClick.AddListener(() => PickItem(it));
            var icon = Raw("Icon", b.transform); icon.texture = Tex("item_" + item.ToString().ToLower());
            var f = icon.gameObject.AddComponent<AspectRatioFitter>(); f.aspectMode = AspectRatioFitter.AspectMode.FitInParent; f.aspectRatio = 1;
            slot++;
        }
    }

    /// First tap takes the item in hand, a second tap looks at it closely.
    void PickItem(Item item)
    {
        sfx.Tap();
        if (Held == item) { ShowItem(item); return; }
        if (State.Join(Held, item)) { Held = Item.None; sfx.Get(); Save(); RefreshItems(); ShowItem(Item.Grad); Say(Texts.Joined); return; }
        Held = item; RefreshItems(); Say(Texts.Name(item) + "\n" + Texts.About(item));
    }

    // ---------------------------------------------------------------- windows
    RectTransform Window(float y0, float y1)
    {
        Ui.Clear(overlay); messageUntil = 0;
        Ui.Panel("Shade", overlay, new Color(0, 0, 0, .62f)).rectTransform.Fill();
        var p = Ui.Panel("Window", overlay, new Color(.10f, .062f, .048f, .97f), Ui.Round); p.rectTransform.Fill(.07f, y0, .93f, y1);
        return p.rectTransform;
    }

    void CloseWindow() { sfx.Tap(); restartArmed = false; Ui.Clear(overlay); }

    void ShowItem(Item item)
    {
        var w = Window(.27f, .77f);
        Ui.Label(Ui.Node("Name", w).Fill(0, .88f, 1, .98f), Texts.Name(item), 60, Ui.Cream);
        var icon = Raw("Icon", Ui.Node("Frame", w).Fill(.06f, .27f, .94f, .88f)); icon.texture = Tex("item_" + item.ToString().ToLower());
        var f = icon.gameObject.AddComponent<AspectRatioFitter>(); f.aspectMode = AspectRatioFitter.AspectMode.FitInParent; f.aspectRatio = 1;
        Ui.Label(Ui.Node("About", w).Fill(.05f, .15f, .95f, .27f), Texts.About(item), 50, Ui.Cream);
        Ui.Button("Close", w, Texts.Close, 48, () => { Held = Item.None; CloseWindow(); RefreshItems(); }).GetComponent<RectTransform>().At(.5f, .075f, 380, 120);
    }

    void ShowHint(Goal goal)
    {
        if (goal == Goal.Done) return;
        sfx.Tap();
        int g = (int)goal, level = Mathf.Max(1, State.hintLevel[g]);
        State.hintLevel[g] = level; Save();
        HintWindow(Texts.Hints[g], level, () => { State.hintLevel[g]++; ShowHint(goal); });
    }

    void HintWindow(string[] steps, int level, Action more)
    {
        var w = Window(.27f, .77f);
        Ui.Label(Ui.Node("Title", w).Fill(0, .89f, 1, .98f), Texts.Hint, 60, Ui.Cream);
        for (int i = 0; i < level; i++)
            Ui.Label(Ui.Node("Step" + i, w).Fill(.06f, .67f - i * .22f, .94f, .87f - i * .22f), (i + 1) + "．" + steps[i], 46, i == level - 1 ? Ui.Cream : new Color(.97f, .9f, .76f, .6f), TextAnchor.MiddleLeft);
        Ui.Button("Close", w, Texts.Close, 48, CloseWindow).GetComponent<RectTransform>().At(level < 3 ? .27f : .5f, .09f, 400, 120);
        if (level < 3) Ui.Button("More", w, Ads.VideoReady ? (level == 1 ? Texts.VideoHint : Texts.VideoAnswer) : level == 1 ? "もっと見る" : "答えを見る", 48, () => Ads.Reward(() => { if (w != null) more(); })).GetComponent<RectTransform>().At(.73f, .09f, 400, 120);
    }

    void ShowMenu()
    {
        sfx.Tap();
        var w = Window(.30f, .74f);
        Ui.Label(Ui.Node("Title", w).Fill(0, .85f, 1, .98f), Texts.Menu, 60, Ui.Cream);
        void Row(string name, string s, float y, Action a) { var b = Ui.Button(name, w, s, 48, a); b.GetComponent<RectTransform>().At(.5f, y, 900, 140); b.image.color = new Color(1, .9f, .7f, .10f); }
        Row("Sound", sfx.On ? Texts.SoundOn : Texts.SoundOff, .74f, () => { sfx.On = !sfx.On; ShowMenu(); });
        Row("Pins", Pins ? Texts.PinsOn : Texts.PinsOff, .57f, () => { Pins = !Pins; Refresh(); ShowMenu(); });
        Row("Restart", restartArmed ? Texts.RestartSure : Texts.Restart, .40f, () => { if (restartArmed) { CloseWindow(); if (InStore) RestartShop(); else if (InTale) RestartTale(); else Restart(); } else { restartArmed = true; ShowMenu(); } });
        Row("MenuHome", Texts.ToHome, .27f, () => { CloseWindow(); ShowHome(); });
        Ui.Button("Close", w, Texts.Close, 48, CloseWindow).GetComponent<RectTransform>().At(.5f, .11f, 400, 120);
    }

    void Card(string text, string button, Action then)
    {
        Ui.Clear(overlay); messageUntil = 0;
        Ui.Panel("Shade", overlay, new Color(.035f, .02f, .016f, .93f)).rectTransform.Fill();
        Ui.Label(Ui.Node("Text", overlay).Fill(.06f, .35f, .94f, .75f), text, 56, Ui.Cream);
        Ui.Button("Next", overlay, button, 52, () => { sfx.Tap(); Ui.Clear(overlay); then(); }).GetComponent<RectTransform>().At(.5f, .25f, 420, 140);
    }

    void ShowTitle()
    {
        Ui.Clear(overlay); messageUntil = 0;
        var bg = Raw("Bg", overlay); bg.texture = Tex("main_past"); bg.raycastTarget = true;
        Ui.Panel("Shade", overlay, new Color(.05f, .025f, .02f, .55f)).rectTransform.Fill();
        Ui.Label(Ui.Node("Sub", overlay).Fill(0, .715f, 1, .75f), Texts.SubTitle, 54, Ui.Cream);
        Ui.Label(Ui.Node("Title", overlay).Fill(0, .62f, 1, .71f), Texts.Title, 170, Ui.Cream);
        void B(string name, string s, float y, Action a) => Ui.Button(name, overlay, s, 58, () => { sfx.Tap(); Ui.Clear(overlay); a(); }).GetComponent<RectTransform>().At(.5f, y, 620, 160);
        bool going = State.started && !State.finished;
        Ui.Button("Home", overlay, Texts.ToHome, 48, () => { sfx.Tap(); ShowHome(); }).GetComponent<RectTransform>().At(.5f, .12f, 420, 130);
        if (going) B("Continue", Texts.Continue, .36f, () => { });
        B("Start", Texts.Start, going ? .28f : .33f, () => { Restart(); Card(Texts.Intro, Texts.Next, () => Say(Texts.WalkTip)); });
    }
}
