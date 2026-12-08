using System;
using System.Collections;
using UnityEngine;
using Video01.CameraSystem;
using Video01.Characters;

namespace Video01.Core
{
    /// <summary>
    /// Director coreografico del mega-circuito de 5 estaciones (16:9, ~4:30 min, 100% visual sin textos):
    /// - Pista amplia de ~195 m con 18-28 m libres entre cada estacion
    /// - Camaras dinamicas y variadas (aerea, frontal amplia en tobogan, lateral elevada en piscina y trampolin,
    ///   diagonal heroica en bloques) siempre alejadas lo suficiente para ver al animal 100% completo + obstaculo
    /// - Transicion de tobogan filtrada exclusivamente al MeshCollider de la canaleta roja (cero caidas/hundimientos)
    /// </summary>
    public class AnimalSlideCircuitDirector : MonoBehaviour
    {
        [Header("Referencias de Escena")]
        public SmartCinematicCamera cinematicCamera;
        public ColorPopupBannerUI colorBanner;

        [Header("5 Carriles (Izq->Der en pantalla: Rojo, Amarillo, Verde, Cian, Magenta)")]
        public CartoonAnimalAnimator[] animals = new CartoonAnimalAnimator[5];
        public Transform[] boothDoors = new Transform[5];
        public ParticleSystem[] poolSplashes = new ParticleSystem[5];
        public Transform[] blockWallParents = new Transform[5];
        public ParticleSystem[] wallBursts = new ParticleSystem[5];
        public Transform[] trampolinePads = new Transform[5];
        public Transform[] spinningRings = new Transform[5];
        public ParticleSystem[] archConfetti = new ParticleSystem[5];
        public Transform[] colorfulMounds = new Transform[5];
        public ParticleSystem[] moundBursts = new ParticleSystem[5];

        private Vector3[] _moundBaseScales;
        private float[] _moundPopTimers = new float[5];

        [Header("Configuracion")]
        public bool showColorBanners = false;
        public float doorClosedY = 11.45f;
        public float doorOpenY = 19.25f;

        [Header("Geometria Mega-Amplia del Circuito (sincronizada con SceneBuilder)")]
        public float[] lanesX = { 17.0f, 8.5f, 0.0f, -8.5f, -17.0f };
        public float upperDeckY = 7.6f;
        public float lowerDeckY = 0.0f;
        public float boothStartZ = -11.0f;
        public float slideTopZ = 6.0f;
        public float slideBottomZ = 26.0f;
        public float poolEntryZ = 44.0f;
        public float poolExitZ = 62.0f;
        public float blockWallZ = 84.0f;
        public float trampolineZ = 110.0f;
        public float trampolineLandZ = 138.0f;
        public float moundCenterZ = 162.0f;
        public float finishLineZ = 180.0f;

        public event Action OnMovieFinished;

        /// <summary>
        /// Curva matematica de respaldo para el perfil de la resbaladilla.
        /// </summary>
        public static float EvaluateSlideSurfaceY(float u, float topY, float bottomY)
        {
            u = Mathf.Clamp01(u);
            return Mathf.Lerp(topY, bottomY + 0.12f, Mathf.SmoothStep(0f, 1f, u));
        }

        private void Start()
        {
            if (cinematicCamera == null)
            {
                cinematicCamera = FindAnyObjectByType<SmartCinematicCamera>();
            }
            if (colorfulMounds != null && colorfulMounds.Length > 0)
            {
                _moundBaseScales = new Vector3[colorfulMounds.Length];
                for (int i = 0; i < colorfulMounds.Length; i++)
                {
                    if (colorfulMounds[i] != null) _moundBaseScales[i] = colorfulMounds[i].localScale;
                }
            }
            StartCoroutine(RunFullEpisode());
        }

