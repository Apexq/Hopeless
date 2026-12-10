using Hopeless.Audio;
using Hopeless.Core;
using UnityEngine;

namespace Hopeless.Player
{
    /// <summary>
    /// Footsteps: while walking the player makes a small noise every few steps that enemies can hear.
    /// Hiding your light (dim) makes you silent.
    /// </summary>
    public class PlayerNoiseEmitter : MonoBehaviour
    {
        [SerializeField] PlayerMotor motor;
        [SerializeField] PlayerDim dim;
        [SerializeField] AudioClip footstepClip;
        [SerializeField, Range(0f, 1f)] float footstepVolume = 0.25f;

        float timer;

        void Update()
        {
            if (motor == null || motor.IsDashing) return;

            float speed01 = motor.SpeedNormalized;
            if (speed01 < 0.25f) { timer = 0f; return; }

            timer += Time.deltaTime * speed01;
            if (timer < motor.Config.footstepInterval) return;
            timer = 0f;

            bool silent = dim != null && dim.IsDimmed;
            if (!silent)
                NoiseSystem.Emit(transform.position, motor.Config.footstepNoiseRadius, NoiseType.Footstep, gameObject);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySfx(footstepClip, silent ? footstepVolume * 0.3f : footstepVolume, 0.15f);
        }
    }
}
