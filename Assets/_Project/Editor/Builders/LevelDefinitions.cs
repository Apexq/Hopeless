using System.Collections.Generic;

namespace Hopeless.EditorTools
{
    /// <summary>An enemy placed in a level: 'F' = Whisper (Fısıltı), 'A' = Weight (Ağırlık), 'Y' = Lie (Yalan).</summary>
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

    /// <summary>A friendly person placed in a level: which prefab, where, and what they say.</summary>
    public class NpcSpawn
    {
        public string Prefab;
        public (int x, int y) Cell;
        public (int x, int y)[] Route = new (int, int)[0];
        public string Name;
        public string Prompt;             // next to [E]
        public string[] Lines;            // one speech bubble each, the first time
        public string Repeat;             // every time after that
        public string Alarm = "";         // shouted when a shadow comes near
        public float Gift = 10f;          // hope for listening
        public bool Follows;              // comes along after the talk...
        public (int x, int y)? Goal;      // ...until here (null = to the end of the level)
        public string Arrival = "";
    }

    /// <summary>All data that describes one level: map, enemies, people, texts and mood.</summary>
    public class LevelDefinition
    {
        public string SceneName;
        public string NextScene;           // empty = last level (victory)
        public LevelLayout Map;
        public readonly List<EnemySpawn> Enemies = new List<EnemySpawn>();
        public readonly List<NpcSpawn> People = new List<NpcSpawn>();

        // tiles used for the floor characters
        public string FloorMain, FloorAlt, FloorGrass = "floor_grass", Wall, PitTile;
        public string TableSprite = "table";

        public int StartMinutes, EndMinutes;
        public float WaveInterval = 38f;   // calm seconds between despair waves
        public float AmbientIntensity = 0.16f;
        public float[] AmbientColor = { 0.45f, 0.5f, 0.85f };
        public bool Dawn;                 // light slowly turns to morning as you progress
        public NightmareTexts Nightmare;  // only the first level opens with one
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
        /// <summary>
        /// Decoration: (sprite, left cell x, top cell y, width and height in cells, kind). The sprite is exactly
        /// w x h cells. Placed with OnWall / Prop / OnFloor below, so a level reads like a list of furniture.
        /// </summary>
        public readonly List<(string sprite, int x, int y, int w, int h, DecorKind kind)> Decor = new List<(string, int, int, int, int, DecorKind)>();

        /// <summary>
        /// Emergency-exit arrows glowing on the floor. They stand where the way is not obvious (a detour, a crossing),
        /// so the place itself guides the player and no hint text has to.
        /// </summary>
        public readonly List<(int x, int y, Way way)> GuideLights = new List<(int, int, Way)>();
        public LevelDefinition Guide(int x, int y, Way way) { GuideLights.Add((x, y, way)); return this; }

        /// <summary>A picture, window, sign... on the wall cells (the row above the floor). Not solid.</summary>
        public LevelDefinition OnWall(string sprite, int x, int y, int w = 1, int h = 1) { Decor.Add((sprite, x, y, w, h, DecorKind.Wall)); return this; }
        /// <summary>Furniture standing on the floor: solid, so the player and the shadows go around it (PathGrid sees it).</summary>
        public LevelDefinition Prop(string sprite, int x, int y, int w = 1, int h = 1) { Decor.Add((sprite, x, y, w, h, DecorKind.Prop)); return this; }
        /// <summary>Something lying flat on the floor (a rug, lines, stairs): drawn under everyone, not solid.</summary>
        public LevelDefinition OnFloor(string sprite, int x, int y, int w = 1, int h = 1) { Decor.Add((sprite, x, y, w, h, DecorKind.Floor)); return this; }
        public string[] DoorLies = new string[0];   // what the lying voice says while nobody opens Ece's door ('H')

        public LevelDefinition Enemy(char type, int x, int y, params (int, int)[] route)
        {
            Enemies.Add(new EnemySpawn(type, x, y, route));
            return this;
        }
    }

    public enum DecorKind { Wall, Prop, Floor }

