using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>
    /// A speech bubble that floats above someone's head (used in the opening nightmare, so it is clear who
    /// is talking: Alihan's own words and Ece's are bubbles, the voices in his head stay as whispers).
    ///
    /// It lives on the HUD canvas and every frame converts the speaker's world position to a point on the
    /// canvas, the same way the AI view places its labels.
    /// </summary>
    public class SpeechBubble : MonoBehaviour
    {
        [SerializeField] RectTransform box;
        [SerializeField] Text label;
        [SerializeField] CanvasGroup group;
        [SerializeField] Camera worldCamera;
        [Tooltip("The bubble is never wider than this; longer lines wrap.")]
        [SerializeField] float maxWidth = 520f;
        [SerializeField] float fadeSpeed = 6f;

        Transform speaker;
        float height;
        float hideAt;

        void Awake() => group.alpha = 0f;

        /// <summary>Shows the text above the speaker for some seconds (heightAbove: world units over its centre).</summary>
        public void Show(Transform target, string text, float seconds, float heightAbove = 1f)
        {
            speaker = target;
            height = heightAbove;
            hideAt = Time.time + seconds;
            label.text = text;

            // Size the box to the text: one line if it fits, otherwise wrap at maxWidth.
            float width = Mathf.Min(label.preferredWidth + 36f, maxWidth);
            box.sizeDelta = new Vector2(width, 10f);
            Canvas.ForceUpdateCanvases();
            box.sizeDelta = new Vector2(width, label.preferredHeight + 22f);
            Place();
        }

        public void Hide() => hideAt = 0f;

        void LateUpdate()
        {
            bool visible = speaker != null && speaker.gameObject.activeInHierarchy && Time.time < hideAt;
            group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, fadeSpeed * Time.unscaledDeltaTime);
            if (speaker != null) Place();
        }

        void Place()
        {
            Vector2 screen = worldCamera.WorldToScreenPoint(speaker.position + Vector3.up * height);
            Canvas canvas = box.GetComponentInParent<Canvas>().rootCanvas;
            Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)box.parent, screen, uiCamera, out Vector2 local);
            box.anchoredPosition = local;
        }
    }
}
