using System;
using UnityEngine;
using Random = UnityEngine.Random;


namespace Assets.Scenes.Billiards.Scripts
{
    // Sound effects generated in code, plus the music tracks.
    public sealed class PoolAudio : MonoBehaviour
    {
        private const int Rate = 44100;

        private AudioClip   boom;
        private AudioClip   button;
        private AudioClip   click;
        private AudioClip   coin;
        private AudioClip   cushion;
        private AudioSource effects;
        private AudioClip   fallback;    // Generated loop, used only when there are no music files.
        private AudioClip   foul;
        private AudioClip   launch;
        private AudioClip   matchWin;
        private AudioSource music;
        private AudioClip   pocket;
        private AudioClip   rackWin;
        private AudioClip   scratch;
        private AudioClip   strike;
        private AudioClip[] tracks;

        private int         choice  = -1; // 0 = random, otherwise track number.
        private int         current = -1;
        private float       duckUntil;    // Music stays quiet while a fanfare plays.



        public void ApplyVolumes()
        {
            AudioListener.volume = GameSettings.Get(Setting.MasterVolume);
            music.volume = MusicLevel;

            ApplyTrack();

        }   // ApplyVolumes()


        public void Boom   ()             => Play(boom,    0.8f);
        public void Button ()             => Play(button,  0.6f);
        public void Click  (float speed ) => Play(click,   Mathf.Clamp01(speed / 30f));
        public void Coin   (float volume) => Play(coin,    volume);
        public void Cushion(float speed ) => Play(cushion, Mathf.Clamp01(speed / 30f));
        public void Foul   ()             => Play(foul,    0.9f);
        public void Launch ()             => Play(launch,  0.5f);
        public void Pocket ()             => Play(pocket,  1.0f);
        public void Strike (float power ) => Play(strike,  0.3f + 0.7f * power);
        public void Scratch()             => Play(scratch, 1.0f);


        public void PlayRandomEffect()
        {
            int pick = Random.Range(0, 9);

            switch (pick)
            {
                case 0 : Boom   ();     break;
                case 1 : Button ();     break;
                case 2 : Click  (15f);  break;
                case 3 : Cushion(15f);  break;
                case 4 : Foul   ();     break;
                case 5 : Launch ();     break;
                case 6 : Pocket ();     break;
                case 7 : Scratch();     break;
                default: Strike (0.7f); break;
            }

        }   // PlayRandomEffect()


        public void MatchWin()
        {
            duckUntil = Time.unscaledTime + 8f;
            Play(matchWin, 1.0f);

        }   // MatchWin()


        public void RackWin()
        {
            duckUntil = Time.unscaledTime + 3f;
            Play(rackWin, 1.0f);

        }   // RackWin()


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
            effects  = gameObject.AddComponent<AudioSource>();
            music    = gameObject.AddComponent<AudioSource>();

            button   = Tone("Button",  0.07f,  660f, 35f, 0.0f);
            click    = Tone("Click",   0.06f, 2400f, 60f, 0.5f);
            cushion  = Tone("Cushion", 0.12f,  170f, 30f, 0.2f);
            pocket   = Tone("Pocket",  0.30f,   95f, 12f, 0.3f);
            strike   = Tone("Strike",  0.08f,  900f, 45f, 0.4f);

            // Two   low buzzes for a foul, a rising arpeggio for a rack, a longer fanfare for the match.
            foul     = Jingle("Foul", 0.18f, true, 155.6f, 0f, 116.5f, 116.5f);
            rackWin  = PoolSynth.RackWin();
            matchWin = PoolSynth.MatchWin();
            coin     = PoolSynth.Coin();
            launch   = PoolSynth.Launch();
            boom     = PoolSynth.Boom();
            scratch  = Slide("Scratch", 0.7f, 900f, 110f);

        }   // Awake()


        // Notes played one after another. A frequency of 0 is a rest.
        private static AudioClip Jingle(string name, float noteSeconds, bool buzz, params float[] notes)
        {
            int perNote = (int)(Rate * noteSeconds);
            var samples = new float[perNote * notes.Length];

            for (int i = 0; i < samples.Length; i++)
            {
                float note = notes[i / perNote];
                float t = (i % perNote) / (float)Rate;
                float wave = Mathf.Sin(2f * Mathf.PI * note * t);
                float envelope = Mathf.Min(1f, t * 200f) * Mathf.Clamp01((noteSeconds - t) * 25f);

                wave = buzz ? Mathf.Sign(wave) * 0.5f : wave + 0.3f * Mathf.Sin(4f * Mathf.PI * note * t);
                samples[i] = (note > 0f) ? wave * envelope * 0.45f : 0f;
            }

            return Clip(name, samples);

        }   // Jingle()


        private static AudioClip Clip(string name, float[] samples)
        {
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, Rate, false);
            clip.SetData(samples, 0);

            return clip;

        }   // Clip()


        // Slow four-chord loop.  A decaying sine with some noise mixed in.
        private static AudioClip Music()
        {
            float[][] chords =
            {
                new[] { 220.00f, 261.63f, 329.63f },
                new[] { 174.61f, 220.00f, 261.63f },
                new[] { 130.81f, 196.00f, 329.63f },
                new[] { 196.00f, 246.94f, 293.66f }
            };

            const float length = 3f;
            var samples = new float[(int)(Rate * length) * chords.Length];
            int perBar = samples.Length / chords.Length;

            for (int i = 0; i < samples.Length; i++)
            {
                float t = (i % perBar) / (float)Rate;
                float envelope = Mathf.Min(1f, t * 2f, (length - t) * 2f);
                float sum = 0f;

                foreach (float note in chords[i / perBar])
                {
                    sum += Mathf.Sin(2f * Mathf.PI * note * t);
                }

                samples[i] = sum * envelope * 0.12f;
            }

            return Clip("Music", samples);

        }   // Music()


        private float MusicLevel => GameSettings.IsOn(Setting.Music) ? GameSettings.Get(Setting.MusicVolume) : 0f;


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


        // A falling whistle.
        private static AudioClip Slide(string name, float seconds, float from, float to)
        {
            var samples = new float[(int)(Rate * seconds)];
            float phase = 0f;

            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)samples.Length;
                phase += 2f * Mathf.PI * Mathf.Lerp(from, to, t) / Rate;
                samples[i] = Mathf.Sin(phase) * (1f - t) * 0.6f;
            }

            return Clip(name, samples);

        }   // Slide()


        private static AudioClip Tone(string name, float seconds, float frequency, float decay, float noise)
        {
            var samples = new float[(int)(Rate * seconds)];
            var random = new System.Random(1);

            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)Rate;
                float wave = Mathf.Sin(2f * Mathf.PI * frequency * t);
                float hiss = (float)random.NextDouble() * 2f - 1f;
                samples[i] = Mathf.Lerp(wave, hiss, noise) * Mathf.Exp(-decay * t);
            }

            return Clip(name, samples);

        }   // Tone()


        private void Update()
        {
            float target = MusicLevel * ((Time.unscaledTime < duckUntil) ? 0.15f : 1f);
            music.volume = Mathf.MoveTowards(music.volume, target, Time.unscaledDeltaTime * 2f);

            // Whenever a track ends, chosen or random, move on to another random one.
            if (tracks != null && tracks.Length > 0 && Application.isFocused && !music.isPlaying)
            {
                PlayRandom();
            }

        }   // Update()


    }   // class PoolAudio

}   // namespace Assets.Scenes.Billiards.Scripts
