using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Video01.CameraSystem;
using Video01.Characters;

namespace Video01.Core
{
    /// <summary>
    /// Pelicula 16:9 (~6 minutos) inspirada en "Mr Zoo TV" (iJWr3PUz94E):
    /// 1. Presentacion panoramica de las 5 zonas (Escaleras, Patos Gigantes, Puente 5 carriles, Toboganes/Piscinas y Jaulas).
    /// 2. Apertura de Cajas de Regalo + Transporte por los 5 Patos Gigantes hasta el Muro de Ladrillos.
    /// 3. Bucle ritmico de los 5 animales (Azul, Verde, Rojo, Magenta, Amarillo):
    ///    Triciclo -> Explosión de Cubo de Pelotas -> Tobogan + Piscina de Cambio de Color ->
    ///    Pisar Boton de Suelo -> Abrir Puerta de Barrotes de la Jaula -> Rescate y Celebracion.
    /// 4. Gran Fiesta Final con los 10 animales (5 transformados + 5 rescatados) frente a las 5 jaulas.
    /// Usa SmartCinematicCamera (camara amplia sin obstrucciones), CartoonAnimalAnimator y CartoonAudioBank.
    /// </summary>
    public class ColorRescueZooDirector : MonoBehaviour
    {
        [Header("5 Heroes Rescatistas (Color inicial neutro -> se pintan en la piscina)")]
        public CartoonAnimalAnimator[] heroAnimals = new CartoonAnimalAnimator[5];

        [Header("5 Animales Atrapados en las Jaulas (Color natural)")]
        public CartoonAnimalAnimator[] trappedAnimals = new CartoonAnimalAnimator[5];

        [Header("Zona 1 y 2 - Canon + Guardia, Cajas de Regalo y 5 Patos Gigantes")]
        public Transform cannonGuardStation;
        public Transform[] giftLids;
        public Transform[] giantDucks;
        public Transform[] duckBeakSlots;

        [Header("Zona 3 - Triciclos y Cubos de Pelotas")]
        public Transform[] tricycles;
        public Transform[] tricycleSlots;
        public Transform[] soccerBallStacks;

        [Header("Zona 4 y 5 - Piscinas, Botones de Suelo y Puertas de Jaulas")]
        public Transform[] floorButtons;
        public Transform[] cageDoorHinges;

        [Header("Sistemas")]
        public SmartCinematicCamera smartCamera;
        public CartoonAudioBank audioBank;
        public ColorPopupBannerUI popupBanner;

        [Header("Velocidad")]
        [Range(0.5f, 3f)]
        public float playbackSpeed = 0.72f;
        public bool autoStart = true;

        public event Action OnMovieFinished;

        private static readonly float[] LanesX = { -11.2f, -5.6f, 0f, 5.6f, 11.2f };
        private static readonly string[] ColorNames = { "AZUL!", "VERDE!", "ROJO!", "ROSA!", "AMARILLO!" };
        private static readonly Color[] TransformColors =
        {
            new Color(0.12f, 0.58f, 1.00f), // 1. Azul
            new Color(0.16f, 0.88f, 0.30f), // 2. Verde
            new Color(0.96f, 0.16f, 0.20f), // 3. Rojo
            new Color(0.98f, 0.22f, 0.78f), // 4. Magenta / Rosa
            new Color(1.00f, 0.86f, 0.10f)  // 5. Amarillo
        };

        private void Awake()
        {
            Application.runInBackground = true;
            if (smartCamera == null && Camera.main != null)
                smartCamera = Camera.main.GetComponent<SmartCinematicCamera>();
            if (audioBank == null)
                audioBank = GetComponent<CartoonAudioBank>() ?? gameObject.AddComponent<CartoonAudioBank>();
            if (popupBanner == null)
                popupBanner = GetComponent<ColorPopupBannerUI>() ?? gameObject.AddComponent<ColorPopupBannerUI>();

            foreach (var h in heroAnimals) BindSteps(h);
            foreach (var t in trappedAnimals) BindSteps(t);
        }

        private void BindSteps(CartoonAnimalAnimator a)
        {
            if (a != null) a.OnFootstep += () => audioBank?.PlayFootstep();
        }

