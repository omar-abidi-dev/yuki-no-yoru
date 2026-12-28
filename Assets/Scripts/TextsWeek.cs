using System.Collections.Generic;
using System.Linq;

/// Every Japanese line of the weekly small room.
public static partial class Texts
{
    public const string WeekTag = "今週の小部屋", WeekTitle = "からくり小屋", WeekEmpty = "もう、からっぽだ。", WeekDoor = "番号のかぎが、かかっている。", WeekNotHere = "今週のしかけは、ここではないようだ。", WeekWait = "手がかりが、まだ足りない。", WeekOpens = "カチャッ。\n引き出しが開いた。", WeekWrong = "順番がちがうようだ。", WeekOut = "カチャリ。\nドアが開いた。";
    public const string WeekEnd1 = "ドアの内がわに、\n小さな手紙が\nはさんであった。", WeekEnd3 = "手紙をポケットに入れて、\n町へもどろう。\n\n月曜日になると、\nこの小屋のしかけは、\nまた新しくなる。\n\nおわり";
    public static string WeekAbout(string who) => "月曜日ごとに、しかけが変わる。\n今週の先客は、" + who + "。";
    public static string WeekCleared(int days) => "今週は、クリア！\n次の小部屋まで、あと" + days + "日。";
    public static string WeekIntro(string who, string note) => "町はずれの、からくり小屋。\n月曜日ごとに、\n中のしかけが変わるという。\n\n今週は、" + who + "が\n先に来ていたようだ。\n\n「" + note + "」\n\n中に入ると、\nドアのかぎが閉まった。";
    public static string WeekCount(int n) => "小部屋　" + n + "回";
    public static readonly string[] WeekLetters = { "春夏秋冬", "花鳥風月", "東西南北", "松竹梅桜", "山川森海", "犬猫鳥魚", "赤青黄緑", "朝昼夕夜" };

