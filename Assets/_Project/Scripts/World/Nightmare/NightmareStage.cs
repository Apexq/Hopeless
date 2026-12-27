using System.Collections;
using Hopeless.Audio;
using Hopeless.CameraSystem;
using Hopeless.Hope;
using Hopeless.Player;
using Hopeless.UI;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Hopeless.World
{
    /// <summary>
    /// What every scene of the nightmare needs: Alihan, the camera, the circle of view, light, rain, sound,
    /// and the two speech bubbles. The scenes decide what happens; this class knows how to do it.
    /// It also remembers how the real level looked, so waking up can put everything back.
    ///
    /// Sound design: one thing at a time, in the order things happen, so the player can tell what they
    /// hear. The music steps back for the voices and is gone before the crash. Every voice has a subtitle.
    /// </summary>
    public class NightmareStage : MonoBehaviour
    {
        [Header("Alihan")]
        [SerializeField] PlayerMotor player;
        [SerializeField] SpriteRenderer playerSprite;
        [SerializeField] HopeSystem hope;
        [Tooltip("Hope is held here during the dream (big enough circle to see the motorbike).")]
        [SerializeField] float dreamHope = 72f;

        [Header("What is seen")]
        [SerializeField] CameraFollow2D cameraFollow;
        [Tooltip("The circle of view: moved towards the crash so it can be seen.")]
        [SerializeField] DespairVision vision;
        [SerializeField] Light2D globalLight;
        [SerializeField] Color dreamLightColor = new Color(0.65f, 0.16f, 0.2f);
        [SerializeField] float dreamLightIntensity = 0.32f;
        [Tooltip("Full-screen image used for the fade in and the white flash.")]
        [SerializeField] Image screenFlash;
        [SerializeField] ParticleSystem rain;

        [Header("What is heard and said")]
        [Tooltip("The sound of the rain (stops with the dream).")]
        [SerializeField] AudioSource rainSound;
        [Tooltip("Plays the voices with subtitles; its random whispers are kept quiet during the dream.")]
        [SerializeField] DespairWhispers whispers;
        [Tooltip("Speech bubbles: Alihan's own words and Ece's.")]
        [SerializeField] SpeechBubble alihanBubble;
        [SerializeField] SpeechBubble eceBubble;
        [SerializeField] Transform ece;

        [Header("The road")]
        [Tooltip("Where the car hits the bike (x), just before the side road's middle.")]
        [SerializeField] float crashX;

        // How the real level was before the dream.
        Vector2 bedside;
        float realHope;
        Color realLight;
        float realIntensity;

        public float CrashX => crashX;
        public Vector2 PlayerPosition => player.transform.position;
        public SpriteRenderer PlayerSprite => playerSprite;

        // ---------- between reality and the dream ----------

        public void RememberReality()
        {
            bedside = player.transform.position;
            realHope = hope.Current;
            realLight = globalLight.color;
            realIntensity = globalLight.intensity;
        }

        /// <summary>To the night street: red light, rain, and legs that can not run.</summary>
        public void EnterDream(Vector2 start, float legs)
        {
            player.Teleport(start);
            player.ExternalSpeedMultiplier = legs;
            cameraFollow.SnapToTarget();
            globalLight.color = dreamLightColor;
            globalLight.intensity = dreamLightIntensity;
            whispers.Silenced = true;   // no random voices: the dream has its own
            rain.Play();
            SetRainVolume(0.35f);
            rainSound.Play();
        }

        /// <summary>Back to the bed, with the hope and the light he fell asleep with.</summary>
        public void LeaveDream()
        {
            SetFocus(Vector2.zero, 0f);
            alihanBubble.Hide();
            eceBubble.Hide();
            rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            rainSound.Stop();
            player.ExternalSpeedMultiplier = 1f;
            player.Teleport(bedside);
            cameraFollow.SnapToTarget();
            globalLight.color = realLight;
            globalLight.intensity = realIntensity;
            hope.Restore(realHope, 0f);
            whispers.Silenced = false;
        }

        // ---------- hope ----------

        /// <summary>The dream decides how hopeful Alihan is, not the normal drain. Called every frame.</summary>
        public void HoldHope() => HoldHope(dreamHope);
        void HoldHope(float value) => hope.Restore(value, 0f);

        /// <summary>Waits, while the dream keeps hope where it is.</summary>
        public IEnumerator Hold(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                HoldHope();
                yield return null;
            }
        }

        // ---------- camera, view and light ----------

        /// <summary>
        /// The camera and the circle of view move to between Alihan and the crossroads, and the circle widens,
        /// so the whole crash is on screen and out of the darkness.
        /// </summary>
        public void LookAtCrash()
        {
            float middle = Mathf.Clamp((crashX + 2f - PlayerPosition.x) * 0.5f, 0f, 7f);
            SetFocus(new Vector2(middle, 0f), Mathf.MoveTowards(vision.ExtraRadius, 3f, Time.deltaTime * 3f));
        }

        /// <summary>
        /// The dark closes in (k: 0 -> 1): hope falls, so the circle of view shrinks and the heartbeat rises;
        /// the light goes, the camera comes back to Alihan and the rain steps back.
        /// </summary>
        public void Darken(float k)
        {
            HoldHope(Mathf.Lerp(dreamHope, 2f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(k * 1.3f))));
            globalLight.intensity = Mathf.Lerp(dreamLightIntensity, 0.05f, k);
            SetFocus(Vector2.Lerp(cameraFollow.FocusOffset, Vector2.zero, Time.deltaTime * 2f), Mathf.Lerp(3f, 0f, k * 3f));
            SetRainVolume(Mathf.Lerp(0.35f, 0.1f, k));
        }

        void SetFocus(Vector2 offset, float extraRadius)
        {
            cameraFollow.FocusOffset = offset;
            vision.CenterOffset = offset;
            vision.ExtraRadius = extraRadius;
        }

        public void SetFlash(Color color, float alpha)
        {
            color.a = alpha;
            screenFlash.color = color;
        }

        /// <summary>Fades the full-screen colour. Game time, so the pause menu also pauses the fade.</summary>
        public void FadeFlash(Color color, float from, float to, float seconds) => StartCoroutine(FlashRoutine(color, from, to, seconds));

        IEnumerator FlashRoutine(Color color, float from, float to, float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                SetFlash(color, Mathf.Lerp(from, to, t / seconds));
                yield return null;
            }
            SetFlash(color, to);
        }

        // ---------- words and sounds ----------

        /// <summary>Alihan says something: a speech bubble over his head.</summary>
        public void AlihanSays(string words, float seconds) => alihanBubble.Show(player.transform, words, seconds, 0.95f);

        /// <summary>Ece says something: only a speech bubble over her head (no voice, it is a memory).</summary>
        public void EceSays(string words, float seconds) => eceBubble.Show(ece, words, seconds, 1.1f);

        /// <summary>
        /// A voice in his head: played from the given side, with its words on screen as a whisper.
        /// In a chorus the voices talk over each other on purpose.
        /// </summary>
        public void Voice(string words, AudioClip clip, float volume, float pan, bool chorus = false) => whispers.Say(words, clip, volume, pan, chorus: chorus);

        public void Sound(AudioClip clip, float volume)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(clip, volume, 0f);
        }

        /// <summary>1 = full music, 0 = none: the music makes room for what matters.</summary>
        public void DuckMusic(float level)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetMusicDuck(level);
        }

        /// <summary>Starts this music, or silence when there is no clip.</summary>
        public void ChangeMusic(AudioClip music)
        {
            if (AudioManager.Instance == null) return;
            if (music != null) AudioManager.Instance.ChangeMusic(music);
            else AudioManager.Instance.StopMusic();
        }

        void SetRainVolume(float volume) => rainSound.volume = volume * AudioManager.SfxVolume;

        // ---------- Alihan ----------

        /// <summary>He jumps: startled in the dream, out of bed when he wakes up.</summary>
        public void Hop() => StartCoroutine(HopRoutine());

        IEnumerator HopRoutine()
        {
            Transform t = playerSprite.transform;
            Vector3 rest = t.localPosition;
            for (float time = 0f; time < 0.3f; time += Time.deltaTime)
            {
                float k = time / 0.3f;
                t.localPosition = rest + Vector3.up * (4f * k * (1f - k) * 0.35f);
                yield return null;
            }
            t.localPosition = rest;
        }
    }
}
