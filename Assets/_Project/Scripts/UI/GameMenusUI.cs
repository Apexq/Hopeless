using Hopeless.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>
    /// The in-level menus: pause, the "Biraz dinlen" rest screen (hope ran out) and the ending.
    /// Shows the right panel when GameStateManager changes state; buttons call back into it.
    /// </summary>
    public class GameMenusUI : MonoBehaviour
    {
        [SerializeField] GameStateManager gameState;

        [Header("Pause")]
        [SerializeField] UIPanel pausePanel;
        [SerializeField] Button resumeButton;
        [SerializeField] Button pauseSettingsButton;
        [SerializeField] Button pauseRestartButton;
        [SerializeField] Button pauseMenuButton;

        [Header("Rest (hope ran out)")]
        [SerializeField] UIPanel restPanel;
        [SerializeField] Button continueButton;
        [SerializeField] Button restRestartButton;
        [SerializeField] Button restMenuButton;

        [Header("Victory")]
        [SerializeField] UIPanel victoryPanel;
        [SerializeField] Button victoryMenuButton;

        [Header("Shared")]
        [SerializeField] SettingsPanel settings;
        [SerializeField] GameObject hudRoot;

        void Awake()
        {
            resumeButton.onClick.AddListener(gameState.Resume);
            pauseSettingsButton.onClick.AddListener(OpenSettings);
            pauseRestartButton.onClick.AddListener(gameState.RestartLevel);
            pauseMenuButton.onClick.AddListener(gameState.GoToMainMenu);

            continueButton.onClick.AddListener(gameState.ContinueFromCheckpoint);
            restRestartButton.onClick.AddListener(gameState.RestartLevel);
            restMenuButton.onClick.AddListener(gameState.GoToMainMenu);

            victoryMenuButton.onClick.AddListener(gameState.GoToMainMenu);
        }

        void OnEnable() => gameState.OnStateChanged += HandleStateChanged;
        void OnDisable() => gameState.OnStateChanged -= HandleStateChanged;

        void HandleStateChanged(GameState previous, GameState current)
        {
            settings.GetComponent<UIPanel>().Hide();
            SetPanel(pausePanel, current == GameState.Paused);
            SetPanel(restPanel, current == GameState.Resting);
            SetPanel(victoryPanel, current == GameState.Victory);
            if (hudRoot != null) hudRoot.SetActive(current == GameState.Playing || current == GameState.Paused);
        }

        static void SetPanel(UIPanel panel, bool visible)
        {
            if (visible) panel.Show();
            else panel.Hide();
        }

        void OpenSettings()
        {
            pausePanel.Hide();
            settings.Open(() => { if (gameState.State == GameState.Paused) pausePanel.Show(); });
        }
    }
}