        private void Update()
        {
            float t = Time.time;

            // Rotacion continua y suave de los 5 aros gigantes de colores sobre los trampolines
            if (spinningRings != null)
            {
                for (int i = 0; i < spinningRings.Length; i++)
                {
                    if (spinningRings[i] == null) continue;
                    float dir = (i % 2 == 0) ? 1f : -1f;
                    spinningRings[i].Rotate(0f, 0f, dir * 55f * Time.deltaTime, Space.Self);
                }
            }

            // Movimiento elastico continuo (tipo gelatina alegre) en los 5 monticulos de colores
            if (colorfulMounds != null && _moundBaseScales != null)
            {
                for (int i = 0; i < colorfulMounds.Length; i++)
                {
                    if (colorfulMounds[i] == null) continue;
                    float phase = t * 3.2f + i * 1.15f;
                    float wobble = Mathf.Sin(phase) * 0.08f;

                    // Rebote extra cuando el animal atraviesa su monticulo
                    float popExtra = 0f;
                    if (_moundPopTimers != null && i < _moundPopTimers.Length && _moundPopTimers[i] > 0f)
                    {
                        _moundPopTimers[i] = Mathf.Max(0f, _moundPopTimers[i] - Time.deltaTime);
                        popExtra = Mathf.Sin(_moundPopTimers[i] * 18f) * _moundPopTimers[i] * 0.28f;
                    }

                    float sy = 1f + wobble + popExtra;
                    float sxz = 1f - (wobble + popExtra) * 0.45f;
                    Vector3 b = _moundBaseScales[i];
                    colorfulMounds[i].localScale = new Vector3(b.x * sxz, b.y * sy, b.z * sxz);
                    colorfulMounds[i].localRotation = Quaternion.Euler(Mathf.Sin(phase * 0.7f) * 3.5f, t * 22f * ((i % 2 == 0) ? 1f : -1f), Mathf.Cos(phase * 0.7f) * 3.5f);
                }
            }
        }

