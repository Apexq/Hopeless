using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>
    /// A menu screen that can be shown/hidden. When shown it selects its first button,
    /// so keyboard and gamepad navigation work immediately.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class UIPanel : MonoBehaviour
    {
        [SerializeField] Selectable firstSelected;
        [SerializeField] bool visibleOnStart;

        CanvasGroup group;

        public bool IsVisible { get; private set; }

        void Awake()
        {
            group = GetComponent<CanvasGroup>();
            SetVisible(visibleOnStart);
        }

        public void Show() => SetVisible(true);
        public void Hide() => SetVisible(false);

        void SetVisible(bool visible)
        {
            if (group == null) group = GetComponent<CanvasGroup>();
            IsVisible = visible;
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;

            if (visible && firstSelected != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(firstSelected.gameObject);
            }
        }
    }
}
