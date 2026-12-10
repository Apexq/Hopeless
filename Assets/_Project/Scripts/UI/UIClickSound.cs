using Hopeless.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>Soft tick when a button is selected or pressed.</summary>
    [RequireComponent(typeof(Selectable))]
    public class UIClickSound : MonoBehaviour, ISelectHandler, ISubmitHandler, IPointerClickHandler
    {
        [SerializeField] AudioClip selectClip;
        [SerializeField] AudioClip pressClip;

        public void OnSelect(BaseEventData eventData) => Play(selectClip, 0.4f);
        public void OnSubmit(BaseEventData eventData) => Play(pressClip, 0.8f);
        public void OnPointerClick(PointerEventData eventData) => Play(pressClip, 0.8f);

        static void Play(AudioClip clip, float volume)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(clip, volume, 0.02f);
        }
    }
}