        private IEnumerator RunFullEpisode()
        {
            // Estado inicial: los 5 animales ocultos dentro de sus cabinas profundas mirando al frente (+Z)
            for (int i = 0; i < 5; i++)
            {
                if (animals[i] != null)
                {
                    animals[i].transform.position = new Vector3(lanesX[i], upperDeckY, boothStartZ);
                    animals[i].transform.rotation = Quaternion.identity;
                    animals[i].SetMood(AnimalMood.Idle);
                }
                if (boothDoors[i] != null)
                {
                    Vector3 dp = boothDoors[i].position;
                    boothDoors[i].position = new Vector3(dp.x, doorClosedY, dp.z);
                }
            }

            // =========================================================================
            // ACTO 0: PLANO AEREO INICIAL PRESENTANDO TODO EL CIRCUITO (2.8 s)
            // =========================================================================
            if (cinematicCamera != null)
            {
                Vector3 aeroStart = new Vector3(36f, 34f, 130f);
                Vector3 aeroEnd   = new Vector3(-24f, 26f, 52f);
                Vector3 aeroLookA = new Vector3(0f, 4f, 55f);
                Vector3 aeroLookB = new Vector3(0f, 6f, 15f);

                cinematicCamera.SetStaticShot(aeroStart, aeroLookA, snapImmediate: true);
                float tAero = 0f;
                while (tAero < 2.8f)
                {
                    tAero += Time.deltaTime;
                    float u = Mathf.SmoothStep(0f, 1f, tAero / 2.8f);
                    cinematicCamera.SetStaticShot(
                        Vector3.Lerp(aeroStart, aeroEnd, u),
                        Vector3.Lerp(aeroLookA, aeroLookB, u),
                        snapImmediate: false
                    );
                    yield return null;
                }
            }

            // =========================================================================
            // ACTO 1: APERTURA SECUENCIAL DE LAS 5 CABINAS (IZQ -> DER)
            // =========================================================================
            if (cinematicCamera != null)
            {
                cinematicCamera.SetStaticShot(
                    new Vector3(lanesX[0] - 2.0f, upperDeckY + 4.8f, boothStartZ + 23.0f),
                    new Vector3(lanesX[0] - 1.0f, upperDeckY + 3.4f, boothStartZ + 1.5f),
                    snapImmediate: true
                );
            }
            yield return new WaitForSeconds(0.5f);

            for (int i = 0; i < 5; i++)
            {
                if (cinematicCamera != null)
                {
                    float camX = Mathf.Lerp(lanesX[0] - 2.0f, lanesX[4] + 2.0f, i / 4f);
                    cinematicCamera.SetStaticShot(
                        new Vector3(camX, upperDeckY + 4.8f, boothStartZ + 23.5f),
                        new Vector3(lanesX[i], upperDeckY + 3.3f, boothStartZ + 1.5f),
                        snapImmediate: false
                    );
                }

                if (boothDoors[i] != null)
                {
                    yield return StartCoroutine(SlideDoorUp(boothDoors[i], 1.05f));
                }

                if (animals[i] != null)
                {
                    animals[i].SetMood(AnimalMood.Talk);
                }

                yield return new WaitForSeconds(1.75f);

                if (animals[i] != null)
                {
                    animals[i].SetMood(AnimalMood.Idle);
                }
            }

            // Plano general mostrando las 5 cabinas abiertas con los 5 animales completos
            if (cinematicCamera != null)
            {
                cinematicCamera.SetStaticShot(
                    new Vector3(0f, upperDeckY + 8.5f, boothStartZ + 44.0f),
                    new Vector3(0f, upperDeckY + 3.4f, boothStartZ + 1.5f),
                    snapImmediate: true
                );
            }
            yield return new WaitForSeconds(2.4f);

            // =========================================================================
            // ACTO 2: 5 TURNOS DINAMICOS CON MULTIPLES CAMBIOS DE CAMARA
            // =========================================================================
            for (int i = 0; i < 5; i++)
            {
                if (animals[i] == null) continue;
                yield return StartCoroutine(RunAnimalTurn(i));
            }

            // =========================================================================
            // ACTO 3: GRAN CELEBRACION GRUPAL EN EL PODIO FRONTAL
            // =========================================================================
            for (int i = 0; i < 5; i++)
            {
                if (animals[i] != null)
                {
                    animals[i].SetMood(AnimalMood.Dance);
                }
            }

            float panDuration = 7.0f;
            float panElapsed = 0f;
            Vector3 startCam  = new Vector3(lanesX[4] - 3.0f, lowerDeckY + 7.2f, finishLineZ + 27.0f);
            Vector3 endCam    = new Vector3(lanesX[0] + 3.0f, lowerDeckY + 7.2f, finishLineZ + 27.0f);
            Vector3 startLook = new Vector3(lanesX[4] + 1.5f, lowerDeckY + 3.2f, finishLineZ - 1.5f);
            Vector3 endLook   = new Vector3(lanesX[0] - 1.5f, lowerDeckY + 3.2f, finishLineZ - 1.5f);

            if (cinematicCamera != null)
            {
                cinematicCamera.SetStaticShot(startCam, startLook, snapImmediate: true);
            }

            while (panElapsed < panDuration)
            {
                panElapsed += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, panElapsed / panDuration);
                if (cinematicCamera != null)
                {
                    cinematicCamera.SetStaticShot(
                        Vector3.Lerp(startCam, endCam, u),
                        Vector3.Lerp(startLook, endLook, u),
                        snapImmediate: false
                    );
                }
                yield return null;
            }

            // Plano aereo abierto final celebrando con todo el circuito de fondo
            if (cinematicCamera != null)
            {
                cinematicCamera.SetStaticShot(
                    new Vector3(0f, lowerDeckY + 11.5f, finishLineZ + 42.0f),
                    new Vector3(0f, lowerDeckY + 4.0f, finishLineZ - 10.0f),
                    snapImmediate: false
                );
            }
            yield return new WaitForSeconds(3.0f);

