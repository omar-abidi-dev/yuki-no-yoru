using System.Collections.Generic;

/// The stories told in one room. To add a story: write it here and put its pictures (id_view.png, tale_id_data.json) in Resources/Rooms.
public static class Tales
{
    static readonly string[] Numbers = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
    public static readonly List<Tale> All = new List<Tale> { Bus(), Planet(), Train(), Cafe(), Festival(), Inn() };

    // ---------------------------------------------------------------- the bus stop in the snow
    static Tale Bus()
    {
        var t = new Tale
        {
            id = "bs", title = "雪のバス停", about = "来ないはずの最終バスを、\n小さな待合所で待つ。", endView = "bus", walls = new[] { "main", "right", "back", "left" },
            intro = "大雪で、最終バスは\nもう来ないという。\n\n待合所のベンチに、\n赤い手ぶくろが片方だけ。\n\n子どものころ、ここで\nなくした手ぶくろに似ている。",
            ends = new[] { "「お待たせしました」\n\n運転手さんが、ぼうしを上げた。\n「ずっと、二つそろうのを\n待っていたんですよ」", "バスの中は、あたたかい。\n\nとなりの席には、\nあの日の友だちが\nすわっている気がした。", "窓の外で、雪がやんだ。\n\n灯台の明かりが、\nゆっくりと近づいてくる。\n\nおわり" },
        };
        t.View("main", "door", "window", "map", "bench", "clock", "times", "ticket", "note", "stove", "signal", "locker", "lost");
        t.View("map", "map"); t.View("note", "note"); t.View("locker", "locker", "d0", "d1", "d2"); t.View("lockerin", "match"); t.View("stove", "stove"); t.View("window", "window"); t.View("lost", "b0", "b1", "b2", "b3"); t.View("lostin", "key");
        t.View("clock", "clock", "hole"); t.View("times", "times"); t.View("ticket", "ticket", "t0", "t1", "t2"); t.View("ticketin", "glove"); t.View("bench", "spot"); t.View("signal", "signal", "s0", "s1"); t.View("bus");
        t.View("left", "poster", "dolls", "box"); t.View("right", "kettle", "sign", "fuse"); t.View("back", "glass", "men"); t.View("men"); t.View("box", "box", "c0", "c1", "c2"); t.View("boxin", "fuse"); t.View("fuse", "fuse", "gap");
        t.Item("match", "マッチ", "火をつけられる。"); t.Item("fuse", "ヒューズ", "電気の箱の部品だ。"); t.Item("key", "ぜんまいの鍵", "丸い穴に入りそうだ。"); t.Item("glove", "赤い手ぶくろ", "白いハートが二つ。右手用だ。");
        foreach (var v in new[] { "map", "bench", "times", "note", "stove", "signal", "window", "clock" }) t.Go(v, v);
        t.Go("locker", "locker", null, "!locker_open"); t.Go("locker", "lockerin", null, "locker_open"); t.Go("lost", "lost", null, "!lost_open"); t.Go("lost", "lostin", null, "lost_open"); t.Go("ticket", "ticket", null, "!ticket_open"); t.Go("ticket", "ticketin", null, "ticket_open");
        t.Look("main", "door", "外は大雪だ。\n今は出られない。", "!bus_here"); t.Go("door", "bus", null, "bus_here");
        t.Look("map", "map", "停留所に、番号がついている。"); t.Look("note", "note", "だれかが書いた、三行の文。"); t.Look("times", "times", "時刻と、行き先と、便の番号。"); t.Look("window", "window", "ガラスは、つめたくすんでいる。", "!fire"); t.Look("window", "window", "くもったガラスに、\n子どもの指の絵が浮かんだ。", "fire");
        t.Look("locker", "locker", "三つの数字で開くようだ。"); t.Look("ticket", "ticket", "「きっぷ・便番号」と書いてある。"); t.Look("signal", "signal", "バスへの合図。\n四回押すようだ。", "!bus_here"); t.Look("signal", "signal", "バスはもう来ている。", "bus_here"); t.Look("clock", "clock", "二時十分で止まっている。", "!clock_on"); t.Look("clock", "clock", "八時四十五分。\n時計が動きだした。", "clock_on"); t.Look("clock", "hole", "ねじを巻く穴だ。", "!clock_on");
        t.Dials("locker", "locker", "d", Numbers, new[] { 3, 5, 2 }, "locker_open", "カチャ。\nロッカーが開いた。", "lockerin"); t.Take("lockerin", "match", "match");
        t.Use("stove", "stove", "match", "fire", "ストーブに火がついた。\n部屋があたたまり、\n窓がくもってきた。"); t.Look("stove", "stove", "まきは入っている。\n火をつけるものがいる。", "!fire"); t.Look("stove", "stove", "ぱちぱちと、いい音がする。", "fire");
        t.Buttons("lost", "lost", "b", new[] { 3, 0, 2, 1 }, "lost_open", "カチリ。\nわすれものの箱が開いた。", "順番がちがうようだ。", "lostin"); t.Take("lostin", "key", "key");
        t.Use("clock", "hole", "key", "clock_on", "ぜんまいを巻いた。\n針が八時四十五分をさした。"); t.Use("clock", "clock", "key", "clock_on", "ぜんまいを巻いた。\n針が八時四十五分をさした。");
        t.Dials("ticket", "ticket", "t", Numbers, new[] { 2, 7, 4 }, "ticket_open", "カタン。\n箱が開いた。", "ticketin"); t.Take("ticketin", "glove", "glove");
        t.Use("bench", "spot", "glove", "pair", "手ぶくろが二つそろった。\nハートの場所が、左右でちがう。"); t.Look("bench", "spot", "左手の手ぶくろ。\n白いハートが二つある。", "!pair"); t.Look("bench", "spot", "上から順に見ると、\nハートは右、左……", "pair");
        t.Buttons("signal", "signal", "s", new[] { 1, 0, 0, 1 }, "bus_here", "遠くで、クラクションが鳴った。\nバスが来た！", "返事がない。\n押す順番がちがうようだ。", "main", 2, "pair power"); foreach (var b in new[] { "s0", "s1" }) { t.Look("signal", b, "音がしない。\n電気が来ていないようだ。", "!power"); t.Look("signal", b, "返事がない。\nまだ、何かが足りないようだ。", "power !pair"); }
        t.Go("men", "men", "大、中、小の雪だるま。\nおなかのボタンの数が、\nそれぞれちがう。", null, "back"); t.Go("fuse", "fuse", from: "right"); t.Go("box", "box", null, "!box_open", "left"); t.Go("box", "boxin", null, "box_open", "left");
        t.Look("left", "poster", "海の灯台のポスター。\nバスの終点の町だ。"); t.Look("left", "dolls", "小さな人形たち。\nだれかが、おいていったのだろう。"); t.Look("right", "kettle", "古いやかん。\nお茶をいれてくれたのは、\nだれだったのだろう。"); t.Look("right", "sign", "「火のしまつは、\nさいごの人が、かならず」"); t.Look("back", "glass", "ガラス戸の外は、一面の雪。\n雪だるまが、こちらを見ている。");
        t.Look("box", "box", "大、中、小の雪だるまの絵。\n数字を合わせるようだ。"); t.Dials("box", "box", "c", Numbers, new[] { 2, 4, 3 }, "box_open", "コトン。\n箱の引き出しが開いた。", "boxin"); t.Take("boxin", "fuse", "fuse");
        foreach (var spot in new[] { "gap", "fuse" }) t.Use("fuse", spot, "fuse", "power", "カチッ。\n合図の電気がついた。"); foreach (var spot in new[] { "gap", "fuse" }) { t.Look("fuse", spot, "「合図の電気」とある。\nヒューズが一本、ない。", "!power"); t.Look("fuse", spot, "緑の明かりがついている。", "power"); }
        t.Layer("boxin_none", "got_fuse"); t.Layer("fuse_on", "power"); t.Layer("right_on", "power");
        t.Layer("main_fire", "fire"); t.Layer("main_fog", "fire"); t.Layer("main_clock", "clock_on"); t.Layer("main_bus", "bus_here"); t.Layer("lockerin_none", "got_match"); t.Layer("stove_fire", "fire"); t.Layer("window_fog", "fire"); t.Layer("lostin_none", "got_key"); t.Layer("clock_on", "clock_on"); t.Layer("ticketin_none", "got_glove"); t.Layer("bench_pair", "pair");
        t.Goal("got_match", new[] { "机のノートを読もう。\n停留所の名前が出てくる。", "窓の上の路線図で、\n停留所の番号を調べよう。", "さくら坂3、灯台5、とうげ2。\n左のロッカーを352にする。\n中のマッチを取る。" }, "lock locker", "lockerin match");
        t.Goal("fire", new[] { "部屋がさむい。", "右のストーブに、まきが入っている。", "マッチを選んで、\nストーブをタップする。" }, "stove stove match");
        t.Goal("got_key", new[] { "部屋があたたまって、\n変わったところがある。", "くもった窓の絵を、\n左から順に見よう。", "左の箱を、雪、星、太陽、月の\n順に押す。中の鍵を取る。" }, "lock lost", "lostin key");
        t.Goal("clock_on", new[] { "止まっているものがある。", "壁の時計に、ねじの穴がある。", "ぜんまいの鍵を選んで、\n時計の穴をタップする。" }, "clock hole key");
        t.Goal("got_glove", new[] { "動きだした時計は、何時だろう。", "時刻表で、その時刻の\n便の番号を見よう。", "8時45分の便は274。\n青い箱を274にして、\n中の手ぶくろを取る。" }, "lock ticket", "ticketin glove");
        t.Goal("pair", new[] { "手ぶくろは、二つで一組。", "ベンチに、もう片方がある。", "手ぶくろを選んで、\nベンチの手ぶくろの横をタップする。" }, "bench spot glove");
        t.Goal("got_fuse", new[] { "左のベンチに、箱がある。\n雪だるまの絵が三つ。", "うしろのガラス戸の外に、\n雪だるまがいる。\nボタンを数えてみよう。", "大2、中4、小3。\n箱を243にして、\n中のヒューズを取る。" }, "lock box", "boxin fuse");
        t.Goal("power", new[] { "合図のボタンは、\n電気で動くようだ。", "右の壁に、\n電気の箱がある。", "ヒューズを選んで、\n箱のあいたところをタップする。" }, "fuse gap fuse");
        t.Goal("bus_here", new[] { "ならんだ手ぶくろの、\nハートの場所を見よう。", "上から順に、ハートは\n右と左のどちらにあるだろう。\nドアの横の合図のボタンを押そう。", "右、左、左、右の順に押す。" }, "lock signal");
        t.Goal("end", new[] { "外で、バスが待っている。", "緑のドアから外を見よう。", "ドアをタップして、\n「つぎへ」を押す。" });
        return t;
    }

