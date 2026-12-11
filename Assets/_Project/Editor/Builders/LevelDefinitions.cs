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

        public string[] IntroLines;
        public string[] MemoryTexts;      // in reading order of the 'M' cells
        public string[] MessageTexts;     // in reading order of the 'S' cells
        public readonly Dictionary<char, string> Hints = new Dictionary<char, string>();

        public LevelDefinition Enemy(char type, int x, int y, params (int, int)[] route)
        {
            Enemies.Add(new EnemySpawn(type, x, y, route));
            return this;
        }
    }

    public static class LevelDefinitions
    {
        public const string MainMenu = "MainMenu";
        public const string Level1 = "Level1_Ev";
        public const string Level2 = "Level2_Sokak";

        public const string VictoryText =
            "Kapı açılıyor. Sıcak bir ışık. Ece gülümsüyor: \"Alihan... Gelmene sevindim.\"\n" +
            "Sabah oldu. Yalnız değilsin.\n\n" +
            "Zor zamanlarda bir arkadaşına, ailene ya da bir uzmana ulaşmak güçlü olmaktır.";

        // =====================================================================
        // Level 1 - Ev (home). Teaches every mechanic, one room at a time.
        // =====================================================================
        public static LevelDefinition Home()
        {
            var m = new LevelLayout(40, 24);

            // Bedroom (start): carpet, a lit lamp, the first message.
            m.Fill(1, 1, 8, 7, ',').Put(6, 2, 'l').Put(3, 4, 'P').Put(5, 4, '1').Put(2, 6, 'S');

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
                IntroLines = new[] { "Ben Alihan. Saat 03:00 ve yine uyuyamıyorum.", "Telefon titriyor..." },
                MemoryTexts = new[]
                {
                    "Bir fotoğraf: ikimiz, geçen yaz, sahilde. Gülüyormuşum.",
                    "Annemin notu: \"Alihan, yemeğin fırında. Seni seviyorum.\"",
                    "Eski bir konser bileti. O gece sesim kısılana kadar şarkı söylemiştik.",
                },
                MessageTexts = new[] { "Ece: \"Alihan, uyanık mısın? Ben de uyuyamıyorum. Gelsene.\"" },
            };

            def.Enemy('F', 12, 13, (10, 12), (16, 15), (12, 15));                       // trapped behind glass
            def.Enemy('F', 20, 14, (19, 14), (23, 14), (23, 11), (19, 11));             // living room patrol
            def.Enemy('F', 32, 10, (28, 9), (37, 9), (37, 14), (28, 14));               // kitchen patrol

            def.Hints['1'] = "[WASD / Sol çubuk] Yürü";
            def.Hints['2'] = "[Space / A] Atıl - kırık zeminin üstünden atlayabilirsin";
            def.Hints['3'] = "Gölgeler ışığını görür. [Shift / LT] basılı tut: ışığını kıs, sessizce yürü";
            def.Hints['4'] = "[E / Y] Lambayı yak - ışık gölgeleri uzak tutar ve yanında nefes alırsın";
            def.Hints['5'] = "[F / Sol tık / X] Işık patlaması: gölgeleri iter ama umut harcar ve ses çıkarır";
            def.Hints['6'] = "Merdivenden in. Ece'nin evi birkaç sokak ötede.";
            return def;
        }

        // =====================================================================
        // Level 2 - Sokak (street -> park -> underpass -> Ece's street). Dawn comes as you progress.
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
            m.Fill(67, 12, 1, 2, '.');

            // --- Ece's street ---
            m.Fill(68, 8, 15, 2, ',').Fill(68, 10, 15, 6, '.').Fill(68, 16, 15, 2, ',');
            m.Fill(79, 3, 1, 5, ',').Put(79, 6, 'D').Put(79, 3, 'E');
            m.Put(70, 8, 'l').Put(74, 8, 'l').Put(78, 8, 'l').Put(77, 10, '9');

            var def = new LevelDefinition
            {
                SceneName = Level2,
                NextScene = "",
                Map = m,
                FloorMain = "floor_asphalt",
                FloorAlt = "floor_sidewalk",
                Wall = "wall_brick",
                PitTile = "pit_street",
                TableSprite = "bench",
                StartMinutes = 4 * 60,
                EndMinutes = 5 * 60 + 50,
                DoorRequiredMemories = 3,
                WaveInterval = 35f,
                AmbientIntensity = 0.12f,
                Dawn = true,
                IntroLines = new[] { "04:00. Sokak lambalarının çoğu sönük.", "Ece'nin evi parkın ve alt geçidin ötesinde." },
                MemoryTexts = new[]
                {
                    "Ece'yle çocukken yaptığımız bileklik. Hâlâ kopmamış.",
                    "Kendi el yazımla bir not: \"Bugün zor olabilir. Yarın yeni bir gün.\"",
                    "Kardeşimin çizdiği resim: ben, kocaman bir güneşin altında.",
                },
                MessageTexts = new[]
                {
                    "Ece: \"Alihan, yoldasın değil mi? Acele etme. Çay koydum.\"",
                    "Ece: \"Bazen ben de böyle hissediyorum. Konuşunca hafifliyor.\"",
                },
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
            def.Hints['9'] = "Ece'nin kapısı. Anıların seni buraya getirdi.";
            return def;
        }
    }
}
