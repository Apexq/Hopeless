using System;
using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.World
{
    public enum WavePhase { Calm, Warning, Active }

    /// <summary>
    /// Umutsuzluk dalgası: every now and then despair rolls over Alihan.
    ///   Calm (interval) -> Warning (the dark rolls in, "run to a light") -> Active (hope drains fast) -> Calm ...
    /// Standing in lamp light protects from it. In the dark, the wave also gives Alihan's position away:
    /// it emits a noise, so nearby enemies come to look (through the same NoiseSystem as footsteps).
    /// </summary>
    public class DespairWave : MonoBehaviour
    {
        [SerializeField] HopeSystem hope;

        [Header("Timing (seconds)")]
        [SerializeField] float interval = 38f;
        [SerializeField] float warningTime = 5f;
        [SerializeField] float activeTime = 6f;

        [Header("Effect")]
        [Tooltip("Extra hope lost per second while the wave is active and the player is not in lamp light.")]
        [SerializeField] float drainPerSecond = 3.5f;
        [Tooltip("How far enemies sense the player at the start of the wave.")]
        [SerializeField] float revealRadius = 9f;

        float timer;
        float phaseLength = 1f;

        public WavePhase Phase { get; private set; } = WavePhase.Calm;
        /// <summary>0..1: how much of the current phase is over (the view and the countdown bar use it).</summary>
        public float PhaseProgress => Mathf.Clamp01(1f - timer / phaseLength);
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

        void Start() => timer = phaseLength = interval;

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
            timer = phaseLength = duration;
            OnPhaseChanged?.Invoke(next);
        }

        /// <summary>No more waves: a story scene is playing (Ece's door).</summary>
        public void StopForStory()
        {
            if (Phase != WavePhase.Calm) Restart();
            enabled = false;
        }

        /// <summary>After running out of hope the player gets a full calm period again.</summary>
        void Restart() => SetPhase(WavePhase.Calm, interval);
    }
}
