using System;
using Hopeless.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>Music and effects volume sliders, saved through GameSettings.</summary>
    [RequireComponent(typeof(UIPanel))]
    public class SettingsPanel : MonoBehaviour
    {
        [SerializeField] Slider musicSlider;
        [SerializeField] Slider sfxSlider;
        [SerializeField] Button backButton;

        UIPanel panel;
        Action onClosed;

        void Awake()
        {
            panel = GetComponent<UIPanel>();
            musicSlider.onValueChanged.AddListener(v => GameSettings.MusicVolume = v);
            sfxSlider.onValueChanged.AddListener(v => GameSettings.SfxVolume = v);
            backButton.onClick.AddListener(Close);
        }

        public void Open(Action closedCallback)
        {
            onClosed = closedCallback;
            musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
            sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
            panel.Show();
        }

        public void Close()
        {
            panel.Hide();
            onClosed?.Invoke();
        }
    }
}
