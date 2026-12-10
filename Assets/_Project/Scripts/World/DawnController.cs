using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Hopeless.World
{
    /// <summary>The global light slowly turns from night blue to dawn pink as the clock advances.</summary>
    public class DawnController : MonoBehaviour
    {
        [SerializeField] LevelClock clock;
        [SerializeField] Light2D globalLight;
        [SerializeField] Camera targetCamera;
        [SerializeField] Gradient lightColor;
        [SerializeField] AnimationCurve intensity = AnimationCurve.Linear(0f, 0.12f, 1f, 0.5f);
        [SerializeField] Gradient backgroundColor;

        void OnEnable() { if (clock != null) clock.OnProgressChanged += Apply; }
        void OnDisable() { if (clock != null) clock.OnProgressChanged -= Apply; }

        void Start() => Apply(clock != null ? clock.Progress : 0f);

        void Apply(float progress)
        {
            if (globalLight != null)
            {
                globalLight.color = lightColor.Evaluate(progress);
                globalLight.intensity = intensity.Evaluate(progress);
            }
            if (targetCamera != null) targetCamera.backgroundColor = backgroundColor.Evaluate(progress);
        }
    }
}
