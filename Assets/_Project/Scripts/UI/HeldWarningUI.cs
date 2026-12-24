using Hopeless.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>
    /// Shown while a whisper holds Alihan: the screen edges pulse red and a box says how to get free.
    /// Starts and stops from PlayerStatusEffects.OnHeldChanged; it only animates while it is visible.
    /// </summary>
    public class HeldWarningUI : MonoBehaviour
    {
        [SerializeField] PlayerStatusEffects status;
        [SerializeField] CanvasGroup group;
        [SerializeField] Image edges;
        [SerializeField] float fadeSpeed = 9f;
        [Tooltip("How fast the red edges pulse.")]
        [SerializeField] float pulseSpeed = 11f;

        bool held;

        void OnEnable()
        {
            if (status != null) { status.OnHeldChanged += HandleHeld; held = status.IsHeld; }
            group.alpha = 0f;
        }

        void OnDisable() { if (status != null) status.OnHeldChanged -= HandleHeld; }

        void HandleHeld(bool isHeld) => held = isHeld;

        void Update()
        {
            if (!held && group.alpha <= 0f) return;
            group.alpha = Mathf.MoveTowards(group.alpha, held ? 1f : 0f, fadeSpeed * Time.deltaTime);
            Color c = edges.color;
            c.a = 0.5f + 0.25f * Mathf.Sin(Time.time * pulseSpeed);
            edges.color = c;
        }
    }
}