    /// <summary>Which way a guide light points.</summary>
    public enum Way { Right, Up, Left, Down }

    /// <summary>Texts of the playable nightmare the game opens with (see NightmarePrologue).</summary>
    public class NightmareTexts
    {
        // Alihan's own words, shown in a speech bubble over his head:
        public string SeesKuzgun, SeesEce, SlipsAway;
        public string CallsEce;     // when she does not get up
        public string EceCalls;     // Ece, laughing on the back seat (her speech bubble, no voice)
        public string EceWarns;     // Ece, just before the crash (her speech bubble, no voice)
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
            var m = new LevelLayout(48, 56);

            // Bedroom (start): carpet, the bed against the wall with the lamp beside it, the first message.
            m.Fill(1, 1, 10, 8, ',').Put(2, 1, 'Z').Put(3, 1, 'l').Put(3, 3, 'P').Put(5, 4, '1').Put(2, 8, 'S');   // P: right beside the bed, he jumps out of it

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
            m.Fill(12, 3, 23, 4, '.').Put(11, 4, '.').Fill(17, 3, 1, 4, 'O').Put(14, 4, '2');
            m.Put(22, 7, '.').Put(31, 7, '.');                      // doors into the two rooms below

            // Living room: TV against the wall, coffee table, the sofa facing the TV; a Whisper behind glass
            // shows how sight works; a lamp to switch on.
            m.Fill(12, 8, 17, 11, '.').Put(12, 9, 'M').Put(15, 10, 'T').Put(16, 10, 'T')
             .Put(26, 9, 'L').Put(23, 10, '3').Put(25, 11, '4');
            m.Fill(12, 14, 9, 1, 'g').Fill(20, 15, 1, 4, 'g');      // glass pen

            // Kitchen: a free Whisper patrols - use the flare. A box to push.
            m.Put(29, 16, '.').Fill(30, 8, 15, 11, '.').Put(31, 9, '5').Put(43, 9, 'M')
             .Put(35, 14, 'B').Put(43, 18, 'M').Put(40, 11, '7');

            // Door (needs memories) to the stairwell and exit.
            m.Put(37, 19, 'D');
            m.Fill(30, 20, 15, 6, '.').Put(32, 21, 'l').Put(35, 22, '6').Put(42, 24, 'E');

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
                WaveInterval = 45f,
                AmbientIntensity = 0.16f,
                ChapterTitle = "1. Bölüm: Ev",
                Nightmare = new NightmareTexts
                {
                    SeesKuzgun = "Kuzgun?! O... ben miyim?",
                    SeesEce = "Ece de arkada... Bu o gece!",
                    SlipsAway = "Dur! Yavaşla! Fren yap!",
                    CallsEce = "ECE!",
                    EceCalls = "Hadi Alihan! Daha hızlı!",
                    EceWarns = "Alihan... yavaşla.",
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
                IntroLines = new[] { "Bacağım yine sızlıyor. Artık uyuyamam.", "Kuzgun'un farından yaptığım fener hâlâ yanıyor. En azından o.", "Telefon titriyor... Üç aydır ilk kez bakmak istiyorum." },
                MemoryTexts = new[]
                {
                    "Kuzgun'la ilk günümüzün fotoğrafı. Ellerim yağ içinde, yüzümde kocaman bir gülüş. Bu da bendim.",
                    "Annemin notu: \"Alihan, yemeğin fırında. Konuşmak istersen beni uyandır. Saat kaç olursa olsun.\"",
                    "Askıdaki kaskım. Camı çatlak. Üç aydır ne atabildim ne takabildim.",
                },
                MessageTexts = new[] { "Ece: \"Alihan, uyanık mısın? Bileğim iyileşti, bak, kalemi bile tutabiliyorum. Kızgın değilim. Hiç olmadım. Gelsene.\"" },
                MessageReplies = new[] { "Acıdığı için yazdı. Gitme." },
            };

