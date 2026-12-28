using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// The town: the first screen. Slide to look around, tap a building, step inside.
public partial class Game
{
    public const float MapW = 2160, MapH = 2796, PageW = 1290;
    static float townX = .5f;                         // where the player was looking, 0 left to 1 right
    static ViewData town;
    RectTransform map;
    ScrollRect slider;
    TownLife life;
    public bool TownReady => map != null && life != null && !life.Moving;
    static Area At(string name) => town.spots.Find(a => a.name == name);

    (string title, string about, bool done, bool going, Action title_) Info(string id)
    {
        if (id == "cs") { var s = LoadShop(); return (Texts.StoryShop, Texts.StoryShopAbout, s.finished, s.started && !s.finished, ShowStoreTitle); }
        if (id == "rc") return (Texts.StoryPhoto, Texts.StoryPhotoAbout, State.finished, State.started && !State.finished, () => { LeaveStore(); ShowTitle(); });
        if (id == "wk") { var w = Weekly.Now; var played = LoadTale(w); bool over = Weekly.Done(w.week.number); return (w.title, over ? Texts.WeekCleared(Weekly.DaysLeft) : w.about, over, played.started && !w.Finished(played), () => ShowTaleTitle(w)); }
        var t = Tales.All.First(x => x.id == id); var told = LoadTale(t); return (t.title.Replace("\n", ""), t.about, told.finished, told.started && !t.Finished(told), () => ShowTaleTitle(t));
    }

    RawImage OnMap(string name, string picture, string area)
    {
        var a = At(area); var r = Raw(name, map); r.texture = Tex(picture); r.rectTransform.Fill(a.x0, a.y0, a.x1, a.y1); return r;
    }

    // ---------------------------------------------------------------- the screen
    public void ShowHome()
    {
        Ui.Clear(overlay); messageUntil = 0;
        if (town == null) town = JsonUtility.FromJson<ViewData>(Resources.Load<TextAsset>("Rooms/town_data").text);
        var view = Ui.Node("TownView", overlay, typeof(Image), typeof(ScrollRect)).Fill(); view.GetComponent<Image>().color = Color.black;
        map = Ui.Node("Map", view); map.anchorMin = map.anchorMax = map.pivot = Vector2.zero; map.sizeDelta = new Vector2(MapW, MapH); map.anchoredPosition = new Vector2(-townX * (MapW - PageW), 0);
        slider = view.GetComponent<ScrollRect>(); slider.content = map; slider.viewport = view; slider.vertical = false; slider.movementType = ScrollRect.MovementType.Clamped; slider.decelerationRate = .06f;
        slider.onValueChanged.AddListener(_ => { if (life != null && !life.Moving && map.localScale.x == 1) townX = Mathf.Clamp01(-map.anchoredPosition.x / (MapW - PageW)); });
        UnityEngine.EventSystems.EventSystem.current.pixelDragThreshold = Mathf.Max(10, (int)(Screen.dpi * .07f));

        var ground = Raw("Ground", map); ground.texture = Tex("tw_main");
        var fresh = new List<string>(); var bright = new Dictionary<string, RawImage>();
        foreach (var id in Town.Places)
        {
            if (id == "wk") continue;                 // the weekly house always shines
            bool lit = Town.Lit(id); if (!lit && Info(id).done) { Town.Light(id); fresh.Add(id); lit = true; }
            if (lit && id != "cs") bright[id] = OnMap("Lit_" + id, "tw_lit_" + id, "lit_" + id);
        }
        life = map.gameObject.AddComponent<TownLife>(); life.map = map; life.slide = slider; life.At = At;

        int gifts = Town.GiftsFor(Town.Days), seen = Mathf.Min(Town.GiftsSeen, gifts);
        foreach (var g in Town.Gifts.Take(seen + (seen < gifts ? 1 : 0)).Where(g => g.id != "fire").OrderByDescending(g => At("g_" + g.id).y0)) { var r = OnMap("Gift_" + g.id, "tw_g_" + g.id, "g_" + g.id); if (g.id == "balloon") life.balloon = r.rectTransform; }

        foreach (var id in Town.Places)
        {
            var place = id; var a = At("to_" + id); var i = Ui.Panel("To_" + id, map, new Color(1, 1, 1, .004f)); i.rectTransform.Fill(a.x0, a.y0, a.x1, a.y1); var b = i.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; b.onClick.AddListener(() => { sfx.Tap(); Visit(place); });
        }
        life.Begin(sfx, bright.ContainsKey("pl"), gifts >= Town.Gifts.Length, (int)Daily.Today.DayOfWeek);
        Visitor(); HiddenThing();
        foreach (var id in Town.Places) Tag(id);
        life.trainPart = OnMap("Train", "tw_train", "train").rectTransform;

        var snow = Ui.Node("Snowing", overlay).Fill(); snow.gameObject.AddComponent<Snow>(); life.hide.Add(snow.gameObject);
        TownBars();
        if (PlayerPrefs.GetInt("town_tip", 0) == 0) { PlayerPrefs.SetInt("town_tip", 1); PlayerPrefs.Save(); Toast(Texts.TownTip, 6f); }

        if (fresh.Count > 0)
        {
            LookAt(fresh[0]); foreach (var id in fresh) if (bright.TryGetValue(id, out var r)) life.FadeIn(r);
            sfx.Bell(); Toast(Info(fresh[0]).title + "の\n" + Texts.Lights, 3.2f);
        }
        if (seen < gifts) StartCoroutine(GiftSoon(map, fresh.Count > 0 ? 3f : .7f, seen));
    }

