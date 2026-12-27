using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

public class BarraAlsalfeh : MonoBehaviour
{
    class Cat
    {
        public string name, key; public Color top, bottom; public string[] words;
        public Cat(string n, string k, string t, string b, string w)
        { name = n; key = k; top = Hex(t); bottom = Hex(b); words = w.Split(','); }
    }
    readonly Cat[] cats = {
        new Cat("أكلات","food","#E8871E","#7A2E0E","منسف,فلافل,مقلوبة,ورق دوالي,شاورما,كنافة,حمص,ملوخية,بيتزا,سوشي,مسخن,كبة,مجدرة,برغر,معكرونة,قطايف"),
        new Cat("ملابس","clothes","#B5479A","#3D1A52","جاكيت,بنطلون,فستان,بيجامة,كرافة,جرابات,طاقية,شماغ,عباية,بوط,شحاطة,قفازات"),
        new Cat("مسلسلات","series","#2F5D9F","#101B3A","باب الحارة,ضيعة ضايعة,الهيبة,طاش ما طاش,التغريبة الفلسطينية,الزير سالم,المؤسس عثمان,Friends,Breaking Bad,Squid Game"),
        new Cat("أفلام","movies","#8E1F2F","#14080C","تيتانيك,الرسالة,عمر المختار,الفيل الأزرق,عسل أسود,اللمبي,Avatar,Inception,Joker,Home Alone"),
        new Cat("كرة قدم","football","#2E9E4F","#0B3D22","ميسي,رونالدو,محمد صلاح,مبابي,ريال مدريد,برشلونة,ليفربول,ضربة جزاء,تسلل,حارس المرمى,الحكم,كأس العالم"),
        new Cat("حيوانات","animals","#8A9A2B","#3A2F10","جمل,أسد,بطريق,زرافة,قطة,دلفين,حرذون,حصان,نحلة,سلحفاة,فيل,ذيب,خروف,ديك,تمساح,قنفذ"),
        new Cat("أعضاء الجسم","body","#D4556A","#4A1020","القلب,الدماغ,الرئة,الكبد,المعدة,الكلى,العين,الأذن,اللسان,الأنف,الركبة,الكوع"),
        new Cat("أماكن","places","#1F9BB0","#0A3344","مطار,مستشفى,مدرسة,البحر,السوق,مطعم,صالون حلاقة,سينما,ملعب,عرس"),
        new Cat("أشياء","things","#6C6F86","#23243A","مكنسة,ثلاجة,أرجيلة,شاحن,مخدة,مفتاح,ريموت,شمسية,مراية,ساعة"),
        new Cat("مهن","jobs","#C79A1B","#4A3205","دكتور,خباز,طيار,معلم,حلاق,ميكانيكي,شرطي,مهندس,مزارع,ممثل"),
        new Cat("فواكه وخضار","fruit","#3E9B46","#133517","بطيخ,موز,تفاح,مانجا,فراولة,خيار,بندورة,باذنجان,بصل,جزر"),
        new Cat("دول","countries","#1D75B0","#07263B","فلسطين,الأردن,سوريا,لبنان,مصر,السعودية,المغرب,تركيا,اليابان,البرازيل"),
        new Cat("مواصلات","transport","#60707F","#1D252E","سيارة,باص,طيارة,قطار,سفينة,بسكليت,ماتور,تكسي,هليكوبتر,صاروخ"),
        new Cat("رياضة","sports","#D9601E","#4A1C06","سباحة,ملاكمة,كرة سلة,تنس,كاراتيه,ركوب خيل,جري,رفع أثقال,كرة طائرة,تزلج"),
        new Cat("مدرسة","school","#6C55C0","#251A50","قلم,ممحاة,مسطرة,دفتر,شنطة,سبورة,براية,مقص,امتحان,الفرصة"),
        new Cat("سيارات","cars","#B02A2A","#330808","تويوتا,مرسيدس,فيراري,جيب,دولاب,مقود,بريك,محرك,بنزين,زامور")
    };

