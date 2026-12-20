using System.Collections.Generic;

namespace Hopeless.EditorTools
{
    /// <summary>An enemy placed in a level: 'F' = Whisper (Fısıltı), 'A' = Weight (Ağırlık).</summary>
    public class EnemySpawn
    {
        public char Type;
        public (int x, int y) Cell;
        public (int x, int y)[] Route;

        public EnemySpawn(char type, int x, int y, params (int, int)[] route)
        {
            Type = type;
            Cell = (x, y);
            Route = route;
        }
    }

    /// <summary>All data that describes one level: map, enemies, texts and mood.</summary>
    public class LevelDefinition
    {
        public string SceneName;
        public string NextScene;           // empty = last level (victory)
        public LevelLayout Map;
        public readonly List<EnemySpawn> Enemies = new List<EnemySpawn>();

        // tiles used for the floor characters
        public string FloorMain, FloorAlt, FloorGrass = "floor_grass", Wall, PitTile;
        public string TableSprite = "table";

        public int StartMinutes, EndMinutes;
        public int DoorRequiredMemories = 2;
        public float WaveInterval = 38f;   // calm seconds between despair waves
        public float AmbientIntensity = 0.16f;
        public float[] AmbientColor = { 0.45f, 0.5f, 0.85f };
        public bool Dawn;                 // light slowly turns to morning as you progress
        public NightmareScene Nightmare;  // only the first level opens with one
        public string AccidentLine;       // shown once at the accident crossroads ('K')
        public string AccidentReply;      // ...and what the lying voice says about it

        // --- story ---
        public string ChapterTitle;
        public string[] IntroPages = new string[0];   // full-screen pages before the level
        public string[] OutroPages = new string[0];   // full-screen pages after reaching the exit
        public string[] WhisperLines = new string[0]; // what the voices say when hope is low (also spoken aloud)
        public string[] IntroLines;
        public string[] MemoryTexts;      // in reading order of the 'M' cells
        public string[] MessageTexts;     // in reading order of the 'S' cells
        public string[] MessageReplies = new string[0]; // the lying voice answers each message (same order)
        public readonly Dictionary<char, string> Hints = new Dictionary<char, string>();

        public LevelDefinition Enemy(char type, int x, int y, params (int, int)[] route)
        {
            Enemies.Add(new EnemySpawn(type, x, y, route));
            return this;
        }
    }

    /// <summary>Texts of the playable nightmare the game opens with (see NightmarePrologue).</summary>
    public class NightmareScene
    {
        // Alihan's own words, shown in a speech bubble over his head:
        // [0] he sees Kuzgun, [1] he sees Ece on it, [2] when it slips away, [3] when Ece does not get up
        public string[] Lines;
        public string CallVoice;    // Ece, laughing on the back seat
        public string WarningVoice; // Ece, just before the crash
        public string ShadowVoice;  // what the darkness answers
        public string WakeLine;     // first thought after waking up
        public string Denial;       // Alihan, while the voices pile up
        public string[] GuiltLines; // the voices at the end of the nightmare: they get faster and louder, then all at once
    }

    public static class LevelDefinitions
    {
        public const string MainMenu = "MainMenu";
        public const string Level1 = "Level1_Ev";
        public const string Level2 = "Level2_Okul";
        public const string Level3 = "Level3_Metro";
        public const string Level4 = "Level4_Sokak";

        /// <summary>Every level in play order.</summary>
        public static LevelDefinition[] All() => new[] { Home(), School(), Metro(), Street() };

        public const string VictoryText =
            "Umutsuzluk yok olmadı. Ama artık sesini tanıyorum: yalan söylüyor.\nVe onunla tek başıma değilim.\n\n" +
            "Zor zamanlarda bir arkadaşına, ailene ya da bir uzmana ulaşmak güçlü olmaktır.";

