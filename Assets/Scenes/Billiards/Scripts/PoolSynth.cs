using System;
using UnityEngine;


namespace Assets.Scenes.Billiards.Scripts
{
    // Layered, synthesized celebration sounds with stereo echo.
    public static class PoolSynth
    {
        private const int Rate = 44100;

        private static System.Random random = new(5);


        // A low thump followed by a shower of crackles.
        public static AudioClip Boom()
        {
            var   mix = NewMix(1.8f);
            float low = 0f;

            for (int i = 0; i < (int)(1.1f * Rate); i++)
            {
                float t = i / (float)Rate;
                low    += (Noise() - low) * 0.04f;
                mix[i] += low * Mathf.Exp(-4f * t) * 2.2f;
            }

            Kick(mix, 0f, 0.9f);

            for (int c = 0; c < 90; c++)
            {
                int   start = (int)((0.2f + (float)random.NextDouble() * 1.3f) * Rate);
                float level = 0.35f * (1f - start / (1.6f * Rate));

                for (int i = 0; i < 160 && start + i < mix.Length; i++)
                {
                    mix[start + i] += Noise() * level * (1f - i / 160f);
                }
            }

            return Finish("Firework Boom", mix);

        }   // Boom()


        // Two inharmonic pings, like a coin landing on coins.
        public static AudioClip Coin()
        {
            var mix = NewMix(0.6f);

            Bell(mix, 0.00f, 0.18f,  95, 0.3f);
            Bell(mix, 0.06f, 0.45f, 100, 0.35f);

            return Finish("Coin", mix);

        }   // Coin()


        public static AudioClip Launch()
        {
            var   mix   = NewMix(0.9f);
            float phase = 0f;

            for (int i = 0; i < (int)(0.8f * Rate); i++)
            {
                float t = i / (0.8f * Rate);
                phase  += 2f * Mathf.PI * Mathf.Lerp(450f, 1700f, t * t) / Rate;
                mix[i] += (Mathf.Sin(phase) * 0.1f + Noise() * 0.06f) * Mathf.Sin(Mathf.PI * t);
            }

            return Finish("Firework Launch", mix);

        }   // Launch()


        // A drum roll into a full anthem: melody, harmony, bass, drums and a final crash.
        public static AudioClip MatchWin()
        {
            var mix = NewMix(8.5f);

            for (int i = 0; i < 24; i++)
            {
                Snare(mix, i * 0.04f, 0.05f + i * 0.012f);
            }

            float[] times   = { 1.0f, 1.25f, 1.5f, 1.75f, 2.25f, 2.75f, 3.0f, 3.25f, 3.75f, 4.0f, 4.25f };
            float[] lengths = { 0.2f, 0.20f, 0.2f, 0.45f, 0.45f, 0.20f, 0.2f, 0.45f, 0.02f, 0.2f, 0.70f };
            int  [] melody  = {   72,    72,   72,    76,    74,    76,   77,    79,    77,   79,    81 };

            for (int i = 0; i < times.Length; i++)
            {
                Brass(mix, times[i], lengths[i], melody[i],     0.2f);
                Brass(mix, times[i], lengths[i], melody[i] - 5, 0.11f);
            }

            Chord(mix, 1.00f, 1.2f, 0.07f, 60, 64, 67);
            Chord(mix, 2.25f, 0.9f, 0.07f, 59, 62, 67);
            Chord(mix, 3.25f, 1.6f, 0.07f, 60, 65, 69);
            Chord(mix, 5.00f, 2.6f, 0.12f, 60, 64, 67, 72, 76, 79, 84);
            Brass(mix, 5.00f, 2.6f,    84, 0.18f);

            for (int beat = 0; beat < 16; beat++)
            {
                float time = 1f + beat * 0.25f;
                Kick(mix, time, (beat % 2 == 0) ? 0.7f : 0.25f);

                if (beat % 2 == 1)
                {
                    Snare(mix, time, 0.22f);
                }

                Brass(mix, time, 0.2f, (beat < 5) ? 48 : (beat < 9) ? 43 : 41, 0.14f);
            }

            Brass (mix, 5.0f, 2.6f, 36, 0.3f);
            Kick  (mix, 5.0f, 1.0f);
            Cymbal(mix, 1.0f, 1.5f, 0.2f);
            Cymbal(mix, 5.0f, 3.0f, 0.35f);

            for (int i = 0; i < 28; i++)
            {
                Bell(mix, 5.1f + i * 0.08f, 0.6f, 84 + new[] { 0, 4, 7, 12, 7, 4 }[i % 6], 0.07f);
            }

            return Finish("Match Anthem", mix);

        }   // MatchWin()


