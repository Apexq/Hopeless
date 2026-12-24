using System;
using Hopeless.Core;
using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.Player
{
    /// <summary>
    /// Top-down movement with an acceleration curve, plus a dash with input buffering and i-frames.
    /// Hope, dimming and status effects scale speed, acceleration and dash distance:
    /// at low hope the character literally feels heavy.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMotor : MonoBehaviour
    {
        [SerializeField] PlayerMovementConfig config;
        [SerializeField] PlayerInputReader input;
        [SerializeField] HopeSystem hope;
        [SerializeField] PlayerStatusEffects status;
        [SerializeField] PlayerDim dim;
        [SerializeField] TrailRenderer dashTrail;

        Rigidbody2D body;

        // Walking
        float speedProgress;          // 0..1 position on the acceleration curve
        Vector2 moveDirection = Vector2.down;

        // Dash
        float dashBufferedAt = -10f;
        float dashReadyAt;
        float dashEndsAt;
        Vector2 dashVelocity;

        public bool IsDashing { get; private set; }
        public Vector2 Facing { get; private set; } = Vector2.down;
        public Vector2 Velocity => body.linearVelocity;
        public float SpeedNormalized => config.maxSpeed > 0f ? body.linearVelocity.magnitude / config.maxSpeed : 0f;
        public PlayerMovementConfig Config => config;

        /// <summary>0 right after a dash, 1 when the next dash is ready (the HUD shows it as a filling circle).</summary>
        public float DashCooldownProgress =>
            IsDashing ? 0f : config.dashCooldown <= 0f ? 1f : Mathf.Clamp01(1f - (dashReadyAt - Time.time) / config.dashCooldown);

        /// <summary>Scripted scenes can slow Alihan down (in the nightmare his legs are heavy). 1 = normal.</summary>
        public float ExternalSpeedMultiplier { get; set; } = 1f;

        public event Action<Vector2> OnDashStarted;
        public event Action OnDashEnded;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            if (dashTrail != null) dashTrail.emitting = false;
        }

        void OnEnable() { if (input != null) input.DashPressed += BufferDash; }
        void OnDisable() { if (input != null) input.DashPressed -= BufferDash; }

        void BufferDash() => dashBufferedAt = Time.time;

        void Update()
        {
            // A dash pressed slightly too early (during cooldown) is remembered for dashBufferTime.
            bool buffered = Time.time - dashBufferedAt <= config.dashBufferTime;
            if (buffered && !IsDashing && Time.time >= dashReadyAt)
            {
                dashBufferedAt = -10f;
                StartDash();
            }
        }

        void FixedUpdate()
        {
            if (IsDashing)
            {
                body.linearVelocity = dashVelocity;
                if (Time.time >= dashEndsAt) EndDash();
                return;
            }

            Vector2 inputDir = input != null ? input.Move : Vector2.zero;
            float hopeN = hope != null ? hope.Normalized : 1f;
            HopeConfig hc = hope != null ? hope.Config : null;

            float accelMultiplier = hc != null ? hc.accelerationTimeMultiplier.Evaluate(hopeN) : 1f;
            if (status != null && status.IsHeavy) accelMultiplier *= 1.5f;

            if (inputDir.sqrMagnitude > 0.01f)
            {
                moveDirection = inputDir.normalized;
                Facing = moveDirection;
                speedProgress += Time.fixedDeltaTime / Mathf.Max(0.01f, config.accelerationTime * accelMultiplier);
            }
            else
            {
                speedProgress -= Time.fixedDeltaTime / Mathf.Max(0.01f, config.decelerationTime);
            }
            speedProgress = Mathf.Clamp01(speedProgress);

            float speed = config.maxSpeed * CurrentSpeedMultiplier(hc, hopeN);
            float stickAmount = Mathf.Max(inputDir.magnitude, 0.0001f);
            if (inputDir.sqrMagnitude <= 0.01f) stickAmount = 1f; // keep gliding to a stop in the last direction

            body.linearVelocity = moveDirection * (config.accelerationCurve.Evaluate(speedProgress) * speed * stickAmount);
        }

        float CurrentSpeedMultiplier(HopeConfig hc, float hopeN)
        {
            float m = hc != null ? hc.moveSpeedMultiplier.Evaluate(hopeN) : 1f;
            if (status != null) m *= status.SpeedMultiplier;
            m *= ExternalSpeedMultiplier;
            if (dim != null && dim.IsDimmed) m *= config.dimSpeedMultiplier;
            return m;
        }

        void StartDash()
        {
            Vector2 dir = input != null && input.Move.sqrMagnitude > 0.01f ? input.Move.normalized : Facing;
            float distance = config.dashDistance;
            if (hope != null) distance *= hope.Config.dashDistanceMultiplier.Evaluate(hope.Normalized);
            if (status != null && status.IsHeavy) distance *= 0.75f;

            IsDashing = true;
            dashVelocity = dir * (distance / config.dashDuration);
            dashEndsAt = Time.time + config.dashDuration;
            Facing = dir;
            moveDirection = dir;

            if (hope != null) hope.DamageBlocked = true; // i-frames
            if (dashTrail != null) { dashTrail.Clear(); dashTrail.emitting = true; }

            NoiseSystem.Emit(body.position, config.dashNoiseRadius, NoiseType.Dash, gameObject);
            OnDashStarted?.Invoke(dir);
        }

        void EndDash()
        {
            IsDashing = false;
            dashReadyAt = Time.time + config.dashCooldown;
            speedProgress = 1f; // come out of the dash already moving, feels snappier
            body.linearVelocity = dashVelocity.normalized * config.maxSpeed;

            if (hope != null) hope.DamageBlocked = false;
            if (dashTrail != null) dashTrail.emitting = false;
            OnDashEnded?.Invoke();
        }

        /// <summary>Turns to look somewhere (at what he is hitting).</summary>
        public void Face(Vector2 direction)
        {
            if (direction.sqrMagnitude > 0.0001f) Facing = direction.normalized;
        }

        /// <summary>Instantly moves the player (checkpoints, falling into a pit).</summary>
        public void Teleport(Vector2 position)
        {
            if (IsDashing) EndDash();
            body.position = position;
            transform.position = position;
            body.linearVelocity = Vector2.zero;
            speedProgress = 0f;
        }
    }
}