        // =====================================================================
        // Level 1 - Ev (home). Teaches every mechanic, one room at a time.
        // =====================================================================
        public static LevelDefinition Home()
        {
            var m = new LevelLayout(40, 56);

            // Bedroom (start): carpet, a lit lamp, the first message.
            m.Fill(1, 1, 8, 7, ',').Put(6, 2, 'l').Put(3, 4, 'P').Put(5, 4, '1').Put(2, 6, 'S').Put(2, 3, 'Z');

            // The nightmare: a night street with shops on both sides and a crossroads, where the car comes
            // down the side road. Two lanes with a dashed middle line, sidewalks, zebra crossings; the walls
            // along it are drawn as shop fronts and roofs (SceneFactory.WallTile). Far enough below the house
            // that the camera never shows both; only the opening scene uses it.
            m.Fill(2, 43, 36, 2, '=').Fill(2, 49, 36, 2, '=');          // sidewalks
            m.Fill(2, 45, 36, 4, ':').Fill(2, 46, 36, 1, '_');          // road, middle line under row 46
            m.Fill(28, 36, 4, 20, ':').Fill(29, 36, 1, 20, '|');        // side road, middle line right of column 29
            m.Fill(28, 45, 4, 4, ':');                                   // the crossing itself has no lines
            m.Fill(28, 43, 4, 2, '%').Fill(28, 49, 4, 2, '%');          // zebra crossings over the side road
            m.Put(3, 47, 'N').Put(11, 47, 'G');                          // eastbound lane

            // Hallway with a broken floor (1-wide pit) - learn to dash.
            m.Fill(10, 3, 21, 3, '.').Put(9, 4, '.').Fill(15, 3, 1, 3, 'O').Put(12, 4, '2');
            m.Put(20, 6, '.').Put(28, 6, '.');                      // doors into the two rooms below

            // Living room: a Whisper behind glass shows how sight works. Lamp to switch on.
            m.Fill(10, 7, 15, 9, '.').Put(10, 8, 'M').Put(13, 8, 'T').Put(14, 8, 'T')
             .Put(22, 8, 'L').Put(19, 9, '3').Put(21, 10, '4');
            m.Fill(10, 11, 8, 1, 'g').Fill(17, 12, 1, 4, 'g');      // glass pen

            // Kitchen: a free Whisper patrols - use the flare. A box to push.
            m.Put(25, 13, '.').Fill(26, 7, 13, 9, '.').Fill(30, 7, 5, 1, 'T').Put(27, 8, '5').Put(36, 8, 'M')
             .Put(30, 11, 'B').Put(36, 15, 'M');

            // Door (needs memories) to the stairwell and exit.
            m.Put(32, 16, 'D');
            m.Fill(26, 17, 13, 6, '.').Put(28, 18, 'l').Put(31, 18, '6').Put(36, 20, 'E');

            var def = new LevelDefinition
            {
                SceneName = Level1,
                NextScene = Level2,
                Map = m,
                FloorMain = "floor_wood",
                FloorAlt = "floor_carpet",
                Wall = "wall_interior",
                PitTile = "pit_floor",
                StartMinutes = 3 * 60,
                EndMinutes = 3 * 60 + 40,
                DoorRequiredMemories = 2,
                WaveInterval = 45f,
                AmbientIntensity = 0.16f,
                ChapterTitle = "1. Bölüm: Ev",
                Nightmare = new NightmareScene
                {
                    Lines = new[] { "Kuzgun?! Sen... çalışıyor musun?", "Ece?! Ne işin var orada?", "Ece, in oradan! Bekle!", "ECE!" },
                    CallVoice = "Hadi Alihan! Daha hızlı!",
                    WarningVoice = "Alihan... yavaşla.",
                    ShadowVoice = "Senin yüzünden.",
                    WakeLine = "...Yine o gece. Yine aynı rüya.",
                    Denial = "Hayır... Hayır, ben...",
                    // The guilt speaks. It also lies: Ece is alive (the lying voice of the whole game starts here).
                    GuiltLines = new[]
                    {
                        "Ece öldü.", "Senin yüzünden öldü.", "Yavaşlamadın.", "Frene basmadın.",
                        "Onu sen bindirdin.", "Daha hızlı dedi, sen de dinledin.", "Sen yaşıyorsun. O değil.", "Katil.",
                    },
                },
                IntroPages = new[]
                {
                    "Hep aynı rüya.\nIslak bir yol. Kuzgun'un farı yanıyor, Ece arkada gülüyor. Ben koştukça uzaklaşıyorlar.\n\nSonra iki far. Bir fren sesi. Ve karanlık bana kendi sesimle konuşuyor.",
                    "Kuzgun'u geçen yaz tamirhanede çırak olarak çalışıp aldım. Hurdaya dönmüş eski bir 125'likti.\nÜç ay boyunca her akşam parça parça topladım. Gece kadar siyah olduğu için adını Kuzgun koydum.\n\nOnunla her yere giderdim. En çok da Ece'yle sahile.",
                    "Bahar sonunda yağmurlu bir gece Ece arkamdaydı. \"Daha hızlı!\" diye gülüyordu.\nAlt geçidin ağzındaki kavşakta asfalt ıslaktı. Fren tutmadı.\n\nBenim bacağım kırıldı, Ece'nin bileği. Kuzgun bir daha çalışmadı.",
                    "O gece acilde nöbetçi hemşire annemdi. Elimi sabaha kadar bırakmadı:\n\"Korkma oğlum. Sabah olacak.\"\n\nSonra sınava alçılı bacakla girdim ve kaldım. Ece'nin yüzüne bakamadım.\nTelefonlara çıkmamaya başladım. Önce bir gün. Sonra bir hafta. Sonra üç ay.",
                    "Saat 03:00. Annem yine gece nöbetinde. Ter içinde uyandım ama karanlık uyanmadı.\n\nHâlâ biri fısıldıyor.\nVe sesi benim sesime çok benziyor.",
                },
                // The lying voice starts small: guilt, and the first lie about Ece.
                WhisperLines = new[] { "Senin yüzünden.", "Daha hızlı, değil mi?", "Ece seni affetmedi.", "Bir daha binemezsin.", "Acıdığı için yazıyor.", "Saklan." },
                IntroLines = new[] { "Bacağım yine sızlıyor. Artık uyuyamam.", "Telefon titriyor... Üç aydır ilk kez bakmak istiyorum." },
                MemoryTexts = new[]
                {
                    "Kuzgun'la ilk günümüzün fotoğrafı. Ellerim yağ içinde, yüzümde kocaman bir gülüş. Bu da bendim.",
                    "Annemin notu: \"Alihan, yemeğin fırında. Konuşmak istersen beni uyandır. Saat kaç olursa olsun.\"",
                    "Askıdaki kaskım. Camı çatlak. Üç aydır ne atabildim ne takabildim.",
                },
                MessageTexts = new[] { "Ece: \"Alihan, uyanık mısın? Bileğim iyileşti, bak, kalemi bile tutabiliyorum. Kızgın değilim. Hiç olmadım. Gelsene.\"" },
                MessageReplies = new[] { "Acıdığı için yazdı. Gitme." },
            };

            def.Enemy('F', 12, 13, (10, 12), (16, 15), (12, 15));                       // trapped behind glass
            def.Enemy('F', 20, 14, (19, 14), (23, 14), (23, 11), (19, 11));             // living room patrol
            def.Enemy('F', 32, 10, (28, 9), (37, 9), (37, 14), (28, 14));               // kitchen patrol

            def.Hints['1'] = "[WASD / Sol çubuk] Yürü";
            def.Hints['2'] = "[Space / A] Atıl - kırık zeminin üstünden atlayabilirsin. Umudun azken bacağın sızlar, atılışın kısalır";
            def.Hints['3'] = "Gölgeler ışığını görür. [Shift / LT] basılı tut: ışığını kıs, sessizce yürü";
            def.Hints['4'] = "[E / Y] Lambayı yak - ışık gölgeleri uzak tutar ve yanında nefes alırsın";
            def.Hints['5'] = "[F / Sol tık / X] Selektör: Kuzgun'un farı gibi ışığını bir anda patlat. Gölgeleri iter ama umut harcar ve ses çıkarır";
            def.Hints['6'] = "Merdivenden in. Kuzgun otoparkta, brandanın altında. Bakmadan geçeceğim. Ece'nin evi şehrin öbür ucunda.";
            return def;
        }

