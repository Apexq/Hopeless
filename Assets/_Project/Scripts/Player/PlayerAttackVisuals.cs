using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Hopeless.Player
{
    /// <summary>The swing you see: a crescent of light that turns towards the target, grows and fades, plus a short flash.</summary>
    public class PlayerAttackVisuals : MonoBehaviour
    {
        [SerializeField] PlayerAttack attack;
        [SerializeField] SpriteRenderer slash;
        [SerializeField] Light2D flash;
        [SerializeField] float duration = 0.18f;
        [SerializeField] float flashIntensity = 1.6f;
        [Tooltip("The crescent turns this much during the swing.")]
        [SerializeField] float sweepDegrees = 70f;

        float timer;
        float angle;
        float side = 1f;   // left to right, then right to left

        void Awake() => Show(0f);
        void OnEnable() => attack.OnAttack += Play;
        void OnDisable() { attack.OnAttack -= Play; Show(0f); }

        void Play(Vector2 direction, int hits)
        {
            angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            side = -side;
            timer = duration;
        }

        void Update()
        {
            if (timer <= 0f) return;
            timer -= Time.deltaTime;
            Show(Mathf.Clamp01(timer / duration));
        }

        /// <summary>1 = the swing has just started, 0 = over.</summary>
        void Show(float left)
        {
            slash.enabled = flash.enabled = left > 0f;
            if (left <= 0f) return;
            float turned = angle + side * sweepDegrees * (left - 0.5f);
            slash.transform.localRotation = Quaternion.Euler(0f, 0f, turned);
            slash.transform.localScale = Vector3.one * Mathf.Lerp(1.15f, 0.8f, left);
            slash.flipY = side < 0f;
            slash.color = new Color(1f, 1f, 1f, Mathf.Sqrt(left));
            flash.transform.localPosition = Quaternion.Euler(0f, 0f, turned) * Vector3.right * 0.9f;
            flash.intensity = flashIntensity * left;
        }
    }
}
