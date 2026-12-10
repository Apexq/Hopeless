using Hopeless.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>Main menu: start, settings, controls, credits, quit.</summary>
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] string firstLevelScene = "Level1_Ev";

        [SerializeField] UIPanel mainPanel;
        [SerializeField] Button startButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button controlsButton;
        [SerializeField] Button creditsButton;
        [SerializeField] Button quitButton;

        [SerializeField] SettingsPanel settings;
        [SerializeField] UIPanel controlsPanel;
        [SerializeField] Button controlsBackButton;
        [SerializeField] UIPanel creditsPanel;
        [SerializeField] Button creditsBackButton;

        void Awake()
        {
            Time.timeScale = 1f;
            startButton.onClick.AddListener(() => SceneLoader.Load(firstLevelScene));
            settingsButton.onClick.AddListener(() => { mainPanel.Hide(); settings.Open(mainPanel.Show); });
            controlsButton.onClick.AddListener(() => Swap(mainPanel, controlsPanel));
            controlsBackButton.onClick.AddListener(() => Swap(controlsPanel, mainPanel));
            creditsButton.onClick.AddListener(() => Swap(mainPanel, creditsPanel));
            creditsBackButton.onClick.AddListener(() => Swap(creditsPanel, mainPanel));
            quitButton.onClick.AddListener(Quit);
        }

        void Start() => mainPanel.Show();

        static void Swap(UIPanel from, UIPanel to)
        {
            from.Hide();
            to.Show();
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
