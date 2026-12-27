using System.Collections.Generic;
using System.Linq;
using Hopeless.AI;
using Hopeless.AI.Lie;
using Hopeless.AI.Npc;
using Hopeless.Audio;
using Hopeless.CameraSystem;
using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.Pathfinding;
using Hopeless.Player;
using Hopeless.UI;
using Hopeless.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
using static Hopeless.EditorTools.EditorUtil;

namespace Hopeless.EditorTools
{
    /// <summary>Builds the main menu and every level from the level definitions and the generated assets.</summary>
    public static class SceneFactory
    {
        public const string SceneFolder = Root + "/Scenes";

        // ---------------------------------------------------------------------
        // Coordinates: map cell (x, y-down) -> tile (x, -y) -> world centre (x + 0.5, -y + 0.5)
        // ---------------------------------------------------------------------
        static Vector3Int TileOf(int x, int y) => new Vector3Int(x, -y, 0);
        static Vector3 WorldOf(int x, int y) => new Vector3(x + 0.5f, -y + 0.5f, 0f);
        static Vector3 WorldOf((int x, int y) c) => WorldOf(c.x, c.y);

        public static string BuildLevel(GameAssets a, LevelDefinition def)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            a.ReloadAfterNewScene();
            LevelLayout map = def.Map;

            // ---------- tilemaps ----------
            var gridGo = new GameObject("Grid");
            gridGo.AddComponent<Grid>();
            Tilemap floor = NewTilemap(a, gridGo, "Floor", -100, Layer("Default"));
            Tilemap walls = NewTilemap(a, gridGo, "Walls", -50, Layer("Walls"));

            for (int y = -2; y <= map.Height + 1; y++)
            for (int x = -2; x <= map.Width + 1; x++)
            {
                char c = map[x, y];
                if (map.IsWall(x, y)) { walls.SetTile(TileOf(x, y), a.Tiles[WallTile(def, map, x, y)]); continue; }
                if (c == ' ') continue;
                string tile = c == 'O' ? PitTile(def, map, x, y) : FloorTileAt(def, map, x, y);
                floor.SetTile(TileOf(x, y), a.Tiles[tile]);
            }
            RequireTiles(floor, def.SceneName);
            RequireTiles(walls, def.SceneName);
            AddWallColliders(walls.gameObject);

            // ---------- systems ----------
            var systems = new GameObject("Systems");
            systems.AddComponent<HitStop>();
            var gameState = systems.AddComponent<GameStateManager>();
            var checkpoints = systems.AddComponent<CheckpointTracker>();
            var collection = systems.AddComponent<CollectionTracker>();
            var clock = systems.AddComponent<LevelClock>();
            var pathGrid = systems.AddComponent<PathGrid>();
            Set(pathGrid, "floorTilemap", floor);
            Set(pathGrid, "wallTilemap", walls);
            Set(pathGrid, "staticObstacleMask", Mask("Obstacles", "Walls"));

            var audio = new GameObject("Audio Manager").AddComponent<AudioManager>();
            Set(audio, "music", a.A("music_night"));

            // ---------- player ----------
            (int x, int y) start = map.Find('P')[0];
            GameObject player = Spawn(a.Prefabs["Player"], WorldOf(start));
            player.name = "Alihan (Player)";
            var hope = player.GetComponent<HopeSystem>();
            var motor = player.GetComponent<PlayerMotor>();

            Set(gameState, "playerHope", hope);
            Set(gameState, "playerInput", player.GetComponent<PlayerInputReader>());
            Set(gameState, "checkpoints", checkpoints);
            Set(gameState, "nextSceneName", def.NextScene);
            Set(gameState, "mainMenuSceneName", LevelDefinitions.MainMenu);
            Set(checkpoints, "player", motor);
            Set(collection, "totalMemories", map.Find('M').Count);

            var heartbeat = systems.AddComponent<AudioSource>();
            heartbeat.clip = a.A("heartbeat");
            heartbeat.loop = true;
            heartbeat.playOnAwake = true;
            heartbeat.volume = 0f;
            var hopeAudio = systems.AddComponent<HopeAudio>();
            Set(hopeAudio, "hope", hope);
            Set(hopeAudio, "heartbeatSource", heartbeat);

            var intro = systems.AddComponent<LevelIntro>();
            Set(intro, "tracker", collection);
            Set(intro, "lines", def.IntroLines);

            var wave = systems.AddComponent<DespairWave>();
            Set(wave, "hope", hope);
            Set(wave, "interval", def.WaveInterval);

            var crowd = systems.AddComponent<AudioSource>();
            crowd.clip = a.A("whisper_crowd");
            crowd.loop = true;
            crowd.playOnAwake = true;
            crowd.volume = 0f;
            var whispers = systems.AddComponent<DespairWhispers>();
            Set(whispers, "hope", hope);
            Set(whispers, "wave", wave);
            Set(whispers, "crowdSource", crowd);
            Set(whispers, "lines", def.WhisperLines);
            Set(whispers, "clips", def.WhisperLines.Select((_, i) => a.A(SoundGenerator.VoiceName(def, i))).ToArray());

            // ---------- camera, light, post-processing ----------
            Rect bounds = new Rect(-2f, -map.Height - 1f, map.Width + 4f, map.Height + 4f);
            Camera cam = NewCamera(new Color(0.02f, 0.02f, 0.04f));
            cam.transform.position = new Vector3(WorldOf(start).x, WorldOf(start).y, -10f);
            var follow = cam.gameObject.AddComponent<CameraFollow2D>();
            Set(follow, "target", player.transform);
            Set(follow, "targetBody", player.GetComponent<Rigidbody2D>());
            Set(follow, "bounds", bounds);
            cam.gameObject.AddComponent<CameraShake>();

            Light2D global = NewGlobalLight(new Color(def.AmbientColor[0], def.AmbientColor[1], def.AmbientColor[2]), def.AmbientIntensity);

            var volumeGo = new GameObject("Hope Volume");
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = a.VolumeProfile;
            var post = volumeGo.AddComponent<HopePostProcessing>();
            Set(post, "hope", hope);
            Set(post, "wave", wave);

            // ---------- the shrinking circle of view ----------
            GameObject vision = GameObject.CreatePrimitive(PrimitiveType.Quad);
            vision.name = "Despair Vision";
            Object.DestroyImmediate(vision.GetComponent<Collider>());
            var visionRenderer = vision.GetComponent<MeshRenderer>();
            visionRenderer.sharedMaterial = a.VisionMaterial;
            visionRenderer.sortingLayerID = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            visionRenderer.sortingOrder = 1000; // in front of the whole world, behind the (overlay) UI
            var despairVision = vision.AddComponent<DespairVision>();
            Set(despairVision, "hope", hope);
            Set(despairVision, "playerLight", player.GetComponent<PlayerLight>());
            Set(despairVision, "wave", wave);
            Set(despairVision, "targetCamera", cam);

