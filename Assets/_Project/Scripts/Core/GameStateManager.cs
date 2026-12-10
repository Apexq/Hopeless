using System;
using Hopeless.Hope;
using Hopeless.Player;
using Hopeless.World;
using UnityEngine;

namespace Hopeless.Core
{
    public enum GameState
    {
        Playing,
        Paused,
        /// <summary>Hope reached zero. The "Biraz dinlen" screen is shown.</summary>
        Resting,
        LevelComplete,
        Victory
    }

    /// <summary>
    /// The single place that decides which state a level is in and how we move between states.
    /// Other systems only raise events (hope depleted, exit reached, pause pressed);
    /// this class reacts and broadcasts OnStateChanged so the UI, input and audio can follow.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameStateManager : MonoBehaviour
    {
        public static GameStateManager Instance { get; private set; }

        [Header("Scene references")]
        [SerializeField] HopeSystem playerHope;
        [SerializeField] PlayerInputReader playerInput;
        [SerializeField] CheckpointTracker checkpoints;

        [Header("Flow")]
        [Tooltip("Scene loaded after this level's exit. Leave empty on the final level to show the victory screen.")]
        [SerializeField] string nextSceneName;
        [SerializeField] string mainMenuSceneName = "MainMenu";
        [Tooltip("Hope the player gets back when continuing from a lamp.")]
        [SerializeField, Range(10f, 100f)] float hopeAfterRest = 55f;

        public GameState State { get; private set; } = GameState.Playing;
        public bool IsPlaying => State == GameState.Playing;
        public bool IsFinalLevel => string.IsNullOrEmpty(nextSceneName);

        public event Action<GameState, GameState> OnStateChanged; // (previous, current)

        void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
        }

        void OnEnable()
        {
            if (playerHope != null) playerHope.OnDepleted += HandleHopeDepleted;
            if (playerInput != null) playerInput.PausePressed += TogglePause;
        }

        void OnDisable()
        {
            if (playerHope != null) playerHope.OnDepleted -= HandleHopeDepleted;
            if (playerInput != null) playerInput.PausePressed -= TogglePause;
            if (Instance == this) Instance = null;
        }

        void HandleHopeDepleted() => SetState(GameState.Resting);

        public void TogglePause()
        {
            if (State == GameState.Playing) SetState(GameState.Paused);
            else if (State == GameState.Paused) SetState(GameState.Playing);
        }

        public void Resume()
        {
            if (State == GameState.Paused) SetState(GameState.Playing);
        }

        /// <summary>Called by the ExitZone.</summary>
        public void CompleteLevel()
        {
            if (State != GameState.Playing) return;

            if (IsFinalLevel)
            {
                SetState(GameState.Victory);
            }
            else
            {
                SetState(GameState.LevelComplete);
                SceneLoader.Load(nextSceneName);
            }
        }

        /// <summary>"Son lambadan devam et" button on the rest screen.</summary>
        public void ContinueFromCheckpoint()
        {
            if (State != GameState.Resting) return;
            if (checkpoints != null) checkpoints.RespawnPlayer();
            if (playerHope != null) playerHope.Restore(hopeAfterRest);
            SetState(GameState.Playing);
        }

        public void RestartLevel() => SceneLoader.Reload();

        public void GoToMainMenu() => SceneLoader.Load(mainMenuSceneName);

        void SetState(GameState next)
        {
            if (next == State) return;
            GameState previous = State;
            State = next;

            // Time stops on every non-playing screen except the short level-complete fade.
            Time.timeScale = next == GameState.Playing || next == GameState.LevelComplete ? 1f : 0f;

            if (playerInput != null) playerInput.SetGameplayEnabled(next == GameState.Playing);

            OnStateChanged?.Invoke(previous, next);
        }
    }
}
