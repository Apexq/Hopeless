using System.Collections;
using Hopeless.Audio;
using Hopeless.CameraSystem;
using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.Player
{
    /// <summary>
    /// Remembers the last safe ground position. When the player ends up in a pit (not dashing over it)
    /// they "fall": lose some hope and reappear at that safe spot.
    /// </summary>
    public class PlayerFall : MonoBehaviour
    {
        [SerializeField] PlayerMotor motor;
        [SerializeField] HopeSystem hope;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] AudioClip fallClip;
        [SerializeField] float hopeLost = 8f;
        [SerializeField] float safeDelay = 0.3f;

        int pitsTouching;
        float safeTimer;
        Vector2 lastSafePosition;
        bool falling;

        public bool IsFalling => falling;

        void Start() => lastSafePosition = transform.position;

        public void EnterPit() => pitsTouching++;
        public void ExitPit() => pitsTouching = Mathf.Max(0, pitsTouching - 1);

        void Update()
        {
            if (falling || motor.IsDashing || pitsTouching > 0) { safeTimer = 0f; return; }

            safeTimer += Time.deltaTime;
            if (safeTimer >= safeDelay) lastSafePosition = transform.position;
        }

        /// <summary>Called by a Pit when the player is over it without dashing.</summary>
        public void Fall()
        {
            if (falling || motor.IsDashing) return;
            StartCoroutine(FallRoutine());
        }

        IEnumerator FallRoutine()
        {
            falling = true;
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(fallClip);
            SetMotorEnabled(false);

            // Shrink into the pit.
            Vector3 startScale = spriteRenderer.transform.localScale;
            for (float t = 0f; t < 0.35f; t += Time.deltaTime)
            {
                spriteRenderer.transform.localScale = startScale * (1f - t / 0.35f);
                yield return null;
            }

            hope.Damage(hopeLost);
            pitsTouching = 0;
            motor.Teleport(lastSafePosition);
            spriteRenderer.transform.localScale = startScale;
            CameraShake.Add(0.25f);
            SetMotorEnabled(true);
            falling = false;
        }

        void SetMotorEnabled(bool value)
        {
            motor.enabled = value;
            if (!value) GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }
}
