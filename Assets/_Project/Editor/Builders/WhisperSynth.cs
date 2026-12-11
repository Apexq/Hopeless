using System.Collections.Generic;
using UnityEngine;

namespace Hopeless.EditorTools
{
    /// <summary>
    /// A tiny whispering voice. Turkish is written almost exactly as it is spoken, so each letter maps to one sound:
    ///  - whispering has no vocal cords, so the source is plain noise instead of a tone,
    ///  - vowels: the noise passes three resonators (formants F1-F3), like the shape of a mouth,
    ///  - s, ş, f...: a band of hissing noise,
    ///  - k, t, p...: a short silence, then a click of noise.
    /// </summary>
    public static class WhisperSynth
    {
        const int Rate = 22050;

        /// <summary>One sound: formant frequencies, how loud the "mouth" and the "hiss" are, and its length.</summary>
        struct Phone
        {
            public float F1, F2, F3, Mouth, HissFreq, Hiss, Seconds;
            public bool Stop; // silence first, then a burst

            public Phone(float f1, float f2, float f3, float mouth, float hissFreq, float hiss, float seconds, bool stop = false)
            { F1 = f1; F2 = f2; F3 = f3; Mouth = mouth; HissFreq = hissFreq; Hiss = hiss; Seconds = seconds; Stop = stop; }
        }

        static readonly Dictionary<char, Phone> Phones = new Dictionary<char, Phone>
        {
            ['a'] = new Phone(850, 1350, 2600, 1f, 4000, 0f, 0.15f),
            ['e'] = new Phone(620, 1900, 2600, 1f, 4000, 0f, 0.14f),
            ['ı'] = new Phone(450, 1450, 2500, 0.9f, 4000, 0f, 0.12f),
            ['i'] = new Phone(380, 2300, 3000, 0.9f, 4000, 0f, 0.12f),
            ['o'] = new Phone(560, 950, 2500, 1f, 4000, 0f, 0.15f),
            ['ö'] = new Phone(500, 1550, 2400, 1f, 4000, 0f, 0.14f),
            ['u'] = new Phone(400, 850, 2400, 0.9f, 4000, 0f, 0.13f),
            ['ü'] = new Phone(380, 1750, 2300, 0.9f, 4000, 0f, 0.13f),
            ['s'] = new Phone(400, 1600, 2600, 0f, 6800, 1f, 0.15f),
            ['z'] = new Phone(350, 1600, 2600, 0.15f, 6500, 0.7f, 0.11f),
            ['ş'] = new Phone(400, 1700, 2600, 0f, 3300, 1f, 0.15f),
            ['j'] = new Phone(350, 1700, 2600, 0.15f, 3200, 0.7f, 0.11f),
            ['f'] = new Phone(400, 1100, 2300, 0.1f, 7500, 0.4f, 0.11f),
            ['v'] = new Phone(400, 1100, 2300, 0.4f, 7000, 0.15f, 0.08f),
            ['h'] = new Phone(600, 1500, 2500, 0.5f, 2000, 0.15f, 0.09f),
            ['y'] = new Phone(320, 2200, 3000, 0.5f, 4000, 0.05f, 0.09f),
            ['ğ'] = new Phone(450, 1300, 2400, 0.5f, 4000, 0f, 0.08f),
            ['l'] = new Phone(400, 1250, 2700, 0.5f, 4000, 0f, 0.09f),
            ['r'] = new Phone(450, 1400, 1900, 0.4f, 2600, 0.15f, 0.07f),
            ['m'] = new Phone(280, 1000, 2200, 0.3f, 4000, 0f, 0.10f),
            ['n'] = new Phone(300, 1600, 2600, 0.35f, 4000, 0f, 0.09f),
            ['k'] = new Phone(500, 1800, 2600, 0f, 2100, 0.9f, 0.11f, true),
            ['g'] = new Phone(400, 1700, 2500, 0.1f, 1900, 0.6f, 0.09f, true),
            ['t'] = new Phone(400, 1700, 2600, 0f, 5000, 0.9f, 0.10f, true),
            ['d'] = new Phone(380, 1700, 2600, 0.1f, 4200, 0.6f, 0.08f, true),
            ['p'] = new Phone(400, 900, 2300, 0f, 1000, 0.8f, 0.10f, true),
            ['b'] = new Phone(350, 900, 2300, 0.1f, 900, 0.5f, 0.08f, true),
            ['ç'] = new Phone(400, 1800, 2600, 0f, 3400, 1f, 0.15f, true),
            ['c'] = new Phone(380, 1800, 2600, 0.1f, 3200, 0.7f, 0.11f, true),
            [' '] = new Phone(500, 1500, 2500, 0f, 4000, 0f, 0.09f),
            [','] = new Phone(500, 1500, 2500, 0f, 4000, 0f, 0.22f),
        };

