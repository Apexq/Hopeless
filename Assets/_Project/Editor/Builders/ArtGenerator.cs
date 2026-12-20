using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Hopeless.EditorTools.PixelPainter;

namespace Hopeless.EditorTools
{
    /// <summary>
    /// Draws every sprite of the game in code (placeholder pixel art in one consistent style:
    /// muted night colours, 16x16 tiles). Replace any PNG in Generated/Sprites with real art later.
    /// </summary>
    public static class ArtGenerator
    {
        public const int PixelsPerUnit = 16;
        const string Folder = EditorUtil.Generated + "/Sprites";

        static readonly Color Outline = Rgb(18, 16, 26);
        static readonly Color Clear = new Color(0, 0, 0, 0);

        public static Dictionary<string, Sprite> GenerateAll()
        {
            EditorUtil.EnsureFolder(Folder);
            var jobs = new List<(string name, PixelPainter painter)>();
            void Add(string name, PixelPainter p) => jobs.Add((name, p));

            // ---- floors & walls ----
            Add("floor_wood", FloorWood());
            Add("floor_carpet", FloorCarpet());
            Add("floor_asphalt", FloorAsphalt());
            Add("floor_sidewalk", FloorSidewalk());
            Add("floor_grass", FloorGrass());
            Add("floor_school", FloorSchool());
            Add("floor_metro", FloorMetro());
            Add("wall_interior", WallInterior());
            Add("wall_metro", WallMetro());
            Add("wall_brick", WallBrick());
            Add("floor_void", WetAsphalt(13));
            // the night street of the nightmare
            Add("road_line_h", RoadLine(false));
            Add("road_line_v", RoadLine(true));
            Add("road_zebra", Zebra());
            Add("sidewalk_night", SidewalkNight());
            Add("street_lamp", StreetLamp());
            Add("shop_window", ShopFront(0));
            Add("shop_door", ShopFront(1));
            Add("shop_dark", ShopFront(2));
            Add("shop_shutter", ShopFront(3));
            Add("shop_sign_red", ShopSign(Rgb(200, 58, 64), true));
            Add("shop_sign_green", ShopSign(Rgb(70, 176, 104), true));
            Add("shop_sign_blue", ShopSign(Rgb(76, 128, 214), true));
            Add("shop_sign_off", ShopSign(Rgb(90, 86, 96), false));
            Add("roof", Roof(false));
            Add("roof_unit", Roof(true));
            Add("pit_floor", PitTile(Rgb(80, 66, 58)));
            Add("pit_street", PitTile(Rgb(70, 72, 78)));

            // ---- props ----
            Add("glass", Glass());
            Add("table", Table());
            Add("bench", Bench());
            Add("bush", Bush());
            Add("crate", Crate());
            Add("lamp_off", Lamp(false));
            Add("lamp_on", Lamp(true));
            Add("door_closed", Door(false));
            Add("door_open", Door(true));
            Add("exit_door", ExitDoor());
            Add("memory_photo", Photo());
            Add("message_phone", Phone());
            Add("cat_0", Cat(0));
            Add("bed", Bed(false));
            Add("bed_sleeping", Bed(true));
            Add("kuzgun", Kuzgun());
            Add("ece_riding", Ece(false));
            Add("ece_shadow", Ece(true));
            Add("ece_eyes", EceEyes());
            Add("skid_marks", SkidMarks());
            Add("flowers", Flowers());
            Add("cat_1", Cat(1));

            // ---- player (normal and "heavy" versions) ----
            for (int heavy = 0; heavy < 2; heavy++)
            {
                string prefix = heavy == 1 ? "player_heavy_" : "player_";
                Add(prefix + "idle_0", Player(PlayerPose.Idle, 0, heavy == 1));
                Add(prefix + "idle_1", Player(PlayerPose.Idle, 1, heavy == 1));
                for (int i = 0; i < 4; i++) Add(prefix + "walk_" + i, Player(PlayerPose.Walk, i, heavy == 1));
            }
            Add("player_dash", Player(PlayerPose.Dash, 0, false));
            Add("player_hit_0", Player(PlayerPose.Hit, 0, false));
            Add("player_hit_1", Player(PlayerPose.Hit, 1, false));

            // ---- enemies ----
            for (int i = 0; i < 3; i++) Add("whisper_" + i, Whisper(i));
            Add("whisper_eyes", WhisperEyes());
            for (int i = 0; i < 2; i++) Add("weight_" + i, Weight(i));
            Add("weight_eye", WeightEye());
            Add("dark_thought", DarkThought());

            // ---- icons & particles ----
            Add("icon_question", Glyph(new[] { ".###.", "#...#", "....#", "...#.", "..#..", "..#..", ".....", "..#.." }));
            Add("icon_exclamation", Glyph(new[] { "..#..", "..#..", "..#..", "..#..", "..#..", "..#..", ".....", "..#.." }));
            Add("particle_soft", SoftDot());
            Add("ui_circle", UICircle());
            var white = new PixelPainter(4, 4);
            white.Fill(Color.white);
            Add("ui_white", white);

            foreach (var job in jobs) job.painter.SavePng($"{Folder}/{job.name}.png");
            AssetDatabase.Refresh();

            var sprites = new Dictionary<string, Sprite>();
            foreach (var job in jobs)
            {
                string path = $"{Folder}/{job.name}.png";
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = job.name == "ui_circle" ? 64 : PixelsPerUnit;
                importer.filterMode = job.name.StartsWith("particle") || job.name == "ui_circle" ? FilterMode.Bilinear : FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
                sprites[job.name] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
            return sprites;
        }

        // ================= floors / walls =================

        static PixelPainter FloorWood()
        {
            var p = new PixelPainter(16, 16, 11);
            p.FillNoise(Rgb(92, 76, 66), 0.025f);
            for (int y = 0; y < 16; y += 4) p.Rect(0, y, 16, 1, Rgb(70, 57, 50));
            p.Set(5, 1, Rgb(70, 57, 50)); p.Set(5, 2, Rgb(70, 57, 50));
            p.Set(12, 5, Rgb(70, 57, 50)); p.Set(12, 6, Rgb(70, 57, 50));
            p.Set(2, 9, Rgb(70, 57, 50)); p.Set(2, 10, Rgb(70, 57, 50));
            p.Set(9, 13, Rgb(70, 57, 50)); p.Set(9, 14, Rgb(70, 57, 50));
            return p;
        }

        static PixelPainter FloorCarpet()
        {
            var p = new PixelPainter(16, 16, 12);
            p.FillNoise(Rgb(66, 84, 96), 0.02f);
            for (int y = 2; y < 16; y += 4)
            for (int x = (y / 4) % 2 * 2; x < 16; x += 4) p.Set(x, y, Rgb(86, 104, 116));
            return p;
        }

        /// <summary>The nightmare road: wet night asphalt, puddles that reflect a red light.</summary>
        // ------------------------------------------------------------------ the nightmare's night street

        /// <summary>Wet asphalt at night: dark, with puddles that mirror the shop lights and a red sign.</summary>
        static PixelPainter WetAsphalt(int seed)
        {
            var p = new PixelPainter(16, 16, seed);
            p.FillNoise(Rgb(46, 44, 52), 0.04f);
            // one puddle per tile, somewhere else on each kind of tile, with a faint warm shine in it
            float px = 3 + p.Rand() * 10, py = 3 + p.Rand() * 10;
            p.Ellipse(px, py, 3.5f, 1.4f, Rgb(36, 36, 46));
            p.Set((int)px, (int)py, Rgb(92, 82, 74));
            p.Set(9, 2, Rgb(62, 60, 68)); p.Set(2, 13, Rgb(62, 60, 68)); p.Set(14, 4, Rgb(62, 60, 68));
            return p;
        }

        /// <summary>The dashed middle line of the road: on the bottom edge (horizontal road) or the right edge (vertical road).</summary>
        static PixelPainter RoadLine(bool vertical)
        {
            PixelPainter p = WetAsphalt(vertical ? 33 : 32);
            Color paint = Rgb(206, 196, 156);
            if (vertical) p.Rect(14, 2, 2, 9, paint);
            else p.Rect(2, 14, 9, 2, paint);
            return p;
        }

        /// <summary>A zebra crossing: white bars, a bit worn.</summary>
        static PixelPainter Zebra()
        {
            PixelPainter p = WetAsphalt(34);
            foreach (int x in new[] { 1, 6, 11 }) p.Rect(x, 0, 3, 16, Rgb(186, 184, 178));
            for (int i = 0; i < 10; i++) p.Set((int)(p.Rand() * 16), (int)(p.Rand() * 16), Rgb(60, 58, 66));
            return p;
        }

        /// <summary>A street lamp, two cells tall: a pole on a base, an arm, and the lit head.</summary>
        static PixelPainter StreetLamp()
        {
            var p = new PixelPainter(16, 32, 36);
            p.Ellipse(8, 30, 4, 1.5f, Rgb(0, 0, 0, 90));    // shadow
            p.Rect(6, 28, 4, 3, Rgb(52, 54, 64));            // base
            p.Rect(7, 6, 2, 23, Rgb(70, 72, 84));            // pole
            p.Rect(7, 4, 6, 2, Rgb(70, 72, 84));             // arm
            p.Rect(10, 5, 5, 2, Rgb(90, 92, 104));           // head
            p.Rect(11, 7, 3, 1, Rgb(255, 232, 168));         // bulb
            p.Outline(Outline);
            return p;
        }

        /// <summary>Wet paving stones of the sidewalk.</summary>
        static PixelPainter SidewalkNight()
        {
            var p = new PixelPainter(16, 16, 35);
            p.FillNoise(Rgb(80, 80, 90), 0.03f);
            Color joint = Rgb(58, 58, 68);
            p.Rect(0, 0, 16, 1, joint);
            p.Rect(0, 8, 16, 1, joint);
            p.Rect(0, 0, 1, 8, joint);
            p.Rect(8, 8, 1, 8, joint);
            p.Set(4, 3, Rgb(120, 112, 100)); p.Set(12, 12, Rgb(120, 112, 100)); // wet shine
            return p;
        }

        /// <summary>
        /// The lower half of a shop, facing the street (the wall row just above the sidewalk).
        /// 0 = lit window with shelves, 1 = lit glass door, 2 = dark window, 3 = closed metal shutter.
        /// </summary>
        static PixelPainter ShopFront(int kind)
        {
            var p = new PixelPainter(16, 16, 40 + kind);
            p.FillNoise(Rgb(72, 66, 74), 0.03f);
            Color frame = Rgb(40, 36, 42), light = Rgb(236, 200, 124);
            switch (kind)
            {
                case 0:
                    p.Rect(1, 1, 14, 12, frame);
                    p.Rect(2, 2, 12, 10, light);
                    p.Rect(2, 6, 12, 1, Rgb(168, 128, 78));                      // shelves
                    p.Rect(2, 10, 12, 1, Rgb(168, 128, 78));
                    for (int i = 0; i < 7; i++)
                        p.Set(3 + (int)(p.Rand() * 10), (p.Rand() < 0.5f ? 5 : 9), new[] { Rgb(200, 70, 70), Rgb(80, 150, 90), Rgb(90, 110, 190) }[i % 3]);
                    break;
                case 1:
                    p.Rect(4, 1, 8, 15, frame);
                    p.Rect(5, 2, 6, 14, Rgb(220, 186, 118));
                    p.Rect(10, 8, 1, 2, Rgb(90, 80, 70));                       // handle
                    break;
                case 2:
                    p.Rect(1, 1, 14, 12, frame);
                    p.Rect(2, 2, 12, 10, Rgb(30, 34, 48));
                    p.Line(3, 10, 9, 3, Rgb(60, 66, 86));                        // reflection
                    break;
                default:
                    p.Rect(0, 0, 16, 15, Rgb(96, 98, 108));
                    for (int y = 1; y < 15; y += 2) p.Rect(0, y, 16, 1, Rgb(72, 74, 84));
                    p.Rect(7, 12, 2, 2, Rgb(180, 160, 90));                      // padlock
                    p.Rect(2, 5, 4, 1, Rgb(150, 70, 140)); p.Rect(3, 6, 2, 1, Rgb(150, 70, 140)); // graffiti
                    break;
            }
            if (kind != 1 && kind != 3) p.Rect(1, 13, 14, 1, Rgb(98, 92, 100)); // window sill
            p.Rect(0, 15, 16, 1, Rgb(34, 30, 36));                                // where it meets the sidewalk
            return p;
        }

        /// <summary>The upper half of a shop: the roof seen from above, then the sign board over the window.</summary>
        static PixelPainter ShopSign(Color sign, bool lit)
        {
            var p = new PixelPainter(16, 16, 50);
            p.FillNoise(Rgb(30, 28, 36), 0.03f);             // roof
            p.Rect(0, 6, 16, 2, Rgb(52, 48, 58));             // roof edge
            p.Rect(0, 8, 16, 8, Rgb(72, 66, 74));             // facade
            p.Rect(0, 9, 16, 5, sign);                        // the sign board
            if (lit)
            {
                Color letters = Color.Lerp(sign, Color.white, 0.7f);
                foreach (int x in new[] { 2, 5, 8, 11 }) p.Rect(x, 10, 2, 3, letters);
            }
            p.Rect(0, 14, 16, 2, Rgb(56, 50, 58));            // shadow over the window
            return p;
        }

        /// <summary>A flat roof seen from above (the blocks around the street); some have an air-conditioning unit.</summary>
        static PixelPainter Roof(bool unit)
        {
            var p = new PixelPainter(16, 16, unit ? 61 : 60);
            p.FillNoise(Rgb(32, 30, 38), 0.04f);
            for (int i = 0; i < 8; i++) p.Set((int)(p.Rand() * 16), (int)(p.Rand() * 16), Rgb(46, 44, 54));
            if (unit)
            {
                p.Rect(4, 4, 8, 6, Rgb(86, 88, 98));
                p.Rect(5, 5, 6, 4, Rgb(64, 66, 76));
                for (int x = 5; x < 11; x += 2) p.Rect(x, 5, 1, 4, Rgb(100, 102, 112));
            }
            return p;
        }

        static PixelPainter FloorAsphalt()
        {
            var p = new PixelPainter(16, 16, 13);
            p.FillNoise(Rgb(64, 66, 74), 0.03f);
            for (int i = 0; i < 6; i++) p.Set((int)(p.Rand() * 16), (int)(p.Rand() * 16), Rgb(84, 86, 94));
            return p;
        }

        static PixelPainter FloorSidewalk()
        {
            var p = new PixelPainter(16, 16, 14);
            p.FillNoise(Rgb(108, 108, 114), 0.02f);
            p.Rect(0, 0, 16, 1, Rgb(84, 84, 92));
            p.Rect(0, 8, 16, 1, Rgb(84, 84, 92));
            p.Rect(0, 0, 1, 16, Rgb(84, 84, 92));
            p.Rect(8, 0, 1, 8, Rgb(84, 84, 92));
            return p;
        }

        /// <summary>Worn linoleum: a quiet two-tone checker.</summary>
        static PixelPainter FloorSchool()
        {
            var p = new PixelPainter(16, 16, 19);
            p.FillNoise(Rgb(104, 112, 104), 0.02f);
            p.Rect(8, 0, 8, 8, Rgb(88, 96, 92));
            p.Rect(0, 8, 8, 8, Rgb(88, 96, 92));
            p.Set(3, 5, Rgb(76, 82, 80)); p.Set(4, 5, Rgb(76, 82, 80)); p.Set(12, 11, Rgb(76, 82, 80));
            return p;
        }

        static PixelPainter FloorMetro()
        {
            var p = new PixelPainter(16, 16, 20);
            p.FillNoise(Rgb(84, 88, 100), 0.025f);
            p.Rect(0, 0, 16, 1, Rgb(62, 66, 78));
            p.Rect(0, 0, 1, 16, Rgb(62, 66, 78));
            for (int i = 0; i < 6; i++) p.Set(1 + (int)(p.Rand() * 14), 1 + (int)(p.Rand() * 14), Rgb(104, 108, 120));
            return p;
        }

        static PixelPainter FloorGrass()
        {
            var p = new PixelPainter(16, 16, 15);
            p.FillNoise(Rgb(52, 82, 60), 0.03f);
            for (int i = 0; i < 14; i++)
            {
                int x = (int)(p.Rand() * 16), y = (int)(p.Rand() * 15);
                p.Set(x, y, Rgb(74, 108, 76));
                p.Set(x, y + 1, Rgb(62, 96, 68));
            }
            return p;
        }

        static PixelPainter WallInterior()
        {
            var p = new PixelPainter(16, 16, 16);
            p.FillNoise(Rgb(132, 122, 140), 0.02f);         // top of the wall
            p.Rect(0, 10, 16, 6, Rgb(88, 78, 98));         // front face
            p.Rect(0, 10, 16, 1, Rgb(64, 56, 74));
            p.Rect(0, 15, 16, 1, Rgb(54, 46, 62));
            return p;
        }

        /// <summary>Small glazed station tiles with one coloured stripe.</summary>
        static PixelPainter WallMetro()
        {
            var p = new PixelPainter(16, 16, 22);
            p.FillNoise(Rgb(112, 124, 130), 0.02f);
            Color joint = Rgb(80, 90, 98);
            for (int y = 3; y < 16; y += 4) p.Rect(0, y, 16, 1, joint);
            for (int x = 3; x < 16; x += 4) p.Rect(x, 0, 1, 16, joint);
            p.Rect(0, 8, 16, 3, Rgb(54, 92, 108));
            p.Rect(0, 15, 16, 1, Rgb(50, 56, 66));
            return p;
        }

        static PixelPainter WallBrick()
        {
            var p = new PixelPainter(16, 16, 17);
            p.FillNoise(Rgb(112, 70, 62), 0.03f);
            Color mortar = Rgb(70, 50, 48);
            for (int y = 3; y < 16; y += 4) p.Rect(0, y, 16, 1, mortar);
            for (int row = 0; row < 4; row++)
            {
                int offset = row % 2 == 0 ? 0 : 4;
                for (int x = offset; x < 16; x += 8) p.Rect(x, row * 4, 1, 3, mortar);
            }
            p.Rect(0, 0, 16, 2, Rgb(140, 96, 84));
            return p;
        }

        static PixelPainter PitTile(Color rim)
        {
            var p = new PixelPainter(16, 16, 18);
            p.Fill(rim);
            p.Rect(1, 1, 14, 14, Rgb(10, 9, 14));
            for (int i = 0; i < 10; i++)
            {
                int x = 1 + (int)(p.Rand() * 14);
                p.Set(x, 1, Shade(rim, -0.1f));
                p.Set(1 + (int)(p.Rand() * 14), 14, Shade(rim, -0.15f));
            }
            p.Rect(2, 2, 12, 2, Rgb(22, 20, 28));
            return p;
        }

        // ================= props =================

        static PixelPainter Glass()
        {
            var p = new PixelPainter(16, 16, 19);
            p.Fill(Rgb(150, 196, 226, 90));
            p.Rect(0, 0, 16, 1, Rgb(190, 220, 240, 200));
            p.Rect(0, 15, 16, 1, Rgb(110, 150, 180, 200));
            p.Line(3, 12, 10, 3, Rgb(230, 245, 255, 150));
            p.Line(6, 13, 12, 6, Rgb(230, 245, 255, 90));
            return p;
        }

        static PixelPainter Table()
        {
            var p = new PixelPainter(16, 16, 20);
            p.Rect(1, 3, 14, 9, Rgb(120, 88, 64));
            p.Rect(1, 3, 14, 1, Rgb(150, 112, 84));
            p.Rect(1, 11, 14, 2, Rgb(84, 60, 44));
            p.Rect(2, 13, 2, 2, Rgb(60, 44, 34));
            p.Rect(12, 13, 2, 2, Rgb(60, 44, 34));
            p.Rect(5, 5, 3, 2, Rgb(200, 190, 170)); // a cup
            p.Outline(Outline);
            return p;
        }

        /// <summary>Alihan's bed (1x2 tiles), seen from above. Sleeping: his head on the pillow, the blanket over him.</summary>
        static PixelPainter Bed(bool sleeping)
        {
            var p = new PixelPainter(16, 32, 22);
            Color wood = Rgb(110, 78, 56), woodDark = Rgb(84, 58, 42), sheet = Rgb(206, 206, 216),
                  blanket = Rgb(66, 86, 136), stripe = Rgb(84, 106, 158);
            p.Rect(0, 0, 16, 32, wood);
            p.Rect(0, 0, 16, 4, woodDark);                 // headboard
            p.Rect(0, 29, 16, 3, woodDark);                // footboard
            p.Rect(1, 4, 14, 25, sheet);
            p.Rect(3, 5, 10, 5, Rgb(228, 228, 236));       // pillow
            int top = sleeping ? 11 : 19;                  // thrown back after waking up
            p.Rect(1, top, 14, 29 - top, blanket);
            for (int y = top + 3; y < 29; y += 4) p.Rect(1, y, 14, 1, stripe);
            p.Rect(1, top, 14, 2, Rgb(222, 222, 232));     // folded edge
            if (sleeping)
            {
                p.Ellipse(8, 19, 4.5f, 8f, stripe);       // his body under the blanket
                p.Circle(8, 8, 3f, Rgb(232, 192, 160));    // face
                p.Rect(5, 5, 7, 2, Rgb(52, 40, 44));       // hair
                p.Set(5, 7, Rgb(52, 40, 44));
                p.Rect(6, 8, 2, 1, Rgb(90, 60, 60));       // closed eyes
                p.Rect(9, 8, 2, 1, Rgb(90, 60, 60));
            }
            p.Outline(Outline);
            return p;
        }

        /// <summary>
        /// Kuzgun, Alihan's old 125 cc motorbike, seen from the side. The front seat is empty: it is waiting for him.
        /// Ece is a separate sprite on the same 32x30 canvas, so she sits on the back seat when both are at the
        /// same position, and can be thrown off in the crash.
        /// </summary>
        static PixelPainter Kuzgun()
        {
            var p = new PixelPainter(32, 30, 23);
            Color tire = Rgb(28, 28, 32), rim = Rgb(150, 150, 164), body = Rgb(46, 46, 60), shine = Rgb(140, 140, 162),
                  seat = Rgb(52, 40, 40), engine = Rgb(78, 78, 88), chrome = Rgb(160, 160, 172), lamp = Rgb(255, 232, 150);
            foreach (float x in new[] { 7.5f, 25.5f })
            {
                p.Circle(x, 24, 5f, tire);
                p.Circle(x, 24, 2.6f, rim);
                p.Circle(x, 24, 1.2f, tire);
            }
            p.Rect(3, 17, 9, 2, body);                     // rear fender
            p.Rect(12, 18, 7, 5, engine);
            p.Rect(14, 19, 3, 3, shine);
            p.Line(12, 23, 2, 22, chrome);                 // exhaust
            p.Line(12, 24, 3, 23, chrome);
            p.Line(19, 15, 14, 23, body);                  // frame
            p.Line(20, 15, 15, 23, body);
            p.Rect(14, 13, 8, 5, body);                    // tank
            p.Rect(15, 13, 6, 1, shine);
            p.Rect(4, 15, 11, 2, seat);
            p.Line(23, 11, 25, 24, chrome);                // fork
            p.Line(24, 11, 26, 24, chrome);
            p.Rect(21, 10, 4, 1, body);                    // handlebar
            p.Rect(20, 9, 2, 1, tire);
            p.Rect(23, 18, 6, 1, body);                    // front fender
            p.Rect(26, 12, 3, 3, lamp);                    // headlight
            p.Rect(2, 16, 2, 2, Rgb(220, 40, 44));         // tail light
            p.Rect(14, 14, 7, 1, shine);                   // the shine on the tank
            p.Outline(Outline);
            return p;
        }

        /// <summary>Ece on Kuzgun's back seat, one arm up: "Daha hızlı!". The shadow version is what she turns into.</summary>
        static PixelPainter Ece(bool shadow)
        {
            var p = new PixelPainter(32, 30, 23);
            Color tire = Rgb(28, 28, 32);
            Color skin = Rgb(236, 198, 168), hair = Rgb(86, 48, 36), jacket = Rgb(176, 62, 74),
                  jacketDark = Rgb(132, 44, 56), jeans = Rgb(62, 82, 132);
            p.Rect(6, 13, 6, 2, jeans);
            p.Rect(10, 15, 2, 5, jeans);
            p.Rect(10, 20, 3, 1, tire);
            p.Rect(5, 6, 5, 8, jacket);
            p.Rect(5, 6, 1, 8, jacketDark);
            p.Line(9, 7, 12, 2, jacket);
            p.Set(12, 1, skin);
            p.Rect(4, 2, 3, 8, hair);
            p.Circle(7.5f, 4, 2.4f, skin);
            p.Rect(5, 1, 5, 2, hair);
            p.Set(9, 4, Rgb(40, 30, 30));
            p.Outline(Outline);
            if (shadow) p.Tint(c => new Color(0.08f, 0.05f, 0.13f, c.a * 0.95f));
            return p;
        }

        /// <summary>The shadow's eyes, where Ece's face was.</summary>
        static PixelPainter EceEyes()
        {
            var p = new PixelPainter(32, 30, 24);
            p.Set(7, 4, Rgb(255, 225, 225));
            p.Set(9, 4, Rgb(255, 225, 225));
            return p;
        }

        /// <summary>Two dark, curving tyre marks on the asphalt (3 tiles wide). Floor decal, no collider.</summary>
        static PixelPainter SkidMarks()
        {
            var p = new PixelPainter(48, 16, 25);
            Color mark = Rgb(16, 14, 18, 190);
            for (int x = 2; x < 46; x++)
            {
                if (p.Rand() < 0.12f) continue;            // worn away in places
                int bend = Mathf.RoundToInt(3f * Mathf.Sin(x / 14f));
                p.Rect(x, 4 + bend, 1, 2, mark);
                p.Rect(x, 9 + bend, 1, 2, mark);
            }
            return p;
        }

        /// <summary>A faded bunch of flowers someone left at the crossroads.</summary>
        static PixelPainter Flowers()
        {
            var p = new PixelPainter(16, 16, 26);
            for (int y = 7; y < 15; y++) p.Rect(8 - (y - 7) / 2, y, 1 + (y - 7), 1, Rgb(196, 186, 166)); // paper
            p.Line(7, 6, 6, 12, Rgb(70, 96, 64));
            p.Line(9, 6, 10, 12, Rgb(70, 96, 64));
            p.Circle(6, 5, 1.8f, Rgb(150, 92, 104));
            p.Circle(10, 5, 1.8f, Rgb(170, 152, 96));
            p.Circle(8, 3, 1.8f, Rgb(140, 120, 150));
            p.Outline(Outline);
            return p;
        }

        static PixelPainter Bench()
        {
            var p = new PixelPainter(16, 16, 21);
            for (int i = 0; i < 3; i++) p.Rect(1, 4 + i * 3, 14, 2, Rgb(122, 92, 66));
            p.Rect(2, 12, 2, 3, Rgb(50, 50, 56));
            p.Rect(12, 12, 2, 3, Rgb(50, 50, 56));
            p.Outline(Outline);
            return p;
        }

        static PixelPainter Bush()
        {
            var p = new PixelPainter(16, 16, 22);
            p.Circle(8, 9, 6.5f, Rgb(40, 74, 50));
            p.Circle(5, 7, 4f, Rgb(48, 88, 58));
            p.Circle(11, 7, 4f, Rgb(46, 84, 56));
            for (int i = 0; i < 10; i++) p.Set(3 + (int)(p.Rand() * 10), 3 + (int)(p.Rand() * 9), Rgb(70, 116, 78));
            p.Outline(Outline);
            return p;
        }

        static PixelPainter Crate()
        {
            var p = new PixelPainter(16, 16, 23);
            p.Rect(1, 2, 14, 13, Rgb(128, 98, 60));
            p.Rect(1, 2, 14, 2, Rgb(156, 122, 78));
            p.Line(2, 4, 13, 13, Rgb(96, 72, 44));
            p.Line(13, 4, 2, 13, Rgb(96, 72, 44));
            p.Rect(1, 8, 14, 1, Rgb(96, 72, 44));
            p.Outline(Outline);
            return p;
        }

        static PixelPainter Lamp(bool on)
        {
            var p = new PixelPainter(16, 16, 24);
            p.Ellipse(8, 13, 4, 2, Rgb(0, 0, 0, 90));      // shadow
            p.Rect(7, 4, 2, 10, Rgb(60, 62, 72));           // pole
            p.Rect(4, 2, 8, 3, Rgb(82, 84, 96));            // head
            p.Rect(5, 4, 6, 1, on ? Rgb(255, 236, 170) : Rgb(120, 118, 110));
            if (on) { p.Set(6, 5, Rgb(255, 220, 140, 160)); p.Set(9, 5, Rgb(255, 220, 140, 160)); }
            p.Outline(Outline);
            return p;
        }

        static PixelPainter Door(bool open)
        {
            var p = new PixelPainter(16, 16, 25);
            p.Rect(0, 0, 16, 16, Rgb(70, 56, 48));            // frame
            if (open)
            {
                p.Rect(2, 1, 12, 15, Rgb(14, 12, 18));
                p.Rect(2, 1, 2, 15, Rgb(108, 78, 56));        // door swung aside
            }
            else
            {
                p.Rect(2, 1, 12, 15, Rgb(122, 88, 60));
                p.Rect(4, 3, 8, 4, Rgb(104, 74, 50));
                p.Rect(4, 9, 8, 5, Rgb(104, 74, 50));
                p.Rect(11, 8, 1, 1, Rgb(220, 190, 110));      // knob
            }
            return p;
        }

        static PixelPainter ExitDoor()
        {
            var p = new PixelPainter(16, 16, 26);
            p.Rect(0, 0, 16, 16, Rgb(70, 56, 48));
            p.Rect(2, 1, 12, 15, Rgb(255, 214, 140));
            p.Rect(4, 3, 8, 11, Rgb(255, 232, 180));
            p.Rect(2, 1, 2, 15, Rgb(122, 88, 60));
            return p;
        }

        static PixelPainter Photo()
        {
            var p = new PixelPainter(16, 16, 27);
            p.Rect(3, 2, 10, 12, Rgb(236, 232, 220));
            p.Rect(4, 3, 8, 6, Rgb(120, 170, 210));          // sky
            p.Rect(4, 7, 8, 2, Rgb(222, 200, 140));          // sand
            p.Set(6, 6, Rgb(60, 50, 50)); p.Set(9, 6, Rgb(60, 50, 50)); // two little people
            p.Set(6, 5, Rgb(230, 190, 160)); p.Set(9, 5, Rgb(230, 190, 160));
            p.Outline(Outline);
            return p;
        }

        static PixelPainter Phone()
        {
            var p = new PixelPainter(16, 16, 28);
            p.Rect(5, 2, 7, 12, Rgb(36, 36, 44));
            p.Rect(6, 3, 5, 9, Rgb(120, 220, 230));
            p.Rect(7, 5, 3, 2, Rgb(255, 255, 255));          // message bubble
            p.Set(8, 7, Rgb(255, 255, 255));
            p.Outline(Outline);
            return p;
        }

        static PixelPainter Cat(int frame)
        {
            var p = new PixelPainter(16, 16, 29);
            float breathe = frame * 0.4f;
            Color fur = Rgb(206, 128, 62), dark = Rgb(160, 92, 44);
            p.Ellipse(8, 10, 5.5f + breathe, 3.5f + breathe * 0.5f, fur);   // body
            p.Circle(4, 8, 3f, fur);                                         // head
            p.Set(2, 5, fur); p.Set(5, 5, fur);                              // ears
            p.Set(2, 6, fur); p.Set(5, 6, fur);
            p.Line(12, 12, 14, 9, dark);                                     // tail
            p.Line(7, 9, 10, 9, dark); p.Line(8, 11, 11, 11, dark);          // stripes
            p.Set(3, 8, Rgb(30, 30, 30)); p.Set(5, 8, Rgb(30, 30, 30));      // closed eyes
            p.Outline(Outline);
            return p;
        }

        // ================= player =================

        enum PlayerPose { Idle, Walk, Dash, Hit }

        static PixelPainter Player(PlayerPose pose, int frame, bool heavy)
        {
            var p = new PixelPainter(16, 16, 30 + frame);
            Color skin = Rgb(232, 192, 160), hair = Rgb(52, 40, 44), hoodie = Rgb(64, 96, 132),
                  hoodieDark = Rgb(46, 70, 100), scarf = Rgb(240, 196, 72), pants = Rgb(44, 44, 58), shoe = Rgb(28, 26, 32);

            int bob = pose == PlayerPose.Idle && frame == 1 ? 1 : 0;
            if (pose == PlayerPose.Walk && (frame == 1 || frame == 3)) bob = 1;
            int head = heavy ? 1 : 0;   // heavy: head hangs lower
            int lean = pose == PlayerPose.Dash ? 1 : 0;

            // legs
            int leftLeg = 0, rightLeg = 0;
            if (pose == PlayerPose.Walk) { leftLeg = frame == 0 ? -1 : frame == 2 ? 1 : 0; rightLeg = -leftLeg; }
            if (pose == PlayerPose.Dash) { leftLeg = -1; rightLeg = 1; }
            p.Rect(6, 12 + leftLeg, 2, 3, pants); p.Rect(6, 15 + leftLeg, 2, 1, shoe);
            p.Rect(9, 12 + rightLeg, 2, 3, pants); p.Rect(9, 15 + rightLeg, 2, 1, shoe);

            // body
            p.Rect(5 + lean, 7 + bob + head, 7, 6 - head, hoodie);
            p.Rect(5 + lean, 11 + bob, 7, 1, hoodieDark);
            // arms (swing while walking)
            int swing = pose == PlayerPose.Walk ? (frame == 0 ? 1 : frame == 2 ? -1 : 0) : 0;
            p.Rect(4 + lean, 8 + bob + head + swing, 1, 4, hoodieDark);
            p.Rect(12 + lean, 8 + bob + head - swing, 1, 4, hoodieDark);
            // scarf - the little yellow spot of hope
            p.Rect(5 + lean, 7 + bob + head, 7, 1, scarf);
            p.Set(10 + lean, 8 + bob + head, scarf);

            // head
            int hy = 4 + bob + head * 2;
            p.Circle(8.5f + lean * 1.5f, hy, 3.2f, skin);
            p.Rect(5 + lean, hy - 3, 7, 2, hair);
            p.Set(5 + lean, hy - 1, hair);
            if (pose == PlayerPose.Hit)
            {
                p.Set(7, hy, Rgb(40, 30, 30)); p.Set(10, hy, Rgb(40, 30, 30));
                p.Rect(7, hy + 1, 4, 1, Rgb(150, 90, 90));
            }
            else
            {
                p.Set(7 + lean, hy + (heavy ? 1 : 0), Rgb(40, 30, 30));
                p.Set(10 + lean, hy + (heavy ? 1 : 0), Rgb(40, 30, 30));
            }

            p.Outline(Outline);

            if (heavy) p.Tint(c => Color.Lerp(c, new Color(c.grayscale, c.grayscale, c.grayscale * 1.1f, c.a), 0.55f) * new Color(0.85f, 0.85f, 0.9f, 1f));
            if (pose == PlayerPose.Hit && frame == 1) p.Tint(c => Color.Lerp(c, new Color(0.75f, 0.6f, 1f, c.a), 0.5f));
            return p;
        }

        // ================= enemies =================

        static PixelPainter Whisper(int frame)
        {
            var p = new PixelPainter(16, 16, 40 + frame);
            Color core = Rgb(22, 16, 34, 235), rim = Rgb(66, 46, 104, 220);
            p.Circle(8, 7, 5.5f, rim);
            p.Circle(8, 7, 4.6f, core);
            // trailing tendrils, different every frame
            for (int i = 0; i < 4; i++)
            {
                int x = 4 + i * 2 + ((frame + i) % 2);
                int len = 3 + (frame + i * 2) % 3;
                p.Rect(x, 11, 1, len, core);
                p.Set(x, 11 + len, rim);
            }
            p.Set(4, 3 + frame % 2, rim);
            p.Set(12, 4 - frame % 2, rim);
            return p;
        }

        static PixelPainter WhisperEyes()
        {
            var p = new PixelPainter(16, 16, 45);
            p.Rect(5, 6, 2, 2, Color.white);
            p.Rect(9, 6, 2, 2, Color.white);
            return p;
        }

        static PixelPainter Weight(int frame)
        {
            var p = new PixelPainter(24, 24, 50 + frame);
            Color core = Rgb(18, 14, 26, 245), rim = Rgb(54, 40, 78, 230);
            p.Ellipse(12, 12, 10f, 9f, rim);
            p.Ellipse(12, 12, 9f, 8f, core);
            // drips
            for (int i = 0; i < 5; i++)
            {
                int x = 5 + i * 3 + frame;
                int len = 2 + (i + frame) % 3;
                p.Rect(x, 19, 2, len, core);
            }
            p.Rect(7, 15, 10, 1, Rgb(40, 30, 58));
            return p;
        }

        static PixelPainter WeightEye()
        {
            var p = new PixelPainter(24, 24, 55);
            p.Ellipse(12, 9, 4f, 2.6f, Color.white);
            p.Rect(11, 8, 2, 2, Rgb(140, 140, 140));
            return p;
        }

        static PixelPainter DarkThought()
        {
            var p = new PixelPainter(8, 8, 60);
            p.Circle(4, 4, 3.6f, Rgb(120, 80, 190, 200));
            p.Circle(4, 4, 2.6f, Rgb(30, 18, 50, 255));
            p.Set(3, 3, Rgb(200, 170, 255));
            return p;
        }

        // ================= icons =================

        static PixelPainter Glyph(string[] rows)
        {
            var p = new PixelPainter(8, 10, 70);
            for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] == '#') p.Set(x + 1, y + 1, Color.white);
            p.Outline(Rgb(20, 16, 26));
            return p;
        }

        static PixelPainter SoftDot()
        {
            var p = new PixelPainter(16, 16, 80);
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(8, 8)) / 8f;
                p.Set(x, y, new Color(1, 1, 1, Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d)));
            }
            return p;
        }

        static PixelPainter UICircle()
        {
            var p = new PixelPainter(64, 64, 81);
            for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(32, 32));
                p.Set(x, y, new Color(1, 1, 1, Mathf.Clamp01(31.5f - d)));
            }
            return p;
        }
    }
}
