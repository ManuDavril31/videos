using System;
using System.Collections;
using UnityEngine;

namespace Video01.Core
{
    /// <summary>
    /// Director 100% automatico (~56 segundos, formato vertical 9:16) al estilo del Short viral
    /// "Money vs Knowledge" usando tus modelos 3D reales (Carnero Rojo vs Gorila Morado).
    /// Incluye camara cinematica vertical, animaciones cartoon (squash & stretch, saltos, caminata)
    /// y audio procedural (musica alegre + efectos pop, boing, diamantes, agua y fanfarria).
    /// </summary>
    public class MoneyVsKnowledgeDirector : MonoBehaviour
    {
        [Header("Personajes (Familia Conocimiento vs Familia Dinero)")]
        public Transform parentKnowledge; // Carnero Rojo (Acantilado Izquierdo)
        public Transform babyKnowledge;   // Bebe Carnero Rojo (Isla Central)
        public Transform parentMoney;     // Gorila Morado (Acantilado Derecho)
        public Transform babyMoney;       // Bebe Gorila Morado (Isla Central)

        [Header("Props de la Historia")]
        public Transform[] bookStack;     // Libros azules "ANI MALS"
        public Transform[] moneyStack;    // Pilas de billetes verdes "$"
        public Transform[] diamondGrid;   // Matriz 3x3 de diamantes rosas brillantes
        public Transform stoneBridge;     // Puente de piedra (Conocimiento)
        public Transform yellowBoat;      // Bote de madera amarillo en el agua
        public Renderer oceanRenderer;    // Plano de oceano para scroll UV

        [Header("Camara y Velocidad")]
        public Camera showCamera;
        [Range(0.5f, 3f)]
        public float playbackSpeed = 1f;
        public bool autoStart = true;

        /// <summary>Evento disparado al finalizar el Short (usado por el grabador MP4 automatico).</summary>
        public event Action OnShortFinished;

        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        private AudioClip _sfxPop;
        private AudioClip _sfxBoing;
        private AudioClip _sfxSparkle;
        private AudioClip _sfxSplash;
        private AudioClip _sfxVictory;

        private Vector3 _boatBasePos;
        private bool _oceanScrollActive = true;

        private void Awake()
        {
            Application.runInBackground = true;
            if (showCamera == null) showCamera = Camera.main;
            if (yellowBoat != null) _boatBasePos = yellowBoat.position;

            SetupProceduralAudio();
        }

        private void Start()
        {
            HideAllDynamicProps();
            if (autoStart)
            {
                StartCoroutine(PlayFullShort());
            }
        }

        private void Update()
        {
            if (_oceanScrollActive && oceanRenderer != null && oceanRenderer.material != null)
            {
                Vector2 off = new Vector2(Time.time * 0.04f, Time.time * 0.025f);
                oceanRenderer.material.mainTextureOffset = off;
                if (oceanRenderer.material.HasProperty("_BaseMap"))
                {
                    oceanRenderer.material.SetTextureOffset("_BaseMap", off);
                }
            }

            if (yellowBoat != null)
            {
                float bob = Mathf.Sin(Time.time * 2.2f) * 0.16f;
                float roll = Mathf.Sin(Time.time * 1.7f) * 4.5f;
                yellowBoat.position = new Vector3(yellowBoat.position.x, _boatBasePos.y + bob, yellowBoat.position.z);
                yellowBoat.rotation = Quaternion.Euler(Mathf.Cos(Time.time * 1.5f) * 2.5f, yellowBoat.eulerAngles.y, roll);
            }
        }

        private void HideAllDynamicProps()
        {
            SetGroupActive(bookStack, false);
            SetGroupActive(moneyStack, false);
            SetGroupActive(diamondGrid, false);
            if (stoneBridge != null) stoneBridge.gameObject.SetActive(false);
        }

        private static void SetGroupActive(Transform[] group, bool active)
        {
            if (group == null) return;
            foreach (Transform t in group)
            {
                if (t != null) t.gameObject.SetActive(active);
            }
        }

