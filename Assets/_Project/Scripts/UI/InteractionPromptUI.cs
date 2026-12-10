using Hopeless.Core;
using Hopeless.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>"[E] Lambayı yak" above the thing the player can use. Driven by PlayerInteractor.OnFocusChanged.</summary>
    public class InteractionPromptUI : MonoBehaviour
    {
        [SerializeField] PlayerInteractor interactor;
        [SerializeField] RectTransform root;
        [SerializeField] Text label;
        [SerializeField] Vector3 worldOffset = new Vector3(0f, 0.9f, 0f);
        [SerializeField] string keyHint = "[E]";

        Transform target;
        Camera cam;

        void Awake()
        {
            cam = Camera.main;
            root.gameObject.SetActive(false);
        }

        void OnEnable() { if (interactor != null) interactor.OnFocusChanged += HandleFocus; }
        void OnDisable() { if (interactor != null) interactor.OnFocusChanged -= HandleFocus; }

        void HandleFocus(IInteractable focus)
        {
            target = focus != null ? focus.transform : null;
            root.gameObject.SetActive(target != null);
            if (target != null) label.text = $"{keyHint}  {focus.Prompt}";
        }

        void LateUpdate()
        {
            if (target == null || cam == null) return;
            root.position = cam.WorldToScreenPoint(target.position + worldOffset);
        }
    }
}
