using System.Linq;
using Hopeless.AI;
using Hopeless.AI.Lie;
using Hopeless.AI.Npc;
using Hopeless.AI.Weight;
using Hopeless.AI.Whisper;
using Hopeless.Audio;
using Hopeless.Feedback;
using Hopeless.Hope;
using Hopeless.Pathfinding;
using Hopeless.Player;
using Hopeless.World;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static Hopeless.EditorTools.EditorUtil;

namespace Hopeless.EditorTools
{
    /// <summary>Builds the reusable prefabs (player, enemies, lamp, door...). Scene-specific references are wired later.</summary>
    public static class PrefabFactory
    {
        const string Folder = Root + "/Prefabs";

        static readonly Color Warm = new Color(1f, 0.84f, 0.58f);
        static readonly Color Gold = new Color(1f, 0.86f, 0.45f);
        static readonly Color Purple = new Color(0.55f, 0.35f, 0.95f);

        public static void CreateAll(GameAssets a)
        {
            a.Prefabs["FX_Collect"] = SavePrefab(BurstFx(a, "FX_Collect", Gold, 24, 3f, 0.6f, true), Folder + "/FX/FX_Collect.prefab");
            a.Prefabs["FX_Impact"] = SavePrefab(BurstFx(a, "FX_Impact", Purple, 16, 2.5f, 0.45f, true), Folder + "/FX/FX_Impact.prefab");
            a.Prefabs["HopeSpark"] = SavePrefab(Spark(a), Folder + "/World/HopeSpark.prefab");
            a.Prefabs["DarkThought"] = SavePrefab(DarkThought(a), Folder + "/Enemies/DarkThought.prefab");
            a.Prefabs["Player"] = SavePrefab(Player(a), Folder + "/Player.prefab");
            a.Prefabs["Lie"] = SavePrefab(Lie(a), Folder + "/Enemies/Lie.prefab");
            a.Prefabs["Whisper"] = SavePrefab(Whisper(a), Folder + "/Enemies/Whisper.prefab");
            a.Prefabs["Weight"] = SavePrefab(Weight(a), Folder + "/Enemies/Weight.prefab");
            // the friendly people: same body, their own look, voice and behaviour asset
            a.Prefabs["Nermin"] = SavePrefab(Npc(a, "Nermin", "npc_nermin", a.CivilianConfig, "npc_talk_high"), Folder + "/Npc/Nermin.prefab");
            a.Prefabs["Salih"] = SavePrefab(Npc(a, "Salih", "npc_salih", a.GuardConfig, "npc_talk_low", lamp: true), Folder + "/Npc/Salih.prefab");
            a.Prefabs["Elif"] = SavePrefab(Npc(a, "Elif", "npc_elif", a.CivilianConfig, "npc_talk_high"), Folder + "/Npc/Elif.prefab");
            a.Prefabs["Gul"] = SavePrefab(Npc(a, "Gul", "npc_gul", a.CivilianConfig, "npc_talk_high"), Folder + "/Npc/Gul.prefab");
            a.Prefabs["Deniz"] = SavePrefab(Npc(a, "Deniz", "npc_deniz", a.ChildConfig, "npc_talk_child", scale: 0.8f), Folder + "/Npc/Deniz.prefab");
            a.Prefabs["Kemal"] = SavePrefab(Npc(a, "Kemal", "npc_kemal", a.CivilianConfig, "npc_talk_low"), Folder + "/Npc/Kemal.prefab");
            a.Prefabs["Karabas"] = SavePrefab(Npc(a, "Karabas", "dog", a.DogConfig, "dog_bark"), Folder + "/Npc/Karabas.prefab");
            a.Prefabs["Lamp"] = SavePrefab(Lamp(a), Folder + "/World/Lamp.prefab");
            a.Prefabs["Door"] = SavePrefab(Door(a), Folder + "/World/Door.prefab");
            a.Prefabs["Box"] = SavePrefab(Box(a), Folder + "/World/Box.prefab");
            a.Prefabs["Memory"] = SavePrefab(PickupPrefab(a, "Memory", PickupKind.Memory, "memory_photo", 15f, "pickup_memory"), Folder + "/World/Memory.prefab");
            a.Prefabs["Message"] = SavePrefab(PickupPrefab(a, "Message", PickupKind.Message, "message_phone", 25f, "pickup_message"), Folder + "/World/Message.prefab");
            a.Prefabs["Cat"] = SavePrefab(Cat(a), Folder + "/World/Cat.prefab");
            a.Prefabs["Exit"] = SavePrefab(Exit(a), Folder + "/World/Exit.prefab");
        }

