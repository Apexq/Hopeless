using System.Collections;
using Hopeless.CameraSystem;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// Scene 3. Ece does not get up... then she does, as a shadow: "Senin yüzünden." Then the guilt: the voices
    /// pile up from every side, faster and louder ("Ece öldü.", "Yavaşlamadın.", "Katil."), Alihan: "Hayır...
    /// Hayır, ben...". Hope is pulled down, so the circle of view closes and the heartbeat gets loud. Shadows
    /// close in, and the fallen bike's headlight flares up until everything is white.
    /// (The voice lies: Ece is alive.)
    /// </summary>
    public class NightmareCollapse : NightmareScene
    {
        [SerializeField] NightmareShadows shadows;

        [Header("Ece")]
        [Tooltip("Alihan, when she does not get up.")]
        [SerializeField] string callsEce;
        [Tooltip("The first voice in his head, and its subtitle.")]
        [SerializeField] AudioClip shadowVoice;
        [SerializeField] string shadowWords;

        [Header("Guilt")]
        [Tooltip("Seconds the voices pile up before the sting starts.")]
        [SerializeField] float guiltSeconds = 5f;
        [SerializeField] string[] guiltLines;
        [SerializeField] AudioClip[] guiltClips;
        [SerializeField] string denial;

        [Header("Collapse")]
        [SerializeField] AudioClip sting;
        [Tooltip("Same length as the sting sound, which ends exactly at the white flash.")]
        [SerializeField] float collapseSeconds = 4.5f;

        float nextVoice;   // when the next voice of guilt speaks
        int line;          // which one

        public override IEnumerator Play()
        {
            yield return EceRises();
            shadows.Spawn();
            nextVoice = 0.2f;
            line = 0;
            yield return Guilt();
            yield return EverythingTurnsWhite();
        }

        /// <summary>"ECE!" She does not move... then she gets up, as a shadow, with the voice from his head.</summary>
        IEnumerator EceRises()
        {
            stage.AlihanSays(callsEce, 2f);
            yield return stage.Hold(0.8f);
            bike.TurnEceIntoShadow();
            stage.Voice(shadowWords, shadowVoice, 1f, 0f);
            Quaternion lying = bike.Ece.rotation;
            const float rising = 2.4f;
            for (float t = 0f; t < rising; t += Time.deltaTime)
            {
                stage.HoldHope();
                stage.LookAtCrash();
                bike.Ece.rotation = Quaternion.Slerp(lying, Quaternion.identity, Mathf.SmoothStep(0f, 1f, t / 0.9f));
                bike.FadeRider(1f - t / rising);
                yield return null;
            }
            bike.FadeRider(0f);
        }

        /// <summary>The shadows come, and the voices pile up from every side, faster and louder.</summary>
        IEnumerator Guilt()
        {
            bool denied = false;
            for (float t = 0f; t < guiltSeconds; t += Time.deltaTime)
            {
                CloseIn(t);
                if (!denied && t > 2.2f) { denied = true; stage.AlihanSays(denial, 2.4f); }
                yield return null;
            }
        }

        /// <summary>The rising sting, every voice at once, and the headlight swells until everything is white.</summary>
        IEnumerator EverythingTurnsWhite()
        {
            stage.Sound(sting, 1f);
            bike.PrepareFlare(transform);
            float shake = 0f;
            for (float t = 0f; t < collapseSeconds; t += Time.deltaTime)
            {
                CloseIn(guiltSeconds + t);
                float k = t / collapseSeconds;
                bike.Flare(Mathf.Pow(Mathf.InverseLerp(0.55f, 1f, k), 2f));   // dim at first, then it swells

                shake += Time.deltaTime;
                if (shake > 0.1f)                                             // the shaking grows towards the end
                {
                    shake = 0f;
                    CameraShake.Add(0.06f + 0.3f * k * k);
                }
                yield return null;
            }
        }

        /// <summary>One frame of the dark closing in; time runs through the guilt and the sting together.</summary>
        void CloseIn(float time)
        {
            float k = time / (guiltSeconds + collapseSeconds);
            stage.Darken(k);
            car.SetLights(1f - Mathf.Clamp01(k * 2f));   // the car sinks into the dark: only the guilt is left
            shadows.CloseIn(stage.PlayerPosition, time, k);
            GuiltVoices(time, k);
        }

        /// <summary>
        /// The guilt speaks: the next line, from a random side, a little louder each time, with less and less
        /// time between them (1.3 s at first, 0.25 s at the end, when they overlap into a chorus).
        /// </summary>
        void GuiltVoices(float time, float k)
        {
            if (time < nextVoice || guiltLines.Length == 0) return;
            int i = line % guiltLines.Length;
            float pan = Random.Range(0.3f, 0.9f) * (line % 2 == 0 ? -1f : 1f);
            stage.Voice(guiltLines[i], guiltClips[i], Mathf.Lerp(0.55f, 1f, k), pan, chorus: true);
            line++;
            nextVoice = time + Mathf.Lerp(1.3f, 0.25f, k);
        }
    }
}