        // A drum pickup, a rising brass call and a big held chord with sparkle.
        public static AudioClip RackWin()
        {
            var mix = NewMix(3.2f);

            for (int i = 0; i < 6; i++)
            {
                Snare(mix, i * 0.06f, 0.15f + i * 0.05f);
            }

            int[] call = { 67, 72, 76, 79 };

            for (int i = 0; i < call.Length; i++)
            {
                Brass(mix, 0.38f + i * 0.13f, 0.16f, call[i], 0.22f);
            }

            Chord (mix, 0.95f, 1.5f, 0.13f, 60, 64, 67, 72, 76, 84);
            Brass (mix, 0.95f, 1.5f, 36, 0.28f);
            Kick  (mix, 0.95f, 0.9f);
            Cymbal(mix, 0.95f, 1.8f, 0.3f);

            for (int i = 0; i < 12; i++)
            {
                Bell(mix, 1.05f + i * 0.07f, 0.5f, 84 + new[] { 0, 4, 7, 12 }[i % 4], 0.08f);
            }

            return Finish("Rack Fanfare", mix);

        }   // RackWin()




        // Adds a voice to the mix: the function returns the sample at a time since the note began.
        private static void Add(float[] mix, float start, float seconds, Func<float, float> voice)
        {
            int first = (int)(start * Rate);
            int count = Mathf.Min((int)(seconds * Rate), mix.Length - first);

            for (int i = 0; i < count; i++)
            {
                mix[first + i] += voice(i / (float)Rate);
            }

        }   // Add()


        private static void Bell(float[] mix, float start, float seconds, int note, float level)
        {
            float frequency = Pitch(note);

            Add(mix, start, seconds, t =>
                (Mathf.Sin(2f * Mathf.PI * frequency * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * frequency * 2.76f * t))
               * Mathf.Exp(-t * 7f / seconds) * level);

        }   // Bell()


        private static void Brass(float[] mix, float start, float seconds, int note, float level)
        {
            float frequency = Pitch(note);

            Add(mix, start, seconds + 0.12f, t =>
            {
                float attack = Mathf.Min(1f, t / 0.025f);
                float fade   = Mathf.Clamp01((seconds + 0.12f - t) / 0.12f);
                float wobble = Mathf.Sin(2f * Mathf.PI * 5.5f * t) * 0.15f * Mathf.Clamp01(t * 2f - 0.4f);
                float phase  = 2f * Mathf.PI * frequency * t + wobble * frequency / 100f;
                float sum    = 0f;

                for (int h = 1; h <= 7; h++)
                {
                    sum += Mathf.Sin(phase * h) / h;
                }

                return sum * attack * fade * level;
            });

        }   // Brass()


        private static void Chord(float[] mix, float start, float seconds, float level, params int[] notes)
        {
            foreach (int note in notes)
            {
                // Two slightly detuned copies make the chord wide.
                float frequency = Pitch(note);

                Add(mix, start, seconds, t =>
                    (Mathf.Sin(2f * Mathf.PI * frequency * 0.997f * t) + Mathf.Sin(2f * Mathf.PI * frequency * 1.003f * t))
                   * Mathf.Min(1f, t / 0.04f) * Mathf.Clamp01((seconds - t) / 0.5f) * level * 0.5f);
            }

        }   // Chord()


        private static void Cymbal(float[] mix, float start, float seconds, float level)
        {
            float previous = 0f;

            Add(mix, start, seconds, t =>
            {
                float noise = Noise();
                float high  = noise - previous;
                previous    = noise;

                return high * Mathf.Exp(-t * 3.5f / seconds) * level * 0.6f;
            });

        }   // Cymbal()


        // Echoes crossing between the speakers, then soft limiting so nothing clips.
        private static AudioClip Finish(string name, float[] dry)
        {
            int tail   = Rate / 2;
            int length = dry.Length + tail;
            var stereo = new float[length * 2];
            int left   = (int)(0.11f * Rate);
            int right  = (int)(0.17f * Rate);

            for (int i = 0; i < length; i++)
            {
                float sample = (i < dry.Length) ? dry[i] : 0f;
                float echoL  = (i >= right) ? stereo[(i - right) * 2 + 1] * 0.32f : 0f;
                float echoR  = (i >= left)  ? stereo[(i - left)  * 2]     * 0.32f : 0f;

                stereo[i * 2]     = sample + echoL;
                stereo[i * 2 + 1] = sample + echoR;
            }

            for (int i = 0; i < stereo.Length; i++)
            {
                stereo[i] = (float)Math.Tanh(stereo[i] * 1.1f) * 0.95f;
            }

            AudioClip clip = AudioClip.Create(name, length, 2, Rate, false);
            clip.SetData(stereo, 0);

            return clip;

        }   // Finish()


        private static void Kick(float[] mix, float start, float level) =>
            Add(mix, start, 0.35f, t => Mathf.Sin(2f * Mathf.PI * (45f * t + 4f * (1f - Mathf.Exp(-25f * t))))
                                           * Mathf.Exp(-9f * t) * level);


        private static float[] NewMix(float seconds) => new float[(int)(Rate * seconds)];


        private static float Noise() => (float)random.NextDouble() * 2f - 1f;


        private static float Pitch(int midi) => 440f * Mathf.Pow(2f, (midi - 69) / 12f);


        private static void Snare(float[] mix, float start, float level) =>
            Add(mix, start, 0.15f, t => (Noise() * 0.8f + Mathf.Sin(2f * Mathf.PI * 190f * t) * 0.4f)
                                        * Mathf.Exp(-28f * t) * level);


    }   // class PoolSynth

}   // namespace Assets.Scenes.Billiards.Scripts
