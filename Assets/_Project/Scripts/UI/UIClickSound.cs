using Hopeless.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>
    /// Soft tick when a button is selected or pressed. Only for a button that can really be used:
    /// a button of a hidden menu can still be "selected" by the EventSystem, and Enter would then
    /// click it in the middle of the game.
    /// </summary>
    [RequireComponent(typeof(Selectable))]
    public class UIClickSound : MonoBehaviour, ISelectHandler, ISubmitHandler, IPointerClickHandler
    {
        [SerializeField] AudioClip selectClip;
        [SerializeField] AudioClip pressClip;

        Selectable selectable;

        void Awake() => selectable = GetComponent<Selectable>();

        public void OnSelect(BaseEventData eventData) => Play(selectClip, 0.4f);
        public void OnSubmit(BaseEventData eventData) => Play(pressClip, 0.8f);
        public void OnPointerClick(PointerEventData eventData) => Play(pressClip, 0.8f);

        void Play(AudioClip clip, float volume)
        {
            if (!selectable.IsInteractable()) return;   // hidden or disabled: silent
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(clip, volume, 0.02f);
        }
    }
}
