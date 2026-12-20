using Hopeless.AI.Weight;
using Hopeless.AI.Whisper;
using Hopeless.Hope;
using Hopeless.Pathfinding;
using Hopeless.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace Hopeless.EditorTools
{
    /// <summary>Creates materials, ScriptableObject configs, tiles, the volume profile and the player Animator.</summary>
    public static class AssetFactory
    {
        const string Data = EditorUtil.Root + "/Data";
        const string Gen = EditorUtil.Generated;

        public const string VolumeProfilePath = Gen + "/HopeVolumeProfile.asset";
        public static string TilePath(string name) => $"{Gen}/Tiles/{name}.asset";

        public static void CreateAll(GameAssets a)
        {
            CreateMaterials(a);
            CreateConfigs(a);
            CreateTiles(a);
            CreateVolumeProfile(a);
            CreatePlayerAnimator(a);
            a.InputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(EditorUtil.Root + "/Input/HopelessControls.inputactions");
            AssetDatabase.SaveAssets();
        }

        static void CreateMaterials(GameAssets a)
        {
            const string urp = "Packages/com.unity.render-pipelines.universal/Runtime/Materials/";
            a.SpriteLit = AssetDatabase.LoadAssetAtPath<Material>(urp + "Sprite-Lit-Default.mat");
            a.SpriteUnlit = AssetDatabase.LoadAssetAtPath<Material>(urp + "Sprite-Unlit-Default.mat");

            var particle = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
            particle.mainTexture = a.S("particle_soft").texture;
            a.ParticleMaterial = EditorUtil.SaveAsset(particle, Gen + "/Materials/ParticleGlow.mat");

            var vision = new Material(AssetDatabase.LoadAssetAtPath<Shader>(EditorUtil.Root + "/Shaders/DespairVision.shader"));
            a.VisionMaterial = EditorUtil.SaveAsset(vision, Gen + "/Materials/DespairVision.mat");

            // Plain white, unlit: the AI view tints each line with its vertex colour.
            var debugLine = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
            a.DebugLineMaterial = EditorUtil.SaveAsset(debugLine, Gen + "/Materials/AIDebugLine.mat");
        }

        static void CreateConfigs(GameAssets a)
        {
            // Only assets that don't exist yet are created, so Inspector tuning survives a rebuild.
            a.HopeConfig = LoadOrCreate<HopeConfig>(Data + "/HopeConfig.asset", _ => { });
            a.MovementConfig = LoadOrCreate<PlayerMovementConfig>(Data + "/PlayerMovementConfig.asset", _ => { });

            a.WhisperConfig = LoadOrCreate<WhisperConfig>(Data + "/WhisperConfig.asset", c =>
            {
                c.patrolSpeed = 1.7f; c.chaseSpeed = 3.8f; c.acceleration = 16f;
                c.pathProfile = new PathProfile { avoidLight = true };
                c.viewDistance = 5f; c.viewAngle = 110f; c.lightVisibilityFactor = 0.8f; c.closeSenseRadius = 1.2f;
                c.awarenessGainPerSecond = 2.6f; c.awarenessDecayPerSecond = 0.3f;
                c.memoryDuration = 5f; c.investigateLookTime = 2.5f;
                c.fleeSpeed = 4f; c.fleeDuration = 2f; c.fleeDistance = 6f;
            });

            a.WeightConfig = LoadOrCreate<WeightConfig>(Data + "/WeightConfig.asset", c =>
            {
                c.patrolSpeed = 1.2f; c.chaseSpeed = 2.6f; c.acceleration = 10f;
                c.pathProfile = new PathProfile { avoidLight = false, lightPenalty = 4f };
                c.viewDistance = 6.5f; c.viewAngle = 140f; c.lightVisibilityFactor = 0.6f; c.closeSenseRadius = 1.5f;
                c.awarenessGainPerSecond = 1.6f; c.hearingMultiplier = 0.8f; c.memoryDuration = 6f;
                c.wanderRadius = 3f; c.waypointWaitTime = 2f;
                c.fleeSpeed = 3.2f; c.fleeDuration = 4f; c.fleeDistance = 8f;
            });
        }

        static T LoadOrCreate<T>(string path, System.Action<T> init) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            var asset = ScriptableObject.CreateInstance<T>();
            init(asset);
            return EditorUtil.SaveAsset(asset, path);
        }

        static void CreateTiles(GameAssets a)
        {
            string[] floors = { "floor_wood", "floor_carpet", "floor_asphalt", "floor_sidewalk", "floor_grass", "floor_school", "floor_metro", "floor_void", "pit_floor", "pit_street",
                                "road_line_h", "road_line_v", "road_zebra", "sidewalk_night",
                                "metro_track_top", "metro_track_bottom", "metro_platform", "metro_platform_edge_bottom",
                                "metro_platform_edge_top", "metro_grate" };
            string[] walls = { "wall_interior", "wall_brick", "wall_metro",
                               "shop_window", "shop_door", "shop_dark", "shop_shutter",
                               "shop_sign_red", "shop_sign_green", "shop_sign_blue", "shop_sign_off", "roof", "roof_unit",
                               "metro_wall_face" };
            foreach (string f in floors) a.Tiles[f] = MakeTile(a, f, Tile.ColliderType.None);
            foreach (string w in walls) a.Tiles[w] = MakeTile(a, w, Tile.ColliderType.Grid);
        }

        static Tile MakeTile(GameAssets a, string spriteName, Tile.ColliderType collider)
        {
            var tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = a.S(spriteName);
            tile.colliderType = collider;
            return EditorUtil.SaveAsset(tile, TilePath(spriteName));
        }

        static void CreateVolumeProfile(GameAssets a)
        {
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            EditorUtil.SaveAsset(profile, VolumeProfilePath);

            var color = profile.Add<ColorAdjustments>(true);
            color.saturation.value = 0f;
            color.contrast.value = 8f;

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.value = 0.3f;
            vignette.smoothness.value = 0.45f;
            vignette.color.value = new Color(0.02f, 0.01f, 0.05f);

            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.value = 0.9f;
            bloom.threshold.value = 0.8f;
            bloom.scatter.value = 0.65f;

            foreach (VolumeComponent component in profile.components)
            {
                component.name = component.GetType().Name;
                component.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
                AssetDatabase.AddObjectToAsset(component, profile);
            }
            EditorUtility.SetDirty(profile);
            a.VolumeProfile = profile;
        }

        // ---------------- player animation ----------------

        static void CreatePlayerAnimator(GameAssets a)
        {
            string folder = Gen + "/Animation";
            EditorUtil.EnsureFolder(folder);

            AnimationClip idle = Clip(a, folder, "Player_Idle", 3f, true, "player_idle_0", "player_idle_1");
            AnimationClip walk = Clip(a, folder, "Player_Walk", 9f, true, "player_walk_0", "player_walk_1", "player_walk_2", "player_walk_3");
            AnimationClip heavyIdle = Clip(a, folder, "Player_HeavyIdle", 2f, true, "player_heavy_idle_0", "player_heavy_idle_1");
            AnimationClip heavyWalk = Clip(a, folder, "Player_HeavyWalk", 6f, true, "player_heavy_walk_0", "player_heavy_walk_1", "player_heavy_walk_2", "player_heavy_walk_3");
            AnimationClip dash = Clip(a, folder, "Player_Dash", 10f, true, "player_dash");
            AnimationClip hit = Clip(a, folder, "Player_Hit", 10f, false, "player_hit_0", "player_hit_1", "player_hit_0");

            string path = folder + "/Player.controller";
            if (AssetDatabase.LoadAssetAtPath<Object>(path) != null) AssetDatabase.DeleteAsset(path);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Dashing", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Heavy", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine sm = controller.layers[0].stateMachine;

            AnimatorState locomotion = controller.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
            SetupBlend(tree, idle, walk);
            AnimatorState heavy = controller.CreateBlendTreeInController("Heavy Locomotion", out BlendTree heavyTree, 0);
            SetupBlend(heavyTree, heavyIdle, heavyWalk);
            AnimatorState dashState = sm.AddState("Dash");
            dashState.motion = dash;
            AnimatorState hitState = sm.AddState("Hit");
            hitState.motion = hit;
            sm.defaultState = locomotion;

            Transition(locomotion, heavy, 0.15f).AddCondition(AnimatorConditionMode.If, 0, "Heavy");
            Transition(heavy, locomotion, 0.15f).AddCondition(AnimatorConditionMode.IfNot, 0, "Heavy");

            AnimatorStateTransition toDash = sm.AddAnyStateTransition(dashState);
            toDash.AddCondition(AnimatorConditionMode.If, 0, "Dashing");
            toDash.duration = 0f;
            toDash.canTransitionToSelf = false;
            Transition(dashState, locomotion, 0.05f).AddCondition(AnimatorConditionMode.IfNot, 0, "Dashing");

            AnimatorStateTransition toHit = sm.AddAnyStateTransition(hitState);
            toHit.AddCondition(AnimatorConditionMode.If, 0, "Hit");
            toHit.duration = 0f;
            toHit.canTransitionToSelf = false;
            AnimatorStateTransition hitBack = hitState.AddTransition(locomotion);
            hitBack.hasExitTime = true;
            hitBack.exitTime = 1f;
            hitBack.duration = 0.05f;

            a.PlayerAnimator = controller;
        }

        static void SetupBlend(BlendTree tree, Motion idle, Motion walk)
        {
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            tree.AddChild(idle, 0f);
            tree.AddChild(walk, 0.35f);
        }

        static AnimatorStateTransition Transition(AnimatorState from, AnimatorState to, float duration)
        {
            AnimatorStateTransition t = from.AddTransition(to);
            t.hasExitTime = false;
            t.duration = duration;
            return t;
        }

        static AnimationClip Clip(GameAssets a, string folder, string name, float fps, bool loop, params string[] frames)
        {
            var clip = new AnimationClip { frameRate = fps };
            var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            var keys = new ObjectReferenceKeyframe[frames.Length + 1];
            for (int i = 0; i < frames.Length; i++)
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = a.S(frames[i]) };
            // repeat the last frame so it is shown for a full frame before looping
            keys[frames.Length] = new ObjectReferenceKeyframe { time = frames.Length / fps, value = a.S(frames[frames.Length - 1]) };
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            return EditorUtil.SaveAsset(clip, $"{folder}/{name}.anim");
        }
    }
}