    // ---------------------------------------------------------------- the old planetarium
    static Tale Planet()
    {
        var t = new Tale
        {
            id = "pl", title = "星の\nプラネタリウム", about = "祖父が残した星空を、\nもう一度だけ映そう。", endView = "seat", walls = new[] { "main", "right", "back", "left" },
            intro = "町の小さなプラネタリウム。\n今夜が、最後の夜。\n\n祖父は毎年この日に、\nたった一人のお客さんへ\n特別な星空を見せていた。\n\nその星空を、もう一度。",
            ends = new[] { "二つの席に、明かりがともった。\n\n白い封筒には、\n祖父の字で「きみへ」とある。", "「おばあちゃんと出会った夜の\n星空です。\n\n流れ星の数だけ、\n会いに行きました」", "となりの席は、あたたかい。\n\n最後の星が、\nゆっくりと流れていった。\n\nおわり" },
        };
        t.View("main", "dome", "chart", "calendar", "cabinet", "panel", "seat", "orrery", "case", "drawer", "proj");
        t.View("chart", "chart"); t.View("drawer", "d0", "d1", "d2"); t.View("drawerin", "lens"); t.View("case", "case", "c0", "c1", "c2", "c3"); t.View("casein", "moon"); t.View("proj", "mount", "slot"); t.View("sky", "dome"); t.View("orrery", "orrery", "holder"); t.View("calendar", "calendar"); t.View("cabinet", "cabinet", "e0", "e1", "e2", "e3"); t.View("cabinetin", "film"); t.View("panel", "panel", "p0", "p1", "p2", "p3"); t.View("seat");
        t.View("left", "photo", "books", "scope"); t.View("right", "price", "poster", "box"); t.View("back", "door", "planets"); t.View("mobile", "planets"); t.View("box", "box", "c0", "c1", "c2", "c3"); t.View("boxin", "brush");
        t.Item("lens", "大きなレンズ", "真ちゅうの輪がついている。"); t.Item("brush", "レンズ用のはけ", "やわらかい毛のはけだ。"); t.Item("moon", "小さな月", "台にのせる棒がついている。"); t.Item("film", "流れ星の原板", "投影機に入れる絵のようだ。");
        foreach (var v in new[] { "chart", "calendar", "panel", "orrery", "proj" }) t.Go(v, v);
        t.Go("dome", "sky"); t.Go("drawer", "drawer", null, "!drawer_open"); t.Go("drawer", "drawerin", null, "drawer_open"); t.Go("case", "case", null, "!case_open"); t.Go("case", "casein", null, "case_open"); t.Go("cabinet", "cabinet", null, "!cab_open"); t.Go("cabinet", "cabinetin", null, "cab_open");
        t.Look("main", "seat", "古い赤い席が、\n星空を待っている。", "!lit"); t.Go("seat", "seat", null, "lit");
        t.Look("chart", "chart", "夏の星座の図。\n星の数が、それぞれちがう。"); t.Look("calendar", "calendar", "月の形がかいてある、\n古いこよみ。"); t.Look("sky", "dome", "ぼんやりとした星空だ。", "!sky"); t.Look("sky", "dome", "星座が四つ、ならんでいる。", "sky !film_in"); t.Look("sky", "dome", "流れ星が四つ。\n左から順に見てみよう。", "film_in");
        t.Look("case", "case", "ガラスの中に、小さな月。\n下に四つの星座のボタン。"); t.Look("cabinet", "cabinet", "半月と満月のしるし。\n数字が二つずつ入る。"); t.Look("panel", "panel", "「ながれ星」と書いてある。\n四回押すようだ。", "!lit"); t.Look("panel", "panel", "席の明かりがついている。", "lit");
        t.Look("proj", "mount", "レンズが一つ、なくなっている。", "!lens_in"); t.Look("proj", "mount", "レンズがほこりだらけだ。\nそっとはらうものがいる。", "lens_in !sky"); t.Look("proj", "mount", "レンズが青く光っている。", "sky"); t.Look("proj", "slot", "丸い絵を入れるところだ。", "!film_in"); t.Look("proj", "slot", "流れ星の原板が入っている。", "film_in"); t.Look("orrery", "orrery", "太陽と地球の模型。\n月がない。", "!moon_on"); t.Look("orrery", "orrery", "台の二つの丸が光っている。\n半月と、満月だ。", "moon_on"); t.Look("orrery", "holder", "何かをのせる受け皿だ。", "!moon_on");
        t.Dials("drawer", "drawer", "d", Numbers, new[] { 3, 6, 8 }, "drawer_open", "カチャ。\n引き出しが開いた。", "drawerin"); t.Take("drawerin", "lens", "lens");
        t.Use("proj", "mount", "lens", "lens_in", "レンズがぴったりはまった。\nでも、ほこりで何も映らない。"); t.Use("proj", "mount", "brush", "sky", "ほこりが、きれいに取れた。\n天井に、星座が映った！", null, "lens_in");
        t.Go("planets", "mobile", from: "back"); t.Go("box", "box", null, "!box_open", "right"); t.Go("box", "boxin", null, "box_open", "right");
        t.Look("left", "photo", "若いころの祖父の写真。\n投影機の横で、笑っている。"); t.Look("left", "books", "星の本が、ぎっしり。\n祖父の宝物だった。"); t.Look("left", "scope", "小さな望遠鏡。\n子どものころ、\nこれで月を見た。"); t.Look("right", "price", "おとな二百円、こども百円。\n「星がすきな人 無料」とある。"); t.Look("right", "poster", "「最後の上映 今夜七時から」\n祖父の、最後の仕事だった。"); t.Look("back", "door", "入口のドア。\n今日は、もうだれも来ない。");
        t.Look("mobile", "planets", "天井からさがった星たち。\n火星、土星、木星、地球。\n高さが、それぞれちがう。"); t.Look("box", "box", "「高い星から」とある。\n四つの星のボタンだ。"); t.Buttons("box", "box", "c", new[] { 2, 0, 3, 1 }, "box_open", "カチリ。\n箱の引き出しが開いた。", "順番がちがうようだ。", "boxin"); t.Take("boxin", "brush", "brush");
        t.Buttons("case", "case", "c", new[] { 3, 1, 2, 0 }, "case_open", "カチリ。\nガラスのふたが開いた。", "順番がちがうようだ。", "casein"); t.Take("casein", "moon", "moon");
        t.Use("orrery", "holder", "moon", "moon_on", "月がのった。\n台の二つの丸が光った。"); t.Use("orrery", "orrery", "moon", "moon_on", "月がのった。\n台の二つの丸が光った。");
        t.Dials("cabinet", "cabinet", "e", Numbers, new[] { 1, 0, 1, 7 }, "cab_open", "カタン。\n戸だなが開いた。", "cabinetin", "moon_on"); foreach (var d in new[] { "e0", "e1", "e2", "e3" }) t.Look("cabinet", d, "数字が回らない。\n電気が来ていないようだ。", "!moon_on"); t.Take("cabinetin", "film", "film");
        t.Use("proj", "slot", "film", "film_in", "原板が入った。\n天井を、流れ星が走る。", null, "sky");
        t.Buttons("panel", "panel", "p", new[] { 2, 1, 3, 0 }, "lit", "やわらかい明かりが、\n二つの席を照らした。", "何も起こらない。\n順番がちがうようだ。", "main", 4, "film_in"); foreach (var b in new[] { "p0", "p1", "p2", "p3" }) t.Look("panel", b, "何も起こらない。\n流れ星は、まだ見えない。", "!film_in");
        t.Layer("main_sky", "sky !film_in"); t.Layer("main_film", "film_in"); t.Layer("main_moon", "moon_on"); t.Layer("main_seat", "lit"); t.Layer("sky_sky", "sky !film_in"); t.Layer("sky_film", "film_in"); t.Layer("proj_lens", "lens_in"); t.Layer("boxin_none", "got_brush"); t.Layer("proj_film", "film_in"); t.Layer("drawerin_none", "got_lens"); t.Layer("casein_none", "got_moon"); t.Layer("orrery_on", "moon_on"); t.Layer("cabinetin_none", "got_film");
        t.Goal("got_lens", new[] { "左の机の引き出しに、\n星座の名前が三つある。", "壁の図で、それぞれの\n星の数をかぞえよう。", "わし3、はくちょう6、さそり8。\n引き出しを368にして、\n中のレンズを取る。" }, "lock drawer", "drawerin lens");
        t.Goal("lens_in", new[] { "レンズをつけるところをさがそう。", "真ん中の投影機に、\n丸い穴が空いている。", "レンズを選んで、投影機の\n上の丸い穴をタップする。" }, "proj mount lens");
        t.Goal("got_brush", new[] { "レンズが、ほこりだらけだ。\nはらうものをさがそう。", "右のきっぷ売り場に箱がある。\n「高い星から」とは、\nどの星のことだろう。", "うしろのドアの上を見る。\n高い順に、火星、土星、\n木星、地球を押す。はけを取る。" }, "lock box", "boxin brush");
        t.Goal("sky", new[] { "はけで、きれいにできるものは？", "真ん中の投影機の、\nレンズを見よう。", "はけを選んで、投影機の\n上のレンズをタップする。" }, "proj mount brush");
        t.Goal("got_moon", new[] { "天井の星空を見上げよう。", "星座は、左からどんな順番で\nならんでいるだろう。", "さそり、こと、わし、はくちょう。\nガラスの箱のボタンを、\nこの順に押す。月を取る。" }, "lock case", "casein moon");
        t.Goal("moon_on", new[] { "月がたりないものがある。", "右のテーブルの、太陽と\n地球の模型を見よう。", "月を選んで、模型の右の\n受け皿をタップする。" }, "orrery holder moon");
        t.Goal("got_film", new[] { "模型の台に、二つの月が光った。", "月のこよみで、半月と満月の\n日づけを調べよう。", "半月は10日、満月は17日。\n壁の戸だなを1017にして、\n流れ星の原板を取る。" }, "lock cabinet", "cabinetin film");
        t.Goal("film_in", new[] { "丸い絵は、投影機に入れるもの。", "投影機の真ん中に、\n丸い受け口がある。", "原板を選んで、投影機の\n真ん中の丸をタップする。" }, "proj slot film");
        t.Goal("lit", new[] { "もう一度、天井を見上げよう。", "流れ星は、頭の星のほうへ進む。\n左から順に、向きを見よう。", "下、右、左、上の順に、\n右の壁のボタンを押す。" }, "lock panel");
        t.Goal("end", new[] { "明かりのついた席がある。", "二つの席に、何かが置いてある。", "明るい席をタップして、\n「つぎへ」を押す。" });
        return t;
    }

