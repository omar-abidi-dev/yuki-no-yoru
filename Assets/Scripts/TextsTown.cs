/// Every Japanese line of the town.
public static partial class Texts
{
    public const string TownTip = "指でスライドして、町を見てみよう。\n入りたい建物を、タップしよう。", Enter = "入る", Leave = "もどる", SoonTag = "もうすぐ", SoonAbout = "ただいま、準備中です。\n次の更新で、開く予定です。", Album = "アルバム", AlbumHead = "町のアルバム", FoundIt = "見つけた！", NewGift = "町のおくりもの", AllGifts = "おくりものが、全部そろった！", HiddenYet = "今日のかくれものは、まだ見つかっていない。", HiddenDone = "今日のかくれものは、見つけた！", Lights = "明かりが、ともった！", Nice = "やった！", GiftHead = "おくりもの", ThingHead = "かくれもの";
    public static readonly string[] Thing = { "白いねこ", "赤いてぶくろ", "雪うさぎ", "だるま", "折りづる", "鈴", "手まり", "てるてる坊主" };
    public static readonly string[] ThingAbout = { "「にゃあ」と鳴いて、また歩いて行った。", "だれかの落とし物。かたほうだけ。", "南天の赤い目が、こちらを見ている。", "ころんでも、すぐに起き上がる。", "そっと開くと、もとの形にもどらない気がした。", "ふると、冬の音がした。", "色とりどりの糸が、きれいにまかれている。", "明日も、いい夜になりますように。" };
    public static string Gift(string id)
    {
        switch (id)
        {
            case "yuki": return "大きな雪だるま"; case "bench": return "坂の上のベンチ"; case "post": return "赤いポスト"; case "tree": return "小さな光の木"; case "kamakura": return "かまくら"; case "strings": return "色とりどりの明かり";
            case "ramen": return "らーめんの屋台"; case "boat": return "川の小舟"; case "terrace": return "星のかざり"; case "icestar": return "氷の星"; case "balloon": return "夜空の気球"; default: return "冬の花火";
        }
    }
    public static string GiftCame(string id) => Gift(id) + "が、\n町にふえた。";
    public static string NextGift(int days) => "あと" + days + "日あそぶと、町に何かがふえる。";
    public static string DaysPlayed(int n) => "あそんだ日　" + n + "日";
    public static string Times(int n) => n + "回";
}
