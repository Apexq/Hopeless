using System;
using System.Collections.Generic;
using System.IO;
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
                ["nightmare_sting"] = Sting(5f),
                ["lantern_out"] = LanternOut(),
                ["wake_gasp"] = WakeGasp(),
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
            sounds["whisper_crowd"] = WhisperSynth.Crowd(allLines.ToArray(), 14f);

            // The nightmare: the grandfather (older, deeper, slower), then the darkness answering in a stretched voice.
            NightmareScene dream = LevelDefinitions.Home().Nightmare;
            sounds["voice_grandpa"] = WhisperSynth.Speak(dream.GrandpaVoice, 501, 1.1f, 1.08f);
            sounds["voice_nightmare"] = Slow(WhisperSynth.Speak(dream.ShadowVoice, 502, 1.0f, 1.0f), 0.7f);

            foreach (var kv in sounds) WriteWav($"{Folder}/{kv.Key}.wav", kv.Value);
            AssetDatabase.Refresh();

            var clips = new Dictionary<string, AudioClip>();
            foreach (string name in sounds.Keys)
                clips[name] = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Folder}/{name}.wav");
            return clips;
        }

        /// <summary>Clip name of a level's i-th whisper line.</summary>
        public static string VoiceName(LevelDefinition level, int i) => $"voice_{level.SceneName}_{i}";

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
        /// The nightmare loop (20 s): three low tones that beat against each other, two high tones a
        /// half step apart, a cold wind and far metallic hits. Every frequency fits a whole number of
        /// cycles into 20 s, so the loop has no seam.
        /// </summary>
        static float[] MusicNightmare()
        {
            const float length = 20f;
            float[] drone = Buffer(length), wind = Buffer(length), b = Buffer(length);
            float[] low = { 55f, 58.25f, 82.4f };
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate;
                for (int v = 0; v < low.Length; v++)
                {
                    float s = 0f;
                    for (int h = 1; h <= 6; h++) s += Sine(low[v] * h, t) / h;
                    drone[i] += s * (0.6f + 0.4f * Sine((v + 1) / length, t));
                }
                b[i] = (Sine(1244.5f, t) + Sine(1318.5f, t)) * 0.02f * (0.5f + 0.5f * Sine(2f / length, t));
                wind[i] = Noise() * (0.5f + 0.5f * Sine(1f / length, t));
            }
            PeriodicLowPass(drone, 700f);
            PeriodicLowPass(wind, 380f);
            Normalize(drone, 0.5f);
            Normalize(wind, 0.3f);

            float[] partials = { 311f, 523f, 847f, 1290f, 1873f };
            foreach (float hit in new[] { 3.2f, 11.7f, 16.1f })
                for (int i = 0; i < Rate * 4; i++)
                {
                    float t = i / (float)Rate;
                    float s = 0f;
                    for (int k = 0; k < partials.Length; k++) s += Sine(partials[k] * (1f - 0.01f * t), t) / (k + 1);
                    AddWrapped(b, (int)(hit * Rate) + i, s * Mathf.Exp(-t * 1.4f) * Mathf.Min(1f, t * 300f) * 0.12f);
                }

            for (int i = 0; i < b.Length; i++) b[i] += drone[i] + wind[i];
            Normalize(b, 0.75f);
            return b;
        }

        /// <summary>
        /// The rising sting of the nightmare: six close tones slide up an octave, shaking faster and
        /// faster, over a rising wind. It ends at full volume with no fade - the cut is the wake-up.
        /// </summary>
        static float[] Sting(float seconds)
        {
            float[] tones = Buffer(seconds), riser = Buffer(seconds), b = Buffer(seconds);
            float[] start = { 220f, 233f, 311f, 330f, 466f, 494f };
            var phase = new float[start.Length];
            Band band = default;
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate, k = t / seconds;
                float tremolo = 0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * (4f + 10f * k) * t);
                for (int v = 0; v < start.Length; v++)
                {
                    phase[v] += start[v] * Mathf.Pow(2f, k) / Rate;
                    tones[i] += Mathf.Sin(2f * Mathf.PI * phase[v]);
                }
                tones[i] *= tremolo;
                riser[i] = band.Run(Noise(), 300f * Mathf.Pow(16f, k), 400f + 1500f * k);
            }
            Normalize(tones, 0.6f);
            Normalize(riser, 0.5f);
            for (int i = 0; i < b.Length; i++)
                b[i] = (tones[i] + riser[i]) * Mathf.Pow(i / (float)b.Length, 2.5f);
            Normalize(b, 0.95f);
            int tail = (int)(0.004f * Rate);
            for (int i = 0; i < tail; i++) b[b.Length - 1 - i] *= i / (float)tail;
            return b;
        }

        /// <summary>The grandfather's lantern going out: sparse crackles, a soft thump and a glass tick.</summary>
        static float[] LanternOut()
        {
            float[] b = Buffer(0.9f);
            for (int i = 0; i < b.Length; i++)
            {
                float t = i / (float)Rate, k = t / 0.9f;
                if (Rng.NextDouble() < 0.004 * (1f - k) * (1f - k))
                {
                    float spark = Noise();
                    for (int j = 0; j < 60 && i + j < b.Length; j++) b[i + j] += spark * Mathf.Exp(-j / 12f);
                }
                b[i] += Sine(70f, t) * Mathf.Exp(-t * 9f) * 0.6f;
                if (t > 0.05f) b[i] += Sine(3100f, t) * Mathf.Exp(-(t - 0.05f) * 60f) * 0.3f;
            }
            LowPass(b, _ => 4000f);
            Normalize(b, 0.7f);
            FadeEdges(b, 0.003f);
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