            WaveView(a, wave, player.transform, cam, whispers);

            // ---------- level progress / dawn ----------
            (int x, int y) exitCell = map.Find('E').Count > 0 ? map.Find('E')[0] : map.Find('H')[0];
            var startMarker = new GameObject("Start Marker").transform;
            startMarker.position = WorldOf(start);
            startMarker.SetParent(systems.transform, true);
            Set(clock, "player", player.transform);
            Set(clock, "start", startMarker);
            Set(clock, "startMinutes", def.StartMinutes);
            Set(clock, "endMinutes", def.EndMinutes);

            if (def.Dawn)
            {
                var dawn = systems.AddComponent<DawnController>();
                Set(dawn, "clock", clock);
                Set(dawn, "globalLight", global);
                Set(dawn, "targetCamera", cam);
                Set(dawn, "lightColor", Gradient((0f, new Color(0.45f, 0.5f, 0.85f)), (0.6f, new Color(0.7f, 0.55f, 0.75f)), (1f, new Color(1f, 0.8f, 0.6f))));
                Set(dawn, "intensity", Curve(0f, def.AmbientIntensity, 0.5f, 0.22f, 1f, 0.55f));
                Set(dawn, "backgroundColor", Gradient((0f, new Color(0.02f, 0.02f, 0.04f)), (1f, new Color(0.25f, 0.18f, 0.2f))));
            }

            // ---------- UI ----------
            var refs = new UIFactory.GameRefs
            {
                Hope = hope,
                Collection = collection,
                Clock = clock,
                Flare = player.GetComponent<PlayerFlare>(),
                Attack = player.GetComponent<PlayerAttack>(),
                Motor = player.GetComponent<PlayerMotor>(),
                Status = player.GetComponent<PlayerStatusEffects>(),
                Interactor = player.GetComponent<PlayerInteractor>(),
                Checkpoints = checkpoints,
                GameState = gameState,
                Wave = wave,
                Whispers = whispers,
                Input = player.GetComponent<PlayerInputReader>(),
                Camera = cam,
            };
            HintPanel hints = UIFactory.BuildGameUI(a, refs, def);

            // ---------- world objects ----------
            var world = new GameObject("World").transform;
            var playerRefs = new PlayerRefs(player);

            foreach (var c in map.Find('l')) Lamp(a, world, c, true, checkpoints);
            foreach (var c in map.Find('L')) Lamp(a, world, c, false, checkpoints);

            List<(int x, int y)> memories = map.Find('M');
            for (int i = 0; i < memories.Count; i++)
                Pickup(a, "Memory", world, memories[i], collection, def.MemoryTexts[i % def.MemoryTexts.Length]);
            List<(int x, int y)> messages = map.Find('S');
            for (int i = 0; i < messages.Count; i++)
            {
                GameObject message = Pickup(a, "Message", world, messages[i], collection, def.MessageTexts[i % def.MessageTexts.Length]);
                if (i < def.MessageReplies.Length)
                {
                    var pickup = message.GetComponent<Pickup>();
                    Set(pickup, "voiceReply", def.MessageReplies[i]);
                    Set(pickup, "voiceReplyClip", a.A(SoundGenerator.ReplyName(def, i)));
                    Set(pickup, "whispers", whispers);
                }
            }

            foreach (var c in map.Find('D'))
            {
                GameObject door = Spawn(a.Prefabs["Door"], WorldOf(c), world);
                var d = door.GetComponent<Door>();
                Set(d, "tracker", collection);
                Set(d, "requiredMemories", map.Find('M').Count);   // every memory of the level, so "Anılar 3/4" means the door is still shut
            }

            if (map.Find('H').Count > 0)
            {
                // The last level ends at Ece's door: you knock, you do not walk through.
                Transform door = EceHouse(a, def, world, map.Find('H')[0], collection, gameState,
                                          player, refs, follow, map.Find('M').Count);
                Set(clock, "exit", door);
            }
            else
            {
                GameObject exit = Spawn(a.Prefabs["Exit"], WorldOf(exitCell), world);
                Set(exit.GetComponent<ExitZone>(), "gameState", gameState);
                Set(clock, "exit", exit.transform);
            }
            foreach (var d in def.Decor) Decor(a, world, d);
            foreach (var g in def.GuideLights) GuideLight(a, world, g.x, g.y, g.way);
            // A level with a night street in it (the accident crossroads of the last level) gets the street lamps
            // and the shop lights of the nightmare street. (The nightmare builds its own.)
            if (def.Nightmare == null && map.Find('=').Count > 0) StreetLights(a, map, world);
            foreach (var c in map.Find('U')) StaticProp(a, world, "Turnstile", c, "turnstile", "Obstacles", 0.9f);

            foreach (var c in map.Find('B')) Spawn(a.Prefabs["Box"], WorldOf(c), world);
            foreach (var c in map.Find('C')) Spawn(a.Prefabs["Cat"], WorldOf(c), world);
            foreach (var c in map.Find('O')) PitTrigger(world, c);
            foreach (var c in map.Find('T')) StaticProp(a, world, "Furniture", c, def.TableSprite, "Obstacles", 0.9f);
            foreach (var c in map.Find('g')) StaticProp(a, world, "Glass", c, "glass", "Obstacles", 1f);
            foreach (var c in map.Find('b')) StaticProp(a, world, "Bush", c, "bush", "Walls", 0.9f);

            foreach (var kv in def.Hints)
                foreach (var c in map.Find(kv.Key)) Hint(world, c, kv.Value, hints);

            SpriteRenderer bed = null;
            foreach (var c in map.Find('Z')) bed = Bed(a, world, c);
            if (def.Nightmare != null)
                BuildNightmare(a, def, map, player, refs, follow, global, intro, bed);
            foreach (var c in map.Find('K')) AccidentSite(a, world, c, def, collection, whispers);

            var enemies = new GameObject("Enemies").transform;
            foreach (EnemySpawn e in def.Enemies) Enemy(a, enemies, e, playerRefs, whispers);
            var people = new GameObject("People").transform;
            foreach (NpcSpawn n in def.People) Person(a, people, n, playerRefs, refs.NpcBubble);

