using UnityEngine;

namespace Video01.Core
{
    /// <summary>
    /// Banco completo de audio procedural (14 efectos distintos + musica de aventura):
    /// Pisadas suaves, botones musicales, madera, cristal, monedas, gemas, hongos elasticos,
    /// agua, puertas mecanicas, viento/whoosh, vocecitas animales, fuegos artificiales y fanfarria.
    /// </summary>
    public class CartoonAudioBank : MonoBehaviour
    {
        [Tooltip("Desactivado por defecto para evitar pitidos sinteticos. Activalo solo si quieres audio procedural.")]
        public bool enableProceduralAudio = false;

        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        private AudioSource _stepSource;

        private AudioClip _bgm;
        private AudioClip _step;
        private AudioClip _buttonClick;
        private AudioClip _woodThud;
        private AudioClip _crystal;
        private AudioClip _coin;
        private AudioClip _gemCollect;
        private AudioClip _springBoing;
        private AudioClip _splash;
        private AudioClip _doorRumble;
        private AudioClip _whoosh;
        private AudioClip _animalCall;
        private AudioClip _firework;
        private AudioClip _victory;

        private static readonly float[] MusicalScale = { 523.25f, 587.33f, 659.25f, 783.99f, 880.00f, 1046.50f };

        private void Awake()
        {
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.volume = 0.20f;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.volume = 0.72f;

            _stepSource = gameObject.AddComponent<AudioSource>();
            _stepSource.volume = 0.28f;

            BuildAllClips();
            _bgmSource.clip = _bgm;
        }

        public void StartMusic()
        {
            if (!enableProceduralAudio) return;
            if (_bgmSource != null && !_bgmSource.isPlaying) _bgmSource.Play();
        }

        public void PlayFootstep()
        {
            if (!enableProceduralAudio) return;
            if (_stepSource == null || _step == null) return;
            _stepSource.pitch = Random.Range(0.85f, 1.18f);
            _stepSource.PlayOneShot(_step, 0.55f);
        }

        public void PlayButtonNote(int noteIdx)
        {
            float pitch = MusicalScale[Mathf.Abs(noteIdx) % MusicalScale.Length] / 523.25f;
            Play(_buttonClick, pitch, 0.9f);
        }

        public void PlayWoodThud(float pitch = 1f) => Play(_woodThud, pitch, 0.85f);
        public void PlayCrystal(float pitch = 1f)  => Play(_crystal, pitch, 0.85f);
        public void PlayCoin(float pitch = 1f)     => Play(_coin, pitch, 0.9f);
        public void PlayGemCollect()               => Play(_gemCollect, 1.0f, 1.0f);
        public void PlayBoing(float pitch = 1f)    => Play(_springBoing, pitch, 0.9f);
        public void PlaySplash(float pitch = 1f)   => Play(_splash, pitch, 0.85f);
        public void PlayDoorOpen()                 => Play(_doorRumble, 1.0f, 0.9f);
        public void PlayWhoosh(float pitch = 1f)   => Play(_whoosh, pitch, 0.75f);
        public void PlayAnimalCall(float pitch = 1f) => Play(_animalCall, pitch, 0.8f);
        public void PlayFirework(float pitch = 1f) => Play(_firework, pitch, 0.85f);
        public void PlayVictory()                  => Play(_victory, 1.0f, 1.0f);

        private void Play(AudioClip clip, float pitch, float vol)
        {
            if (!enableProceduralAudio) return;
            if (_sfxSource == null || clip == null) return;
            _sfxSource.pitch = pitch;
            _sfxSource.PlayOneShot(clip, vol);
        }

        private void BuildAllClips()
        {
            _bgm = MakeAdventureMusic();
            _step = MakeThud("SFX_Step", 130f, 75f, 0.06f);
            _woodThud = MakeThud("SFX_Wood", 190f, 95f, 0.14f);
            _buttonClick = MakeBell("SFX_Button", 523.25f, 0.25f);
            _crystal = MakeChord("SFX_Crystal", new[] { 1046.5f, 1568f, 2093f }, 0.38f);
            _coin = MakeTwoTone("SFX_Coin", 987.77f, 1318.51f, 0.22f);
            _gemCollect = MakeArpeggio("SFX_Gem", new[] { 523.25f, 659.25f, 783.99f, 1046.5f, 1318.5f }, 0.09f);
            _springBoing = MakeSweep("SFX_Boing", 180f, 680f, 0.30f);
            _splash = MakeBubblyWater("SFX_Splash", 0.45f);
            _doorRumble = MakeSweep("SFX_Door", 130f, 195f, 0.70f);
            _whoosh = MakeSweep("SFX_Whoosh", 260f, 440f, 0.24f);
            _animalCall = MakeTwoTone("SFX_Call", 420f, 620f, 0.20f);
            _firework = MakeArpeggio("SFX_Sparkle", new[] { 1046.5f, 1318.5f, 1568.0f, 2093.0f }, 0.06f);
            _victory = MakeArpeggio("SFX_Victory", new[] { 523.25f, 659.25f, 783.99f, 1046.5f, 783.99f, 1046.5f }, 0.12f);
        }