        private void Start()
        {
            if (autoStart) StartCoroutine(PlayFullZooRescue());
        }

        // ==================== PELICULA COMPLETA (~6 MINUTOS) ====================
        private IEnumerator PlayFullZooRescue()
        {
            audioBank?.StartMusic();

            // 1. SHOWCASE PANORAMICO AMPLIO DE LAS 5 ZONAS (0:00 - 0:28)
            yield return StartCoroutine(IntroShowcaseAndGifts());

            // 2. LOS 5 PATOS GIGANTES COLOCAN A LOS ANIMALES EN EL MURO DE LADRILLOS (0:28 - 1:15)
            yield return StartCoroutine(GiantDucksTransportSequence());

            // 3. BUCLE DE RESCATE DE LOS 5 ANIMALES (Azul, Verde, Rojo, Magenta, Amarillo) (1:15 - 5:20)
            for (int i = 0; i < 5; i++)
            {
                yield return StartCoroutine(AnimalRescueTurn(i));
            }

            // 4. GRAN FIESTA FINAL DE LOS 10 ANIMALES FRENTE A LAS 5 JAULAS (5:20 - 5:55)
            yield return StartCoroutine(GrandFinaleAllTenAnimals());

            Debug.Log("[Rescate Colores MrZoo] Pelicula completa finalizada.");
            OnMovieFinished?.Invoke();
        }

        // ==================== INTRO: CORTES CINEMATOGRAFICOS + GUARDIA EN CANON + CAJAS ====================
        private IEnumerator IntroShowcaseAndGifts()
        {
            // Corte 1 (0:00): Vista aerea amplia de los 5 carriles sobre agua turquesa e islas de hongos
            smartCamera.SetStaticShot(new Vector3(0f, 15f, 52f), new Vector3(0f, 1.5f, 95f), true);
            yield return WaitScaled(3.0f);

            // Corte 2: Corte seco a las 5 escaleras de colores y plataforma rosa
            smartCamera.SetStaticShot(new Vector3(-16f, 11f, 26f), new Vector3(0f, 4.5f, 6f), true);
            yield return WaitScaled(2.8f);

            // Corte 3: PRIMER PLANO al Guardia Amarillo sentado sobre el Canon con Ruedas!
            if (cannonGuardStation != null)
            {
                Vector3 gPos = cannonGuardStation.position + new Vector3(0f, 10.0f, 0f);
                smartCamera.SetStaticShot(gPos + new Vector3(6.5f, 2.5f, 11.5f), gPos, true);
                audioBank.PlayAnimalCall(0.85f);
                yield return WaitScaled(2.6f);
                audioBank.PlayBoing(0.8f);
                StartCoroutine(SpawnBurst(cannonGuardStation.position + new Vector3(0f, 8.2f, 3.8f), Color.yellow, 14));
                yield return WaitScaled(1.0f);
            }

            // Corte 4: Primer plano a las 5 Cajas de Regalo abriendose una por una!
            smartCamera.SetStaticShot(new Vector3(0f, 10.5f, 16f), new Vector3(0f, 6.8f, 3.5f), true);
            yield return WaitScaled(0.8f);
            if (giftLids != null)
            {
                for (int i = 0; i < giftLids.Length; i++)
                {
                    if (giftLids[i] == null) continue;
                    audioBank.PlayCoin(0.95f + i * 0.08f);
                    StartCoroutine(FlyOffLid(giftLids[i], 1.1f));
                    StartCoroutine(SpawnBurst(giftLids[i].position, TransformColors[i % 5], 12));
                    yield return WaitScaled(0.45f);
                }
            }

            // Corte 5: Vista aerea de los 5 toboganes, piscinas y jaulas al final
            smartCamera.SetStaticShot(new Vector3(-22f, 15f, 162f), new Vector3(0f, 3.0f, 195f), true);
            yield return WaitScaled(3.2f);
        }

