using UnityEngine;


namespace Billiards
{
    // Sound effects generated in code, plus the music tracks.
    public sealed class PoolAudio : MonoBehaviour
    {
        private const int Rate = 44100;

        private AudioSource effects;
        private AudioSource music;
        private AudioClip   button;
        private AudioClip   click;
        private AudioClip   cushion;
        private AudioClip   fallback;    // Generated loop, used only when there are no music files.
        private AudioClip   pocket;
        private AudioClip   strike;
        private AudioClip[] tracks;
        private int         choice  = -1; // 0 = random, otherwise track number.
        private int         current = -1;



        public void ApplyVolumes()
        {
            AudioListener.volume = GameSettings.Get(Setting.MasterVolume);
            music.volume         = GameSettings.IsOn(Setting.Music) ? GameSettings.Get(Setting.MusicVolume) : 0f;

            ApplyTrack();

        }   // ApplyVolumes()


        public void Button ()            => Play(button,  0.6f);
        public void Click  (float speed) => Play(click,   Mathf.Clamp01(speed / 30f));
        public void Cushion(float speed) => Play(cushion, Mathf.Clamp01(speed / 30f));
        public void Pocket ()            => Play(pocket,  1.0f);
        public void Strike (float power) => Play(strike,  0.3f + 0.7f * power);


        public void SetTracks(AudioClip[] clips)
        {
            tracks = clips ?? new AudioClip[0];
            choice = -1;

            ApplyVolumes();

        }   // SetTracks()



        private void ApplyTrack()
        {
            if (tracks == null)
            {
                return;
            }

            int wanted = Mathf.Clamp(Mathf.RoundToInt(GameSettings.Get(Setting.MusicTrack)), 0, tracks.Length);

            if (wanted == choice)
            {
                return;
            }

            choice = wanted;

            if (tracks.Length == 0)
            {
                fallback = (fallback != null) ? fallback : Music();
                PlayTrack(fallback, true);
            }
            else if (choice == 0)
            {
                PlayRandom();
            }
            else
            {
                current = choice - 1;
                PlayTrack(tracks[current], false);
            }

        }   // ApplyTrack()


        private void Awake()
        {
            effects = gameObject.AddComponent<AudioSource>();
            music   = gameObject.AddComponent<AudioSource>();

            button  = Tone("Button",  0.07f,  660f, 35f, 0.0f);
            click   = Tone("Click",   0.06f, 2400f, 60f, 0.5f);
            cushion = Tone("Cushion", 0.12f,  170f, 30f, 0.2f);
            pocket  = Tone("Pocket",  0.30f,   95f, 12f, 0.3f);
            strike  = Tone("Strike",  0.08f,  900f, 45f, 0.4f);

        }   // Awake()


        private static AudioClip Clip(string name, float[] samples)
        {
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, Rate, false);
            clip.SetData(samples, 0);

            return clip;

        }   // Clip()


        // A decaying sine with some noise mixed in.
        // Slow four-chord loop.
        private static AudioClip Music()
        {
            float[][] chords =
            {
                new[] { 220.00f, 261.63f, 329.63f },
                new[] { 174.61f, 220.00f, 261.63f },
                new[] { 130.81f, 196.00f, 329.63f },
                new[] { 196.00f, 246.94f, 293.66f }
            };

            const float length  = 3f;
            var         samples = new float[(int)(Rate * length) * chords.Length];
            int         perBar  = samples.Length / chords.Length;

            for (int i = 0; i < samples.Length; i++)
            {
                float t        = (i % perBar) / (float)Rate;
                float envelope = Mathf.Min(1f, t * 2f, (length - t) * 2f);
                float sum      = 0f;

                foreach (float note in chords[i / perBar])
                {
                    sum += Mathf.Sin(2f * Mathf.PI * note * t);
                }

                samples[i] = sum * envelope * 0.12f;
            }

            return Clip("Music", samples);

        }   // Music()


        private void Play(AudioClip clip, float volume)
        {
            if (volume > 0.02f)
            {
                effects.PlayOneShot(clip, volume * GameSettings.Get(Setting.EffectsVolume));
            }

        }   // Play()


        private void PlayRandom()
        {
            int next = Random.Range(0, tracks.Length);

            // Avoid repeating the track that just played.
            if (tracks.Length > 1 && next == current)
            {
                next = (next + 1) % tracks.Length;
            }

            current = next;

            PlayTrack(tracks[current], false);

        }   // PlayRandom()


        private void PlayTrack(AudioClip clip, bool loop)
        {
            music.clip = clip;
            music.loop = loop;
            music.Play();

        }   // PlayTrack()


        private static AudioClip Tone(string name, float seconds, float frequency, float decay, float noise)
        {
            var samples = new float[(int)(Rate * seconds)];
            var random   = new System.Random(1);

            for (int i = 0; i < samples.Length; i++)
            {
                float t    = i / (float)Rate;
                float wave = Mathf.Sin(2f * Mathf.PI * frequency * t);
                float hiss = (float)random.NextDouble() * 2f - 1f;
                samples[i] = Mathf.Lerp(wave, hiss, noise) * Mathf.Exp(-decay * t);
            }

            return Clip(name, samples);

        }   // Tone()


        private void Update()
        {
            // Whenever a track ends, chosen or random, move on to another random one.
            if (tracks != null && tracks.Length > 0 && Application.isFocused && !music.isPlaying)
            {
                PlayRandom();
            }

        }   // Update()


    }   // class PoolAudio

}   // namespace Billiards