            Debug.Log("[AnimalSlideCircuitDirector] Episodio finalizado correctamente.");
            OnMovieFinished?.Invoke();
        }

        private IEnumerator RunAnimalTurn(int idx)
        {
            CartoonAnimalAnimator animal = animals[idx];
            Transform tr = animal.transform;
            float x = lanesX[idx];
            // Alternar el lado de las tomas diagonales entre turnos para eliminar cualquier monotonia
            float sideSign = (idx % 2 == 0) ? 1f : -1f;

            // --- 1. PRESENTACION EN CABINA (Corte seco a plano frontal amplio: se ve el animal completo) ---
            if (cinematicCamera != null)
            {
                cinematicCamera.FollowHero(tr, new Vector3(0f, 4.6f, 19.5f), 3.0f, snapImmediate: true);
            }

            animal.SetMood(AnimalMood.Talk);
            yield return new WaitForSeconds(2.2f);

            // --- 2. CAMINATA AL TOBOGAN (Transicion suave a angulo 3/4 elevado siguiendo al animal completo) ---
            animal.SetMood(AnimalMood.Walk);
            if (cinematicCamera != null)
            {
                cinematicCamera.FollowHero(tr, new Vector3(sideSign * 8.0f, 6.5f, 18.5f), 3.0f, snapImmediate: false);
            }

            yield return StartCoroutine(MoveLinear(
                tr,
                new Vector3(x, upperDeckY, boothStartZ),
                new Vector3(x, upperDeckY, slideTopZ),
                duration: 4.0f
            ));

            // --- 3. BAJADA POR EL TOBOGAN ROJO (Corte seco a TOMA 100% DE FRENTE amplia moviendose con el animal) ---
            if (cinematicCamera != null)
            {
                cinematicCamera.FollowHero(tr, new Vector3(0f, 5.2f, 21.5f), 2.8f, snapImmediate: true);
            }

            animal.SetMood(AnimalMood.Slide);
            yield return StartCoroutine(SlideDownCurve(tr, x, duration: 4.8f));

            // --- 4. CARRERA LIBRE DE 18 m HACIA LA PISCINA (Corte seco a plano lateral-diagonal elevado) ---
            animal.SetMood(AnimalMood.Run);
            if (cinematicCamera != null)
            {
                cinematicCamera.FollowHero(tr, new Vector3(sideSign * 14.5f, 7.8f, 15.0f), 2.6f, snapImmediate: true);
            }

            yield return StartCoroutine(MoveLinear(
                tr,
                new Vector3(x, lowerDeckY, slideBottomZ + 0.5f),
                new Vector3(x, lowerDeckY, poolEntryZ - 1.5f),
                duration: 3.0f
            ));

            // --- 5. SALTO, CHAPUZON Y NADO EN LA PISCINA AZUL DE 18 m (Seguimiento lateral elevado amplio) ---
            if (cinematicCamera != null)
            {
                cinematicCamera.FollowHero(tr, new Vector3(sideSign * 17.5f, 9.2f, 13.0f), 2.4f, snapImmediate: false);
            }

            animal.SetMood(AnimalMood.Jump);
            yield return StartCoroutine(MoveParabolic(
                tr,
                new Vector3(x, lowerDeckY, poolEntryZ - 1.5f),
                new Vector3(x, lowerDeckY - 1.4f, poolEntryZ + 3.0f),
                arcHeight: 2.8f,
                duration: 1.1f
            ));
            TriggerFX(poolSplashes, idx);

            animal.SetMood(AnimalMood.Walk);
            yield return StartCoroutine(SwimThroughPool(tr, x, poolEntryZ + 3.0f, poolExitZ - 3.0f, duration: 3.8f));

            TriggerFX(poolSplashes, idx);
            animal.SetMood(AnimalMood.Jump);
            yield return StartCoroutine(MoveParabolic(
                tr,
                new Vector3(x, lowerDeckY - 1.4f, poolExitZ - 3.0f),
                new Vector3(x, lowerDeckY, poolExitZ + 1.8f),
                arcHeight: 2.5f,
                duration: 1.1f
            ));

            // --- 6. ESTACION 3: DERRIBO DEL MURO DE BLOQUES (Corte seco a plano frontal-diagonal opuesto heroico) ---
            if (cinematicCamera != null)
            {
                cinematicCamera.FollowHero(tr, new Vector3(-sideSign * 9.5f, 6.0f, 20.5f), 2.8f, snapImmediate: true);
            }

            animal.SetMood(AnimalMood.Run);
            yield return StartCoroutine(MoveLinear(
                tr,
                new Vector3(x, lowerDeckY, poolExitZ + 1.8f),
                new Vector3(x, lowerDeckY, blockWallZ - 1.0f),
                duration: 3.2f
            ));

            SmashBlockWall(idx, new Vector3(x, lowerDeckY + 2.2f, blockWallZ - 1.4f));
            TriggerFX(wallBursts, idx);

            yield return StartCoroutine(MoveLinear(
                tr,
                new Vector3(x, lowerDeckY, blockWallZ - 1.0f),
                new Vector3(x, lowerDeckY, blockWallZ + 7.0f),
                duration: 1.6f
            ));

            // --- 7. ESTACION 4: TRAMPOLIN GIGANTE + ARCO DE CONFETI (Corte seco a plano aereo-lateral amplio sin pilares tapando) ---
            if (cinematicCamera != null)
            {
                cinematicCamera.FollowHero(tr, new Vector3(sideSign * 18.5f, 9.2f, 13.0f), 3.4f, snapImmediate: true);
            }

            animal.SetMood(AnimalMood.Run);
            yield return StartCoroutine(MoveLinear(
                tr,
                new Vector3(x, lowerDeckY, blockWallZ + 7.0f),
                new Vector3(x, lowerDeckY + 1.4f, trampolineZ),
                duration: 3.2f
            ));

            // 1. Compresion elastica visible del trampolin + animal agachandose antes del impulso (0.32 s)
            yield return StartCoroutine(CompressTrampolineWithAnimal(idx, tr, new Vector3(x, lowerDeckY + 1.4f, trampolineZ), 0.32f));

            // 2. Rebote explosivo del trampolin (animacion .glb + oscilacion elastica) lanzando al animal por el aro!
            StartCoroutine(SpringReleaseTrampoline(idx));
            TriggerFX(archConfetti, idx);
            animal.SetMood(AnimalMood.Jump);

            yield return StartCoroutine(MoveParabolic(
                tr,
                new Vector3(x, lowerDeckY + 1.4f, trampolineZ),
                new Vector3(x, lowerDeckY, trampolineLandZ),
                arcHeight: 8.8f,
                duration: 2.6f
            ));

            // --- 8. RECORRIDO DE 24 m HASTA EL MONTICULO AMARILLO (Corte seco a plano frontal-diagonal opuesto) ---
            animal.SetMood(AnimalMood.Run);
            if (cinematicCamera != null)
            {
                cinematicCamera.FollowHero(tr, new Vector3(-sideSign * 7.5f, 6.2f, 20.5f), 2.8f, snapImmediate: true);
            }

            yield return StartCoroutine(MoveLinear(
                tr,
                new Vector3(x, lowerDeckY, trampolineLandZ),
                new Vector3(x, lowerDeckY, moundCenterZ),
                duration: 3.4f
            ));
            if (_moundPopTimers != null && idx >= 0 && idx < _moundPopTimers.Length) _moundPopTimers[idx] = 1.2f;
            TriggerFX(moundBursts, idx);

            // --- 9. SALIDA DEL MONTICULO Y CELEBRACION FRONTAL AMPLIA EN EL PODIO ---
            if (cinematicCamera != null)
            {
                cinematicCamera.FollowHero(tr, new Vector3(0f, 5.8f, 22.5f), 3.0f, snapImmediate: true);
            }

            animal.SetMood(AnimalMood.Walk);
            yield return StartCoroutine(MoveLinear(
                tr,
                new Vector3(x, lowerDeckY, moundCenterZ),
                new Vector3(x, lowerDeckY, finishLineZ),
                duration: 3.0f
            ));

            animal.SetMood(AnimalMood.Dance);
            yield return new WaitForSeconds(3.6f);
            animal.SetMood(AnimalMood.Idle);
        }

