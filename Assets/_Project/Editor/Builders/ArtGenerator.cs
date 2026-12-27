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
            Add("morning_photo", MorningPhoto());
            // the metro station
            Add("metro_track_top", MetroTrack(true));
            Add("metro_track_bottom", MetroTrack(false));
            Add("metro_platform", MetroPlatform(0));
            Add("metro_platform_edge_bottom", MetroPlatform(1));
            Add("metro_platform_edge_top", MetroPlatform(2));
            Add("metro_grate", MetroGrate());
            Add("metro_wall_face", MetroWallFace());
            Add("metro_sign", SignBoard(3, Rgb(40, 70, 150), "SELVİ", true));
            Add("lost_property_sign", SignBoard(3, Rgb(210, 120, 40), "KAYIP EŞYA", false));
            Add("metro_ad", MetroAd());
            Add("metro_map", MetroMap());
            Add("metro_clock", MetroClock());
            Add("exit_sign", ExitSign());
            Add("guide_arrow_floor", GuideArrow());
            Add("turnstile", Turnstile());
            Add("metro_train", MetroTrain());
            // Ece's house
            Add("ece_house", EceHouse(false));
            Add("ece_house_open", EceHouse(true));
            // decoration: Alihan's home
            Add("poster_kuzgun", PosterKuzgun());
            Add("window_night", WindowNight());
            Add("frame_family", FrameFamily());
            Add("frame_landscape", FrameLandscape());
            Add("coat_hooks", CoatHooks());
            Add("desk_pc", DeskPc());
            Add("wardrobe", Wardrobe());
            Add("clothes_pile", ClothesPile());
            Add("rug_bedroom", Rug(3, 2, Rgb(130, 44, 54), Rgb(90, 30, 40), 160));
            Add("rug_living", Rug(4, 1, Rgb(176, 134, 84), Rgb(120, 80, 50), 161));
            Add("rug_runner", Rug(4, 1, Rgb(60, 90, 120), Rgb(40, 60, 84), 162));
            Add("tv_stand", TvStand());
            Add("sofa", Sofa());
            Add("bookshelf", Bookshelf());
            Add("plant", Plant());
            Add("kitchen_counter", KitchenCounter());
            Add("fridge", Fridge());
            Add("dining_table", DiningTable());
            Add("kitchen_cabinet", KitchenCabinet());
            Add("shoe_rack", ShoeRack());
            Add("stairs_down", StairsDown());
            // decoration: the school
            Add("blackboard", Blackboard());
            Add("flag_tr", FlagTr());
            Add("bulletin_board", BulletinBoard());
            Add("teacher_desk", TeacherDesk());
            Add("lockers", Lockers());
            Add("basketball_hoop", BasketballHoop());
            Add("gym_court", GymCourt());
            Add("gym_bench", GymBench());
            Add("bookshelf_tall", BookshelfTall());
            Add("school_desk", SchoolDesk());
            Add("library_sign", SignBoard(3, Rgb(90, 60, 120), "KÜTÜPHANE", false));
            // decoration: the street and the metro
            Add("parked_car_blue", ParkedCar(Rgb(60, 90, 150), 155));
            Add("parked_car_white", ParkedCar(Rgb(210, 210, 214), 156));
            Add("candles", Candles());
            Add("ad_apextft", ApexTftAd());
            Add("poster_apextft", ApexTftPoster());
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
            Add("alihan_riding", AlihanRiding());
            Add("ece_shadow", Ece(true));
            Add("ece_eyes", EceEyes());
            Add("skid_marks", SkidMarks());
            Add("dream_car", DreamCar(false));
            Add("dream_car_hit", DreamCar(true));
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
            Add("player_attack_0", Player(PlayerPose.Attack, 0, false));
            Add("player_attack_1", Player(PlayerPose.Attack, 1, false));
            Add("slash_arc", SlashArc());

            // ---- the people Alihan meets in the night, and a dog ----
            foreach (var (name, look) in NpcLooks)
            {
                for (int i = 0; i < 2; i++) Add($"{name}_idle_{i}", NpcPerson(look, false, i));
                for (int i = 0; i < 4; i++) Add($"{name}_walk_{i}", NpcPerson(look, true, i));
            }
            for (int i = 0; i < 2; i++) Add("dog_idle_" + i, Dog(false, i));
            for (int i = 0; i < 4; i++) Add("dog_walk_" + i, Dog(true, i));
            Add("icon_talk", TalkIcon());
            Add("bakery", Bakery());
            Add("player_hit_0", Player(PlayerPose.Hit, 0, false));
            Add("player_hit_1", Player(PlayerPose.Hit, 1, false));

            // ---- enemies ----
            for (int i = 0; i < 3; i++) Add("whisper_" + i, Whisper(i));
            Add("whisper_eyes", WhisperEyes());
            for (int i = 0; i < 2; i++) Add("weight_" + i, Weight(i));
            Add("weight_eye", WeightEye());
            for (int i = 0; i < 2; i++) Add("lie_" + i, Lie(i));
            Add("lie_eyes", LieEyes());
            Add("dark_thought", DarkThought());

            // ---- icons & particles ----
            Add("icon_question", Glyph(new[] { ".###.", "#...#", "....#", "...#.", "..#..", "..#..", ".....", "..#.." }));
            Add("icon_exclamation", Glyph(new[] { "..#..", "..#..", "..#..", "..#..", "..#..", "..#..", ".....", "..#.." }));
            Add("particle_soft", SoftDot());
            Add("ui_circle", UICircle());
            Add("particle_ring", WarningRing());
            Add("wave_face", WaveFace());
            Add("ece_door", EceDoorWood());
            Add("ece_house_dark", EceHouse(false, roomLit: false));
            Add("door_frame_glow", DoorFrameGlow());
            Add("icon_knock", KnockingHand());
            Add("ui_soft_edge", SoftEdge());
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
                importer.filterMode = job.name.StartsWith("particle") || job.name.StartsWith("ui_soft") || job.name == "ui_circle" ? FilterMode.Bilinear : FilterMode.Point;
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

        // ------------------------------------------------------------------ the last screen

        /// <summary>
        /// The photo on the last screen (240x135, 16:9, drawn 8x bigger): the same street as the nightmare,
        /// but at sunrise. Kuzgun is repaired, Ece sits on the back seat making a "V" with the hand in the
        /// cast, Alihan stands next to them with his hand on the seat. The yellow scarf, the red jacket and
        /// the dark bike have the same colours as the game sprites.
        /// </summary>
        static PixelPainter MorningPhoto()
        {
            const int W = 240, H = 135;
            var p = new PixelPainter(W, H, 77);

            // ---- the sky: night blue at the top, pink, then gold at the horizon
            Color top = Rgb(34, 36, 84), mid = Rgb(156, 96, 140), low = Rgb(252, 176, 112);
            for (int y = 0; y < 100; y++)
            {
                float t = y / 99f;
                Color c = t < 0.5f ? Color.Lerp(top, mid, t * 2f) : Color.Lerp(mid, low, (t - 0.5f) * 2f);
                for (int x = 0; x < W; x++) p.Set(x, y, Shade(c, (p.Rand() - 0.5f) * 0.02f));
            }
            for (int i = 0; i < 18; i++)   // the last stars of the night
            {
                int x = (int)(p.Rand() * W), y = (int)(p.Rand() * 26);
                p.Set(x, y, Color.Lerp(top, Color.white, 0.4f + 0.5f * (1f - y / 26f)));
            }
            // the sun, rising between the houses, with a soft glow
            Glow(p, 150, 86, 46, Rgb(255, 214, 150), 0.55f);
            p.Circle(150, 86, 13, Rgb(255, 236, 180));
            p.Circle(150, 86, 10, Rgb(255, 246, 214));
            // thin clouds, lit from below
            foreach (var (cx, cy, rx) in new[] { (52f, 30f, 26f), (36f, 37f, 14f), (176f, 22f, 24f), (214f, 40f, 16f), (110f, 48f, 18f) })
            {
                p.Ellipse(cx, cy, rx, 2.2f, Rgb(222, 138, 152));
                p.Rect((int)(cx - rx * 0.6f), (int)cy + 1, (int)(rx * 1.2f), 1, Rgb(255, 196, 150));
            }

            // ---- far houses (hazy purple), low in the middle so the sun can be seen
            Color far = Rgb(112, 74, 108), farWindow = Rgb(255, 206, 140);
            int[,] blocks = { { 0, 30, 62 }, { 30, 22, 70 }, { 52, 28, 58 }, { 80, 26, 76 }, { 106, 30, 92 }, { 136, 34, 96 },
                              { 170, 24, 84 }, { 194, 26, 66 }, { 220, 20, 60 } };
            for (int b = 0; b < blocks.GetLength(0); b++)
            {
                int bx = blocks[b, 0], bw = blocks[b, 1], top0 = blocks[b, 2];
                p.Rect(bx, top0, bw, 100 - top0, far);
                p.Rect(bx, top0, bw, 1, Shade(far, 0.12f));                     // the roof edge catches the light
                for (int wy = top0 + 4; wy < 94; wy += 6)
                for (int wx = bx + 3; wx < bx + bw - 3; wx += 5)
                    if (p.Rand() < 0.25f) p.Rect(wx, wy, 2, 3, farWindow);       // someone is already awake
            }
            Glow(p, 150, 96, 40, Rgb(255, 190, 130), 0.35f);                     // morning haze over the street

            // ---- the shops at the sides, closer and darker; one café is open
            Color near = Rgb(58, 40, 66);
            p.Rect(0, 52, 46, 48, near);
            p.Rect(200, 46, 40, 54, near);
            p.Rect(4, 84, 38, 14, Rgb(255, 204, 128));                          // the café window
            p.Rect(4, 84, 38, 1, Rgb(120, 80, 70));
            for (int x = 8; x < 40; x += 9) p.Rect(x, 85, 1, 13, Rgb(170, 118, 84));
            p.Rect(2, 76, 42, 6, Rgb(176, 62, 74));                            // its red sign
            for (int x = 6; x < 40; x += 4) p.Rect(x, 78, 2, 2, Rgb(255, 214, 200));
            p.Rect(204, 82, 32, 16, Rgb(104, 104, 118));                        // a shutter, half up
            for (int y = 83; y < 98; y += 2) p.Rect(204, y, 32, 1, Rgb(84, 84, 98));
            p.Rect(204, 92, 32, 6, Rgb(255, 204, 128));
            p.Rect(202, 74, 36, 6, Rgb(70, 176, 104));                          // green sign
            foreach (int x in new[] { 60, 184 })                                 // street lamps, already off
            {
                p.Rect(x, 64, 2, 36, Rgb(52, 40, 60));
                p.Rect(x, 63, 6, 2, Rgb(52, 40, 60));
                p.Rect(x + 4, 64, 4, 2, Rgb(90, 80, 96));
            }

            // ---- sidewalk and road, still wet: the sky is mirrored in them
            for (int y = 100; y < 107; y++)
            for (int x = 0; x < W; x++)
                p.Set(x, y, Shade(Rgb(150, 116, 120), (p.Rand() - 0.5f) * 0.05f));
            for (int x = 0; x < W; x += 12) p.Rect(x, 100, 1, 7, Rgb(122, 92, 100));
            p.Rect(0, 107, W, 2, Rgb(104, 80, 92));                             // the curb
            for (int y = 109; y < H; y++)
            for (int x = 0; x < W; x++)
                p.Set(x, y, Shade(Color.Lerp(Rgb(96, 74, 96), Rgb(70, 58, 80), (y - 109f) / (H - 109f)), (p.Rand() - 0.5f) * 0.05f));
            Glow(p, 150, 122, 30, Rgb(255, 190, 130), 0.6f);                    // the sun in the wet road
            for (int x = 4; x < W; x += 16) p.Rect(x, 128, 9, 2, Rgb(226, 200, 150)); // middle line

            // ---- Kuzgun, repaired, on its stand (facing right)
            Color tire = Rgb(28, 28, 32), rim = Rgb(170, 170, 184), body = Rgb(46, 46, 60), shine = Rgb(150, 150, 176),
                  seat = Rgb(60, 44, 44), engine = Rgb(82, 82, 94), chrome = Rgb(196, 196, 208), warm = Rgb(255, 210, 160);
            p.Ellipse(121, 118, 36, 2.5f, Rgb(54, 44, 62));                     // its shadow
            foreach (float wx in new[] { 98f, 143f })
            {
                p.Circle(wx, 109, 9.5f, tire);
                p.Circle(wx, 109, 6f, rim);
                p.Circle(wx, 109, 4.6f, Rgb(70, 70, 82));
                for (int s = 0; s < 4; s++)                                      // spokes
                {
                    float a = s * Mathf.PI / 4f;
                    p.Line((int)(wx - Mathf.Cos(a) * 4.5f), (int)(109 - Mathf.Sin(a) * 4.5f), (int)(wx + Mathf.Cos(a) * 4.5f), (int)(109 + Mathf.Sin(a) * 4.5f), rim);
                }
                p.Circle(wx, 109, 1.6f, chrome);
                p.Set((int)wx + 4, 103, warm);                                   // sun on the tyre
            }
            p.Rect(84, 96, 20, 3, body);                                         // rear fender
            p.Rect(84, 94, 3, 3, Rgb(220, 40, 44));                              // tail light
            p.Rect(109, 99, 15, 10, engine);
            p.Rect(112, 101, 6, 4, shine);
            for (int t = 0; t < 2; t++) p.Line(110, 110 + t, 82, 107 + t, chrome); // exhaust
            p.Rect(80, 106, 3, 3, Rgb(120, 120, 132));
            for (int t = 0; t < 2; t++) p.Line(126 + t, 93, 113 + t, 109, body);   // frame
            p.Ellipse(121, 91.5f, 10.5f, 4.8f, body);                            // tank
            p.Rect(115, 88, 11, 1, shine);
            p.Rect(113, 92, 16, 1, Rgb(176, 40, 48));                            // a thin red stripe
            p.Rect(87, 91, 26, 4, seat);
            p.Rect(88, 91, 24, 1, Shade(seat, 0.25f));
            for (int t = 0; t < 2; t++) p.Line(132 + t, 82, 142 + t, 109, chrome);  // fork
            p.Rect(124, 81, 11, 2, body);                                        // handlebar
            p.Rect(122, 80, 4, 3, tire);
            p.Rect(136, 98, 14, 2, body);                                        // front fender
            p.Circle(141.5f, 87.5f, 3.8f, chrome);                               // headlight
            p.Circle(142f, 87.5f, 2.6f, Rgb(255, 238, 180));
            p.Line(118, 110, 114, 118, Rgb(60, 60, 70));                         // side stand
            p.Rect(115, 87, 11, 1, warm);                                        // morning light on the tank

            // ---- Alihan, standing next to them, his hand on the seat
            int ax = 70;
            p.Ellipse(ax, 118, 10, 1.5f, Rgb(54, 44, 62));
            Person(p, ax, 118, 38, Rgb(232, 192, 160), Rgb(52, 40, 44), Rgb(64, 96, 132), Rgb(46, 70, 100), Rgb(44, 44, 58), Rgb(28, 26, 32), longHair: false);
            for (int t = 0; t < 3; t++) p.Line(ax + 6, 88 + t, ax + 16, 92 + t, Rgb(46, 70, 100)); // arm to the seat
            p.Rect(ax + 15, 91, 3, 3, Rgb(232, 192, 160));
            p.Rect(ax - 6, 84, 12, 3, Rgb(240, 196, 72));                        // the yellow scarf
            p.Rect(ax + 1, 87, 3, 7, Rgb(240, 196, 72));
            p.Rect(ax + 6, 85, 1, 14, Rgb(110, 130, 160));                        // sunlight on his side

            // ---- Ece, on the back seat, legs hanging, "V" with the hand in the cast
            int ex = 98;
            Color jeans = Rgb(62, 82, 132), jacket = Rgb(176, 62, 74), jacketDark = Rgb(132, 44, 56), eceSkin = Rgb(236, 198, 168);
            p.Rect(ex - 6, 89, 13, 4, jeans);                                    // lap
            p.Rect(ex - 5, 93, 4, 14, jeans);                                    // legs
            p.Rect(ex + 1, 93, 4, 13, jeans);
            p.Rect(ex - 6, 106, 5, 2, Rgb(236, 236, 236));                       // white sneakers
            p.Rect(ex + 1, 105, 5, 2, Rgb(236, 236, 236));
            p.Rect(ex - 6, 76, 13, 14, jacket);                                  // jacket
            p.Rect(ex - 6, 76, 2, 14, jacketDark);
            p.Rect(ex, 77, 1, 12, jacketDark);                                   // zip
            p.Rect(ex + 6, 77, 1, 12, Rgb(220, 110, 110));                        // sunlight on her side
            p.Rect(ex - 9, 78, 3, 11, jacketDark);                               // left arm, hand on the seat
            p.Rect(ex - 9, 89, 3, 2, eceSkin);
            for (int t = 0; t < 3; t++) p.Line(ex + 6 + t, 79, ex + 11 + t, 68, jacket); // right arm, up
            p.Rect(ex + 10, 64, 5, 5, Rgb(244, 244, 238));                        // the cast on her wrist
            p.Rect(ex + 10, 66, 5, 1, Rgb(210, 210, 204));
            p.Line(ex + 11, 63, ex + 9, 58, eceSkin);                            // V
            p.Line(ex + 13, 63, ex + 15, 58, eceSkin);
            Head(p, ex, 69, eceSkin, Rgb(86, 48, 36), longHair: true);

            return p;
        }

        /// <summary>A standing person seen from the front, smiling (for the photo).</summary>
        static void Person(PixelPainter p, int cx, int feet, int height, Color skin, Color hair, Color top, Color topDark,
                           Color legs, Color shoes, bool longHair)
        {
            int hip = feet - height * 2 / 5;
            p.Rect(cx - 6, feet - 2, 5, 2, shoes);
            p.Rect(cx + 1, feet - 2, 5, 2, shoes);
            p.Rect(cx - 5, hip, 4, feet - 2 - hip, legs);
            p.Rect(cx + 1, hip, 4, feet - 2 - hip, legs);
            int shoulder = hip - 15;
            p.Rect(cx - 7, shoulder, 14, 16, top);
            p.Rect(cx - 7, hip - 1, 14, 2, topDark);
            p.Rect(cx - 4, hip - 6, 8, 3, topDark);                              // hoodie pocket
            p.Rect(cx - 10, shoulder + 1, 3, 13, topDark);                       // left arm
            p.Rect(cx - 10, shoulder + 14, 3, 3, skin);
            p.Rect(cx - 2, shoulder - 2, 4, 2, skin);                            // neck
            Head(p, cx, shoulder - 8, skin, hair, longHair);
        }

        /// <summary>A round head with hair, happy closed eyes and a smile; cy is the middle of the face.</summary>
        static void Head(PixelPainter p, int cx, int cy, Color skin, Color hair, bool longHair)
        {
            if (longHair)                                                        // hair falling behind the shoulders
            {
                p.Ellipse(cx, cy + 1, 8f, 8.5f, hair);
                p.Rect(cx - 8, cy + 1, 3, 10, hair);
                p.Rect(cx + 6, cy + 1, 3, 10, hair);
            }
            p.Ellipse(cx, cy, 6.2f, 6.6f, skin);
            p.Rect(cx - 7, cy - 8, 14, 4, hair);                                 // fringe
            p.Rect(cx - 7, cy - 5, 2, 4, hair);
            p.Rect(cx + 5, cy - 5, 2, 4, hair);
            Color line = Rgb(60, 36, 36);
            foreach (int side in new[] { -3, 3 })                                // ^ ^ eyes
            {
                p.Set(cx + side - 1, cy, line); p.Set(cx + side, cy - 1, line); p.Set(cx + side + 1, cy, line);
            }
            p.Set(cx - 2, cy + 3, line); p.Rect(cx - 1, cy + 4, 3, 1, line); p.Set(cx + 2, cy + 3, line); // smile
            p.Set(cx - 5, cy + 2, Rgb(236, 140, 140)); p.Set(cx + 5, cy + 2, Rgb(236, 140, 140));       // cheeks
        }

        /// <summary>Brightens the pixels around a point towards a colour, strongest in the middle.</summary>
        static void Glow(PixelPainter p, float cx, float cy, float radius, Color c, float strength)
        {
            for (int y = (int)(cy - radius); y <= cy + radius; y++)
            for (int x = (int)(cx - radius); x <= cx + radius; x++)
            {
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / radius;
                if (d >= 1f || !p.Inside(x, y)) continue;
                float k = (1f - d) * (1f - d) * strength;
                p.Set(x, y, Color.Lerp(p.Get(x, y), c, k));
            }
        }

        // ------------------------------------------------------------------ the metro station

        /// <summary>A tiny 3x5 pixel font, only the letters the station signs need (Turkish dots and cedillas too).</summary>
        static readonly Dictionary<char, string[]> Letters = new Dictionary<char, string[]>
        {
            ['A'] = new[] { ".#.", "#.#", "###", "#.#", "#.#" },
            ['B'] = new[] { "##.", "#.#", "##.", "#.#", "##." },
            ['C'] = new[] { ".##", "#..", "#..", "#..", ".##" },
            ['D'] = new[] { "##.", "#.#", "#.#", "#.#", "##." },
            ['E'] = new[] { "###", "#..", "##.", "#..", "###" },
            ['F'] = new[] { "###", "#..", "##.", "#..", "#.." },
            ['G'] = new[] { ".##", "#..", "#.#", "#.#", ".##" },
            ['H'] = new[] { "#.#", "#.#", "###", "#.#", "#.#" },
            ['I'] = new[] { "###", ".#.", ".#.", ".#.", "###" },
            ['İ'] = new[] { "###", ".#.", ".#.", ".#.", "###" },
            ['K'] = new[] { "#.#", "#.#", "##.", "#.#", "#.#" },
            ['L'] = new[] { "#..", "#..", "#..", "#..", "###" },
            ['M'] = new[] { "#.#", "###", "###", "#.#", "#.#" },
            ['N'] = new[] { "##.", "#.#", "#.#", "#.#", "#.#" },
            ['O'] = new[] { ".#.", "#.#", "#.#", "#.#", ".#." },
            ['Ö'] = new[] { ".#.", "#.#", "#.#", "#.#", ".#." },
            ['P'] = new[] { "##.", "#.#", "##.", "#..", "#.." },
            ['R'] = new[] { "##.", "#.#", "##.", "#.#", "#.#" },
            ['S'] = new[] { ".##", "#..", ".#.", "..#", "##." },
            ['Ş'] = new[] { ".##", "#..", ".#.", "..#", "##." },
            ['Ç'] = new[] { ".##", "#..", "#..", "#..", ".##" },
            ['T'] = new[] { "###", ".#.", ".#.", ".#.", ".#." },
            ['U'] = new[] { "#.#", "#.#", "#.#", "#.#", "###" },
            ['Ü'] = new[] { "#.#", "#.#", "#.#", "#.#", "###" },
            ['V'] = new[] { "#.#", "#.#", "#.#", "#.#", ".#." },
            ['X'] = new[] { "#.#", "#.#", ".#.", "#.#", "#.#" },
            ['Y'] = new[] { "#.#", "#.#", ".#.", ".#.", ".#." },
            ['Z'] = new[] { "###", "..#", ".#.", "#..", "###" },
            [' '] = new[] { "...", "...", "...", "...", "..." },
        };

        /// <summary>Writes capital letters at (x, y) = the top-left of the first letter; returns the width used.</summary>
        static int Write(PixelPainter p, string text, int x, int y, Color c)
        {
            int start = x;
            foreach (char ch in text)
            {
                string[] rows = Letters[ch];
                for (int ry = 0; ry < 5; ry++)
                for (int rx = 0; rx < 3; rx++)
                    if (rows[ry][rx] == '#') p.Set(x + rx, y + ry, c);
                if (ch == 'İ') p.Set(x + 1, y - 2, c);          // the dot of the Turkish İ
                if (ch == 'Ü' || ch == 'Ö') { p.Set(x, y - 2, c); p.Set(x + 2, y - 2, c); }   // the two dots
                if (ch == 'Ş' || ch == 'Ç') p.Set(x + 1, y + 6, c); // the cedilla
                x += 4;
            }
            return x - start - 1;
        }

        /// <summary>The track bed, two cells high: gravel, wooden sleepers and the steel rails (top or bottom half).</summary>
        static PixelPainter MetroTrack(bool top)
        {
            var p = new PixelPainter(16, 16, top ? 90 : 91);
            p.FillNoise(Rgb(44, 42, 44), 0.06f);                  // gravel, deep below the platform
            for (int x = 1; x < 16; x += 8)                       // sleepers across both halves
                p.Rect(x, top ? 5 : 0, 4, top ? 11 : 11, Rgb(70, 56, 46));
            int rail = top ? 10 : 4;
            p.Rect(0, rail, 16, 2, Rgb(120, 122, 132));
            p.Rect(0, rail, 16, 1, Rgb(188, 190, 200));           // the shine on top of the rail
            if (top) p.Rect(0, 0, 16, 3, Rgb(18, 16, 20));        // the shadow of the platform edge
            for (int i = 0; i < 6; i++) p.Set((int)(p.Rand() * 16), (int)(p.Rand() * 16), Rgb(70, 68, 66));
            return p;
        }

        /// <summary>The platform floor: big concrete slabs.</summary>
        static PixelPainter MetroPlatform(int edge)
        {
            var p = new PixelPainter(16, 16, 92 + edge);
            p.FillNoise(Rgb(118, 116, 112), 0.03f);
            p.Rect(0, 15, 16, 1, Rgb(96, 94, 92));
            p.Rect(15, 0, 1, 16, Rgb(96, 94, 92));
            // edge: 1 = the tracks are below this cell, 2 = above. The yellow tactile strip, with bumps.
            if (edge != 0)
            {
                int y0 = edge == 1 ? 10 : 2;
                p.Rect(0, y0, 16, 4, Rgb(214, 180, 52));
                for (int x = 1; x < 16; x += 3) { p.Set(x, y0 + 1, Rgb(240, 210, 90)); p.Set(x + 1, y0 + 2, Rgb(240, 210, 90)); }
                p.Rect(0, edge == 1 ? 14 : 0, 16, 2, Rgb(150, 150, 150));   // the stone edge itself
            }
            return p;
        }

        /// <summary>The metal walkway over the tracks.</summary>
        static PixelPainter MetroGrate()
        {
            var p = new PixelPainter(16, 16, 95);
            p.Fill(Rgb(84, 88, 96));
            for (int y = 1; y < 16; y += 3) p.Rect(0, y, 16, 1, Rgb(54, 56, 64));
            p.Rect(0, 0, 1, 16, Rgb(200, 170, 50)); p.Rect(15, 0, 1, 16, Rgb(200, 170, 50));   // painted edges
            return p;
        }

        /// <summary>The wall facing the platform: cream tiles, a red line stripe, a dark skirting.</summary>
        static PixelPainter MetroWallFace()
        {
            var p = new PixelPainter(16, 16, 96);
            p.Fill(Rgb(206, 200, 182));
            for (int i = 0; i < 16; i += 4) { p.Rect(i, 0, 1, 16, Rgb(160, 154, 140)); p.Rect(0, i, 16, 1, Rgb(160, 154, 140)); }
            p.Rect(0, 2, 16, 2, Rgb(176, 52, 56));                // the line's colour
            p.Rect(0, 13, 16, 3, Rgb(64, 64, 74));                // skirting
            for (int i = 0; i < 5; i++) p.Set((int)(p.Rand() * 16), 5 + (int)(p.Rand() * 7), Rgb(150, 140, 120)); // dirt
            return p;
        }

        /// <summary>A sign board, 'cells' wide: white letters on a colour, centred; optionally the round M of the metro.</summary>
        static PixelPainter SignBoard(int cells, Color board, string text, bool metroLogo)
        {
            var p = new PixelPainter(cells * 16, 16, 97);
            p.Rect(0, 3, cells * 16, 10, Rgb(40, 40, 48));
            p.Rect(1, 4, cells * 16 - 2, 8, board);
            int x = 4;
            if (metroLogo)
            {
                p.Circle(7.5f, 8f, 3.6f, Color.white);
                p.Circle(7.5f, 8f, 2.6f, Rgb(176, 52, 56));
                p.Rect(6, 7, 1, 3, Color.white);   // the M inside the circle p.Rect(9, 7, 1, 3, Color.white); p.Set(7, 8, Color.white); p.Set(8, 8, Color.white);
                x = 14;
            }
            int width = text.Length * 4 - 1;
            int free = cells * 16 - x - 3;
            Write(p, text, x + Mathf.Max(0, (free - width) / 2), 6, Color.white);
            return p;
        }

        /// <summary>A framed advertising poster (2 cells): a sunny beach, as far from this night as it gets.</summary>
        static PixelPainter MetroAd()
        {
            var p = new PixelPainter(32, 16, 98);
            p.Rect(0, 1, 32, 14, Rgb(48, 48, 56));
            for (int y = 2; y < 9; y++) p.Rect(2, y, 28, 1, Color.Lerp(Rgb(250, 170, 110), Rgb(120, 190, 230), (9 - y) / 7f));
            p.Circle(22, 6, 2.5f, Rgb(255, 236, 160));
            p.Rect(2, 9, 28, 2, Rgb(60, 140, 200));
            p.Rect(2, 11, 28, 2, Rgb(236, 210, 150));
            p.Rect(4, 3, 8, 1, Color.white); p.Rect(4, 5, 5, 1, Color.white);   // the slogan
            return p;
        }

        /// <summary>The line map (2 cells): one red line, the stations as dots, "you are here" blinking yellow.</summary>
        static PixelPainter MetroMap()
        {
            var p = new PixelPainter(32, 16, 99);
            p.Rect(0, 1, 32, 14, Rgb(48, 48, 56));
            p.Rect(1, 2, 30, 12, Rgb(236, 234, 226));
            p.Line(3, 11, 12, 6, Rgb(190, 50, 54)); p.Rect(12, 6, 10, 1, Rgb(190, 50, 54)); p.Line(22, 6, 28, 10, Rgb(190, 50, 54));
            foreach (int x in new[] { 4, 9, 14, 18, 23, 27 }) p.Set(x, x < 12 ? 11 - (x - 3) * 5 / 9 : x <= 22 ? 6 : 6 + (x - 22) * 4 / 6, Rgb(30, 30, 36));
            p.Rect(17, 5, 3, 3, Rgb(250, 210, 40));
            p.Line(3, 12, 28, 12, Rgb(80, 130, 200));             // a second, blue line
            return p;
        }

        /// <summary>The station clock: it says 04:20.</summary>
        static PixelPainter MetroClock()
        {
            var p = new PixelPainter(16, 16, 100);
            p.Circle(7.5f, 7.5f, 6.5f, Rgb(40, 40, 48));
            p.Circle(7.5f, 7.5f, 5.5f, Rgb(240, 238, 228));
            p.Line(7, 7, 10, 9, Rgb(30, 30, 36));                 // hour hand: just past four
            p.Line(7, 7, 10, 11, Rgb(30, 30, 36));                // minute hand: twenty past
            return p;
        }

        /// <summary>The green exit sign (2 cells): a running figure, the word, an arrow.</summary>
        static PixelPainter ExitSign()
        {
            PixelPainter p = SignBoard(2, Rgb(40, 150, 80), "ÇIKIŞ", false);
            return p;
        }

        /// <summary>Two glowing green chevrons, painted on the floor like an emergency-exit route (pointing right).</summary>
        static PixelPainter GuideArrow()
        {
            var p = new PixelPainter(16, 16, 103);
            Color bright = Rgb(120, 255, 170), dim = Rgb(60, 170, 100);
            foreach (int x in new[] { 3, 8 })
                for (int i = 0; i < 5; i++)
                {
                    Color c = x == 3 ? dim : bright;
                    p.Rect(x + i, 3 + i, 2, 1, c);    // upper arm, down to the tip...
                    p.Rect(x + i, 11 - i, 2, 1, c);   // ...and the lower arm up to it
                }
            return p;
        }

        /// <summary>A ticket turnstile seen from above: a metal box, a green light, the arm.</summary>
        static PixelPainter Turnstile()
        {
            var p = new PixelPainter(16, 16, 101);
            p.Ellipse(8, 14, 6, 1.5f, Rgb(0, 0, 0, 80));
            p.Rect(4, 2, 8, 12, Rgb(120, 124, 136));
            p.Rect(4, 2, 8, 3, Rgb(170, 174, 186));
            p.Rect(6, 3, 4, 1, Rgb(40, 40, 50));                  // card reader
            p.Set(10, 3, Rgb(90, 230, 120));                      // green: open... for someone
            p.Rect(12, 7, 4, 1, Rgb(200, 200, 210));              // the arm
            p.Outline(Outline);
            return p;
        }

        /// <summary>The last train, parked and dark (12 x 2 cells), seen from above and a little from the side.</summary>
        static PixelPainter MetroTrain()
        {
            var p = new PixelPainter(192, 32, 102);
            p.Rect(4, 0, 188, 8, Rgb(140, 144, 156));             // roof
            for (int x = 20; x < 186; x += 40) p.Rect(x, 2, 14, 4, Rgb(110, 114, 126));   // air-conditioning units
            p.Rect(4, 8, 188, 2, Rgb(96, 100, 112));
            p.Rect(4, 10, 188, 20, Rgb(172, 176, 188));           // the side
            p.Rect(4, 24, 188, 3, Rgb(176, 52, 56));               // the line's colour
            for (int x = 18; x < 186; x += 24)
            {
                if ((x - 18) % 72 == 48) { p.Rect(x, 11, 14, 18, Rgb(128, 132, 146)); p.Rect(x + 6, 11, 1, 18, Rgb(90, 94, 106)); p.Rect(x + 2, 13, 10, 6, Rgb(26, 30, 44)); continue; }  // a door
                p.Rect(x, 12, 18, 9, Rgb(26, 30, 44));             // dark windows: nobody in it
                p.Line(x + 2, 19, x + 7, 13, Rgb(64, 72, 96));
            }
            p.Rect(0, 4, 8, 26, Rgb(156, 160, 172));               // the front, facing the station
            p.Rect(1, 10, 6, 9, Rgb(26, 30, 44));
            p.Rect(1, 22, 3, 2, Rgb(90, 90, 90));                  // headlights, off
            p.Rect(4, 29, 188, 3, Rgb(56, 56, 64));                // under the train
            p.Outline(Outline);
            return p;
        }

        // ------------------------------------------------------------------ Ece's house

        /// <summary>
        /// Ece's house at the end of the last level (7 x 5 cells), seen from the street: a tiled roof, her room
        /// upstairs with the light on ("Işığı açık bıraktım"), the front door with the number 7, a porch lamp,
        /// flowers. open = the door is open: warm light inside, and Ece standing in it, her wrist in a cast.
        /// </summary>
        static PixelPainter EceHouse(bool open, bool roomLit = true)
        {
            var p = new PixelPainter(112, 80, 110);
            Color roof = Rgb(140, 64, 56), roofDark = Rgb(108, 46, 42), wall = Rgb(200, 184, 160), wallDark = Rgb(170, 154, 132),
                  frame = Rgb(236, 232, 222), wood = Rgb(110, 70, 48), woodDark = Rgb(84, 52, 36), warm = Rgb(255, 214, 140);
            // roof
            p.Rect(0, 4, 112, 16, roof);
            for (int y = 7; y < 20; y += 4) p.Rect(0, y, 112, 1, roofDark);
            for (int y = 4; y < 20; y += 4) for (int x = (y / 4) % 2 * 4; x < 112; x += 8) p.Rect(x, y, 1, 3, roofDark);
            p.Rect(0, 3, 112, 2, Rgb(90, 40, 36));
            p.Rect(82, 0, 10, 10, Rgb(120, 90, 80)); p.Rect(81, 0, 12, 2, Rgb(80, 60, 54));  // chimney
            // walls
            p.Rect(2, 20, 108, 60, wall);
            p.Rect(2, 20, 108, 2, Rgb(120, 100, 88));             // shadow under the roof
            p.Rect(2, 47, 108, 2, wallDark);                      // between the floors
            for (int i = 0; i < 40; i++) p.Set(2 + (int)(p.Rand() * 108), 22 + (int)(p.Rand() * 56), wallDark);
            // upstairs: Ece's room (lit; dark once she has come down to open the door) and a dark window
            p.Rect(16, 25, 22, 19, frame); p.Rect(18, 27, 18, 15, open || !roomLit ? Rgb(52, 50, 72) : warm);
            p.Rect(18, 27, 5, 15, Rgb(220, 120, 130)); p.Rect(31, 27, 5, 15, Rgb(220, 120, 130));   // pink curtains
            p.Rect(26, 27, 1, 15, frame); p.Rect(18, 34, 18, 1, frame);
            p.Rect(14, 44, 26, 2, frame);
            p.Rect(74, 25, 22, 19, frame); p.Rect(76, 27, 18, 15, Rgb(40, 46, 66)); p.Line(78, 39, 86, 29, Rgb(80, 88, 112));
            p.Rect(84, 27, 1, 15, frame); p.Rect(76, 34, 18, 1, frame); p.Rect(72, 44, 26, 2, frame);
            // downstairs: a window with a flower box
            p.Rect(10, 53, 24, 16, frame); p.Rect(12, 55, 20, 12, Rgb(56, 52, 70));
            p.Rect(12, 55, 20, 3, Rgb(150, 110, 120));
            p.Rect(9, 69, 26, 4, woodDark);
            for (int x = 11; x < 34; x += 3) { p.Set(x, 68, Rgb(220, 60, 70)); p.Set(x + 1, 67, Rgb(60, 150, 70)); }
            // the door, in the middle cell (x 48..63)
            p.Rect(46, 50, 20, 30, frame);
            if (!open)
            {
                p.Rect(48, 52, 16, 28, wood);
                p.Rect(50, 55, 5, 9, woodDark); p.Rect(57, 55, 5, 9, woodDark);
                p.Rect(50, 67, 5, 10, woodDark); p.Rect(57, 67, 5, 10, woodDark);
                p.Rect(60, 65, 2, 2, Rgb(220, 190, 90));          // the brass handle
            }
            else
            {
                p.Rect(48, 52, 16, 28, warm);                     // light from inside
                p.Rect(48, 52, 3, 28, woodDark);                  // the door, swung in
                // Ece in the doorway: red jacket, the cast on her wrist
                p.Rect(53, 70, 3, 9, Rgb(62, 82, 132)); p.Rect(57, 70, 3, 9, Rgb(62, 82, 132));
                p.Rect(52, 60, 9, 11, Rgb(176, 62, 74));
                p.Rect(61, 61, 2, 6, Rgb(176, 62, 74)); p.Rect(61, 66, 3, 3, Rgb(244, 244, 238));
                p.Circle(56.5f, 56f, 3.4f, Rgb(236, 198, 168));
                p.Rect(52, 52, 9, 3, Rgb(86, 48, 36)); p.Rect(52, 54, 2, 8, Rgb(86, 48, 36)); p.Rect(59, 54, 2, 8, Rgb(86, 48, 36));
                p.Set(55, 57, Rgb(60, 36, 36)); p.Set(58, 57, Rgb(60, 36, 36)); p.Rect(55, 59, 4, 1, Rgb(150, 70, 70));
            }
            p.Rect(52, 45, 8, 4, Rgb(40, 70, 120)); p.Rect(55, 46, 2, 2, Color.white);   // the house number plate
            // porch lamp: off while the door is shut, on when it opens
            p.Rect(70, 55, 4, 6, Rgb(60, 60, 66)); p.Rect(71, 56, 2, 4, open ? Rgb(255, 230, 160) : Rgb(120, 116, 100));
            // a flower pot and the step
            p.Rect(38, 72, 6, 7, Rgb(170, 90, 60)); p.Circle(41, 70, 3.5f, Rgb(70, 140, 70)); p.Set(40, 68, Rgb(240, 200, 70));
            p.Rect(44, 78, 24, 2, Rgb(150, 146, 140));
            return p;
        }

        // ------------------------------------------------------------------ decoration: Alihan's home

        /// <summary>A poster of Kuzgun over his bed: the bike in black against an orange sunset, its name below.</summary>
        static PixelPainter PosterKuzgun()
        {
            var p = new PixelPainter(32, 16, 120);
            p.Rect(1, 0, 30, 16, Rgb(30, 28, 34));
            for (int y = 1; y < 15; y++) p.Rect(2, y, 28, 1, Color.Lerp(Rgb(240, 150, 60), Rgb(130, 40, 50), y / 14f));
            Color ink = Rgb(18, 16, 20);
            p.Circle(9.5f, 6.5f, 2.6f, ink); p.Circle(22.5f, 6.5f, 2.6f, ink);       // wheels
            p.Circle(9.5f, 6.5f, 1f, Rgb(200, 100, 60)); p.Circle(22.5f, 6.5f, 1f, Rgb(200, 100, 60));
            p.Rect(10, 4, 12, 2, ink); p.Rect(13, 3, 5, 1, ink); p.Rect(17, 2, 4, 1, ink);   // frame, tank, seat
            p.Line(21, 4, 23, 1, ink);                                                    // fork and handlebar
            Write(p, "KUZGUN", 5, 9, Rgb(255, 220, 90));
            p.Set(4, 1, Rgb(200, 200, 210)); p.Set(27, 1, Rgb(200, 200, 210));          // pins
            return p;
        }

        /// <summary>A window at night: curtains, the rain on the glass, a few lit windows far away.</summary>
        static PixelPainter WindowNight()
        {
            var p = new PixelPainter(32, 16, 121);
            Color frame = Rgb(220, 214, 200);
            p.Rect(3, 0, 26, 14, frame);
            p.Rect(5, 1, 22, 11, Rgb(22, 28, 52));
            for (int i = 0; i < 6; i++) p.Set(6 + (int)(p.Rand() * 20), 7 + (int)(p.Rand() * 4), Rgb(240, 200, 110));   // other homes
            for (int i = 0; i < 9; i++) { int x = 6 + (int)(p.Rand() * 20), y = 1 + (int)(p.Rand() * 7); p.Line(x, y, x - 1, y + 2, Rgb(80, 96, 140)); }
            p.Rect(15, 1, 2, 11, frame); p.Rect(5, 6, 22, 1, frame);
            p.Rect(2, 13, 28, 2, Rgb(180, 170, 156));                                     // sill
            Color curtain = Rgb(120, 42, 54), fold = Shade(curtain, -0.25f);
            p.Rect(0, 0, 6, 15, curtain); p.Rect(26, 0, 6, 15, curtain);
            for (int y = 0; y < 15; y++) { p.Set(2, y, fold); p.Set(4, y, fold); p.Set(28, y, fold); p.Set(30, y, fold); }
            p.Rect(0, 0, 32, 1, Rgb(90, 70, 60));                                         // curtain rod
            return p;
        }

        /// <summary>A small framed photo: his mother in her nurse's uniform and Alihan.</summary>
        static PixelPainter FrameFamily()
        {
            var p = new PixelPainter(16, 16, 122);
            p.Line(8, 0, 4, 3, Rgb(60, 60, 60)); p.Line(8, 0, 12, 3, Rgb(60, 60, 60));
            p.Rect(3, 3, 10, 10, Rgb(120, 80, 50));
            p.Rect(4, 4, 8, 8, Rgb(200, 214, 220));
            Color skin = Rgb(232, 192, 160);
            p.Rect(5, 8, 3, 4, Rgb(90, 170, 170)); p.Circle(6.5f, 6.5f, 1.4f, skin); p.Rect(5, 4, 3, 2, Rgb(80, 50, 40));     // mother
            p.Rect(9, 8, 2, 4, Rgb(64, 96, 132)); p.Circle(9.8f, 6.8f, 1.2f, skin); p.Rect(9, 5, 2, 1, Rgb(52, 40, 44));       // Alihan
            p.Rect(9, 8, 2, 1, Rgb(240, 196, 72));
            return p;
        }

        /// <summary>A landscape painting in a gold frame: the sea, a mountain, the sun.</summary>
        static PixelPainter FrameLandscape()
        {
            var p = new PixelPainter(32, 16, 123);
            p.Rect(2, 1, 28, 13, Rgb(190, 150, 60));
            p.Rect(4, 3, 24, 5, Rgb(130, 180, 220));
            p.Rect(4, 8, 24, 4, Rgb(40, 100, 160));
            for (int i = 0; i < 6; i++) p.Rect(8 + i, 7 - i, 12 - 2 * i, 1, Rgb(90, 110, 90));   // mountain
            p.Circle(23, 5, 1.6f, Rgb(255, 230, 140));
            p.Rect(6, 10, 3, 1, Rgb(200, 230, 250)); p.Rect(17, 9, 4, 1, Rgb(200, 230, 250));
            return p;
        }

        /// <summary>Coat hooks by the door: a jacket, a scarf, and Kuzgun's black helmet that he no longer wears.</summary>
        static PixelPainter CoatHooks()
        {
            var p = new PixelPainter(32, 16, 124);
            p.Rect(1, 2, 30, 2, Rgb(120, 84, 56));
            foreach (int x in new[] { 6, 16, 25 }) p.Rect(x, 4, 1, 2, Rgb(170, 170, 176));
            p.Rect(3, 5, 7, 10, Rgb(110, 76, 50)); p.Rect(5, 5, 3, 2, Rgb(80, 54, 36)); p.Rect(6, 7, 1, 8, Rgb(80, 54, 36));  // jacket
            p.Rect(14, 5, 4, 9, Rgb(150, 160, 170)); p.Rect(15, 13, 1, 2, Rgb(150, 160, 170));  // a grey scarf
            p.Circle(25, 9, 4.6f, Rgb(24, 24, 30));                                           // the helmet
            p.Rect(21, 8, 8, 3, Rgb(70, 90, 120));
            p.Rect(22, 8, 2, 1, Rgb(200, 220, 240));
            p.Rect(23, 13, 5, 1, Rgb(240, 196, 72));                                          // a yellow stripe: his
            p.Outline(Outline);
            return p;
        }

        /// <summary>His desk: the monitor still on, keyboard, a cold mug of tea.</summary>
        static PixelPainter DeskPc()
        {
            var p = new PixelPainter(32, 16, 125);
            p.Rect(0, 7, 32, 3, Rgb(170, 126, 84));
            p.Rect(0, 10, 32, 6, Rgb(130, 92, 60));
            p.Rect(20, 11, 10, 3, Rgb(110, 76, 50)); p.Rect(24, 12, 2, 1, Rgb(220, 190, 110));   // drawer
            p.Rect(8, 0, 15, 8, Rgb(20, 20, 26));
            p.Rect(9, 1, 13, 5, Rgb(70, 130, 210)); p.Rect(10, 2, 6, 1, Rgb(150, 200, 250)); p.Rect(10, 4, 9, 1, Rgb(110, 170, 230));
            p.Rect(14, 7, 3, 1, Rgb(40, 40, 46));
            p.Rect(9, 8, 13, 1, Rgb(200, 200, 206));
            p.Rect(26, 5, 3, 3, Rgb(236, 236, 240)); p.Set(29, 6, Rgb(236, 236, 240)); p.Rect(26, 5, 3, 1, Rgb(150, 90, 60));
            p.Outline(Outline);
            return p;
        }

        static PixelPainter Wardrobe()
        {
            var p = new PixelPainter(32, 16, 126);
            p.Rect(0, 0, 32, 16, Rgb(130, 90, 60));
            p.Rect(0, 0, 32, 2, Rgb(150, 108, 74));
            p.Rect(2, 3, 12, 12, Rgb(116, 80, 54)); p.Rect(18, 3, 12, 12, Rgb(116, 80, 54));
            p.Rect(15, 2, 2, 14, Rgb(90, 60, 40));
            p.Set(13, 9, Rgb(230, 200, 110)); p.Set(18, 9, Rgb(230, 200, 110));
            p.Outline(Outline);
            return p;
        }

        static PixelPainter ClothesPile()
        {
            var p = new PixelPainter(16, 16, 127);
            p.Ellipse(7, 9, 5.5f, 3.2f, Rgb(64, 96, 132));
            p.Rect(8, 10, 6, 3, Rgb(60, 80, 130)); p.Rect(8, 12, 6, 1, Rgb(44, 60, 100));
            p.Rect(3, 6, 3, 2, Rgb(230, 230, 230));
            p.Outline(Rgb(0, 0, 0, 120));
            return p;
        }

        /// <summary>A rug, w x h cells: a coloured field, a darker border, a pattern, fringes on the short ends.</summary>
        static PixelPainter Rug(int w, int h, Color field, Color border, int seed)
        {
            var p = new PixelPainter(w * 16, h * 16, seed);
            int W = w * 16, H = h * 16;
            Color fringe = Shade(field, 0.3f);
            p.Rect(2, 1, W - 4, H - 2, border);
            p.Rect(4, 3, W - 8, H - 6, field);
            for (int x = 6; x < W - 6; x += 6)
            for (int y = 5; y < H - 5; y += 6)
            { p.Set(x, y, border); p.Set(x + 1, y + 1, border); p.Set(x - 1, y + 1, border); p.Set(x, y + 2, border); }
            for (int y = 2; y < H - 2; y += 2) { p.Set(0, y, fringe); p.Set(1, y, fringe); p.Set(W - 1, y, fringe); p.Set(W - 2, y, fringe); }
            return p;
        }

        static PixelPainter TvStand()
        {
            var p = new PixelPainter(32, 16, 128);
            p.Rect(0, 10, 32, 6, Rgb(80, 60, 48));
            p.Rect(2, 12, 12, 3, Rgb(64, 48, 38)); p.Rect(18, 12, 12, 3, Rgb(64, 48, 38));
            p.Rect(3, 0, 26, 10, Rgb(18, 18, 22));
            p.Rect(4, 1, 24, 8, Rgb(30, 34, 46));
            p.Line(6, 7, 11, 2, Rgb(56, 62, 80));
            p.Set(27, 9, Rgb(220, 40, 40));                                                   // standby light
            p.Outline(Outline);
            return p;
        }

        /// <summary>
        /// The sofa seen from behind (it faces the TV, away from the camera): the seat cushions at the top,
        /// the tall back panel in front of them, the armrests at the sides, a cushion and a blanket peeking over.
        /// </summary>
        static PixelPainter Sofa()
        {
            var p = new PixelPainter(64, 16, 129);
            Color fabric = Rgb(110, 70, 90);
            p.Rect(4, 0, 56, 7, Shade(fabric, 0.12f));                                        // seat cushions
            p.Rect(22, 0, 1, 7, Shade(fabric, -0.2f)); p.Rect(41, 0, 1, 7, Shade(fabric, -0.2f));
            p.Rect(10, 3, 8, 4, Rgb(230, 190, 80));                                           // a cushion
            p.Rect(46, 4, 9, 3, Rgb(150, 160, 190));                                          // a folded blanket
            p.Rect(2, 6, 60, 10, Shade(fabric, -0.15f));                                      // the back panel
            p.Rect(2, 6, 60, 1, Shade(fabric, 0.05f));
            for (int x = 8; x < 60; x += 12) p.Rect(x, 9, 1, 6, Shade(fabric, -0.3f));        // seams
            p.Rect(0, 1, 5, 15, Shade(fabric, -0.25f)); p.Rect(59, 1, 5, 15, Shade(fabric, -0.25f));   // armrests
            p.Outline(Outline);
            return p;
        }

        static readonly Color[] BookColors =
            { Rgb(170, 60, 60), Rgb(60, 100, 160), Rgb(70, 140, 90), Rgb(220, 180, 80), Rgb(200, 200, 190), Rgb(120, 70, 130) };

        static PixelPainter Bookshelf()
        {
            var p = new PixelPainter(32, 16, 130);
            p.Rect(0, 0, 32, 16, Rgb(110, 74, 48));
            foreach (int row in new[] { 1, 8 })
            {
                p.Rect(1, row, 30, 6, Rgb(56, 38, 28));
                for (int x = 2; x < 30;)
                {
                    int w = Mathf.Min(1 + (int)(p.Rand() * 3), 30 - x), hgt = 3 + (int)(p.Rand() * 3);
                    p.Rect(x, row + 6 - hgt, w, hgt, BookColors[(int)(p.Rand() * BookColors.Length)]);
                    x += w + (p.Rand() < 0.2f ? 2 : 0);
                }
            }
            p.Outline(Outline);
            return p;
        }

        static PixelPainter Plant()
        {
            var p = new PixelPainter(16, 16, 131);
            p.Rect(5, 10, 6, 5, Rgb(170, 90, 60)); p.Rect(4, 10, 8, 1, Rgb(190, 110, 74));
            p.Circle(8, 6, 4.2f, Rgb(60, 130, 70));
            p.Circle(5, 5, 2.4f, Rgb(80, 160, 90)); p.Circle(11, 5, 2.4f, Rgb(80, 160, 90)); p.Circle(8, 2.5f, 2f, Rgb(90, 170, 100));
            p.Outline(Outline);
            return p;
        }

        /// <summary>The kitchen counter, 5 cells: a sink, a cupboard, the stove with the oven, a cutting board, the kettle.</summary>
        static PixelPainter KitchenCounter()
        {
            var p = new PixelPainter(80, 16, 132);
            p.Rect(0, 0, 80, 5, Rgb(186, 186, 192));
            p.Rect(0, 5, 80, 11, Rgb(222, 214, 196));
            for (int x = 15; x < 80; x += 16) p.Rect(x, 5, 1, 11, Rgb(170, 160, 140));
            foreach (int x in new[] { 6, 22, 54, 70 }) p.Rect(x, 8, 4, 1, Rgb(140, 140, 150));
            p.Rect(3, 1, 10, 3, Rgb(120, 132, 144)); p.Rect(7, 0, 2, 1, Rgb(200, 200, 210));       // sink and tap
            p.Rect(32, 0, 16, 5, Rgb(40, 40, 46));
            p.Circle(36, 2.5f, 1.6f, Rgb(90, 90, 96)); p.Circle(43, 2.5f, 1.6f, Rgb(90, 90, 96));
            p.Rect(33, 6, 14, 9, Rgb(50, 50, 56)); p.Rect(35, 8, 10, 5, Rgb(30, 30, 36)); p.Rect(35, 7, 10, 1, Rgb(170, 170, 176));
            p.Rect(51, 1, 9, 3, Rgb(196, 150, 100)); p.Circle(57, 2.5f, 1.2f, Rgb(220, 60, 50));   // cutting board, a tomato
            p.Circle(71, 2.5f, 2.2f, Rgb(200, 60, 60)); p.Set(73, 1, Rgb(60, 60, 60));             // kettle
            p.Outline(Outline);
            return p;
        }

        static PixelPainter Fridge()
        {
            var p = new PixelPainter(16, 16, 133);
            p.Rect(1, 0, 14, 16, Rgb(230, 232, 236));
            p.Rect(1, 5, 14, 1, Rgb(170, 174, 180));
            p.Rect(12, 2, 1, 2, Rgb(150, 154, 160)); p.Rect(12, 7, 1, 4, Rgb(150, 154, 160));
            p.Rect(3, 8, 4, 3, Rgb(120, 180, 220)); p.Set(4, 9, Rgb(240, 200, 80));             // a photo under a magnet
            p.Rect(8, 11, 3, 2, Rgb(250, 240, 150));                                             // a note from his mother
            p.Outline(Outline);
            return p;
        }

        /// <summary>The kitchen table from above: two chairs, two plates (one never used), his mother's note.</summary>
        static PixelPainter DiningTable()
        {
            var p = new PixelPainter(32, 32, 134);
            Color chair = Rgb(110, 76, 50);
            p.Rect(10, 0, 12, 5, chair); p.Rect(10, 27, 12, 5, chair);
            p.Rect(2, 5, 28, 22, Rgb(176, 126, 84));
            p.Rect(2, 25, 28, 2, Rgb(140, 98, 64));
            p.Circle(11, 14, 3.4f, Rgb(240, 240, 236)); p.Circle(11, 14, 1.8f, Rgb(220, 200, 150));
            p.Circle(22, 17, 3.4f, Rgb(240, 240, 236));
            p.Rect(17, 8, 6, 4, Rgb(250, 248, 220)); p.Rect(18, 9, 4, 1, Rgb(120, 120, 140)); p.Rect(18, 11, 3, 1, Rgb(120, 120, 140));
            p.Outline(Outline);
            return p;
        }

        static PixelPainter KitchenCabinet()
        {
            var p = new PixelPainter(32, 16, 135);
            p.Rect(0, 1, 32, 12, Rgb(222, 214, 196));
            p.Rect(15, 1, 2, 12, Rgb(170, 160, 140));
            p.Rect(12, 9, 1, 3, Rgb(140, 140, 150)); p.Rect(19, 9, 1, 3, Rgb(140, 140, 150));
            p.Rect(0, 13, 32, 2, Rgb(0, 0, 0, 70));
            p.Outline(Outline);
            return p;
        }

        static PixelPainter ShoeRack()
        {
            var p = new PixelPainter(32, 16, 136);
            p.Rect(0, 5, 32, 11, Rgb(120, 84, 56));
            p.Rect(1, 6, 30, 4, Rgb(70, 50, 36)); p.Rect(1, 11, 30, 4, Rgb(70, 50, 36));
            p.Rect(3, 7, 3, 3, Rgb(230, 230, 236)); p.Rect(7, 7, 3, 3, Rgb(230, 230, 236)); p.Rect(3, 9, 7, 1, Rgb(200, 60, 60));  // his sneakers
            p.Rect(14, 7, 3, 3, Rgb(40, 40, 46)); p.Rect(18, 7, 3, 3, Rgb(40, 40, 46));                                           // boots
            p.Rect(4, 12, 3, 3, Rgb(160, 200, 200)); p.Rect(8, 12, 3, 3, Rgb(160, 200, 200));                                      // mother's work shoes
            p.Rect(23, 12, 6, 2, Rgb(90, 140, 210));                                                                               // slippers
            p.Outline(Outline);
            return p;
        }

        /// <summary>Stairs going down to the car park: each step darker than the one above.</summary>
        static PixelPainter StairsDown()
        {
            var p = new PixelPainter(32, 32, 137);
            for (int i = 0; i < 8; i++)
            {
                Color step = Color.Lerp(Rgb(150, 124, 96), Rgb(26, 22, 20), i / 7f);
                p.Rect(0, i * 4, 32, 4, step);
                p.Rect(0, i * 4, 32, 1, Shade(step, 0.25f));
            }
            p.Rect(0, 0, 2, 32, Rgb(60, 60, 66)); p.Rect(30, 0, 2, 32, Rgb(60, 60, 66));       // railings
            return p;
        }

        // ------------------------------------------------------------------ decoration: the school

        static PixelPainter Blackboard()
        {
            var p = new PixelPainter(64, 16, 140);
            p.Rect(0, 0, 64, 14, Rgb(120, 84, 52));
            p.Rect(2, 1, 60, 11, Rgb(36, 72, 54));
            for (int i = 0; i < 20; i++) p.Set(3 + (int)(p.Rand() * 58), 2 + (int)(p.Rand() * 9), Rgb(56, 92, 74));   // old chalk dust
            Write(p, "YARIN SINAV", 10, 3, Rgb(226, 228, 214));
            p.Line(12, 9, 52, 10, Rgb(180, 190, 176));
            p.Rect(2, 12, 60, 2, Rgb(150, 110, 70));
            p.Rect(10, 12, 3, 1, Color.white); p.Rect(46, 12, 2, 1, Rgb(250, 220, 120));
            return p;
        }

        static PixelPainter FlagTr()
        {
            var p = new PixelPainter(16, 16, 141);
            p.Rect(1, 2, 14, 10, Rgb(214, 28, 40));
            p.Circle(6, 7, 3.2f, Color.white);
            p.Circle(7.1f, 7, 2.6f, Rgb(214, 28, 40));
            p.Set(10, 7, Color.white); p.Set(9, 7, Color.white); p.Set(11, 7, Color.white); p.Set(10, 6, Color.white); p.Set(10, 8, Color.white);
            p.Rect(0, 1, 1, 14, Rgb(200, 180, 120));                                           // the pole
            return p;
        }

        static PixelPainter BulletinBoard()
        {
            var p = new PixelPainter(32, 16, 142);
            p.Rect(0, 0, 32, 15, Rgb(120, 84, 52));
            p.Rect(1, 1, 30, 13, Rgb(184, 140, 90));
            p.Rect(3, 3, 7, 8, Rgb(244, 244, 236)); p.Rect(4, 5, 5, 1, Rgb(140, 140, 150)); p.Rect(4, 7, 4, 1, Rgb(140, 140, 150));
            p.Rect(12, 2, 6, 6, Rgb(250, 230, 120));
            p.Rect(20, 4, 8, 7, Rgb(170, 210, 240)); p.Rect(21, 6, 6, 1, Rgb(90, 110, 150));
            p.Rect(13, 9, 5, 4, Rgb(240, 170, 190));
            foreach (var (x, y) in new[] { (6, 3), (15, 2), (24, 4), (15, 9) }) p.Set(x, y, Rgb(220, 40, 40));
            return p;
        }

        static PixelPainter TeacherDesk()
        {
            var p = new PixelPainter(32, 16, 143);
            p.Rect(0, 5, 32, 11, Rgb(140, 100, 66));
            p.Rect(0, 5, 32, 3, Rgb(176, 130, 88));
            p.Rect(3, 2, 8, 2, Rgb(170, 60, 60)); p.Rect(3, 4, 8, 2, Rgb(60, 100, 160));        // a stack of books
            p.Rect(14, 3, 8, 4, Rgb(244, 244, 236)); p.Rect(15, 4, 5, 1, Rgb(200, 60, 60));     // graded papers
            p.Circle(26, 4, 1.8f, Rgb(210, 40, 40)); p.Set(26, 2, Rgb(70, 140, 60));            // an apple
            p.Rect(4, 10, 24, 1, Rgb(110, 76, 50));
            p.Outline(Outline);
            return p;
        }

        static PixelPainter Lockers()
        {
            var p = new PixelPainter(16, 16, 144);
            p.Rect(0, 0, 16, 16, Rgb(72, 104, 144));
            p.Rect(7, 0, 2, 16, Rgb(46, 66, 96));
            foreach (int x in new[] { 2, 10 })
            {
                for (int y = 2; y < 6; y += 2) p.Rect(x, y, 4, 1, Rgb(46, 66, 96));
                p.Rect(x + 3, 8, 1, 3, Rgb(200, 200, 210));
            }
            p.Rect(0, 15, 16, 1, Rgb(40, 50, 70));
            return p;
        }

        static PixelPainter BasketballHoop()
        {
            var p = new PixelPainter(32, 16, 145);
            Color edge = Rgb(60, 60, 70), red = Rgb(220, 60, 40);
            p.Rect(4, 0, 24, 10, Color.white);
            p.Rect(4, 0, 24, 1, edge); p.Rect(4, 9, 24, 1, edge); p.Rect(4, 0, 1, 10, edge); p.Rect(27, 0, 1, 10, edge);
            p.Rect(12, 3, 8, 1, red); p.Rect(12, 7, 8, 1, red); p.Rect(12, 3, 1, 5, red); p.Rect(19, 3, 1, 5, red);
            p.Rect(11, 10, 10, 1, Rgb(240, 120, 30));
            for (int x = 12; x < 21; x += 2) p.Line(x, 11, x + (x < 16 ? 1 : -1), 15, Rgb(220, 220, 220));
            return p;
        }

        /// <summary>The lines of the gym floor (transparent between them), 22 x 8 cells.</summary>
        static PixelPainter GymCourt()
        {
            int W = 22 * 16, H = 8 * 16;
            var p = new PixelPainter(W, H, 146);
            Color line = Rgb(236, 236, 230, 150), key = Rgb(200, 90, 50, 70);
            p.Rect(8, H / 2 - 18, 44, 36, key); p.Rect(W - 52, H / 2 - 18, 44, 36, key);       // the painted keys
            p.Rect(6, 6, W - 12, 2, line); p.Rect(6, H - 8, W - 12, 2, line);
            p.Rect(6, 6, 2, H - 12, line); p.Rect(W - 8, 6, 2, H - 12, line);
            p.Rect(W / 2 - 1, 6, 2, H - 12, line);
            for (float a = 0; a < Mathf.PI * 2f; a += 0.02f)
                p.Set(W / 2 + Mathf.RoundToInt(Mathf.Cos(a) * 18f), H / 2 + Mathf.RoundToInt(Mathf.Sin(a) * 18f), line);
            return p;
        }

        static PixelPainter GymBench()
        {
            var p = new PixelPainter(64, 16, 147);
            p.Rect(0, 4, 64, 6, Rgb(190, 146, 96));
            p.Rect(0, 4, 64, 1, Rgb(214, 172, 120));
            foreach (int x in new[] { 3, 31, 59 }) p.Rect(x, 10, 2, 5, Rgb(90, 90, 96));
            p.Outline(Outline);
            return p;
        }

        /// <summary>A tall library shelf seen from above, 1 x 5 cells: rows of book tops in many colours.</summary>
        static PixelPainter BookshelfTall()
        {
            var p = new PixelPainter(16, 80, 148);
            p.Rect(0, 0, 16, 80, Rgb(100, 68, 44));
            p.Rect(2, 1, 12, 78, Rgb(56, 38, 28));
            for (int y = 2; y < 77;)
            {
                int t = 1 + (int)(p.Rand() * 2);
                p.Rect(2 + (int)(p.Rand() * 2), y, 10 + (int)(p.Rand() * 2), t, BookColors[(int)(p.Rand() * BookColors.Length)]);
                y += t + (p.Rand() < 0.15f ? 2 : 0);
            }
            p.Outline(Outline);
            return p;
        }

        /// <summary>A school desk with its chair: the 'T' prop of the school level.</summary>
        static PixelPainter SchoolDesk()
        {
            var p = new PixelPainter(16, 16, 149);
            p.Rect(1, 1, 14, 7, Rgb(196, 156, 104));
            p.Rect(1, 7, 14, 1, Rgb(140, 100, 66));
            p.Rect(3, 2, 4, 4, Rgb(70, 110, 170)); p.Rect(9, 3, 4, 3, Rgb(244, 244, 236)); p.Set(12, 4, Rgb(60, 60, 70));
            p.Rect(2, 8, 1, 3, Rgb(90, 90, 96)); p.Rect(13, 8, 1, 3, Rgb(90, 90, 96));
            p.Rect(4, 10, 8, 3, Rgb(70, 90, 120)); p.Rect(4, 13, 8, 2, Rgb(52, 68, 94));     // the chair
            p.Outline(Outline);
            return p;
        }

        // ------------------------------------------------------------------ decoration: the street

        /// <summary>A parked car seen from above, 2 x 1 cells, facing right.</summary>
        static PixelPainter ParkedCar(Color body, int seed)
        {
            var p = new PixelPainter(32, 16, seed);
            Color tyre = Rgb(20, 20, 22), glass = Rgb(40, 52, 70);
            p.Rect(4, 1, 5, 2, tyre); p.Rect(22, 1, 5, 2, tyre); p.Rect(4, 13, 5, 2, tyre); p.Rect(22, 13, 5, 2, tyre);
            p.Rect(1, 2, 30, 12, body);
            p.Rect(1, 2, 30, 1, Shade(body, 0.25f));
            p.Rect(10, 3, 12, 10, Shade(body, -0.15f));                                       // the roof
            p.Rect(21, 3, 4, 10, glass); p.Rect(7, 3, 3, 10, glass);                           // windscreens
            p.Rect(22, 4, 1, 3, Rgb(110, 130, 160));
            p.Rect(30, 3, 1, 2, Rgb(230, 230, 200)); p.Rect(30, 11, 1, 2, Rgb(230, 230, 200)); // headlights (off)
            p.Rect(1, 3, 1, 2, Rgb(150, 30, 30)); p.Rect(1, 11, 1, 2, Rgb(150, 30, 30));
            p.Outline(Outline);
            return p;
        }

        /// <summary>
        /// The car of the nightmare from above, about 2 x 4 cells, driving down the screen (bonnet at the bottom).
        /// hit = after the crash: dented bonnet, cracked windscreen, one headlight broken.
        /// </summary>
        static PixelPainter DreamCar(bool hit)
        {
            const int W = 32, H = 62;
            var p = new PixelPainter(W, H, 157);
            Color body = Rgb(176, 184, 200), light = Shade(body, 0.3f), dark = Shade(body, -0.3f), seam = Shade(body, -0.45f),
                  glass = Rgb(34, 44, 62), shine = Rgb(104, 126, 160), tyre = Rgb(18, 18, 20);
            foreach (int y in new[] { 9, 42 }) { p.Rect(1, y, 4, 11, tyre); p.Rect(W - 5, y, 4, 11, tyre); }

            // the body, with rounded corners
            p.Rect(6, 1, 20, 60, body); p.Rect(4, 2, 24, 58, body); p.Rect(3, 4, 26, 54, body);
            p.Rect(3, 5, 2, 52, light); p.Rect(27, 5, 2, 52, dark);
            p.Rect(1, 37, 3, 3, dark); p.Rect(28, 37, 3, 3, dark);                      // mirrors

            // boot, rear window, roof, side windows, windscreen
            p.Rect(5, 9, 22, 1, seam);
            p.Rect(7, 11, 18, 6, glass); p.Rect(8, 12, 7, 1, shine);
            p.Rect(6, 17, 20, 17, Shade(body, 0.12f)); p.Rect(7, 18, 18, 1, light);
            p.Rect(4, 19, 2, 13, glass); p.Rect(26, 19, 2, 13, glass);
            p.Rect(6, 34, 20, 8, glass); p.Rect(5, 36, 22, 6, glass);
            p.Rect(17, 35, 6, 4, Rgb(74, 60, 58)); p.Rect(15, 39, 9, 1, Rgb(60, 60, 68)); // the driver and the wheel
            p.Line(8, 40, 13, 36, shine); p.Line(9, 40, 14, 36, shine);

            // bonnet, grille, bumper, lights
            p.Rect(8, 43, 1, 13, seam); p.Rect(23, 43, 1, 13, seam); p.Rect(9, 43, 14, 1, light);
            p.Rect(10, 57, 12, 2, Rgb(26, 26, 32)); p.Rect(6, 59, 20, 2, dark);
            p.Rect(13, 59, 6, 2, Rgb(230, 230, 225));                                     // number plate
            p.Rect(4, 55, 5, 4, Rgb(255, 246, 205)); p.Rect(23, 55, 5, 4, Rgb(255, 246, 205));
            p.Rect(4, 2, 5, 2, Rgb(210, 36, 36)); p.Rect(23, 2, 5, 2, Rgb(210, 36, 36));

            if (hit)
            {
                p.Rect(4, 55, 6, 5, Rgb(30, 30, 36));                                     // broken headlight
                p.Line(5, 53, 12, 49, seam); p.Line(6, 51, 15, 55, seam); p.Line(11, 47, 18, 53, seam);
                p.Line(6, 52, 13, 48, light); p.Rect(9, 52, 5, 3, dark);
                Color crack = Rgb(196, 208, 226);
                p.Line(11, 38, 5, 36, crack); p.Line(11, 38, 8, 41, crack); p.Line(11, 38, 16, 34, crack); p.Line(11, 38, 17, 41, crack);
            }
            p.Outline(Outline);
            return p;
        }

        /// <summary>Three memorial candles in red glass, next to the flowers.</summary>
        static PixelPainter Candles()
        {
            var p = new PixelPainter(16, 16, 150);
            foreach (var (x, h) in new[] { (3, 5), (7, 7), (11, 4) })
            {
                p.Rect(x, 15 - h, 3, h, Rgb(170, 30, 40));
                p.Rect(x, 15 - h, 3, 1, Rgb(220, 80, 80));
                p.Set(x + 1, 13 - h, Rgb(255, 220, 120)); p.Set(x + 1, 14 - h, Rgb(255, 160, 60));
            }
            return p;
        }

        // ------------------------------------------------------------------ the ApexTFT billboard (metro)

        /// <summary>A bigger 5 x 9 font, only for the ApexTFT logo (lowercase sits on the same baseline).</summary>
        static readonly Dictionary<char, string[]> BigLetters = new Dictionary<char, string[]>
        {
            ['A'] = new[] { ".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#", ".....", "....." },
            ['T'] = new[] { "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#..", ".....", "....." },
            ['F'] = new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#....", ".....", "....." },
            ['p'] = new[] { ".....", ".....", "####.", "#...#", "#...#", "#...#", "####.", "#....", "#...." },
            ['e'] = new[] { ".....", ".....", ".###.", "#...#", "#####", "#....", ".###.", ".....", "....." },
            ['x'] = new[] { ".....", ".....", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", ".....", "....." },
        };

        /// <summary>Writes with BigLetters (and a darker shadow row under each pixel); returns the x after the text.</summary>
        static int WriteBig(PixelPainter p, string text, int x, int y, Color c)
        {
            foreach (char ch in text)
            {
                string[] rows = BigLetters[ch];
                for (int ry = 0; ry < rows.Length; ry++)
                for (int rx = 0; rx < 5; rx++)
                    if (rows[ry][rx] == '#') { p.Set(x + rx, y + ry, c); p.Set(x + rx, y + ry + 1, Shade(c, -0.45f)); }
                x += 6;
            }
            return x;
        }

        /// <summary>
        /// The ApexTFT billboard, 4 x 2 cells: a dark gradient, an apex (mountain peak) logo, the name in big
        /// letters ("Apex" white, "TFT" gold) and a browser address bar under it: it is a website.
        /// </summary>
        static PixelPainter ApexTftAd()
        {
            var p = new PixelPainter(64, 32, 151);
            p.Rect(0, 0, 64, 32, Rgb(40, 40, 48));
            for (int x = 2; x < 62; x++) p.Rect(x, 2, 1, 28, Color.Lerp(Rgb(14, 20, 46), Rgb(70, 30, 96), (x - 2) / 59f));
            Color gold = Rgb(244, 192, 64), teal = Rgb(120, 220, 230);
            // the apex logo: a peak with a smaller one inside
            p.Line(3, 20, 9, 6, gold); p.Line(9, 6, 15, 20, gold); p.Rect(3, 20, 13, 1, gold);
            p.Line(6, 20, 9, 13, teal); p.Line(9, 13, 12, 20, teal);
            int after = WriteBig(p, "Apex", 18, 6, Color.white);
            WriteBig(p, "TFT", after, 6, gold);
            // the address bar of a browser, with a padlock and a blinking cursor
            p.Rect(18, 21, 41, 6, Rgb(232, 234, 240));
            p.Rect(20, 23, 3, 2, Rgb(60, 160, 90)); p.Set(20, 22, Rgb(60, 160, 90)); p.Set(22, 22, Rgb(60, 160, 90));
            p.Rect(25, 23, 22, 2, Rgb(120, 124, 140));
            p.Rect(48, 22, 1, 4, Rgb(30, 30, 40));
            p.Rect(1, 1, 62, 1, Rgb(90, 90, 104));                                            // a lamp strip lighting it
            return p;
        }

        /// <summary>
        /// A small framed ApexTFT poster for the walls at home (2 x 1 cells): the same dark gradient and apex logo
        /// as the metro billboard, the name in the small font ("APEX" white, "TFT" gold).
        /// </summary>
        static PixelPainter ApexTftPoster()
        {
            var p = new PixelPainter(32, 16, 152);
            p.Rect(1, 0, 30, 16, Rgb(30, 28, 34));
            for (int x = 2; x < 30; x++) p.Rect(x, 1, 1, 14, Color.Lerp(Rgb(14, 20, 46), Rgb(70, 30, 96), (x - 2) / 27f));
            Color gold = Rgb(244, 192, 64);
            p.Line(12, 7, 16, 2, gold); p.Line(16, 2, 20, 7, gold); p.Rect(12, 7, 9, 1, gold);   // the apex logo
            p.Line(14, 7, 16, 5, Rgb(120, 220, 230)); p.Line(16, 5, 18, 7, Rgb(120, 220, 230));
            Write(p, "APEX", 3, 9, Color.white);
            Write(p, "TFT", 19, 9, gold);
            p.Set(3, 1, Rgb(200, 200, 210)); p.Set(28, 1, Rgb(200, 200, 210));              // pins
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

        /// <summary>
        /// Alihan of that night, riding Kuzgun: on the front seat, leaning forward, hands on the handlebar,
        /// the yellow scarf flying behind him. Drawn on Ece's canvas and scaled the same way, so they match.
        /// </summary>
        static PixelPainter AlihanRiding()
        {
            var p = new PixelPainter(32, 30, 26);
            Color skin = Rgb(232, 192, 160), hair = Rgb(52, 40, 44), hoodie = Rgb(64, 96, 132), hoodieDark = Rgb(46, 70, 100),
                  scarf = Rgb(240, 196, 72), pants = Rgb(44, 44, 58), shoe = Rgb(28, 26, 32);
            p.Rect(12, 13, 7, 2, pants);                   // thigh on the seat
            p.Rect(17, 15, 2, 5, pants);                   // shin down to the footpeg
            p.Rect(17, 20, 3, 1, shoe);
            p.Rect(12, 6, 5, 8, hoodie);                   // leaning forward
            p.Rect(12, 6, 1, 8, hoodieDark);
            p.Line(16, 8, 22, 9, hoodieDark);              // arm to the handlebar
            p.Line(15, 9, 21, 10, hoodieDark);
            p.Rect(22, 9, 2, 1, skin);
            p.Rect(12, 6, 5, 1, scarf);
            p.Set(11, 7, scarf); p.Set(10, 7, scarf); p.Set(9, 8, scarf);   // the scarf in the wind
            p.Circle(15.5f, 4, 2.4f, skin);
            p.Rect(13, 1, 5, 2, hair);
            p.Rect(13, 2, 2, 3, hair);
            p.Set(17, 4, Rgb(40, 30, 30));
            p.Outline(Outline);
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

        enum PlayerPose { Idle, Walk, Dash, Hit, Attack }

        static PixelPainter Player(PlayerPose pose, int frame, bool heavy)
        {
            var p = new PixelPainter(16, 16, 30 + frame);
            Color skin = Rgb(232, 192, 160), hair = Rgb(52, 40, 44), hoodie = Rgb(64, 96, 132),
                  hoodieDark = Rgb(46, 70, 100), scarf = Rgb(240, 196, 72), pants = Rgb(44, 44, 58), shoe = Rgb(28, 26, 32);

            int bob = pose == PlayerPose.Idle && frame == 1 ? 1 : 0;
            if (pose == PlayerPose.Walk && (frame == 1 || frame == 3)) bob = 1;
            int head = heavy ? 1 : 0;   // heavy: head hangs lower
            int lean = pose == PlayerPose.Dash || pose == PlayerPose.Attack ? 1 : 0;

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
            if (pose == PlayerPose.Attack)
            {
                // the front arm stretched out, holding the lamp made from Kuzgun's headlight: up, then swung down
                int hand = frame == 0 ? 6 : 10;
                p.Line(12, 9, 13, hand, hoodieDark);
                p.Rect(13, hand - 1, 2, 3, Rgb(90, 90, 100));
                p.Rect(14, hand - 1, 1, 3, Rgb(255, 236, 150));
            }
            else p.Rect(12 + lean, 8 + bob + head - swing, 1, 4, hoodieDark);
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

        /// <summary>The swing of the lamp: a crescent of light opening to the right, thin at both ends (3 x 3 cells).</summary>
        static PixelPainter SlashArc()
        {
            var p = new PixelPainter(48, 48, 33);
            for (int y = 0; y < 48; y++)
            for (int x = 0; x < 48; x++)
            {
                float dx = x + 0.5f - 24f, dy = y + 0.5f - 24f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float angle = Mathf.Abs(Mathf.Atan2(dy, dx)) * Mathf.Rad2Deg;
                if (angle > 65f) continue;
                float thickness = 9f * (1f - angle / 65f);       // widest in the middle
                float fromEdge = 23f - r;                         // 0 on the outer edge
                if (fromEdge < 0f || fromEdge > thickness) continue;
                float t = fromEdge / Mathf.Max(0.5f, thickness);
                Color c = Color.Lerp(Rgb(255, 250, 220), Rgb(255, 176, 60), t);
                c.a = 1f - t * 0.75f;
                p.Set(x, y, c);
            }
            return p;
        }

        // ================= people of the night =================

        /// <summary>Colours and details of one person. The body is the same for everybody, like Alihan's.</summary>
        class NpcLook
        {
            public Color Skin = Rgb(226, 186, 154), Hair, Top, TopDark, Legs = Rgb(50, 48, 60), Shoes = Rgb(30, 28, 34);
            public Color? Hat;          // a cap or a baker's hat
            public bool TallHat, LongHair, Moustache, Glasses, Apron, Skirt, Vest;
        }

        static readonly (string name, NpcLook look)[] NpcLooks =
        {
            ("npc_nermin", new NpcLook { Hair = Rgb(196, 194, 200), Top = Rgb(134, 84, 132), TopDark = Rgb(102, 60, 102), Legs = Rgb(96, 84, 110), LongHair = true, Glasses = true, Skirt = true }),
            ("npc_salih", new NpcLook { Hair = Rgb(150, 148, 152), Top = Rgb(52, 70, 116), TopDark = Rgb(36, 50, 86), Legs = Rgb(36, 40, 60), Hat = Rgb(36, 50, 86), Moustache = true }),
            ("npc_elif", new NpcLook { Hair = Rgb(94, 54, 40), Top = Rgb(56, 124, 104), TopDark = Rgb(38, 92, 78), Legs = Rgb(44, 44, 58), LongHair = true, Glasses = true }),
            ("npc_gul", new NpcLook { Hair = Rgb(48, 38, 40), Top = Rgb(70, 92, 130), TopDark = Rgb(50, 68, 98), Hat = Rgb(220, 90, 90), LongHair = true, Vest = true }),
            ("npc_deniz", new NpcLook { Hair = Rgb(70, 48, 38), Top = Rgb(206, 70, 64), TopDark = Rgb(156, 48, 46), Legs = Rgb(60, 80, 120), Hat = Rgb(72, 132, 200) }),
            ("npc_kemal", new NpcLook { Hair = Rgb(120, 116, 118), Top = Rgb(150, 112, 92), TopDark = Rgb(118, 86, 70), Hat = Rgb(196, 190, 178), TallHat = true, Moustache = true, Apron = true }),
        };

        static PixelPainter NpcPerson(NpcLook look, bool walking, int frame)
        {
            var p = new PixelPainter(16, 16, 70 + frame);
            int bob = walking ? frame % 2 : frame;
            int left = walking ? (frame == 0 ? -1 : frame == 2 ? 1 : 0) : 0;

            // legs, or a long skirt with the shoes under it
            foreach (var (x, step) in new[] { (6, left), (9, -left) })
            {
                p.Rect(x, 12 + step, 2, 3, look.Legs);
                p.Rect(x, 15 + step, 2, 1, look.Shoes);
            }
            if (look.Skirt) p.Rect(5, 11, 7, 4, look.Legs);

            // body and arms
            p.Rect(5, 7 + bob, 7, 6, look.Top);
            p.Rect(5, 11 + bob, 7, 1, look.TopDark);
            p.Rect(4, 8 + bob - left, 1, 4, look.TopDark);
            p.Rect(12, 8 + bob + left, 1, 4, look.TopDark);
            if (look.Vest) { p.Rect(5, 7 + bob, 2, 5, Rgb(240, 132, 40)); p.Rect(10, 7 + bob, 2, 5, Rgb(240, 132, 40)); p.Rect(5, 9 + bob, 7, 1, Rgb(236, 236, 200)); }
            if (look.Apron) p.Rect(6, 8 + bob, 5, 5, Rgb(196, 190, 178));

            // head
            int y = 4 + bob;
            if (look.LongHair) p.Rect(5, y - 2, 7, 6, look.Hair);
            p.Circle(8.5f, y, 3.2f, look.Skin);
            p.Rect(5, y - 3, 7, 2, look.Hair);
            p.Set(5, y - 1, look.Hair); p.Set(11, y - 1, look.Hair);
            if (look.Hat.HasValue)
            {
                p.Rect(5, y - 3, 7, 2, look.Hat.Value);
                if (look.TallHat) p.Rect(5, y - 4, 7, 2, look.Hat.Value);
                else p.Rect(5, y - 2, 8, 1, Shade(look.Hat.Value, -0.12f));     // the peak
            }
            Color dark = Rgb(40, 30, 30);
            p.Set(7, y, dark); p.Set(10, y, dark);
            if (look.Glasses) { p.Set(6, y, Rgb(210, 220, 236)); p.Set(8, y, Rgb(120, 120, 130)); p.Set(9, y, Rgb(120, 120, 130)); p.Set(11, y, Rgb(210, 220, 236)); }
            if (look.Moustache) p.Rect(7, y + 1, 4, 1, look.Hair);

            p.Outline(Outline);
            return p;
        }

        /// <summary>Karabaş: a sandy sheepdog with a black face, seen from the side.</summary>
        static PixelPainter Dog(bool walking, int frame)
        {
            var p = new PixelPainter(16, 16, 80 + frame);
            Color fur = Rgb(206, 172, 122), shade = Rgb(168, 134, 90), black = Rgb(44, 38, 40);
            int bob = walking ? frame % 2 : 0;
            int step = walking ? (frame == 0 ? 1 : frame == 2 ? -1 : 0) : 0;
            p.Rect(3 + step, 11, 2, 4, shade); p.Rect(9 - step, 11, 2, 4, shade);              // far legs
            p.Rect(4 - step, 11, 2, 4, fur); p.Rect(10 + step, 11, 2, 4, fur);                 // near legs
            p.Rect(3, 7 + bob, 9, 5, fur); p.Rect(3, 11 + bob, 9, 1, shade);                   // body
            int wag = frame % 2;
            p.Line(3, 7 + bob, 1, 5 + bob - wag, fur); p.Set(1 + wag, 4 + bob, fur);           // tail
            p.Rect(10, 3 + bob, 4, 5, fur); p.Rect(12, 5 + bob, 3, 3, black);                  // head, black muzzle
            p.Rect(10, 2 + bob, 2, 3, black);                                                  // ear
            p.Set(12, 4 + bob, black);                                                         // eye
            p.Rect(10, 8 + bob, 3, 1, Rgb(200, 50, 50));                                       // collar
            p.Outline(Outline);
            return p;
        }

        /// <summary>A little speech bubble with three dots: this person has something to say.</summary>
        static PixelPainter TalkIcon()
        {
            var p = new PixelPainter(12, 10, 85);
            p.Rect(1, 1, 10, 6, Rgb(246, 240, 226)); p.Rect(4, 7, 2, 1, Rgb(246, 240, 226)); p.Set(4, 8, Rgb(246, 240, 226));
            foreach (int x in new[] { 3, 5, 8 }) p.Rect(x, 3, 1, 2, Rgb(60, 50, 60));
            p.Outline(Outline);
            return p;
        }

        /// <summary>The bakery on Ece's street (3 x 2 cells on the wall): a sign and a window full of warm bread.</summary>
        static PixelPainter Bakery()
        {
            var p = new PixelPainter(48, 32, 86);
            p.Fill(Rgb(96, 58, 44));
            p.Rect(2, 1, 44, 9, Rgb(150, 44, 40));
            p.Rect(2, 9, 44, 1, Rgb(110, 30, 30));
            Write(p, "FIRIN", 14, 3, Rgb(255, 226, 160));
            p.Rect(3, 12, 28, 16, Rgb(255, 204, 120));                                         // the lit window
            p.Rect(3, 12, 28, 3, Rgb(255, 226, 160));
            p.Rect(3, 19, 28, 1, Rgb(140, 90, 50)); p.Rect(3, 26, 28, 2, Rgb(140, 90, 50));    // shelves
            for (int i = 0; i < 4; i++)
            {
                p.Ellipse(7 + i * 7, 17.5f, 2.8f, 1.6f, Rgb(196, 122, 56));                    // loaves
                p.Circle(7 + i * 7, 23f, 2.6f, Rgb(186, 108, 48)); p.Circle(7 + i * 7, 23f, 1f, Rgb(255, 204, 120));   // simit
            }
            p.Rect(34, 12, 11, 20, Rgb(120, 74, 48)); p.Rect(36, 14, 7, 8, Rgb(255, 204, 120)); // the door
            p.Rect(43, 23, 1, 2, Rgb(240, 200, 90));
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

        /// <summary>The Lie without its costume: claws of shadow around a cracked phone with teeth on the screen.</summary>
        static PixelPainter Lie(int frame)
        {
            var p = new PixelPainter(16, 16, 47 + frame);
            Color core = Rgb(30, 12, 22, 240), rim = Rgb(112, 34, 58, 230);
            p.Ellipse(8, 8.5f, 6.4f, 5.4f, rim);
            p.Ellipse(8, 8.5f, 5.4f, 4.5f, core);
            foreach (int side in new[] { -1, 1 })                                  // two claws on each side, moving
            {
                int x = side < 0 ? 2 : 13, reach = frame == 0 ? 0 : 1;
                p.Line(8 + side * 4, 7, x, 4 + reach, rim); p.Set(x, 3 + reach, core);
                p.Line(8 + side * 4, 11, x, 13 - reach, rim); p.Set(x, 14 - reach, core);
            }
            p.Rect(5, 3, 7, 11, Rgb(36, 36, 44));                                   // the phone
            p.Rect(6, 4, 5, 9, Rgb(150, 24, 40));                                   // the screen, red now
            p.Rect(6, 9, 5, 3, Rgb(24, 6, 12));                                     // a mouth with teeth
            for (int x = 6; x < 11; x += 2) { p.Set(x, 9, Rgb(250, 236, 230)); p.Set(x, 11 - (frame == 0 ? 0 : 1), Rgb(250, 236, 230)); }
            p.Line(10, 4, 8, 7, Rgb(230, 120, 120));                                // the crack
            return p;
        }

        static PixelPainter LieEyes()
        {
            var p = new PixelPainter(16, 16, 49);
            p.Rect(6, 6, 2, 1, Color.white); p.Set(6, 5, Color.white);              // slanted
            p.Rect(9, 6, 2, 1, Color.white); p.Set(10, 5, Color.white);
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

        /// <summary>The face in the despair wave: a stretched skull of smoke, hollow eyes with a red spark, a torn-open mouth.</summary>
        static PixelPainter WaveFace()
        {
            var p = new PixelPainter(48, 60, 84);
            Color bone = Rgb(150, 138, 150), shade = Rgb(92, 78, 98), hollow = Rgb(8, 2, 10), spark = Rgb(255, 50, 50);
            p.Ellipse(24, 21, 18, 19, shade); p.Ellipse(24, 20, 16.5f, 17.5f, bone);        // the skull
            p.Ellipse(24, 42, 12.5f, 17, shade); p.Ellipse(24, 41, 11, 16, bone);           // the jaw, hanging far too low
            p.Ellipse(16, 21, 5.5f, 7, hollow); p.Ellipse(32, 21, 5.5f, 7, hollow);         // eyes
            p.Rect(15, 21, 2, 3, spark); p.Rect(31, 21, 2, 3, spark);
            p.Line(10, 11, 20, 15, hollow); p.Line(38, 11, 28, 15, hollow);                 // brows
            p.Line(10, 12, 20, 16, hollow); p.Line(38, 12, 28, 16, hollow);
            p.Rect(22, 29, 1, 3, hollow); p.Rect(25, 29, 1, 3, hollow);                     // nose
            p.Ellipse(24, 45, 7.5f, 11.5f, hollow);                                         // the scream
            for (int x = 19; x <= 29; x += 3) { p.Rect(x, 35, 1, 4, bone); p.Rect(x, 52, 1, 3, bone); }
            foreach (int x in new[] { 12, 16, 31, 36 }) p.Rect(x, 28, 1, 6 + (int)(p.Rand() * 9), hollow);   // black tears
            // torn into the smoke: holes and streaks at the rim
            for (int i = 0; i < 260; i++)
            {
                int x = (int)(p.Rand() * 48), y = (int)(p.Rand() * 60);
                float rim = Mathf.Abs(x - 24) / 18f + Mathf.Abs(y - 28) / 40f;
                if (rim > 0.75f && p.Inside(x, y) && p.Get(x, y).a > 0) p.Set(x, y, new Color(0.03f, 0f, 0.05f, 0.9f));
            }
            return p;
        }

        /// <summary>The wood of Ece's door alone, exactly as EceHouse draws it.</summary>
        static PixelPainter EceDoorWood()
        {
            var p = new PixelPainter(16, 28, 86);
            Color wood = Rgb(110, 70, 48), dark = Rgb(84, 52, 36);
            p.Rect(0, 0, 16, 28, wood);
            p.Rect(2, 3, 5, 9, dark); p.Rect(9, 3, 5, 9, dark);
            p.Rect(2, 15, 5, 10, dark); p.Rect(9, 15, 5, 10, dark);
            p.Rect(12, 13, 2, 2, Rgb(220, 190, 90));
            return p;
        }

        /// <summary>A golden light around the door frame: "this is it".</summary>
        static PixelPainter DoorFrameGlow()
        {
            const int W = 36, H = 48;
            var p = new PixelPainter(W, H, 87);
            for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                // the distance to the frame, a rectangle 20 x 32 in the middle
                float dx = Mathf.Abs(x + 0.5f - W * 0.5f) - 10f, dy = Mathf.Abs(y + 0.5f - H * 0.5f) - 16f;
                float outside = new Vector2(Mathf.Max(dx, 0f), Mathf.Max(dy, 0f)).magnitude + Mathf.Min(Mathf.Max(dx, dy), 0f);
                float a = outside < 0f ? (outside > -2f ? 1f : 0f) : Mathf.Pow(Mathf.Clamp01(1f - outside / 8f), 2f) * 0.8f;
                p.Set(x, y, new Color(1f, 1f, 1f, a));
            }
            return p;
        }

        /// <summary>A fist, knocking to the left, with two little knock marks.</summary>
        static PixelPainter KnockingHand()
        {
            var p = new PixelPainter(18, 16, 88);
            Color skin = Rgb(240, 200, 168), line = Rgb(170, 116, 92), sleeve = Rgb(70, 104, 134);
            p.Rect(4, 4, 8, 8, skin); p.Rect(5, 3, 6, 10, skin);
            for (int y = 5; y <= 9; y += 2) p.Rect(4, y, 4, 1, line);      // fingers
            p.Rect(7, 10, 4, 2, Shade(skin, 0.15f));                       // thumb
            p.Rect(12, 5, 5, 6, sleeve); p.Rect(12, 5, 1, 6, Shade(sleeve, 0.3f));
            p.Outline(Rgb(30, 18, 16));
            p.Line(0, 2, 2, 4, Color.white); p.Line(0, 13, 2, 11, Color.white);
            return p;
        }

        /// <summary>The ring that closes in on an enemy just before it strikes (AttackWarning).</summary>
        static PixelPainter WarningRing()
        {
            var p = new PixelPainter(64, 64, 82);
            for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(32, 32));
                float line = Mathf.Clamp01(3f - Mathf.Abs(d - 28f));
                p.Set(x, y, new Color(1, 1, 1, Mathf.Max(line, d < 28f ? 0.12f : 0f)));
            }
            return p;
        }

        /// <summary>Clear in the middle, solid towards the borders: tinted, it is a "danger" frame for the whole screen.</summary>
        static PixelPainter SoftEdge()
        {
            var p = new PixelPainter(96, 54, 83);
            for (int y = 0; y < 54; y++)
            for (int x = 0; x < 96; x++)
            {
                float border = Mathf.Min(Mathf.Min(x, 95 - x), Mathf.Min(y, 53 - y));
                float a = Mathf.Clamp01(1f - border / 12f);
                p.Set(x, y, new Color(1, 1, 1, a * a));
            }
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