        /// <summary>A resonator: lets noise around one frequency ring, like blowing over a bottle.</summary>
        struct Resonator
        {
            float y1, y2;
            public float Next(float x, float freq, float width)
            {
                float r = Mathf.Exp(-Mathf.PI * width / Rate);
                float angle = 2f * Mathf.PI * freq / Rate;
                // sin(angle) evens out the loudness: without it low frequencies would ring much louder.
                float y = (1f - r) * 2f * Mathf.Sin(angle) * x + 2f * r * Mathf.Cos(angle) * y1 - r * r * y2;
                y2 = y1;
                y1 = y;
                return y;
            }
        }

        /// <summary>Whispers a Turkish sentence. tempo 1 = normal; mouthSize below 1 sounds bigger and darker.</summary>
        public static float[] Speak(string text, int seed, float tempo = 1.25f, float mouthSize = 0.92f)
        {
            var sounds = new List<Phone>();
            foreach (char raw in text)
            {
                // Turkish lower-casing by hand, so it doesn't depend on the computer's language.
                char c = raw == 'I' ? 'ı' : raw == 'İ' ? 'i' : char.ToLowerInvariant(raw);
                if (c == '.' || c == '?' || c == '!' || c == '…') c = ',';
                if (c == 'â') c = 'a';
                if (Phones.TryGetValue(c, out Phone p)) sounds.Add(p);
            }

            float seconds = 1.0f; // room for the echo
            foreach (Phone p in sounds) seconds += p.Seconds * tempo;
            var b = new float[Mathf.CeilToInt(seconds * Rate)];

            var rng = new System.Random(seed);
            Resonator r1 = default, r2 = default, r3 = default, hiss = default;
            float f1 = 500, f2 = 1500, f3 = 2500, mouth = 0f, hissAmp = 0f, hissFreq = 4000;
            float glide = 1f - Mathf.Exp(-1f / (0.018f * Rate)); // the mouth needs ~18 ms to change shape
            int pos = 0;
            float previous = 0f;

            foreach (Phone p in sounds)
            {
                int n = (int)(p.Seconds * tempo * Rate);
                for (int i = 0; i < n && pos < b.Length; i++, pos++)
                {
                    float t = i / (float)n;
                    float targetHiss = p.Hiss;
                    if (p.Stop) targetHiss = t < 0.45f ? 0f : p.Hiss * Mathf.Exp(-(t - 0.45f) * 5f);

                    f1 += (p.F1 * mouthSize - f1) * glide;
                    f2 += (p.F2 * mouthSize - f2) * glide;
                    f3 += (p.F3 * mouthSize - f3) * glide;
                    mouth += (p.Mouth - mouth) * glide;
                    hissFreq += (p.HissFreq - hissFreq) * glide * 3f;
                    hissAmp += (targetHiss - hissAmp) * glide * 2f;

                    float noise = (float)rng.NextDouble() * 2f - 1f;
                    float voice = r1.Next(noise, f1, 130f) * 0.8f + r2.Next(noise, f2, 160f) + r3.Next(noise, f3, 260f) * 0.8f;
                    float airy = voice - previous * 0.75f; // whispering has little bass
                    previous = voice;
                    b[pos] = airy * mouth * 4f + hiss.Next(noise, hissFreq, 1400f) * hissAmp * 0.55f;
                }
            }

            // Two echoes make it sound like it comes from inside an empty room (or a head).
            foreach ((float delay, float gain) in new[] { (0.19f, 0.35f), (0.41f, 0.18f) })
            {
                int d = (int)(delay * Rate);
                for (int i = b.Length - 1; i >= d; i--) b[i] += b[i - d] * gain;
            }

            float max = 0.0001f;
            foreach (float s in b) max = Mathf.Max(max, Mathf.Abs(s));
            for (int i = 0; i < b.Length; i++) b[i] *= 0.85f / max;
            return b;
        }

        /// <summary>Many overlapping whispers that wrap around the end: a seamless murmuring crowd.</summary>
        public static float[] Crowd(string[] lines, float seconds)
        {
            var b = new float[(int)(seconds * Rate)];
            var rng = new System.Random(21);
            int voices = lines.Length * 2;
            for (int v = 0; v < voices; v++)
            {
                float[] voice = Speak(lines[v % lines.Length], 100 + v, 1.1f + (float)rng.NextDouble() * 0.5f, 0.8f + (float)rng.NextDouble() * 0.3f);
                int start = (int)(v / (float)voices * b.Length);
                for (int i = 0; i < voice.Length; i++) b[(start + i) % b.Length] += voice[i] * 0.4f;
            }
            float max = 0.0001f;
            foreach (float s in b) max = Mathf.Max(max, Mathf.Abs(s));
            for (int i = 0; i < b.Length; i++) b[i] *= 0.6f / max;
            return b;
        }
    }
}
