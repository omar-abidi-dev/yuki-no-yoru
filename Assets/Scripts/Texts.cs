using System.Collections.Generic;

/// Every Japanese line in the game, in one place, for the native check.
public static partial class Texts
{
    public const string WalkTip = "床の矢印をタップすると、\nまわりを見まわせる。";
    public const string Title = "桜の写真館", SubTitle = "脱出ゲーム", Start = "はじめから", Continue = "つづきから";
    public const string Back = "もどる", Camera = "カメラ", Hint = "ヒント", Menu = "メニュー", Close = "とじる", Next = "つぎへ";
    public const string Hour = "時", Minute = "分", SoundOn = "音：オン", SoundOff = "音：オフ", PinsOn = "調べる場所を表示：オン", PinsOff = "調べる場所を表示：オフ";
    public const string Restart = "最初からやり直す", RestartSure = "本当にやり直す？";
    public const string Intro = "今日で店じまいする、古い写真館。\n\n受け取られなかった卒業写真が、\n一枚だけ残っているという。\n\n中に入ると、後ろで扉が閉まった。";
    public const string End1 = "カシャッ。\n\n写真の裏に、\n小さな字があった。", End2 = "「桜へ\n\n卒業おめでとう。\nいつでも帰っておいで。\n\n父より」", End3 = "それは、母の名前だった。\n\nこの写真館と、同じ名前。";
    public const string End4 = "入口の扉が開いた。\n外は、満開の桜だった。\n\nこの写真は、母に届けよう。", End5 = "おわり\n\n遊んでくれてありがとう。", ToTitle = "タイトルへ";
    public const string DrawerOpens = "カチッ。引き出しが開いた。", ClockOpens = "ボーン…。時計の下の小箱が開いた。";
    public const string ClockStopped = "時計は止まっている。\nぜんまいを巻く鍵がいるようだ。", ClockWound = "キリキリキリ。\n針が動かせるようになった。", ChartOpens = "カチャ。\n赤い箱が開いた。", ChartLook = "太陽、月、星のしるし。\n三つの数字を合わせるようだ。", ChartEmpty = "引き出しは、からっぽだ。";
    public const string LensFits = "レンズがぴったりはまった。\nカメラをのぞくと、昔の景色が見える。";
    public const string HatsOpen = "カチッ。板の裏から鍵が落ちてきた。", HatsWrong = "ちがうようだ。ボタンが元に戻った。";
    public const string PastTouch = "カメラの中の景色だ。さわることはできない。", LensMissing = "古いカメラ。レンズがない。";
    public const string DoorLocked = "写場の扉。鍵がかかっている。", CameraReady = "カメラの準備はできている。", ToReception = "受付へ", ToStudio = "写場へ", DoorOpens = "カチャリ。写場の扉が開いた。";
    public const string CrankMissing = "幕を巻く機械。ハンドルがない。", CrankFits = "ハンドルがぴったりはまった。\n回すと、背景の幕が変わりそうだ。", BackdropDone = "もう回さなくてよさそうだ。", Canvas = "絵の描かれた幕。横の機械で巻くようだ。";
    public const string TrunkOpens = "カチッ。トランクが開いた。", TrunkEmpty = "トランクの中は、もう空っぽだ。", StoolsOpen = "コトン。台の下の引き出しが開いた。", StoolsDone = "三つの椅子は、写真と同じ並びだ。", StoolPick = "入れかえる椅子をもう一つ選ぼう。";
    public const string LightsOpen = "ガチャン。暗室の鍵が外れた。", LightsDone = "照明は、昔と同じになっている。", DarkLocked = "暗室の扉。照明の配電盤とつながっているようだ。", DarkNotReady = "暗室に入る前に、必要なものがまだありそうだ。";
    public const string DarkOpens = "カチャリ。暗室の扉が開いた。", TooDark = "暗くて、よく見えない。", LampEmpty = "天井の明かり。電球がない。", LampOn = "赤い電球が、部屋を照らしている。", BulbFits = "赤い明かりがついた。\n壁に、光る印がうかび上がった。";
    public const string TraysReady = "薬品の準備ができた。\nフィルムを現像できそうだ。", TraysWrong = "順番がちがうようだ。最初からやり直そう。", TraysDone = "薬品の準備はできている。", TraysFirst = "その前に、薬品を使う順番を確かめよう。", TraysUsed = "薬品は、もう使いおわった。", Developed = "四枚の写真がうかび上がった。";
    public const string LineEmpty = "写真をかわかすひも。何もかかっていない。", LineTip = "写真をタップすると、裏返せる。", SafeOpens = "ガチャッ。金庫が開いた。", SafeEmpty = "金庫の中は、もう空っぽだ。", TilesOpen = "カチッ。壁の戸棚が開いた。", CabinetEmpty = "戸棚の中は、もう空っぽだ。";
    public const string Joined = "二つの写真が、ぴったり合わさった。", Framed = "写真が、写真立てにおさまった。\n最後に一枚、「カメラ」で撮ろう。", FrameDone = "桜の下の、親子の写真。\n最後に一枚、「カメラ」で撮ろう。";
    public const string WrongItem = "ここでは使えないようだ。";