            def.Enemy('F', 14, 16, (13, 15), (19, 18), (13, 18));                       // trapped behind glass
            def.Enemy('F', 24, 16, (22, 13), (27, 13), (27, 17), (22, 17));             // living room patrol
            def.Enemy('F', 36, 11, (32, 10), (43, 10), (43, 17), (32, 17));             // kitchen patrol
            def.Enemy('F', 27, 17, (27, 17), (22, 17), (22, 13), (27, 13));             // living room, the other way round
            def.Enemy('F', 43, 16, (43, 16), (34, 17), (32, 12));                       // kitchen, second

            // A real home. Furniture that stands against a wall is only put against the TOP wall of a room: the
            // sprites are drawn as seen from the front, so that is the only wall they can stand against. Every
            // room keeps its middle free to walk through, and each object appears once.
            // Bedroom: the bed against the wall, the bedside lamp, Kuzgun's poster above them; the desk under
            // the window; the wardrobe in the corner; a rug and clothes on the floor.
            def.OnWall("poster_kuzgun", 2, 0, 2).OnWall("window_night", 6, 0, 2)
               .Prop("desk_pc", 6, 1, 2).Prop("wardrobe", 9, 1, 2)
               .OnFloor("rug_bedroom", 4, 5, 3, 2).OnFloor("clothes_pile", 9, 7);
            // Hallway: the family photo, a painting, the clock, a runner.
            def.OnWall("frame_family", 20, 2).OnWall("frame_landscape", 25, 2, 2).OnWall("metro_clock", 29, 2)
               .OnFloor("rug_runner", 24, 5, 4).Prop("plant", 34, 3);
            // Living room: ApexTFT posters; the TV against the wall with the painting above it, the rug and the coffee
            // table, then a free row, then the sofa facing the TV (its back to us); the bookshelf by the door.
            // (No windows on this wall: the hallway is behind it. ApexTFT posters instead.)
            def.OnWall("poster_apextft", 12, 7, 2).OnWall("frame_landscape", 15, 7, 2).OnWall("poster_apextft", 25, 7, 2)
               .Prop("tv_stand", 15, 8, 2).OnFloor("rug_living", 14, 10, 4).Prop("sofa", 14, 12, 4)
               .Prop("bookshelf", 19, 8, 2).Prop("plant", 28, 8);
            // Kitchen: a poster above the sink, cupboards above the counter, the fridge at its end; the table
            // in the middle with room to walk all around it.
            def.OnWall("poster_apextft", 33, 7, 2).OnWall("kitchen_cabinet", 35, 7, 2).OnWall("metro_clock", 41, 7)   // the hallway is behind this wall
               .Prop("kitchen_counter", 33, 8, 5).Prop("fridge", 38, 8).Prop("dining_table", 39, 13, 2, 2).Prop("plant", 30, 18);
            // Entrance (the front door): coats and Kuzgun's helmet on the hooks, the shoes; the lit doorway is the exit.
            def.OnWall("coat_hooks", 33, 19, 2).OnWall("poster_apextft", 40, 19, 2)          // the kitchen is behind this wall
               .Prop("shoe_rack", 38, 20, 2).Prop("plant", 30, 25);

            // The neighbour who keeps an eye on him while his mother is on the night shift.
            def.People.Add(new NpcSpawn
            {
                Prefab = "Nermin", Cell = (39, 23), Name = "Nermin Teyze", Prompt = "Nermin Teyze ile konuş",
                Lines = new[]
                {
                    "Alihan? Işığını görünce merak ettim oğlum. Annen nöbette, anahtarı bana bırakmıştı.",
                    "Üç aydır kapın hep kapalıydı. Bu gece ayaktasın ya, o bana yeter.",
                    "Elindeki fener Kuzgun'un farı değil mi? İyi. Karanlık üstüne gelirse savur gitsin.",
                },
                Repeat = "Git hadi. Ben buradayım, ışığı açık bırakırım.", Alarm = "Aman Allahım!",
            });