        // ==================== PATOS GIGANTES + MURO DE LADRILLOS ====================
        private IEnumerator GiantDucksTransportSequence()
        {
            // Camara amplia mostrando los 5 Patos Gigantes
            smartCamera.SetStaticShot(new Vector3(-22f, 12.5f, 14f), new Vector3(0f, 4.2f, 34f), true);
            yield return WaitScaled(1.8f);

            for (int i = 0; i < 5; i++)
            {
                CartoonAnimalAnimator hero = heroAnimals[i];
                Transform duck = (giantDucks != null && i < giantDucks.Length) ? giantDucks[i] : null;
                Transform beak = (duckBeakSlots != null && i < duckBeakSlots.Length) ? duckBeakSlots[i] : null;
                if (hero == null || duck == null || beak == null) continue;

                // Encuadre comodo y despejado del Pato levantando al animal
                smartCamera.FollowHero(hero.transform, new Vector3(-16.5f, 10.0f, -15.5f), 2.4f, true);

                // Pato se inclina, recoge al animal en su pico y lo deposita sobre el muro de ladrillos (Z = 42)
                audioBank.PlayAnimalCall(0.95f + i * 0.08f);
                yield return JumpToPoint(hero, beak.position, 2.5f, 0.75f);
                hero.transform.SetParent(beak, true);
                hero.transform.localPosition = Vector3.zero;
                hero.SetMood(AnimalMood.Talk);

                // Pato gira suavemente hacia el muro de ladrillos
                yield return RotateObjY(duck, 180f, 1.1f);
                audioBank.PlayBoing(1.05f + i * 0.06f);
                hero.transform.SetParent(null, true);
                yield return JumpToPoint(hero, new Vector3(LanesX[i], 3.2f, 42.5f), 2.8f, 0.9f);
                hero.SetMood(AnimalMood.Idle);
                yield return WaitScaled(0.35f);
            }
        }