    // ---------------------------------------------------------------- the night train to the sea
    static Tale Train()
    {
        var t = new Tale
        {
            id = "nt", title = "寝台特急\nうみかぜ", about = "海の町へ向かう夜行列車。\n朝までに、父の写真を。", endView = "sea", walls = new[] { "main", "right", "back", "left" },
            intro = "父が最後に乗った、\n夜行列車「うみかぜ」。\n\n今夜、同じ部屋の\nきっぷがとどいた。\n\n差出人の名前はない。\n列車は、静かに走りだした。",
            ends = new[] { "カーテンのむこうが、\n少しずつ明るくなる。\n\n海だ。", "「この景色を、\nいつか二人で見よう」\n\n写真のうらに、\n父の字でそう書いてあった。", "小さな船が、旗をゆらして\n港へ帰っていく。\n\n「おはよう、お父さん」\n\nおわり" },
        };
        t.View("main", "window", "cup", "bell", "ticket", "photo", "panel", "case", "music");
        t.View("ticket", "ticket"); t.View("case", "case", "k0", "k1", "k2"); t.View("casein", "knob"); t.View("window", "window", "socket"); t.View("panel", "panel", "b0", "b1", "b2", "b3"); t.View("panelin", "key"); t.View("cup", "cup", "lock"); t.View("cupin", "watch"); t.View("music", "music", "d0", "d1", "d2", "top"); t.View("musicin", "half"); t.View("photo", "photo"); t.View("bell", "bell", "s0", "s1", "s2", "s3"); t.View("sea");
        t.View("left", "map", "box"); t.View("right", "ward", "basin", "mirror"); t.View("back", "door", "glass", "coat", "times", "fire"); t.View("mirror", "mirror"); t.View("box", "box", "c0", "c1", "c2"); t.View("boxin", "disc");
        t.Item("knob", "小さなハンドル", "六角の穴に入りそうだ。"); t.Item("key", "戸だなの鍵", "真ちゅうの小さな鍵。"); t.Item("disc", "オルゴールの円盤", "小さな穴がならんでいる。"); t.Item("half", "写真の半分", "旗のある船。右半分だ。");
        foreach (var v in new[] { "ticket", "photo", "bell" }) t.Go(v, v);
        t.Go("window", "window", null, "!dawn"); t.Go("window", "sea", null, "dawn"); t.Go("case", "case", null, "!case_open"); t.Go("case", "casein", null, "case_open"); t.Go("panel", "panel", null, "!panel_open"); t.Go("panel", "panelin", null, "panel_open"); t.Go("cup", "cup", null, "!cup_open"); t.Go("cup", "cupin", null, "cup_open"); t.Go("music", "music", null, "!music_open"); t.Go("music", "musicin", null, "music_open");
        t.Look("ticket", "ticket", "数字の下に、丸がならんでいる。\n三つだけ、穴があいている。"); t.Look("case", "case", "父のかばんによく似ている。\n三つの数字で開くようだ。"); t.Look("window", "window", "ブラインドが下りている。", "!blind_up"); t.Look("window", "window", "信号機が見える。\n四つの色が光っている。", "blind_up"); t.Look("window", "socket", "六角の穴がある。", "!blind_up");
        t.Look("panel", "panel", "「信号のとおりに」\n四つの色のボタンがある。"); t.Look("cup", "cup", "鍵がかかっている。"); t.Look("cup", "lock", "小さな鍵穴だ。"); t.Look("cupin", "watch", "四時三十六分で\n止まった懐中時計。\n海の見える時刻だという。"); foreach (var b in new[] { "music", "top" }) { t.Look("music", b, "オルゴールだ。\nのせる円盤がない。", "!disc_in"); t.Look("music", b, "「海の見える時刻」とある。\n三つの数字を合わせよう。", "disc_in"); } foreach (var b in new[] { "d0", "d1", "d2" }) t.Look("music", b, "数字が回らない。\n円盤がないからだろうか。", "!disc_in"); t.Look("photo", "photo", "船の写真。\n右半分がない。", "!whole"); t.Look("photo", "photo", "船に、四つの旗がならんでいる。", "whole"); t.Look("bell", "bell", "四つのしるしのボタン。\n四回押すようだ。", "!dawn"); t.Look("bell", "bell", "窓の外が明るい。", "dawn");
        t.Dials("case", "case", "k", Numbers, new[] { 3, 4, 8 }, "case_open", "カチャ。\nかばんが開いた。", "casein"); t.Take("casein", "knob", "knob");
        t.Use("window", "socket", "knob", "blind_up", "ハンドルを回した。\nブラインドが上がっていく。"); t.Use("window", "window", "knob", "blind_up", "ハンドルを回した。\nブラインドが上がっていく。");
        t.Buttons("panel", "panel", "b", new[] { 1, 3, 0, 2 }, "panel_open", "コトン。\n小さなとびらが開いた。", "順番がちがうようだ。", "panelin"); t.Take("panelin", "key", "key");
        t.Use("cup", "lock", "key", "cup_open", "カチリ。\n戸だなが開いた。", "cupin"); t.Use("cup", "cup", "key", "cup_open", "カチリ。\n戸だなが開いた。", "cupin");
        t.Use("music", "music", "disc", "disc_in", "円盤が、ぴったりのった。\n数字が回るようになった。"); foreach (var b in new[] { "top", "d0", "d1", "d2" }) t.Use("music", b, "disc", "disc_in", "円盤が、ぴったりのった。\n数字が回るようになった。");
        t.Go("mirror", "mirror", from: "right"); t.Go("box", "box", null, "!box_open", "left"); t.Go("box", "boxin", null, "box_open", "left");
        t.Look("left", "map", "夜行列車の路線図。\n終点は、海の町だ。"); t.Look("right", "basin", "小さな洗面台。\n水は、つめたい。"); t.Look("right", "ward", "小さな洋服だんす。\n中は、からっぽだ。"); t.Look("back", "door", "通路へのドアだ。\n朝まで、この部屋にいよう。"); t.Look("back", "glass", "ガラスの番号は、\n外から読むためのもの。\n中からは、さかさまに見える。"); t.Look("back", "coat", "父のコートに、\nよく似ている。"); t.Look("back", "times", "停車駅の案内。\n海の町には、朝に着く。"); t.Look("back", "fire", "消火器だ。");
        t.Look("mirror", "mirror", "鏡の中に、うしろのドア。\n番号が、読めるようになった。"); t.Look("box", "box", "「客室番号」とある。\nこの部屋の番号だろうか。"); t.Dials("box", "box", "c", Numbers, new[] { 5, 2, 8 }, "box_open", "カチャ。\n箱の引き出しが開いた。", "boxin"); t.Take("boxin", "disc", "disc");
        t.Layer("boxin_none", "got_disc"); t.Layer("music_disc", "disc_in");
        t.Dials("music", "music", "d", Numbers, new[] { 4, 3, 6 }, "music_open", "なつかしい曲が流れて、\nふたが開いた。", "musicin", "disc_in"); t.Take("musicin", "half", "half");
        t.Use("photo", "photo", "half", "whole", "写真が一枚になった。\n船に、四つの旗がならぶ。");
        t.Buttons("bell", "bell", "s", new[] { 2, 0, 3, 1 }, "dawn", "窓の外が、\n明るくなってきた。", "順番がちがうようだ。", "main", 4, "whole blind_up"); foreach (var b in new[] { "s0", "s1", "s2", "s3" }) { t.Look("bell", b, "何も起こらない。\nまだ、何かが足りないようだ。", "!whole"); t.Look("bell", b, "何も起こらない。\nまだ、何かが足りないようだ。", "whole !blind_up"); }
        t.Layer("main_open", "blind_up !dawn"); t.Layer("main_whole", "whole"); t.Layer("main_dawn", "dawn"); t.Layer("window_open", "blind_up"); t.Layer("casein_none", "got_knob"); t.Layer("panelin_none", "got_key"); t.Layer("musicin_none", "got_half"); t.Layer("photo_whole", "whole");
        t.Goal("got_knob", new[] { "窓の下の机に、きっぷがある。", "きっぷの穴は、\nどの数字の下にあるだろう。", "穴は3、4、8。左のかばんを\n348にして、中のハンドルを取る。" }, "lock case", "casein knob");
        t.Goal("blind_up", new[] { "ハンドルが入る穴をさがそう。", "窓わくの右に、六角の穴がある。", "ハンドルを選んで、\n窓わくの穴をタップする。" }, "window socket knob");
        t.Goal("got_key", new[] { "窓の外に、信号機が見える。", "信号の色を、上から順に見よう。\n右の壁に、同じ色のボタンがある。", "緑、黄、赤、青の順に押す。\n中の鍵を取る。" }, "lock panel", "panelin key");
        t.Goal("cup_open", new[] { "鍵のかかったところがある。", "窓の上の戸だなに、鍵穴がある。", "鍵を選んで、戸だなの\n鍵穴をタップする。" }, "cup lock key");
        t.Goal("got_disc", new[] { "左の荷物だなの下に、\n箱がある。\n「客室番号」とある。", "うしろのドアの番号は、\n中からは、さかさまだ。\n右の壁の鏡を見よう。", "鏡の番号は528。\n箱を528にして、\n中の円盤を取る。" }, "lock box", "boxin disc");
        t.Goal("disc_in", new[] { "円盤は、何にのせるものだろう。", "右のベッドに、\nオルゴールがある。", "円盤を選んで、\nオルゴールをタップする。" }, "music top disc");
        t.Goal("got_half", new[] { "戸だなの時計は、\n何時で止まっているだろう。", "右のベッドのオルゴールに、\n「海の見える時刻」とある。", "4時36分。オルゴールを\n436にして、写真の半分を取る。" }, "lock music", "musicin half");
        t.Goal("whole", new[] { "写真の、もう半分は？", "左の壁の額に、\n半分だけの写真がある。", "写真の半分を選んで、\n左の額をタップする。" }, "photo photo half");
        t.Goal("dawn", new[] { "一枚になった写真を、\nよく見よう。", "船の旗には、しるしがある。\n左から順に見て、窓の下の\nボタンを押そう。", "太陽、星、ハート、月の\n順に押す。" }, "lock bell");
        t.Goal("end", new[] { "窓の外が明るい。", "窓から、海を見よう。", "窓をタップして、\n「つぎへ」を押す。" });
        return t;
    }