        // ---------------- shared helpers ----------------

        public static SpriteRenderer SpriteChild(GameAssets a, GameObject parent, string name, string sprite, bool lit, int order, Vector3 pos = default)
        {
            GameObject go = Child(parent, name, pos);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = a.S(sprite);
            sr.sharedMaterial = lit ? a.SpriteLit : a.SpriteUnlit;
            sr.sortingOrder = order;
            return sr;
        }

        public static Light2D PointLight(GameObject parent, string name, Color color, float intensity, float outer, float inner, Vector3 pos = default)
        {
            GameObject go = Child(parent, name, pos);
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.pointLightOuterRadius = outer;
            light.pointLightInnerRadius = inner;
            light.falloffIntensity = 0.6f;
            light.shadowsEnabled = false;
            light.targetSortingLayers = SortingLayer.layers.Select(l => l.id).ToArray();
            return light;
        }

        static LoopingSoundEmitter LoopSound(GameObject go, AudioClip clip, float volume, float distance)
        {
            go.AddComponent<AudioSource>();
            var emitter = go.AddComponent<LoopingSoundEmitter>();
            Set(emitter, "clip", clip);
            Set(emitter, "volume", volume);
            Set(emitter, "audibleDistance", distance);
            return emitter;
        }

        static Rigidbody2D Body(GameObject go, RigidbodyType2D type = RigidbodyType2D.Dynamic)
        {
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = type;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            return rb;
        }

        static ParticleSystem Particles(GameAssets a, GameObject parent, string name, Color color, int burst, float speed, float lifetime, float size = 0.18f)
        {
            GameObject go = parent != null ? Child(parent, name) : new GameObject(name);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 0.5f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = burst * 2;
            main.gravityModifier = 0f;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burst) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.15f;