    public static readonly Dictionary<string, string> Look = new Dictionary<string, string>
    {
        { "window", "外は、満開の桜だ。" }, { "bear", "くまのぬいぐるみ。\n泣いた子は、この子と写真をとった。" }, { "bench", "窓ぎわの長いす。\n日なたのにおいがする。" }, { "chart", "「せいくらべ」。\n太陽、月、星のしるしがある。" }, { "sofa", "待合のソファ。\n何人の人が、すわったのだろう。" }, { "photos", "古い家族の写真。\nみんな、少しきんちょうしている。" }, { "mirror", "写真をとる前に、\n身なりを直す鏡だ。" }, { "album", "ぶあつい写真帳が三冊。" }, { "box", ChartLook },
        { "entrance", "入口の扉は、開かない。\n外で、桜が散っている。" }, { "coat", "だれかのぼうしと、上着。" }, { "branch", "大きな花びんに、桜の枝。" }, { "name", "「さくら写真館」の看板だ。" },
        { "phone", "黒い電話。線はもうつながっていない。" },
        { "vase", "桜の枝がいけてある。だれが置いたのだろう。" },
        { "calendar", "三月三十一日。今日の日付だ。" },
        { "notice", "「閉店のお知らせ\n長い間ありがとうございました」" },
        { "stand", "からの写真立て。何かを飾るはずだったようだ。" },
        { "book", "受付帳。最後のページに\n「卒業写真 一枚 受け取りなし」とある。" },
        { "prices", "料金表。卒業記念 三百円。ずいぶん昔のものだ。" },
        { "enlarger", "写真を大きく焼きつける機械。ほこりをかぶっている。" },
        { "column", "石こうの柱。花びんの桜は、まだ新しい。" },
        { "hooks", "帽子かけ。一から四の番号がついている。" },
    };

    public static string Name(Item i) => i == Item.Wind ? "ぜんまいの鍵" : i == Item.Crank ? "ハンドル" : i == Item.Photo ? "古い写真" : i == Item.Lens ? "レンズ" : i == Item.Key ? "写場の鍵" : i == Item.Bulb ? "赤い電球" : i == Item.Film ? "フィルム" : i == Item.HalfA ? "写真の左半分" : i == Item.HalfB ? "写真の右半分" : i == Item.Negative ? "ネガ" : i == Item.Grad ? "卒業写真" : "";
    public static string About(Item i) => i == Item.Wind ? "古い時計のねじを巻く鍵。" : i == Item.Crank ? "何かを回すための金具。" : i == Item.Photo ? "裏に「閉店の時刻」と書いてある。" : i == Item.Lens ? "古いカメラのレンズ。" : i == Item.Key ? "「写場」の札がついている。" : i == Item.Bulb ? "写真の現像に使う、赤い電球。" : i == Item.Film ? "まだ現像されていないフィルム。" : i == Item.HalfA ? "制服の女の子が写っている。" : i == Item.HalfB ? "やさしそうな男の人が写っている。" : i == Item.Negative ? "ネガは、明るさが反対に写る。" : i == Item.Grad ? "桜の下で笑う、父と娘。" : "";
    public static string Got(Item i) => Name(i) + "を手に入れた。";

