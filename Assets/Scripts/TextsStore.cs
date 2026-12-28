using System.Collections.Generic;

/// Japanese lines of the snowy convenience store.
public static partial class Texts
{
    public const string StoreIntro = "雪の夜。\n子どものころ通った\nコンビニが、今夜で店をとじる。\n\n中に入ると、だれもいない。\n後ろで、自動ドアが止まった。\n\nレジから、一枚のレシートが\nゆっくりと出てきた。";
    public const string AtmWrong = "「番号がちがいます」と出た。", AtmOpens = "コトン。\n取り出し口に、500円玉が落ちてきた。", AtmEmpty = "取り出し口は、からっぽだ。", AtmDone = "もう使えないようだ。";
    public const string NoCard = "番号が入らない。\n先に、カードを入れるようだ。", CardIn = "カードを入れた。\nこれで、番号を押せそうだ。", BoxEmpty = "引き出しは、からっぽだ。", SeasonWrong = "順番がちがうようだ。", SeasonOpen = "カチリ。\n緑の箱が開いた。";
    public const string NoCoin = "500円玉がいるようだ。", CoinIn = "500円玉を入れた。\nハンドルを回せそうだ。", Turned = "ガチャン。\nカプセルが出てきた。", Again1 = "もう出てこない。", OutletEmpty = "取り出し口は、からっぽだ。", TurnFirst = "ハンドルを回してみよう。";
    public const string FreezerLocked = "鍵がかかっている。\n鍵のそばに、雪のしるし。", FreezerOpens = "カチリ。\nフタが開いた。", FreezerEmpty = "アイスがたくさん入っている。";
    public const string PotWarm = "おでんのつゆは、あつあつだ。\nここだけ、具が入っていない。", Melted = "氷がとけて、鍵が出てきた。", PotEmpty = "おいしそうな、つゆのにおい。";
    public const string MonitorOff = "古い防犯カメラの画面。\n鍵で電源を入れるようだ。", MonitorOns = "十年前の今日の、店の中だ。\n壁の絵が、今とちがう。", MonitorTip = "店の壁に、おでんの絵が見える。";
    public const string DoorShut = "開かない。\n取っ手の上に、四つのボタン。", SignsWrong = "ブー。\n順番がちがうようだ。", SignsOpen = "カチャ。\nドアが開いた。";
    public const string StoreEnd1 = "レシートの四本は、\n十年前、友だちと飲んだ\nあの夜の飲みものだった。", StoreEnd2 = "温かい肉まんを、ひとくち。\n\n遠くで、自動ドアの開く音がした。", StoreEnd3 = "「おかえりなさい」\n\n雪の夜の、小さなあかり。\nわすれない。\n\n雪の夜のコンビニ　おわり";

    public static readonly string[] Shelf = { "", "天然水", "ほうじ茶", "ぶどう", "ミルクティー", "緑茶", "サイダー", "みかん", "コーヒー", "レモン" };
    public static readonly Dictionary<string, string> StoreLook = new Dictionary<string, string>
    {
        { "window", "外は、しずかに雪がふっている。" }, { "snack", "なつかしいお菓子がならんでいる。" }, { "clock", "7時20分。\nレシートの時刻と同じだ。" }, { "cat", "まねきねこ。\n今夜も手をふっている。" },
        { "mags", "春、夏、秋、冬の雑誌。\n表紙に、動物の絵がある。" }, { "shelf", "なつかしい雑誌がならんでいる。\n子どものころ、よく立ち読みした。" }, { "plant", "小さな鉢植え。\nちゃんと水をもらっている。" }, { "coffee", "コーヒーの機械。\nいいかおりが残っている。" }, { "cups", "カップと、おさとう。" }, { "goods", "カップめんと、お菓子。\n最後の夜も、きれいにならんでいる。" }, { "box", "「春、夏、秋、冬」とある。\n四つの動物のボタンだ。" },
        { "doors", "自動ドアは、動かない。\n外で、雪だるまが待っている。" }, { "basket", "買いものかご。\nきちんと重ねてある。" }, { "umb", "だれかがわすれた傘だ。" }, { "oden_p", "「おでん始めました」" }, { "snow_p", "「雪の日も営業中」" },
        { "board", "おでんの絵の上に、\n閉店のお知らせがはってある。" }, { "receipt", "十年前の日付のレシートだ。" }, { "oden", "おでんが、ゆげを立てている。" }, { "gacha", "「雪の夜のお守り　一回500円」" },
    };
    public static string Name(StoreItem i) => i == StoreItem.Card ? "ともしびマートのカード" : i == StoreItem.Coin ? "500円玉" : i == StoreItem.FKey ? "雪のしるしの鍵" : i == StoreItem.Ice ? "氷のかたまり" : "電源の鍵";
    public static string About(StoreItem i) => i == StoreItem.Card ? "ATMで使えそうだ。" : i == StoreItem.Coin ? "ATMから出てきた。" : i == StoreItem.FKey ? "カプセルに入っていた。" : i == StoreItem.Ice ? "中に、鍵がとじこめられている。" : "札に「電源」と書いてある。";
    public static readonly string[][] StoreHints =
    {
        new[] { "ATMを使うには、\nカードがいるようだ。\n店の中をさがそう。", "右の台に、緑の箱がある。\n左の雑誌の表紙を、\n季節の順に見よう。", "うさぎ、鳥、くま、ねこの順に押す。\nカードを取り、カードを選んで\nATMをタップする。" },
        new[] { "カウンターのレシートと、\n冷蔵庫の飲みものを見くらべよう。", "レシートの四本は、\nどの番号の棚にあるだろう。\nATMに四けたの番号を入れよう。", "ぶどう3、緑茶5、コーヒー8、天然水1。\nATMに「3581」と入れて、\n500円玉を取る。" },
        new[] { "500円玉が使えるものをさがそう。", "左の赤いカプセルの機械に、\n「一回500円」と書いてある。", "500円玉を選んで、機械の\nコイン入れをタップ。ハンドルを回し、\n下のカプセルを取る。" },
        new[] { "鍵の札に、しるしがある。", "雪のしるしは、窓の下の\nアイスの冷凍庫にもある。", "鍵を選んで冷凍庫の鍵穴をタップ。\n中の氷のかたまりを取る。" },
        new[] { "氷の中に鍵が見える。\nとかせるところはないだろうか。", "カウンターのおでんは、あつあつだ。", "氷を選んで、おでんの\n具のないところをタップ。\n出てきた鍵を取る。" },
        new[] { "鍵の札に「電源」とある。", "ATMの上の、古い画面を見よう。", "鍵を選んで、画面の下の\n鍵穴をタップする。" },
        new[] { "十年前の映像に、おでんの絵がある。\nドアのボタンと見くらべよう。", "絵には「上から順に」とある。\nくしの上から順に、同じ形を押そう。", "三角、たまご、四角、丸の順に押す。" },
        new[] { "開いたドアの奥を見よう。", "奥のつくえに、手紙がある。", "ドアをタップして、手紙を読む。" },
        new[] { "", "", "" },
    };
}
