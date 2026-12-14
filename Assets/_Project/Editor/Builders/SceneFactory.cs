using System.Collections.Generic;
using System.Linq;
using Hopeless.AI;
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
                if (map.IsWall(x, y)) { walls.SetTile(TileOf(x, y), a.Tiles[def.Wall]); continue; }
                if (c == ' ') continue;
                string tile = c == 'O' ? def.PitTile : FloorTile(def, map.FloorUnder(x, y));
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
            Set(wave, "warningClip", a.A("weight_alert"));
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

            // ---------- level progress / dawn ----------
            (int x, int y) exitCell = map.Find('E')[0];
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
                Pickup(a, "Message", world, messages[i], collection, def.MessageTexts[i % def.MessageTexts.Length]);

            foreach (var c in map.Find('D'))
            {
                GameObject door = Spawn(a.Prefabs["Door"], WorldOf(c), world);
                var d = door.GetComponent<Door>();
                Set(d, "tracker", collection);
                Set(d, "requiredMemories", def.DoorRequiredMemories);
            }

            GameObject exit = Spawn(a.Prefabs["Exit"], WorldOf(exitCell), world);
            Set(exit.GetComponent<ExitZone>(), "gameState", gameState);
            Set(clock, "exit", exit.transform);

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

            var enemies = new GameObject("Enemies").transform;
            foreach (EnemySpawn e in def.Enemies) Enemy(a, enemies, e, playerRefs);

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

        static string FloorTile(LevelDefinition def, char c) =>
            c == ',' ? def.FloorAlt : c == ';' ? def.FloorGrass : c == ':' ? "floor_void" : def.FloorMain;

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

        static void Pickup(GameAssets a, string prefab, Transform parent, (int x, int y) c, CollectionTracker tracker, string text)
        {
            GameObject go = Spawn(a.Prefabs[prefab], WorldOf(c), parent);
            var pickup = go.GetComponent<Pickup>();
            Set(pickup, "tracker", tracker);
            Set(pickup, "storyText", text);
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
        /// The playable nightmare the game opens with: the grandfather with his lantern at 'G' in the
        /// walled-off hallway (':' floor), the player starting at 'N', and the NightmarePrologue that runs it.
        /// </summary>
        static void BuildNightmare(GameAssets a, LevelDefinition def, LevelLayout map, GameObject player,
                                   UIFactory.GameRefs refs, CameraFollow2D follow, Light2D global, LevelIntro intro, SpriteRenderer bed)
        {
            var root = new GameObject("Nightmare");
            var start = new GameObject("Dream Start").transform;
            start.SetParent(root.transform, false);
            start.position = WorldOf(map.Find('N')[0]);

            var grandpa = new GameObject("Grandfather");
            grandpa.transform.SetParent(root.transform, false);
            grandpa.transform.position = WorldOf(map.Find('G')[0]);
            var body = grandpa.AddComponent<SpriteRenderer>();
            body.sprite = a.S("grandpa");
            body.sharedMaterial = a.SpriteLit;
            Light2D lantern = PrefabFactory.PointLight(grandpa, "Lantern", new Color(1f, 0.72f, 0.38f), 1.4f, 3.8f, 0.4f, new Vector3(0.3f, -0.15f, 0f));

            int top = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            var glow = new GameObject("Lantern Glow").AddComponent<SpriteRenderer>();
            glow.transform.SetParent(grandpa.transform, false);
            glow.transform.localPosition = new Vector3(0.3f, -0.15f, 0f);
            glow.transform.localScale = Vector3.one * 1.6f;
            glow.sprite = a.S("particle_soft");
            glow.color = new Color(1f, 0.75f, 0.4f, 0.55f);
            glow.sharedMaterial = a.SpriteUnlit;
            glow.sortingLayerID = top;
            glow.sortingOrder = 1001; // above the darkness, like a far light in fog

            var eyes = new GameObject("Eyes").AddComponent<SpriteRenderer>();
            eyes.transform.SetParent(grandpa.transform, false);
            eyes.sprite = a.S("grandpa_eyes");
            eyes.sharedMaterial = a.SpriteUnlit;
            eyes.sortingLayerID = top;
            eyes.sortingOrder = 1001;
            eyes.enabled = false;

            float hallwayEnd = map.Find(':').Max(c => c.x) - 1 + 0.5f;
            NightmareScene text = def.Nightmare;
            var prologue = root.AddComponent<NightmarePrologue>();
            Set(prologue, "player", player.GetComponent<PlayerMotor>());
            Set(prologue, "hope", refs.Hope);
            Set(prologue, "input", refs.Input);
            Set(prologue, "playerSprite", player.transform.Find("Sprite").GetComponent<SpriteRenderer>());
            Set(prologue, "cameraFollow", follow);
            Set(prologue, "globalLight", global);
            Set(prologue, "wave", refs.Wave);
            Set(prologue, "story", refs.Collection);
            Set(prologue, "chapterPages", refs.StoryCard);
            Set(prologue, "levelIntro", intro);
            Set(prologue, "hiddenHud", refs.DreamHiddenHud);
            Set(prologue, "screenFlash", refs.ScreenFlash);
            Set(prologue, "dreamStart", start);
            Set(prologue, "grandpa", body);
            Set(prologue, "grandpaShadow", a.S("grandpa_shadow"));
            Set(prologue, "lantern", lantern);
            Set(prologue, "lanternGlow", glow);
            Set(prologue, "grandpaEyes", eyes);
            Set(prologue, "hallwayEndX", hallwayEnd);
            Set(prologue, "shadowFrames", new[] { a.S("whisper_0"), a.S("whisper_1"), a.S("whisper_2") });
            Set(prologue, "shadowEyes", a.S("whisper_eyes"));
            Set(prologue, "litMaterial", a.SpriteLit);
            Set(prologue, "unlitMaterial", a.SpriteUnlit);
            Set(prologue, "bed", bed);
            Set(prologue, "bedSleeping", a.S("bed_sleeping"));
            Set(prologue, "bedEmpty", a.S("bed"));
            Set(prologue, "dreamLines", text.Lines);
            Set(prologue, "wakeLine", text.WakeLine);
            Set(prologue, "dreamMusic", a.A("music_nightmare"));
            Set(prologue, "levelMusic", a.A("music_night"));
            Set(prologue, "grandpaVoice", a.A("voice_grandpa"));
            Set(prologue, "shadowVoice", a.A("voice_nightmare"));
            Set(prologue, "lanternOut", a.A("lantern_out"));
            Set(prologue, "sting", a.A("nightmare_sting"));
            Set(prologue, "wakeGasp", a.A("wake_gasp"));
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

        static void Enemy(GameAssets a, Transform parent, EnemySpawn e, PlayerRefs p)
        {
            GameObject go = Spawn(a.Prefabs[e.Type == 'A' ? "Weight" : "Whisper"], WorldOf(e.Cell), parent);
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
