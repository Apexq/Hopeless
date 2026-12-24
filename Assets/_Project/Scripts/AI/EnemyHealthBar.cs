using UnityEngine;

namespace Hopeless.AI
{
    /// <summary>
    /// A small bar over a shadow's head. Only visible for a while after it was hurt, so the screen stays clean.
    /// Updated by the health events, not every frame.
    /// </summary>
    public class EnemyHealthBar : MonoBehaviour
    {
        [SerializeField] EnemyHealth health;
        [SerializeField] GameObject root;
        [Tooltip("Its pivot is on the left end, so scaling x empties it from the right.")]
        [SerializeField] Transform fill;
        [SerializeField] float showSeconds = 3f;

        float hideAt;

        void Awake() => root.SetActive(false);
        void OnEnable() => health.OnHealthChanged += Refresh;
        void OnDisable() => health.OnHealthChanged -= Refresh;

        void Refresh(int current, int max)
        {
            fill.localScale = new Vector3(max > 0 ? (float)current / max : 0f, 1f, 1f);
            bool visible = current < max && current > 0;
            root.SetActive(visible);
            hideAt = Time.time + showSeconds;
        }

        void Update()
        {
            if (root.activeSelf && Time.time >= hideAt) root.SetActive(false);
        }
    }
}