    readonly int[] prices = { 0,0,4000,5000,7000,200,2000,10000,100,700,300,3000,1000,1500,500,8000 };
    readonly string[] enNames = { "Food",
        "Clothes",
        "TV series",
        "Movies",
        "Football",
        "Animals",
        "Body parts",
        "Places",
        "Things",
        "Jobs",
        "Fruit and veg",
        "Countries",
        "Transport",
        "Sports",
        "School",
        "Cars" };
    readonly string[] enWords = {
        "Mansaf,Falafel,Maqluba,Grape leaves,Shawarma,Knafeh,Hummus,Molokhia,Pizza,Sushi,Musakhan,Kibbeh,Mujadara,Burger,Pasta,Qatayef",
        "Jacket,Trousers,Dress,Pyjamas,Tie,Socks,Cap,Shemagh,Abaya,Boots,Slippers,Gloves",
        "Bab Al-Hara,Dayaa Dayaa,Al Hayba,Tash Ma Tash,Palestinian Exodus,Al-Zeer Salem,Kurulus Osman,Friends,Breaking Bad,Squid Game",
        "Titanic,The Message,Omar Mukhtar,The Blue Elephant,Black Honey,El Limby,Avatar,Inception,Joker,Home Alone",
        "Messi,Ronaldo,Mohamed Salah,Mbappé,Real Madrid,Barcelona,Liverpool,Penalty,Offside,Goalkeeper,Referee,World Cup",
        "Camel,Lion,Penguin,Giraffe,Cat,Dolphin,Lizard,Horse,Bee,Turtle,Elephant,Wolf,Sheep,Rooster,Crocodile,Hedgehog,Parrot,Octopus",
        "Heart,Brain,Lung,Liver,Stomach,Kidneys,Eye,Ear,Tongue,Nose,Knee,Elbow",
        "Airport,Hospital,School building,Sea,Market,Restaurant,Barbershop,Cinema,Stadium,Wedding",
        "Broom,Fridge,Shisha,Charger,Pillow,Key,Remote,Umbrella,Mirror,Clock",
        "Doctor,Baker,Pilot,Teacher,Barber,Mechanic,Police officer,Engineer,Farmer,Actor",
        "Watermelon,Banana,Apple,Mango,Strawberry,Cucumber,Tomato,Eggplant,Onion,Carrot",
        "Palestine,Jordan,Syria,Lebanon,Egypt,Saudi Arabia,Morocco,Turkey,Japan,Brazil",
        "Car,Bus,Plane,Train,Ship,Bicycle,Motorbike,Taxi,Helicopter,Rocket",
        "Swimming,Boxing,Basketball,Tennis,Karate,Horse riding,Running,Weightlifting,Volleyball,Skiing",
        "Pen,Eraser,Ruler,Notebook,Backpack,Blackboard,Sharpener,Scissors,Exam,Break time",
        "Toyota,Mercedes,Ferrari,Jeep,Tyre,Steering wheel,Brake,Engine,Petrol,Horn" };

    public Font arabicFont;
    enum S { Home, Setup, Store, Buy, Settings, Pass, Secret, Ask, Vote, Guess, Result }
    S screen = S.Home;
    readonly List<string> players = new List<string> { "", "", "" };
    int[] scores, votes;
    int cat, turn, outsider, coins, owned, picked = -1;
    string word, message = "", code = "";
    bool en, showCode;
    float volume, pickedAt;
    List<string> options;
    Texture2D[] backgrounds;
    AudioSource audioSource; AudioClip click;
    Vector2 scroll;
    GUIStyle label, title, button, field;

    void Awake()
    {
        Application.targetFrameRate = 120;
        coins = PlayerPrefs.GetInt("coins"); owned = PlayerPrefs.GetInt("owned");
        en = PlayerPrefs.GetInt("en") == 1; volume = PlayerPrefs.GetFloat("vol", 0.5f);
        backgrounds = cats.Select(c => Resources.Load<Texture2D>("Backgrounds/" + c.key) ?? Gradient(c.top, c.bottom)).ToArray();
        audioSource = gameObject.AddComponent<AudioSource>();
        var data = new float[2000];
        for (int i = 0; i < data.Length; i++) data[i] = Mathf.Sin(i * 0.085f) * (1f - i / 2000f) * 0.3f;
        click = AudioClip.Create("click", data.Length, 1, 44100, false);
        click.SetData(data, 0);
    }