    void TownBars()
    {
        var top = Ui.Node("Top", overlay).Fill(); life.hide.Add(top.gameObject);
        void Big(string s, int size, float y, Color c) { var t = Write(Ui.Node("Title", top).Fill(0, y - .05f, 1, y + .05f), s, size, c); t.fontStyle = FontStyle.Bold; var o = t.gameObject.AddComponent<Shadow>(); o.effectColor = new Color(.01f, .03f, .12f, .85f); o.effectDistance = new Vector2(0, -7); }
        Big(Texts.SubTitle, 50, .922f, Paper); Big(Texts.AppTitle1 + Texts.AppTitle2, 124, .882f, Sun);
        var low = Ui.Node("Low", overlay).Fill(); life.hide.Add(low.gameObject);
        bool stamped = Stamped(Daily.Today);
        Push("Today", low, stamped ? Texts.TodayDone : Texts.TodayPuzzle, stamped ? 44 : 60, stamped ? Paper : Sun, Ink, () => { sfx.Tap(); OpenDay(Daily.Today); }).GetComponent<RectTransform>().At(.245f, .047f, 540, 132);
        Push("Calendar", low, Texts.Calendar, 46, Teal, Paper, () => { sfx.Tap(); month = new DateTime(Daily.Today.Year, Daily.Today.Month, 1); ShowCalendar(); }).GetComponent<RectTransform>().At(.605f, .047f, 340, 132);
        Push("Album", low, Texts.Album, 46, Teal, Paper, () => { sfx.Tap(); ShowAlbum(); }).GetComponent<RectTransform>().At(.86f, .047f, 280, 132);
    }

    void Tag(string id)
    {
        var a = At("to_" + id); bool open = Town.IsOpen(id), lit = Town.Lit(id); string s = open ? (lit ? "★ " : "") + Info(id).title : Texts.SoonTag;
        if (id == "wk") { lit = Weekly.Done(Weekly.Now.week.number); s = (lit ? "★ " : "！ ") + Texts.WeekTag; }
        var p = Ui.Panel("Tag_" + id, map, id == "wk" && !lit ? new Color(.86f, .30f, .20f) : !open ? new Color(.16f, .20f, .32f, .88f) : lit ? Sun : new Color(1, .96f, .87f, .95f), Ui.Round); p.raycastTarget = false; p.rectTransform.At((a.x0 + a.x1) / 2, a.y1 + (id == "pl" ? -.004f : id == "nt" ? .040f : .010f), s.Length * 41 + 44, 74);
        Write(p.transform, s, 38, open && (id != "wk" || lit) ? Ink : Paper).fontStyle = FontStyle.Bold; life.tags.Add(p.gameObject);
    }