        // ==================== BUCLE DE RESCATE POR ANIMAL (5 TURNOS) ====================
        private IEnumerator AnimalRescueTurn(int idx)
        {
            CartoonAnimalAnimator hero = heroAnimals[idx];
            CartoonAnimalAnimator trapped = trappedAnimals[idx];
            if (hero == null) yield break;

            float laneX = LanesX[idx];
            Color targetColor = TransformColors[idx];
            float camSide = (idx % 2 == 0) ? -18f : 18f;

            // 1. Corte al animal saltando del muro de ladrillos hacia su Triciclo (encuadre amplio)
            smartCamera.FollowHero(hero.transform, new Vector3(camSide * 0.90f, 9.5f, -16.5f), 2.4f, true);
            audioBank.PlayAnimalCall(1.0f + idx * 0.06f);
            hero.SetMood(AnimalMood.Talk);
            yield return WaitScaled(0.8f);

            Transform trike = (tricycles != null && idx < tricycles.Length) ? tricycles[idx] : null;
            Transform trikeSlot = (tricycleSlots != null && idx < tricycleSlots.Length) ? tricycleSlots[idx] : null;

            audioBank.PlayWhoosh(1.05f);
            Vector3 mountPos = trikeSlot != null ? trikeSlot.position : new Vector3(laneX, 1.2f, 50f);
            yield return JumpToPoint(hero, mountPos, 3.0f, 1.0f);
            audioBank.PlayWoodThud(1.0f);

            // 2. Plano lateral amplio del Triciclo arrollando el Cubo de Pelotas FISICAS!
            if (trike != null && trikeSlot != null)
            {
                hero.transform.SetParent(trikeSlot, true);
                hero.transform.localPosition = Vector3.zero;
                hero.SetMood(AnimalMood.Walk);

                smartCamera.FollowHero(trike, new Vector3(camSide * 0.95f, 9.5f, -16.0f), 2.4f, true);
                Vector3 ts = trike.position;
                Vector3 te = new Vector3(laneX, ts.y, 152f);
                float dur = 10.5f / playbackSpeed;
                float t = 0f;
                bool smashed = false;
                while (t < dur)
                {
                    t += Time.deltaTime;
                    float p = Mathf.SmoothStep(0f, 1f, t / dur);
                    trike.position = Vector3.Lerp(ts, te, p);

                    // Choque con el cubo de pelotas fisicas en Z = 98
                    if (!smashed && trike.position.z >= 96.5f)
                    {
                        smashed = true;
                        audioBank.PlayBoing(1.1f);
                        ExplodeBallStack(idx, targetColor);
                    }
                    yield return null;
                }

                // Baja del triciclo al llegar a los toboganes (Z = 158)
                hero.transform.SetParent(null, true);
                audioBank.PlayWhoosh(1.1f);
                yield return JumpToPoint(hero, new Vector3(laneX, 5.2f, 158f), 3.4f, 1.05f);
            }

            // 3. Toma amplia y despejada del Tobogan completo + Piscina de Cambio de Color!
            smartCamera.SetStaticShot(new Vector3(laneX + (idx % 2 == 0 ? -14f : 14f), 11.5f, 193f), new Vector3(laneX, 2.2f, 170f), true);
            hero.SetMood(AnimalMood.Slide);
            audioBank.PlayWhoosh(0.95f);

            Vector3 slideStart = hero.transform.position;
            Vector3 poolCenter = new Vector3(laneX, 0.2f, 175f);
            float sDur = 2.2f / playbackSpeed;
            float st = 0f;
            while (st < sDur)
            {
                st += Time.deltaTime;
                hero.transform.position = Vector3.Lerp(slideStart, poolCenter, Mathf.SmoothStep(0f, 1f, st / sDur));
                yield return null;
            }

            // ¡CHAPUZON Y TRANSFORMACION MAGICA DE COLOR (CONSERVANDO TEXTURA ORIGINAL)!
            audioBank.PlaySplash(1.0f);
            StartCoroutine(SpawnBurst(poolCenter + Vector3.up * 1.5f, targetColor, 18));
            TintCharacter(hero.transform, targetColor);
            audioBank.PlayGemCollect();
            popupBanner?.ShowColorWord(ColorNames[idx % ColorNames.Length], targetColor, 2.6f);
            yield return WaitScaled(0.9f);

            // Sale de la piscina brillando en su nuevo color (Z = 185)
            yield return JumpToPoint(hero, new Vector3(laneX, 1.0f, 185f), 3.2f, 1.15f);
            hero.SetMood(AnimalMood.Dance);
            yield return WaitScaled(1.6f);

            // 4. Encuadre amplio al Boton de Suelo de su color (Z = 194) y lo pisa!
            smartCamera.FollowHero(hero.transform, new Vector3(camSide * 0.85f, 9.5f, -16.5f), 2.4f, true);
            yield return WalkSmooth(hero, new Vector3(laneX, 1.0f, 194f), 2.4f);
            yield return JumpToPoint(hero, new Vector3(laneX, 1.0f, 194f), 1.8f, 0.8f);

            audioBank.PlayButtonNote(idx);
            if (floorButtons != null && idx < floorButtons.Length && floorButtons[idx] != null)
            {
                Vector3 bs = floorButtons[idx].localScale;
                floorButtons[idx].localScale = new Vector3(bs.x, 0.12f, bs.z);
            }

            // 5. TOMA AMPLIA DIAGONAL DE LA JAULA (sin quedar detras del animal!)
            smartCamera.SetStaticShot(new Vector3(laneX + (idx % 2 == 0 ? -12f : 12f), 8.5f, 183f), new Vector3(laneX, 3.0f, 201f), true);
            audioBank.PlayDoorOpen();
            if (cageDoorHinges != null && idx < cageDoorHinges.Length && cageDoorHinges[idx] != null)
            {
                yield return OpenCageDoor(cageDoorHinges[idx], 1.6f);
            }

            if (trapped != null)
            {
                audioBank.PlayVictory();
                yield return JumpToPoint(trapped, new Vector3(laneX + 1.8f, 1.0f, 197.5f), 2.8f, 1.15f);
                StartCoroutine(SpawnBurst(trapped.transform.position + Vector3.up * 2.2f, targetColor, 14));

                // Reencuentro y baile feliz de ambos animales!
                hero.SetMood(AnimalMood.Dance);
                trapped.SetMood(AnimalMood.Dance);
                yield return WaitScaled(2.5f);
                hero.SetMood(AnimalMood.Idle);
                trapped.SetMood(AnimalMood.Idle);
            }
        }