    public static readonly Dictionary<string, (string name, string about)> WeekItem = new Dictionary<string, (string, string)>
    {
        { "key", ("金色のかぎ", "小さな戸だなの、かぎのようだ。") }, { "chalk", ("チョーク", "白と黄色のチョーク。") }, { "pic", ("小さな絵", "木のがくに入った絵。") }, { "ribbon", ("リボン", "くるくると、まいてある。") },
        { "match", ("マッチ", "火をつけられる。") }, { "cloth", ("やわらかい布", "くもりを、ふき取れそうだ。") }, { "hands", ("時計の針", "長い針と、短い針。") }, { "page", ("カレンダーの紙", "一か月ぶんの紙だ。") },
    };
    public static readonly Dictionary<string, string> WeekPlace = new Dictionary<string, string> { { "shelf", "戸だな" }, { "board", "黒板" }, { "frames", "かべの絵" }, { "ribbons", "リボンの棒" }, { "lantern", "ちょうちん" }, { "mirror", "かがみ" }, { "clock", "時計" }, { "cal", "カレンダー" } };
    /// The place has no part in this week's room.
    public static readonly Dictionary<string, string> WeekQuiet = new Dictionary<string, string> { { "shelf", "かわいい小物が、ならんでいる。" }, { "board", "チョークの字で、\nあいさつが書いてある。" }, { "frames", "小物の絵が、かざってある。" }, { "ribbons", "リボンをかける棒だ。" }, { "lantern", "ちょうちんの明かりが、\nあたたかい。" }, { "mirror", "きれいにみがいた、かがみだ。" }, { "clock", "今の時刻を、さしている。" }, { "cal", "今月のカレンダーだ。" } };
    public static readonly Dictionary<string, string> WeekBroken = new Dictionary<string, string> { { "shelf", "戸だなには、\nかぎがかかっている。" }, { "board", "字を消したあとがある。\nこすれば、読めるかもしれない。" }, { "frames", "がくが一つ、空いている。\n絵が、一枚足りない。" }, { "ribbons", "リボンが、一本足りない。" }, { "lantern", "明かりが消えていて、\n字が読めない。" }, { "mirror", "かがみが、\nまっ白にくもっている。" }, { "clock", "時計に、針がない。" }, { "cal", "カレンダーの紙が、\nなくなっている。" } };
    public static readonly Dictionary<string, string> WeekFixed = new Dictionary<string, string> { { "shelf", "カチッ。\n戸だなが開いた。" }, { "board", "チョークで軽くこすると、\n消えた字が浮かび上がった。" }, { "frames", "空いていたがくに、\n絵がぴったりおさまった。" }, { "ribbons", "足りなかったリボンを、\n棒にかけた。" }, { "lantern", "ちょうちんに火がともり、\n字が浮かび上がった。" }, { "mirror", "くもりをふくと、\n赤い字が出てきた。" }, { "clock", "針をつけると、\nひとりでに動いて、止まった。" }, { "cal", "紙をかけると、\n赤い丸が二つあった。" } };
    public static readonly Dictionary<string, string> WeekClue = new Dictionary<string, string> { { "shelf", "同じ小物が、\nいくつかずつならんでいる。" }, { "board", "小物の絵の、足し算だ。" }, { "frames", "絵の下に、\n点がならんでいる。" }, { "ribbons", "リボンの長さが、\n一本ずつちがう。" }, { "lantern", "ちょうちんに、\n一字ずつ書いてある。" }, { "mirror", "上から順に、\n四つの字がある。" }, { "clock", "時計は、\nこの時刻で止まっている。" }, { "cal", "二つの日に、\n赤い丸がついている。" } };
    static string Rule_(WeekPlan p) => p.clue["cab"] == "frames" ? (p.up ? "点の少ない順" : "点の多い順") : p.up ? "リボンの短い順" : "リボンの長い順";
    public static string WeekSign(WeekPlan p, string box)
    {
        switch (box)
        {
            case "chest": return p.clue[box] == "shelf" ? "「戸だなの小物は、いくつ？」\nと書いてある。" : "「黒板の小物は、いくつ？」\nと書いてある。";
            case "cab": return "「" + Rule_(p) + "」\nと書いてある。";
            case "trunk": return p.clue[box] == "lantern" ? "「ちょうちんの字、左から」\nと書いてある。" : "「かがみの字、上から」\nと書いてある。";
            default: return p.clue["door"] == "clock" ? "「時計の時刻、午前」\nと書いてある。" : "「赤い丸の日を、早い方から」\nと書いてある。";
        }
    }

    public static string WeekUse1(string item) => item + "を、\n使える場所がある。";
    public static readonly Dictionary<string, string> WeekUse2 = new Dictionary<string, string> { { "shelf", "かべの戸だなに、\nかぎ穴がある。" }, { "board", "黒板に、\n字を消したあとがある。" }, { "frames", "ドアの左のかべに、\n空いたがくがある。" }, { "ribbons", "ドアの右の棒に、\nリボンが足りない。" }, { "lantern", "ドアの上のちょうちんが、\n消えている。" }, { "mirror", "作業台の上のかがみが、\nくもっている。" }, { "clock", "かべの時計に、針がない。" }, { "cal", "ドアの左のカレンダーに、\n紙がない。" } };
    public static readonly Dictionary<string, string> WeekSolve1 = new Dictionary<string, string> { { "chest", "作業台の、赤い箱を調べよう。\n三つの小物の絵がある。" }, { "cab", "作業台の、青い箱を調べよう。\n小物のボタンが四つある。" }, { "trunk", "ドアの右の、緑の箱を調べよう。\n四つの字を合わせるようだ。" }, { "door", "ドアの右に、\n四けたのかぎがある。" } };
    public static readonly Dictionary<string, string> WeekSolve2 = new Dictionary<string, string> { { "shelf", "戸だなの中の小物を、\n種類ごとに数えよう。" }, { "board", "黒板を見よう。\n同じ小物どうしの足し算から、\n考えよう。" }, { "frames", "ドアの左の、\n四枚の絵の点を数えよう。" }, { "ribbons", "ドアの右の、\n四本のリボンの長さを\n比べよう。" }, { "lantern", "ちょうちんの字を、\n左から順に読もう。" }, { "mirror", "かがみの字を、\n上から順に読もう。" }, { "clock", "時計の時刻を、\n「時」と「分」で二けたずつ。" }, { "cal", "カレンダーの赤い丸の日を、\n早い方から二けたずつ。" } };
    public static string WeekAnswer(WeekPlan p, string box)
    {
        switch (box)
        {
            case "chest": return "赤い箱を、左から\n「" + string.Concat(p.count) + "」にする。";
            case "cab": return "青い箱のボタンを、この順に押す。\n" + string.Join("、\n", Weekly.Order(p).Select((x, i) => (i, Thing[x])).GroupBy(x => x.i / 2).Select(g => string.Join("、", g.Select(x => x.Item2)))) + "。";
            case "trunk": return "緑の箱を、左から\n「" + string.Concat(p.word.Select(i => p.faces[i])) + "」にする。";
            default: return "ドアの番号を\n「" + string.Concat(p.code) + "」にする。";
        }
    }