    // ---------------------------------------------------------------- the coffee shop on a rainy evening
    static Tale Cafe()
    {
        var t = new Tale
        {
            id = "kf", title = "雨の日の喫茶店", about = "閉店した喫茶店に、\n一枚の伝票が残っていた。", endView = "end", walls = new[] { "main", "right", "back", "left" },
            intro = "雨やどりに入ったのは、\n昔よく来た喫茶店。\n\nマスターはもういない。\n店も、今日でおしまい。\n\nいつもの席に、\n伝票が一枚、置いてある。\n「いつもの」と書いてある。",
            ends = new[] { "赤い箱の中には、\nマスターの手紙があった。\n\n「雨の日には、\nきっと来ると思っていました」", "「お代は、いりません。\n\nあなたが笑って帰る日が、\nこの店の、いちばんの\n売り上げでした」", "雨がやんで、\n窓の外に虹がかかった。\n\nいつもの席で飲むコーヒーは、\nあの日と同じ味がした。\n\nおわり" },
        };
        t.View("main", "window", "table", "juke", "season", "siphon", "box", "post", "reg", "menu");
        t.View("menu", "menu"); t.View("table", "table", "seat"); t.View("reg", "reg", "d0", "d1", "d2"); t.View("regin", "coin"); t.View("juke", "juke", "slot"); t.View("box", "box", "b0", "b1", "b2", "b3"); t.View("boxin", "beans");
        t.View("siphon", "siphon"); t.View("season", "season", "z0", "z1", "z2", "z3"); t.View("seasonin", "key"); t.View("post", "post", "plock"); t.View("end");
        t.View("right", "poster", "records", "mill"); t.View("back", "glass", "door", "apron", "umb"); t.View("left", "photos", "chest"); t.View("mill", "mill"); t.View("umb", "umb"); t.View("chest", "chest", "c0", "c1", "c2"); t.View("chestin", "crank");
        t.Item("coin", "百円玉", "古い百円玉だ。"); t.Item("beans", "コーヒー豆", "いいかおりがする。"); t.Item("crank", "ハンドル", "コーヒーミルの部品のようだ。"); t.Item("powder", "ひいたコーヒー", "ひきたての、いいかおり。"); t.Item("cup", "熱いコーヒー", "湯気が立っている。"); t.Item("key", "小さな鍵", "箱の鍵のようだ。");
        foreach (var v in new[] { "table", "juke", "siphon", "menu" }) t.Go(v, v);
        t.Go("post", "post", null, "!clear"); t.Go("post", "end", null, "clear"); t.Go("reg", "reg", null, "!reg_open"); t.Go("reg", "regin", null, "reg_open"); t.Go("box", "box", null, "!box_open"); t.Go("box", "boxin", null, "box_open"); t.Go("season", "season", null, "!season_open"); t.Go("season", "seasonin", null, "season_open");
        t.Look("main", "window", "雨が、ガラスを流れていく。", "!clear"); t.Look("main", "window", "雨がやんだ。\n虹が出ている。", "clear");
        t.Look("menu", "menu", "飲みものと食べもののねだん。"); t.Look("table", "table", "伝票に、\nコーヒー一つ、プリン一つ。\n合計は書いていない。"); t.Look("reg", "reg", "合計の数字を合わせると、\n開くようだ。");
        t.Dials("reg", "reg", "d", Numbers, new[] { 8, 6, 0 }, "reg_open", "チーン。\nレジの引き出しが開いた。", "regin"); t.Take("regin", "coin", "coin");
        foreach (var spot in new[] { "slot", "juke" }) t.Use("juke", spot, "coin", "juke", "なつかしい曲が流れだした。\n四つの窓に、明かりがつく。"); t.Look("juke", "slot", "「100円」と書いてある。", "!juke"); t.Look("juke", "juke", "古いジュークボックス。\n四つの窓は暗い。", "!juke"); foreach (var spot in new[] { "slot", "juke" }) t.Look("juke", spot, "四つの窓に、\nトランプのマークが見える。", "juke");
        t.Look("box", "box", "トランプのマークのボタン。\n四回押すようだ。"); t.Buttons("box", "box", "b", new[] { 3, 0, 2, 1 }, "box_open", "カチリ。\n青い箱が開いた。", "順番がちがうようだ。", "boxin"); t.Take("boxin", "beans", "beans");
        t.Go("mill", "mill", from: "right"); t.Go("umb", "umb", from: "back"); t.Go("chest", "chest", null, "!chest_open", "left"); t.Go("chest", "chestin", null, "chest_open", "left");
        t.Look("right", "poster", "「ひきたての豆で、どうぞ」\nマスターの口ぐせだった。"); t.Look("right", "records", "マスターが好きだった\nレコード。"); t.Look("left", "photos", "開店の日と、雨の日の写真。\nいつもの席の写真もある。"); t.Look("back", "apron", "マスターのエプロン。\nコーヒーのかおりがする。");
        t.Look("back", "glass", "雨が、ガラスを流れていく。", "!clear"); t.Look("back", "glass", "雨がやんだ。\n空が明るい。", "clear"); t.Look("back", "door", "外は、まだどしゃぶりだ。\nもう少し、ここにいよう。", "!clear"); t.Look("back", "door", "雨がやんだ。\nでも、もう少しだけ。", "clear");
        t.Look("umb", "umb", "お客さんのわすれもの。\n赤と、黄色と、青の傘がある。"); t.Look("chest", "chest", "赤、黄色、青のしるし。\n三つの数字を合わせるようだ。"); t.Dials("chest", "chest", "c", Numbers, new[] { 2, 1, 3 }, "chest_open", "コトン。\n小箱の引き出しが開いた。", "chestin"); t.Take("chestin", "crank", "crank");
        t.Use("mill", "mill", "crank", "fit", "ハンドルが、ぴったりはまった。\nこれで豆がひける。"); t.Use("mill", "mill", "beans", "ground", "ごりごり、ごりごり。\nひきたてのかおりが広がった。", null, "fit"); t.Look("mill", "mill", "コーヒーミルだ。\nハンドルが、なくなっている。", "!fit"); t.Look("mill", "mill", "コーヒー豆を入れれば、ひける。", "fit !ground"); t.Take("mill", "mill", "powder", "ground"); t.Look("mill", "mill", "きれいにひけた。", "got_powder");
        t.Use("siphon", "siphon", "powder", "brew", "ぽこぽこと、お湯がのぼる。\nコーヒーのかおりが広がった。"); t.Look("siphon", "siphon", "サイフォンだ。\nお湯はあるが、\nひいたコーヒーがない。", "!brew"); t.Take("siphon", "siphon", "cup", "brew"); t.Look("siphon", "siphon", "いいかおりが残っている。", "got_cup");
        t.Use("table", "seat", "cup", "seat", "カップの熱で、\nとなりのコースターに\n赤い文字が浮かんだ。"); t.Look("table", "seat", "コースターが二枚。\nカップを待っているようだ。", "!seat"); t.Look("table", "seat", "赤い文字が四つ。\n左から順に読んでみよう。", "seat");
        t.Look("season", "season", "「めぐる季節」と書いてある。\n四つの文字を合わせるようだ。"); t.Dials("season", "season", "z", new[] { "春", "夏", "秋", "冬" }, new[] { 2, 3, 0, 1 }, "season_open", "カタン。\n小さな戸が開いた。", "seasonin", "seat"); foreach (var b in new[] { "z0", "z1", "z2", "z3" }) t.Look("season", b, "どの季節から始まるのだろう。\n手がかりが、まだない。", "!seat"); t.Take("seasonin", "key", "key");
        foreach (var spot in new[] { "plock", "post" }) t.Use("post", spot, "key", "clear", "カチャ。手紙が入っていた。\n\n窓の外が、明るくなった。", "end"); t.Look("post", "post", "「ことづけ」と書いた赤い箱。\n鍵がかかっている。", "!clear"); t.Look("post", "plock", "小さな鍵穴がある。", "!clear");
        t.Layer("main_juke", "juke"); t.Layer("main_brew", "brew"); t.Layer("main_seat", "seat"); t.Layer("main_clear", "clear"); t.Layer("regin_none", "got_coin"); t.Layer("juke_on", "juke"); t.Layer("boxin_none", "got_beans"); t.Layer("siphon_brew", "brew !got_cup"); t.Layer("siphon_none", "got_cup"); t.Layer("table_cup", "seat"); t.Layer("seasonin_none", "got_key"); t.Layer("chestin_none", "got_crank"); t.Layer("mill_fit", "fit !ground"); t.Layer("mill_ground", "ground !got_powder"); t.Layer("mill_none", "got_powder"); t.Layer("right_fit", "fit"); t.Layer("back_clear", "clear");
        t.Goal("got_coin", new[] { "いつもの席の伝票を見よう。", "カウンターの黒板で、\nコーヒーとプリンのねだんを\n調べて、足してみよう。", "450+410=860。\nレジを860にして、\n中の百円玉を取る。" }, "lock reg", "regin coin");
        t.Goal("juke", new[] { "百円で動くものがある。", "奥のジュークボックスに、\nお金を入れるところがある。", "百円玉を選んで、\nジュークボックスをタップする。" }, "juke slot coin");
        t.Goal("got_beans", new[] { "ジュークボックスの\n四つの窓を見よう。", "上から順に見て、\nカウンターの青い箱の\nボタンを押そう。", "ダイヤ、スペード、\nクラブ、ハートの順に押す。\n中の豆を取る。" }, "lock box", "boxin beans");
        t.Goal("got_crank", new[] { "左の席に、小箱がある。\n三つの色のしるしは、\n何の数だろう。", "うしろの入口に、傘立てがある。\n傘を、色ごとに数えてみよう。", "赤2、黄色1、青3。\n左の席の小箱を213にして、\n中のハンドルを取る。" }, "lock chest", "chestin crank");
        t.Goal("fit", new[] { "ハンドルがあれば、\n動くものがある。", "右の棚の上に、\nコーヒーミルがある。", "ハンドルを選んで、\nコーヒーミルをタップする。" }, "mill mill crank");
        t.Goal("got_powder", new[] { "豆は、ひいてから使う。", "右の棚のコーヒーミルに、\n豆を入れよう。", "コーヒー豆を選んで、\nミルをタップする。\nもう一度タップして、粉を取る。" }, "mill mill beans", "mill mill");
        t.Goal("brew", new[] { "ひいたコーヒーで、\n作れるものがある。", "カウンターのサイフォンを\n使おう。", "ひいたコーヒーを選んで、\nサイフォンをタップする。" }, "siphon siphon powder");
        t.Goal("got_cup", new[] { "コーヒーができた。", "サイフォンの横に、\nカップがある。", "サイフォンをもう一度タップして、\nカップを取る。" }, "siphon siphon");
        t.Goal("seat", new[] { "コーヒーは、いつもの席で。", "テーブルのコースターに\n置いてみよう。", "熱いコーヒーを選んで、\nコースターをタップする。" }, "table seat cup");
        t.Goal("got_key", new[] { "コースターに、\n何かが浮かんでいる。", "四つの文字を、左から順に。\n壁の「めぐる季節」に合わせよう。", "秋、冬、春、夏に合わせる。\n中の鍵を取る。" }, "lock season", "seasonin key");
        t.Goal("clear", new[] { "鍵のかかった箱がある。", "棚の赤い箱に、鍵穴がある。", "小さな鍵を選んで、\n赤い箱をタップする。" }, "post plock key");
        t.Goal("end", new[] { "マスターからの手紙がある。", "棚の赤い箱をタップしよう。", "いつもの席で、\n「つぎへ」を押す。" });
        return t;
    }

