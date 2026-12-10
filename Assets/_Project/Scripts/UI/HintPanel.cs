using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>Bottom-of-screen control hint shown by TutorialHint areas.</summary>
    public class HintPanel : MonoBehaviour
    {
        [SerializeField] GameObject root;
        [SerializeField] Text label;

        Object owner;

        void Awake() => root.SetActive(false);

        public void Show(string text, Object source)
        {
            owner = source;
            label.text = text;
            root.SetActive(true);
        }

        public void Hide(Object source)
        {
            if (source != owner) return; // another hint took over
            owner = null;
            root.SetActive(false);
        }
    }
}