        // ==================== COREOGRAFIA COMPLETA (~56 SEGUNDOS) ====================
        private IEnumerator PlayFullShort()
        {
            if (_bgmSource != null) _bgmSource.Play();

            // 1. INTRO & GANCHO (0s - 8s): Plano vertical general de ambos acantilados y los bebes abajo
            StartCoroutine(IdleHopLoop(babyKnowledge, 5, 0.55f, 0.5f));
            StartCoroutine(IdleHopLoop(babyMoney, 5, 0.55f, 0.52f));
            yield return MoveCameraSmooth(
                new Vector3(0f, 9.5f, -21.5f),
                new Vector3(0f, 6.2f, -18.5f),
                new Vector3(0f, 4.5f, 0f),
                new Vector3(0f, 3.8f, 0f),
                4.2f
            );

            // Acercamiento rapido a los padres preocupados mirando hacia abajo
            StartCoroutine(CallOutNod(parentKnowledge, 2.2f));
            StartCoroutine(CallOutNod(parentMoney, 2.2f));
            yield return MoveCameraSmooth(
                new Vector3(0f, 6.2f, -18.5f),
                new Vector3(0f, 10.2f, -15.5f),
                new Vector3(0f, 3.8f, 0f),
                new Vector3(0f, 7.6f, 0f),
                3.2f
            );

            // 2. CONOCIMIENTO: PILA DE LIBROS "ANI MALS" (8s - 19s)
            yield return MoveCameraSmooth(
                showCamera.transform.position,
                new Vector3(-3.8f, 4.2f, -10.5f),
                new Vector3(0f, 7.6f, 0f),
                babyKnowledge.position + Vector3.up * 1.1f,
                1.6f
            );

            if (bookStack != null)
            {
                for (int i = 0; i < bookStack.Length; i++)
                {
                    Transform book = bookStack[i];
                    if (book == null) continue;

                    PlaySfx(_sfxPop, 0.92f + i * 0.05f);
                    StartCoroutine(PopInTransform(book, 0.28f));

                    float topY = book.position.y + book.localScale.y * 0.5f;
                    Vector3 targetPos = new Vector3(book.position.x, topY, book.position.z);
                    PlaySfx(_sfxBoing, 1.0f + i * 0.04f);
                    yield return JumpCharacterTo(babyKnowledge, targetPos, 1.35f, 0.52f);

                    // Camara acompaña suavemente la subida
                    Vector3 desiredCam = new Vector3(-4.2f, topY + 2.8f, -11.5f);
                    yield return MoveCameraSmooth(
                        showCamera.transform.position,
                        desiredCam,
                        babyKnowledge.position + Vector3.up * 0.7f,
                        babyKnowledge.position + Vector3.up * 0.9f,
                        0.35f
                    );
                }
            }

            // 3. DINERO: PILA DE BILLETES VERDES "$" (19s - 30s)
            yield return MoveCameraSmooth(
                showCamera.transform.position,
                new Vector3(3.8f, 4.2f, -10.5f),
                babyKnowledge.position + Vector3.up * 0.8f,
                babyMoney.position + Vector3.up * 1.1f,
                1.6f
            );

            if (moneyStack != null)
            {
                for (int i = 0; i < moneyStack.Length; i++)
                {
                    Transform cash = moneyStack[i];
                    if (cash == null) continue;

                    PlaySfx(_sfxPop, 0.86f + i * 0.05f);
                    StartCoroutine(PopInTransform(cash, 0.26f));

                    float topY = cash.position.y + cash.localScale.y * 0.5f;
                    Vector3 targetPos = new Vector3(cash.position.x, topY, cash.position.z);
                    PlaySfx(_sfxBoing, 0.95f + i * 0.04f);
                    yield return JumpCharacterTo(babyMoney, targetPos, 1.35f, 0.50f);

                    Vector3 desiredCam = new Vector3(4.2f, topY + 2.8f, -11.5f);
                    yield return MoveCameraSmooth(
                        showCamera.transform.position,
                        desiredCam,
                        babyMoney.position + Vector3.up * 0.7f,
                        babyMoney.position + Vector3.up * 0.9f,
                        0.34f
                    );
                }
            }

            // 4. PUENTE DE DIAMANTES ROSAS 3x3 (LADO GORILA, 30s - 38s)
            yield return MoveCameraSmooth(
                showCamera.transform.position,
                new Vector3(5.6f, 11.2f, -12.0f),
                babyMoney.position + Vector3.up * 0.8f,
                new Vector3(4.8f, 8.2f, 0f),
                1.2f
            );

            if (diamondGrid != null)
            {
                for (int i = 0; i < diamondGrid.Length; i++)
                {
                    if (diamondGrid[i] == null) continue;
                    PlaySfx(_sfxSparkle, 0.95f + i * 0.04f);
                    StartCoroutine(PopInTransform(diamondGrid[i], 0.22f));
                    yield return WaitScaled(0.10f);
                }
            }

            // Bebe Gorila salta sobre los diamantes hasta el acantilado derecho
            Vector3 gorillaCliffMeet = new Vector3(6.8f, 8.0f, 0f);
            PlaySfx(_sfxBoing, 1.08f);
            yield return JumpCharacterTo(babyMoney, new Vector3(4.4f, 8.4f, 0f), 1.4f, 0.65f);
            PlaySfx(_sfxBoing, 1.15f);
            yield return JumpCharacterTo(babyMoney, gorillaCliffMeet, 1.4f, 0.65f);
            FaceTowards(babyMoney, parentMoney.position);
            StartCoroutine(IdleHopLoop(parentMoney, 4, 0.75f, 0.4f));
            StartCoroutine(IdleHopLoop(babyMoney, 4, 0.70f, 0.38f));
            yield return WaitScaled(1.6f);

            // 5. PUENTE DE PIEDRA SOLIDO (LADO CARNERO / CONOCIMIENTO, 38s - 46s)
            yield return MoveCameraSmooth(
                showCamera.transform.position,
                new Vector3(-5.2f, 11.4f, -12.5f),
                new Vector3(5.5f, 8.2f, 0f),
                new Vector3(-4.8f, 8.2f, 0f),
                1.5f
            );

            if (stoneBridge != null)
            {
                PlaySfx(_sfxVictory, 1.0f);
                yield return PopInTransform(stoneBridge, 0.45f);
            }

            // Bebe Carnero cruza corriendo el puente de piedra y se reune con Papa Carnero
            Vector3 ramCliffMeet = new Vector3(-6.8f, 8.0f, 0f);
            yield return WalkCharacterTo(babyKnowledge, ramCliffMeet, 1.6f);
            FaceTowards(babyKnowledge, parentKnowledge.position);
            StartCoroutine(IdleHopLoop(parentKnowledge, 4, 0.8f, 0.42f));
            StartCoroutine(IdleHopLoop(babyKnowledge, 4, 0.75f, 0.40f));
            yield return WaitScaled(1.4f);

            // 6. GIRO FINAL: EL DINERO Y DIAMANTES SE HUNDEN AL AGUA, EL CONOCIMIENTO RESISTE (46s - 56s)
            yield return MoveCameraSmooth(
                showCamera.transform.position,
                new Vector3(0.5f, 10.8f, -20.5f),
                new Vector3(-5.0f, 8.2f, 0f),
                new Vector3(0.5f, 4.8f, 0f),
                1.6f
            );

            // Los billetes y diamantes tiemblan y caen al agua con splash
            PlaySfx(_sfxSplash, 0.95f);
            StartCoroutine(SinkGroupIntoOcean(diamondGrid, 1.6f));
            StartCoroutine(SinkGroupIntoOcean(moneyStack, 2.0f));
            yield return WaitScaled(2.2f);

            // Celebracion final con vista al bote amarillo navegando bajo el acantilado izquierdo
            PlaySfx(_sfxVictory, 1.1f);
            StartCoroutine(IdleHopLoop(parentKnowledge, 6, 0.85f, 0.45f));
            StartCoroutine(IdleHopLoop(babyKnowledge, 6, 0.75f, 0.42f));
            StartCoroutine(CallOutNod(parentMoney, 2.5f));

            if (yellowBoat != null)
            {
                StartCoroutine(SailBoatForward(yellowBoat, new Vector3(-5.0f, _boatBasePos.y, -4.5f), 4.0f));
            }

            yield return MoveCameraSmooth(
                showCamera.transform.position,
                new Vector3(-1.5f, 8.8f, -22.5f),
                new Vector3(0.5f, 4.8f, 0f),
                new Vector3(-1.5f, 4.2f, 0f),
                4.2f
            );

            yield return WaitScaled(1.0f);
            Debug.Log("[MoneyVsKnowledge] Short finalizado correctamente.");
            OnShortFinished?.Invoke();
        }