            def.Hints['1'] = "[WASD / Sol çubuk] Yürü";
            def.Hints['2'] = "[Space / A] Atıl - kırık zeminin üstünden atlayabilirsin. Umudun azken bacağın sızlar, atılışın kısalır";
            def.Hints['3'] = "Gölgeler ışığını görür. [Shift / LT] basılı tut: ışığını kıs, sessizce yürü";
            def.Hints['4'] = "[E / Y] Lambayı yak - ışık gölgeleri uzak tutar ve yanında nefes alırsın";
            def.Hints['5'] = "[Sol tık / J / X] Fener darbesi. Gölgenin çevresinde kırmızı halka kapanıyorsa atlamak üzere: yana atıl ya da önce sen vur";
            def.Hints['7'] = "[F / Sağ tık / RB] Selektör: ışığını bir anda patlat. Çevredeki bütün gölgeleri yaralar ve kaçırır ama umut harcar ve ses çıkarır";
            def.Hints['6'] = "Kuzgun aşağıda, brandanın altında. Bakmadan geçeceğim.";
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
            m.Put(16, 14, 'L').Put(29, 14, 'L').Put(46, 14, 'L').Put(18, 16, 'S');

            // Two classrooms: rows of desks to hide behind.
            m.Fill(3, 4, 12, 8, '.').Fill(8, 12, 1, 2, '.').Put(13, 4, 'M');
            m.Fill(18, 4, 12, 8, '.').Fill(23, 12, 1, 2, '.').Put(28, 4, 'M').Put(19, 4, 'L');
            foreach (int row in new[] { 6, 9 })
                foreach (int x in new[] { 5, 9, 20, 25 }) m.Fill(x, row, 2, 1, 'T');

            // Gym: the long way around the pit. Boxes can block a chaser.
            m.Fill(20, 20, 24, 10, ',').Fill(26, 17, 1, 3, '.').Fill(39, 17, 1, 3, '.');
            m.Put(30, 24, 'B').Put(33, 22, 'B').Put(35, 26, 'B').Put(32, 29, 'L').Put(21, 28, 'M').Put(42, 28, 'C');

            // Library: narrow aisles between the shelves.
            m.Fill(35, 3, 14, 9, ',').Fill(42, 12, 1, 2, '.').Put(35, 4, 'M').Put(48, 4, 'S');
            // (the four tall shelves are props, placed below)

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
                TableSprite = "school_desk",   // every 'T' here is a desk with its chair
                StartMinutes = 3 * 60 + 40,
                EndMinutes = 4 * 60 + 15,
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
            // The first Lie ('Y'): alone in an empty classroom, a little off the way to the memory.
            def.Enemy('Y', 28, 8);                                                       // classroom 2
            m.Put(23, 11, '4');
            def.Enemy('F', 42, 10, (42, 10), (38, 4), (46, 4), (36, 11));                // library
            def.Enemy('A', 33, 26, (25, 23), (40, 27));                                  // gym
            def.Enemy('F', 50, 15, (36, 15), (56, 15));                                  // corridor, right
            def.Enemy('F', 37, 14, (35, 14), (48, 14));                                  // corridor, behind the pit
            def.Enemy('F', 38, 21, (28, 21), (41, 21), (41, 27));                        // gym
            def.Enemy('F', 47, 11, (47, 11), (38, 11));                                  // library, second