        // =====================================================================
        // Level 2 - Okul (the old high school). One long corridor, rooms on both sides, two ways around the pit.
        // =====================================================================
        public static LevelDefinition School()
        {
            var m = new LevelLayout(62, 34);

            // Back yard (start) and the back door into the corridor.
            m.Fill(2, 20, 8, 7, ';').Fill(5, 17, 1, 3, '.').Put(4, 24, 'P').Put(8, 21, 'l').Put(5, 21, '1');
            m.Put(2, 26, 'b').Put(3, 26, 'b').Put(9, 26, 'b');

            // Main corridor with a collapsed floor (2 wide) in the middle.
            m.Fill(2, 14, 56, 3, '.').Fill(31, 14, 2, 3, 'O');
            m.Put(16, 14, 'L').Put(29, 14, 'L').Put(46, 14, 'L').Put(18, 16, 'S').Put(27, 15, '2');

            // Two classrooms: rows of desks to hide behind.
            m.Fill(3, 4, 12, 8, '.').Fill(8, 12, 1, 2, '.').Put(13, 4, 'M').Put(9, 11, '3');
            m.Fill(18, 4, 12, 8, '.').Fill(23, 12, 1, 2, '.').Put(28, 4, 'M').Put(19, 4, 'L');
            foreach (int row in new[] { 6, 9 })
                foreach (int x in new[] { 5, 9, 20, 25 }) m.Fill(x, row, 2, 1, 'T');

            // Gym: the long way around the pit. Boxes can block a chaser.
            m.Fill(20, 20, 24, 10, ',').Fill(26, 17, 1, 3, '.').Fill(39, 17, 1, 3, '.');
            m.Put(30, 24, 'B').Put(33, 22, 'B').Put(35, 26, 'B').Put(32, 29, 'L').Put(21, 28, 'M').Put(42, 28, 'C');

            // Library: narrow aisles between the shelves.
            m.Fill(35, 3, 14, 9, ',').Fill(42, 12, 1, 2, '.').Put(35, 4, 'M').Put(48, 4, 'S');
            foreach (int x in new[] { 37, 40, 44, 47 }) m.Fill(x, 5, 1, 5, 'T');

            // Teachers' room, and the front door.
            m.Fill(52, 5, 6, 7, '.').Fill(54, 12, 1, 2, '.').Put(56, 6, 'L').Put(53, 6, 'T').Put(53, 7, 'T');
            m.Put(54, 17, 'D').Fill(50, 18, 9, 7, '.').Put(52, 19, 'l').Put(57, 23, 'E');

            var def = new LevelDefinition
            {
                SceneName = Level2,
                NextScene = Level3,
                Map = m,
                FloorMain = "floor_school",
                FloorAlt = "floor_wood",
                Wall = "wall_interior",
                PitTile = "pit_floor",
                StartMinutes = 3 * 60 + 40,
                EndMinutes = 4 * 60 + 15,
                DoorRequiredMemories = 3,
                WaveInterval = 42f,
                AmbientIntensity = 0.14f,
                ChapterTitle = "2. Bölüm: Okul",
                IntroPages = new[]
                {
                    "Metroya giden en kısa yol eski lisemizin içinden geçiyor.\nArka kapının kilidi hep bozuktu. Bunu bir tek Ece'yle ben bilirdik.",
                    "Sınava koltuk değnekleriyle girdim. Soruları okudum ama kafamda hep o fren sesi vardı.\n\nKâğıdı boş verdim. Kimse bir şey sormadı.\nBen de kimseye anlatmadım.",
                },
                WhisperLines = new[] { "Herkes biliyor.", "Topal.", "Bir sınavı bile veremedin.", "Ece'nin kolu senin yüzünden.", "Seni görmek istemiyor.", "Mesajları eski." },
                IntroLines = new[] { "Koridor hatırladığımdan daha uzun.", "Ön kapıdan çıkmalıyım. Ama önce burada bıraktıklarımı bulmalıyım." },
                MemoryTexts = new[]
                {
                    "Alçımın fotoğrafı. Bütün sınıf imzalamış. En büyük yazı: \"Geçmiş olsun, Kuzgun'un ustası!\"",
                    "Motor kulübünün afişi. Başvuru formu hâlâ çantamda. Kazadan bir hafta önce doldurmuştum.",
                    "Boş bıraktığım sınav kâğıdı. Köşesine bir motor çizmişim. Farı yanıyor.",
                    "Takım fotoğrafı. Finali kaybetmiştik. Yine de herkes birbirine sarılmış.",
                },
                MessageTexts = new[]
                {
                    "Ece: \"Okulun önünden geçtim. Kuzgun'un park yeri hâlâ boş. Kimse park etmiyor oraya.\"",
                    "Ece: \"Sınavdan sonra seni aradım ama ne diyeceğimi bilemedim. Keşke 'bilmiyorum' deseydim.\"",
                },
                MessageReplies = new[] { "Boş. Senin yerin de.", "Bir kere aradı. Bir daha aramadı." },
            };

            def.Enemy('F', 12, 10, (12, 11), (4, 8), (12, 5));                           // classroom 1
            def.Enemy('F', 25, 15, (14, 15), (29, 15));                                  // corridor, left
            def.Enemy('F', 42, 10, (42, 10), (38, 4), (46, 4), (36, 11));                // library
            def.Enemy('A', 33, 26, (25, 23), (40, 27));                                  // gym
            def.Enemy('F', 50, 15, (36, 15), (56, 15));                                  // corridor, right

            def.Hints['1'] = "Umudun azaldıkça gördüğün çember daralır. Anılar ve lambalar onu yeniden açar.";
            def.Hints['2'] = "Zemin çökmüş. Umudun yüksekse atılarak geç, değilse spor salonundan dolaş.";
            def.Hints['3'] = "Sıralar gölgelerin yolunu uzatır. Etraflarında dönerek kurtulabilirsin.";
            return def;
        }