    void Visitor()
    {
        var a = At("p_visitor"); int who = (int)Daily.Today.DayOfWeek;
        var hit = Ui.Panel("Visitor", map, new Color(1, 1, 1, .004f)); hit.rectTransform.At(a.x0, a.y0, 150, 215); hit.rectTransform.pivot = new Vector2(.5f, 0); hit.rectTransform.anchoredPosition = Vector2.zero;
        hit.gameObject.AddComponent<Button>().onClick.AddListener(() => { sfx.Tap(); OpenDay(Daily.Today); });
        var pic = life.Person(hit.transform, who, 208); pic.At(.5f, 0, 208, 208); pic.pivot = new Vector2(.5f, .12f); pic.anchoredPosition = Vector2.zero;
        if (Stamped(Daily.Today)) return;
        var bubble = Ui.Panel("Bubble", hit.transform, Sun, Ui.Disc); bubble.raycastTarget = false; bubble.rectTransform.At(1.0f, .80f, 78, 78); Write(bubble.transform, "！", 54, Ink).fontStyle = FontStyle.Bold; life.bubble = bubble.rectTransform;
    }

    void HiddenThing()
    {
        if (Town.FoundToday) return;
        var h = Town.Hidden(Daily.Today); var a = At("p_f" + h.spot.ToString("00"));
        var hit = Ui.Panel("Hidden", map, new Color(1, 1, 1, .004f)); hit.rectTransform.At(a.x0, a.y0, 124, 124); hit.rectTransform.pivot = new Vector2(.5f, .12f); hit.rectTransform.anchoredPosition = Vector2.zero;
        var r = Raw("Pic", hit.transform); r.texture = Tex("tw_find" + h.thing); r.color = new Color(.80f, .82f, .90f); r.rectTransform.At(.5f, .5f, 104, 104); life.hidden = r.rectTransform;
        hit.gameObject.AddComponent<Button>().onClick.AddListener(() =>
        {
            Town.Find(); sfx.Get(); hit.gameObject.SetActive(false);
            Popup(Texts.FoundIt, "tw_find" + h.thing, Texts.Thing[h.thing], Texts.ThingAbout[h.thing], Texts.Nice, ShowHome);
        });
    }

    // ---------------------------------------------------------------- looking around and going in
    public void LookAt(string id) { var a = At("to_" + id) ?? At(id); townX = Mathf.Clamp01(((a.x0 + a.x1) / 2 * MapW - PageW / 2) / (MapW - PageW)); slider.velocity = Vector2.zero; map.anchoredPosition = new Vector2(-townX * (MapW - PageW), 0); }

    void Visit(string id)
    {
        if (life.Moving || life.Near) return;
        var a = At("to_" + id); var info = Info(id); bool open = Town.IsOpen(id);
        life.Zoom((a.x0 + a.x1) / 2, (a.y0 + a.y1) / 2, 1.75f, .55f, () =>
        {
            var c = Ui.Panel("Place", overlay, Paper, Ui.Round); c.rectTransform.At(.5f, a.y1 < .3f ? .80f : .165f, 1150, open && info.going ? 700 : 560);
            Write(Ui.Node("Name", c.transform).Fill(.03f, .74f, .97f, .95f), info.title, 74, Ink).fontStyle = FontStyle.Bold;
            Write(Ui.Node("About", c.transform).Fill(.03f, .46f, .97f, .74f), open ? info.about : Texts.SoonAbout, 44, Soft);
            void Out() { sfx.Tap(); Destroy(c.gameObject); life.Back(); }
            if (!open) { Push("Leave", c.transform, Texts.Leave, 54, Teal, Paper, Out).GetComponent<RectTransform>().At(.5f, .22f, 480, 150); return; }
            float y = info.going ? .335f : .22f;
            Push("Leave", c.transform, Texts.Leave, 54, Tile, Teal, Out).GetComponent<RectTransform>().At(.22f, y, 400, 156);
            void In(string press) { Destroy(c.gameObject); StepIn(a, () => { info.title_(); var b = overlay.Find(press).GetComponent<Button>(); b.onClick.Invoke(); }); }
            Push("Enter", c.transform, info.going ? Texts.Continue : Texts.Enter, 60, Sun, Ink, () => In(info.going ? "Continue" : "Start")).GetComponent<RectTransform>().At(.69f, y, 600, 156);
            if (info.going) Push("Anew", c.transform, Texts.Start, 42, Paper, Soft, () => In("Start")).GetComponent<RectTransform>().At(.5f, .10f, 560, 110);
        });
    }

    /// The camera goes to the door, the door opens with warm light, and the room is there.
    void StepIn(Area a, Action inside)
    {
        sfx.Open(); life.Zoom((a.x0 + a.x1) / 2, a.y0 + (a.y1 - a.y0) * .30f, 3.6f, .55f, null);
        var door = Ui.Node("DoorLight", stage).Fill().gameObject.AddComponent<DoorLight>(); door.inside = inside;
    }

