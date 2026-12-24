using Hopeless.Audio;
using UnityEngine;

namespace Hopeless.AI
{
    /// <summary>
    /// The same warning before every enemy attack: a red ring closes in on the attacker and a big "!" jumps up over it.
    /// When the ring is closed, it strikes. It reads EnemyBrain.WindupProgress, so it works for every enemy type,
    /// and it is drawn above the darkness: with little hope left the warning is still visible.
    /// </summary>
    public class AttackWarning : MonoBehaviour
    {
        [SerializeField] EnemyBrain brain;
        [SerializeField] SpriteRenderer ring;
        [SerializeField] SpriteRenderer mark;
        [Tooltip("Played when the warning starts (optional).")]
        [SerializeField] AudioClip clip;
        [SerializeField] float startScale = 0.8f;
        [SerializeField] float endScale = 0.24f;
        [SerializeField] Color earlyColor = new Color(1f, 0.55f, 0.2f);
        [SerializeField] Color lateColor = new Color(1f, 0.08f, 0.12f);

        bool showing;
        Vector3 markScale;

        void Awake()
        {
            markScale = mark.transform.localScale;
            ring.enabled = mark.enabled = false;
        }

        void Update()
        {
            float windup = brain.WindupProgress;
            bool show = windup > 0f;
            if (show != showing)
            {
                showing = show;
                ring.enabled = mark.enabled = show;
                if (show && AudioManager.Instance != null) AudioManager.Instance.PlaySfxAt(clip, transform.position);
            }
            if (!show) return;

            Color color = Color.Lerp(earlyColor, lateColor, windup);
            ring.color = mark.color = color;
            ring.transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, windup);
            mark.transform.localScale = markScale * (1f + 0.5f * (1f - Mathf.Clamp01(windup * 4f)));   // pops up big, then settles
        }
    }
}
