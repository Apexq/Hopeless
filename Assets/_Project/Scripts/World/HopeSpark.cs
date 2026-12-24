using Hopeless.Audio;
using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// What is left of a dissolved shadow: a small light. It hangs in the air, and flies to Alihan when he is
    /// near, giving back a little hope. Fades away if nobody takes it.
    /// </summary>
    public class HopeSpark : MonoBehaviour
    {
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] AudioClip collectClip;
        [SerializeField] float magnetRadius = 3.5f;
        [SerializeField] float acceleration = 22f;
        [SerializeField] float lifetime = 12f;
        [Tooltip("Stays where it is this long first, so you see where it came from.")]
        [SerializeField] float hoverTime = 0.35f;

        HopeSystem target;
        float amount;
        float age;
        float speed;

        public void Launch(HopeSystem player, float hope)
        {
            target = player;
            amount = hope;
        }

        void Update()
        {
            age += Time.deltaTime;
            float pulse = 1f + 0.2f * Mathf.Sin(age * 9f);
            sprite.transform.localScale = Vector3.one * pulse * Mathf.Clamp01((lifetime - age) * 2f);
            if (age >= lifetime || target == null) { Destroy(gameObject); return; }
            if (age < hoverTime) return;

            Vector2 toPlayer = target.transform.position - transform.position;
            if (toPlayer.magnitude > magnetRadius && speed <= 0f) return;   // once it started flying it does not give up

            speed += acceleration * Time.deltaTime;
            transform.position = Vector2.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
            if (toPlayer.magnitude > 0.25f) return;

            target.Add(amount);
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(collectClip, 0.5f);
            Destroy(gameObject);
        }
    }
}