    // ---------------------------------------------------------------- small cards
    void Toast(string s, float seconds)
    {
        var p = Ui.Panel("Toast", overlay, new Color(.05f, .08f, .17f, .90f), Ui.Round); p.raycastTarget = false; p.rectTransform.At(.5f, .150f, 1060, 190); Write(p.transform, s, 46, Paper); life.hide.Add(p.gameObject); Destroy(p.gameObject, seconds);
    }

    void Popup(string head, string picture, string name, string about, string button, Action next)
    {
        var shade = Ui.Panel("Shade", overlay, new Color(.02f, .04f, .10f, .60f)); shade.rectTransform.Fill();
        var w = Ui.Panel("Popup", shade.transform, Paper, Ui.Round); w.rectTransform.At(.5f, .52f, 1040, 1180); var c = w.transform;
        Write(Ui.Node("Head", c).Fill(0, .84f, 1, .97f), head, 84, Coral).fontStyle = FontStyle.Bold;
        var disc = Ui.Panel("Disc", c, new Color(.20f, .30f, .50f), Ui.Disc); disc.raycastTarget = false; disc.rectTransform.At(.5f, .62f, 500, 500);
        if (picture != null) Inside(disc.transform, Tex(picture), 390, Color.white); else Write(disc.transform, "✦", 260, Sun);
        Write(Ui.Node("Name", c).Fill(.03f, .295f, .97f, .385f), name, 62, Ink).fontStyle = FontStyle.Bold; Write(Ui.Node("About", c).Fill(.04f, .175f, .96f, .295f), about, 42, Soft);
        Push("PopupOk", c, button, 56, Teal, Paper, () => { sfx.Tap(); Destroy(shade.gameObject); next(); }).GetComponent<RectTransform>().At(.5f, .095f, 520, 150);
    }

    static RawImage Inside(Transform parent, Texture2D t, float size, Color color)
    {
        var r = Raw("Pic", parent); r.texture = t; r.color = color; float k = size / Mathf.Max(t.width, t.height); r.rectTransform.At(.5f, .5f, t.width * k, t.height * k); return r;
    }

    IEnumerator GiftSoon(RectTransform here, float wait, int k)
    {
        yield return new WaitForSeconds(wait);
        if (here == null || here != map || life.Near || overlay.Find("Shade") != null) yield break;     // the player went somewhere: next time
        var g = Town.Gifts[k]; Town.GiftsSeen = k + 1; sfx.Get();
        if (g.id != "fire") LookAt("g_" + g.id);
        Popup(Texts.NewGift, g.id == "fire" ? null : "tw_g_" + g.id, Texts.Gift(g.id), Texts.GiftCame(g.id), Texts.Nice, ShowHome);
    }

