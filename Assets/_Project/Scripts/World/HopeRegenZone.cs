using Hopeless.Audio;
using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>A calm place (the stray cat) that slowly restores hope while you stay close.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class HopeRegenZone : MonoBehaviour
    {
        [SerializeField] float hopePerSecond = 5f;
        [SerializeField] AudioClip enterClip;
        [SerializeField] LoopingSoundEmitter loop;

        HopeSystem inside;

        void OnTriggerEnter2D(Collider2D other)
        {
            HopeSystem hope = other.GetComponentInParent<HopeSystem>();
            if (hope == null || inside != null) return;
            inside = hope;
            inside.AddRegenSource(hopePerSecond);
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfxAt(enterClip, transform.position);
            if (loop != null) loop.SetVolumeMultiplier(1.5f);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (inside == null || other.GetComponentInParent<HopeSystem>() != inside) return;
            inside.RemoveRegenSource(hopePerSecond);
            inside = null;
            if (loop != null) loop.SetVolumeMultiplier(1f);
        }
    }
}