    void Save()
    {
        PlayerPrefs.SetInt("coins", coins); PlayerPrefs.SetInt("owned", owned);
        PlayerPrefs.SetInt("en", en ? 1 : 0); PlayerPrefs.SetFloat("vol", volume);
        PlayerPrefs.Save();
    }

    bool Has(int i) => prices[i] == 0 || (owned & (1 << i)) != 0;
    string L(string a, string e) => en ? e : a;
    string CatName(int i) => L(cats[i].name, enNames[i]);
    string W(string w) => en ? enWords[cat].Split(',')[Array.IndexOf(cats[cat].words, w)] : w;
    static string Sum(int m, int c) => ((m * 31L + c * 17L + 7919) % 46656).ToString();

    void Update()
    {
        if (screen == S.Guess && picked >= 0 && Time.time - pickedAt > 2.5f) screen = S.Result;
    }

    void OnGUI()
    {
        if (label == null) Styles();
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), backgrounds[cat], ScaleMode.ScaleAndCrop);
        float scale = Mathf.Min(Screen.width / 480f, Screen.height / 800f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        float width = Screen.width / scale;

        if (screen <= S.Settings && screen != S.Buy &&
            GUI.Button(new Rect(width - 190, 12, 178, 54), Ar(coins + " " + L("سالفة", "coins") + "  +"), button))
        { Click(); screen = S.Buy; }

        GUILayout.BeginArea(new Rect((width - 440) / 2, 80, 440, Screen.height / scale - 90));
        scroll = GUILayout.BeginScrollView(scroll);
        switch (screen)
        {
            case S.Home:
                H(L("مين برا السالفة؟", "Who's out of the loop?"));
                if (B(L("ابدأ سالفة", "Start a Salfeh"))) screen = S.Setup;
                break;
            case S.Setup: Setup(); break;
            case S.Store:
                H(L("المتجر", "Store")); T(message);
                for (int i = 0; i < cats.Length; i++)
                {
                    if (prices[i] == 0) continue;
                    if (Has(i)) { T("✓ " + CatName(i)); continue; }
                    if (!B(CatName(i) + " : " + prices[i])) continue;
                    if (coins < prices[i]) message = L("رصيدك ما بكفي", "Not enough coins");
                    else { coins -= prices[i]; owned |= 1 << i; cat = i; message = L("انفتحت!", "Unlocked!"); Save(); }
                }
                Back();
                break;
            case S.Buy:
                H(L("شراء عملات", "Buy coins"));
                T(L("الدفع الإلكتروني لسا مش مفعل", "Payment isn't set up yet"));
                Back();
                break;
            case S.Settings: Settings(); break;
            case S.Pass:
                T(L("أعطوا الموبايل لـ", "Pass the phone to")); H(players[turn]);
                if (B(L("أنا هو، ورجيني", "That's me, show me"))) screen = S.Secret;
                break;
            case S.Secret:
                T(L("الفئة: ", "Category: ") + CatName(cat));
                if (turn == outsider) H(L("إنت برا السالفة!", "You're out of the loop!"));
                else { T(L("الكلمة السرية", "The secret word")); H(W(word)); }
                if (B(L("خبي ومرر", "Hide and pass")))
                {
                    turn++;
                    if (turn < players.Count) screen = S.Pass; else { turn = 0; screen = S.Ask; }
                }
                break;
            case S.Ask:
                H(players[turn]); T(L("اسأل", "asks")); H(players[(turn + 1) % players.Count]);
                if (B(L("التالي", "Next")) && ++turn == players.Count) { turn = 0; screen = S.Vote; }
                break;
            case S.Vote: Vote(); break;
            case S.Guess: Guess(); break;
            case S.Result:
                H(options[picked] == word ? L("حزرها!", "Correct!") : L("ما حزرها!", "Wrong guess!"));
                T(L("الكلمة كانت", "The word was")); H(W(word));
                T(L("ربحتوا 10 عملات", "You won 10 coins"));
                foreach (var i in Enumerable.Range(0, players.Count).OrderByDescending(i => scores[i]))
                { T(players[i]); T(scores[i].ToString()); }
                if (B(L("جولة جديدة", "New round"))) NewRound();
                if (B(L("غير اللاعبين أو الفئة", "Change players or category"))) screen = S.Setup;
                break;
        }
        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    void Back() { if (B(L("رجوع", "Back"))) { message = ""; showCode = false; screen = S.Setup; } }

    void Setup()
    {
        for (int i = 0; i < players.Count; i++)
        {
            GUILayout.BeginHorizontal();
            players[i] = GUILayout.TextField(players[i], 14, field, GUILayout.Width(215));
            GUILayout.Label(Ar(players[i].Length > 0 ? players[i] : L("اسم اللاعب ", "Player ") + (i + 1)), label, GUILayout.Width(200));
            GUILayout.EndHorizontal();
        }
        if (players.Count < 10 && B(L("ضيف لاعب", "Add player"))) players.Add("");
        if (players.Count > 3 && B(L("شيل آخر لاعب", "Remove last player"))) players.RemoveAt(players.Count - 1);
        for (int i = 0; i < cats.Length; i++)
            if (B((i == cat ? "* " : "") + CatName(i) + (Has(i) ? "" : " (" + prices[i] + ")")))
            { if (Has(i)) cat = i; else screen = S.Store; }
        if (B(L("يلا نبلش", "Start round")))
        {
            for (int i = 0; i < players.Count; i++)
                if (players[i].Trim() == "") players[i] = L("لاعب ", "Player ") + (i + 1);
            scores = new int[players.Count];
            NewRound();
        }
        if (B(L("المتجر", "Store"))) screen = S.Store;
        if (B(L("الإعدادات", "Settings"))) screen = S.Settings;
    }

    void Settings()
    {
        H(L("الإعدادات", "Settings"));
        if (B(en ? "العربية" : "English")) { en = !en; Save(); }
        T(L("مستوى الصوت", "Sound volume"));
        float v = GUILayout.HorizontalSlider(volume, 0, 1, GUILayout.Height(30));
        if (v != volume) { volume = v; Save(); }
        T(L("رمز الاسترجاع (لا تورجيه لحدا)", "Recovery code (keep it private)"));
        if (showCode) GUILayout.TextField(owned + "-" + coins + "-" + Sum(owned, coins), field);
        else if (B(L("اظهر الرمز", "Show code"))) showCode = true;
        code = GUILayout.TextField(code, field);
        if (B(L("استرجع", "Restore")))
        {
            var x = code.Trim().Split('-');
            if (x.Length == 3 && int.TryParse(x[0], out int m) && int.TryParse(x[1], out int c) && m >= 0 && c >= 0 && Sum(m, c) == x[2])
            { owned = m; coins = c; Save(); message = L("رجعت أغراضك!", "Items restored!"); }
            else message = L("الرمز غلط", "Wrong code");
        }
        T(message);
        Back();
    }

    void Vote()
    {
        H(players[turn]); T(L("مين برا السالفة؟ صوت بالسر", "Who's out? Vote secretly"));
        for (int i = 0; i < players.Count; i++)
        {
            if (i == turn || !B(players[i])) continue;
            votes[turn] = i;
            if (++turn < players.Count) return;
            for (int v = 0; v < votes.Length; v++)
                if (v != outsider && votes[v] == outsider) scores[v] += 100;
            options = cats[cat].words.Where(w => w != word).OrderBy(_ => UnityEngine.Random.value).Take(5)
                .Append(word).OrderBy(_ => UnityEngine.Random.value).ToList();
            picked = -1;
            screen = S.Guess;
            return;
        }
    }

    void Guess()
    {
        if (picked >= 0 && options[picked] != word)
            T(L("محاولة حلوة يا بطل، كمل!", "Great try, champ. Keep going!"));
        H(players[outsider]); T(L("شو كانت الكلمة؟", "What was the word?"));
        for (int i = 0; i < options.Count; i++)
        {
            if (picked >= 0)
                GUI.backgroundColor = options[i] == word ? Color.green : i == picked ? Color.red : Color.white;
            if (B(W(options[i])) && picked < 0)
            {
                picked = i; pickedAt = Time.time;
                if (options[i] == word) scores[outsider] += 100;
                coins += 10; Save();
            }
            GUI.backgroundColor = Color.white;
        }
    }

    void NewRound()
    {
        word = cats[cat].words[UnityEngine.Random.Range(0, cats[cat].words.Length)];
        outsider = UnityEngine.Random.Range(0, players.Count);
        votes = new int[players.Count];
        turn = 0;
        screen = S.Pass;
    }

    void Styles()
    {
        label = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter, wordWrap = false };
        if (arabicFont) label.font = arabicFont;
        label.normal.textColor = Color.white;
        title = new GUIStyle(label) { fontSize = 40, fontStyle = FontStyle.Bold };
        button = new GUIStyle(GUI.skin.button) { fontSize = 24, fixedHeight = 54, margin = new RectOffset(8, 8, 6, 6) };
        field = new GUIStyle(GUI.skin.textField) { fontSize = 24, fixedHeight = 44, alignment = TextAnchor.MiddleCenter };
        if (arabicFont) button.font = field.font = arabicFont;
    }

    void Click() => audioSource.PlayOneShot(click, volume);
    void T(string s) => GUILayout.Label(Ar(s), label);
    void H(string s) => GUILayout.Label(Ar(s), title);
    bool B(string s)
    {
        if (!GUILayout.Button(Ar(s), button)) return false;
        Click();
        return true;
    }
    string Ar(string s) => en ? Regex.Replace(s, "[\u0621-\u064A][\u0621-\u064A ]*", m => Shape(m.Value)) : Shape(s);

    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

    static Texture2D Gradient(Color top, Color bottom)
    {
        var t = new Texture2D(90, 160);
        for (int x = 0; x < 90; x++)
            for (int y = 0; y < 160; y++)
            {
                var c = Color.Lerp(bottom, top, y / 159f);
                if (Vector2.Distance(new Vector2(x, y), new Vector2(75, 140)) < 35 ||
                    Vector2.Distance(new Vector2(x, y), new Vector2(10, 25)) < 45)
                    c = Color.Lerp(c, Color.white, 0.07f);
                t.SetPixel(x, y, c);
            }
        t.Apply();
        return t;
    }

    // Unity ما بتشبك الحروف العربية لحالها، فهاد الجزء بيشبكها وبيرتبها من اليمين
    static string Shape(string s)
    {
        const string letters = "ءآأؤإئابةتثجحخدذرزسشصضطظعغفقكلمنهوىي";
        const string forms = "122224242444442222444444444444444224";
        var sizes = forms.Select(c => c - '0').ToArray();
        var start = new int[letters.Length];
        for (int i = 0, code = 0xFE80; i < letters.Length; code += sizes[i], i++) start[i] = code;

        var outp = new StringBuilder();
        bool joinPrev = false;
        for (int i = 0; i < s.Length; i++)
        {
            int k = letters.IndexOf(s[i]);
            if (k < 0) { outp.Append(s[i]); joinPrev = false; continue; }
            bool prev = joinPrev && sizes[k] > 1;
            int alef = s[i] == 'ل' && i + 1 < s.Length ? "آأإا".IndexOf(s[i + 1]) : -1;
            if (alef >= 0)
            {
                outp.Append((char)(0xFEF5 + alef * 2 + (prev ? 1 : 0)));
                i++; joinPrev = false; continue;
            }
            bool next = sizes[k] == 4 && i + 1 < s.Length && letters.IndexOf(s[i + 1]) > 0;
            int form = prev ? (next ? 3 : 1) : (next ? 2 : 0);
            outp.Append((char)(start[k] + form));
            joinPrev = next;
        }

        var r = outp.ToString().ToCharArray();
        Array.Reverse(r);
        Func<char, bool> ltr = c => c < 128 && char.IsLetterOrDigit(c);
        for (int i = 0; i < r.Length; i++)
        {
            if (!ltr(r[i])) continue;
            int end = i;
            for (int j = i + 1; j < r.Length && (ltr(r[j]) || r[j] == ' '); j++)
                if (ltr(r[j])) end = j;
            Array.Reverse(r, i, end - i + 1);
            i = end;
        }
        return new string(r);
    }
}