            var col = ps.colorOverLifetime;
            col.enabled = true;
            col.color = Gradient((0f, color), (1f, new Color(color.r, color.g, color.b, 0f)));

            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, Curve(0f, 1f, 1f, 0.2f));

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = a.ParticleMaterial;
            renderer.sortingOrder = 20;
            return ps;
        }

        static GameObject BurstFx(GameAssets a, string name, Color color, int burst, float speed, float lifetime, bool autoPlay)
        {
            ParticleSystem ps = Particles(a, null, name, color, burst, speed, lifetime, 0.22f);
            var main = ps.main;
            main.playOnAwake = autoPlay;
            main.stopAction = ParticleSystemStopAction.Destroy;
            return ps.gameObject;
        }

        // ---------------- player ----------------

        static GameObject Player(GameAssets a)
        {
            var root = new GameObject("Player") { layer = Layer("Player"), tag = "Player" };
            Rigidbody2D rb = Body(root);
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var col = root.AddComponent<CircleCollider2D>();
            col.radius = 0.26f;
            col.offset = new Vector2(0f, -0.12f);
            root.AddComponent<SortingGroup>();

            SpriteRenderer sprite = SpriteChild(a, root, "Sprite", "player_idle_0", true, 0, new Vector3(0f, 0.2f, 0f));
            var animator = sprite.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = a.PlayerAnimator;

            Light2D light = PointLight(root, "Hope Light", Warm, 1.1f, 4f, 1f, new Vector3(0f, 0.2f, 0f));

            GameObject trailGo = Child(root, "Dash Trail");
            var trail = trailGo.AddComponent<TrailRenderer>();
            trail.time = 0.18f;
            trail.widthMultiplier = 0.45f;
            trail.widthCurve = Curve(0f, 1f, 1f, 0f);
            trail.colorGradient = Gradient((0f, new Color(1f, 0.85f, 0.5f, 0.8f)), (1f, new Color(1f, 0.85f, 0.5f, 0f)));
            trail.sharedMaterial = a.ParticleMaterial;
            trail.sortingOrder = -1;
            trail.emitting = false;

            ParticleSystem flareFx = Particles(a, root, "Flare FX", Gold, 48, 7f, 0.55f, 0.25f);
            ParticleSystem hitFx = Particles(a, root, "Hit FX", Purple, 16, 3f, 0.4f);
            ParticleSystem gainFx = Particles(a, root, "Gain FX", Gold, 14, 1.5f, 0.8f);

            var input = root.AddComponent<PlayerInputReader>();
            Set(input, "actions", a.InputActions);

            var hope = root.AddComponent<HopeSystem>();
            Set(hope, "config", a.HopeConfig);

            var status = root.AddComponent<PlayerStatusEffects>();

            var dim = root.AddComponent<PlayerDim>();
            Set(dim, "input", input);
            Set(dim, "hope", hope);

            var motor = root.AddComponent<PlayerMotor>();
            Set(motor, "config", a.MovementConfig);
            Set(motor, "input", input);
            Set(motor, "hope", hope);
            Set(motor, "status", status);
            Set(motor, "dim", dim);
            Set(motor, "dashTrail", trail);

            var playerLight = root.AddComponent<PlayerLight>();
            Set(playerLight, "light2D", light);
            Set(playerLight, "hope", hope);
            Set(playerLight, "dim", dim);

            var flare = root.AddComponent<PlayerFlare>();
            Set(flare, "input", input);
            Set(flare, "hope", hope);
            Set(flare, "playerLight", playerLight);
            Set(flare, "burstParticles", flareFx);
            Set(flare, "flareClip", a.A("flare"));
            Set(flare, "failClip", a.A("flare_fail"));
            Set(flare, "enemyMask", Mask("Enemy"));

            var attack = root.AddComponent<PlayerAttack>();
            Set(attack, "input", input);
            Set(attack, "motor", motor);
            Set(attack, "swingClip", a.A("lamp_swing"));
            Set(attack, "hitClip", a.A("shadow_hit"));
            Set(attack, "targetMask", Mask("Enemy", "Projectile"));
            Set(attack, "blockMask", Mask("Walls", "Doors", "Obstacles"));
            SpriteRenderer slash = SpriteChild(a, root, "Lamp Swing", "slash_arc", false, 4);
            Light2D swingLight = PointLight(root, "Swing Light", Gold, 0f, 2.2f, 0.2f);
            var attackVisuals = root.AddComponent<PlayerAttackVisuals>();
            Set(attackVisuals, "attack", attack);
            Set(attackVisuals, "slash", slash);
            Set(attackVisuals, "flash", swingLight);

            var noise = root.AddComponent<PlayerNoiseEmitter>();
            Set(noise, "motor", motor);
            Set(noise, "dim", dim);
            Set(noise, "footstepClip", a.A("footstep"));

            var interactor = root.AddComponent<PlayerInteractor>();
            Set(interactor, "input", input);
            Set(interactor, "interactableMask", Mask("Interactable"));

            var hit = root.AddComponent<PlayerHitReaction>();
            Set(hit, "hope", hope);
            Set(hit, "spriteRenderer", sprite);
            Set(hit, "hitParticles", hitFx);
            Set(hit, "gainParticles", gainFx);
            Set(hit, "hitClip", a.A("hit"));

            var anim = root.AddComponent<PlayerAnimator>();
            Set(anim, "animator", animator);
            Set(anim, "spriteRenderer", sprite);
            Set(anim, "motor", motor);
            Set(anim, "hitReaction", hit);
            Set(anim, "hope", hope);
            Set(anim, "attack", attack);

            var fall = root.AddComponent<PlayerFall>();
            Set(fall, "motor", motor);
            Set(fall, "hope", hope);
            Set(fall, "spriteRenderer", sprite);
            Set(fall, "fallClip", a.A("fall"));

            return root;
        }

        // ---------------- enemies ----------------

        static GameObject EnemyBase(GameAssets a, string name, float radius, out SpriteRenderer body, out SpriteRenderer eyes, out SpriteRenderer icon,
                                    string bodySprite, string eyeSprite, float iconHeight)
        {
            var root = new GameObject(name) { layer = Layer("Enemy") };
            Body(root);
            root.AddComponent<CircleCollider2D>().radius = radius;
            root.AddComponent<SortingGroup>();

            body = SpriteChild(a, root, "Body", bodySprite, true, 0);
            eyes = SpriteChild(a, root, "Eyes", eyeSprite, false, 1);
            icon = SpriteChild(a, root, "State Icon", "icon_question", false, 5, new Vector3(0f, iconHeight, 0f));
            icon.enabled = false;

            var perception = root.AddComponent<Perception2D>();
            Set(perception, "sightBlockers", Mask("Walls", "Doors"));
            root.AddComponent<GridMover>();
            HealthBar(a, root, root.AddComponent<EnemyHealth>(), iconHeight - 0.18f);
            return root;
        }

        /// <summary>A dark bar with a purple fill over the head, shown for a moment after a hit.</summary>
        static void HealthBar(GameAssets a, GameObject enemy, EnemyHealth health, float height)
        {
            const float width = 0.8f, thickness = 0.1f, pixel = 0.25f;   // ui_white is 4 x 4 px = 0.25 units
            GameObject bar = Child(enemy, "Health Bar", new Vector3(0f, height, 0f));
            SpriteRenderer back = SpriteChild(a, bar, "Back", "ui_white", false, 6);
            back.color = new Color(0f, 0f, 0f, 0.75f);
            back.transform.localScale = new Vector3((width + 0.06f) / pixel, (thickness + 0.06f) / pixel, 1f);
            GameObject fill = Child(bar, "Fill", new Vector3(-width * 0.5f, 0f, 0f));   // the left end: scaling x empties it from the right
            SpriteRenderer front = SpriteChild(a, fill, "Front", "ui_white", false, 7, new Vector3(width * 0.5f, 0f, 0f));
            front.color = new Color(0.86f, 0.42f, 1f);
            front.transform.localScale = new Vector3(width / pixel, thickness / pixel, 1f);
            var component = enemy.AddComponent<EnemyHealthBar>();
            Set(component, "health", health);
            Set(component, "root", bar);
            Set(component, "fill", fill.transform);
        }

        static GameObject Whisper(GameAssets a)
        {
            GameObject root = EnemyBase(a, "Whisper", 0.3f, out var body, out var eyes, out var icon, "whisper_0", "whisper_eyes", 0.8f);
            var flipbook = body.gameObject.AddComponent<SpriteFlipbook>();
            Set(flipbook, "frames", new[] { a.S("whisper_0"), a.S("whisper_1"), a.S("whisper_2") });
            Set(flipbook, "framesPerSecond", 6f);

            LoopingSoundEmitter loop = LoopSound(root, a.A("whisper_loop"), 0.45f, 8f);

            var brain = root.AddComponent<WhisperBrain>();
            Set(brain, "config", a.WhisperConfig);
            Set(brain, "spottedClip", a.A("voice_alihan"));
            Set(brain, "pounceBlockers", Mask("Walls", "Doors", "Obstacles"));
            Set(brain, "hurtClip", a.A("whisper_hurt"));
            Set(brain, "defeatClip", a.A("shadow_defeat"));
            Set(brain, "sparkPrefab", a.Prefabs["HopeSpark"].GetComponent<HopeSpark>());
            ParticleSystem hurt = Particles(a, root, "Hurt FX", Gold, 14, 3f, 0.4f);

            var visuals = root.AddComponent<EnemyVisuals>();
            WireVisuals(a, visuals, brain, body, eyes, icon, loop, root.GetComponent<EnemyHealth>(), hurt);
            Warning(a, root, brain, 1f, a.A("whisper_pounce"));
            return root;
        }

        static GameObject Weight(GameAssets a)
        {
            GameObject root = EnemyBase(a, "Weight", 0.5f, out var body, out var eyes, out var icon, "weight_0", "weight_eye", 1.1f);
            var flipbook = body.gameObject.AddComponent<SpriteFlipbook>();
            Set(flipbook, "frames", new[] { a.S("weight_0"), a.S("weight_1") });
            Set(flipbook, "framesPerSecond", 2.5f);

            LoopingSoundEmitter loop = LoopSound(root, a.A("whisper_loop"), 0.3f, 9f);
            GameObject firePoint = Child(root, "Fire Point", new Vector3(0f, 0.1f, 0f));
            ParticleSystem hurt = Particles(a, root, "Hurt FX", Gold, 18, 3f, 0.5f);

            var health = root.GetComponent<EnemyHealth>();
            var brain = root.AddComponent<WeightBrain>();
            Set(brain, "defeatClip", a.A("shadow_defeat"));
            Set(brain, "sparkPrefab", a.Prefabs["HopeSpark"].GetComponent<HopeSpark>());
            Set(brain, "config", a.WeightConfig);
            Set(brain, "projectilePrefab", a.Prefabs["DarkThought"].GetComponent<DarkThoughtProjectile>());
            Set(brain, "firePoint", firePoint.transform);
            Set(brain, "fireClip", a.A("weight_fire"));
            Set(brain, "hurtClip", a.A("weight_hurt"));
            Set(brain, "alertClip", a.A("weight_alert"));

            var visuals = root.AddComponent<EnemyVisuals>();
            WireVisuals(a, visuals, brain, body, eyes, icon, loop, health, hurt);
            Warning(a, root, brain, 1.4f, null);
            Set(visuals, "bobAmplitude", 0.04f);
            Set(visuals, "bobSpeed", 1.6f);
            return root;
        }

        /// <summary>The Lie: a shadow with a costume. The costume copies the look of the real "Message" pickup.</summary>
        static GameObject Lie(GameAssets a)
        {
            GameObject root = EnemyBase(a, "Lie", 0.3f, out var body, out var eyes, out var icon, "lie_0", "lie_eyes", 0.9f);
            var flipbook = body.gameObject.AddComponent<SpriteFlipbook>();
            Set(flipbook, "frames", new[] { a.S("lie_0"), a.S("lie_1") });
            Set(flipbook, "framesPerSecond", 7f);
            ParticleSystem hurt = Particles(a, root, "Hurt FX", Gold, 16, 3f, 0.4f);

            var brain = root.AddComponent<LieBrain>();
            Set(brain, "config", a.LieConfig);
            Set(brain, "lungeBlockers", Mask("Walls", "Doors", "Obstacles"));
            Set(brain, "revealClip", a.A("lie_reveal"));
            Set(brain, "mockingClip", a.A("voice_lie"));
            Set(brain, "hurtClip", a.A("whisper_hurt"));
            Set(brain, "defeatClip", a.A("shadow_defeat"));
            Set(brain, "sparkPrefab", a.Prefabs["HopeSpark"].GetComponent<HopeSpark>());

            var visuals = root.AddComponent<EnemyVisuals>();
            WireVisuals(a, visuals, brain, body, eyes, icon, null, root.GetComponent<EnemyHealth>(), hurt);
            Warning(a, root, brain, 1.1f, null);   // it has its own reveal sound

            SpriteRenderer phone = SpriteChild(a, root, "Costume", "message_phone", true, 0);
            phone.gameObject.AddComponent<Bobbing>();
            var costume = root.AddComponent<LieVisuals>();
            Set(costume, "brain", brain);
            Set(costume, "body", body);
            Set(costume, "eyes", eyes);
            Set(costume, "phone", phone);
            Set(costume, "glow", PointLight(root, "Glow", Gold, 0.9f, 1.6f, 0.2f));
            Set(costume, "honestGlow", Gold);
            return root;
        }

        /// <summary>The red ring and the "!" before an attack, above the darkness (see AttackWarning).</summary>
        static void Warning(GameAssets a, GameObject enemy, EnemyBrain brain, float height, AudioClip clip)
        {
            GameObject holder = Child(enemy, "Attack Warning", Vector3.zero);
            var group = holder.AddComponent<SortingGroup>();
            group.sortAtRoot = true;   // leave the enemy's own sorting group: this belongs in front of everything
            group.sortingLayerID = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            group.sortingOrder = 1003;
            SpriteRenderer ring = SpriteChild(a, holder, "Ring", "particle_ring", false, 0);
            SpriteRenderer mark = SpriteChild(a, holder, "Mark", "icon_exclamation", false, 1, new Vector3(0f, height, 0f));
            mark.transform.localScale = Vector3.one * 1.5f;
            var warning = holder.AddComponent<AttackWarning>();
            Set(warning, "brain", brain);
            Set(warning, "ring", ring);
            Set(warning, "mark", mark);
            Set(warning, "clip", clip);
        }

        static void WireVisuals(GameAssets a, EnemyVisuals v, EnemyBrain brain, SpriteRenderer body, SpriteRenderer eyes, SpriteRenderer icon,
                                LoopingSoundEmitter loop, EnemyHealth health, ParticleSystem hurt)
        {
            Set(v, "brain", brain);
            Set(v, "body", body);
            Set(v, "eyes", eyes);
            Set(v, "stateIcon", icon);
            Set(v, "questionIcon", a.S("icon_question"));
            Set(v, "exclamationIcon", a.S("icon_exclamation"));
            Set(v, "loopSound", loop);
            Set(v, "health", health);
            Set(v, "hurtParticles", hurt);
        }

        /// <summary>The little light a dissolved shadow leaves behind.</summary>
        static GameObject Spark(GameAssets a)
        {
            var root = new GameObject("HopeSpark");
            SpriteRenderer sprite = SpriteChild(a, root, "Sprite", "particle_soft", false, 15);
            sprite.color = Gold;
            PointLight(root, "Glow", Gold, 0.9f, 1.4f, 0.1f);
            var spark = root.AddComponent<HopeSpark>();
            Set(spark, "sprite", sprite);
            Set(spark, "collectClip", a.A("spark"));
            return root;
        }

        // ---------------- friendly people ----------------

        /// <summary>
        /// A person (or the dog). They stay on the Default layer and simply do not collide with Alihan, the shadows,
        /// projectiles or triggers (excludeLayers), so nobody can block a corridor.
        /// </summary>
        static GameObject Npc(GameAssets a, string name, string look, NpcConfig config, string voice, float scale = 1f, bool lamp = false)
        {
            var root = new GameObject(name);
            Body(root);
            var col = root.AddComponent<CircleCollider2D>();
            col.radius = 0.26f;
            col.excludeLayers = Mask("Player", "Enemy", "Projectile", "Triggers", "Interactable");
            root.AddComponent<SortingGroup>();

            SpriteRenderer body = SpriteChild(a, root, "Body", look + "_idle_0", true, 0, new Vector3(0f, 0.2f * scale, 0f));
            body.transform.localScale = Vector3.one * scale;
            SpriteRenderer icon = SpriteChild(a, root, "Talk Icon", "icon_talk", false, 5, new Vector3(0f, 0.75f + 0.25f * scale, 0f));
            icon.gameObject.AddComponent<Bobbing>();
            PointLight(root, "Warmth", Warm, 0.55f, 2f, 0.3f, new Vector3(0f, 0.2f, 0f));

            // what the E key finds
            GameObject talk = Child(root, "Talk Trigger");
            talk.layer = Layer("Interactable");
            var trigger = talk.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = 0.7f;

            root.AddComponent<GridMover>();
            var senses = root.AddComponent<NpcSenses>();
            Set(senses, "enemyMask", Mask("Enemy"));
            Set(senses, "sightBlockers", Mask("Walls", "Doors"));
            var brain = root.AddComponent<NpcBrain>();
            Set(brain, "config", config);
            Set(brain, "voiceClip", a.A(voice));
            Set(brain, "actClip", a.A(look == "dog" ? "dog_bark" : "shadow_hit"));

            var visuals = root.AddComponent<NpcVisuals>();
            Set(visuals, "brain", brain);
            Set(visuals, "body", body);
            Set(visuals, "talkIcon", icon);
            Set(visuals, "idleFrames", new[] { a.S(look + "_idle_0"), a.S(look + "_idle_1") });
            Set(visuals, "walkFrames", new[] { a.S(look + "_walk_0"), a.S(look + "_walk_1"), a.S(look + "_walk_2"), a.S(look + "_walk_3") });
            if (lamp) Set(visuals, "lamp", PointLight(root, "Hand Lamp", new Color(0.9f, 0.95f, 1f), 1f, 2.6f, 0.3f));
            return root;
        }

        static GameObject DarkThought(GameAssets a)
        {
            var root = new GameObject("DarkThought") { layer = Layer("Projectile") };
            Body(root).collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var col = root.AddComponent<CircleCollider2D>();
            col.radius = 0.16f;
            col.isTrigger = true;

            SpriteChild(a, root, "Sprite", "dark_thought", false, 3);
            PointLight(root, "Glow", Purple, 0.7f, 1.3f, 0.1f);

            var trail = root.AddComponent<TrailRenderer>();
            trail.time = 0.25f;
            trail.widthMultiplier = 0.25f;
            trail.widthCurve = Curve(0f, 1f, 1f, 0f);
            trail.colorGradient = Gradient((0f, new Color(0.45f, 0.25f, 0.8f, 0.7f)), (1f, new Color(0.2f, 0.1f, 0.4f, 0f)));
            trail.sharedMaterial = a.ParticleMaterial;
            trail.sortingOrder = 2;

            var projectile = root.AddComponent<DarkThoughtProjectile>();
            Set(projectile, "wallMask", Mask("Walls", "Doors"));
            Set(projectile, "impactPrefab", a.Prefabs["FX_Impact"].GetComponent<ParticleSystem>());
            return root;
        }

        // ---------------- world ----------------

        static GameObject Lamp(GameAssets a)
        {
            var root = new GameObject("Lamp") { layer = Layer("Interactable") };
            var trigger = root.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = 0.8f;

            SpriteRenderer sprite = SpriteChild(a, root, "Sprite", "lamp_off", true, 0);
            Light2D light = PointLight(root, "Light", Warm, 1.4f, 4f, 1.2f, new Vector3(0f, 0.35f, 0f));

            GameObject regen = Child(root, "Regen Zone");
            regen.layer = Layer("Triggers");
            var regenCol = regen.AddComponent<CircleCollider2D>();
            regenCol.isTrigger = true;
            regenCol.radius = 2.6f;
            var zone = regen.AddComponent<HopeRegenZone>();
            Set(zone, "hopePerSecond", 5f);
            regen.SetActive(false);

            LoopingSoundEmitter hum = LoopSound(root, a.A("lamp_hum"), 0.25f, 5f);
            ParticleSystem sparks = Particles(a, root, "Switch FX", Gold, 20, 2.5f, 0.7f);

            var lamp = root.AddComponent<World.Lamp>();
            Set(lamp, "lampLight", light);
            Set(lamp, "spriteRenderer", sprite);
            Set(lamp, "offSprite", a.S("lamp_off"));
            Set(lamp, "onSprite", a.S("lamp_on"));
            Set(lamp, "regenZone", regen);
            Set(lamp, "hum", hum);
            Set(lamp, "switchOnParticles", sparks);
            Set(lamp, "switchOnClip", a.A("lamp_on"));
            return root;
        }

        static GameObject Door(GameAssets a)
        {
            var root = new GameObject("Door") { layer = Layer("Doors") };
            var body = root.AddComponent<BoxCollider2D>();
            body.size = Vector2.one;
            var obstacle = root.AddComponent<DynamicObstacle>();
            var sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = a.S("door_closed");
            sr.sharedMaterial = a.SpriteLit;
            sr.sortingOrder = -40;

            GameObject interact = Child(root, "Interact Trigger");
            interact.layer = Layer("Interactable");
            var trigger = interact.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = 1f;

            var door = root.AddComponent<World.Door>();
            Set(door, "blockingCollider", body);
            Set(door, "obstacle", obstacle);
            Set(door, "spriteRenderer", sr);
            Set(door, "closedSprite", a.S("door_closed"));
            Set(door, "openSprite", a.S("door_open"));
            Set(door, "openClip", a.A("door_open"));
            Set(door, "lockedClip", a.A("door_locked"));
            return root;
        }

        static GameObject Box(GameAssets a)
        {
            var root = new GameObject("Box");
            Rigidbody2D rb = Body(root);
            rb.mass = 4f;
            rb.linearDamping = 10f;
            root.AddComponent<BoxCollider2D>().size = new Vector2(0.86f, 0.86f);
            root.AddComponent<DynamicObstacle>();
            var sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = a.S("crate");
            sr.sharedMaterial = a.SpriteLit;
            return root;
        }

        static GameObject PickupPrefab(GameAssets a, string name, PickupKind kind, string sprite, float hope, string clip)
        {
            var root = new GameObject(name) { layer = Layer("Triggers") };
            var col = root.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;
            SpriteRenderer sr = SpriteChild(a, root, "Sprite", sprite, true, 0);
            sr.gameObject.AddComponent<Bobbing>();
            PointLight(root, "Glow", Gold, 0.9f, 1.6f, 0.2f);

            var pickup = root.AddComponent<Pickup>();
            Set(pickup, "kind", kind);
            Set(pickup, "hopeAmount", hope);
            Set(pickup, "collectClip", a.A(clip));
            Set(pickup, "collectEffectPrefab", a.Prefabs["FX_Collect"].GetComponent<ParticleSystem>());
            return root;
        }

        static GameObject Cat(GameAssets a)
        {
            var root = new GameObject("Cat") { layer = Layer("Triggers") };
            var col = root.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 1.5f;
            SpriteRenderer sr = SpriteChild(a, root, "Sprite", "cat_0", true, 0);
            var flipbook = sr.gameObject.AddComponent<SpriteFlipbook>();
            Set(flipbook, "frames", new[] { a.S("cat_0"), a.S("cat_1") });
            Set(flipbook, "framesPerSecond", 1.2f);
            PointLight(root, "Warmth", Warm, 0.5f, 2f, 0.3f);
            LoopingSoundEmitter purr = LoopSound(root, a.A("purr_loop"), 0.35f, 5f);

            var zone = root.AddComponent<HopeRegenZone>();
            Set(zone, "hopePerSecond", 5f);
            Set(zone, "enterClip", a.A("meow"));
            Set(zone, "loop", purr);
            return root;
        }

        static GameObject Exit(GameAssets a)
        {
            var root = new GameObject("Exit") { layer = Layer("Triggers") };
            var col = root.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.9f, 0.9f);
            var sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = a.S("exit_door");
            sr.sharedMaterial = a.SpriteUnlit;
            sr.sortingOrder = -40;
            PointLight(root, "Warm Light", Warm, 1.5f, 3.5f, 0.5f);
            root.AddComponent<ExitZone>();
            return root;
        }
    }
}