    // ---------------------------------------------------------------- the album
    void ShowAlbum()
    {
        Backdrop("cs_main", Night);
        var card = Ui.Panel("Card", overlay, Paper, Ui.Round); card.rectTransform.Fill(.04f, .165f, .96f, .93f); var c = card.transform;
        Write(Ui.Node("Head", c).Fill(0, .925f, 1, .985f), Texts.AlbumHead, 76, Ink).fontStyle = FontStyle.Bold;
        void Sub(string s, float y) => Write(Ui.Node("Sub", c).Fill(.05f, y, .95f, y + .035f), s, 44, Soft, TextAnchor.MiddleLeft);
        Sub(Texts.ThingHead, .885f);
        for (int i = 0; i < Town.Things; i++)
        {
            int n = Town.Count(i); var b = Ui.Panel("Thing" + i, c, Tile, Ui.Round); b.rectTransform.At(.14f + i % 4 * .24f, .800f - i / 4 * .165f, 262, 320); b.raycastTarget = false;
            var pic = Inside(b.transform, Tex("tw_find" + i), 200, n > 0 ? Color.white : new Color(.45f, .38f, .30f, .45f)); if (n == 0) pic.material = null; pic.rectTransform.At(.5f, .65f, 195, 195); if (n == 0) { pic.enabled = false; Write(Ui.Node("Q", b.transform).Fill(0, .25f, 1, .95f), "？", 110, new Color(.70f, .60f, .47f)); }
            Write(Ui.Node("N", b.transform).Fill(0, .06f, 1, .33f), n > 0 ? Texts.Thing[i] + "\n" + Texts.Times(n) : "？？？", 33, Ink);
        }
        Write(Ui.Node("Yet", c).Fill(0, .508f, 1, .545f), Town.FoundToday ? Texts.HiddenDone : Texts.HiddenYet, 40, Town.FoundToday ? Teal : Coral);
        Sub(Texts.GiftHead, .460f); int days = Town.Days, have = Town.GiftsFor(days);
        for (int i = 0; i < Town.Gifts.Length; i++)
        {
            var g = Town.Gifts[i]; bool got = i < have; var b = Ui.Panel("Gift" + i, c, got ? new Color(.20f, .30f, .50f) : Tile, Ui.Round); b.raycastTarget = false; b.rectTransform.At(.105f + i % 6 * .158f, .385f - i / 6 * .125f, 172, 235);
            if (!got) Write(b.transform, g.days + "日", 40, Soft);
            else if (g.id == "fire") Write(b.transform, "✦", 110, Sun);
            else if (g.id == "strings" || g.id == "terrace") for (int k = 0; k < 4; k++) { var d = Ui.Panel("Bulb", b.transform, k % 2 == 0 ? Sun : new Color(1, .55f, .35f), Ui.Disc); d.raycastTarget = false; d.rectTransform.At(.2f + k * .2f, .5f - (k % 3 == 0 ? 0 : .06f), 28, 28); }
            else Inside(b.transform, Tex("tw_g_" + g.id), 138, Color.white);
        }
        Write(Ui.Node("Days", c).Fill(0, .115f, 1, .165f), Texts.DaysPlayed(days) + "　　" + Texts.WeekCount(Weekly.DoneCount), 54, Ink).fontStyle = FontStyle.Bold;
        Write(Ui.Node("Next", c).Fill(0, .055f, 1, .105f), have < Town.Gifts.Length ? Texts.NextGift(Town.Gifts[have].days - days) : Texts.AllGifts, 42, Soft);
        HomeButton();
    }
}

/// Everything that moves in the town, and the camera.
public class TownLife : MonoBehaviour
{
    public RectTransform map, trainPart, bubble, hidden, balloon;
    public ScrollRect slide;
    public Func<string, Area> At;
    public readonly List<GameObject> hide = new List<GameObject>(), tags = new List<GameObject>();
    public bool Moving { get; private set; }
    public bool Near { get; private set; }
    static Sprite soft;
    readonly List<(RectTransform r, Image i, Vector2 from, float shift, float size)> puffs = new List<(RectTransform, Image, Vector2, float, float)>();
    readonly List<(Image i, Color c, float speed, float shift)> bulbs = new List<(Image, Color, float, float)>();
    readonly List<(RectTransform r, float speed, float shift, string line)> walkers = new List<(RectTransform, float, float, string)>();
    readonly List<(RectTransform r, Image i, float turn, float far)> sparks = new List<(RectTransform, Image, float, float)>();
    Vector2 fromPos, toPos, home; float fromSize, toSize, t, time; Action then;

    static Sprite Soft()
    {
        if (soft != null) return soft; const int n = 64; var x = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { float d = new Vector2(i + .5f - n / 2, j + .5f - n / 2).magnitude / (n / 2); float a = Mathf.Clamp01(1 - d); x.SetPixel(i, j, new Color(1, 1, 1, a * a * (3 - 2 * a))); }
        x.Apply(); return soft = Sprite.Create(x, new Rect(0, 0, n, n), new Vector2(.5f, .5f));
    }
    Image Dot(string name, Transform parent, Sprite s, Color c, float x, float y, float size) { var i = Ui.Node(name, parent, typeof(Image)).GetComponent<Image>(); i.sprite = s; i.color = c; i.raycastTarget = false; i.rectTransform.At(x, y, size, size); return i; }

    public RectTransform Person(Transform parent, int who, float size)
    {
        var r = Ui.Node("Person", parent, typeof(RawImage)).GetComponent<RawImage>(); r.texture = Resources.Load<Texture2D>("Rooms/tw_person" + who); r.color = new Color(.84f, .82f, .86f); r.raycastTarget = false; r.rectTransform.sizeDelta = new Vector2(size, size); return r.rectTransform;
    }