    /// Three steps: where to look, how to think, the answer with its reason.
    public static readonly string[][] Hints =
    {
        new[] { "カウンターの引き出しと、\n壁の三つの花を見比べよう。", "リボンの色と、引き出しの印の色が同じ。\n花びらの数を数えてみよう。", "赤は5枚、青は8枚、黄は6枚。\n答えは「586」。" },
        new[] { "壁の時計は止まっている。\nねじを巻く鍵をさがそう。", "右の壁の台に、赤い箱がある。\n左の壁の「せいくらべ」で、\nしるしの高さを見よう。", "太陽6、月9、星4。\n箱を694にして、鍵を取る。\n鍵を選んで、時計をタップする。" },
        new[] { "引き出しに入っていた古い写真を見よう。", "写真の裏には「閉店の時刻」とある。\n壁の時計を同じ時刻に合わせよう。", "写真の時計は5時30分。\n短い針を5と6の間、長い針を6に合わせる。" },
        new[] { "時計の下の小箱と、\n窓ぎわのカメラを調べよう。", "カメラには足りない部品がある。\n持ち物を選んでから、カメラをタップしよう。", "小箱のレンズを取り、レンズを選んで、\nカメラの丸い穴をタップする。" },
        new[] { "「カメラ」を押して、\n右の壁の帽子かけを見よう。", "昔の帽子は一から四の順に並んでいる。\n扉の左のボタンを、同じ順に押そう。", "一：シルクハット、二：山高帽、\n三：麦わら帽子、四：ベレー帽。\n上から「2番目、4番目、\n1番目、3番目」の順に押す。" },
        new[] { "鍵の札に書いてある文字を見よう。", "「写場」と書かれた扉がある。\n鍵を選んでから、扉をタップしよう。", "鍵を選んで、右の扉をタップする。" },
        new[] { "写場の大きな幕と、左の機械を調べよう。", "機械にはハンドルが足りない。\n受付の引き出しにあったハンドルを使おう。", "ハンドルを選んで機械をタップする。\n機械を何度かタップして、\n鳥のいる春の絵にする。" },
        new[] { "春の絵にいる四羽の鳥と、\nトランクを見比べよう。", "鳥には一から四の番号がある。\nそれぞれ、どちらへ飛んでいるだろう。", "一：右、二：上、三：左、四：上。\n矢印を合わせて、中の赤い電球を取る。" },
        new[] { "三つの椅子と、壁の家族写真を比べよう。", "写真の椅子は、高さがちがう。\n椅子を二つタップすると、場所が入れかわる。", "左から「中・低・高」の順に並べる。\n台の引き出しからフィルムを取る。" },
        new[] { "「カメラ」を押し、天井の照明を見よう。", "昔は、いくつかの照明がついていた。\n右の壁のスイッチを同じ番号だけ入れよう。", "一、三、四を上げて、二と五は下げる。" },
        new[] { "暗室の鍵はもう外れている。", "右の奥の扉をタップしよう。", "「暗室」の札がある扉をタップする。" },
        new[] { "天井の明かりを調べよう。", "明かりには電球がない。\nトランクにあった赤い電球を使おう。", "赤い電球を選んで、\n天井の明かりをタップする。" },
        new[] { "壁で光る三つの印を見よう。", "矢印は、薬品を使う順番だ。\n三つの皿の札にも、同じ印がある。", "丸、三角、四角の順。\n皿は「真ん中、右、左」の順にタップする。" },
        new[] { "薬品の準備はできた。持ち物を見よう。", "写場で見つけたフィルムを現像しよう。", "フィルムを選んで、三つの皿をタップする。" },
        new[] { "ひもにかかった四枚の写真と、\n金庫を調べよう。", "写真をタップすると、裏に数字がある。\n窓の外の木は、少しずつ大きくなっている。", "木が小さい順に「3、9、7、1」。\n金庫に入れて、中の二つを取る。" },
        new[] { "金庫にあったネガと、\n壁の戸棚を見比べよう。", "ネガは、明るさが反対に写る。\nネガで暗いところを、明るくしよう。", "四つの角と真ん中の、五枚を明るくする。\n戸棚から写真の右半分を取る。" },
        new[] { "写真の半分が二つある。", "持ち物の片方を選んで、\nもう片方をタップしよう。\n写真を飾る場所は、受付にある。", "合わさった卒業写真を選び、\n受付の「からの写真立て」をタップする。" },
        new[] { "最後に、記念の一枚を撮ろう。", "受付で「カメラ」を押そう。", "受付にもどって、右下の「カメラ」を押す。" },
    };
}