            string path = $"{SceneFolder}/{def.SceneName}.unity";
            EnsureFolder(SceneFolder);
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), path);
            Debug.Log($"[Hopeless] {def.SceneName} built:\n{map.ToAscii()}");
            return path;
        }

        public static string BuildMainMenu(GameAssets a)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            a.ReloadAfterNewScene();

            // A small lit corner of a room with a sleeping cat, behind the menu.
            var gridGo = new GameObject("Grid");
            gridGo.AddComponent<Grid>();
            Tilemap floor = NewTilemap(a, gridGo, "Floor", -100, Layer("Default"));
            for (int x = -12; x <= 12; x++)
            for (int y = -7; y <= 7; y++)
                floor.SetTile(new Vector3Int(x, y, 0), a.Tiles[(x + y) % 5 == 0 ? "floor_carpet" : "floor_wood"]);

            Camera cam = NewCamera(new Color(0.02f, 0.02f, 0.04f));
            cam.orthographicSize = 4f;
            cam.transform.position = new Vector3(-3.5f, 0f, -10f);
            NewGlobalLight(new Color(0.45f, 0.5f, 0.85f), 0.1f);

            GameObject lamp = Spawn(a.Prefabs["Lamp"], new Vector3(-2f, 1f, 0f));
            Set(lamp.GetComponent<Lamp>(), "startsOn", true);
            Spawn(a.Prefabs["Cat"], new Vector3(-1f, -0.5f, 0f));

            var volume = new GameObject("Volume").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = a.VolumeProfile;

            var audio = new GameObject("Audio Manager").AddComponent<AudioManager>();
            Set(audio, "music", a.A("music_night"));

            UIFactory.BuildMainMenu(a, LevelDefinitions.Level1);

            string path = $"{SceneFolder}/{LevelDefinitions.MainMenu}.unity";
            EnsureFolder(SceneFolder);
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), path);
            return path;
        }

        // =====================================================================
        // pieces
        // =====================================================================

        class PlayerRefs
        {
            public readonly Transform Transform;
            public readonly HopeSystem Hope;
            public readonly PlayerLight Light;
            public readonly PlayerMotor Motor;
            public readonly PlayerStatusEffects Status;

            public PlayerRefs(GameObject player)
            {
                Transform = player.transform;
                Hope = player.GetComponent<HopeSystem>();
                Light = player.GetComponent<PlayerLight>();
                Motor = player.GetComponent<PlayerMotor>();
                Status = player.GetComponent<PlayerStatusEffects>();
            }
        }

        static string FloorTile(LevelDefinition def, char c)
        {
            switch (c)
            {
                case ',': return def.FloorAlt;
                case ';': return def.FloorGrass;
                // the night street of the nightmare
                case ':': return "floor_void";
                case '_': return "road_line_h";
                case '|': return "road_line_v";
                case '%': return "road_zebra";
                case '=': return "sidewalk_night";
                default: return def.FloorMain;
            }
        }

        static bool IsStreet(LevelLayout map, int x, int y) => LevelLayout.IsStreetChar(map[x, y]);

        static bool IsMetro(LevelDefinition def) => def.PitTile == "metro_tracks";

        /// <summary>The pit tile. In the metro the "pit" is the track bed: rails in the top or bottom half.</summary>
        static string PitTile(LevelDefinition def, LevelLayout map, int x, int y)
        {
            if (!IsMetro(def)) return def.PitTile;
            return map[x, y - 1] == 'O' ? "metro_track_bottom" : "metro_track_top";
        }

        /// <summary>
        /// The floor tile of a cell. In the metro: a yellow safety strip on the platform cells next to the tracks,
        /// and a metal grate on the walkway over them.
        /// </summary>
        static string FloorTileAt(LevelDefinition def, LevelLayout map, int x, int y)
        {
            if (IsMetro(def))
            {
                if (map[x - 1, y] == 'O' || map[x + 1, y] == 'O') return "metro_grate";
                if (map[x, y + 1] == 'O') return "metro_platform_edge_bottom";
                if (map[x, y - 1] == 'O') return "metro_platform_edge_top";
            }
            return FloorTile(def, map.FloorUnder(x, y));
        }

        /// <summary>
        /// Which wall tile a wall cell gets. Next to the nightmare's night street the walls become buildings:
        /// the row right above the sidewalk is a shop front (window, door or shutter), the row above that its
        /// sign board, everything else a flat roof seen from above. Everywhere else: the level's own wall.
        /// </summary>
        static string WallTile(LevelDefinition def, LevelLayout map, int x, int y)
        {
            // Metro: the wall you face from a hall or a platform is tiled, like a real station.
            if (IsMetro(def) && !map.IsWall(x, y + 1) && !map.IsEmpty(x, y + 1)) return "metro_wall_face";

            bool nearStreet = false;
            for (int dx = -2; dx <= 2 && !nearStreet; dx++)
            for (int dy = -2; dy <= 2 && !nearStreet; dy++)
                nearStreet = IsStreet(map, x + dx, y + dy);
            if (!nearStreet) return def.Wall;

            if (IsStreet(map, x, y + 1))
            {
                switch (ShopKind(x, y))
                {
                    case 0: return x % 3 == 1 ? "shop_door" : "shop_window";
                    case 1: return "shop_window";
                    case 2: return "shop_dark";
                    default: return "shop_shutter";
                }
            }
            if (IsStreet(map, x, y + 2) && map.IsWall(x, y + 1))
            {
                int kind = ShopKind(x, y + 1);
                if (kind >= 2) return "shop_sign_off";
                return new[] { "shop_sign_red", "shop_sign_green", "shop_sign_blue" }[(x / 3 + y) % 3];
            }
            return (x * 31 + y * 17) % 7 == 0 ? "roof_unit" : "roof";
        }

        /// <summary>Every 3 cells is one shop: 0-1 open (lit), 2 dark, 3 shutter closed. Fixed, so every build looks the same.</summary>
        static int ShopKind(int x, int y) => ((x / 3) * 7 + y * 13) % 4;

        /// <summary>
        /// Light for the night street: warm street lamps along the sidewalks, and the glow of every open shop
        /// on the pavement in front of it.
        /// </summary>
        static void StreetLights(GameAssets a, LevelLayout map, Transform parent)
        {
            var root = new GameObject("Street Lights");
            root.transform.SetParent(parent, false);
            for (int y = 0; y < map.Height; y++)
            for (int x = 0; x < map.Width; x++)
            {
                if (map[x, y] != '=') continue;
                // open shops: a warm light in front of the window (the cell above is the shop front)
                if (map.IsWall(x, y - 1) && ShopKind(x, y - 1) <= 1 && x % 3 == 1)
                    PrefabFactory.PointLight(root, "Shop Light", new Color(1f, 0.8f, 0.5f), 0.7f, 3f, 0.3f, WorldOf((x, y)) + new Vector3(0f, 0.3f, 0f));
                // street lamps on the outer edge of both sidewalks, every 6 cells
                bool outerEdge = !IsStreet(map, x, y - 1) || !IsStreet(map, x, y + 1);
                if (outerEdge && x % 6 == 5)
                {
                    // two cells tall, standing on the bottom of its cell; the light hangs from the head
                    var lamp = new GameObject("Street Lamp").AddComponent<SpriteRenderer>();
                    lamp.transform.SetParent(root.transform, false);
                    lamp.transform.position = WorldOf((x, y)) + new Vector3(0f, 0.5f, 0f);
                    lamp.sprite = a.S("street_lamp");
                    lamp.sharedMaterial = a.SpriteLit;
                    PrefabFactory.PointLight(lamp.gameObject, "Light", new Color(1f, 0.86f, 0.58f), 0.9f, 4.5f, 0.5f, new Vector3(0.25f, 0.4f, 0f));
                }
            }
        }

        static Tilemap NewTilemap(GameAssets a, GameObject grid, string name, int order, int layer)
        {
            var go = new GameObject(name) { layer = layer };
            go.transform.SetParent(grid.transform, false);
            var tilemap = go.AddComponent<Tilemap>();
            var renderer = go.AddComponent<TilemapRenderer>();
            renderer.sortingOrder = order;
            renderer.mode = TilemapRenderer.Mode.Chunk;
            renderer.sharedMaterial = a.SpriteLit;
            return tilemap;
        }

        /// <summary>An empty map means no walls and no pathfinding, so stop the build instead of saving it.</summary>
        static void RequireTiles(Tilemap tilemap, string scene)
        {
            if (tilemap.GetUsedTilesCount() == 0)
                throw new System.InvalidOperationException($"{scene}: tilemap '{tilemap.name}' is empty.");
        }

        static void AddWallColliders(GameObject walls)
        {
            var rb = walls.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Static;
            var tileCollider = walls.AddComponent<TilemapCollider2D>();
            tileCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
            var composite = walls.AddComponent<CompositeCollider2D>();
            composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
        }

        static Camera NewCamera(Color background)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = background;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 50f;
            go.transform.position = new Vector3(0f, 0f, -10f);
            go.AddComponent<AudioListener>();
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            return cam;
        }

        static Light2D NewGlobalLight(Color color, float intensity)
        {
            var go = new GameObject("Global Light (Night)");
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.color = color;
            light.intensity = intensity;
            light.targetSortingLayers = SortingLayer.layers.Select(l => l.id).ToArray();
            return light;
        }

        static void Lamp(GameAssets a, Transform parent, (int x, int y) c, bool on, CheckpointTracker checkpoints)
        {
            GameObject go = Spawn(a.Prefabs["Lamp"], WorldOf(c), parent);
            var lamp = go.GetComponent<Lamp>();
            Set(lamp, "startsOn", on);
            Set(lamp, "checkpoints", checkpoints);
        }

        static GameObject Pickup(GameAssets a, string prefab, Transform parent, (int x, int y) c, CollectionTracker tracker, string text)
        {
            GameObject go = Spawn(a.Prefabs[prefab], WorldOf(c), parent);
            var pickup = go.GetComponent<Pickup>();
            Set(pickup, "tracker", tracker);
            Set(pickup, "storyText", text);
            return go;
        }

        static void PitTrigger(Transform parent, (int x, int y) c)
        {
            var go = new GameObject($"Pit {c.x},{c.y}") { layer = Layer("Triggers") };
            go.transform.SetParent(parent, false);
            go.transform.position = WorldOf(c);
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.96f, 0.96f);
            go.AddComponent<Pit>();
        }

        /// <summary>
        /// Ece's house ('H' = the knock spot on the sidewalk; the house stands on the wall cells above it):
        /// the facade sprite (7 x 5 cells), the light in her room, the porch lamp and the door you knock on.
        /// </summary>
        static Transform EceHouse(GameAssets a, LevelDefinition def, Transform parent, (int x, int y) spot,
                                  CollectionTracker collection, GameStateManager gameState, GameObject player,
                                  UIFactory.GameRefs refs, CameraFollow2D follow, int memories)
        {
            var root = new GameObject("Ece's House");
            root.transform.SetParent(parent, false);
            // the door is the middle cell of the bottom row, right above the knock spot
            root.transform.position = WorldOf((spot.x, spot.y - 1)) + new Vector3(0f, 2f, 0f);
            var house = root.AddComponent<SpriteRenderer>();
            house.sprite = a.S("ece_house");
            house.sharedMaterial = a.SpriteLit;
            house.sortingOrder = -45;   // over the wall tiles, under everyone

            int top = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            // Ece's room upstairs (the left window): "Işığı açık bıraktım. Görürsün."
            var window = new Vector3(-1.8f, 0.3f, 0f);
            Light2D roomLight = PrefabFactory.PointLight(root, "Room Light", new Color(1f, 0.8f, 0.5f), 1.2f, 3.2f, 0.4f, window);
            SpriteRenderer roomGlow = Glow(a, root.transform, "Room Glow", window, 2.2f, new Color(1f, 0.82f, 0.5f, 0.55f), top, 1001);
            Light2D porch = PrefabFactory.PointLight(root, "Porch Light", new Color(1f, 0.85f, 0.6f), 0f, 3.5f, 0.4f, new Vector3(0.95f, -1.0f, 0f));
            Light2D doorway = PrefabFactory.PointLight(root, "Doorway Light", new Color(1f, 0.8f, 0.5f), 0f, 4.5f, 0.6f, new Vector3(0f, -2.2f, 0f));

            // what you knock on: a trigger just in front of the door
            var door = new GameObject("Ece's Door") { layer = Layer("Interactable") };
            door.transform.SetParent(root.transform, false);
            door.transform.position = WorldOf(spot) + new Vector3(0f, 0.4f, 0f);
            var trigger = door.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = 0.9f;
            var ece = door.AddComponent<EceDoor>();
            Set(ece, "tracker", collection);
            Set(ece, "requiredMemories", memories);
            Set(ece, "gameState", gameState);
            Set(ece, "input", player.GetComponent<PlayerInputReader>());
            Set(ece, "motor", player.GetComponent<PlayerMotor>());
            Set(ece, "hope", refs.Hope);
            Set(ece, "alihanBubble", refs.AlihanBubble);
            Set(ece, "eceBubble", refs.EceBubble);
            Set(ece, "whispers", refs.Whispers);
            Set(ece, "wave", refs.Wave);
            Set(ece, "follow", follow);
            Set(ece, "sceneCamera", refs.Camera);
            Set(ece, "view", KnockView(a, root.transform, refs.SoundWords, top));
            Set(ece, "knockTimes", SoundGenerator.KnockTimes);
            Set(ece, "house", house);
            Set(ece, "darkSprite", a.S("ece_house_dark"));
            Set(ece, "openSprite", a.S("ece_house_open"));
            Set(ece, "roomLight", roomLight);
            Set(ece, "roomGlow", roomGlow);
            Set(ece, "porchLight", porch);
            Set(ece, "doorwayLight", doorway);
            Set(ece, "knock", a.A("door_knock"));
            Set(ece, "stepsInside", a.A("steps_inside"));
            Set(ece, "unlock", a.A("door_unlock"));
            Set(ece, "doorOpens", a.A("door_open"));
            Set(ece, "lies", def.DoorLies);
            Set(ece, "lieClips", def.DoorLies.Select((_, i) => a.A(SoundGenerator.DoorLieName(i))).ToArray());
            return door.transform;
        }

        /// <summary>What makes the door stand out and answer to a knock (see DoorKnockView). Its origin is the middle of the door.</summary>
        static DoorKnockView KnockView(GameAssets a, Transform house, SoundWords words, int top)
        {
            var root = new GameObject("Knock View");
            root.transform.SetParent(house, false);
            root.transform.localPosition = new Vector3(0f, -1.625f, 0f);   // where ArtGenerator.EceHouse draws the door
            SpriteRenderer door = PrefabFactory.SpriteChild(a, root, "Door", "ece_door", true, -44);
            SpriteRenderer frame = PrefabFactory.SpriteChild(a, root, "Frame", "door_frame_glow", false, 1002);
            SpriteRenderer hand = PrefabFactory.SpriteChild(a, root, "Hand", "icon_knock", false, 1003, new Vector3(1.35f, 0.1f, 0f));
            hand.transform.localScale = Vector3.one * 1.3f;
            var rings = new SpriteRenderer[3];
            for (int i = 0; i < rings.Length; i++) rings[i] = PrefabFactory.SpriteChild(a, root, "Ring " + i, "particle_ring", false, 1002);
            foreach (SpriteRenderer sr in rings.Concat(new[] { frame, hand })) sr.sortingLayerID = top;   // above the darkness

            var view = root.AddComponent<DoorKnockView>();
            Set(view, "door", door);
            Set(view, "frame", frame);
            Set(view, "hand", hand);
            Set(view, "rings", rings);
            Set(view, "words", words);
            return view;
        }

        /// <summary>The look and sound of the despair wave.</summary>
        static void WaveView(GameAssets a, DespairWave wave, Transform player, Camera cam, DespairWhispers whispers)
        {
            int top = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "Despair Wave View";
            Object.DestroyImmediate(quad.GetComponent<Collider>());
            var renderer = quad.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = a.WaveMaterial;
            renderer.sortingLayerID = top;
            renderer.sortingOrder = 1002;   // over the circle of view, under the attack warnings

            var inside = new GameObject("In The Smoke");   // not a child of the quad: that one is stretched
            SpriteRenderer InSmoke(string name, string sprite, int order)
            {
                SpriteRenderer sr = PrefabFactory.SpriteChild(a, inside, name, sprite, false, order);
                sr.sortingLayerID = top;
                return sr;
            }
            var eyes = new SpriteRenderer[16];
            for (int i = 0; i < eyes.Length; i++) eyes[i] = InSmoke("Eyes " + i, "whisper_eyes", 1003);
            SpriteRenderer face = InSmoke("Face", "wave_face", 1004);

            AudioSource Source(string clip, bool loop)
            {
                var source = quad.AddComponent<AudioSource>();
                source.clip = a.A(clip);
                source.loop = loop;
                source.playOnAwake = false;
                source.volume = 0f;
                return source;
            }

            var view = quad.AddComponent<DespairWaveView>();
            Set(view, "wave", wave);
            Set(view, "player", player);
            Set(view, "targetCamera", cam);
            Set(view, "face", face);
            Set(view, "eyes", eyes);
            Set(view, "stinger", Source("wave_rise", false));
            Set(view, "roar", Source("wave_roar", true));
            Set(view, "chorus", Source("wave_voices", true));
            Set(view, "riseClip", a.A("wave_rise"));
            Set(view, "hitClip", a.A("wave_hit"));
            Set(view, "whispers", whispers);
            Set(view, "voiceLines", SoundGenerator.WaveLines);
            Set(view, "voiceClips", SoundGenerator.WaveLines.Select((_, i) => a.A(SoundGenerator.WaveLineName(i))).ToArray());
            Set(view, "insideLines", SoundGenerator.WaveInsideLines);
            Set(view, "insideClips", SoundGenerator.WaveInsideLines.Select((_, i) => a.A(SoundGenerator.WaveInsideName(i))).ToArray());
        }

        /// <summary>
        /// One piece of def.Decor, in cell coordinates (x, y = its top-left cell):
        ///  Wall  - a picture or sign on the wall tiles, drawn over them.
        ///  Prop  - furniture: a collider on the Obstacles layer, so the player bumps into it and PathGrid
        ///          (which tests that layer when it builds its grid) marks those cells blocked for the shadows.
        ///  Floor - a rug, court lines, stairs: drawn on the floor, under everyone and everything.
        /// </summary>
        static void Decor(GameAssets a, Transform parent, (string sprite, int x, int y, int w, int h, DecorKind kind) d)
        {
            bool solid = d.kind == DecorKind.Prop;
            var go = new GameObject($"{d.kind} - {d.sprite}") { layer = Layer(solid ? "Obstacles" : "Default") };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(d.x + d.w * 0.5f, -d.y + 1f - d.h * 0.5f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = a.S(d.sprite);
            sr.sharedMaterial = a.SpriteLit;
            sr.sortingOrder = d.kind == DecorKind.Floor ? -80 : -45;   // floor -100 < rugs -80 < walls -50 < decor -45 < player
            if (solid) go.AddComponent<BoxCollider2D>().size = new Vector2(d.w - 0.04f, d.h - 0.04f);
        }

        /// <summary>
        /// An emergency-exit arrow glowing on the floor. It shows the way by itself, so no text has to. The faint glow
        /// is above the darkness: it catches the eye from far away, the arrow is read up close. It is only a picture
        /// and a weak light: unlike a lamp it neither gives hope nor keeps the shadows away.
        /// </summary>
        static void GuideLight(GameAssets a, Transform parent, int x, int y, Way way)
        {
            var arrow = new GameObject($"Guide Light {x},{y}").AddComponent<SpriteRenderer>();
            arrow.transform.SetParent(parent, false);
            arrow.transform.position = WorldOf((x, y));
            float angle = way == Way.Right ? 0f : way == Way.Up ? 90f : way == Way.Left ? 180f : -90f;   // drawn pointing right
            arrow.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            arrow.sprite = a.S("guide_arrow_floor");
            arrow.sharedMaterial = a.SpriteUnlit;    // it glows in the dark
            arrow.sortingOrder = -75;                // on the floor, over the rugs
            var green = new Color(0.3f, 1f, 0.55f);
            PrefabFactory.PointLight(arrow.gameObject, "Light", green, 0.5f, 2f, 0.2f);
            int top = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            Glow(a, arrow.transform, "Glow", Vector3.zero, 1.5f, new Color(green.r, green.g, green.b, 0.3f), top, 1001);
        }

        static void StaticProp(GameAssets a, Transform parent, string name, (int x, int y) c, string sprite, string layer, float size)
        {
            var go = new GameObject(name) { layer = Layer(layer) };
            go.transform.SetParent(parent, false);
            go.transform.position = WorldOf(c);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = a.S(sprite);
            sr.sharedMaterial = a.SpriteLit;
            go.AddComponent<BoxCollider2D>().size = new Vector2(size, size);
        }

        /// <summary>Alihan's bed: 1x2 tiles, its top at cell c. Solid, so you walk around it.</summary>
        static SpriteRenderer Bed(GameAssets a, Transform parent, (int x, int y) c)
        {
            var go = new GameObject("Bed") { layer = Layer("Obstacles") };
            go.transform.SetParent(parent, false);
            go.transform.position = WorldOf(c) + new Vector3(0f, -0.5f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = a.S("bed");
            sr.sharedMaterial = a.SpriteLit;
            sr.sortingOrder = -10; // under the player standing next to it
            go.AddComponent<BoxCollider2D>().size = new Vector2(0.85f, 1.8f);
            return sr;
        }

        /// <summary>
        /// The playable nightmare the game opens with (the night of the accident): Kuzgun with Ece on the
        /// back at 'G' on the walled-off road (':' floor), the player starting at 'N', rain, the car that
        /// comes out of the dark, and the NightmarePrologue that runs it all.
        /// </summary>
        static void BuildNightmare(GameAssets a, LevelDefinition def, LevelLayout map, GameObject player,
                                   UIFactory.GameRefs refs, CameraFollow2D follow, Light2D global, LevelIntro intro, SpriteRenderer bed)
        {
            int top = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            var root = new GameObject("Nightmare");
            var start = new GameObject("Dream Start").transform;
            start.SetParent(root.transform, false);
            start.position = WorldOf(map.Find('N')[0]);

            // Kuzgun, engine running, headlight on, Ece on the back seat.
            var bike = new GameObject("Kuzgun");
            bike.transform.SetParent(root.transform, false);
            bike.transform.position = WorldOf(map.Find('G')[0]);
            bike.transform.localScale = Vector3.one * 1.15f; // a little bigger than Alihan, like a real motorbike
            var body = bike.AddComponent<SpriteRenderer>();
            body.sprite = a.S("kuzgun");
            body.sharedMaterial = a.SpriteLit;
            var lampOffset = new Vector3(0.7f, 0.13f, 0f);
            Light2D headlight = PrefabFactory.PointLight(bike, "Headlight", new Color(1f, 0.9f, 0.65f), 1.5f, 4.2f, 0.4f, lampOffset);
            SpriteRenderer glow = Glow(a, bike.transform, "Headlight Glow", lampOffset, 1.6f, new Color(1f, 0.9f, 0.6f, 0.6f), top, 1001);
            // Ece on the back seat: her own object, so the crash can throw her off.
            var ece = new GameObject("Ece").AddComponent<SpriteRenderer>();
            ece.transform.SetParent(bike.transform, false);
            ece.sprite = a.S("ece_riding");
            ece.sharedMaterial = a.SpriteLit;
            ece.sortingOrder = body.sortingOrder + 1;
            // Her sprite is drawn on the bike's canvas; scaled down she is a seated person next to the bike,
            // and moved a little to the left so she still sits on the back seat.
            ece.transform.localScale = Vector3.one * 0.75f;
            ece.transform.localPosition = new Vector3(-0.125f, 0f, 0f);
            // Alihan of that night on the front seat: the player watches himself ride into the crash.
            var rider = new GameObject("Alihan (that night)").AddComponent<SpriteRenderer>();
            rider.transform.SetParent(bike.transform, false);
            rider.sprite = a.S("alihan_riding");
            rider.sharedMaterial = a.SpriteLit;
            rider.sortingOrder = body.sortingOrder + 2;
            rider.transform.localScale = Vector3.one * 0.75f;
            var eyes = new GameObject("Eyes").AddComponent<SpriteRenderer>();
            eyes.transform.SetParent(ece.transform, false);
            eyes.sprite = a.S("ece_eyes");
            eyes.sharedMaterial = a.SpriteUnlit;
            eyes.sortingLayerID = top;
            eyes.sortingOrder = 1001;
            eyes.enabled = false;
            var engine = bike.AddComponent<AudioSource>();
            engine.clip = a.A("motor_idle");
            engine.loop = true;
            engine.playOnAwake = false;
            engine.volume = 0f;
            ParticleSystem sparks = Sparks(a, bike.transform, top);

            // Skid marks the bike leaves when the brakes lock (shown during the crash).
            var skid = new GameObject("Dream Skid Marks").AddComponent<SpriteRenderer>();
            skid.transform.SetParent(root.transform, false);
            skid.sprite = a.S("skid_marks");
            skid.sharedMaterial = a.SpriteLit;
            skid.sortingOrder = -90;
            skid.enabled = false;

            DreamCar car = Car(a, root.transform, top);

            // The side road's middle line is on the right edge of its '|' cells; the car comes down the
            // left (southbound) lane, half a road-width left of the line.
            float carX = map.Find('|')[0].x;
            float roadEnd = map.Find(':').Max(c => c.x) - 1 + 0.5f;
            StreetLights(a, map, root.transform);
            ParticleSystem rain = Rain(a, follow.transform, top);
            var rainSound = rain.gameObject.AddComponent<AudioSource>();
            rainSound.clip = a.A("rain_loop");
            rainSound.loop = true;
            rainSound.playOnAwake = false;
            NightmareTexts text = def.Nightmare;

            var dreamBike = bike.AddComponent<DreamBike>();
            Set(dreamBike, "ece", ece);
            Set(dreamBike, "rider", rider);
            Set(dreamBike, "eceShadow", a.S("ece_shadow"));
            Set(dreamBike, "shadowEyes", eyes);
            Set(dreamBike, "headlight", headlight);
            Set(dreamBike, "headlightGlow", glow);
            Set(dreamBike, "engine", engine);
            Set(dreamBike, "sparks", sparks);

            var stage = root.AddComponent<NightmareStage>();
            Set(stage, "player", player.GetComponent<PlayerMotor>());
            Set(stage, "playerSprite", player.transform.Find("Sprite").GetComponent<SpriteRenderer>());
            Set(stage, "hope", refs.Hope);
            Set(stage, "cameraFollow", follow);
            Set(stage, "vision", Object.FindFirstObjectByType<DespairVision>());
            Set(stage, "globalLight", global);
            Set(stage, "screenFlash", refs.ScreenFlash);
            Set(stage, "rain", rain);
            Set(stage, "rainSound", rainSound);
            Set(stage, "whispers", refs.Whispers);
            Set(stage, "alihanBubble", refs.AlihanBubble);
            Set(stage, "eceBubble", refs.EceBubble);
            Set(stage, "ece", ece.transform);
            Set(stage, "crashX", carX - 1.2f);

            var shadows = root.AddComponent<NightmareShadows>();
            Set(shadows, "frames", new[] { a.S("whisper_0"), a.S("whisper_1"), a.S("whisper_2") });
            Set(shadows, "eyesSprite", a.S("whisper_eyes"));
            Set(shadows, "litMaterial", a.SpriteLit);
            Set(shadows, "unlitMaterial", a.SpriteUnlit);

            // The four scenes, in order.
            T Scene<T>() where T : NightmareScene
            {
                var scene = root.AddComponent<T>();
                Set(scene, "stage", stage);
                Set(scene, "bike", dreamBike);
                Set(scene, "car", car);
                return scene;
            }

            var dream = Scene<NightmareDream>();
            Set(dream, "dreamStart", start);
            Set(dream, "seesKuzgun", text.SeesKuzgun);
            Set(dream, "seesEce", text.SeesEce);
            Set(dream, "slipsAway", text.SlipsAway);
            Set(dream, "eceCalls", text.EceCalls);
            Set(dream, "music", a.A("music_nightmare"));

            var crash = Scene<NightmareCrash>();
            Set(crash, "carX", carX);
            Set(crash, "roadEndX", roadEnd);
            Set(crash, "skidMarks", skid);
            Set(crash, "eceWarns", text.EceWarns);
            Set(crash, "engineRev", a.A("engine_rev"));
            Set(crash, "horn", a.A("car_horn"));
            Set(crash, "brakes", a.A("tire_screech"));
            Set(crash, "crash", a.A("crash"));
            Set(crash, "scrape", a.A("metal_scrape"));
            Set(crash, "thud", a.A("body_thud"));
            Set(crash, "engineDies", a.A("engine_die"));

            var collapse = Scene<NightmareCollapse>();
            Set(collapse, "shadows", shadows);
            Set(collapse, "callsEce", text.CallsEce);
            Set(collapse, "shadowVoice", a.A("voice_nightmare"));
            Set(collapse, "shadowWords", text.ShadowVoice);
            Set(collapse, "guiltLines", text.GuiltLines);
            Set(collapse, "guiltClips", text.GuiltLines.Select((_, i) => a.A(SoundGenerator.GuiltName(i))).ToArray());
            Set(collapse, "denial", text.Denial);
            Set(collapse, "sting", a.A("nightmare_sting"));

            var wake = Scene<NightmareWake>();
            Set(wake, "shadows", shadows);
            Set(wake, "skidMarks", skid);
            Set(wake, "bed", bed);
            Set(wake, "bedSleeping", a.S("bed_sleeping"));
            Set(wake, "bedEmpty", a.S("bed"));
            Set(wake, "levelMusic", a.A("music_night"));
            Set(wake, "wakeGasp", a.A("wake_gasp"));
            Set(wake, "story", refs.Collection);
            Set(wake, "wakeLine", text.WakeLine);

            var prologue = root.AddComponent<NightmarePrologue>();
            Set(prologue, "stage", stage);
            Set(prologue, "dream", dream);
            Set(prologue, "crash", crash);
            Set(prologue, "collapse", collapse);
            Set(prologue, "wake", wake);
            Set(prologue, "input", refs.Input);
            Set(prologue, "wave", refs.Wave);
            Set(prologue, "chapterPages", refs.StoryCard);
            Set(prologue, "levelIntro", intro);
            Set(prologue, "hiddenHud", refs.DreamHiddenHud);
        }

        /// <summary>
        /// The car that hits Kuzgun, seen from above and driving down the screen. Its origin is the front bumper.
        /// The glows are above the darkness; the beam is a cone in front of it.
        /// </summary>
        static DreamCar Car(GameAssets a, Transform parent, int top)
        {
            var root = new GameObject("Dream Car");
            root.transform.SetParent(parent, false);
            var body = new GameObject("Body").AddComponent<SpriteRenderer>();
            body.transform.SetParent(root.transform, false);
            body.sprite = a.S("dream_car");
            body.sharedMaterial = a.SpriteLit;
            body.sortingOrder = -2;    // under Kuzgun and the people it hits, over the road
            body.transform.localPosition = new Vector3(0f, body.sprite.bounds.extents.y, 0f);
            float tail = body.sprite.bounds.size.y - 0.1f;

            var white = new Color(1f, 0.97f, 0.85f, 0f);
            var red = new Color(1f, 0.12f, 0.08f, 0f);
            var headlights = new[]
            {
                Glow(a, root.transform, "Headlight L", new Vector3(-0.6f, 0.1f, 0f), 2.2f, white, top, 1002),
                Glow(a, root.transform, "Headlight R", new Vector3(0.6f, 0.1f, 0f), 2.2f, white, top, 1002),
            };
            var brakeLights = new[]
            {
                Glow(a, root.transform, "Brake Light L", new Vector3(-0.62f, tail, 0f), 1.1f, red, top, 1002),
                Glow(a, root.transform, "Brake Light R", new Vector3(0.62f, tail, 0f), 1.1f, red, top, 1002),
            };
            Light2D beam = PrefabFactory.PointLight(root, "Beam", white, 0f, 8f, 1f, new Vector3(0f, 0.3f, 0f));
            beam.color = new Color(1f, 0.96f, 0.85f);
            beam.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);   // a spot light shines along its own "up"
            beam.pointLightInnerAngle = 50f;
            beam.pointLightOuterAngle = 110f;
            Light2D bodyLight = PrefabFactory.PointLight(root, "Body Light", new Color(0.85f, 0.88f, 1f), 0f, 3.4f, 1f, new Vector3(0f, 1.8f, 0f));

            var car = root.AddComponent<DreamCar>();
            Set(car, "body", body);
            Set(car, "damagedSprite", a.S("dream_car_hit"));
            Set(car, "headlights", headlights);
            Set(car, "brakeLights", brakeLights);
            Set(car, "beam", beam);
            Set(car, "bodyLight", bodyLight);
            return car;
        }

        /// <summary>A soft unlit glow (lamp or headlight), drawn on the top sorting layer.</summary>
        static SpriteRenderer Glow(GameAssets a, Transform parent, string name, Vector3 localPosition, float size, Color color, int layer, int order)
        {
            var glow = new GameObject(name).AddComponent<SpriteRenderer>();
            glow.transform.SetParent(parent, false);
            glow.transform.localPosition = localPosition;
            glow.transform.localScale = Vector3.one * size;
            glow.sprite = a.S("particle_soft");
            glow.color = color;
            glow.sharedMaterial = a.SpriteUnlit;
            glow.sortingLayerID = layer;
            glow.sortingOrder = order;
            return glow;
        }

        /// <summary>
        /// Rain for the nightmare: streaks that fall across the screen (a child of the camera).
        /// Drawn under the darkness (order 900 &lt; 1000), so you only see it near the light.
        /// </summary>
        static ParticleSystem Rain(GameAssets a, Transform camera, int layer)
        {
            var go = new GameObject("Rain");
            go.transform.SetParent(camera, false);
            go.transform.localPosition = new Vector3(0f, 7.5f, 10f);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = 0.95f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.08f);
            main.startColor = new Color(0.75f, 0.8f, 1f, 0.5f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 800;

            var emission = ps.emission;
            emission.rateOverTime = 420f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(28f, 0.5f, 0.1f);

            var velocity = ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(-2.5f);
            velocity.y = new ParticleSystem.MinMaxCurve(-16f);
            velocity.z = new ParticleSystem.MinMaxCurve(0f);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.035f;
            renderer.lengthScale = 2f;
            renderer.sharedMaterial = a.ParticleMaterial;
            renderer.sortingLayerID = layer;
            renderer.sortingOrder = 900;
            return ps;
        }

        /// <summary>
        /// Sparks for the fallen motorbike sliding on the asphalt. They fly backwards (-x) from under the bike
        /// and are drawn above the darkness (top layer), so they light up the dark like real sparks.
        /// DreamBike turns the emission on and off.
        /// </summary>
        static ParticleSystem Sparks(GameAssets a, Transform bike, int layer)
        {
            var go = new GameObject("Sparks");
            go.transform.SetParent(bike, false);
            go.transform.localPosition = new Vector3(0f, -0.55f, 0f);
            go.transform.localRotation = Quaternion.Euler(0f, -90f, 0f); // the cone points to -x
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.11f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.6f, 0.2f), new Color(1f, 0.95f, 0.6f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 400;

            var emission = ps.emission;
            emission.rateOverTime = 160f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;
            shape.radius = 0.2f;

            var fade = ps.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(1f, 0.4f, 0.1f), 1f) },
                             new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.06f;
            renderer.lengthScale = 1.5f;
            renderer.sharedMaterial = a.ParticleMaterial;
            renderer.sortingLayerID = layer;
            renderer.sortingOrder = 1001;
            return ps;
        }

        /// <summary>The crossroads of the accident: skid marks, flowers someone left, and a thought, once.</summary>
        static void AccidentSite(GameAssets a, Transform parent, (int x, int y) c, LevelDefinition def, CollectionTracker story, DespairWhispers whispers)
        {
            var root = new GameObject("Accident Crossroads") { layer = Layer("Triggers") };
            root.transform.SetParent(parent, false);
            root.transform.position = WorldOf(c);

            var marks = new GameObject("Skid Marks").AddComponent<SpriteRenderer>();
            marks.transform.SetParent(root.transform, false);
            marks.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            marks.sprite = a.S("skid_marks");
            marks.sharedMaterial = a.SpriteLit;
            marks.sortingOrder = -90; // on the floor

            // Ece's flowers and three candles, on the corner of the sidewalk by the lamp post (two cells right and
            // two down from the middle of the crossing): fresh ones, every month.
            var flowers = new GameObject("Flowers").AddComponent<SpriteRenderer>();
            flowers.transform.SetParent(root.transform, false);
            flowers.transform.localPosition = new Vector3(2.0f, -1.95f, 0f);
            flowers.sprite = a.S("flowers");
            flowers.sharedMaterial = a.SpriteLit;
            flowers.sortingOrder = -78;
            var candles = new GameObject("Candles").AddComponent<SpriteRenderer>();
            candles.transform.SetParent(root.transform, false);
            candles.transform.localPosition = new Vector3(1.3f, -2.1f, 0f);
            candles.sprite = a.S("candles");
            candles.sharedMaterial = a.SpriteLit;
            candles.sortingOrder = -78;
            PrefabFactory.PointLight(candles.gameObject, "Candle Light", new Color(1f, 0.55f, 0.3f), 0.8f, 1.8f, 0.2f, new Vector3(0f, 0.1f, 0f));

            var col = root.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(3f, 3f);
            var trigger = root.AddComponent<StoryTrigger>();
            Set(trigger, "text", def.AccidentLine);
            Set(trigger, "story", story);
            if (!string.IsNullOrEmpty(def.AccidentReply))
            {
                Set(trigger, "voiceReply", def.AccidentReply);
                Set(trigger, "voiceReplyClip", a.A(SoundGenerator.AccidentReplyName(def)));
                Set(trigger, "whispers", whispers);
            }
        }

        static void Hint(Transform parent, (int x, int y) c, string text, HintPanel panel)
        {
            var go = new GameObject("Hint " + text.Substring(0, Mathf.Min(14, text.Length))) { layer = Layer("Triggers") };
            go.transform.SetParent(parent, false);
            go.transform.position = WorldOf(c);
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(3f, 3f);
            var hint = go.AddComponent<TutorialHint>();
            Set(hint, "text", text);
            Set(hint, "panel", panel);
        }

        /// <summary>A friendly person from the level data: who they are, what they say, where they walk.</summary>
        static void Person(GameAssets a, Transform parent, NpcSpawn n, PlayerRefs p, SpeechBubble bubble)
        {
            var brain = Spawn(a.Prefabs[n.Prefab], WorldOf(n.Cell), parent).GetComponent<NpcBrain>();
            Set(brain, "displayName", n.Name);
            Set(brain, "talkPrompt", n.Prompt);
            Set(brain, "lines", n.Lines);
            Set(brain, "repeatLine", n.Repeat);
            Set(brain, "alarmLine", n.Alarm);
            Set(brain, "hopeGift", n.Gift);
            Set(brain, "route", n.Route.Select(r => (Vector2)WorldOf(r)).ToArray());
            Set(brain, "followsAfterTalk", n.Follows);
            Set(brain, "hasGoal", n.Goal.HasValue);
            if (n.Goal.HasValue) Set(brain, "goal", (Vector2)WorldOf(n.Goal.Value));
            Set(brain, "arrivalLine", n.Arrival);
            Set(brain, "player", p.Transform);
            Set(brain, "playerHope", p.Hope);
            Set(brain, "bubble", bubble);
        }

        static void Enemy(GameAssets a, Transform parent, EnemySpawn e, PlayerRefs p, DespairWhispers whispers)
        {
            string prefab = e.Type == 'A' ? "Weight" : e.Type == 'Y' ? "Lie" : "Whisper";
            GameObject go = Spawn(a.Prefabs[prefab], WorldOf(e.Cell), parent);
            if (go.TryGetComponent(out LieBrain lie)) Set(lie, "whispers", whispers);
            var brain = go.GetComponent<EnemyBrain>();
            Set(brain, "player", p.Transform);
            Set(brain, "playerHope", p.Hope);
            Set(brain, "playerLight", p.Light);
            Set(brain, "playerMotor", p.Motor);
            Set(brain, "playerStatus", p.Status);
            Set(brain, "patrolPoints", e.Route.Select(r => (Vector2)WorldOf(r)).ToArray());
        }
    }
}