            // A real school: blackboards ("YARIN SINAV"), the flag, notice boards, teachers' desks, lockers along the
            // corridor, tall shelves in the library, the court lines and a hoop in the gym.
            foreach (int left in new[] { 3, 18 })                               // two classrooms, the same layout
                def.OnWall("flag_tr", left + 1, 3).OnWall("blackboard", left + 3, 3, 4).OnWall("bulletin_board", left + 8, 3, 2)
                   .Prop("teacher_desk", left + 4, 4, 2);
            // corridor: lockers, notice boards, a clock
            foreach (int x in new[] { 3, 4, 5, 6, 7, 10, 11, 12, 13, 18, 19, 20, 21, 25, 26, 27, 33, 34, 35, 36, 37, 38, 44, 45, 49, 50, 51, 52, 56, 57 })
                def.OnWall("lockers", x, 13);
            def.OnWall("bulletin_board", 15, 13, 2).OnWall("bulletin_board", 29, 13, 2).OnWall("bulletin_board", 47, 13, 2).OnWall("metro_clock", 40, 13);
            // library
            foreach (int x in new[] { 37, 40, 44, 47 }) def.Prop("bookshelf_tall", x, 5, 1, 5);
            def.OnWall("library_sign", 40, 2, 3).OnWall("metro_clock", 36, 2);
            // teachers' room
            def.OnWall("bulletin_board", 52, 4, 2).OnWall("metro_clock", 56, 4).Prop("bookshelf", 55, 11, 2).Prop("plant", 57, 9);
            // gym
            def.OnFloor("gym_court", 21, 21, 22, 8).OnWall("basketball_hoop", 31, 19, 2).Prop("gym_bench", 34, 29, 4);

            // The night watchman walks the first half of the corridor and fights the shadows with his lamp.
            def.People.Add(new NpcSpawn
            {
                Prefab = "Salih", Cell = (11, 15), Route = new[] { (4, 15), (15, 15) }, Name = "Bekçi Salih", Prompt = "Bekçi Salih ile konuş",
                Lines = new[]
                {
                    "Kim var orada?.. Alihan! Kuzgun'un sahibi Alihan!",
                    "Bu saatte okulda ne işin var diye sormayacağım. Uykusuz gecelerin yolunu iyi bilirim.",
                    "Şu karaltılar ışığı hiç sevmez. Yanımda dur, gerisi bende.",
                },
                Repeat = "Bu koridoru ben tutuyorum. Yanımdayken korkma.", Alarm = "Uzak dur ondan!",
            });
            // His teacher, still up with the exam papers.
            def.People.Add(new NpcSpawn
            {
                Prefab = "Elif", Cell = (55, 8), Name = "Elif Hoca", Prompt = "Elif Hoca ile konuş", Gift = 15f,
                Lines = new[]
                {
                    "Alihan? Ben de sınav kâğıtlarından uyuyamadım. Seninki hâlâ çekmecemde. Boş.",
                    "Bacağın alçıdaydı ve biz sana hiçbir şey sormadık. O bizim hatamızdı, senin değil.",
                    "Telafi sınavı var. Hazır olduğunda gel, birlikte çalışırız.",
                },
                Repeat = "Acelesi yok. Kapım açık.", Alarm = "Bu da ne?!",
            });

            def.Hints['1'] = "Umudun azaldıkça gördüğün çember daralır. Anılar ve lambalar onu yeniden açar.";
            def.Hints['4'] = "Yerde bir telefon. Ece'den mi? Ekranı ara ara kızarıyor... Onun mesajları hiç kızarmaz.";
            // The corridor has collapsed: the lights lead through the gym and back, then to the front door.
            // Dashing over the hole is the short way for those who have the hope for it.
            def.Guide(26, 16, Way.Down).Guide(26, 18, Way.Down).Guide(39, 19, Way.Up).Guide(39, 17, Way.Up).Guide(54, 16, Way.Down);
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
            m.Fill(13, 2, 1, 8, 'U').Fill(13, 5, 1, 2, '.');      // turnstiles
            m.Fill(17, 10, 2, 4, '.');

            // Platform A (north), tracks, platform B (south).
            m.Fill(2, 14, 70, 4, ',').Fill(2, 18, 70, 2, 'O').Fill(2, 20, 56, 4, ',');
            m.Fill(36, 14, 3, 4, '#');                           // platform A has collapsed here
            m.Fill(29, 18, 2, 2, '.');         // walkway over the tracks
            m.Put(3, 16, 'M').Put(21, 14, 'L').Put(33, 14, 'L').Put(42, 14, 'L').Put(59, 14, 'L');
            m.Put(24, 23, 'L').Put(47, 23, 'L');
            foreach (int x in new[] { 10, 26, 46, 54 }) m.Fill(x, 14, 2, 1, 'T');      // benches
            foreach (int x in new[] { 18, 40, 52 }) m.Fill(x, 23, 2, 1, 'T');