    public void Begin(Sfx sfx, bool stars, bool fire, int visitor)
    {
        for (int s = 0; s < 4; s++) { var a = At("p_smoke" + s); for (int k = 0; k < 6; k++) { var i = Dot("Smoke", map, Soft(), Color.clear, a.x0, a.y0, 60); puffs.Add((i.rectTransform, i, new Vector2(a.x0, a.y0), k / 6f, s == 3 ? 1.5f : 1)); } }
        void Tree(float x, float top, float low, float half, int n, int seed) { var r = new System.Random(seed); for (int k = 0; k < n; k++) { float v = (float)r.NextDouble(), w = half * v * ((float)r.NextDouble() * 2 - 1); Bulb(x + w, Mathf.Lerp(top, low, v), r); } }
        void Bulb(float x, float y, System.Random r) { var c = r.Next(3) == 0 ? new Color(1, .55f, .35f) : new Color(1, .86f, .55f); bulbs.Add((Dot("Bulb", map, Soft(), c, x, y, 34), c, 1.2f + (float)r.NextDouble() * 2.2f, (float)r.NextDouble() * 6)); }
        Tree(.4775f, .213f, .118f, .036f, 16, 1); Tree(.5520f, .590f, .470f, .036f, 14, 2);
        if (stars) { var r = new System.Random(3); for (int k = 0; k < 14; k++) { float w = (float)r.NextDouble() * 2 - 1; Bulb(.4475f + .078f * w, .665f + .055f * (float)r.NextDouble() * Mathf.Sqrt(1 - w * w), r); } }
        int[] who = { (visitor + 2) % 7, (visitor + 4) % 7, (visitor + 5) % 7 };
        for (int k = 0; k < 3; k++) { var p = Person(map, who[k], 176); p.pivot = new Vector2(.5f, .12f); walkers.Add((p, new[] { 1 / 74f, -1 / 92f, 1 / 110f }[k], new[] { .30f, .55f, .82f }[k], k == 1 ? "p_walk2" : "p_walk")); }
        if (fire) for (int k = 0; k < 30; k++) { var i = Dot("Fire", map, Soft(), Color.clear, .5f, .9f, 26); sparks.Add((i.rectTransform, i, k * 2 * Mathf.PI / 15 + (k > 14 ? .2f : 0), k > 14 ? 90 : 165)); }
    }

    public void FadeIn(RawImage r) => StartCoroutine(Fade(r));
    IEnumerator Fade(RawImage r) { for (float a = 0; a < 1; a += Time.deltaTime / 2.2f) { r.color = new Color(1, 1, 1, a); yield return null; } r.color = Color.white; }

    // ---- the camera: brings a point of the map to the middle of the screen
    public void Zoom(float x, float y, float size, float seconds, Action done)
    {
        if (!Near) home = map.anchoredPosition;
        Near = true; slide.enabled = false; foreach (var g in hide.Concat(tags)) if (g != null) g.SetActive(false);
        var p = new Vector2(Game.PageW / 2 - x * Game.MapW * size, Game.MapH * .56f - y * Game.MapH * size);
        p.x = Mathf.Clamp(p.x, Game.PageW - Game.MapW * size, 0); p.y = Mathf.Clamp(p.y, Game.MapH * (1 - size), 0); Run(p, size, seconds, done);
    }
    public void Back() => Run(home, 1, .45f, () => { Near = false; slide.enabled = true; foreach (var g in hide.Concat(tags)) if (g != null) g.SetActive(true); });
    void Run(Vector2 p, float size, float seconds, Action done) { fromPos = map.anchoredPosition; fromSize = map.localScale.x; toPos = p; toSize = size; time = seconds; t = 0; then = done; Moving = true; }

