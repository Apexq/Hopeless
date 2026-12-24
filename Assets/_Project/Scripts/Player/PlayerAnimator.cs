using UnityEngine;

namespace Hopeless.Player
{
    /// <summary>
    /// Feeds the Animator: Speed drives the idle/walk blend tree, Dashing, Hit and Attack drive action states.
    /// Also flips the sprite to face the movement direction.
    /// </summary>
    public class PlayerAnimator : MonoBehaviour
    {
        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int DashingId = Animator.StringToHash("Dashing");
        static readonly int HitId = Animator.StringToHash("Hit");
        static readonly int AttackId = Animator.StringToHash("Attack");
        static readonly int HeavyId = Animator.StringToHash("Heavy");

        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] PlayerMotor motor;
        [SerializeField] PlayerHitReaction hitReaction;
        [SerializeField] Hope.HopeSystem hope;
        [SerializeField] PlayerAttack attack;

        void OnEnable()
        {
            if (hitReaction != null) hitReaction.OnHit += PlayHit;
            if (attack != null) attack.OnAttack += PlayAttack;
        }

        void OnDisable()
        {
            if (hitReaction != null) hitReaction.OnHit -= PlayHit;
            if (attack != null) attack.OnAttack -= PlayAttack;
        }

        void PlayHit() => animator.SetTrigger(HitId);
        void PlayAttack(Vector2 direction, int hits) => animator.SetTrigger(AttackId);

        void Update()
        {
            if (animator == null || motor == null) return;

            animator.SetFloat(SpeedId, motor.SpeedNormalized);
            animator.SetBool(DashingId, motor.IsDashing);
            if (hope != null) animator.SetBool(HeavyId, hope.Tier == Hope.HopeTier.Heavy);

            if (Mathf.Abs(motor.Facing.x) > 0.1f)
                spriteRenderer.flipX = motor.Facing.x < 0f;
        }
    }
}
