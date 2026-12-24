using Hopeless.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>Main menu: continue, start, settings, controls, quit.</summary>
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] string firstLevelScene = "Level1_Ev";

        [SerializeField] UIPanel mainPanel;
        [Tooltip("Only visible if there is a saved level.")]
        [SerializeField] Button continueButton;
        [SerializeField] Button startButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button controlsButton;
        [SerializeField] Button quitButton;

        [SerializeField] SettingsPanel settings;
        [SerializeField] UIPanel controlsPanel;
        [SerializeField] Button controlsBackButton;

        void Awake()
        {
            Time.timeScale = 1f;
            continueButton.gameObject.SetActive(GameProgress.HasSave);
            continueButton.onClick.AddListener(() => SceneLoader.Load(GameProgress.LastLevel));
            startButton.onClick.AddListener(() => SceneLoader.Load(firstLevelScene));
            settingsButton.onClick.AddListener(() => { mainPanel.Hide(); settings.Open(mainPanel.Show); });
            controlsButton.onClick.AddListener(() => Swap(mainPanel, controlsPanel));
            controlsBackButton.onClick.AddListener(() => Swap(controlsPanel, mainPanel));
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
