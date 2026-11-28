using UnityEngine;

namespace Silkspan.Game
{
    /// <summary>
    /// Tiny synthesized cues so a cut and a finished shift have some feedback
    /// before real audio is recorded.
    /// </summary>
    public static class ShiftAudio
    {
        static AudioClip _snip;
        static AudioClip _break;
        static AudioClip _chime;
        static AudioClip _fail;

        public static void Snip()
        {
            Play(SnipClip(), 0.08f, Random.Range(0.94f, 1.08f));
        }

        public static void Break()
        {
            Play(BreakClip(), 0.2f, Random.Range(0.9f, 1.05f));
        }

        public static void Success()
        {
            Play(ChimeClip(), 0.28f, 1f);
        }

        public static void Fail()
        {
            Play(FailClip(), 0.22f, 1f);
        }

        public static void Hook()
        {
            Play(SnipClip(), 0.12f, 0.7f);
        }

        static void Play(AudioClip clip, float volume, float pitch)
        {
            if (clip == null)
            {
                return;
            }

            var host = new GameObject("ShiftCue");
            var source = host.AddComponent<AudioSource>();
            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.spatialBlend = 0f;
            source.Play();
            Object.Destroy(host, (clip.length / Mathf.Max(0.1f, pitch)) + 0.05f);
        }

        static AudioClip SnipClip()
        {
            return _snip != null ? _snip : (_snip = Tone("snip", 880f, 0.05f, 0.8f));
        }

        static AudioClip BreakClip()
        {
            return _break != null ? _break : (_break = Noise("break", 0.12f));
        }

        static AudioClip ChimeClip()
        {
            return _chime != null ? _chime : (_chime = Chord("chime", new[] { 523f, 659f, 784f }, 0.35f));
        }

        static AudioClip FailClip()
        {
            return _fail != null ? _fail : (_fail = Chord("fail", new[] { 220f, 185f }, 0.4f));
        }

        static AudioClip Tone(string name, float frequency, float seconds, float volume)
        {
            const int sampleRate = 44100;
            int count = Mathf.CeilToInt(sampleRate * seconds);
            var data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Exp(-8f * t / seconds);
                data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * volume;
            }

            return Clip(name, data, sampleRate);
        }

        static AudioClip Chord(string name, float[] frequencies, float seconds)
        {
            const int sampleRate = 44100;
            int count = Mathf.CeilToInt(sampleRate * seconds);
            var data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Exp(-3.2f * t / seconds);
                float sample = 0f;
                for (int n = 0; n < frequencies.Length; n++)
                {
                    sample += Mathf.Sin(2f * Mathf.PI * frequencies[n] * t);
                }

                data[i] = (sample / frequencies.Length) * envelope * 0.7f;
            }

            return Clip(name, data, sampleRate);
        }

        static AudioClip Noise(string name, float seconds)
        {
            const int sampleRate = 44100;
            int count = Mathf.CeilToInt(sampleRate * seconds);
            var data = new float[count];
            var rng = new System.Random(7);
            float previous = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)sampleRate;
                float white = ((float)rng.NextDouble() * 2f) - 1f;
                previous = Mathf.Lerp(previous, white, 0.35f);
                float envelope = Mathf.Exp(-10f * t / seconds);
                data[i] = previous * envelope * 0.9f;
            }

            return Clip(name, data, sampleRate);
        }

        static AudioClip Clip(string name, float[] data, int sampleRate)
        {
            var clip = AudioClip.Create(name, data.Length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
