using System.Collections.Generic;
using Hopeless.AI.Weight;
using Hopeless.AI.Whisper;
using Hopeless.Hope;
using Hopeless.Player;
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

        public HopeConfig HopeConfig;
        public PlayerMovementConfig MovementConfig;
        public WhisperConfig WhisperConfig;
        public WeightConfig WeightConfig;
        public InputActionAsset InputActions;
        public RuntimeAnimatorController PlayerAnimator;
        public UnityEngine.Rendering.VolumeProfile VolumeProfile;

        public Sprite S(string name) => Sprites[name];
        public AudioClip A(string name) => Clips[name];
    }
}
