using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Hopeless.Player
{
    /// <summary>
    /// The only class that touches the Input System. Gameplay scripts read Move/DimHeld
    /// or subscribe to the button events, so keyboard and gamepad work the same everywhere.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] string actionMapName = "Player";

        InputActionMap map;
        InputAction move, dash, attack, flare, dim, interact, pause, debugView;
        bool gameplayEnabled = true;

        public Vector2 Move => gameplayEnabled && move != null ? Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f) : Vector2.zero;
        public bool DimHeld => gameplayEnabled && dim != null && dim.IsPressed();

        public event Action DashPressed;
        public event Action AttackPressed;
        public event Action FlarePressed;
        public event Action InteractPressed;
        public event Action PausePressed;
        /// <summary>F1 / Select: the AI view (works in any state, like pause).</summary>
        public event Action DebugViewPressed;

        void Awake()
        {
            // Instantiate so that two scenes never share (and double-enable) the same asset.
            InputActionAsset instance = Instantiate(actions);
            map = instance.FindActionMap(actionMapName, throwIfNotFound: true);
            move = map.FindAction("Move", true);
            dash = map.FindAction("Dash", true);
            attack = map.FindAction("Attack", true);
            flare = map.FindAction("Flare", true);
            dim = map.FindAction("Dim", true);
            interact = map.FindAction("Interact", true);
            pause = map.FindAction("Pause", true);
            debugView = map.FindAction("DebugView", true);
        }

        void OnEnable()
        {
            dash.performed += OnDash;
            attack.performed += OnAttack;
            flare.performed += OnFlare;
            interact.performed += OnInteract;
            pause.performed += OnPause;
            debugView.performed += OnDebugView;
            map.Enable();
        }

        void OnDisable()
        {
            dash.performed -= OnDash;
            attack.performed -= OnAttack;
            flare.performed -= OnFlare;
            interact.performed -= OnInteract;
            pause.performed -= OnPause;
            debugView.performed -= OnDebugView;
            map.Disable();
        }

        /// <summary>Called by GameStateManager. Pause still works so the menu can be closed.</summary>
        public void SetGameplayEnabled(bool enabled) => gameplayEnabled = enabled;

        /// <summary>
        /// Dash, lamp swing and Selektör on/off, while walking still works. The opening nightmare turns them off:
        /// in a dream you can not run faster or push the dark away.
        /// </summary>
        public bool AbilitiesEnabled { get; set; } = true;

        void OnDash(InputAction.CallbackContext _) { if (gameplayEnabled && AbilitiesEnabled) DashPressed?.Invoke(); }
        void OnAttack(InputAction.CallbackContext _) { if (gameplayEnabled && AbilitiesEnabled) AttackPressed?.Invoke(); }
        void OnFlare(InputAction.CallbackContext _) { if (gameplayEnabled && AbilitiesEnabled) FlarePressed?.Invoke(); }
        void OnInteract(InputAction.CallbackContext _) { if (gameplayEnabled) InteractPressed?.Invoke(); }
        void OnPause(InputAction.CallbackContext _) => PausePressed?.Invoke();
        void OnDebugView(InputAction.CallbackContext _) => DebugViewPressed?.Invoke();
    }
}
