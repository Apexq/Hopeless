using Hopeless.Pathfinding;
using Hopeless.Player;
using Hopeless.World;
using UnityEngine;

namespace Hopeless.Hope
{
    /// <summary>
    /// Alihan's field of view: a circle around him that closes in as hope falls, with near-black outside.
    /// The numbers come from HopeConfig (visionRadius, visionDarkness); the DespairVision shader draws it
    /// on a quad that follows the camera.
    ///  - a light burst opens the circle for a moment,
    ///  - lamp light keeps a minimum radius, so lamps always feel safe,
    ///  - a despair wave squeezes it further.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer))]
    public class DespairVision : MonoBehaviour
    {
        static readonly int CenterId = Shader.PropertyToID("_Center");
        static readonly int RadiusId = Shader.PropertyToID("_Radius");
        static readonly int DarknessId = Shader.PropertyToID("_Darkness");

        [SerializeField] HopeSystem hope;
        [SerializeField] PlayerLight playerLight;
        [SerializeField] DespairWave wave;
        [SerializeField] Camera targetCamera;

        [SerializeField] float smoothTime = 0.45f;
        [Tooltip("Radius never gets smaller than this while standing in lamp light.")]
        [SerializeField] float lampRadius = 5f;
        [Tooltip("Lamp light adds this much on top of what your hope gives, so refilling hope at a lamp still widens the circle.")]
        [SerializeField] float lampBonus = 2f;
        [Tooltip("Extra radius at the peak of a light burst.")]
        [SerializeField] float flareRadius = 5f;
        [Tooltip("The radius is multiplied by this while a despair wave is active.")]
        [SerializeField, Range(0.3f, 1f)] float waveMultiplier = 0.7f;
        [Tooltip("How much the circle breathes at zero hope.")]
        [SerializeField, Range(0f, 0.3f)] float breathing = 0.08f;

        Material material;
        float radius, radiusVelocity;

        /// <summary>The radius currently shown, in world units.</summary>
        public float Radius => radius;

        /// <summary>Scripted scenes can move the circle away from Alihan and widen it (the nightmare's crash).</summary>
        public Vector2 CenterOffset { get; set; }
        public float ExtraRadius { get; set; }

        void Awake() => material = GetComponent<MeshRenderer>().material; // a runtime copy, the asset stays clean

        void OnDestroy() => Destroy(material);

        void Start()
        {
            radius = TargetRadius();
            Apply();
        }

        void LateUpdate()
        {
            radius = Mathf.SmoothDamp(radius, TargetRadius(), ref radiusVelocity, smoothTime);
            Apply();
        }

        float TargetRadius()
        {
            float r = hope.Config.visionRadius.Evaluate(hope.Normalized);
            if (wave != null && wave.Phase == WavePhase.Active) r *= waveMultiplier;
            bool inLampLight = PathGrid.Instance != null && PathGrid.Instance.IsLit((Vector2)hope.transform.position);
            // Before: Max(r, lampRadius). At a lamp the circle then stayed at 5 while hope went from 30% to 50%,
            // and shrank as soon as you stepped out: it looked like hope did not widen the view at all.
            return inLampLight ? Mathf.Max(r + lampBonus, lampRadius) : r;
        }

        void Apply()
        {
            // Much bigger than the view, so it covers any aspect ratio and camera shake.
            float size = targetCamera.orthographicSize * 2f * Mathf.Max(3f, targetCamera.aspect * 1.5f);
            Vector3 cam = targetCamera.transform.position;
            transform.position = new Vector3(cam.x, cam.y, 0f);
            transform.localScale = new Vector3(size, size, 1f);

            float breath = 1f + Mathf.Sin(Time.time * 2.4f) * breathing * (1f - hope.Normalized);
            material.SetVector(CenterId, hope.transform.position + new Vector3(CenterOffset.x, 0.2f + CenterOffset.y, 0f));
            material.SetFloat(RadiusId, radius * breath + playerLight.FlashAmount * flareRadius + ExtraRadius);
            material.SetFloat(DarknessId, hope.Config.visionDarkness.Evaluate(hope.Normalized));
        }
    }
}