        // ==================== HELPERS DE ANIMACION ====================
        private IEnumerator PopInTransform(Transform target, float duration)
        {
            if (target == null) yield break;
            Vector3 finalScale = target.localScale;
            target.gameObject.SetActive(true);
            float t = 0f;
            float dur = duration / playbackSpeed;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                // Elastic overshoot cartoon
                float s = p < 0.7f
                    ? Mathf.Lerp(0.01f, 1.15f, p / 0.7f)
                    : Mathf.Lerp(1.15f, 1.0f, (p - 0.7f) / 0.3f);
                target.localScale = finalScale * s;
                yield return null;
            }
            target.localScale = finalScale;
        }

        private IEnumerator JumpCharacterTo(Transform character, Vector3 endPos, float arcHeight, float duration)
        {
            if (character == null) yield break;
            Vector3 startPos = character.position;
            Vector3 baseScale = character.localScale;
            FaceTowards(character, endPos);

            float t = 0f;
            float dur = duration / playbackSpeed;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                Vector3 pos = Vector3.Lerp(startPos, endPos, p);
                pos.y += Mathf.Sin(p * Mathf.PI) * arcHeight;
                character.position = pos;

                // Squash & stretch suave
                float stretch = 1f + Mathf.Sin(p * Mathf.PI) * 0.14f;
                float squash = 1f / Mathf.Sqrt(stretch);
                character.localScale = new Vector3(baseScale.x * squash, baseScale.y * stretch, baseScale.z * squash);
                yield return null;
            }

