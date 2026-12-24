using System.Collections.Generic;
using Hopeless.AI.Lie;
using Hopeless.AI.Npc;
using Hopeless.AI.Weight;
using Hopeless.AI.Whisper;
using Hopeless.Hope;
using Hopeless.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace Hopeless.EditorTools
{
    /// <summary>Everything the asset step produced, handed to the scene builders.</summary>
    public class GameAssets
    {
        public Dictionary<string, Sprite> Sprites;
        public Dictionary<string, AudioClip> Clips;
        public readonly Dictionary<string, TileBase> Tiles = new Dictionary<string, TileBase>();
        public readonly Dictionary<string, GameObject> Prefabs = new Dictionary<string, GameObject>();

        public Material SpriteLit;
        public Material SpriteUnlit;
        public Material ParticleMaterial;
        public Material VisionMaterial;
        public Material WaveMaterial;
        public Material DebugLineMaterial;

        public HopeConfig HopeConfig;
        public PlayerMovementConfig MovementConfig;
        public WhisperConfig WhisperConfig;
        public WeightConfig WeightConfig;
        public LieConfig LieConfig;
        public NpcConfig CivilianConfig, ChildConfig, GuardConfig, DogConfig;
        public InputActionAsset InputActions;
        public RuntimeAnimatorController PlayerAnimator;
        public UnityEngine.Rendering.VolumeProfile VolumeProfile;

        /// <summary>
        /// Opening a new scene unloads ScriptableObjects nobody in the scene uses yet (tiles, the volume
        /// profile), which would leave us placing empty tiles. So we load them again after every NewScene.
        /// </summary>
        public void ReloadAfterNewScene()
        {
            foreach (string name in new List<string>(Tiles.Keys))
            {
                Tiles[name] = AssetDatabase.LoadAssetAtPath<TileBase>(AssetFactory.TilePath(name));
                if (Tiles[name] == null) throw new System.InvalidOperationException($"Tile '{name}' could not be loaded.");
            }
            VolumeProfile = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.VolumeProfile>(AssetFactory.VolumeProfilePath);
        }

        public Sprite S(string name) => Sprites[name];
        public AudioClip A(string name) => Clips[name];
    }
}