    // ---------------------------------------------------------------- the summer festival
    static Tale Festival()
    {
        var t = new Tale
        {
            id = "mt", title = "夏祭りの夜", about = "だれもいない夜店。\n花火が上がるのを待っている。", endView = "sky", walls = new[] { "main", "right", "back", "left" },
            intro = "十年ぶりに帰ってきた、\nふるさとの神社。\n\n夏祭りは終わったのか、\nだれもいない。\n\nでも、夜店の明かりだけは\nついたまま。",
            ends = new[] { "ドーン。\n\n大きな花火が、\n夜空いっぱいに開いた。", "「おそかったね。\nみんなで待っていたんだよ」\n\nふりむくと、だれもいない。\nでも、たしかに聞こえた。\nなつかしい声だった。", "最後の花火が消えて、\n虫の声がもどってきた。\n\n来年の夏も、\nきっとここへ帰ってこよう。\n\nおわり" },
        };
        t.View("main", "sky", "shrine", "fish", "gun", "taiko", "chochin", "box", "crate");
        t.View("fish", "fish"); t.View("fishin", "bell"); t.View("box", "box", "n0", "n1", "n2"); t.View("boxin", "cork"); t.View("gun", "gun", "target"); t.View("prize", "candle"); t.View("chochin", "chochin"); t.View("crate", "crate", "q0", "q1", "q2", "q3"); t.View("cratein", "poi"); t.View("shrine", "hook", "plate"); t.View("taiko", "taiko", "t0", "t1"); t.View("sky");
        t.View("left", "wheels", "masks"); t.View("right", "ice", "apples", "mbox"); t.View("back", "gate", "banner", "toro"); t.View("masks", "wheels", "masks"); t.View("mbox", "mbox", "m0", "m1", "m2", "m3"); t.View("mboxin", "match"); t.View("toro", "toro", "fire");
        t.Item("cork", "コルクのたま", "しゃてきのたまだ。"); t.Item("match", "マッチ", "火をつけられる。"); t.Item("candle", "ろうそく", "赤いろうそく。\nまだ火がついていない。"); t.Item("fire", "火のついたろうそく", "あたたかい、小さな火。"); t.Item("poi", "ポイ", "金魚をすくう道具。"); t.Item("bell", "金の鈴", "ちりんと鳴る。");
        foreach (var v in new[] { "chochin", "shrine", "taiko" }) t.Go(v, v);
        t.Go("fish", "fish", null, "!scooped"); t.Go("fish", "fishin", null, "scooped"); t.Go("gun", "gun", null, "!shot"); t.Go("gun", "prize", null, "shot"); t.Go("box", "box", null, "!box_open"); t.Go("box", "boxin", null, "box_open"); t.Go("crate", "crate", null, "!crate_open"); t.Go("crate", "cratein", null, "crate_open");
        t.Look("main", "sky", "星がきれいな夜だ。\n花火は、まだ上がらない。", "!fire"); t.Go("sky", "sky", null, "fire");
        t.Look("box", "box", "白、赤、黒の金魚の絵。\n数字を合わせるようだ。"); t.Dials("box", "box", "n", Numbers, new[] { 4, 6, 2 }, "box_open", "カチャ。\n緑の箱が開いた。", "boxin"); t.Take("boxin", "cork", "cork");
        foreach (var spot in new[] { "gun", "target" }) t.Use("gun", spot, "cork", "shot", "ポン！\n「大当り」の箱が落ちてきた。", "prize"); t.Look("gun", "gun", "しゃてきの鉄砲。\nたまが入っていない。", "!shot"); t.Look("gun", "target", "まん中に「大当り」の箱がある。", "!shot"); t.Take("prize", "candle", "candle");
        foreach (var spot in new[] { "fire", "toro" }) { t.Use("toro", spot, "match", "toro_lit", "石どうろうに、火がともった。\nここなら、風でも消えない。"); t.Use("toro", spot, "candle", "flame_on", "ろうそくに、火がうつった。", null, "toro_lit"); t.Take("toro", spot, "fire", "flame_on"); t.Look("toro", spot, "石どうろうだ。\nここだけ、火が消えている。", "!toro_lit"); t.Look("toro", spot, "石の中で、\n火がゆれている。", "toro_lit"); }
        t.Go("masks", "masks", from: "left"); t.Go("toro", "toro", from: "back"); t.Go("mbox", "mbox", null, "!mbox_open", "right"); t.Go("mbox", "mboxin", null, "mbox_open", "right");
        foreach (var v in new[] { "left", "masks" }) t.Look(v, "wheels", "色とりどりの風車。\n風がふくのを待っている。"); t.Look("right", "apples", "つやつやの、りんごあめ。\n一本三百円。"); t.Look("right", "ice", "手で回す、かき氷の機械。"); t.Look("back", "gate", "帰り道の鳥居。\nまだ、帰りたくない。"); t.Look("back", "banner", "「夏まつり」と\n書いてある。");
        t.Look("masks", "masks", "ねこ、たぬき、おに、きつね。\nねだんが、それぞれちがう。"); t.Look("mbox", "mbox", "「安いお面から」とある。\n四つのお面のボタンだ。"); t.Buttons("mbox", "mbox", "m", new[] { 3, 1, 2, 0 }, "mbox_open", "カチリ。\n青い箱が開いた。", "順番がちがうようだ。", "mboxin"); t.Take("mboxin", "match", "match");
        t.Layer("mboxin_none", "got_match"); t.Layer("toro_lit", "toro_lit !flame_on"); t.Layer("toro_candle", "flame_on !got_fire"); t.Layer("toro_none", "got_fire"); t.Layer("back_lit", "toro_lit");
        t.Use("chochin", "chochin", "fire", "lit", "ちょうちんに火がともり、\n文字が浮かび上がった。"); t.Look("chochin", "chochin", "大きなちょうちんが四つ。\n火がなくて、文字が読めない。", "!lit"); t.Look("chochin", "chochin", "一つずつ、\nちがう文字が書いてある。", "lit");
        t.Look("crate", "crate", "「ちょうちんの字」と\n書いてある。"); t.Dials("crate", "crate", "q", new[] { "花", "鳥", "風", "月" }, new[] { 2, 3, 0, 1 }, "crate_open", "カタン。\n木の箱が開いた。", "cratein"); t.Take("cratein", "poi", "poi");
        t.Use("fish", "fish", "poi", "scooped", "そっとすくうと、\n水の底から、金の鈴が出てきた。", "fishin"); t.Look("fish", "fish", "赤、白、黒の金魚が\n泳いでいる。\n底で、何かが光った。", "!scooped"); t.Take("fishin", "bell", "bell");
        foreach (var spot in new[] { "hook", "plate" }) t.Use("shrine", spot, "bell", "bell", "ちりん。\n鈴の音がひびいて、\n木の板に赤い丸が浮かんだ。"); t.Look("shrine", "hook", "鈴をかける金具がある。\n鈴がない。", "!bell"); t.Look("shrine", "hook", "金の鈴が、ゆれている。", "bell"); t.Look("shrine", "plate", "「太鼓」と書いてある。\nほかには何も見えない。", "!bell"); t.Look("shrine", "plate", "大きい丸と、小さい丸。\n左から順に、五つある。", "bell");
        t.Buttons("taiko", "taiko", "t", new[] { 0, 1, 1, 0, 1 }, "fire", "ドン、カッ、カッ、ドン、カッ。\n\n空が、明るくなった！", "何も起こらない。\nたたき方がちがうようだ。", "sky", 2, "bell"); t.Look("taiko", "t0", "ドン。\n太鼓のまん中だ。", "!bell"); t.Look("taiko", "t1", "カッ。\n太鼓のふちだ。", "!bell"); foreach (var b in new[] { "t0", "t1" }) t.Look("taiko", b, "いい音だった。", "fire"); t.Look("taiko", "taiko", "まん中と、上のふちで、\n音がちがう。");
        t.Layer("main_lit", "lit"); t.Layer("main_shot", "shot"); t.Layer("main_bell", "bell"); t.Layer("main_hanabi", "fire"); t.Layer("fishin_none", "got_bell"); t.Layer("boxin_none", "got_cork"); t.Layer("prize_none", "got_candle"); t.Layer("chochin_lit", "lit"); t.Layer("cratein_none", "got_poi"); t.Layer("shrine_bell", "bell");
        t.Goal("got_cork", new[] { "左の店に、金魚がいる。", "金魚を、色ごとに\n数えてみよう。", "白4、赤6、黒2。\n緑の箱を462にして、\n中のたまを取る。" }, "lock box", "boxin cork");
        t.Goal("shot", new[] { "コルクのたまを使う店がある。", "右のしゃてきで、\n「大当り」をねらおう。", "コルクのたまを選んで、\n鉄砲をタップする。" }, "gun gun cork");
        t.Goal("got_candle", new[] { "箱が落ちてきた。", "しゃてきの台の上を見よう。", "右の店をタップして、\n赤いろうそくを取る。" }, "prize candle");
        t.Goal("got_match", new[] { "ろうそくに、火がほしい。\n右のりんごあめの店に、\n青い箱がある。", "「安いお面から」とある。\n左のお面屋さんで、\nねだんを見よう。", "たぬき200、おに300、\nねこ400、きつね500の順。\n中のマッチを取る。" }, "lock mbox", "mboxin match");
        t.Goal("toro_lit", new[] { "マッチの火は、\nすぐに消えてしまう。", "うしろの道に、一つだけ\n火の消えた石どうろうがある。", "マッチを選んで、\n石どうろうをタップする。" }, "toro fire match");
        t.Goal("flame_on", new[] { "石どうろうの火を、\nうつせるものがある。", "赤いろうそくを使おう。", "ろうそくを選んで、\n石どうろうをタップする。" }, "toro fire candle");
        t.Goal("got_fire", new[] { "ろうそくに火がついた。", "石どうろうの中にある。", "石どうろうをタップして、\nろうそくを取る。" }, "toro fire");
        t.Goal("lit", new[] { "暗いままのものがある。", "頭の上に、大きなちょうちんが\n四つある。", "火のついたろうそくを選んで、\nちょうちんをタップする。" }, "chochin chochin fire");
        t.Goal("got_poi", new[] { "明るくなったちょうちんを\n見よう。", "四つの文字を、左から順に。\n右の木の箱に合わせよう。", "風、月、花、鳥に合わせる。\n中のポイを取る。" }, "lock crate", "cratein poi");
        t.Goal("scooped", new[] { "ポイですくえるものは？", "金魚の水の底で、\n何かが光っている。", "ポイを選んで、\n金魚の水をタップする。" }, "fish fish poi");
        t.Goal("got_bell", new[] { "水の底から、\n何かが出てきた。", "おわんの中に、鈴がある。", "金魚の店をタップして、\n金の鈴を取る。" }, "fishin bell");
        t.Goal("bell", new[] { "鈴がなくなった場所がある。", "奥の神社の、つなの上を見よう。", "金の鈴を選んで、\nつなの上の金具をタップする。" }, "shrine hook bell");
        t.Goal("fire", new[] { "神社の板に、\n赤い丸が浮かんでいる。", "大きい丸は太鼓のまん中、\n小さい丸は上のふち。", "まん中、ふち、ふち、\nまん中、ふちの順にたたく。" }, "lock taiko");
        t.Goal("end", new[] { "空を見上げよう。", "花火が上がっている。", "空をタップして、\n「つぎへ」を押す。" });
        return t;
    }

