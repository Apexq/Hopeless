using System;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// The night passes as you get closer to the exit: progress (0..1) is how far along the level
    /// you have come, and it is shown as a clock (03:00 -> 05:45). It never goes backwards.
    /// </summary>
    public class LevelClock : MonoBehaviour
    {
        [SerializeField] Transform player;
        [SerializeField] Transform start;
        [SerializeField] Transform exit;
        [SerializeField] int startMinutes = 3 * 60;
        [SerializeField] int endMinutes = 3 * 60 + 40;

        float totalDistance;
        int lastMinute = -1;

        public float Progress { get; private set; }
        public int Minutes => Mathf.RoundToInt(Mathf.Lerp(startMinutes, endMinutes, Progress));

        public event Action<float> OnProgressChanged;
        /// <summary>(minutes since midnight)</summary>
        public event Action<int> OnMinuteChanged;

        void Start()
        {
            totalDistance = Mathf.Max(1f, Vector2.Distance(start.position, exit.position));
            Publish();
        }

        void Update()
        {
            float remaining = Vector2.Distance(player.position, exit.position);
            float progress = Mathf.Clamp01(1f - remaining / totalDistance);
            if (progress <= Progress + 0.001f) return;

            Progress = progress;
            OnProgressChanged?.Invoke(Progress);
            Publish();
        }

        void Publish()
        {
            int minute = Minutes;
            if (minute == lastMinute) return;
            lastMinute = minute;
            OnMinuteChanged?.Invoke(minute);
        }

        public static string Format(int minutes) => $"{minutes / 60:00}:{minutes % 60:00}";
    }
}
