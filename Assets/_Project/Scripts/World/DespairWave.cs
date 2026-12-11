using System;
using Hopeless.Audio;
using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.World
{
    public enum WavePhase { Calm, Warning, Active }

    /// <summary>
    /// Umutsuzluk dalgası: every now and then despair rolls over Alihan.
    ///   Calm (interval) -> Warning (a horn, "run to a light") -> Active (hope drains fast) -> Calm ...
    /// Standing in lamp light protects from it. In the dark, the wave also gives Alihan's position away:
    /// it emits a noise, so nearby enemies come to look (through the same NoiseSystem as footsteps).
    /// </summary>
    public class DespairWave : MonoBehaviour
    {
        [SerializeField] HopeSystem hope;
        [SerializeField] AudioClip warningClip;

        [Header("Timing (seconds)")]
        [SerializeField] float interval = 38f;
        [SerializeField] float warningTime = 4f;
        [SerializeField] float activeTime = 6f;

        [Header("Effect")]
        [Tooltip("Extra hope lost per second while the wave is active and the player is not in lamp light.")]
        [SerializeField] float drainPerSecond = 3.5f;
        [Tooltip("How far enemies sense the player at the start of the wave.")]
        [SerializeField] float revealRadius = 9f;

        float timer;

        public WavePhase Phase { get; private set; } = WavePhase.Calm;
        /// <summary>True while lamp light protects the player.</summary>
        public bool IsSheltered =>
            PathGrid.Instance != null && PathGrid.Instance.IsLit((Vector2)hope.transform.position);

        public event Action<WavePhase> OnPhaseChanged;

        void OnEnable() => hope.OnDepleted += Restart;

        void OnDisable()
        {
            hope.OnDepleted -= Restart;
            hope.ExtraDrainPerSecond = 0f;
        }

        void Start() => timer = interval;

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f) NextPhase();

            hope.ExtraDrainPerSecond = Phase == WavePhase.Active && !IsSheltered ? drainPerSecond : 0f;
        }

        void NextPhase()
        {
            switch (Phase)
            {
                case WavePhase.Calm:
                    SetPhase(WavePhase.Warning, warningTime);
                    if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(warningClip, 0.7f);
                    break;
                case WavePhase.Warning:
                    SetPhase(WavePhase.Active, activeTime);
                    if (!IsSheltered)
                        NoiseSystem.Emit(hope.transform.position, revealRadius, NoiseType.Flare, hope.gameObject);
                    break;
                default:
                    SetPhase(WavePhase.Calm, interval);
                    break;
            }
        }

        void SetPhase(WavePhase next, float duration)
        {
            Phase = next;
            timer = duration;
            OnPhaseChanged?.Invoke(next);
        }

        /// <summary>After running out of hope the player gets a full calm period again.</summary>
        void Restart() => SetPhase(WavePhase.Calm, interval);
    }
}