        // =====================================================================
        // Level 3 - Metro. Two platforms with the track pit between them; each is blocked somewhere,
        // so you have to change sides: first over a walkway, later with a dash.
        // =====================================================================
        public static LevelDefinition Metro()
        {
            var m = new LevelLayout(74, 36);

            // Ticket hall, turnstiles with one opening, stairs down.
            m.Fill(2, 2, 18, 8, '.').Put(4, 5, 'P').Put(3, 3, 'l').Put(9, 3, 'S').Put(6, 6, '1');
            m.Fill(13, 2, 1, 8, 'T').Fill(13, 5, 1, 2, '.');
            m.Fill(17, 10, 2, 4, '.');

            // Platform A (north), tracks, platform B (south).
            m.Fill(2, 14, 70, 4, ',').Fill(2, 18, 70, 2, 'O').Fill(2, 20, 56, 4, ',');
            m.Fill(36, 14, 3, 4, '#');                           // platform A has collapsed here
            m.Fill(29, 18, 2, 2, '.').Put(27, 16, '2');          // walkway over the tracks
            m.Put(3, 16, 'M').Put(21, 14, 'L').Put(33, 14, 'L').Put(42, 14, 'L').Put(59, 14, 'L');
            m.Put(24, 23, 'L').Put(47, 23, 'L').Put(46, 21, '3');
            foreach (int x in new[] { 10, 26, 46, 54 }) m.Fill(x, 14, 2, 1, 'T');      // benches
            foreach (int x in new[] { 18, 40, 52 }) m.Fill(x, 23, 2, 1, 'T');

            // Below platform B: machine room and staff room.
            m.Fill(8, 27, 16, 7, '.').Fill(14, 24, 1, 3, '.').Put(22, 32, 'M').Put(12, 29, 'B').Put(17, 31, 'B').Put(9, 32, 'L');
            m.Fill(30, 27, 14, 7, '.').Fill(36, 24, 1, 3, '.').Put(31, 32, 'M').Put(42, 32, 'C').Put(38, 29, 'T').Put(39, 29, 'T');

            // Above platform A: the lost property office.
            m.Fill(44, 4, 14, 7, '.').Fill(50, 11, 1, 3, '.').Put(56, 5, 'M').Put(46, 5, 'S')
             .Fill(48, 6, 1, 3, 'T').Fill(53, 6, 1, 3, 'T');

            // The way up.
            m.Put(64, 13, 'D').Fill(61, 5, 9, 8, '.').Put(62, 11, 'l').Put(68, 6, 'E').Put(63, 15, '4');

            var def = new LevelDefinition
            {
                SceneName = Level3,
                NextScene = Level4,
                Map = m,
                FloorMain = "floor_metro",
                FloorAlt = "floor_sidewalk",
                Wall = "wall_metro",
                PitTile = "pit_street",
                TableSprite = "bench",
                StartMinutes = 4 * 60 + 15,
                EndMinutes = 4 * 60 + 50,
                DoorRequiredMemories = 3,
                WaveInterval = 38f,
                AmbientIntensity = 0.11f,
                ChapterTitle = "3. Bölüm: Metro",
                IntroPages = new[]
                {
                    "Son tren saatler önce gitti. Ama istasyonun öbür çıkışı Ece'nin mahallesine açılıyor.",
                    "Eskiden bu şehri Kuzgun'la on dakikada geçerdim. Metroya binmezdim bile.\n\nKazadan beri her yere yürüyorum. Yavaş. Herkesin arkasından.",
                    "Fısıltılar burada daha yüksek. Artık hep Ece'den bahsediyorlar.\n\nEce'yi aradım. Açmadı.\nYa haklılarsa?",
                },
                WhisperLines = new[] { "Açmayacak.", "Bu sefer de yetişemezsin.", "Raylar da ıslak.", "O numara artık kullanılmıyor.", "Ece o gece kalkmadı.", "Mesajları sen uyduruyorsun." },
                IntroLines = new[] { "Burada ışıklar bile yorgun.", "Bir daha aradım. Yine açmadı. Karşı çıkışa ulaşmalıyım." },
                MemoryTexts = new[]
                {
                    "Kuzgun'un ruhsatı. Sahibi: Alihan. Üç ay önce atmıştım. Biri bulup kayıp eşyaya bırakmış.",
                    "Usta Rıza'nın kartviziti. Arkasına yazmış: \"Motor sağlam evlat. Hazır olduğunda gel, birlikte toplarız.\"",
                    "Anneme yazıp göndermediğim mesaj: \"İyi değilim.\" İki kelime. Üç aydır taslaklarda.",
                    "Duvarda bir yazı: \"Ben de buradan geçtim. Geçiyor.\" Altına onlarca kişi imza atmış.",
                },
                MessageTexts = new[]
                {
                    "Annem, sesli mesaj: \"Oğlum, o gece seni sedyede görünce ben de çok korktum. Ama sabah oldu, bak. Sen hâlâ buradasın.\"",
                    "Ece: \"Işığı açık bıraktım. Görürsün.\"",
                },
                MessageReplies = new[] { "Annen de yalan söylüyor. Herkes söylüyor.", "Hangi ışık? O evde kimse yok." },
            };

            def.Enemy('F', 12, 16, (6, 16), (26, 16));                                   // platform A, left
            def.Enemy('F', 28, 22, (20, 21), (34, 22));                                  // platform B, at the walkway
            def.Enemy('F', 16, 29, (10, 28), (21, 29), (20, 33));                        // machine room
            def.Enemy('A', 44, 22, (39, 21), (54, 22));                                  // platform B, right
            def.Enemy('F', 50, 16, (41, 16), (58, 16));                                  // platform A, middle
            def.Enemy('F', 51, 8, (51, 9), (46, 9), (55, 9));                            // lost property
            def.Enemy('A', 66, 16, (61, 16), (70, 16));                                  // guards the way up

            def.Hints['1'] = "Fısıltıların sıklığı ne kadar umudun kaldığını söyler. Yükselirse bir lamba ara.";
            def.Hints['2'] = "Peron ileride çökmüş. Bakım geçidinden karşı perona geç.";
            def.Hints['3'] = "Geçit yok. Lambada umudunu topla, sonra rayların üstünden atıl.";
            def.Hints['4'] = "Yukarısı Ece'nin mahallesi. Kapı için 3 anı gerekiyor.";
            return def;
        }

