using Hopeless.Core;
using Hopeless.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>
    /// "[E] Lambayı yak" above the thing the player can use. Driven by PlayerInteractor.OnFocusChanged.
    /// A key moment (IInteractable.IsKeyMoment) gets a big, pulsing golden box instead of the small one.
    /// </summary>
    public class InteractionPromptUI : MonoBehaviour
    {
        [SerializeField] PlayerInteractor interactor;
        [SerializeField] RectTransform root;
        [SerializeField] Image box;
        [SerializeField] Text label;
        [SerializeField] Vector3 worldOffset = new Vector3(0f, 0.9f, 0f);
        [Tooltip("The big box stands under the thing, so it does not cover it.")]
        [SerializeField] Vector3 keyMomentOffset = new Vector3(0f, -2.6f, 0f);
        [SerializeField] string keyHint = "[E]";
        [SerializeField] Color smallBox = new Color(0f, 0f, 0f, 0.75f);
        [SerializeField] Color smallText = new Color(1f, 0.84f, 0.45f);
        [SerializeField] Color bigBox = new Color(1f, 0.8f, 0.35f, 0.97f);
        [SerializeField] Color bigText = new Color(0.12f, 0.07f, 0.03f);

        Transform target;
        bool big;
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
            if (target == null) return;
            big = focus.IsKeyMoment;
            label.text = $"{keyHint}  {focus.Prompt}";
            label.color = big ? bigText : smallText;
            label.fontStyle = big ? FontStyle.Bold : FontStyle.Normal;
            box.color = big ? bigBox : smallBox;
        }

        void LateUpdate()
        {
            if (target == null || cam == null) return;
            root.anchoredPosition = CanvasSpace.FromWorld(cam, (RectTransform)root.parent, target.position + (big ? keyMomentOffset : worldOffset));
            root.localScale = Vector3.one * (big ? 1.75f + 0.08f * Mathf.Sin(Time.time * 6f) : 1f);
        }
    }
}
