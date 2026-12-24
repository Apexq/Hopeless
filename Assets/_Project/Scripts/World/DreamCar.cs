using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Hopeless.World
{
    /// <summary>
    /// The car of the nightmare: comes down the side road, hits Kuzgun, brakes and stops askew.
    /// NightmarePrologue moves it; this class only knows how the car looks (body, headlights, brake lights).
    /// The object's position is the middle of the front bumper, so "where is it" is also "what does it hit".
    /// </summary>
    public class DreamCar : MonoBehaviour
    {
        [SerializeField] SpriteRenderer body;
        [SerializeField] Sprite damagedSprite;
        [Tooltip("Glows drawn above the darkness: the car is seen coming from far away.")]
        [SerializeField] SpriteRenderer[] headlights;
        [SerializeField] SpriteRenderer[] brakeLights;
        [Tooltip("The beam on the road.")]
        [SerializeField] Light2D beam;
        [Tooltip("A weak light on the car itself, so its body can be seen at night.")]
        [SerializeField] Light2D bodyLight;
        [SerializeField] float beamIntensity = 3f;
        [SerializeField] float bodyLightIntensity = 0.5f;

        bool braking;
        bool damaged;

        void Awake() => gameObject.SetActive(false);

        public void Show(Vector2 bumper)
        {
            gameObject.SetActive(true);
            Drive(bumper, 0f);
            SetLights(1f);
        }

        public void Hide() => gameObject.SetActive(false);

        public void Drive(Vector2 bumper, float angle)
        {
            transform.SetPositionAndRotation(bumper, Quaternion.Euler(0f, 0f, angle));
        }

        /// <summary>The driver stands on the brakes: the red lights come on.</summary>
        public void Brake()
        {
            braking = true;
            SetLights(1f);
        }

        /// <summary>The impact: dented bonnet, cracked windscreen, the headlight on Kuzgun's side goes out.</summary>
        public void Damage()
        {
            damaged = true;
            body.sprite = damagedSprite;
            SetLights(1f);
        }

        /// <summary>All lights together, 1 = on, 0 = off.</summary>
        public void SetLights(float strength)
        {
            for (int i = 0; i < headlights.Length; i++)
                SetAlpha(headlights[i], damaged && i == 0 ? 0f : strength);
            foreach (SpriteRenderer light in brakeLights) SetAlpha(light, braking ? strength : 0f);
            beam.intensity = beamIntensity * strength * (damaged ? 0.5f : 1f);
            bodyLight.intensity = bodyLightIntensity * strength;
        }

        static void SetAlpha(SpriteRenderer sprite, float alpha)
        {
            Color c = sprite.color;
            c.a = alpha;
            sprite.color = c;
        }
    }
}
