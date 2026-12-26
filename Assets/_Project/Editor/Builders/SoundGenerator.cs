using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Hopeless.EditorTools
{
    /// <summary>
    /// Synthesises every sound and the music track into WAV files (simple additive synthesis).
    /// They are placeholders with the right mood; swap in recorded audio later if you like.
    /// </summary>
    public static class SoundGenerator
    {
        const int Rate = 22050;
        const string Folder = EditorUtil.Generated + "/Audio";

        public static Dictionary<string, AudioClip> GenerateAll()
        {
            EditorUtil.EnsureFolder(Folder);
            var sounds = new Dictionary<string, float[]>
            {
                ["music_night"] = MusicNight(),
                ["footstep"] = Footstep(),
                ["dash"] = Dash(),
                ["flare"] = Flare(),
                ["flare_fail"] = Glide(0.25f, 420f, 200f, 0.35f),
                ["hit"] = Hit(),
                ["heartbeat"] = Heartbeat(),
                ["whisper_loop"] = WhisperLoop(),
                ["weight_fire"] = WeightFire(),
                ["weight_hurt"] = Groan(0.35f, 190f, 95f),
                ["weight_alert"] = Horn(),
                ["pickup_memory"] = Bells(new[] { 880f, 1108.7f, 1318.5f, 1760f }, 0.12f, 1.1f),
                ["pickup_message"] = Message(),
                ["lamp_on"] = LampOn(),
                ["lamp_hum"] = Hum(),
                ["door_open"] = Creak(),
                ["door_locked"] = Rattle(),
                ["fall"] = Glide(0.7f, 620f, 70f, 0.5f),
                ["purr_loop"] = Purr(),
                ["meow"] = Meow(),
                ["ui_select"] = Tick(1200f, 0.05f, 0.25f),
                ["ui_press"] = Bells(new[] { 660f, 990f }, 0.05f, 0.25f),
                // the opening nightmare
                ["music_nightmare"] = MusicNightmare(),
                ["nightmare_sting"] = Sting(4.5f),
                ["rain_loop"] = RainLoop(),
                ["motor_idle"] = MotorIdle(),
                ["engine_die"] = EngineDie(),
                ["car_horn"] = CarHorn(),
                ["tire_screech"] = TireScreech(),
                ["engine_rev"] = EngineRev(),
                ["crash"] = Crash(),
                ["metal_scrape"] = MetalScrape(),
                ["body_thud"] = BodyThud(),
                ["wake_gasp"] = WakeGasp(),
                // Ece's door
                ["door_knock"] = Knock(),
                ["steps_inside"] = StepsInside(),
                ["door_unlock"] = Unlock(),
                // the lamp swing and the shadows being hurt
                ["lamp_swing"] = LampSwing(),
                ["shadow_hit"] = ShadowHit(),
                ["lie_reveal"] = LieReveal(),
                ["whisper_pounce"] = WhisperPounce(),
                ["whisper_hurt"] = Groan(0.22f, 420f, 230f),
                ["shadow_defeat"] = ShadowDefeat(),
                ["spark"] = Bells(new[] { 1318.5f, 1760f }, 0.06f, 0.5f),
                // the people of the night: soft mumbling notes, one pitch per kind of voice (the words are in the bubbles)
                ["npc_talk_low"] = Mumble(150f, 5),
                ["npc_talk_high"] = Mumble(250f, 6),
                ["npc_talk_child"] = Mumble(340f, 7),
                ["dog_bark"] = Bark(),
                ["wave_rise"] = WaveRise(5f),
                ["wave_hit"] = WaveHit(),
                ["wave_roar"] = WaveRoar(),
            };

            // The voices: every whispered line of every level, the shadows calling his name, and the crowd loop.
            var allLines = new List<string>();
            foreach (LevelDefinition level in LevelDefinitions.All())
                for (int i = 0; i < level.WhisperLines.Length; i++)
                {
                    sounds[VoiceName(level, i)] = WhisperSynth.Speak(level.WhisperLines[i], allLines.Count + 1);
                    allLines.Add(level.WhisperLines[i]);
                }
            sounds["voice_alihan"] = WhisperSynth.Speak("Alihan", 77, 1.5f, 0.85f);
            sounds["voice_lie"] = WhisperSynth.Speak("Kandırdım seni", 78, 1.2f, 0.9f);

            // The lying voice: its answers to Ece's messages and to the flowers at the crossroads.
            int replySeed = 700;
            foreach (LevelDefinition level in LevelDefinitions.All())
            {
                for (int i = 0; i < level.MessageReplies.Length; i++)
                    sounds[ReplyName(level, i)] = WhisperSynth.Speak(level.MessageReplies[i], replySeed++);
                if (!string.IsNullOrEmpty(level.AccidentReply))
                    sounds[AccidentReplyName(level)] = WhisperSynth.Speak(level.AccidentReply, replySeed++);
            }
            sounds["whisper_crowd"] = WhisperSynth.Crowd(allLines.ToArray(), 14f);

            // The nightmare: Ece only speaks in speech bubbles (no voice). The voices in his head start after
            // the crash: the darkness in a stretched voice, then the guilt.
            NightmareScene dream = LevelDefinitions.Home().Nightmare;
            // The guilt chorus: every other line slowed down, so high and low voices alternate.
            for (int i = 0; i < dream.GuiltLines.Length; i++)
            {
                float[] line = WhisperSynth.Speak(dream.GuiltLines[i], 900 + i);
                sounds[GuiltName(i)] = i % 2 == 1 ? Slow(line, 0.75f) : line;
            }
            sounds["voice_nightmare"] = Slow(WhisperSynth.Speak(dream.ShadowVoice, 502, 1.0f, 1.0f), 0.7f);

            // The despair wave speaks too: lower and slower than the others, and pressed (Loud) to be heard over its own howl.
            for (int i = 0; i < WaveLines.Length; i++) sounds[WaveLineName(i)] = Loud(Slow(WhisperSynth.Speak(WaveLines[i], 970 + i, 1.1f, 1.0f), 0.8f));
            for (int i = 0; i < WaveInsideLines.Length; i++) sounds[WaveInsideName(i)] = Loud(Slow(WhisperSynth.Speak(WaveInsideLines[i], 980 + i, 1.1f, 1.0f), 0.8f));
            sounds["wave_voices"] = Loud(WhisperSynth.Crowd(WaveLines.Concat(WaveInsideLines).ToArray(), 8f));

            // The lying voice at Ece's door, while nobody opens.
            string[] doorLies = LevelDefinitions.Street().DoorLies;
            for (int i = 0; i < doorLies.Length; i++) sounds[DoorLieName(i)] = WhisperSynth.Speak(doorLies[i], 950 + i);

            foreach (var kv in sounds) WriteWav($"{Folder}/{kv.Key}.wav", kv.Value);
            AssetDatabase.Refresh();

            var clips = new Dictionary<string, AudioClip>();
            foreach (string name in sounds.Keys)
                clips[name] = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Folder}/{name}.wav");
            return clips;
        }

        /// <summary>What the despair wave says while it rolls in, one after the other.</summary>
        public static readonly string[] WaveLines = { "Kaçamazsın.", "Işığını söndüreceğim.", "Karanlık geldi." };
        public static string WaveLineName(int i) => $"voice_wave_{i}";
        /// <summary>...and what it says when it is on top of him. The last one is the biggest lie of the game.</summary>
        public static readonly string[] WaveInsideLines = { "Işık yok.", "Kimse gelmeyecek.", "Sabah olmayacak." };
        public static string WaveInsideName(int i) => $"voice_wave_inside_{i}";
        /// <summary>When the three thumps of "door_knock" fall, in seconds (the "TAK!" words use the same times).</summary>
        public static readonly float[] KnockTimes = { 0f, 0.45f, 0.9f };

        /// <summary>Clip name of a level's i-th whisper line.</summary>
        public static string VoiceName(LevelDefinition level, int i) => $"voice_{level.SceneName}_{i}";
        public static string ReplyName(LevelDefinition level, int i) => $"reply_{level.SceneName}_{i}";
        public static string GuiltName(int i) => $"voice_guilt_{i}";
        public static string DoorLieName(int i) => $"voice_door_{i}";
        public static string AccidentReplyName(LevelDefinition level) => $"reply_{level.SceneName}_accident";

        // ---------------- building blocks ----------------

        static float[] Buffer(float seconds) => new float[Mathf.CeilToInt(seconds * Rate)];
        static float Sine(float freq, float t) => Mathf.Sin(2f * Mathf.PI * freq * t);
        static readonly System.Random Rng = new System.Random(7);
        static float Noise() => (float)Rng.NextDouble() * 2f - 1f;

        /// <summary>Adds a sound into the buffer, wrapping around the end (for seamless loops).</summary>
        static void AddWrapped(float[] buffer, int start, float value)
        {
            buffer[((start % buffer.Length) + buffer.Length) % buffer.Length] += value;
        }

        static void Normalize(float[] b, float peak)
        {
            float max = 0.0001f;
            foreach (float s in b) max = Mathf.Max(max, Mathf.Abs(s));
            for (int i = 0; i < b.Length; i++) b[i] = b[i] / max * peak;
        }

        static void FadeEdges(float[] b, float seconds = 0.01f)
        {
            int n = Mathf.Min(b.Length / 2, (int)(seconds * Rate));
            for (int i = 0; i < n; i++)
            {
                float g = i / (float)n;
                b[i] *= g;
                b[b.Length - 1 - i] *= g;
            }
        }

        /// <summary>One-pole low-pass filter; cutoff may change over time.</summary>
        static void LowPass(float[] b, Func<float, float> cutoffAtTime)
        {
            float y = 0f;
            for (int i = 0; i < b.Length; i++)
            {
                float rc = 1f / (2f * Mathf.PI * cutoffAtTime(i / (float)Rate));
                float a = (1f / Rate) / (rc + 1f / Rate);
                y += a * (b[i] - y);
                b[i] = y;
            }
        }

        /// <summary>A soft piano-ish note: sine + a little 2nd/3rd harmonic, exponential decay.</summary>
        static void Pluck(float[] b, float startTime, float freq, float amp, float decay, bool wrap)
        {
            int start = (int)(startTime * Rate);
            int length = (int)(decay * 4f * Rate);
            for (int i = 0; i < length; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Exp(-t / decay) * Mathf.Min(1f, t * 200f);
                float s = (Sine(freq, t) + 0.3f * Sine(freq * 2f, t) * Mathf.Exp(-t * 3f) + 0.1f * Sine(freq * 3f, t)) * env * amp;
                if (wrap) AddWrapped(b, start + i, s);
                else if (start + i < b.Length) b[start + i] += s;
            }
        }

        static float Note(int midi) => 440f * Mathf.Pow(2f, (midi - 69) / 12f);

        /// <summary>Low-pass for loops: filters two copies back to back and keeps the second, so the end flows into the start.</summary>
        static void PeriodicLowPass(float[] b, float cutoff)
        {
            var twice = new float[b.Length * 2];
            b.CopyTo(twice, 0);
            b.CopyTo(twice, b.Length);
            LowPass(twice, _ => cutoff);
            Array.Copy(twice, b.Length, b, 0, b.Length);
        }

        /// <summary>Presses a sound: quiet parts come up, peaks are rounded off (tanh). A whisper stays a whisper but carries much further.</summary>
        static float[] Loud(float[] b)
        {
            var result = new float[b.Length];
            for (int i = 0; i < b.Length; i++) result[i] = (float)Math.Tanh(b[i] * 3.5f);
            Normalize(result, 0.95f);
            return result;
        }

        /// <summary>Plays a sound slower (lower and longer), by reading it with a smaller step.</summary>
        static float[] Slow(float[] b, float speed)
        {
            var result = new float[(int)(b.Length / speed)];
            for (int i = 0; i < result.Length; i++)
            {
                float pos = i * speed;
                int a = Mathf.Min((int)pos, b.Length - 2);
                result[i] = Mathf.Lerp(b[a], b[a + 1], pos - a);
            }
            Normalize(result, 0.85f);
            return result;
        }

        /// <summary>Two-pole resonator: lets a narrow band around a frequency through (a "formant" of a breath).</summary>
        struct Band
        {
            float y1, y2;

            public float Run(float x, float freq, float bandwidth)
            {
                float r = Mathf.Exp(-Mathf.PI * bandwidth / Rate);
                float angle = 2f * Mathf.PI * freq / Rate;
                float y = (1f - r) * 2f * Mathf.Sin(angle) * x + 2f * r * Mathf.Cos(angle) * y1 - r * r * y2;
                y2 = y1;
                y1 = y;
                return y;
            }
        }

        // ---------------- music ----------------

        static float[] MusicNight()
        {
            // Am - F - C - G, 6 s per chord, twice: a slow, tender loop.
            const float chordLength = 6f;
            int[][] chords =
            {
                new[] { 57, 60, 64 }, new[] { 53, 57, 60 }, new[] { 48, 52, 55 }, new[] { 55, 59, 62 },
                new[] { 57, 60, 64 }, new[] { 53, 57, 60 }, new[] { 48, 52, 55 }, new[] { 52, 55, 59 }
            };
            float[] b = Buffer(chordLength * chords.Length);
            var rng = new System.Random(3);

            for (int c = 0; c < chords.Length; c++)
            {
                float chordStart = c * chordLength;
                // Pad: slow swell, overlapping into the next chord (wraps around at the end).
                int padStart = (int)(chordStart * Rate);
                int padLength = (int)((chordLength + 2f) * Rate);
                foreach (int midi in chords[c])
                {
                    float f = Note(midi);
                    for (int i = 0; i < padLength; i++)
                    {
                        float t = i / (float)Rate;
                        float env = Mathf.Clamp01(t / 2f) * Mathf.Clamp01((chordLength + 2f - t) / 2.5f);
                        float s = (Sine(f, t) + 0.5f * Sine(f * 1.003f, t) + 0.15f * Sine(f * 2f, t)) * env * 0.06f;
                        AddWrapped(b, padStart + i, s);
                    }
                }

                // Gentle arpeggio an octave up.
                for (int step = 0; step < 8; step++)
                {
                    if (rng.NextDouble() < 0.25) continue; // leave some silence
                    int midi = chords[c][rng.Next(chords[c].Length)] + 12 + (rng.NextDouble() < 0.2 ? 12 : 0);
                    Pluck(b, chordStart + step * 0.75f, Note(midi), 0.16f, 0.9f, wrap: true);
                }
            }

            LowPass(b, _ => 3500f);
            Normalize(b, 0.8f);
            return b;
        }

        /// <summary>
        /// The nightmare loop (20 s): only three low tones that slowly beat against each other. Kept plain on
        /// purpose: the rain, the engine and the voices carry the scene, the music only adds weight under them.
        /// Every frequency fits a whole number of cycles into 20 s, so the loop has no seam.
        /// </summary>
        static float[] MusicNightmare()
        {
            const float length = 20f;
            float[] b = Buffer(length);
            float[] low = { 55f, 58.25f, 82.4f };
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                for (int v = 0; v < low.Length; v++)
                {
                    float s = 0f;
                    for (int h = 1; h <= 6; h++) s += Sine(low[v] * h, t) / h;
                    b[i] += s * (0.6f + 0.4f * Sine((v + 1) / length, t));
                }
            }
            PeriodicLowPass(b, 600f);
            Normalize(b, 0.6f);
            return b;
        }

        /// <summary>Rain on asphalt (4 s loop): bright hiss plus many tiny drop ticks.</summary>
        static float[] RainLoop()
        {
            float[] noise = Buffer(4f), drops = Buffer(4f), b = Buffer(4f);
            for (int i = 0; i < b.Length; i++) noise[i] = Noise();
            // high-pass: the noise minus its own low part, so the rain hisses instead of rumbling
            float[] low = (float[])noise.Clone();
            PeriodicLowPass(low, 1200f);
            var rng = new System.Random(21);
            for (int d = 0; d < 260; d++)
            {
                int start = rng.Next(b.Length);
                float freq = 3000f + (float)rng.NextDouble() * 3000f, amp = 0.3f + 0.7f * (float)rng.NextDouble();
                for (int i = 0; i < Rate * 0.01f; i++)
                {
                    float t = i / (float)Rate;
                    AddWrapped(drops, start + i, Sine(freq, t) * Mathf.Exp(-t * 700f) * amp);
                }
            }
            for (int i = 0; i < b.Length; i++) b[i] = (noise[i] - low[i]) * 0.5f + drops[i] * 0.6f;
            Normalize(b, 0.5f);
            return b;
        }

        /// <summary>
        /// The rising sting of the nightmare: six close tones slide up an octave, shaking faster and faster.
        /// It ends at full volume with no fade - the cut is the wake-up.
        /// </summary>
        static float[] Sting(float seconds)
        {
            float[] b = Buffer(seconds);
            float[] start = { 220f, 233f, 311f, 330f, 466f, 494f };
            var phase = new float[start.Length];
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate, k = t / seconds;
                float tremolo = 0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * (4f + 10f * k) * t);
                float s = 0f;
                for (int v = 0; v < start.Length; v++)
                {
                    phase[v] += start[v] * Mathf.Pow(2f, k) / Rate;
                    s += Mathf.Sin(2f * Mathf.PI * phase[v]);
                }
                b[i] = s * tremolo * Mathf.Pow(k, 2.5f);
            }
            Normalize(b, 0.9f);
            int tail = (int)(0.004f * Rate);
            for (int i = 0; i < tail; i++) b[b.Length - 1 - i] *= i / (float)tail;
            return b;
        }

        /// <summary>
        /// Puts one engine firing into an "excitation" buffer: a click and a few milliseconds of noise.
        /// The exhaust shape (Exhaust) turns these into the "püt-püt-püt" of a small motorbike.
        /// </summary>
        static void EngineFiring(float[] excitation, int start, float volume, bool wrap)
        {
            int length = (int)(0.006f * Rate);
            for (int i = 0; i < length; i++)
            {
                float s = (i == 0 ? 1f : Noise() * 0.6f) * (1f - i / (float)length) * volume;
                if (wrap) AddWrapped(excitation, start + i, s);
                else if (start + i < excitation.Length) excitation[start + i] += s;
            }
        }

        /// <summary>
        /// The exhaust: three resonances (170 Hz body, 480 Hz bark, 1.3 kHz rattle). Most of the sound sits
        /// between 150 Hz and 1.5 kHz, where a motorbike is recognised (and where laptop speakers still play),
        /// not down in the rumble where the music drone and the heartbeat are.
        /// </summary>
        static float[] Exhaust(float[] excitation, bool loop)
        {
            float[] input = excitation;
            if (loop)
            {
                // run the filters over two copies and keep the second, so the loop has no seam
                input = new float[excitation.Length * 2];
                excitation.CopyTo(input, 0);
                excitation.CopyTo(input, excitation.Length);
            }
            Band body = default, bark = default, rattle = default;
            var output = new float[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                float x = input[i];
                output[i] = body.Run(x, 170f, 35f) * 1.0f + bark.Run(x, 480f, 100f) * 1.3f + rattle.Run(x, 1300f, 300f) * 0.6f;
            }
            if (!loop) return output;
            var result = new float[excitation.Length];
            Array.Copy(output, excitation.Length, result, 0, result.Length);
            return result;
        }

        /// <summary>Kuzgun idling: about 14 firings a second, slightly uneven, as a 2 s seamless loop.</summary>
        static float[] MotorIdle()
        {
            float[] excitation = Buffer(2f);
            const int firings = 28;
            var rng = new System.Random(11);
            for (int f = 0; f < firings; f++)
            {
                float jitter = (float)(rng.NextDouble() - 0.5) * 0.012f;
                EngineFiring(excitation, (int)((f / (float)firings * 2f + jitter) * Rate), 0.8f + 0.2f * (float)rng.NextDouble(), true);
            }
            float[] b = Exhaust(excitation, true);
            Normalize(b, 0.75f);
            return b;
        }

        /// <summary>The engine dies: the firings slow down, get weaker and stop.</summary>
        static float[] EngineDie()
        {
            float[] excitation = Buffer(1.4f);
            float t = 0f, gap = 1f / 14f;
            while (t < 1.2f)
            {
                EngineFiring(excitation, (int)(t * Rate), 1f - t / 1.3f, false);
                t += gap;
                gap *= 1.18f;   // every firing comes a little later
            }
            float[] b = Exhaust(excitation, false);
            Normalize(b, 0.75f);
            FadeEdges(b, 0.003f);
            return b;
        }

        /// <summary>A car horn: two square-ish tones a third apart, slightly out of tune.</summary>
        static float[] CarHorn()
        {
            float[] b = Buffer(0.9f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                float s = 0f;
                foreach (float f in new[] { 392f, 494f })
                    for (int h = 1; h <= 7; h += 2) s += Sine(f * h * 1.002f, t) / h;
                b[i] = s * Mathf.Min(1f, t * 60f) * Mathf.Min(1f, (0.9f - t) * 20f);
            }
            LowPass(b, _ => 3000f);
            Normalize(b, 0.6f);
            return b;
        }

        /// <summary>Tyres sliding on wet asphalt: noise through a narrow, shaking high resonance, getting louder.</summary>
        static float[] TireScreech()
        {
            const float seconds = 1.3f;
            float[] b = Buffer(seconds);
            Band squeal = default, hiss = default;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate, k = t / seconds;
                float freq = 2600f + 250f * Mathf.Sin(2f * Mathf.PI * 9f * t) - 500f * k;
                float x = Noise();
                b[i] = (squeal.Run(x, freq, 60f) * 4f + hiss.Run(x, 5000f, 2500f) * 0.5f) * Mathf.Min(1f, t * 8f) * (0.5f + 0.5f * k);
            }
            Normalize(b, 0.8f);
            FadeEdges(b, 0.004f);
            return b;
        }

        /// <summary>
        /// Kuzgun takes off: the firings come faster and faster (14 -> 48 a second) and a whine rises
        /// under them, like the gearbox and the intake of a small bike at full throttle.
        /// </summary>
        static float[] EngineRev()
        {
            const float seconds = 1.3f;
            float[] excitation = Buffer(seconds);
            for (float t = 0f; t < seconds - 0.05f;)
            {
                float k = t / seconds;
                EngineFiring(excitation, (int)(t * Rate), 0.7f + 0.3f * k, false);
                t += 1f / (14f + 34f * Mathf.Pow(k, 0.8f));
            }
            float[] b = Exhaust(excitation, false);
            float phase = 0f;
            for (int i = 0; i < b.Length; i++)
            {
                float k = i / (float)b.Length;
                phase += Mathf.Lerp(170f, 520f, k) / Rate;
                b[i] += Mathf.Sin(2f * Mathf.PI * phase) * 0.02f * k;
            }
            Normalize(b, 0.8f);
            FadeEdges(b, 0.04f);
            return b;
        }

        /// <summary>
        /// The crash, four layers that start together:
        /// a low thump (the hit), a short crunch (plastic and metal bending), a metal clang
        /// (inharmonic tones, so it sounds like metal and not like a note) and glass falling apart (the headlight).
        /// </summary>
        static float[] Crash()
        {
            float[] b = Buffer(1.6f);
            var rng = new System.Random(31);
            float[] clang = { 523f, 811f, 1187f, 1734f, 2391f, 3120f };
            float[] clangAmp = new float[clang.Length];
            for (int v = 0; v < clang.Length; v++) clangAmp[v] = 0.4f + 0.6f * (float)rng.NextDouble();
            Band crunch = default;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                float thump = Sine(Mathf.Lerp(65f, 35f, Mathf.Clamp01(t * 4f)), t) * Mathf.Exp(-t * 9f) * 1.2f;
                float crunchNoise = crunch.Run(Noise(), 1500f, 1400f) * Mathf.Exp(-t * 11f) * 2.5f;
                float metal = 0f;
                for (int v = 0; v < clang.Length; v++)
                    metal += Sine(clang[v], t) * clangAmp[v] * Mathf.Exp(-t * (5f + v * 1.6f));
                b[i] = thump + crunchNoise + metal * 0.22f;
            }
            // glass: many tiny high ticks, thick at first and thinning out
            for (int g = 0; g < 140; g++)
            {
                float start = 0.03f + Mathf.Pow((float)rng.NextDouble(), 2f) * 0.8f;
                float freq = 3000f + (float)rng.NextDouble() * 5000f, amp = 0.15f + 0.25f * (float)rng.NextDouble();
                int s0 = (int)(start * Rate);
                for (int i = 0; i < Rate * 0.012f && s0 + i < b.Length; i++)
                {
                    float t = i / (float)Rate;
                    b[s0 + i] += Sine(freq, t) * Mathf.Exp(-t * 500f) * amp;
                }
            }
            Normalize(b, 0.95f);
            FadeEdges(b, 0.002f);
            return b;
        }

        /// <summary>
        /// The fallen bike sliding on wet asphalt: rough, grainy hiss (two noise bands whose loudness jumps
        /// every few milliseconds) with crackling sparks, getting weaker as it slows down.
        /// </summary>
        static float[] MetalScrape()
        {
            const float seconds = 1.7f;
            float[] b = Buffer(seconds);
            var rng = new System.Random(41);
            Band high = default, low = default;
            float grain = 1f;
            int grainLength = (int)(0.008f * Rate);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate, k = t / seconds;
                if (i % grainLength == 0) grain = 0.35f + 0.65f * (float)rng.NextDouble();
                float x = Noise();
                float s = high.Run(x, 3300f, 1900f) * 1.6f + low.Run(x, 850f, 450f) * 0.9f;
                if (rng.NextDouble() < 0.004 * (1f - k)) s += (float)(rng.NextDouble() - 0.5) * 1.5f; // a spark
                float envelope = Mathf.Min(1f, t / 0.01f) * Mathf.Pow(1f - k, 1.3f);
                b[i] = s * grain * envelope;
            }
            Normalize(b, 0.7f);
            FadeEdges(b, 0.01f);
            return b;
        }

        /// <summary>
        /// The wave coming: a distant siren of three close, sliding tones, wind that rises, and a heartbeat of
        /// low drums that gets faster. It grows for the whole warning and stops dead where wave_hit begins.
        /// </summary>
        static float[] WaveRise(float seconds)
        {
            float[] b = Buffer(seconds);
            Band wind = default, howl = default;
            float[] tones = { 98f, 104f, 147f };
            var phase = new float[tones.Length];
            float drum = 0f, sinceDrum = 10f;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate, k = t / seconds;
                float s = 0f;
                for (int v = 0; v < tones.Length; v++)
                {
                    phase[v] += tones[v] * (1f + 0.9f * k * k + 0.03f * Mathf.Sin(t * (2f + v))) / Rate;
                    float saw = 2f * (phase[v] - Mathf.Floor(phase[v])) - 1f;
                    s += saw * 0.16f;
                }
                float n = Noise();
                float air = wind.Run(n, 300f + 900f * k * k, 200f) * 3f + howl.Run(n, 620f + 160f * Mathf.Sin(t * 1.9f) + 500f * k, 50f) * 5f;
                drum -= 1f / Rate;
                sinceDrum += 1f / Rate;
                if (drum <= 0f) { drum = Mathf.Lerp(0.8f, 0.24f, k); sinceDrum = 0f; }
                float hit = Sine(52f - 30f * sinceDrum, sinceDrum) * Mathf.Exp(-sinceDrum * 13f);
                b[i] = (s + air * 0.5f) * Mathf.Lerp(0.1f, 1f, k * k) + hit * Mathf.Lerp(0.5f, 1.1f, k);
            }
            LowPass(b, t => 900f + 3600f * (t / seconds));
            Normalize(b, 0.9f);
            FadeEdges(b, 0.02f);
            return b;
        }

        /// <summary>The wave breaking: a sub drop, a burst of noise and a scream that falls apart (five gliding, rough voices).</summary>
        static float[] WaveHit()
        {
            float[] b = Buffer(2.2f);
            float[] voices = { 640f, 690f, 910f, 1230f, 1310f };
            var phase = new float[voices.Length];
            float sub = 0f;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                sub += (34f + 70f * Mathf.Exp(-t * 6f)) / Rate;
                float s = Mathf.Sin(2f * Mathf.PI * sub) * Mathf.Exp(-t * 1.8f) * 1.3f + Noise() * Mathf.Exp(-t * 7f) * 0.8f;
                float scream = 0f;
                for (int v = 0; v < voices.Length; v++)
                {
                    float rough = 1f + 0.06f * Mathf.Sin(2f * Mathf.PI * (31f + 7f * v) * t);
                    phase[v] += voices[v] * rough * Mathf.Lerp(1.15f, 0.5f, Mathf.Clamp01(t / 1.6f)) / Rate;
                    scream += 2f * (phase[v] - Mathf.Floor(phase[v])) - 1f;
                }
                b[i] = s + (scream * 0.16f + Noise() * 0.12f) * Mathf.Clamp01(t * 25f) * Mathf.Exp(-t * 2.4f);
            }
            LowPass(b, t => 5200f * Mathf.Exp(-t * 1.1f) + 250f);
            Normalize(b, 0.95f);
            FadeEdges(b, 0.004f);
            return b;
        }

        /// <summary>Inside the wave: howling wind with moaning tones. A 4 s loop (every movement fits it a whole number of times).</summary>
        static float[] WaveRoar()
        {
            float[] noise = Buffer(4f), low = Buffer(4f), b = Buffer(4f);
            for (int i = 0; i < b.Length; i++) { noise[i] = Noise(); low[i] = noise[i]; }
            PeriodicLowPass(low, 260f);
            PeriodicLowPass(noise, 1100f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                float gust = 0.6f + 0.4f * Sine(0.5f, t);
                float moan = Sine(110f, t + 0.004f * Sine(0.75f, t)) + 0.7f * Sine(116.5f, t) + 0.5f * Sine(164.5f, t + 0.003f * Sine(1.25f, t));
                b[i] = low[i] * 5f + (noise[i] * 1.6f) * gust + moan * 0.12f * (0.6f + 0.4f * Sine(0.25f, t));
            }
            Normalize(b, 0.75f);
            return b;
        }

        /// <summary>Three knocks on a wooden door: a low knuckle thump (a resonant wood band) plus the door's boom.</summary>
        static float[] Knock()
        {
            float[] b = Buffer(1.4f);
            foreach (float at in KnockTimes)
            {
                Band wood = default;
                int start = (int)(at * Rate);
                for (int i = start; i < b.Length; i++)
                {
                    float t = (i - start) / (float)Rate;
                    if (t > 0.25f) break;
                    b[i] += wood.Run(Noise(), 230f, 160f) * Mathf.Exp(-t * 38f) * 6f + Sine(92f, t) * Mathf.Exp(-t * 22f) * 0.7f;
                }
            }
            Normalize(b, 0.85f);
            FadeEdges(b, 0.002f);
            return b;
        }

        /// <summary>Someone coming down the stairs inside: muffled steps, faster and louder as they get to the door.</summary>
        static float[] StepsInside()
        {
            float[] b = Buffer(2.8f);
            float at = 0.1f;
            for (int s = 0; s < 7; s++)
            {
                float loud = Mathf.Lerp(0.25f, 1f, s / 6f);
                int start = (int)(at * Rate);
                for (int i = start; i < b.Length && i < start + Rate / 6; i++)
                {
                    float t = (i - start) / (float)Rate;
                    b[i] += (Noise() * Mathf.Exp(-t * 45f) + Sine(70f, t) * Mathf.Exp(-t * 30f)) * loud;
                }
                at += Mathf.Lerp(0.44f, 0.3f, s / 6f);
            }
            LowPass(b, _ => 500f);   // through a door
            Normalize(b, 0.7f);
            FadeEdges(b, 0.005f);
            return b;
        }

        /// <summary>A key turning: two sharp clicks and a short metal ring.</summary>
        static float[] Unlock()
        {
            float[] b = Buffer(0.6f);
            foreach (float at in new[] { 0.05f, 0.22f })
            {
                Band click = default;
                int start = (int)(at * Rate);
                for (int i = start; i < b.Length; i++)
                {
                    float t = (i - start) / (float)Rate;
                    b[i] += click.Run(Noise(), 3200f, 1500f) * Mathf.Exp(-t * 160f) * 4f + Sine(1850f, t) * Mathf.Exp(-t * 18f) * 0.12f;
                }
            }
            Normalize(b, 0.7f);
            FadeEdges(b, 0.002f);
            return b;
        }

        static float[] BodyThud()
        {
            float[] b = Buffer(0.4f);
            Band body = default;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                b[i] = Sine(Mathf.Lerp(110f, 60f, t * 4f), t) * Mathf.Exp(-t * 16f) + body.Run(Noise(), 300f, 250f) * Mathf.Exp(-t * 30f) * 3f;
            }
            Normalize(b, 0.8f);
            FadeEdges(b, 0.002f);
            return b;
        }

        /// <summary>
        /// Waking up: one sharp gasp, then panting that slowly calms down. Each breath is noise sent
        /// through two resonators (the mouth shape): breathing in sounds like "hi", breathing out like "ha".
        /// </summary>
        static float[] WakeGasp()
        {
            float[] b = Buffer(5.6f);
            (float start, float seconds, float volume, bool inhale)[] breaths =
            {
                (0.00f, 0.50f, 1.00f, true),
                (0.62f, 0.42f, 0.75f, false), (1.12f, 0.34f, 0.60f, true),
                (1.55f, 0.45f, 0.60f, false), (2.10f, 0.36f, 0.50f, true),
                (2.55f, 0.50f, 0.50f, false), (3.20f, 0.40f, 0.42f, true),
                (3.70f, 0.60f, 0.42f, false), (4.50f, 0.45f, 0.30f, true),
                (5.00f, 0.55f, 0.30f, false),
            };
            foreach (var breath in breaths)
            {
                Band f1 = default, f2 = default;
                float previous = 0f;
                int from = (int)(breath.start * Rate), length = (int)(breath.seconds * Rate);
                float attack = breath.start == 0f ? 14f : 5f; // the first gasp hits hard
                for (int i = 0; i < length && from + i < b.Length; i++)
                {
                    float k = i / (float)length;
                    float env = Mathf.Min(1f, k * attack) * Mathf.Min(1f, (1f - k) * 4f);
                    float x = Noise();
                    float hiss = x - previous;
                    previous = x;
                    float y = breath.inhale
                        ? f1.Run(x, 500f + 200f * k, 300f) + 0.7f * f2.Run(x, 1700f + 300f * k, 390f) + 0.1f * hiss
                        : f1.Run(x, 700f - 150f * k, 250f) + 0.7f * f2.Run(x, 1150f - 150f * k, 320f) + 0.05f * hiss;
                    b[from + i] += y * env * breath.volume;
                }
            }
            Normalize(b, 0.9f);
            return b;
        }

        // ---------------- sound effects ----------------

        static float[] Footstep()
        {
            float[] b = Buffer(0.09f);
            for (int i = 0; i < b.Length; i++) b[i] = Noise() * Mathf.Exp(-i / (float)Rate * 60f);
            LowPass(b, _ => 900f);
            Normalize(b, 0.6f);
            return b;
        }

        static float[] Dash()
        {
            float[] b = Buffer(0.28f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                b[i] = Noise() * Mathf.Sin(Mathf.PI * t / 0.28f);
            }
            LowPass(b, t => 400f + t * 9000f);
            Normalize(b, 0.7f);
            return b;
        }

        /// <summary>A quick airy whoosh with a little electric hum of the lamp in it.</summary>
        static float[] LampSwing()
        {
            float[] b = Buffer(0.2f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                b[i] = Noise() * Mathf.Sin(Mathf.PI * t / 0.2f);
            }
            LowPass(b, t => 1200f + 5200f * Mathf.Sin(Mathf.PI * t / 0.2f));
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                b[i] += 0.08f * Sine(520f, t) * Mathf.Sin(Mathf.PI * t / 0.2f);
            }
            Normalize(b, 0.6f);
            return b;
        }

        /// <summary>Light hitting a shadow: a soft low thump and a bright crackle on top.</summary>
        static float[] ShadowHit()
        {
            float[] b = Buffer(0.3f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                b[i] = Sine(150f - 260f * t, t) * Mathf.Exp(-t * 18f) + Noise() * Mathf.Exp(-t * 45f) * 0.5f + Sine(1900f, t) * Mathf.Exp(-t * 30f) * 0.15f;
            }
            Normalize(b, 0.8f);
            FadeEdges(b, 0.002f);
            return b;
        }

        /// <summary>The message sound of the phone, but it breaks: the notes bend down and turn into a rattle.</summary>
        static float[] LieReveal()
        {
            float[] b = Buffer(0.5f);
            float phase = 0f;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                phase += (t < 0.1f ? 1318f : 1318f * Mathf.Exp(-(t - 0.1f) * 6f)) / Rate;
                float tone = Mathf.Sin(phase * Mathf.PI * 2f);
                float broken = Mathf.Sign(tone) * (0.5f + 0.5f * Mathf.Sin(t * 260f));      // harder and chopped
                b[i] = Mathf.Lerp(tone, broken, Mathf.Clamp01((t - 0.08f) * 8f)) * Mathf.Exp(-t * 4f) + Noise() * 0.25f * Mathf.Clamp01(t * 6f) * Mathf.Exp(-t * 6f);
            }
            LowPass(b, _ => 4200f);
            Normalize(b, 0.7f);
            FadeEdges(b, 0.003f);
            return b;
        }

        /// <summary>A whisper about to leap: a hiss drawn in, rising and louder until it breaks off (0.5 s, like pounceWindup).</summary>
        static float[] WhisperPounce()
        {
            float[] b = Buffer(0.55f);
            Band hiss = default, throat = default;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)b.Length;
                float n = Noise();
                b[i] = (hiss.Run(n, 1500f + 3800f * t * t, 420f) * 4f + throat.Run(n, 420f + 500f * t, 160f) * 3f) * (0.15f + t * t);
            }
            Normalize(b, 0.85f);
            FadeEdges(b, 0.008f);
            return b;
        }

        /// <summary>A shadow dissolving: a breath that rises and thins out, with two quiet bells at the end.</summary>
        static float[] ShadowDefeat()
        {
            float[] b = Buffer(1.1f);
            Band breath = default;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                b[i] = breath.Run(Noise(), 500f + 1900f * t, 300f) * Mathf.Exp(-t * 3.2f) * 5f;
            }
            Pluck(b, 0.12f, 880f, 0.35f, 0.25f, wrap: false);
            Pluck(b, 0.26f, 1318.5f, 0.3f, 0.3f, wrap: false);
            Normalize(b, 0.7f);
            FadeEdges(b);
            return b;
        }

        /// <summary>Five short, soft notes around one pitch, like someone talking in the next room.</summary>
        static float[] Mumble(float pitch, int seed)
        {
            var rng = new System.Random(seed);
            float[] b = Buffer(0.62f);
            for (int n = 0; n < 5; n++)
            {
                float f = pitch * (0.88f + 0.26f * (float)rng.NextDouble());
                int start = (int)(n * 0.11f * Rate);
                for (int i = start; i < b.Length; i++)
                {
                    float t = (i - start) / (float)Rate;
                    if (t > 0.1f) break;
                    b[i] += (Sine(f, t) + 0.35f * Sine(2f * f, t) + 0.12f * Sine(3f * f, t)) * Mathf.Sin(Mathf.PI * t / 0.1f);
                }
            }
            LowPass(b, _ => 1500f);
            Normalize(b, 0.5f);
            FadeEdges(b);
            return b;
        }

        /// <summary>Two barks: a falling growl through a wide throat formant.</summary>
        static float[] Bark()
        {
            float[] b = Buffer(0.6f);
            foreach (float at in new[] { 0f, 0.28f })
            {
                Band throat = default;
                float phase = 0f;
                int start = (int)(at * Rate);
                for (int i = start; i < b.Length; i++)
                {
                    float t = (i - start) / (float)Rate;
                    if (t > 0.17f) break;
                    phase += (330f - 1000f * t) / Rate;
                    float voice = 2f * (phase - Mathf.Floor(phase)) - 1f;             // a saw wave: rough, like a real throat
                    b[i] += throat.Run(voice + 0.5f * Noise(), 800f, 500f) * Mathf.Sin(Mathf.PI * Mathf.Sqrt(t / 0.17f)) * 4f;
                }
            }
            Normalize(b, 0.8f);
            FadeEdges(b, 0.003f);
            return b;
        }

        static float[] Flare()
        {
            float[] b = Buffer(1.1f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                float boom = Sine(70f, t) * Mathf.Exp(-t * 6f) * 0.8f;
                float whoosh = Noise() * Mathf.Exp(-t * 5f) * 0.25f;
                b[i] = boom + whoosh;
            }
            LowPass(b, t => 6000f - t * 4000f);
            foreach (float f in new[] { 1046.5f, 1318.5f, 1568f, 2093f })
                Pluck(b, 0.02f, f, 0.18f, 0.35f, wrap: false);
            Normalize(b, 0.85f);
            FadeEdges(b);
            return b;
        }

        static float[] Glide(float seconds, float from, float to, float peak)
        {
            float[] b = Buffer(seconds);
            float phase = 0f;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)b.Length;
                phase += Mathf.Lerp(from, to, t) / Rate;
                b[i] = Mathf.Sin(2f * Mathf.PI * phase) * (1f - t) * Mathf.Min(1f, i / 200f);
            }
            Normalize(b, peak);
            return b;
        }

        static float[] Hit()
        {
            float[] b = Buffer(0.4f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                b[i] = Sine(65f, t) * Mathf.Exp(-t * 9f)
                     + (Sine(220f, t) + Sine(233f, t)) * 0.25f * Mathf.Exp(-t * 7f)
                     + Noise() * 0.3f * Mathf.Exp(-t * 30f);
            }
            Normalize(b, 0.9f);
            FadeEdges(b, 0.003f);
            return b;
        }

        static float[] Heartbeat()
        {
            float[] b = Buffer(1.0f);
            foreach (float start in new[] { 0.0f, 0.26f })
            {
                int s = (int)(start * Rate);
                for (int i = 0; i < Rate * 0.25f; i++)
                {
                    float t = i / (float)Rate;
                    AddWrapped(b, s + i, Sine(52f, t) * Mathf.Exp(-t * 18f) * (start == 0f ? 1f : 0.7f));
                }
            }
            Normalize(b, 0.9f);
            return b;
        }

        static float[] WhisperLoop()
        {
            float[] b = Buffer(2f);
            for (int i = 0; i < b.Length; i++) b[i] = Noise();
            LowPass(b, _ => 1800f);
            // remove the rumble (crude high-pass) and add a slow "breathing" swell (3 cycles per loop)
            float prev = 0f;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                float hp = b[i] - prev;
                prev = b[i];
                b[i] = hp * (0.55f + 0.45f * Mathf.Sin(2f * Mathf.PI * 1.5f * t));
            }
            Normalize(b, 0.6f);
            return b;
        }

        static float[] WeightFire()
        {
            float[] b = Buffer(0.55f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                float f = Mathf.Lerp(120f, 60f, t / 0.55f) * (1f + 0.05f * Sine(18f, t));
                b[i] = (Sine(f, t) + 0.4f * Sine(f * 2f, t)) * Mathf.Exp(-t * 4f) + Noise() * 0.15f * Mathf.Exp(-t * 10f);
            }
            Normalize(b, 0.8f);
            FadeEdges(b, 0.003f);
            return b;
        }

        static float[] Groan(float seconds, float from, float to)
        {
            float[] b = Buffer(seconds);
            float phase = 0f;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)b.Length;
                phase += Mathf.Lerp(from, to, t) / Rate;
                float s = 0f;
                for (int h = 1; h <= 5; h++) s += Mathf.Sin(2f * Mathf.PI * phase * h) / h;
                b[i] = s * Mathf.Sin(Mathf.PI * t);
            }
            LowPass(b, _ => 1200f);
            Normalize(b, 0.7f);
            return b;
        }

        static float[] Horn()
        {
            float[] b = Buffer(0.9f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Clamp01(t / 0.15f) * Mathf.Clamp01((0.9f - t) / 0.3f);
                float s = 0f;
                for (int h = 1; h <= 6; h++) s += Sine(98f * h, t) / (h * h);
                b[i] = s * env;
            }
            Normalize(b, 0.75f);
            return b;
        }

        static float[] Bells(float[] notes, float spacing, float decay)
        {
            float[] b = Buffer(notes.Length * spacing + decay * 3f);
            for (int n = 0; n < notes.Length; n++) Pluck(b, n * spacing, notes[n], 0.5f, decay * 0.5f, wrap: false);
            Normalize(b, 0.7f);
            FadeEdges(b, 0.002f);
            return b;
        }

        static float[] Message()
        {
            float[] b = Buffer(0.9f);
            foreach (float start in new[] { 0f, 0.16f })
            {
                int s = (int)(start * Rate);
                for (int i = 0; i < Rate * 0.1f; i++)
                {
                    float t = i / (float)Rate;
                    b[s + i] += Mathf.Sign(Sine(170f, t)) * 0.15f; // buzz
                }
            }
            Pluck(b, 0.36f, 1318.5f, 0.5f, 0.25f, wrap: false);
            Pluck(b, 0.46f, 1760f, 0.5f, 0.3f, wrap: false);
            LowPass(b, _ => 5000f);
            Normalize(b, 0.7f);
            FadeEdges(b, 0.002f);
            return b;
        }

        static float[] LampOn()
        {
            float[] b = Buffer(0.8f);
            for (int i = 0; i < Rate * 0.015f; i++) b[i] = Noise() * 0.8f; // click
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Clamp01(t / 0.2f) * Mathf.Exp(-t * 2.5f);
                b[i] += (Sine(261.6f, t) + Sine(329.6f, t) + Sine(392f, t)) * 0.2f * env;
            }
            Normalize(b, 0.7f);
            FadeEdges(b, 0.002f);
            return b;
        }

        static float[] Hum()
        {
            float[] b = Buffer(2f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                b[i] = Sine(120f, t) * 0.6f + Sine(240f, t) * 0.25f + Noise() * 0.05f;
            }
            Normalize(b, 0.3f);
            return b;
        }

        static float[] Creak()
        {
            float[] b = Buffer(0.75f);
            float phase = 0f;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                phase += (380f + 120f * Mathf.Sin(t * 9f)) / Rate;
                b[i] = Mathf.Sin(2f * Mathf.PI * phase) * (0.5f + 0.5f * Mathf.Sin(t * 70f)) * Mathf.Clamp01((0.6f - t) * 4f) * 0.4f;
                if (t > 0.6f) b[i] += Sine(70f, t - 0.6f) * Mathf.Exp(-(t - 0.6f) * 25f);
            }
            LowPass(b, _ => 2500f);
            Normalize(b, 0.6f);
            FadeEdges(b, 0.003f);
            return b;
        }

        static float[] Rattle()
        {
            float[] b = Buffer(0.25f);
            foreach (float start in new[] { 0f, 0.08f, 0.14f })
            {
                int s = (int)(start * Rate);
                for (int i = 0; i < Rate * 0.03f && s + i < b.Length; i++)
                    b[s + i] += Noise() * Mathf.Exp(-i / (float)Rate * 120f);
            }
            LowPass(b, _ => 2500f);
            Normalize(b, 0.6f);
            return b;
        }

        static float[] Purr()
        {
            float[] b = Buffer(2f);
            for (int i = 0; i < b.Length; i++) b[i] = Noise();
            LowPass(b, _ => 300f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                b[i] *= 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 25f * t);
                b[i] *= 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * 0.5f * t); // breathing in and out
            }
            Normalize(b, 0.5f);
            return b;
        }

        static float[] Meow()
        {
            float[] b = Buffer(0.5f);
            float phase = 0f;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)b.Length;
                float f = t < 0.4f ? Mathf.Lerp(500f, 820f, t / 0.4f) : Mathf.Lerp(820f, 430f, (t - 0.4f) / 0.6f);
                phase += f / Rate;
                b[i] = (Mathf.Sin(2f * Mathf.PI * phase) + 0.4f * Mathf.Sin(4f * Mathf.PI * phase)) * Mathf.Sin(Mathf.PI * t);
            }
            Normalize(b, 0.5f);
            return b;
        }

        static float[] Tick(float freq, float seconds, float peak)
        {
            float[] b = Buffer(seconds);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                b[i] = Sine(freq, t) * Mathf.Exp(-t * 80f);
            }
            Normalize(b, peak);
            return b;
        }

        // ---------------- WAV writer ----------------

        static void WriteWav(string assetPath, float[] samples)
        {
            string full = Path.Combine(Directory.GetCurrentDirectory(), assetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(full));
            using var stream = new FileStream(full, FileMode.Create);
            using var w = new BinaryWriter(stream);
            int dataBytes = samples.Length * 2;
            w.Write(new[] { 'R', 'I', 'F', 'F' });
            w.Write(36 + dataBytes);
            w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
            w.Write(16);            // fmt chunk size
            w.Write((short)1);      // PCM
            w.Write((short)1);      // mono
            w.Write(Rate);
            w.Write(Rate * 2);      // byte rate
            w.Write((short)2);      // block align
            w.Write((short)16);     // bits per sample
            w.Write(new[] { 'd', 'a', 't', 'a' });
            w.Write(dataBytes);
            foreach (float s in samples) w.Write((short)(Mathf.Clamp(s, -1f, 1f) * 32767f));
        }
    }
}