            // Below platform B: machine room and staff room.
            m.Fill(8, 27, 16, 7, '.').Fill(14, 24, 1, 3, '.').Put(22, 32, 'M').Put(12, 29, 'B').Put(17, 31, 'B').Put(9, 32, 'L');
            m.Fill(30, 27, 14, 7, '.').Fill(36, 24, 1, 3, '.').Put(31, 32, 'M').Put(42, 32, 'C').Put(38, 29, 'T').Put(39, 29, 'T');

            // Above platform A: the lost property office.
            m.Fill(44, 4, 14, 7, '.').Fill(50, 11, 1, 3, '.').Put(56, 5, 'M').Put(46, 5, 'S')
             .Fill(48, 6, 1, 3, 'T').Fill(53, 6, 1, 3, 'T');

            // The way up.
            m.Put(64, 13, 'D').Fill(61, 5, 9, 8, '.').Put(62, 11, 'l').Put(68, 6, 'E');

            var def = new LevelDefinition
            {
                SceneName = Level3,
                NextScene = Level4,
                Map = m,
                FloorMain = "floor_metro",
                FloorAlt = "metro_platform",
                Wall = "wall_metro",
                PitTile = "metro_tracks",   // rails and sleepers, with a yellow strip on the platform edges
                TableSprite = "bench",
                StartMinutes = 4 * 60 + 15,
                EndMinutes = 4 * 60 + 50,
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
            def.Enemy('Y', 34, 30);                                                      // staff room, near the memory
            def.Enemy('F', 50, 16, (41, 16), (58, 16));                                  // platform A, middle
            def.Enemy('F', 50, 8, (51, 9), (46, 9), (46, 6));                            // lost property
            def.Enemy('F', 24, 17, (25, 17), (8, 17));                                   // platform A, left, second
            def.Enemy('F', 8, 21, (4, 21), (16, 21));                                    // platform B, the dark end
            def.Enemy('F', 53, 21, (56, 21), (42, 21));                                  // platform B, right
            def.Enemy('F', 56, 17, (60, 17), (45, 17));                                  // platform A, right
            def.Enemy('A', 66, 16, (61, 16), (70, 16));                                  // guards the way up

            // A real station: its name on the walls, adverts, the line map, a clock, the exit sign, the dark last train.
            foreach (int x in new[] { 5, 24, 41, 55 }) def.OnWall("metro_sign", x, 13, 3);
            // Lit billboards for the ApexTFT website along the platform and in the ticket hall.
            foreach (int x in new[] { 9, 19, 28, 45 }) def.OnWall("ad_apextft", x, 12, 4, 2);
            def.OnWall("ad_apextft", 15, 0, 4, 2);
            def.OnWall("metro_ad", 33, 13, 2).OnWall("metro_ad", 59, 13, 2);
            def.OnWall("metro_map", 14, 13, 2).OnWall("metro_clock", 52, 13);
            def.OnWall("metro_sign", 3, 1, 3).OnWall("metro_map", 7, 1, 2);
            def.OnWall("lost_property_sign", 47, 3, 3).OnWall("exit_sign", 66, 4, 2);
            def.Prop("metro_train", 60, 18, 12, 2);

            // The cleaner in the ticket hall. She sends him to the child.
            def.People.Add(new NpcSpawn
            {
                Prefab = "Gul", Cell = (8, 7), Route = new[] { (6, 8), (11, 8), (11, 5), (7, 5) }, Name = "Gül Abla", Prompt = "Gül Abla ile konuş",
                Lines = new[]
                {
                    "Son tren gitti canım. Ama sen tren beklemiyorsun, belli.",
                    "On iki yıldır geceleri burayı silerim. Karanlık her gece gelir, sabah süpürür giderim.",
                    "İleride, kayıp eşya bürosunda bir çocuk var. Korkmuş, kimseyle konuşmuyor. Belki seninle konuşur.",
                },
                Repeat = "Çocuk peronun öbür ucunda, kayıp eşya bürosunda. Adı Deniz.", Alarm = "Ay! Git başımdan!",
            });
            // A lost child: follows him from the lost property office to the lamp on the way up.
            def.People.Add(new NpcSpawn
            {
                Prefab = "Deniz", Cell = (56, 9), Name = "Deniz", Prompt = "Çocukla konuş", Follows = true, Goal = (64, 9),
                Lines = new[]
                {
                    "Sen de mi kayboldun?",
                    "Ablamı bekliyordum ama gölgeler geldi. Tek başıma yukarı çıkamıyorum.",
                    "Fenerin var... Seninle gelebilir miyim?",
                },
                Repeat = "Arkandayım.", Alarm = "Geliyorlar!",
                Arrival = "Işık! Ablam yukarıda, sesini duydum. Sen de korkuyordun ama yine de yürüdün.",
            });

            def.Hints['1'] = "Fısıltıların sıklığı ne kadar umudun kaldığını söyler.";
            // The platform has collapsed: the lights lead over the walkway to the other side; further on, where there
            // is no walkway, one points at the tracks and another one answers from across; then to the way up.
            def.Guide(29, 17, Way.Down).Guide(30, 20, Way.Down).Guide(50, 20, Way.Up).Guide(50, 17, Way.Up).Guide(64, 14, Way.Up);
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
            // The crossroads where it happened. Built with the same characters as the nightmare street, so it
            // looks the same: two lanes and a dashed line, sidewalks, zebra crossings, the side road the car came
            // down, shops on every side (SceneFactory.WallTile) and street lamps (SceneFactory.StreetLights).
            m.Fill(51, 12, 2, 2, ',');                                   // the path out of the park
            m.Fill(53, 9, 14, 2, '=').Fill(53, 15, 14, 2, '=');          // sidewalks
            m.Fill(53, 11, 14, 4, ':').Fill(53, 12, 14, 1, '_');         // road, middle line under row 12
            m.Fill(58, 3, 4, 18, ':').Fill(59, 3, 1, 18, '|');           // the side road
            m.Fill(58, 11, 4, 4, ':');                                   // the crossing itself has no lines
            m.Fill(58, 9, 4, 2, '%').Fill(58, 15, 4, 2, '%');            // zebra crossings
            m.Put(55, 12, 'O').Put(55, 13, 'O');                         // an open manhole: dash over it or go round
            m.Put(64, 10, 'M').Put(63, 15, 'L').Put(53, 12, '8');
            m.Put(60, 13, 'K');                                          // where the accident happened
            m.Fill(67, 12, 1, 2, '.');

            // --- Ece's street ---
            m.Fill(68, 8, 15, 2, ',').Fill(68, 10, 15, 6, '.').Fill(68, 16, 15, 2, ',');
            m.Put(79, 8, 'H');                                                          // Ece's door: knock here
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
                    "Kapıyı çalıyorum. Elim titriyor.\nArkamda bütün sesler aynı anda bağırıyor: \"Açmayacak!\"\n\nKapı açılıyor.\nEce. Bileğinde ince bir iz var.\n\nFısıltılar susuyor.",
                    "Ben: \"Aradım... Açmadın. Sandım ki...\"\nEce: \"Telefonum şarjdaydı. Ben de bütün gece kapının arkasında bekledim.\"\n\nBütün gece yalan söylediler.\nO kadar yüksek sesle konuşmaları bundanmış.",
                    "Ben: \"Kavşakta çiçekler vardı.\"\nEce: \"Onları ben bırakıyorum. Her ay. O gece ikimiz de ölebilirdik Alihan.\nÖlmedik diye.\"\n\nBen: \"Özür dilerim. İyi değilim. Uzun zamandır iyi değilim.\"\nÜç aydır ilk kez yüksek sesle söylüyorum.",
                    "Ece: \"O gece 'daha hızlı' diyen bendim. İkimiz de oradaydık.\nAma ikimiz de buradayız.\"\n\nTelefon çalıyor. Annem: \"Nöbet bitti. Eve gelince kahvaltı yapalım mı?\"\nGökyüzü ağarıyor. \"Sabah oldu anne.\"",
                    "Birkaç hafta sonra, Usta Rıza'nın tamirhanesi. Kuzgun'un kaputu açık, ellerim yine yağ içinde.\nHer salı bir uzmanla konuşuyorum. Sesler bazen hâlâ geliyor.\nArtık ne zaman yalan söylediklerini biliyorum.\n\nKuzgun'u yeniden topluyoruz.\nKendimi de.",
                },
                WhisperLines = new[] { "Kapıyı kimse açmayacak.", "Orada kimse yok.", "Çiçekler onun için.", "O gece onu kaybettin.", "Biz hiç yalan söylemedik.", "Dön artık." },
                DoorLies = new[] { "Kimse açmayacak.", "Gördün mü? Dön artık." },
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
            def.Enemy('Y', 48, 20);                                                      // park, the dark corner
            def.Enemy('Y', 60, 3);                                                       // the side road the car came from
            def.Enemy('F', 56, 9, (53, 9), (65, 9));                                     // crossroads, top sidewalk
            def.Enemy('F', 61, 16, (53, 16), (66, 16));                                  // crossroads, bottom sidewalk
            // parked cars along the kerb: cover from the shadows' eyes
            def.Prop("parked_car_blue", 63, 11, 2).Prop("parked_car_white", 53, 14, 2);
            def.Enemy('F', 74, 13, (69, 13), (81, 12), (81, 14), (69, 14));             // Ece's street
            def.Enemy('F', 20, 16, (22, 16), (10, 16));                                  // street, second
            def.Enemy('F', 36, 19, (29, 18), (50, 18));                                  // the park path
            def.Enemy('F', 60, 18, (60, 19), (60, 5));                                   // the side road, across the crossing
            def.Enemy('F', 79, 14, (80, 15), (71, 14));                                  // Ece's street, second
            def.Enemy('A', 76, 16);                                                       // guards the door

