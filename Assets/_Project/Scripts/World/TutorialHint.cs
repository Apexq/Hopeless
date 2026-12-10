using Hopeless.Hope;
using Hopeless.UI;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>Shows a control hint while the player stands in this area (explains controls in game).</summary>
    [RequireComponent(typeof(Collider2D))]
    public class TutorialHint : MonoBehaviour
    {
        [SerializeField, TextArea] string text;
        [SerializeField] HintPanel panel;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (panel != null && other.GetComponentInParent<HopeSystem>() != null) panel.Show(text, this);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (panel != null && other.GetComponentInParent<HopeSystem>() != null) panel.Hide(this);
        }
    }
}