        // ==================== GRAN FIESTA FINAL DE LOS 10 ANIMALES ====================
        private IEnumerator GrandFinaleAllTenAnimals()
        {
            audioBank.PlayVictory();
            for (int i = 0; i < 5; i++)
            {
                if (heroAnimals[i] != null)
                {
                    StartCoroutine(RotateSmooth(heroAnimals[i].transform, new Vector3(0f, 2f, 120f), 0.5f));
                    heroAnimals[i].SetMood(AnimalMood.Dance);
                }
                if (trappedAnimals[i] != null)
                {
                    StartCoroutine(RotateSmooth(trappedAnimals[i].transform, new Vector3(0f, 2f, 120f), 0.5f));
                    trappedAnimals[i].SetMood(AnimalMood.Dance);
                }
            }

            // Camara orbital amplia frente a las 5 jaulas y los 10 animales celebrando
            Vector3 center = new Vector3(0f, 4.0f, 198f);
            float dur = 14.0f / playbackSpeed;
            float t = 0f;
            float nextFw = 0.5f;
            while (t < dur)
            {
                t += Time.deltaTime;
                if (t >= nextFw)
                {
                    nextFw += 1.7f;
                    Vector3 fw = center + new Vector3(UnityEngine.Random.Range(-14f, 14f), UnityEngine.Random.Range(7f, 14f), UnityEngine.Random.Range(-4f, 6f));
                    StartCoroutine(SpawnBurst(fw, TransformColors[UnityEngine.Random.Range(0, 5)], 16));
                    audioBank.PlayFirework(UnityEngine.Random.Range(0.9f, 1.3f));
                }
                float ang = Mathf.Lerp(-0.62f, 0.62f, t / dur);
                Vector3 camPos = center + new Vector3(Mathf.Sin(ang) * 26f, 9.5f, -Mathf.Cos(ang) * 26f);
                smartCamera.SetStaticShot(camPos, center + Vector3.up * 1.5f);
                yield return null;
            }
            yield return WaitScaled(1.5f);
        }

        // ==================== HELPERS ====================
        private void ExplodeBallStack(int idx, Color col)
        {
            if (soccerBallStacks == null || idx >= soccerBallStacks.Length || soccerBallStacks[idx] == null) return;
            Transform stack = soccerBallStacks[idx];
            Rigidbody[] rbs = stack.GetComponentsInChildren<Rigidbody>(true);
            if (rbs.Length > 0)
            {
                // Fisica real: soltamos las 27 pelotas para que salgan volando, reboten en el puente y caigan al agua!
                foreach (Rigidbody rb in rbs)
                {
                    rb.isKinematic = false;
                    Vector3 impulse = new Vector3(
                        UnityEngine.Random.Range(-6.5f, 6.5f),
                        UnityEngine.Random.Range(4.5f, 10.5f),
                        UnityEngine.Random.Range(5.0f, 14.0f)
                    );
                    rb.AddForce(impulse, ForceMode.Impulse);
                    rb.AddTorque(UnityEngine.Random.insideUnitSphere * 8f, ForceMode.Impulse);
                }
            }
            else
            {
                stack.gameObject.SetActive(false);
            }
            StartCoroutine(SpawnBurst(stack.position + Vector3.up * 2f, col, 12));
        }

        private IEnumerator OpenCageDoor(Transform hinge, float dur)
        {
            Quaternion s = hinge.localRotation;
            Quaternion e = Quaternion.Euler(0f, -108f, 0f);
            float t = 0f, d = dur / playbackSpeed;
            while (t < d)
            {
                t += Time.deltaTime;
                hinge.localRotation = Quaternion.Slerp(s, e, Mathf.SmoothStep(0f, 1f, t / d));
                yield return null;
            }
            hinge.localRotation = e;
        }

        private IEnumerator RotateObjY(Transform obj, float deltaY, float dur)
        {
            Quaternion s = obj.rotation;
            Quaternion e = s * Quaternion.Euler(0f, deltaY, 0f);
            float t = 0f, d = dur / playbackSpeed;
            while (t < d)
            {
                t += Time.deltaTime;
                obj.rotation = Quaternion.Slerp(s, e, Mathf.SmoothStep(0f, 1f, t / d));
                yield return null;
            }
            obj.rotation = e;
        }