            // A stray sheepdog in the park: comes along and chases shadows away.
            def.People.Add(new NpcSpawn
            {
                Prefab = "Karabas", Cell = (32, 12), Name = "Karabaş", Prompt = "Köpeği sev", Follows = true,
                Lines = new[] { "Hav! (Kuyruğunu sallıyor. Tasmasında \"Karabaş\" yazıyor.)", "Hav hav! (Peşine takıldı. Artık yalnız değilsin.)" },
                Repeat = "Hav!", Alarm = "HAV! HAV!",
            });
            // The baker, the only other light on Ece's street.
            def.OnWall("bakery", 71, 6, 3, 2);
            def.People.Add(new NpcSpawn
            {
                Prefab = "Kemal", Cell = (72, 9), Name = "Fırıncı Kemal", Prompt = "Fırıncı Kemal ile konuş", Gift = 20f,
                Lines = new[]
                {
                    "Günaydın delikanlı! Daha sabah değil ama fırın yandı mı benim için sabahtır.",
                    "Al, ilk simit senin. Ece küçükken hep ilk simidi isterdi.",
                    "Bu saatte sokakta bir benim fırın yanar, bir de şu evin ışığı. Her gece. Nedenini hiç sormadım.",
                },
                Repeat = "Soğutma simidi. Sabaha az kaldı.", Alarm = "Kış! Kış!",
            });

            def.Hints['7'] = "Çalılar görüşü keser. Ağırlık uzaktan kara düşünceler fırlatır - atılarak içinden geçebilir ya da fenerinle havada kırabilirsin.";
            def.Hints['8'] = "Bu kavşak... rüyalarımdaki kavşak.";
            def.Hints['9'] = "Ece'nin evi. Penceresinde ışık var... değil mi?";
            return def;
        }
    }
}