        private void SmashBlockWall(int idx, Vector3 impactCenter)
        {
            if (blockWallParents == null || idx < 0 || idx >= blockWallParents.Length || blockWallParents[idx] == null) return;

            Rigidbody[] bodies = blockWallParents[idx].GetComponentsInChildren<Rigidbody>(true);
            foreach (Rigidbody rb in bodies)
            {
                rb.isKinematic = false;
                rb.AddExplosionForce(18.0f, impactCenter, 10.0f, 2.2f, ForceMode.Impulse);
                rb.AddForce(Vector3.forward * 10.0f, ForceMode.Impulse);
            }
        }

        private IEnumerator CompressTrampolineWithAnimal(int idx, Transform animalTr, Vector3 topPos, float duration)
        {
            Transform pad = (trampolinePads != null && idx >= 0 && idx < trampolinePads.Length) ? trampolinePads[idx] : null;
            Vector3 baseScale = pad != null ? pad.localScale : Vector3.one;

            // Disparar tambien la animacion embebida de trampoline.glb si existe
            if (pad != null)
            {
                Animation trampAnim = pad.GetComponentInChildren<Animation>(true);
                if (trampAnim != null && trampAnim.clip != null)
                {
                    trampAnim.Stop();
                    trampAnim[trampAnim.clip.name].wrapMode = WrapMode.Once;
                    trampAnim.Play(trampAnim.clip.name);
                }
            }

            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
                if (pad != null)
                {
                    float sy = Mathf.Lerp(1.0f, 0.48f, u);
                    float sxz = Mathf.Lerp(1.0f, 1.16f, u);
                    pad.localScale = new Vector3(baseScale.x * sxz, baseScale.y * sy, baseScale.z * sxz);
                }
                if (animalTr != null)
                {
                    animalTr.position = new Vector3(topPos.x, topPos.y - u * 0.85f, topPos.z);
                }
                yield return null;
            }
        }

        private IEnumerator SpringReleaseTrampoline(int idx)
        {
            if (trampolinePads == null || idx < 0 || idx >= trampolinePads.Length || trampolinePads[idx] == null) yield break;
            Transform pad = trampolinePads[idx];
            // Recuperar escala base original aproximada (deshaciendo la compresion 0.48 en Y / 1.16 en XZ)
            Vector3 compressed = pad.localScale;
            Vector3 baseScale = new Vector3(compressed.x / 1.16f, compressed.y / 0.48f, compressed.z / 1.16f);

            float duration = 0.85f;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / duration);
                // Rebote elastico amortiguado: sube con fuerza (1.38x) y vibra suavemente hasta estabilizarse
                float wave = Mathf.Cos(u * Mathf.PI * 3.5f) * Mathf.Exp(-u * 3.2f) * -0.45f;
                float sy = 1.0f - wave;
                float sxz = 1.0f + wave * 0.32f;
                pad.localScale = new Vector3(baseScale.x * sxz, baseScale.y * sy, baseScale.z * sxz);
                yield return null;
            }
            pad.localScale = baseScale;
        }

        private IEnumerator SlideDoorUp(Transform door, float duration)
        {
            Vector3 start = door.position;
            Vector3 end = new Vector3(start.x, doorOpenY, start.z);
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
                door.position = Vector3.Lerp(start, end, u);
                yield return null;
            }
            door.position = end;
        }

        private IEnumerator MoveLinear(Transform tr, Vector3 from, Vector3 to, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / duration);
                tr.position = Vector3.Lerp(from, to, u);
                tr.rotation = Quaternion.identity;
                yield return null;
            }
            tr.position = to;
        }

        private IEnumerator MoveParabolic(Transform tr, Vector3 from, Vector3 to, float arcHeight, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / duration);
                Vector3 p = Vector3.Lerp(from, to, u);
                p.y += Mathf.Sin(u * Mathf.PI) * arcHeight;
                tr.position = p;
                float pitch = Mathf.Cos(u * Mathf.PI) * -14f;
                tr.rotation = Quaternion.Euler(pitch, 0f, 0f);
                yield return null;
            }
            tr.position = to;
            tr.rotation = Quaternion.identity;
        }

        private IEnumerator SlideDownCurve(Transform tr, float x, float duration)
        {
            float t = 0f;
            float smoothedY = upperDeckY;

            while (t < duration)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / duration);
                float s = Mathf.SmoothStep(0f, 1f, u);
                float z = Mathf.Lerp(slideTopZ, slideBottomZ + 0.5f, s);

                // RaycastAll filtrado EXCLUSIVAMENTE al MeshCollider de la canaleta roja ("Toboganes_5_Carriles")
                // Nunca golpea el suelo ni al animal, y toma la superficie superior exacta del tobogan.
                float surfaceY = EvaluateSlideSurfaceY(s, upperDeckY, lowerDeckY) + 0.25f;
                RaycastHit[] hits = Physics.RaycastAll(new Vector3(x, upperDeckY + 6.0f, z), Vector3.down, 30.0f);
                float bestY = -999f;
                for (int h = 0; h < hits.Length; h++)
                {
                    if (hits[h].collider != null && hits[h].collider.transform.root.name == "Toboganes_5_Carriles")
                    {
                        if (hits[h].point.y > bestY) bestY = hits[h].point.y;
                    }
                }
                if (bestY > lowerDeckY - 0.1f)
                {
                    surfaceY = Mathf.Max(lowerDeckY, bestY + 0.14f);
                }

                // Entrada suave al inicio (u < 0.12) y salida suave al suelo al final (u > 0.88)
                float targetY = surfaceY;
                if (u < 0.12f)
                {
                    targetY = Mathf.Lerp(upperDeckY, surfaceY, u / 0.12f);
                }
                else if (u > 0.88f)
                {
                    targetY = Mathf.Lerp(surfaceY, lowerDeckY, (u - 0.88f) / 0.12f);
                }

                smoothedY = Mathf.Lerp(smoothedY, targetY, Mathf.Clamp01(Time.deltaTime * 16f));
                tr.position = new Vector3(x, smoothedY, z);

                // Inclinacion suave acompañando la rampa sin enterrar patas
                float tiltBack = Mathf.Sin(u * Mathf.PI) * -10f;
                tr.rotation = Quaternion.Euler(tiltBack, 0f, 0f);
                yield return null;
            }

            tr.position = new Vector3(x, lowerDeckY, slideBottomZ + 0.5f);
            tr.rotation = Quaternion.identity;
        }

        private IEnumerator SwimThroughPool(Transform tr, float x, float startZ, float endZ, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / duration);
                float z = Mathf.Lerp(startZ, endZ, u);
                float bobY = lowerDeckY - 1.4f + Mathf.Sin(u * Mathf.PI * 4.5f) * 0.30f;
                tr.position = new Vector3(x, bobY, z);
                tr.rotation = Quaternion.Euler(Mathf.Sin(u * Mathf.PI * 4.5f) * 7f, 0f, 0f);
                yield return null;
            }
            tr.position = new Vector3(x, lowerDeckY - 1.4f, endZ);
            tr.rotation = Quaternion.identity;
        }

        private static void TriggerFX(ParticleSystem[] list, int idx)
        {
            if (list != null && idx >= 0 && idx < list.Length && list[idx] != null)
            {
                list[idx].Play();
            }
        }
    }
}
