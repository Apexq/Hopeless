using System.Collections;
using Hopeless.CameraSystem;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// Scene 1. A night street in the rain, shops on both sides. Kuzgun (his motorbike) waits ahead with its
    /// headlight on and the engine running, and on it... Alihan himself, the Alihan of that night, with Ece on
    /// the back seat. He jumps ("!"): "Kuzgun?! O... ben miyim?". Ece laughs "Hadi Alihan! Daha hızlı!" to the
    /// one riding. He watches it happen again.
    ///
    /// Their words are speech bubbles only (no voices yet: they come after the crash). Walking to them does not
    /// help: his legs are heavy, like in a dream, and they keep sliding away. The scene ends when he has almost
    /// caught up, or after a time limit.
    /// </summary>
    public class NightmareDream : NightmareScene
    {
        [SerializeField] Transform dreamStart;
        [Tooltip("Walking speed in the dream (heavy legs), so the conversation fits before you reach them.")]
        [SerializeField, Range(0.3f, 1f)] float dreamLegs = 0.5f;
        [Tooltip("It slides away so it always stays this far in front of you.")]
        [SerializeField] float lead = 5f;
        [SerializeField] float slideSpeed = 3.8f;
        [Tooltip("If the player never reaches it, the crash comes anyway after this many seconds.")]
        [SerializeField] float dreamTimeout = 28f;

        [Header("Words")]
        [Tooltip("Alihan sees Kuzgun, then Ece on it, then it slips away.")]
        [SerializeField] string seesKuzgun;
        [SerializeField] string seesEce;
        [SerializeField] string slipsAway;
        [Tooltip("Ece, laughing on the back seat.")]
        [SerializeField] string eceCalls;

        [SerializeField] AudioClip music;

        int talk;         // how far the conversation has got
        float nextLine;   // when the next line comes

        /// <summary>Where the bike waits for him, a run-up before the crossroads.</summary>
        float WaitX => stage.CrashX - 6.5f;

        public override IEnumerator Play()
        {
            stage.EnterDream(dreamStart.position, dreamLegs);
            stage.ChangeMusic(music);
            stage.DuckMusic(0.5f);   // a low drone under the rain and the engine
            bike.StartEngine();
            stage.FadeFlash(Color.black, 1f, 0f, 1.8f);

            bool slipped = false, slipLine = false;
            talk = 0;
            nextLine = 0.6f;
            for (float t = 0f; ; t += Time.deltaTime)
            {
                stage.HoldHope();
                Vector2 me = stage.PlayerPosition;
                Talk(t);
                bool talkDone = talk >= 4 && t >= nextLine;

                // Dream logic: the closer you get, the further it is.
                // While they are still talking it may slide a bit further; even a dash would never reach it.
                float x = bike.Position.x;
                float target = Mathf.Min(Mathf.Max(x, me.x + lead), WaitX);
                float limit = talkDone ? WaitX : stage.CrashX - 4f;
                if (target > x + 0.05f) slipped = true;
                if (slipped && talkDone && !slipLine) { slipLine = true; stage.AlihanSays(slipsAway, 2.2f); }
                bike.MoveTo(Mathf.MoveTowards(x, target, slideSpeed * Time.deltaTime), me.x, limit);
                bike.Idle(t, me);
                x = bike.Position.x;

                // He pushed through before the talk was over: skip the rest of it.
                if (!talkDone && x >= limit - 0.05f && me.x > x - bike.MinimumGap - 0.1f) { talk = 4; nextLine = 0f; talkDone = true; }

                bool reached = talkDone && x >= WaitX - 0.05f && Vector2.Distance(me, bike.Position) < 2.6f;
                if (reached || t > dreamTimeout) yield break;
                yield return null;
            }
        }

        /// <summary>The conversation, one line after the other: he jumps, sees Kuzgun, Ece laughs, he sees her.</summary>
        void Talk(float time)
        {
            if (talk >= 4 || time < nextLine) return;
            switch (talk)
            {
                case 0: stage.Hop(); CameraShake.Add(0.15f); stage.AlihanSays("!", 1.1f); nextLine = time + 1f; break;
                case 1: stage.AlihanSays(seesKuzgun, 2.2f); nextLine = time + 2f; break;
                case 2: stage.EceSays(eceCalls, 2.8f); nextLine = time + 3f; break;
                default: stage.AlihanSays(seesEce, 2.2f); nextLine = time + 2.2f; break;
            }
            talk++;
        }
    }
}
