using Hopeless.AI.Weight;
using Hopeless.Audio;
using UnityEngine;

namespace Hopeless.AI
{
    /// <summary>
    /// Makes the enemy's mind readable for the player:
    ///  - eye colour shows the state (calm white, suspicious yellow, hunting red, fleeing blue),
    ///  - a "?" / "!" icon pops up on suspicion / spotting,
    ///  - the body bobs, the eyes look where the enemy looks, the Weight swells before throwing.
    /// </summary>
    public class EnemyVisuals : MonoBehaviour
    {
        [SerializeField] EnemyBrain brain;
        [SerializeField] SpriteRenderer body;
        [SerializeField] SpriteRenderer eyes;
        [SerializeField] SpriteRenderer stateIcon;
        [SerializeField] Sprite questionIcon;
        [SerializeField] Sprite exclamationIcon;
        [SerializeField] LoopingSoundEmitter loopSound;
        [SerializeField] EnemyHealth health;
        [SerializeField] ParticleSystem hurtParticles;

        [Header("Look")]
        [SerializeField] float bobAmplitude = 0.06f;
        [SerializeField] float bobSpeed = 3f;
        [SerializeField] float eyeLookDistance = 0.07f;
        [SerializeField] Color calmEyes = new Color(0.85f, 0.9f, 1f);
        [SerializeField] Color suspiciousEyes = new Color(1f, 0.85f, 0.25f);
        [SerializeField] Color huntingEyes = new Color(1f, 0.2f, 0.25f);
        [SerializeField] Color fleeingEyes = new Color(0.4f, 0.7f, 1f);

        Vector3 bodyBase;
        Vector3 eyesBase;
        Vector3 bodyScale;
        float phase;
        float exclamationTimer;
        float hurtFlashTimer;
        bool wasHunting;

        void Awake()
        {
            bodyBase = body.transform.localPosition;
            eyesBase = eyes.transform.localPosition;
            bodyScale = body.transform.localScale;
            phase = Random.value * 10f;
        }

        void OnEnable()
        {
            brain.Machine.OnStateChanged += HandleStateChanged;
            if (health != null) health.OnDamaged += HandleHurt;
        }

        void OnDisable()
        {
            brain.Machine.OnStateChanged -= HandleStateChanged;
            if (health != null) health.OnDamaged -= HandleHurt;
        }

        void HandleStateChanged(IState previous, IState next)
        {
            // "!" when the enemy starts hunting (not when switching between hunting states).
            bool nowHunting = brain.IsHunting;
            if (nowHunting && !wasHunting) exclamationTimer = 0.8f;
            wasHunting = nowHunting;
        }

        void HandleHurt()
        {
            hurtFlashTimer = 0.2f;
            if (hurtParticles != null) hurtParticles.Play();
        }

        void Update()
        {
            float t = Time.time + phase;
            bool fleeing = brain.IsFleeing;
            bool hunting = brain.IsHunting;

            // Bob and face.
            float speedBoost = hunting ? 2f : 1f;
            body.transform.localPosition = bodyBase + Vector3.up * Mathf.Sin(t * bobSpeed * speedBoost) * bobAmplitude;
            Vector2 facing = brain.Mover.Facing;
            if (Mathf.Abs(facing.x) > 0.1f) body.flipX = facing.x < 0f;
            eyes.transform.localPosition = eyesBase + body.transform.localPosition - bodyBase + (Vector3)(facing * eyeLookDistance);

            // Eye colour from state + awareness.
            Color eyeColor;
            if (fleeing) eyeColor = fleeingEyes;
            else if (hunting) eyeColor = huntingEyes;
            else eyeColor = Color.Lerp(calmEyes, suspiciousEyes, brain.Perception.Awareness);
            if (brain.IsHolding) eyeColor *= 0.75f + 0.25f * Mathf.Sin(t * 20f);
            eyes.color = eyeColor;

            // Weight wind-up: swell and glow before the throw (telegraph).
            float swell = 0f;
            if (brain is WeightBrain weight && weight.Machine.Current == weight.Attack)
                swell = weight.Attack.WindupProgress;
            body.transform.localScale = bodyScale * (1f + swell * 0.2f);
            if (swell > 0f) eyes.color = Color.Lerp(eyes.color, Color.white, swell);

            // Body: fade a bit while fleeing, flash when hurt.
            hurtFlashTimer -= Time.deltaTime;
            Color bodyColor = hurtFlashTimer > 0f ? new Color(1f, 0.95f, 0.7f) : Color.white;
            bodyColor.a = fleeing ? 0.55f : 1f;
            body.color = bodyColor;

            UpdateIcon();

            if (loopSound != null) loopSound.SetVolumeMultiplier(hunting ? 1.4f : fleeing ? 0.3f : 0.7f);
        }

        void UpdateIcon()
        {
            if (stateIcon == null) return;
            exclamationTimer -= Time.deltaTime;

            if (exclamationTimer > 0f)
            {
                stateIcon.sprite = exclamationIcon;
                stateIcon.color = huntingEyes;
                stateIcon.enabled = true;
            }
            else if (brain.IsInvestigating || (brain.IsPatrolling && brain.Perception.IsSuspicious))
            {
                stateIcon.sprite = questionIcon;
                stateIcon.color = suspiciousEyes;
                stateIcon.enabled = true;
            }
            else stateIcon.enabled = false;
        }
    }
}