        private IEnumerator FlyOffLid(Transform lid, float dur)
        {
            Vector3 s = lid.position;
            Vector3 e = s + new Vector3(0f, 7f, 2f);
            float t = 0f, d = dur / playbackSpeed;
            while (t < d)
            {
                t += Time.deltaTime;
                lid.position = Vector3.Lerp(s, e, t / d);
                lid.Rotate(new Vector3(160f, 120f, 80f) * Time.deltaTime);
                yield return null;
            }
            lid.gameObject.SetActive(false);
        }

        private IEnumerator WalkSmooth(CartoonAnimalAnimator hero, Vector3 dst, float dur)
        {
            if (hero == null) yield break;
            yield return RotateSmooth(hero.transform, dst, 0.35f);
            hero.SetMood(AnimalMood.Walk);
            Vector3 s = hero.transform.position;
            float t = 0f, d = dur / playbackSpeed;
            while (t < d)
            {
                t += Time.deltaTime;
                hero.transform.position = Vector3.Lerp(s, dst, Mathf.SmoothStep(0f, 1f, t / d));
                yield return null;
            }
            hero.transform.position = dst;
            hero.SetMood(AnimalMood.Idle);
        }

        private IEnumerator JumpToPoint(CartoonAnimalAnimator hero, Vector3 dst, float arcH, float dur)
        {
            if (hero == null) yield break;
            yield return RotateSmooth(hero.transform, dst, 0.2f);
            hero.SetMood(AnimalMood.Jump);
            Vector3 s = hero.transform.position;
            float t = 0f, d = dur / playbackSpeed;
            while (t < d)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / d);
                Vector3 pos = Vector3.Lerp(s, dst, p);
                pos.y += Mathf.Sin(p * Mathf.PI) * arcH;
                hero.transform.position = pos;
                yield return null;
            }
            hero.transform.position = dst;
            hero.SetMood(AnimalMood.Idle);
        }

        private IEnumerator RotateSmooth(Transform tr, Vector3 target, float dur)
        {
            Vector3 d = target - tr.position;
            d.y = 0f;
            if (d.sqrMagnitude < 0.01f) yield break;
            Quaternion s = tr.rotation;
            Quaternion e = Quaternion.LookRotation(d.normalized, Vector3.up);
            float t = 0f, len = dur / playbackSpeed;
            while (t < len)
            {
                t += Time.deltaTime;
                tr.rotation = Quaternion.Slerp(s, e, Mathf.SmoothStep(0f, 1f, t / len));
                yield return null;
            }
            tr.rotation = e;
        }

        private static void TintCharacter(Transform root, Color col)
        {
            if (root == null) return;
            foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (r.material != null)
                {
                    r.material.color = col;
                    if (r.material.HasProperty("_BaseColor")) r.material.SetColor("_BaseColor", col);
                }
            }
        }

        private IEnumerator SpawnBurst(Vector3 center, Color color, int count)
        {
            List<GameObject> parts = new List<GameObject>(count);
            List<Vector3> vels = new List<Vector3>(count);
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material m = new Material(sh);
            m.SetColor("_BaseColor", color);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * 0.9f);

            for (int i = 0; i < count; i++)
            {
                GameObject s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(s.GetComponent<Collider>());
                s.transform.position = center;
                s.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.45f, 0.95f);
                s.GetComponent<Renderer>().sharedMaterial = m;
                parts.Add(s);
                vels.Add(new Vector3(UnityEngine.Random.Range(-6f, 6f), UnityEngine.Random.Range(4f, 10f), UnityEngine.Random.Range(-6f, 6f)));
            }

            float t = 0f, d = 1.25f / playbackSpeed;
            while (t < d)
            {
                t += Time.deltaTime;
                float dt = Time.deltaTime;
                for (int i = 0; i < parts.Count; i++)
                {
                    if (parts[i] == null) continue;
                    vels[i] += Vector3.down * (12f * dt);
                    parts[i].transform.position += vels[i] * dt;
                    parts[i].transform.localScale *= Mathf.Max(0.93f, 1f - dt * 0.6f);
                }
                yield return null;
            }
            foreach (GameObject p in parts) if (p != null) Destroy(p);
            Destroy(m);
        }

        private WaitForSeconds WaitScaled(float sec) => new WaitForSeconds(sec / playbackSpeed);
    }
}
