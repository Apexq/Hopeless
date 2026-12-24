using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Hopeless.AI.Lie
{
    /// <summary>
    /// The costume: the same phone and golden glow as a real message from Ece. Now and then the screen turns red for
    /// a blink. The rest (shaking, eyes, health bar, dissolving) is EnemyVisuals, like for every shadow.
    /// </summary>
    public class LieVisuals : MonoBehaviour
    {
        [SerializeField] LieBrain brain;
        [SerializeField] SpriteRenderer body;
        [SerializeField] SpriteRenderer eyes;
        [SerializeField] SpriteRenderer phone;
        [SerializeField] Light2D glow;
        [SerializeField] Color honestGlow = new Color(1f, 0.8f, 0.4f);
        [SerializeField] Color lyingGlow = new Color(1f, 0.12f, 0.15f);

        float phase;

        void Awake() => phase = Random.value * 10f;
        void OnEnable() => brain.Machine.OnStateChanged += Dress;
        void OnDisable() => brain.Machine.OnStateChanged -= Dress;

        void Dress(IState previous, IState next)
        {
            bool disguised = next == brain.Disguise;
            phone.enabled = disguised;
            body.enabled = eyes.enabled = !disguised;
            glow.enabled = next != brain.Defeated;
            glow.color = disguised ? honestGlow : lyingGlow;
        }

        void Update()
        {
            if (!brain.IsDisguised) return;
            bool glitch = (Time.time + phase) % brain.Config.glitchInterval < brain.Config.glitchTime;
            phone.color = glitch ? new Color(1f, 0.35f, 0.35f) : Color.white;
            glow.color = glitch ? lyingGlow : honestGlow;
        }
    }
}