            character.position = endPos;
            character.localScale = baseScale;
        }

        private IEnumerator WalkCharacterTo(Transform character, Vector3 endPos, float duration)
        {
            if (character == null) yield break;
            Vector3 startPos = character.position;
            FaceTowards(character, endPos);

            float t = 0f;
            float dur = duration / playbackSpeed;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                Vector3 pos = Vector3.Lerp(startPos, endPos, p);
                pos.y += Mathf.Abs(Mathf.Sin(p * Mathf.PI * 8f)) * 0.25f;
                character.position = pos;
                yield return null;
            }

            character.position = endPos;
        }

        private IEnumerator IdleHopLoop(Transform character, int hops, float height, float hopDuration)
        {
            if (character == null) yield break;
            Vector3 basePos = character.position;
            Vector3 baseScale = character.localScale;

            for (int i = 0; i < hops; i++)
            {
                float t = 0f;
                float dur = hopDuration / playbackSpeed;
                while (t < dur)
                {
                    t += Time.deltaTime;
                    float p = Mathf.Clamp01(t / dur);
                    float y = Mathf.Sin(p * Mathf.PI) * height;
                    character.position = new Vector3(character.position.x, basePos.y + y, character.position.z);
                    float st = 1f + Mathf.Sin(p * Mathf.PI) * 0.1f;
                    character.localScale = new Vector3(baseScale.x / st, baseScale.y * st, baseScale.z / st);
                    yield return null;
                }
                character.position = new Vector3(character.position.x, basePos.y, character.position.z);
                character.localScale = baseScale;
            }
        }

        private IEnumerator CallOutNod(Transform character, float duration)
        {
            if (character == null) yield break;
            Quaternion baseRot = character.rotation;
            float t = 0f;
            float dur = duration / playbackSpeed;
            while (t < dur)
            {
                t += Time.deltaTime;
                float nod = Mathf.Sin(t * 10f) * 10f;
                character.rotation = baseRot * Quaternion.Euler(nod, 0f, 0f);
                yield return null;
            }
            character.rotation = baseRot;
        }

        private IEnumerator SinkGroupIntoOcean(Transform[] group, float duration)
        {
            if (group == null) yield break;
            Vector3[] starts = new Vector3[group.Length];
            for (int i = 0; i < group.Length; i++)
            {
                if (group[i] != null) starts[i] = group[i].position;
            }

            float t = 0f;
            float dur = duration / playbackSpeed;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / dur);
                for (int i = 0; i < group.Length; i++)
                {
                    if (group[i] == null || !group[i].gameObject.activeSelf) continue;
                    float wobble = Mathf.Sin(t * 18f + i) * 0.12f * (1f - p);
                    group[i].position = starts[i] + new Vector3(wobble, -p * p * 12f, 0f);
                    group[i].Rotate(Vector3.forward * (45f * Time.deltaTime * (i % 2 == 0 ? 1 : -1)));
                }
                yield return null;
            }

            SetGroupActive(group, false);
        }

        private IEnumerator SailBoatForward(Transform boat, Vector3 targetPos, float duration)
        {
            Vector3 start = boat.position;
            float t = 0f;
            float dur = duration / playbackSpeed;
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.SmoothStep(0f, 1f, t / dur);
                Vector3 pos = Vector3.Lerp(start, targetPos, p);
                boat.position = new Vector3(pos.x, boat.position.y, pos.z);
                yield return null;
            }
        }

        private IEnumerator MoveCameraSmooth(Vector3 startPos, Vector3 endPos, Vector3 startLook, Vector3 endLook, float duration)
        {
            if (showCamera == null) yield break;
            float t = 0f;
            float dur = Mathf.Max(0.05f, duration / playbackSpeed);
            while (t < dur)
            {
                t += Time.deltaTime;
                float p = Mathf.SmoothStep(0f, 1f, t / dur);
                showCamera.transform.position = Vector3.Lerp(startPos, endPos, p);
                Vector3 look = Vector3.Lerp(startLook, endLook, p);
                showCamera.transform.LookAt(look);
                yield return null;
            }
            showCamera.transform.position = endPos;
            showCamera.transform.LookAt(endLook);
        }

        private static void FaceTowards(Transform t, Vector3 worldTarget)
        {
            Vector3 dir = worldTarget - t.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                t.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
            }
        }

        private IEnumerator WaitScaled(float seconds)
        {
            yield return new WaitForSeconds(seconds / playbackSpeed);
        }

        // ==================== AUDIO PROCEDURAL CARTOON ====================
        private void SetupProceduralAudio()
        {
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.volume = 0.24f;
            _bgmSource.clip = BuildCheerfulLoopClip();

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.volume = 0.65f;

            _sfxPop = BuildToneSweepClip("SFX_Pop", 320f, 780f, 0.11f);
            _sfxBoing = BuildToneSweepClip("SFX_Boing", 220f, 640f, 0.22f);
            _sfxSparkle = BuildChordClip("SFX_Sparkle", new[] { 1046.5f, 1318.5f, 1568f }, 0.24f);
            _sfxSplash = BuildNoiseSplashClip("SFX_Splash", 0.55f);
            _sfxVictory = BuildChordClip("SFX_Victory", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.60f);
        }

        private void PlaySfx(AudioClip clip, float pitch)
        {
            if (_sfxSource == null || clip == null) return;
            _sfxSource.pitch = pitch;
            _sfxSource.PlayOneShot(clip);
        }

        private static AudioClip BuildCheerfulLoopClip()
        {
            const int sr = 22050;
            float[] notes = { 523.25f, 659.25f, 783.99f, 659.25f, 587.33f, 698.46f, 880.00f, 698.46f };
            float noteDur = 0.28f;
            int totalSamples = Mathf.RoundToInt(sr * noteDur * notes.Length);
            float[] data = new float[totalSamples];

            for (int n = 0; n < notes.Length; n++)
            {
                int start = Mathf.RoundToInt(n * noteDur * sr);
                int len = Mathf.RoundToInt(noteDur * sr);
                float freq = notes[n];
                for (int i = 0; i < len && start + i < totalSamples; i++)
                {
                    float t = i / (float)sr;
                    float env = Mathf.Exp(-t * 9f);
                    float wave = Mathf.Sin(2f * Mathf.PI * freq * t) + 0.35f * Mathf.Sin(4f * Mathf.PI * freq * t);
                    data[start + i] = wave * env * 0.45f;
                }
            }

            AudioClip clip = AudioClip.Create("BGM_CheerfulMarimba", totalSamples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip BuildToneSweepClip(string name, float fStart, float fEnd, float duration)
        {
            const int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            float[] data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float p = i / (float)samples;
                float freq = Mathf.Lerp(fStart, fEnd, p);
                phase += 2f * Mathf.PI * freq / sr;
                float env = Mathf.Sin(p * Mathf.PI);
                data[i] = Mathf.Sin(phase) * env * 0.7f;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip BuildChordClip(string name, float[] freqs, float duration)
        {
            const int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)sr;
                float env = Mathf.Exp(-t * 5.5f);
                float sum = 0f;
                for (int f = 0; f < freqs.Length; f++)
                {
                    sum += Mathf.Sin(2f * Mathf.PI * freqs[f] * t);
                }
                data[i] = (sum / freqs.Length) * env * 0.7f;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip BuildNoiseSplashClip(string name, float duration)
        {
            const int sr = 22050;
            int samples = Mathf.RoundToInt(sr * duration);
            float[] data = new float[samples];
            System.Random rng = new System.Random(42);
            float lowpass = 0f;
            for (int i = 0; i < samples; i++)
            {
                float p = i / (float)samples;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lowpass = Mathf.Lerp(lowpass, white, 0.25f);
                float env = (1f - p) * (1f - p);
                data[i] = lowpass * env * 0.8f;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
