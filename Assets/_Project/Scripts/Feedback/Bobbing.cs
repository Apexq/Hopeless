using UnityEngine;

namespace Hopeless.Feedback
{
    /// <summary>Gentle up/down float, so pickups catch the eye.</summary>
    public class Bobbing : MonoBehaviour
    {
        [SerializeField] float amplitude = 0.08f;
        [SerializeField] float speed = 2.5f;

        Vector3 start;
        float phase;

        void Awake()
        {
            start = transform.localPosition;
            phase = Random.value * 6f;
        }

        void Update()
        {
            transform.localPosition = start + Vector3.up * Mathf.Sin((Time.time + phase) * speed) * amplitude;
        }
    }
}