    // ---------------------------------------------------------------- the hot-spring inn
    static Tale Inn()
    {
        var t = new Tale
        {
            id = "yu", title = "湯けむりの宿", about = "雪の山の古い宿。\n湯殿の戸が開かない。", endView = "bath", walls = new[] { "main", "right", "back", "left" },
            intro = "雪の山道の先に、\n小さな温泉宿があった。\n\n「お部屋でお待ちください」\nそう書いた紙が一枚。\n宿の人は、だれもいない。\n\n奥の湯殿の戸には、\n四つの数字の鍵がある。",
            ends = new[] { "戸の向こうに、\n雪の庭と、湯けむりが\n広がっていた。", "おぼんの上に、\nさかずきが二つ。\n\n「遠いところを、ようこそ。\nこの宿を、\n覚えていてくださったのですね」", "子どものころ、\n祖母と見た月が、\n湯の上でゆれている。\n\n雪は、静かに\nふりつづけていた。\n\nおわり" },
        };
        t.View("main", "scroll", "door", "safe", "chest", "locker", "table", "go", "andon");
        t.View("go", "go"); t.View("scroll", "scroll"); t.View("safe", "safe", "s0", "s1", "s2"); t.View("safein", "bulb"); t.View("andon", "andon"); t.View("chest", "chest", "c0", "c1", "c2", "c3"); t.View("chestin", "tag"); t.View("locker", "locker", "hole"); t.View("lockerin", "card"); t.View("table", "table", "gap"); t.View("door", "door", "lock", "n0", "n1", "n2", "n3"); t.View("bath");
        t.View("left", "garden", "cat", "tea"); t.View("right", "tansu", "fuji", "yukata", "tbox"); t.View("back", "fusuma", "sign"); t.View("fusuma", "fusuma"); t.View("tbox", "tbox", "k0", "k1", "k2"); t.View("tboxin", "cord");
        t.Item("bulb", "電球", "まだ使えそうだ。"); t.Item("cord", "引きひも", "明かりをつけるひもだ。"); t.Item("tag", "木の札", "「ほ」と書いてある。"); t.Item("card", "松の札", "花札の一枚。\n松の絵だ。");
        foreach (var v in new[] { "go", "scroll", "andon", "table" }) t.Go(v, v);
        t.Go("safe", "safe", null, "!safe_open"); t.Go("safe", "safein", null, "safe_open"); t.Go("chest", "chest", null, "!chest_open"); t.Go("chest", "chestin", null, "chest_open"); t.Go("locker", "locker", null, "!locker_open"); t.Go("locker", "lockerin", null, "locker_open"); t.Go("door", "door", null, "!door_open"); t.Go("door", "bath", null, "door_open");
        t.Look("go", "go", "打ちかけの碁。\n黒い石のならび方が、\n何かに見える。"); t.Look("scroll", "scroll", "「花ごよみ」。\n花の絵と、月の名前。");
        t.Look("safe", "safe", "黒い金庫だ。\n三つの数字で開くようだ。"); t.Dials("safe", "safe", "s", Numbers, new[] { 4, 7, 2 }, "safe_open", "ガチャン。\n金庫が開いた。", "safein"); t.Take("safein", "bulb", "bulb");
        t.Use("andon", "andon", "bulb", "bulb_in", "電球が入った。\nでも、明かりをつける\nひもが切れている。"); t.Use("andon", "andon", "cord", "lamp", "ひもを引くと、明かりがついた。\n紙に、四つの影が浮かんだ。", null, "bulb_in"); t.Look("andon", "andon", "四つの窓の、大きな行灯。\n電球がない。", "!bulb_in"); t.Look("andon", "andon", "電球は入っている。\n引くひもがない。", "bulb_in !lamp");
        t.Go("fusuma", "fusuma", from: "back"); t.Go("tbox", "tbox", null, "!tbox_open", "right"); t.Go("tbox", "tboxin", null, "tbox_open", "right");
        t.Look("left", "garden", "雪の庭。\n石どうろうに、\n火がともっている。"); t.Look("left", "cat", "三毛ねこが、\nまるくなって、ねむっている。"); t.Look("left", "tea", "お茶は、まだあたたかい。\n今、だれかいたのだろうか。"); t.Look("right", "tansu", "古いたんす。\nどの引き出しも、からっぽだ。"); t.Look("right", "fuji", "雪の山の絵だ。"); t.Look("right", "yukata", "紺色のゆかた。\nわたしに、ちょうどいい大きさだ。"); t.Look("back", "sign", "「湯気千里」と書いてある。");
        t.Look("fusuma", "fusuma", "金色のふすま。\n鶴と、亀と、松の絵だ。"); t.Look("tbox", "tbox", "鶴、亀、松と書いてある。\n三つの数字を合わせるようだ。"); t.Dials("tbox", "tbox", "k", Numbers, new[] { 5, 2, 3 }, "tbox_open", "コトン。\n小箱の引き出しが開いた。", "tboxin"); t.Take("tboxin", "cord", "cord"); t.Layer("tboxin_none", "got_cord"); t.Look("andon", "andon", "ひょうたん、富士山、\n木の葉、おうぎの影だ。", "lamp");
        t.Look("chest", "chest", "絵のついたボタンが四つ。"); t.Buttons("chest", "chest", "c", new[] { 1, 0, 3, 2 }, "chest_open", "カチリ。\n赤い箱が開いた。", "順番がちがうようだ。", "chestin"); t.Take("chestin", "tag", "tag");
        foreach (var spot in new[] { "hole", "locker" }) t.Use("locker", spot, "tag", "locker_open", "カチャ。\n「ほ」の戸が開いた。", "lockerin"); t.Look("locker", "hole", "ここだけ、木の札がない。", "!locker_open"); t.Look("locker", "locker", "げた箱だ。\n木の札が、鍵になっている。", "!locker_open"); t.Take("lockerin", "card", "card");
        foreach (var spot in new[] { "gap", "table" }) t.Use("table", spot, "card", "cards", "花札が四枚そろった。"); t.Look("table", "gap", "一枚分、あいている。", "!cards"); t.Look("table", "table", "花札がならんでいる。\n一枚足りない。", "!cards"); foreach (var spot in new[] { "gap", "table" }) t.Look("table", spot, "月、桜、松、梅。\nそれぞれ、何月の花だろう。", "cards");
        t.Look("door", "door", "湯殿への戸だ。\n鍵がかかっている。", "!door_open"); t.Look("door", "lock", "「湯殿」と書いてある。\n四つの数字で開くようだ。", "!door_open"); t.Dials("door", "door", "n", Numbers, new[] { 8, 3, 1, 2 }, "door_open", "カラカラカラ。\n湯殿の戸が開いた。", "main", "cards"); foreach (var b in new[] { "n0", "n1", "n2", "n3" }) t.Look("door", b, "手がかりが、まだ足りない。\n部屋の中を見てみよう。", "!cards");
        t.Layer("main_lamp", "lamp"); t.Layer("main_open", "door_open"); t.Layer("safein_none", "got_bulb"); t.Layer("andon_on", "lamp"); t.Layer("chestin_none", "got_tag"); t.Layer("lockerin_none", "got_card"); t.Layer("table_cards", "cards");
        t.Goal("got_bulb", new[] { "左に、打ちかけの碁がある。", "黒い石だけを見よう。\n三つの数字に見えないだろうか。", "黒い石は472。\n床の間の金庫を472にして、\n中の電球を取る。" }, "lock safe", "safein bulb");
        t.Goal("bulb_in", new[] { "明かりのつかないものがある。", "右の大きな行灯に、\n電球がない。", "電球を選んで、\n行灯をタップする。" }, "andon andon bulb");
        t.Goal("got_cord", new[] { "行灯の、引くひもがない。\n右のたんすの上に、\n赤い小箱がある。", "鶴、亀、松の数は？\nうしろのふすまの絵を\n数えてみよう。", "鶴5、亀2、松3。\n小箱を523にして、\n中のひもを取る。" }, "lock tbox", "tboxin cord");
        t.Goal("lamp", new[] { "ひもがあれば、\n明かりがつく。", "電球を入れた行灯を見よう。", "引きひもを選んで、\n行灯をタップする。" }, "andon andon cord");
        t.Goal("got_tag", new[] { "行灯の紙に、影が出ている。", "左から順に見て、\n赤い箱のボタンを押そう。", "ひょうたん、富士山、\n木の葉、おうぎの順に押す。\n中の札を取る。" }, "lock chest", "chestin tag");
        t.Goal("locker_open", new[] { "札には「ほ」と書いてある。", "右奥のげた箱に、\n札のない戸がある。", "木の札を選んで、\n「ほ」の戸をタップする。" }, "locker hole tag");
        t.Goal("got_card", new[] { "げた箱の戸が開いた。", "げたの上に、何かある。", "げた箱をタップして、\n松の札を取る。" }, "lockerin card");
        t.Goal("cards", new[] { "花札は、四枚で一組。", "机の上に、\n一枚分あいた場所がある。", "松の札を選んで、\nあいた場所をタップする。" }, "table gap card");
        t.Goal("door_open", new[] { "花札の花は、\nそれぞれ何月の花だろう。", "掛け軸の「花ごよみ」で、\n左の札から順に調べよう。", "月8、桜3、松1、梅2。\n奥の戸を8312にする。" }, "lock door");
        t.Goal("end", new[] { "戸が開いている。", "湯殿へ行ってみよう。", "奥の戸をタップして、\n「つぎへ」を押す。" });
        return t;
    }
}
