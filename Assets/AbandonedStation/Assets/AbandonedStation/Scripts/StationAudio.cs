using UnityEngine;

namespace AbandonedStation
{
    /// Every sound in the prototype is synthesized here at startup (no audio files needed).
    public static class StationAudio
    {
        const int SR = 44100;
        const double TwoPi = System.Math.PI * 2.0;

        static float White(System.Random r) { return (float)(r.NextDouble() * 2.0 - 1.0); }

        static AudioClip Clip(string name, float[] d, float peak)
        {
            float m = 0.0001f;
            for (int i = 0; i < d.Length; i++) m = Mathf.Max(m, Mathf.Abs(d[i]));
            float g = peak / m;
            for (int i = 0; i < d.Length; i++) d[i] *= g;
            var c = AudioClip.Create(name, d.Length, 1, SR, false);
            c.SetData(d, 0);
            return c;
        }

        // ------------------------------------------------------------ ambience (10 s loop)
        public static AudioClip Ambience()
        {
            const float len = 10f;
            int n = (int)(SR * len);
            int fade = SR / 2;
            var rng = new System.Random(11);
            var buf = new float[n + fade];
            float lp1 = 0f, lp2 = 0f;
            for (int i = 0; i < buf.Length; i++)
            {
                double t = (double)i / SR;
                lp1 += (White(rng) - lp1) * 0.02f;
                lp2 += (lp1 - lp2) * 0.05f;
                float swell = 0.65f + 0.35f * (float)System.Math.Sin(TwoPi * 0.1 * t);
                float hum = (float)(System.Math.Sin(TwoPi * 100.0 * t) * 0.35
                                  + System.Math.Sin(TwoPi * 200.0 * t) * 0.15
                                  + System.Math.Sin(TwoPi * 300.0 * t) * 0.05);
                buf[i] = lp2 * 9f * swell + hum * 0.18f;
            }
            var d = new float[n];
            for (int i = 0; i < n; i++) d[i] = buf[i];
            for (int i = 0; i < fade; i++) d[i] = Mathf.Lerp(buf[n + i], buf[i], i / (float)fade);   // seamless loop

            AddPing(d, 1.3f, 1850f, 0.12f);
            AddPing(d, 4.7f, 2300f, 0.10f);
            AddPing(d, 7.9f, 1600f, 0.14f);
            return Clip("StationAmbience", d, 0.8f);
        }

        static void AddPing(float[] d, float startSec, float freq, float amp)
        {
            int n = d.Length, s0 = (int)(startSec * SR), len = (int)(0.35f * SR);
            for (int i = 0; i < len; i++)
            {
                double t = (double)i / SR;
                d[(s0 + i) % n] += (float)(System.Math.Sin(TwoPi * freq * t) * System.Math.Exp(-t * 38.0) * amp);
            }
        }

        // ------------------------------------------------------------ one-shots
        public static AudioClip Knock()
        {
            int n = (int)(SR * 0.45f);
            var d = new float[n];
            var rng = new System.Random(3);
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR;
                lp += (White(rng) - lp) * 0.15f;
                d[i] = (float)(System.Math.Sin(TwoPi * (95.0 * t - 60.0 * t * t)) * System.Math.Exp(-t * 22.0))
                     + lp * (float)System.Math.Exp(-t * 55.0) * 0.8f;
            }
            return Clip("Knock", d, 0.9f);
        }