        // =====================================================================
        // Level 4 - Sokak (street -> park -> underpass -> Ece's street). Dawn comes as you progress.
        // =====================================================================
        public static LevelDefinition Street()
        {
            var m = new LevelLayout(84, 24);

            // --- Street ---
            m.Fill(1, 8, 24, 2, ',').Fill(1, 10, 24, 6, '.').Fill(1, 16, 24, 2, ',');
            m.Fill(10, 4, 3, 4, ',').Fill(6, 2, 10, 3, ',').Put(7, 2, 'M');          // alley + courtyard
            m.Put(2, 12, 'P').Put(2, 9, 'l').Put(13, 8, 'L').Put(22, 8, 'L').Put(18, 17, 'L');
            m.Put(22, 12, 'S');
            // Broken bridge into the park: a ledge, then a 2-wide gap. Low hope = short dash = you fall.
            m.Fill(25, 11, 1, 4, '.').Fill(26, 11, 2, 4, 'O');

            // --- Park ---
            m.Fill(28, 5, 23, 17, ';').Fill(36, 9, 6, 5, ' ').Fill(28, 18, 23, 2, ',');    // grass, pond, path
            foreach (var (x, y) in new[] { (31, 8), (32, 8), (45, 7), (46, 7), (33, 16), (34, 16), (44, 17), (45, 17), (48, 12), (48, 13) })
                m.Put(x, y, 'b');
            m.Put(30, 19, 'C').Put(33, 6, 'L').Put(47, 19, 'L').Put(49, 5, 'M').Put(39, 15, 'S').Put(29, 13, '7');
            m.Put(30, 15, 'T');                                                          // a bench

            // --- Underpass ---
            m.Fill(51, 12, 1, 2, '.');
            m.Fill(52, 8, 15, 2, '.').Fill(52, 17, 15, 2, '.').Fill(52, 8, 2, 11, '.').Fill(58, 8, 2, 11, '.')
             .Fill(65, 8, 2, 11, '.').Fill(52, 12, 15, 2, '.');
            m.Put(55, 12, 'O').Put(55, 13, 'O').Put(62, 17, 'O').Put(62, 18, 'O');
            m.Put(58, 15, 'M').Put(59, 12, 'L').Put(53, 12, '8');
            m.Put(62, 12, 'K');                                                          // where the accident happened
            m.Fill(67, 12, 1, 2, '.');

            // --- Ece's street ---
            m.Fill(68, 8, 15, 2, ',').Fill(68, 10, 15, 6, '.').Fill(68, 16, 15, 2, ',');
            m.Fill(79, 3, 1, 5, ',').Put(79, 6, 'D').Put(79, 3, 'E');
            m.Put(70, 8, 'l').Put(74, 8, 'l').Put(78, 8, 'l').Put(77, 10, '9');

            var def = new LevelDefinition
            {
                SceneName = Level4,
                NextScene = "",
                Map = m,
                FloorMain = "floor_asphalt",
                FloorAlt = "floor_sidewalk",
                Wall = "wall_brick",
                PitTile = "pit_street",
                TableSprite = "bench",
                StartMinutes = 4 * 60 + 50,
                EndMinutes = 5 * 60 + 50,
                DoorRequiredMemories = 3,
                WaveInterval = 35f,
                AmbientIntensity = 0.12f,
                Dawn = true,
                ChapterTitle = "4. Bölüm: Sokak",
                IntroPages = new[]
                {
                    "Yeryüzüne çıktım. Hava soğuk ama temiz.\n\nGölgeler hâlâ peşimde ve artık bağırıyorlar: Ece yok, kapı açılmayacak.\nHer adımda onlara biraz daha inanıyorum.\nYine de yürüyorum.",
                    "Ece'nin evine giden en kısa yol alt geçitten geçiyor.\nO kavşaktan.\n\nGökyüzünün bir kenarı çok hafif ağarıyor. Annem haklıymış galiba.",
                },
                // The door opens and every lie of the voice falls apart, one by one.
                OutroPages = new[]
                {
                    "Kapıyı çalıyorum. Elim titriyor.\nArkamda bütün sesler aynı anda bağırıyor: \"Açmayacak!\"\n\nKapı hemen açılıyor.\nEce. Bileğinde ince bir iz var.\n\nFısıltılar susuyor.",
                    "Ben: \"Aradım... Açmadın. Sandım ki...\"\nEce: \"Telefonum şarjdaydı. Ben de bütün gece kapının arkasında bekledim.\"\n\nBütün gece yalan söylediler.\nO kadar yüksek sesle konuşmaları bundanmış.",
                    "Ben: \"Kavşakta çiçekler vardı.\"\nEce: \"Onları ben bırakıyorum. Her ay. O gece ikimiz de ölebilirdik Alihan.\nÖlmedik diye.\"\n\nBen: \"Özür dilerim. İyi değilim. Uzun zamandır iyi değilim.\"\nÜç aydır ilk kez yüksek sesle söylüyorum.",
                    "Ece: \"O gece 'daha hızlı' diyen bendim. İkimiz de oradaydık.\nAma ikimiz de buradayız.\"\n\nTelefon çalıyor. Annem: \"Nöbet bitti. Eve gelince kahvaltı yapalım mı?\"\nGökyüzü ağarıyor. \"Sabah oldu anne.\"",
                    "Birkaç hafta sonra, Usta Rıza'nın tamirhanesi. Kuzgun'un kaputu açık, ellerim yine yağ içinde.\nHer salı bir uzmanla konuşuyorum. Sesler bazen hâlâ geliyor.\nArtık ne zaman yalan söylediklerini biliyorum.\n\nKuzgun'u yeniden topluyoruz.\nKendimi de.",
                },
                WhisperLines = new[] { "Kapıyı kimse açmayacak.", "Orada kimse yok.", "Çiçekler onun için.", "O gece onu kaybettin.", "Biz hiç yalan söylemedik.", "Dön artık." },
                IntroLines = new[] { "04:50. Sokak lambalarının çoğu sönük.", "Son birkaç sokak." },
                MemoryTexts = new[]
                {
                    "Ece'yle çocukken yaptığımız bileklik. \"Koparsa yenisini yaparız\" demiştik. Hâlâ kopmamış.",
                    "Kendi el yazımla bir not: \"Bugün zor olabilir. Yarın yeni bir gün.\"",
                    "Kaldırımın dibinde parlayan bir parça: kaskımın kırık camı. Üç aydır burada beni bekliyormuş.",
                },
                MessageTexts = new[]
                {
                    "Ece: \"Alihan, yoldasın değil mi? Acele etme. Çay koydum.\"",
                    "Ece: \"Sana söylemedim ama bazen ben de böyle hissediyorum. Konuşunca hafifliyor.\"",
                },
                AccidentLine = "Fren izleri hâlâ duruyor. Burada oldu.\nBiri buraya taze çiçek bırakmış.",
                AccidentReply = "Çiçekler kimin için sanıyorsun?",
                MessageReplies = new[] { "Bu mesaj üç ay önceydi. Bak tarihine.", "Onu bu hâle sen getirdin." },
            };

            def.Enemy('F', 14, 12, (6, 11), (22, 11), (22, 14), (6, 14));               // street
            def.Enemy('F', 33, 14, (34, 14), (34, 10), (31, 7), (30, 17));               // park, west
            def.Enemy('F', 44, 10, (40, 6), (48, 6), (49, 10));                          // park, north
            def.Enemy('A', 42, 16, (38, 17), (47, 15));                                  // park, south
            def.Enemy('F', 56, 9, (53, 9), (64, 9));                                     // underpass top
            def.Enemy('F', 61, 17, (53, 18), (65, 18));                                  // underpass bottom
            def.Enemy('F', 72, 13, (69, 11), (81, 11), (81, 14), (69, 14));             // Ece's street
            def.Enemy('A', 76, 16);                                                       // guards the door

            def.Hints['7'] = "Çalılar görüşü keser. Ağırlık uzaktan kara düşünceler fırlatır - atılarak içinden geçebilirsin.";
            def.Hints['8'] = "Alt geçit. Lambanın ışığı gölgelerin yolunu keser - nereye ışık yakacağını iyi seç.";
            def.Hints['9'] = "Ece'nin kapısı. Penceresinde ışık var... değil mi?";
            return def;
        }
    }
}