        private static AudioClip MakeAdventureMusic()
        {
            const int sr = 22050;
            float[] mel =
            {
                523.25f, 659.25f, 783.99f, 659.25f, 587.33f, 698.46f, 880.00f, 698.46f,
                523.25f, 783.99f, 880.00f, 783.99f, 659.25f, 587.33f, 523.25f, 392.00f
            };
            float nd = 0.36f;
            int total = Mathf.RoundToInt(sr * nd * mel.Length);
            float[] d = new float[total];
            for (int n = 0; n < mel.Length; n++)
            {
                int s = Mathf.RoundToInt(n * nd * sr);
                int len = Mathf.RoundToInt(nd * sr);
                for (int i = 0; i < len && s + i < total; i++)
                {
                    float t = i / (float)sr;
                    float env = Mathf.Exp(-t * 5.8f);
                    d[s + i] = (Mathf.Sin(2f * Mathf.PI * mel[n] * t) + 0.22f * Mathf.Sin(4f * Mathf.PI * mel[n] * t)) * env * 0.36f;
                }
            }
            AudioClip c = AudioClip.Create("BGM_RainbowGems", total, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }

        private static AudioClip MakeThud(string name, float f0, float f1, float dur)
        {
            const int sr = 22050;
            int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            float ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = i / (float)n;
                ph += 2f * Mathf.PI * Mathf.Lerp(f0, f1, p) / sr;
                d[i] = Mathf.Sin(ph) * Mathf.Exp(-p * 6f) * 0.85f;
            }
            AudioClip c = AudioClip.Create(name, n, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }

        private static AudioClip MakeBell(string name, float freq, float dur)
        {
            const int sr = 22050;
            int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)sr;
                float env = Mathf.Exp(-t * 10f);
                d[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) + 0.4f * Mathf.Sin(4f * Mathf.PI * freq * t)) * env * 0.7f;
            }
            AudioClip c = AudioClip.Create(name, n, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }

        private static AudioClip MakeTwoTone(string name, float f1, float f2, float dur)
        {
            const int sr = 22050;
            int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            int half = n / 2;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)sr;
                float f = i < half ? f1 : f2;
                float env = Mathf.Exp(-((i < half ? i : i - half) / (float)sr) * 11f);
                d[i] = Mathf.Sin(2f * Mathf.PI * f * t) * env * 0.75f;
            }
            AudioClip c = AudioClip.Create(name, n, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }

        private static AudioClip MakeArpeggio(string name, float[] freqs, float noteDur)
        {
            const int sr = 22050;
            int total = Mathf.RoundToInt(sr * noteDur * freqs.Length);
            float[] d = new float[total];
            for (int f = 0; f < freqs.Length; f++)
            {
                int s = Mathf.RoundToInt(f * noteDur * sr);
                int len = Mathf.RoundToInt(noteDur * sr);
                for (int i = 0; i < len && s + i < total; i++)
                {
                    float t = i / (float)sr;
                    float env = Mathf.Exp(-t * 9f);
                    d[s + i] = (Mathf.Sin(2f * Mathf.PI * freqs[f] * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * freqs[f] * t)) * env * 0.65f;
                }
            }
            AudioClip c = AudioClip.Create(name, total, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }

        private static AudioClip MakeSweep(string name, float f0, float f1, float dur)
        {
            const int sr = 22050;
            int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            float ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = i / (float)n;
                ph += 2f * Mathf.PI * Mathf.Lerp(f0, f1, p) / sr;
                d[i] = Mathf.Sin(ph) * Mathf.Sin(p * Mathf.PI) * 0.75f;
            }
            AudioClip c = AudioClip.Create(name, n, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }

        private static AudioClip MakeChord(string name, float[] freqs, float dur)
        {
            const int sr = 22050;
            int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)sr;
                float env = Mathf.Exp(-t * 5.5f);
                float sum = 0f;
                for (int f = 0; f < freqs.Length; f++) sum += Mathf.Sin(2f * Mathf.PI * freqs[f] * t);
                d[i] = (sum / freqs.Length) * env * 0.7f;
            }
            AudioClip c = AudioClip.Create(name, n, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }

        private static AudioClip MakeBubblyWater(string name, float dur)
        {
            const int sr = 22050;
            int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            float ph = 0f;
            for (int i = 0; i < n; i++)
            {
                float p = i / (float)n;
                float bubbleFreq = 260f + Mathf.Sin(p * 38f) * 140f + p * 220f;
                ph += 2f * Mathf.PI * bubbleFreq / sr;
                float env = Mathf.Sin(p * Mathf.PI) * (1f - p * 0.4f);
                d[i] = Mathf.Sin(ph) * env * 0.45f;
            }
            AudioClip c = AudioClip.Create(name, n, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }
    }
}