        public static AudioClip Scrape()
        {
            const float len = 2.4f;
            int n = (int)(SR * len);
            var d = new float[n];
            var rng = new System.Random(4);
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR;
                lp += (White(rng) - lp) * 0.22f;
                float env = (float)System.Math.Sin(System.Math.PI * t / len);
                float drag = 0.35f + 0.65f * Mathf.Abs((float)System.Math.Sin(TwoPi * 2.5 * t + 0.7 * System.Math.Sin(TwoPi * 0.4 * t)));
                d[i] = lp * drag * env;
            }
            return Clip("Scrape", d, 0.8f);
        }

        public static AudioClip Footstep()
        {
            int n = (int)(SR * 0.22f);
            var d = new float[n];
            var rng = new System.Random(5);
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR;
                lp += (White(rng) - lp) * 0.3f;
                d[i] = (float)(lp * System.Math.Exp(-t * 28.0) + System.Math.Sin(TwoPi * 70.0 * t) * System.Math.Exp(-t * 35.0) * 0.8);
            }
            return Clip("Footstep", d, 0.7f);
        }

        public static AudioClip Click()
        {
            int n = (int)(SR * 0.07f);
            var d = new float[n];
            var rng = new System.Random(6);
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR;
                d[i] = (float)(System.Math.Sin(TwoPi * 1400.0 * t) * System.Math.Exp(-t * 90.0))
                     + White(rng) * (float)System.Math.Exp(-t * 120.0) * 0.5f;
            }
            return Clip("Click", d, 0.6f);
        }

        public static AudioClip Buzzer()
        {
            int n = (int)(SR * 0.55f);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR;
                double sq = System.Math.Sin(TwoPi * 110.0 * t) > 0 ? 1.0 : -1.0;
                double env = System.Math.Min(1.0, t / 0.01) * System.Math.Exp(-t * 3.0);
                d[i] = (float)((sq * 0.5 + System.Math.Sin(TwoPi * 220.0 * t) * 0.3) * env);
            }
            return Clip("Buzzer", d, 0.7f);
        }

        public static AudioClip Unlock()
        {
            const float len = 2.8f;
            int n = (int)(SR * len);
            var d = new float[n];
            var rng = new System.Random(7);
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR;
                lp += (White(rng) - lp) * 0.05f;
                double clank = System.Math.Sin(TwoPi * 240.0 * t) * System.Math.Exp(-t * 9.0) + System.Math.Sin(TwoPi * 587.0 * t) * System.Math.Exp(-t * 14.0) * 0.6;
                double rumble = lp * 5.0 * System.Math.Min(1.0, t / 0.4) * System.Math.Min(1.0, (len - t) / 0.5);
                double rattle = White(rng) * 0.15 * System.Math.Max(0.0, System.Math.Sin(TwoPi * 14.0 * t)) * System.Math.Min(1.0, t / 0.3);
                d[i] = (float)(clank * 0.8 + rumble + rattle);
            }
            return Clip("Unlock", d, 0.9f);
        }

        // ------------------------------------------------------------ radio melodies (8 s loops)
        const float MelodyLen = 8f;
        static float Snap(float f) { return Mathf.Round(f * MelodyLen) / MelodyLen; }

        public static AudioClip Tension()
        {
            int n = (int)(SR * MelodyLen);
            var d = new float[n];
            float f1 = Snap(55f), f2 = Snap(58.27f), f3 = Snap(116.54f);
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR;
                double trem = 0.65 + 0.35 * System.Math.Sin(TwoPi * 0.5 * t);
                double s = System.Math.Sin(TwoPi * f1 * t) + 0.9 * System.Math.Sin(TwoPi * f2 * t) + 0.35 * System.Math.Sin(TwoPi * f3 * t);
                d[i] = (float)(s * 0.2 * trem);
            }
            for (int k = 0; k < 8; k++) { AddThump(d, k + 0.0f, 0.9f); AddThump(d, k + 0.3f, 0.55f); }
            AddTone(d, 1.5f, 932.33f, 4.5f, 0.07f, 0.7f, 0.5f, 0.35f);
            AddTone(d, 5.0f, 659.25f, 4.5f, 0.06f, 0.7f, 0.6f, 0.35f);
            return Clip("MelodyTension", d, 0.8f);
        }

        public static AudioClip Mystery()
        {
            int n = (int)(SR * MelodyLen);
            var d = new float[n];
            float[] notes = { 659.25f, 783.99f, 880f, 987.77f, 1174.66f, 1318.51f };
            int[] pattern = { 0, 2, 4, 2, 3, 1, 2, -1, 0, 3, 5, 3, 4, 2, 1, -1 };
            for (int i = 0; i < pattern.Length; i++)
                if (pattern[i] >= 0) AddTone(d, i * 0.5f, notes[pattern[i]], 2.5f, 0.35f, 2.4f, 0.004f, 0.4f);
            float p1 = Snap(164.81f), p2 = Snap(246.94f);
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR;
                double swell = 0.5 + 0.5 * System.Math.Sin(TwoPi * t / MelodyLen - System.Math.PI / 2.0);
                d[i] += (float)((System.Math.Sin(TwoPi * p1 * t) + 0.7 * System.Math.Sin(TwoPi * p2 * t)) * 0.05 * swell);
            }
            return Clip("MelodyMystery", d, 0.8f);
        }

        static void AddTone(float[] d, float startSec, float freq, float dur, float amp, float decay, float attack, float bell)
        {
            int n = d.Length, s0 = (int)(startSec * SR), len = (int)(dur * SR);
            for (int i = 0; i < len; i++)
            {
                double t = (double)i / SR;
                double env = System.Math.Min(1.0, t / attack) * System.Math.Exp(-t * decay);
                double ph = TwoPi * freq * t;
                double v = System.Math.Sin(ph) + bell * System.Math.Sin(2.0 * ph) * System.Math.Exp(-t * decay);
                d[(s0 + i) % n] += (float)(v * env * amp);
            }
        }

        static void AddThump(float[] d, float startSec, float amp)
        {
            int n = d.Length, s0 = (int)(startSec * SR), len = (int)(0.4f * SR);
            for (int i = 0; i < len; i++)
            {
                double t = (double)i / SR;
                double v = System.Math.Sin(TwoPi * (60.0 * t - 40.0 * t * t)) * System.Math.Exp(-t * 12.0);
                d[(s0 + i) % n] += (float)(v * amp * 0.6);
            }
        }
    }
}