    void Update()
    {
        if (Moving)
        {
            t = Mathf.Min(1, t + Time.deltaTime / time); float e = t * t * (3 - 2 * t); map.localScale = Vector3.one * Mathf.Lerp(fromSize, toSize, e); map.anchoredPosition = Vector2.Lerp(fromPos, toPos, e);
            if (t >= 1) { Moving = false; var a = then; then = null; a?.Invoke(); }
        }
        float now = Time.time;
        foreach (var p in puffs) { float k = Mathf.Repeat(now / 7f + p.shift, 1); p.r.anchorMin = p.r.anchorMax = p.from; p.r.anchoredPosition = new Vector2(34 * k * k + 10 * Mathf.Sin(now * .5f + p.shift * 9), 190 * k) * p.size; p.r.sizeDelta = Vector2.one * (40 + 110 * k) * p.size; p.i.color = new Color(.80f, .86f, 1, .30f * Mathf.Min(1, k * 6) * (1 - k)); }
        foreach (var b in bulbs) b.i.color = new Color(b.c.r, b.c.g, b.c.b, .75f * Mathf.Clamp01(Mathf.Sin(now * b.speed + b.shift)));
        foreach (var w in walkers)
        {
            Area l = At(w.line + "L"), r = At(w.line + "R"); float k = Mathf.Repeat(now * w.speed + w.shift, 1); w.r.anchorMin = w.r.anchorMax = new Vector2(Mathf.Lerp(l.x0, r.x0, k), Mathf.Lerp(l.y0, r.y0, k));
            w.r.anchoredPosition = new Vector2(0, 5 * Mathf.Abs(Mathf.Sin(now * 5 + w.shift * 9))); w.r.localRotation = Quaternion.Euler(0, 0, 2.2f * Mathf.Sin(now * 5 + w.shift * 9));
        }
        if (bubble != null) bubble.anchoredPosition = new Vector2(0, 9 * Mathf.Sin(now * 4));
        if (hidden != null) { float k = Mathf.Repeat(now, 4); hidden.localRotation = Quaternion.Euler(0, 0, k < .8f ? 7 * Mathf.Sin(k * 24) * (1 - k / .8f) : 0); }
        if (balloon != null) balloon.anchoredPosition = new Vector2(330 + 130 * Mathf.Sin(now * .06f), -350 + 22 * Mathf.Sin(now * .35f));
        if (trainPart != null)
        {
            // comes from the left, waits at the station, goes on to the right. Metres along the track, 0 is where the picture was made.
            float k = Mathf.Repeat(now + 34, 52), m = k < 9 ? Mathf.Lerp(-34, -8, 1 - Mathf.Pow(1 - k / 9, 2.4f)) : k < 19 ? -8 : k < 30 ? Mathf.Lerp(-8, 38, Mathf.Pow((k - 19) / 11, 2.2f)) : 99; trainPart.gameObject.SetActive(m < 90);
            float u = Mathf.Clamp((m + 36) / 18, 0, 3.999f); int n = (int)u; Area a = At("p_t" + n), b = At("p_t" + (n + 1)), z = At("p_t2"); trainPart.anchoredPosition = new Vector2((Mathf.Lerp(a.x0, b.x0, u - n) - z.x0) * Game.MapW, (Mathf.Lerp(a.y0, b.y0, u - n) - z.y0) * Game.MapH);
        }
        if (sparks.Count > 0)
        {
            float k = Mathf.Repeat(now, 3.4f) / 1.9f; int n = (int)(now / 3.4f); float x = .18f + .64f * Mathf.Repeat(n * .618f, 1), y = .80f + .09f * Mathf.Repeat(n * .381f, 1); var c = Color.HSVToRGB(Mathf.Repeat(n * .27f, 1), .45f, 1);
            foreach (var s in sparks) { float d = 1 - Mathf.Pow(1 - Mathf.Clamp01(k), 3); s.r.anchorMin = s.r.anchorMax = new Vector2(x, y); s.r.anchoredPosition = new Vector2(Mathf.Cos(s.turn), Mathf.Sin(s.turn)) * s.far * d + Vector2.down * 60 * k * k; s.i.color = k > 1 ? Color.clear : new Color(c.r, c.g, c.b, 1 - k * k); }
        }
    }
}

/// Warm light through an opening door. It covers the change from the town to the room.
public class DoorLight : MonoBehaviour
{
    public Action inside;
    Image light_; float t;
    void Awake() { light_ = Ui.Panel("Light", transform, new Color(1, .84f, .56f, 0)); light_.rectTransform.Fill(.46f, .30f, .54f, .66f); }
    void Update()
    {
        t += Mathf.Min(Time.deltaTime, .05f); float k = Mathf.Clamp01((t - .18f) / .42f), e = k * k;
        if (t < .75f) { light_.rectTransform.Fill(.46f - .46f * e, .30f - .30f * e, .54f + .46f * e, .66f + .34f * e); light_.color = new Color(1, .84f, .56f, Mathf.Clamp01(k * 2)); return; }
        if (inside != null) { var a = inside; inside = null; a(); transform.SetAsLastSibling(); return; }
        float o = 1 - (t - .75f) / .6f; light_.color = new Color(1, .84f, .56f, Mathf.Clamp01(o)); light_.raycastTarget = o > .3f; if (o <= 0) Destroy(gameObject);
    }
}