    /// One visitor for each week of the year, January to December, in the order of Who: the note on the bench and the letter at the end.
    public static readonly (string, string)[] WeekNotes =
    {
        ("年のはじめに、\n頭の体操をしたよ。", "今年もよろしくね。\n小さな楽しみを、\n一つずつ数えていこう。"),
        ("初荷の帰りに、\n少しだけ寄り道だ。", "遠回りした道に、\nいい景色があった。\n今度、教えるよ。"),
        ("夜勤の前に、\n寄ってみました。", "うまくいかない日は、\n温かい物を飲んで、\n早くねてくださいね。"),
        ("テスト勉強の、\n息ぬきです！", "わからない問題は、\n後回しでもいいって、\nここで覚えました。"),
        ("床が鳴るから、\n直しに来た。", "古い家ほど、\n音でしゃべる。\nよく聞いてやってくれ。"),
        ("雪の音を、\nかきに来ました。", "雪の音は、\n文字にすると消えます。\nだから、余白にしました。"),
        ("ひみつきちに、\nしたいです。", "雪だるまの名前は、\n「ゆき」にしました。\nとけても、友だちです。"),
        ("梅の枝を、\n一本持ってきたよ。", "あの人は、\n梅がいちばん好きでね。\n今年も、咲いたよ。"),
        ("荷物が一つ、\nここあてだった。", "差出人の名前は、\nなかったよ。\nでも、いい字だった。"),
        ("ひなあられを、\n持ってきました。", "病院の窓にも、\n小さなおひなさまを\nかざりました。"),
        ("卒業する先輩に、\n何をおくろうかな。", "さよならじゃなくて、\n「またね」って、\n書くことにしました。"),
        ("新しい木の、\nいいにおいがする。", "木は、切られてからも\n生きている。\nだから、すき間を少し残す。"),
        ("春の色を、\nさがしています。", "黄色から始まる春と、\nうす紅から始まる春。\nあなたは、どちら？"),
        ("新しいクラスに、\nなりました。", "となりの席の子も、\nなぞなぞがすきでした。\n今度、つれて来ます。"),
        ("桜の下で、\nおべんとうを食べたよ。", "一人でも、\n二人ぶん作ってしまう。\nくせは、なおらないね。"),
        ("道の桜が、\n荷台にのってきた。", "花びらも一枚、\nとどけ物のうちさ。\nここに置いていくよ。"),
        ("新人さんに、\nここを教えました。", "「大丈夫」は、\n自分に言ってもいい\n言葉だそうです。"),
        ("連休なのに、\n雨でした。", "雨の音を聞きながら、\nここで本を読みました。\nいい休みでした。"),
        ("こいのぼりの、\n柱を立ててきた。", "風がない日は、\n待てばいい。\n急いでも、泳がない。"),
        ("新緑の色が、\n足りません。", "緑の絵の具を、\n三本使いました。\n森は、よくばりです。"),
        ("遠足のおやつを、\nえらんでいます。", "三百円ぴったりに\nなりました！\nあめは、一つあげます。"),
        ("あじさいが、\n色を変えはじめたよ。", "毎日同じに見えても、\n少しずつ変わっている。\n人も、花もね。"),
        ("雨の日の荷物は、\nだいて運ぶんだ。", "ぬらさなかったのが、\n今日のじまん。\n小さいじまんで、いい。"),
        ("かさを、\nわすれて帰りました。", "かしてくれた人に、\nお礼が言えました。\n雨も、悪くないですね。"),
        ("部活の帰りに、\n来ました。", "負けた日のことを、\nだれかに話せたら、\n半分になりました。"),
        ("短冊を、\n一まいもらうよ。", "願いごとは、\n「みんな元気で」。\n長く生きると、これになる。"),
        ("暑い！\n冷たい物をくれ。", "日かげを知っているのが、\nいい配達だ。\n三丁目の木の下が一番。"),
        ("星が、\nよく見える夜です。", "「おやすみなさい」と\n言って回る仕事が、\n私は好きです。"),
        ("夏休みの宿題、\nまだです。", "自由研究は、\nこの小屋のしかけに\nします。ないしょです。"),
        ("風鈴を、\nかけに来た。", "音がすると、\n風が見える。\nいい道具だよ。"),
        ("花火の絵が、\nうまくかけません。", "消えた後の空を\nかいてみました。\nそれが、花火でした。"),
        ("せみのぬけがらを、\n見つけました。", "七年も土の中に\nいたんだって。\nぼくの年と、同じです。"),
        ("お盆のだんごを、\n作りすぎたよ。", "帰ってくる人の分は、\n少し甘くしておく。\nそれだけのことさ。"),
        ("ふるさとから、\nすいかがとどいた。", "重い荷物ほど、\nわけると軽くなる。\n半分、置いていくよ。"),
        ("夏の終わりの、\n風がふきました。", "日記を一行だけ、\n書いてみませんか。\n「風がすずしい」とか。"),
        ("二学期が、\n始まりました。", "かみを切ったら、\nだれも気づきません。\nここにだけ、書きます。"),
        ("台風の前に、\n戸を見に来た。", "備えておいて、\n何も起きない。\nそれが、いい仕事だ。"),
        ("月を、\nかりに来ました。", "まん丸の月は、\nかくのがむずかしい。\n少しへこんだ方が、月です。"),
        ("だんごを、\n十五こ数えました。", "うさぎは、\n見えませんでした。\nでも、いると思います。"),
        ("おはぎを、\nお皿にのせておくね。", "春はぼたもち、\n秋はおはぎ。\n同じ物でも、季節で名が変わる。"),
        ("いなかの道は、\n金色だったよ。", "稲のにおいの中を\n走ると、\n子どものころにもどる。"),
        ("金木犀が、\nかおっています。", "かおりで思い出す人が、\n一人いるのは、\nしあわせなことです。"),
        ("文化祭の、\n準備中です。", "全員でぬった看板、\n少し曲がっています。\nでも、最高です。"),
        ("そろそろ、\nまきを割る季節だ。", "一年かわかした木は、\nよく燃える。\n待つのも、仕事のうち。"),
        ("落ち葉を、\n本にはさみました。", "赤い葉を一枚、\nあなたにも。\n今日という、しおりです。"),
        ("どんぐりの、\nこまを作りました。", "いちばん長く回ったのは、\n少しまがった\nどんぐりでした。"),
        ("柿をほしたよ。\n甘くなるまで待つんだ。", "しぶい柿も、\n待てば甘くなる。\nあわてなくて、いいのよ。"),
        ("年末は、\n荷物の山だ。", "一つ一つに、\nだれかの顔がある。\nそう思うと、軽いもんさ。"),
        ("手ぶくろを、\nあみはじめました。", "片方だけでも、\n温かいですよ。\nもう片方は、来週。"),
        ("初雪、\n見ましたか？", "いちばんに知らせたい\n人がいるって、\n雪の日に気づきました。"),
        ("年の終わりに、\n戸をみがきに来た。", "一年間、\nよく開いて、よく閉まった。\nえらい戸だ。"),
        ("今年さいごの、\n一ページです。", "物語は終わっても、\n読んだ人の中で続きます。\nよいお年を。"),
    };
}
