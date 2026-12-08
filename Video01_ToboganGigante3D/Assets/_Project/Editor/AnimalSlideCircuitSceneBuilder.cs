#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Video01.CameraSystem;
using Video01.Characters;
using Video01.Core;

namespace Video01.EditorTools
{
    /// <summary>
    /// Construye la escena "Episodio_CircuitoToboganes_v1.unity" (16:9, ~2:45 min) fiel al video de referencia v1.mp4:
    /// - 5 Cabinas de colores (Izq->Der en pantalla: Rojo, Amarillo, Verde, Cian, Magenta) con puertas corredizas verticales
    /// - 5 Resbaladillas rojas onduladas 3D de 14 m (mesh curvo suave abierto por arriba, sincronizado con la curva del director)
    /// - 5 Piscinas de agua azul de 12 m con borde de azulejos blancos y particulas de chapuzon
    /// - 5 Monticulos amarillos brillantes y podio frontal amplio
    /// - 5 Animales reales en .glb con orientacion frontal (+Z) auto-verificada por esqueleto y animaciones esqueleticas reales
    /// - Colinas verdes, arboles 3D con frutas (sin planos raros), rocas estilizadas y sol cartoon sonriente
    /// - 100% visual sin textos en pantalla
    /// </summary>
    public static class AnimalSlideCircuitSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Episodio_CircuitoToboganes_v1.unity";
        private const string MatFolder = "Assets/_Project/Materials/SlideCircuitV1";
        private const string AnimFolder = "Assets/_Project/Animations/SlideCircuitV1";
        private const string MeshFolder = "Assets/_Project/Meshes/SlideCircuitV1";
        private const string TexFolder  = "Assets/_Project/Textures/SlideCircuitV1";

        // Camara frontal mira desde +Z hacia -Z: +X es IZQUIERDA en pantalla y -X es DERECHA
        // 8.5 m de separacion por carril y 18-28 m libres entre cada estacion (~195 m totales)
        private static readonly float[] LanesX = { 17.0f, 8.5f, 0.0f, -8.5f, -17.0f };

        public const float UpperDeckY      = 7.6f;
        public const float LowerDeckY      = 0.0f;
        public const float BoothStartZ     = -11.0f;
        public const float SlideTopZ       = 6.0f;
        public const float SlideBottomZ    = 26.0f;
        public const float PoolEntryZ      = 44.0f;
        public const float PoolExitZ       = 62.0f;
        public const float BlockWallZ      = 84.0f;
        public const float TrampolineZ     = 110.0f;
        public const float TrampolineLandZ = 138.0f;
        public const float MoundCenterZ    = 162.0f;
        public const float FinishLineZ     = 180.0f;

        private static readonly string[] AnimalGlbPaths =
        {
            "Assets/animals/gorilla.glb",
            "Assets/animals/african_bush_elephant.glb",
            "Assets/animals/lion.glb",
            "Assets/animals/african_buffalo.glb",
            "Assets/animals/white_rrhinoceros.glb"
        };

        private static readonly string[] AnimalNames =
        {
            "Animal_01_Gorila",
            "Animal_02_Elefante",
            "Animal_03_Leon",
            "Animal_04_Bufalo",
            "Animal_05_Rinoceronte"
        };

        private static readonly float[] AnimalTargetHeights =
        {
            5.30f, // Gorila
            5.95f, // Elefante
            4.55f, // Leon
            4.80f, // Bufalo
            5.00f  // Rinoceronte
        };

        private static readonly Color[] BoothColors =
        {
            new Color(0.94f, 0.14f, 0.16f), // Rojo
            new Color(0.98f, 0.84f, 0.08f), // Amarillo
            new Color(0.14f, 0.84f, 0.24f), // Verde
            new Color(0.08f, 0.78f, 0.96f), // Cian
            new Color(0.94f, 0.16f, 0.78f)  // Magenta
        };

        [MenuItem("Video 01/Circuito 5 Toboganes (Ref v1.mp4)/1. Construir Escena (16:9)")]
        public static void BuildScene()
        {
            MoneyVsKnowledgeTextures.GenerateAll();
            EnsureFolder(MatFolder);
            EnsureFolder(AnimFolder);
            EnsureFolder(MeshFolder);
            EnsureFolder(TexFolder);
            EnsureFolder("Assets/_Project/Scenes");
            GenerateNaturalTextures();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            SetupLightingAndSky();

            // Materiales: pasto/rocas naturales y cabinas/toboganes/monticulos con acabado plastico brillante estilo juguete 3D (v1.mp4)
            Material grassMat     = CreateTexMat("Mat_SC_Grass", $"{TexFolder}/Tex_SC_NaturalGrass.png", Color.white, 0.08f, new Vector2(34f, 34f), matteNoSpecular: false);
            Material hillGrassMat = CreateTexMat("Mat_SC_HillGrass", $"{TexFolder}/Tex_SC_NaturalGrass.png", new Color(0.92f, 0.98f, 0.90f), 0.06f, new Vector2(14f, 14f), matteNoSpecular: false);
            Material stoneWallMat = CreateTexMat("Mat_SC_StoneWall", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_MVK_StoneBridge.png", new Color(0.88f, 0.92f, 0.96f), 0.18f, new Vector2(9f, 2.0f), matteNoSpecular: false);
            Material tileWhiteMat = CreateTexMat("Mat_SC_PoolTile", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_Zoo_HexTiles.png", new Color(0.98f, 0.99f, 1.00f), 0.55f, new Vector2(6f, 12f), matteNoSpecular: false);
            Material creamMat     = CreateColorMat("Mat_SC_BoothCream", new Color(1.00f, 0.97f, 0.78f), 0.48f);
            Material roofRedMat   = CreateColorMat("Mat_SC_RoofRed", new Color(0.95f, 0.14f, 0.16f), 0.62f);
            Material slideRedMat  = CreateColorMat("Mat_SC_SlideRed", new Color(0.98f, 0.18f, 0.14f), 0.68f);
            Material pinkBtnMat   = CreateColorMat("Mat_SC_DoorButtonPink", new Color(1.00f, 0.22f, 0.84f), 0.65f);
            Material moundMat     = CreateTexMat("Mat_SC_YellowMound", $"{TexFolder}/Tex_SC_YellowHay.png", new Color(1.0f, 0.98f, 0.88f), 0.58f, new Vector2(4f, 2.5f), matteNoSpecular: false);
            Material rockMat      = CreateTexMat("Mat_SC_RockGrey", $"{TexFolder}/Tex_SC_RockNoise.png", Color.white, 0.15f, new Vector2(2.5f, 2.5f), matteNoSpecular: false);
            Material waterBlueMat = CreateAnimatedBlueWaterMat("Mat_SC_BluePoolWater");

            // =========================================================================
            // 1. SUELO MEGA-AMPLIO, PLATAFORMA SUPERIOR Y MUROS DE PIEDRA GRIS
            // =========================================================================
            GameObject envRoot = new GameObject("Entorno_Circuito");

            // Pradera inferior extensa cubriendo las 5 estaciones (~200 m de pista)
            GameObject lowerGround = CreateCube("Pradera_Inferior", new Vector3(0f, -1.0f, 85f), new Vector3(420f, 2.0f, 460f), grassMat, true);
            lowerGround.transform.SetParent(envRoot.transform);

            // Plataforma superior amplia (Nivel 1: cabinas profundas de 12.6 m + 10.7 m de pista libre hacia el tobogan)
            GameObject upperDeck = CreateCube("Plataforma_Superior", new Vector3(0f, UpperDeckY * 0.5f, -7.5f), new Vector3(56f, UpperDeckY, 27.0f), grassMat, true);
            upperDeck.transform.SetParent(envRoot.transform);

            // Muro frontal de piedra gris debajo de la plataforma superior (detras de los 5 toboganes)
            GameObject upperStoneWall = CreateCube("MuroPiedra_Toboganes", new Vector3(0f, UpperDeckY * 0.5f, SlideTopZ + 0.1f), new Vector3(56.2f, UpperDeckY, 0.45f), stoneWallMat, false);
            upperStoneWall.transform.SetParent(envRoot.transform);

            // Borde frontal del podio de meta con muro de piedra
            GameObject frontPodiumWall = CreateCube("MuroPiedra_PodioFrontal", new Vector3(0f, -1.25f, FinishLineZ + 8.0f), new Vector3(60f, 2.4f, 0.6f), stoneWallMat, false);
            frontPodiumWall.transform.SetParent(envRoot.transform);

            // =========================================================================
            // 2. 5 CABINAS DE COLORES CON PUERTAS CORREDIZAS VERTICALES (AMPLIADAS)
            // =========================================================================
            GameObject boothsRoot = new GameObject("Cabinas_5_Colores");
            Transform[] doors = new Transform[5];
            Material[] lanePlasticMats = new Material[5];

            // Techo rojo comun sobre las 5 cabinas profundas
            GameObject sharedRoof = CreateCube("Techo_Rojo_Comun", new Vector3(0f, UpperDeckY + 8.2f, BoothStartZ - 0.1f), new Vector3(45.5f, 0.9f, 13.8f), roofRedMat, false);
            sharedRoof.transform.SetParent(boothsRoot.transform);

            for (int i = 0; i < 5; i++)
            {
                lanePlasticMats[i] = CreateColorMat($"Mat_SC_Booth_{i}", BoothColors[i], 0.62f);
                doors[i] = BuildColorBooth(boothsRoot.transform, i, LanesX[i], lanePlasticMats[i], creamMat, pinkBtnMat);
            }

            // =========================================================================
            // 3. 5 RESBALADILLAS DE COLORES (Assets/objets/tobogan_infantil.glb, 1 color por carril)
            // =========================================================================
            GameObject slidesRoot = new GameObject("Toboganes_5_Carriles");
            GameObject slidePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/objets/tobogan_infantil.glb");
            Mesh fallbackSlideMesh = slidePrefab == null
                ? CreateAndSaveWavySlideMesh($"{MeshFolder}/Mesh_WavySlide_20m.asset", SlideBottomZ - SlideTopZ, UpperDeckY, 5.2f, 0.55f)
                : null;

            for (int i = 0; i < 5; i++)
            {
                if (slidePrefab != null)
                {
                    BuildSlideFromGlb(slidesRoot.transform, i, LanesX[i], slidePrefab, lanePlasticMats[i]);
                }
                else
                {
                    GameObject slideGo = new GameObject($"Tobogan_Carril_{i + 1}");
                    slideGo.transform.SetParent(slidesRoot.transform, false);
                    slideGo.transform.position = new Vector3(LanesX[i], LowerDeckY, SlideTopZ);
                    slideGo.AddComponent<MeshFilter>().sharedMesh = fallbackSlideMesh;
                    slideGo.AddComponent<MeshRenderer>().sharedMaterial = lanePlasticMats[i];
                }
            }

            // =========================================================================
            // 4. 5 PISCINAS AZULES + PIRAMIDES SOCCER_BALL + TRAMPOLINES CON AROS GIRATORIOS + 5 MONTICULOS DE COLORES
            // =========================================================================
            GameObject poolsRoot = new GameObject("Piscinas_5_Carriles");
            GameObject ballsRoot = new GameObject("Estacion3_PiramidesSoccerBall");
            GameObject trampRoot = new GameObject("Estacion4_Trampolines_ArosGiratorios");
            GameObject moundsRoot = new GameObject("Estacion5_Monticulos_Colores");

            GameObject soccerBallPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/objets/soccer_ball.glb");
            GameObject trampolinePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/objets/trampoline.glb");
            Mesh torusMesh = CreateAndSaveTorusMesh($"{MeshFolder}/Mesh_SpinningRing_Torus.asset", 4.35f, 0.58f, 36, 16);

            ParticleSystem[] splashes = new ParticleSystem[5];
            Transform[] soccerPyramids = new Transform[5];
            ParticleSystem[] wallBursts = new ParticleSystem[5];
            Transform[] trampPads = new Transform[5];
            Transform[] spinningRings = new Transform[5];
            ParticleSystem[] archConfetti = new ParticleSystem[5];
            Transform[] colorfulMounds = new Transform[5];
            ParticleSystem[] moundBursts = new ParticleSystem[5];
            Material whitePlasticMat = CreateColorMat("Mat_SC_WhitePlastic", new Color(0.97f, 0.98f, 1.00f), 0.65f);

            for (int i = 0; i < 5; i++)
            {
                splashes[i] = BuildBluePool(poolsRoot.transform, i, LanesX[i], tileWhiteMat, waterBlueMat);
                soccerPyramids[i] = BuildSoccerBallPyramid(ballsRoot.transform, i, LanesX[i], soccerBallPrefab, lanePlasticMats, out wallBursts[i]);
                trampPads[i] = BuildTrampolineAndSpinningRing(trampRoot.transform, i, LanesX[i], trampolinePrefab, lanePlasticMats[i], whitePlasticMat, torusMesh, BoothColors[i], out spinningRings[i], out archConfetti[i]);
                Material coloredMoundMat = CreateTexMat($"Mat_SC_MoundCol_{i}", $"{TexFolder}/Tex_SC_PaintedPlaster.png", BoothColors[i], 0.62f, new Vector2(4f, 2.5f), matteNoSpecular: false);
                colorfulMounds[i] = BuildColoredMound(moundsRoot.transform, i, LanesX[i], coloredMoundMat, BoothColors[i], out moundBursts[i]);
            }

            // =========================================================================
            // 5. 5 ANIMALES REALES (.glb) CON ORIENTACION +Z VERIFICADA Y ANIMACIONES REALES
            // =========================================================================
            GameObject animalsRoot = new GameObject("Animales_Protagonistas");
            CartoonAnimalAnimator[] animators = new CartoonAnimalAnimator[5];

            for (int i = 0; i < 5; i++)
            {
                Vector3 startPos = new Vector3(LanesX[i], UpperDeckY, BoothStartZ);
                animators[i] = SpawnAnimalFromGlb(animalsRoot.transform, i, AnimalGlbPaths[i], AnimalNames[i], startPos, AnimalTargetHeights[i]);
            }

            // =========================================================================
            // 6. PAISAJE DE FONDO LIMPIO: COLINAS, ARBOLES FRUTALES 3D, ROCAS Y SOL CARTOON
            // =========================================================================
            BuildBackgroundScenery(envRoot.transform, hillGrassMat, rockMat);
            BuildSmilingSun(envRoot.transform);

            // =========================================================================
            // 7. CAMARA CINEMATICA INTELIGENTE Y DIRECTOR (SIN TEXTOS EN PANTALLA)
            // =========================================================================
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                mainCam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            mainCam.fieldOfView = 46f;
            mainCam.farClipPlane = 550f;
            SmartCinematicCamera smartCam = mainCam.GetComponent<SmartCinematicCamera>();
            if (smartCam == null) smartCam = mainCam.gameObject.AddComponent<SmartCinematicCamera>();
            smartCam.positionSmoothTime = 0.42f;
            smartCam.rotationSmoothSpeed = 6.5f;
            // Evitar que los bloques voladores o el MeshCollider del tobogan hagan saltar la camara
            smartCam.obstacleMask = 0;

            GameObject dirGo = new GameObject("_AnimalSlideCircuitDirector");
            AnimalSlideCircuitDirector director = dirGo.AddComponent<AnimalSlideCircuitDirector>();
            director.cinematicCamera = smartCam;
            director.colorBanner = null;
            director.animals = animators;
            director.boothDoors = doors;
            director.poolSplashes = splashes;
            director.blockWallParents = soccerPyramids;
            director.wallBursts = wallBursts;
            director.trampolinePads = trampPads;
            director.spinningRings = spinningRings;
            director.archConfetti = archConfetti;
            director.colorfulMounds = colorfulMounds;
            director.moundBursts = moundBursts;
            director.lanesX = (float[])LanesX.Clone();
            director.upperDeckY = UpperDeckY;
            director.lowerDeckY = LowerDeckY;
            director.boothStartZ = BoothStartZ;
            director.slideTopZ = SlideTopZ;
            director.slideBottomZ = SlideBottomZ;
            director.poolEntryZ = PoolEntryZ;
            director.poolExitZ = PoolExitZ;
            director.blockWallZ = BlockWallZ;
            director.trampolineZ = TrampolineZ;
            director.trampolineLandZ = TrampolineLandZ;
            director.moundCenterZ = MoundCenterZ;
            director.finishLineZ = FinishLineZ;
            director.doorClosedY = UpperDeckY + 3.85f;
            director.doorOpenY = UpperDeckY + 11.65f;
            director.showColorBanners = false;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();

            Debug.Log($"[AnimalSlideCircuitSceneBuilder] Escena construida y guardada en: {ScenePath}");
        }

        /// <summary>
        /// Instancia Assets/objets/tobogan_infantil.glb eliminando el domo de pasto gigante (material_1)
        /// que trae embebido el modelo de Sketchfab, conservando sus materiales originales (rojo y verde),
        /// y orientandolo automaticamente con la parte alta en SlideTopZ (-Z) y la salida en SlideBottomZ (+Z).
        /// </summary>
        private static void BuildSlideFromGlb(Transform parent, int idx, float x, GameObject slidePrefab, Material chuteColorMat)
        {
            GameObject holder = new GameObject($"Tobogan_Carril_{idx + 1}");
            holder.transform.SetParent(parent, false);
            float midZ = (SlideTopZ + SlideBottomZ) * 0.5f;
            holder.transform.position = new Vector3(x, LowerDeckY, midZ);

            // Jerarquia limpia: scaleHolder (siempre alineado al mundo) -> yawPivot (giro en Y) -> inst (conserva rotacion original de glTFast)
            GameObject scaleHolder = new GameObject("ScaleHolder");
            scaleHolder.transform.SetParent(holder.transform, false);
            scaleHolder.transform.localPosition = Vector3.zero;
            scaleHolder.transform.localRotation = Quaternion.identity;

            GameObject yawPivot = new GameObject("YawPivot");
            yawPivot.transform.SetParent(scaleHolder.transform, false);
            yawPivot.transform.localPosition = Vector3.zero;
            yawPivot.transform.localRotation = Quaternion.identity;

            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(slidePrefab);
            inst.name = "tobogan_infantil";
            inst.transform.SetParent(yawPivot.transform, false);
            inst.transform.localPosition = Vector3.zero;
            // IMPORTANTE: NO sobreescribimos inst.transform.localRotation para conservar la orientacion Y-up que glTFast ya importo.

            // 1. Ocultar el domo de pasto gigante (material_1) y colorear la canaleta con el color plastico del carril
            Renderer[] allRenderers = inst.GetComponentsInChildren<Renderer>(true);
            Renderer chuteRenderer = null;
            Renderer ladderRenderer = null;

            foreach (Renderer r in allRenderers)
            {
                string matName = r.sharedMaterial != null ? r.sharedMaterial.name.ToLowerInvariant() : "";
                Bounds rb = r.bounds;
                bool isGiantGroundDome = matName.Contains("material_1") || (rb.size.x > 100f && rb.size.z > 100f);
                if (isGiantGroundDome)
                {
                    r.enabled = false;
                    r.gameObject.SetActive(false);
                    continue;
                }

                if (matName.Contains("material_0"))
                {
                    chuteRenderer = r;
                    if (chuteColorMat != null) r.sharedMaterial = chuteColorMat;
                    // MeshCollider en la canaleta para que el Director apoye exactamente las patas sobre la superficie real sin hundirse
                    if (r.gameObject.GetComponent<MeshCollider>() == null)
                    {
                        r.gameObject.AddComponent<MeshCollider>();
                    }
                }
                else if (matName.Contains("edge_color255"))
                {
                    if (chuteColorMat != null) r.sharedMaterial = chuteColorMat;
                }
                else if (matName == "material" || matName.Contains("edge_color000"))
                {
                    ladderRenderer = r;
                }
            }

            // 2. Verificar que la escalera este mas alta en Y que la canaleta; si viniera acostado, enderezarlo automaticamente
            if (chuteRenderer != null && ladderRenderer != null)
            {
                Vector3 toLadder = ladderRenderer.bounds.center - chuteRenderer.bounds.center;
                if (Mathf.Abs(toLadder.y) < 0.01f && ladderRenderer.bounds.size.y < ladderRenderer.bounds.size.z * 0.5f)
                {
                    yawPivot.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                }

                // Girar en Y para que la bajada (de la escalera hacia la canaleta) apunte exactamente hacia +Z (hacia las piscinas)
                Vector3 downhill = chuteRenderer.bounds.center - ladderRenderer.bounds.center;
                downhill.y = 0f;
                if (downhill.sqrMagnitude > 0.001f)
                {
                    float angle = Vector3.SignedAngle(downhill.normalized, Vector3.forward, Vector3.up);
                    float snappedYaw = Mathf.Round(angle / 90f) * 90f;
                    yawPivot.transform.Rotate(0f, snappedYaw, 0f, Space.World);
                }
            }
            else
            {
                Bounds bCheck = CalculateActiveBounds(scaleHolder);
                if (bCheck.size.x > bCheck.size.z * 1.15f)
                {
                    yawPivot.transform.Rotate(0f, 90f, 0f, Space.World);
                }
            }

            // 3. Escalar usando el bounding box de la CANALETA ROJA (chuteRenderer) para que su borde superior quede
            //    EXACTAMENTE al ras de UpperDeckY y su salida en SlideBottomZ (cero escalon ni caida brusca al entrar!)
            Bounds b = (chuteRenderer != null) ? chuteRenderer.bounds : CalculateActiveBounds(scaleHolder);
            if (b.size.x > 0.001f && b.size.y > 0.001f && b.size.z > 0.001f)
            {
                float targetW = 6.2f;
                float targetH = UpperDeckY;
                float targetL = (SlideBottomZ - SlideTopZ) + 0.6f;

                scaleHolder.transform.localScale = new Vector3(
                    targetW / b.size.x,
                    targetH / b.size.y,
                    targetL / b.size.z
                );

                // Alinear la canaleta roja al ras del suelo (LowerDeckY) y conectar su cima exactamente con SlideTopZ
                Bounds bChuteScaled = (chuteRenderer != null) ? chuteRenderer.bounds : CalculateActiveBounds(scaleHolder);
                scaleHolder.transform.position += new Vector3(
                    x - bChuteScaled.center.x,
                    LowerDeckY - bChuteScaled.min.y,
                    (SlideTopZ - 0.3f) - bChuteScaled.min.z
                );
            }
        }

        private static Bounds CalculateActiveBounds(GameObject go)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(false);
            Bounds b = new Bounds(go.transform.position, Vector3.zero);
            bool hasAny = false;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (!renderers[i].enabled) continue;
                if (!hasAny) { b = renderers[i].bounds; hasAny = true; }
                else b.Encapsulate(renderers[i].bounds);
            }
            return b;
        }

        /// <summary>
        /// Genera un mesh 3D suave y abierto por arriba de una resbaladilla ondulada con barandales laterales bajos,
        /// usando EXACTAMENTE la misma curva matematica EvaluateSlideSurfaceY(u) que sigue el Director.
        /// </summary>
        private static Mesh CreateAndSaveWavySlideMesh(string assetPath, float lengthZ, float heightY, float innerWidth, float railHeight)
        {
            const int lengthSegs = 40;
            // Perfil transversal (8 puntos de izquierda a derecha):
            // 0: borde exterior izq abajo, 1: cima barandal izq, 2: piso izq, 3: centro piso,
            // 4: piso der, 5: cima barandal der, 6: borde exterior der abajo
            float hw = innerWidth * 0.5f;
            float rw = hw + 0.32f;
            float thick = 0.36f;

            Vector2[] profile =
            {
                new Vector2(-rw, -thick),
                new Vector2(-rw, railHeight),
                new Vector2(-hw, railHeight),
                new Vector2(-hw + 0.18f, 0.0f),
                new Vector2(hw - 0.18f, 0.0f),
                new Vector2(hw, railHeight),
                new Vector2(rw, railHeight),
                new Vector2(rw, -thick)
            };

            int ringPts = profile.Length;
            List<Vector3> verts = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> tris = new List<int>();

            for (int s = 0; s <= lengthSegs; s++)
            {
                float u = s / (float)lengthSegs;
                float z = u * lengthZ;
                float y = AnimalSlideCircuitDirector.EvaluateSlideSurfaceY(u, heightY, 0f);

                for (int p = 0; p < ringPts; p++)
                {
                    verts.Add(new Vector3(profile[p].x, y + profile[p].y, z));
                    uvs.Add(new Vector2(p / (float)(ringPts - 1), u * 4f));
                }
            }

            for (int s = 0; s < lengthSegs; s++)
            {
                int rowA = s * ringPts;
                int rowB = (s + 1) * ringPts;
                for (int p = 0; p < ringPts - 1; p++)
                {
                    int a = rowA + p;
                    int b = rowA + p + 1;
                    int c = rowB + p;
                    int d = rowB + p + 1;

                    // Cara superior / lateral exterior visible
                    tris.Add(a); tris.Add(c); tris.Add(b);
                    tris.Add(b); tris.Add(c); tris.Add(d);
                }

                // Tapa inferior para que no quede hueca por debajo
                int botA0 = rowA;
                int botA1 = rowA + ringPts - 1;
                int botB0 = rowB;
                int botB1 = rowB + ringPts - 1;
                tris.Add(botA0); tris.Add(botA1); tris.Add(botB0);
                tris.Add(botA1); tris.Add(botB1); tris.Add(botB0);
            }

            Mesh mesh = new Mesh();
            mesh.name = "WavySlide_14m";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            if (File.Exists(assetPath)) AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.CreateAsset(mesh, assetPath);
            return mesh;
        }

        private static Transform BuildColorBooth(Transform parent, int idx, float x, Material frameMat, Material creamMat, Material pinkBtnMat)
        {
            GameObject booth = new GameObject($"Cabina_{idx + 1}");
            booth.transform.SetParent(parent, false);
            booth.transform.position = new Vector3(x, UpperDeckY, BoothStartZ);

            float w = 7.6f;
            float h = 7.8f;
            float d = 12.6f;

            // Paredes interiores crema
            CreateChildCube("Pared_Trasera", booth.transform, new Vector3(0f, h * 0.5f, -d * 0.5f), new Vector3(w, h, 0.34f), creamMat);
            CreateChildCube("Pared_Izq", booth.transform, new Vector3(-w * 0.5f, h * 0.5f, 0f), new Vector3(0.32f, h, d), creamMat);
            CreateChildCube("Pared_Der", booth.transform, new Vector3(w * 0.5f, h * 0.5f, 0f), new Vector3(0.32f, h, d), creamMat);

            // Marco frontal de color saturado plastico
            float frontZ = d * 0.5f;
            CreateChildCube("Marco_Izq", booth.transform, new Vector3(-w * 0.5f + 0.22f, h * 0.5f, frontZ), new Vector3(0.56f, h, 0.44f), frameMat);
            CreateChildCube("Marco_Der", booth.transform, new Vector3(w * 0.5f - 0.22f, h * 0.5f, frontZ), new Vector3(0.56f, h, 0.44f), frameMat);
            CreateChildCube("Marco_Superior", booth.transform, new Vector3(0f, h - 0.34f, frontZ), new Vector3(w + 0.30f, 0.88f, 0.50f), frameMat);

            // Puerta corrediza vertical
            GameObject door = new GameObject($"Puerta_Corrediza_{idx + 1}");
            door.transform.SetParent(booth.transform, false);
            door.transform.localPosition = new Vector3(0f, 3.85f, frontZ + 0.20f);

            CreateChildCube("Hoja_Puerta", door.transform, Vector3.zero, new Vector3(w - 0.56f, h - 0.26f, 0.24f), frameMat);

            // Boton circular rosa superior (detalle de v1.mp4)
            GameObject btn = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            btn.name = "Boton_Puerta";
            btn.transform.SetParent(door.transform, false);
            btn.transform.localPosition = new Vector3(0f, 2.80f, 0.16f);
            btn.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            btn.transform.localScale = new Vector3(0.80f, 0.08f, 0.80f);
            btn.GetComponent<Renderer>().sharedMaterial = pinkBtnMat;
            Object.DestroyImmediate(btn.GetComponent<Collider>());

            // Ventana decorativa crema
            GameObject win = GameObject.CreatePrimitive(PrimitiveType.Cube);
            win.name = "Ventana_Decorativa";
            win.transform.SetParent(door.transform, false);
            win.transform.localPosition = new Vector3(0f, 1.65f, 0.15f);
            win.transform.localScale = new Vector3(1.65f, 0.80f, 0.06f);
            win.GetComponent<Renderer>().sharedMaterial = creamMat;
            Object.DestroyImmediate(win.GetComponent<Collider>());

            return door.transform;
        }

        private static ParticleSystem BuildBluePool(Transform parent, int idx, float x, Material tileWhiteMat, Material waterBlueMat)
        {
            float poolCenterZ = (PoolEntryZ + PoolExitZ) * 0.5f;
            float poolL = PoolExitZ - PoolEntryZ;
            float poolW = 6.6f;
            float rimH = 0.44f;
            float rimT = 0.56f;

            GameObject pool = new GameObject($"Piscina_{idx + 1}");
            pool.transform.SetParent(parent, false);
            pool.transform.position = new Vector3(x, LowerDeckY, poolCenterZ);

            // Marco blanco de azulejos
            CreateChildCube("Borde_Atras", pool.transform, new Vector3(0f, rimH * 0.5f, -poolL * 0.5f), new Vector3(poolW + rimT, rimH, rimT), tileWhiteMat);
            CreateChildCube("Borde_Frente", pool.transform, new Vector3(0f, rimH * 0.5f, poolL * 0.5f), new Vector3(poolW + rimT, rimH, rimT), tileWhiteMat);
            CreateChildCube("Borde_Izq", pool.transform, new Vector3(-poolW * 0.5f, rimH * 0.5f, 0f), new Vector3(rimT, rimH, poolL), tileWhiteMat);
            CreateChildCube("Borde_Der", pool.transform, new Vector3(poolW * 0.5f, rimH * 0.5f, 0f), new Vector3(rimT, rimH, poolL), tileWhiteMat);

            // Superficie de agua azul
            GameObject water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "Agua_Azul_Animada";
            water.transform.SetParent(pool.transform, false);
            water.transform.localPosition = new Vector3(0f, 0.28f, 0f);
            water.transform.localScale = new Vector3((poolW - 0.45f) / 10f, 1f, (poolL - 0.45f) / 10f);
            water.GetComponent<Renderer>().sharedMaterial = waterBlueMat;
            Object.DestroyImmediate(water.GetComponent<Collider>());

            return CreateBurstParticles(pool.transform, $"FX_Chapuzon_{idx + 1}", new Vector3(0f, 0.6f, 0f), new Color(0.78f, 0.95f, 1.0f, 0.95f), 42);
        }

        /// <summary>
        /// ESTACION 3: Piramide de 10 balones de futbol (Assets/objets/soccer_ball.glb) teñidos en colores brillantes
        /// con fisica real (SphereCollider + Rigidbody) que salen rebotando y rodando al ser golpeados.
        /// </summary>
        private static Transform BuildSoccerBallPyramid(Transform parent, int idx, float x, GameObject soccerBallPrefab, Material[] laneMats, out ParticleSystem burstFx)
        {
            GameObject pyramid = new GameObject($"PiramideSoccerBall_Carril_{idx + 1}");
            pyramid.transform.SetParent(parent, false);
            pyramid.transform.position = new Vector3(x, LowerDeckY, BlockWallZ);

            float ballDiameter = 2.05f;
            float spacingX = ballDiameter * 0.98f;
            float spacingY = ballDiameter * 0.86f;

            // 4 filas en piramide (4 + 3 + 2 + 1 = 10 balones gigantes de colores)
            int[] rowCounts = { 4, 3, 2, 1 };
            int ballIndex = 0;

            for (int r = 0; r < rowCounts.Length; r++)
            {
                int count = rowCounts[r];
                for (int c = 0; c < count; c++)
                {
                    float ox = (c - (count - 1) * 0.5f) * spacingX;
                    float oy = (ballDiameter * 0.5f) + r * spacingY;
                    int colorIdx = (idx + ballIndex) % BoothColors.Length;
                    ballIndex++;

                    GameObject ballHolder = new GameObject($"SoccerBall_{r}_{c}");
                    ballHolder.transform.SetParent(pyramid.transform, false);
                    ballHolder.transform.localPosition = new Vector3(ox, oy, 0f);

                    if (soccerBallPrefab != null)
                    {
                        GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(soccerBallPrefab);
                        inst.transform.SetParent(ballHolder.transform, false);
                        inst.transform.localPosition = Vector3.zero;
                        // Escalar ANTES de rotar para que todos los balones tengan exactamente el mismo diametro
                        inst.transform.localRotation = Quaternion.identity;

                        Bounds bb = CalculateCombinedBounds(inst);
                        float maxDim = Mathf.Max(bb.size.x, Mathf.Max(bb.size.y, bb.size.z));
                        if (maxDim > 0.001f)
                        {
                            inst.transform.localScale = Vector3.one * (ballDiameter / maxDim);
                            Bounds bb2 = CalculateCombinedBounds(inst);
                            inst.transform.position += (ballHolder.transform.position - bb2.center);
                        }
                        // Rotacion decorativa en el padre para que cada balon muestre distintos pentagonos
                        ballHolder.transform.localRotation = Quaternion.Euler(r * 35f, c * 52f, 0f);

                        // Conservar los pentagonos negros (Black_s) y teñir SOLO los hexagonos blancos (White_s) del color vibrante
                        foreach (Renderer rend in inst.GetComponentsInChildren<Renderer>(true))
                        {
                            Material[] mats = rend.sharedMaterials;
                            bool changed = false;
                            for (int mIdx = 0; mIdx < mats.Length; mIdx++)
                            {
                                if (mats[mIdx] != null && mats[mIdx].name.ToLowerInvariant().Contains("white"))
                                {
                                    mats[mIdx] = GetOrCreateTintedSoccerBallMat(mats[mIdx], colorIdx, BoothColors[colorIdx]);
                                    changed = true;
                                }
                            }
                            if (changed) rend.sharedMaterials = mats;
                        }
                    }
                    else
                    {
                        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        sphere.transform.SetParent(ballHolder.transform, false);
                        sphere.transform.localScale = Vector3.one * ballDiameter;
                        sphere.GetComponent<Renderer>().sharedMaterial = laneMats[colorIdx];
                        Object.DestroyImmediate(sphere.GetComponent<Collider>());
                    }

                    SphereCollider sc = ballHolder.AddComponent<SphereCollider>();
                    sc.radius = ballDiameter * 0.48f;

                    Rigidbody rb = ballHolder.AddComponent<Rigidbody>();
                    rb.mass = 0.85f;
                    rb.isKinematic = true; // Se activa con fisica real al instante del impacto
                }
            }

            burstFx = CreateBurstParticles(pyramid.transform, $"FX_SoccerBalls_{idx + 1}", new Vector3(0f, 2.8f, 0.5f), BoothColors[idx], 48);
            return pyramid.transform;
        }

        private static Material GetOrCreateTintedSoccerBallMat(Material whiteSrcMat, int colorIdx, Color tint)
        {
            string matPath = $"{MatFolder}/Mat_SC_SoccerBall_WhiteCol_{colorIdx}.mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (existing != null) return existing;

            Material m = (whiteSrcMat != null) ? new Material(whiteSrcMat) : new Material(Shader.Find("Standard"));
            // Tinte brillante sobre los hexagonos blancos (White_s), conservando costuras y dejando Black_s negro
            ApplySurfaceColor(m, tint, 0.58f, false);
            if (m.HasProperty("baseColorFactor")) m.SetColor("baseColorFactor", tint);
            AssetDatabase.CreateAsset(m, matPath);
            EditorUtility.SetDirty(m);
            return m;
        }

        /// <summary>
        /// ESTACION 4: Trampolin 3D real (Assets/objets/trampoline.glb) teñido en los 5 colores del carril
        /// + Aro Gigante Giratorio 3D (Torus) bien separado (14 m delante) con explosion de confeti.
        /// </summary>
        private static Transform BuildTrampolineAndSpinningRing(Transform parent, int idx, float x, GameObject trampolinePrefab, Material laneMat, Material whitePlasticMat, Mesh torusMesh, Color confettiColor, out Transform ringTransform, out ParticleSystem confettiFx)
        {
            GameObject station = new GameObject($"TrampolinYAro_Carril_{idx + 1}");
            station.transform.SetParent(parent, false);
            station.transform.position = new Vector3(x, LowerDeckY, TrampolineZ);

            Transform bounceTarget;
            if (trampolinePrefab != null)
            {
                GameObject trampHolder = new GameObject("Trampolin_GLB");
                trampHolder.transform.SetParent(station.transform, false);
                trampHolder.transform.localPosition = Vector3.zero;

                GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(trampolinePrefab);
                inst.transform.SetParent(trampHolder.transform, false);
                inst.transform.localPosition = Vector3.zero;
                // Conservamos inst.transform.localRotation intacta (glTFast Y-up)

                // Ocultar la pelotita de playa decorativa (beachBall) que trae el modelo para dejar la lona limpia
                foreach (Renderer r in inst.GetComponentsInChildren<Renderer>(true))
                {
                    if (r.gameObject.name.ToLowerInvariant().Contains("beachball"))
                    {
                        r.enabled = false;
                        r.gameObject.SetActive(false);
                    }
                }

                // Teñir el trampolin conservando su textura original (Material.002) en el color vibrante del carril
                Material tintedTrampMat = GetOrCreateTintedTrampolineMat(inst, idx, confettiColor);
                if (tintedTrampMat != null)
                {
                    foreach (Renderer r in inst.GetComponentsInChildren<Renderer>(false))
                    {
                        if (r.enabled) r.sharedMaterial = tintedTrampMat;
                    }
                }

                // Escalar a 7.2 m de diametro y apoyar exactamente sobre LowerDeckY
                Bounds tb = CalculateActiveBounds(trampHolder);
                float maxHoriz = Mathf.Max(tb.size.x, tb.size.z);
                if (maxHoriz > 0.001f)
                {
                    trampHolder.transform.localScale = Vector3.one * (7.2f / maxHoriz);
                    Bounds tb2 = CalculateActiveBounds(trampHolder);
                    trampHolder.transform.position += new Vector3(
                        x - tb2.center.x,
                        LowerDeckY - tb2.min.y,
                        TrampolineZ - tb2.center.z
                    );
                }
                bounceTarget = trampHolder.transform;
            }
            else
            {
                GameObject ringBase = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ringBase.name = "Aro_Trampolin";
                ringBase.transform.SetParent(station.transform, false);
                ringBase.transform.localPosition = new Vector3(0f, 0.35f, 0f);
                ringBase.transform.localScale = new Vector3(6.8f, 0.35f, 6.8f);
                ringBase.GetComponent<Renderer>().sharedMaterial = whitePlasticMat;
                Object.DestroyImmediate(ringBase.GetComponent<Collider>());

                GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pad.name = "Lona_Rebote";
                pad.transform.SetParent(station.transform, false);
                pad.transform.localPosition = new Vector3(0f, 0.45f, 0f);
                pad.transform.localScale = new Vector3(5.6f, 0.32f, 5.6f);
                pad.GetComponent<Renderer>().sharedMaterial = laneMat;
                Object.DestroyImmediate(pad.GetComponent<Collider>());
                bounceTarget = pad.transform;
            }

            // ARO GIGANTE GIRATORIO FLOTANTE (8.7 m de diametro) bien separado: 14 m adelante del trampolin
            float ringLocalZ = (TrampolineLandZ - TrampolineZ) * 0.5f;
            GameObject spinRing = new GameObject("Aro_Giratorio_3D");
            spinRing.transform.SetParent(station.transform, false);
            spinRing.transform.localPosition = new Vector3(0f, 9.2f, ringLocalZ);

            MeshFilter mf = spinRing.AddComponent<MeshFilter>();
            mf.sharedMesh = torusMesh;
            MeshRenderer mr = spinRing.AddComponent<MeshRenderer>();
            mr.sharedMaterial = laneMat;

            for (int b = 0; b < 8; b++)
            {
                float ang = b * 45f * Mathf.Deg2Rad;
                GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                orb.name = $"Adorno_{b + 1}";
                orb.transform.SetParent(spinRing.transform, false);
                orb.transform.localPosition = new Vector3(Mathf.Cos(ang) * 4.35f, Mathf.Sin(ang) * 4.35f, 0f);
                orb.transform.localScale = Vector3.one * 1.15f;
                orb.GetComponent<Renderer>().sharedMaterial = whitePlasticMat;
                Object.DestroyImmediate(orb.GetComponent<Collider>());
            }

            ringTransform = spinRing.transform;
            confettiFx = CreateBurstParticles(station.transform, $"FX_ConfetiAro_{idx + 1}", new Vector3(0f, 9.2f, ringLocalZ), confettiColor, 60);
            return bounceTarget;
        }

        private static Material GetOrCreateTintedTrampolineMat(GameObject inst, int colorIdx, Color tint)
        {
            string matPath = $"{MatFolder}/Mat_SC_Trampoline_Col_{colorIdx}.mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (existing != null) return existing;

            Renderer firstRend = inst.GetComponentInChildren<Renderer>(false);
            Material srcMat = (firstRend != null) ? firstRend.sharedMaterial : null;
            Material m = (srcMat != null) ? new Material(srcMat) : new Material(Shader.Find("Standard"));

            ApplySurfaceColor(m, tint, 0.56f, false);
            if (m.HasProperty("baseColorFactor")) m.SetColor("baseColorFactor", tint);
            AssetDatabase.CreateAsset(m, matPath);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Mesh CreateAndSaveTorusMesh(string assetPath, float majorR, float minorR, int majorSegs, int minorSegs)
        {
            List<Vector3> verts = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> tris = new List<int>();

            for (int i = 0; i <= majorSegs; i++)
            {
                float u = i / (float)majorSegs;
                float theta = u * Mathf.PI * 2f;
                float cosT = Mathf.Cos(theta);
                float sinT = Mathf.Sin(theta);

                for (int j = 0; j <= minorSegs; j++)
                {
                    float v = j / (float)minorSegs;
                    float phi = v * Mathf.PI * 2f;
                    float cosP = Mathf.Cos(phi);
                    float sinP = Mathf.Sin(phi);

                    float r = majorR + minorR * cosP;
                    float px = r * cosT;
                    float py = r * sinT;
                    float pz = minorR * sinP;

                    verts.Add(new Vector3(px, py, pz));
                    uvs.Add(new Vector2(u * 4f, v));
                }
            }

            int stride = minorSegs + 1;
            for (int i = 0; i < majorSegs; i++)
            {
                for (int j = 0; j < minorSegs; j++)
                {
                    int a = i * stride + j;
                    int b = (i + 1) * stride + j;
                    int c = (i + 1) * stride + (j + 1);
                    int d = i * stride + (j + 1);

                    tris.Add(a); tris.Add(b); tris.Add(d);
                    tris.Add(b); tris.Add(c); tris.Add(d);
                }
            }

            Mesh mesh = new Mesh();
            mesh.name = "SpinningRing_Torus";
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            if (File.Exists(assetPath)) AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.CreateAsset(mesh, assetPath);
            return mesh;
        }

        private static Transform BuildColoredMound(Transform parent, int idx, float x, Material moundMat, Color burstColor, out ParticleSystem burstFx)
        {
            GameObject mound = new GameObject($"Monticulo_Color_{idx + 1}");
            mound.transform.SetParent(parent, false);
            mound.transform.position = new Vector3(x, LowerDeckY, MoundCenterZ);

            GameObject dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome.name = "Cupula_Gelatina_Color";
            dome.transform.SetParent(mound.transform, false);
            dome.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            dome.transform.localScale = new Vector3(7.4f, 8.2f, 7.0f);
            dome.GetComponent<Renderer>().sharedMaterial = moundMat;
            Object.DestroyImmediate(dome.GetComponent<Collider>());

            burstFx = CreateBurstParticles(mound.transform, $"FX_SalidaMonticulo_{idx + 1}", new Vector3(0f, 2.6f, 2.8f), burstColor, 38);
            return dome.transform;
        }

        private static CartoonAnimalAnimator SpawnAnimalFromGlb(Transform parent, int laneIdx, string glbPath, string objName, Vector3 worldPos, float targetHeight)
        {
            GameObject root = new GameObject(objName);
            root.transform.SetParent(parent, false);
            root.transform.position = worldPos;

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = Vector3.zero;

            CartoonAnimalAnimator caa = root.AddComponent<CartoonAnimalAnimator>();
            caa.visualRoot = visual.transform;

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(glbPath);
            if (prefab != null)
            {
                GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                inst.name = Path.GetFileNameWithoutExtension(glbPath);
                inst.transform.SetParent(visual.transform, false);
                inst.transform.localPosition = Vector3.zero;
                inst.transform.localRotation = Quaternion.identity;

                // 1. Verificar matematicamente hacia donde mira la cabeza en el esqueleto y rotar para mirar hacia +Z
                float appliedYaw = AutoFaceForwardZ(inst, objName);

                // 2. Normalizar altura exacta y apoyar patas exactamente en y = 0 local
                Bounds b = CalculateCombinedBounds(inst);
                if (b.size.y > 0.001f)
                {
                    float scale = targetHeight / b.size.y;
                    inst.transform.localScale = Vector3.one * scale;
                    Bounds bScaled = CalculateCombinedBounds(inst);
                    inst.transform.position += new Vector3(
                        root.transform.position.x - bScaled.center.x,
                        root.transform.position.y - bScaled.min.y,
                        root.transform.position.z - bScaled.center.z
                    );
                }

                // 3. Conectar los clips de animacion esqueletica reales del archivo .glb
                WireGlbAnimations(inst, caa, glbPath, objName, laneIdx);
                Debug.Log($"[AnimalSlideCircuitSceneBuilder] {objName} orientado hacia +Z (yaw aplicado: {appliedYaw:F0} grados).");
            }
            else
            {
                Debug.LogWarning($"[AnimalSlideCircuitSceneBuilder] No se encontro el modelo GLB en: {glbPath}");
                GameObject placeholder = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                placeholder.transform.SetParent(visual.transform, false);
                placeholder.transform.localPosition = new Vector3(0f, targetHeight * 0.5f, 0f);
                placeholder.transform.localScale = new Vector3(1.2f, targetHeight * 0.5f, 1.2f);
                Object.DestroyImmediate(placeholder.GetComponent<Collider>());
            }

            return caa;
        }

        /// <summary>
        /// Inspecciona los huesos reales del esqueleto (.glb) para detectar la posicion de la cabeza vs cola/centro
        /// y rota el modelo en multiplos de 90 grados para garantizar que mire exactamente hacia +Z (hacia la camara y el tobogan).
        /// </summary>
        private static float AutoFaceForwardZ(GameObject inst, string objName)
        {
            Transform[] bones = inst.GetComponentsInChildren<Transform>(true);
            Transform headBone = null;
            Transform tailBone = null;

            foreach (Transform t in bones)
            {
                string low = t.name.ToLowerInvariant();
                if (headBone == null && (low.Contains("head") || low.Contains("trunk1") || low.Contains("snout") || low.Contains("jaw")))
                {
                    headBone = t;
                }
                if (tailBone == null && (low.Contains("tail") || low.Contains("pelvis")))
                {
                    tailBone = t;
                }
            }

            if (headBone == null) return 0f;

            Vector3 refPos = (tailBone != null) ? tailBone.position : CalculateCombinedBounds(inst).center;
            Vector3 fwd = headBone.position - refPos;
            fwd.y = 0f;

            if (fwd.sqrMagnitude < 0.0001f) return 0f;

            // Angulo exacto respecto a +Z (Vector3.forward) sin redondear a 90 grados,
            // asi corrige incluso modelos exportados en diagonal (como gorilla.glb a -48.6 grados)
            float signedAngle = Vector3.SignedAngle(fwd.normalized, Vector3.forward, Vector3.up);
            inst.transform.localRotation = Quaternion.Euler(0f, signedAngle, 0f);
            return signedAngle;
        }

        private static void WireGlbAnimations(GameObject inst, CartoonAnimalAnimator caa, string glbPath, string objName, int laneIdx)
        {
            Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(glbPath);
            List<AnimationClip> clips = new List<AnimationClip>();
            if (allAssets != null)
            {
                foreach (Object a in allAssets)
                {
                    if (a is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                    {
                        clips.Add(clip);
                    }
                }
            }

            if (clips.Count == 0)
            {
                Debug.LogWarning($"[AnimalSlideCircuitSceneBuilder] {objName} ({glbPath}) no contiene AnimationClips importados.");
                return;
            }

            string prefIdle, prefWalk, prefRun, prefJump, prefTalk, prefDance, prefSlide;
            switch (laneIdx)
            {
                case 0: // gorilla.glb (sin gorillaattack al saltar/cruzar la alberca)
                    prefIdle  = "gorillaidle";
                    prefWalk  = "gorillarun";
                    prefRun   = "gorillarun";
                    prefJump  = "gorillarun";
                    prefTalk  = "gorillastomp";
                    prefDance = "gorillastomp";
                    prefSlide = "gorillaidle";
                    break;
                case 1: // african_bush_elephant.glb
                    prefIdle  = "Stand_00";
                    prefWalk  = "Loco_WalkSlow";
                    prefRun   = "Loco_Run";
                    prefJump  = "Loco_Run";
                    prefTalk  = "Roar";
                    prefDance = "Roar";
                    prefSlide = "Stand_01";
                    break;
                case 2: // lion.glb (sin animacion de salto al llegar/bajar el tobogan)
                    prefIdle  = "Idle";
                    prefWalk  = "Walk";
                    prefRun   = "Runing";
                    prefJump  = "Jumping";
                    prefTalk  = "Roarning";
                    prefDance = "Roarning";
                    prefSlide = "Idle";
                    break;
                case 3: // african_buffalo.glb
                    prefIdle  = "Idle";
                    prefWalk  = "Walk";
                    prefRun   = "Run";
                    prefJump  = "Run";
                    prefTalk  = "Attack";
                    prefDance = "Attack";
                    prefSlide = "Idle";
                    break;
                default: // white_rrhinoceros.glb
                    prefIdle  = "Idle";
                    prefWalk  = "Walk";
                    prefRun   = "Run";
                    prefJump  = "Run";
                    prefTalk  = "Attack Head Right";
                    prefDance = "Attack Head Right";
                    prefSlide = "Idle";
                    break;
            }

            AnimationClip cIdle  = MatchClip(clips, prefIdle,  new[] { "idle", "stand_00", "stand" }, clips[0]);
            AnimationClip cWalk  = MatchClip(clips, prefWalk,  new[] { "walkslow", "walk", "run" }, cIdle);
            AnimationClip cRun   = MatchClip(clips, prefRun,   new[] { "runing", "loco_run", "run", "sprint" }, cWalk);
            AnimationClip cJump  = MatchClip(clips, prefJump,  new[] { "jump", "run", "walk" }, cRun);
            AnimationClip cTalk  = MatchClip(clips, prefTalk,  new[] { "roar", "stomp", "attack", "growl" }, cIdle);
            AnimationClip cDance = MatchClip(clips, prefDance, new[] { "stomp", "roar", "jump", "attack" }, cTalk);
            AnimationClip cSlide = MatchClip(clips, prefSlide, new[] { "jump", "stand_01", "idle" }, cIdle);

            caa.clipIdle  = cIdle.name;
            caa.clipWalk  = cWalk.name;
            caa.clipRun   = cRun.name;
            caa.clipJump  = cJump.name;
            caa.clipTalk  = cTalk.name;
            caa.clipDance = cDance.name;
            caa.clipSlide = cSlide.name;

            if (cIdle.legacy)
            {
                Animation legacyAnim = inst.GetComponentInChildren<Animation>(true);
                if (legacyAnim == null) legacyAnim = inst.AddComponent<Animation>();
                legacyAnim.playAutomatically = false;
                legacyAnim.cullingType = AnimationCullingType.AlwaysAnimate;

                foreach (AnimationClip clip in clips)
                {
                    if (clip.legacy && legacyAnim.GetClip(clip.name) == null)
                    {
                        legacyAnim.AddClip(clip, clip.name);
                    }
                }
                legacyAnim.clip = cIdle;
                Debug.Log($"[AnimalSlideCircuitSceneBuilder] {objName}: {clips.Count} clips Legacy conectados (Idle={cIdle.name}, Walk={cWalk.name}, Run={cRun.name}, Dance={cDance.name}).");
            }
            else
            {
                string controllerPath = $"{AnimFolder}/AC_{objName}.controller";
                if (File.Exists(controllerPath)) AssetDatabase.DeleteAsset(controllerPath);

                AnimatorController ac = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
                AnimatorStateMachine sm = ac.layers[0].stateMachine;

                AddLoopingState(sm, "Idle",  cIdle,  isDefault: true);
                AddLoopingState(sm, "Walk",  cWalk,  isDefault: false);
                AddLoopingState(sm, "Run",   cRun,   isDefault: false);
                AddLoopingState(sm, "Jump",  cJump,  isDefault: false);
                AddLoopingState(sm, "Talk",  cTalk,  isDefault: false);
                AddLoopingState(sm, "Dance", cDance, isDefault: false);
                AddLoopingState(sm, "Slide", cSlide, isDefault: false);

                EditorUtility.SetDirty(ac);

                Animator animator = inst.GetComponentInChildren<Animator>(true);
                if (animator == null) animator = inst.AddComponent<Animator>();
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.runtimeAnimatorController = ac;

                Debug.Log($"[AnimalSlideCircuitSceneBuilder] {objName}: AnimatorController Mecanim creado con {clips.Count} clips (Idle={cIdle.name}, Walk={cWalk.name}, Run={cRun.name}, Dance={cDance.name}).");
            }
        }

        private static void AddLoopingState(AnimatorStateMachine sm, string stateName, AnimationClip clip, bool isDefault)
        {
            AnimatorState st = sm.AddState(stateName);
            st.motion = clip;
            if (isDefault) sm.defaultState = st;
        }

        private static AnimationClip MatchClip(List<AnimationClip> clips, string exactName, string[] keywords, AnimationClip fallback)
        {
            if (!string.IsNullOrEmpty(exactName))
            {
                foreach (AnimationClip c in clips)
                {
                    if (string.Equals(c.name, exactName, System.StringComparison.OrdinalIgnoreCase)) return c;
                }
            }
            foreach (string kw in keywords)
            {
                foreach (AnimationClip c in clips)
                {
                    string low = c.name.ToLowerInvariant();
                    if (low.Contains("death") || low.Contains("die") || low.Contains("back")) continue;
                    if (low.Contains(kw)) return c;
                }
            }
            return fallback;
        }

        private static void BuildBackgroundScenery(Transform parent, Material hillGrassMat, Material rockMat)
        {
            GameObject bg = new GameObject("Paisaje_Fondo");
            bg.transform.SetParent(parent, false);

            // Colinas verdes suaves rodeando toda la pista de 195 m (alejadas para nunca tapar camaras)
            Vector3[] hillPositions =
            {
                new Vector3(-86f, -7.0f, -26f),
                new Vector3(86f, -7.0f, -26f),
                new Vector3(0f, -8.5f, -76f),
                new Vector3(-92f, -7.0f, 35f),
                new Vector3(92f, -7.0f, 35f),
                new Vector3(-90f, -7.0f, 95f),
                new Vector3(90f, -7.0f, 95f),
                new Vector3(-88f, -7.0f, 155f),
                new Vector3(88f, -7.0f, 155f)
            };
            Vector3[] hillScales =
            {
                new Vector3(70f, 26f, 70f),
                new Vector3(70f, 26f, 70f),
                new Vector3(140f, 36f, 60f),
                new Vector3(68f, 24f, 68f),
                new Vector3(68f, 24f, 68f),
                new Vector3(66f, 24f, 66f),
                new Vector3(66f, 24f, 66f),
                new Vector3(64f, 22f, 64f),
                new Vector3(64f, 22f, 64f)
            };

            for (int i = 0; i < hillPositions.Length; i++)
            {
                GameObject hill = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                hill.name = $"Colina_{i + 1}";
                hill.transform.SetParent(bg.transform, false);
                hill.transform.position = hillPositions[i];
                hill.transform.localScale = hillScales[i];
                hill.GetComponent<Renderer>().sharedMaterial = hillGrassMat;
                Object.DestroyImmediate(hill.GetComponent<Collider>());
            }

            // Arboles 3D reales del usuario en Assets/objets/maple_tree.glb (alejados en |x| >= 56 para no tapar camaras)
            GameObject maplePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/objets/maple_tree.glb");
            Material trunkMat = CreateColorMat("Mat_SC_TreeTrunk", new Color(0.52f, 0.30f, 0.14f), 0.10f);
            Material leafMat  = CreateColorMat("Mat_SC_TreeLeaf", new Color(0.16f, 0.66f, 0.18f), 0.12f);
            Material fruitMat = CreateColorMat("Mat_SC_TreeFruit", new Color(0.98f, 0.34f, 0.08f), 0.28f);

            Vector3[] treeSpots =
            {
                new Vector3(-56f, 0f, -18f),
                new Vector3(-62f, 0f, 20f),
                new Vector3(-58f, 0f, 62f),
                new Vector3(-60f, 0f, 105f),
                new Vector3(-58f, 0f, 148f),
                new Vector3(-56f, 0f, 182f),
                new Vector3(56f, 0f, -18f),
                new Vector3(62f, 0f, 20f),
                new Vector3(58f, 0f, 62f),
                new Vector3(60f, 0f, 105f),
                new Vector3(58f, 0f, 148f),
                new Vector3(56f, 0f, 182f),
                new Vector3(-32f, 3.5f, -48f),
                new Vector3(32f, 3.5f, -48f),
                new Vector3(0f, 4.5f, -52f)
            };

            for (int i = 0; i < treeSpots.Length; i++)
            {
                if (maplePrefab != null)
                {
                    GameObject treeHolder = new GameObject($"Arbol_Maple_{i + 1}");
                    treeHolder.transform.SetParent(bg.transform, false);
                    treeHolder.transform.position = treeSpots[i];
                    treeHolder.transform.rotation = Quaternion.Euler(0f, i * 47f, 0f);

                    GameObject upFix = new GameObject("UpFix");
                    upFix.transform.SetParent(treeHolder.transform, false);
                    upFix.transform.localPosition = Vector3.zero;
                    upFix.transform.localRotation = Quaternion.identity;

                    GameObject tree = (GameObject)PrefabUtility.InstantiatePrefab(maplePrefab);
                    tree.transform.SetParent(upFix.transform, false);
                    tree.transform.localPosition = Vector3.zero;
                    // IMPORTANTE: NO sobreescribimos tree.transform.localRotation para conservar el eje Y-up de glTFast

                    // Ocultar la placa cuadrada de pasto (grass) y tierra (Groundcover_Wood_Mix) de maple_tree.glb
                    Vector3 barkSum = Vector3.zero; int barkCount = 0;
                    Vector3 leafSum = Vector3.zero; int leafCount = 0;
                    foreach (Renderer r in tree.GetComponentsInChildren<Renderer>(true))
                    {
                        string matName = r.sharedMaterial != null ? r.sharedMaterial.name.ToLowerInvariant() : "";
                        if (matName.Contains("grass") || matName.Contains("groundcover"))
                        {
                            r.enabled = false;
                            r.gameObject.SetActive(false);
                            continue;
                        }
                        if (matName.Contains("bark")) { barkSum += r.bounds.center; barkCount++; }
                        else if (matName.Contains("leaf")) { leafSum += r.bounds.center; leafCount++; }
                    }

                    // Verificacion matematica: asegurar que la copa (hojas) quede SIEMPRE arriba (+Y) del tronco
                    if (barkCount > 0 && leafCount > 0)
                    {
                        Vector3 treeUp = (leafSum / leafCount) - (barkSum / barkCount);
                        if (treeUp.sqrMagnitude > 0.01f && Vector3.Dot(treeUp.normalized, Vector3.up) < 0.85f)
                        {
                            upFix.transform.rotation = Quaternion.FromToRotation(treeUp.normalized, Vector3.up) * upFix.transform.rotation;
                        }
                    }

                    Bounds tb = CalculateActiveBounds(treeHolder);
                    if (tb.size.y > 0.001f)
                    {
                        float targetH = 11.5f + (i % 3) * 1.8f;
                        treeHolder.transform.localScale = Vector3.one * (targetH / tb.size.y);
                        Bounds tb2 = CalculateActiveBounds(treeHolder);
                        treeHolder.transform.position += new Vector3(0f, treeSpots[i].y - tb2.min.y, 0f);
                    }
                }
                else
                {
                    BuildCartoonFruitTree(bg.transform, $"Arbol_Frutal_{i + 1}", treeSpots[i], trunkMat, leafMat, fruitMat);
                }
            }

            // Grupos de rocas grises estilizadas a ambos lados (alejadas en |x| >= 48 para no obstruir camaras)
            Vector3[] rockClusters =
            {
                new Vector3(-48f, 0f, 16f),
                new Vector3(-50f, 0f, 68f),
                new Vector3(-48f, 0f, 126f),
                new Vector3(-50f, 0f, 165f),
                new Vector3(48f, 0f, 16f),
                new Vector3(50f, 0f, 68f),
                new Vector3(48f, 0f, 126f),
                new Vector3(50f, 0f, 165f)
            };
            for (int r = 0; r < rockClusters.Length; r++)
            {
                GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name = $"Roca_{r + 1}";
                rock.transform.SetParent(bg.transform, false);
                rock.transform.position = rockClusters[r] + new Vector3(0f, 1.8f, 0f);
                rock.transform.localScale = new Vector3(5.8f, 4.0f, 5.0f);
                rock.GetComponent<Renderer>().sharedMaterial = rockMat;
                Object.DestroyImmediate(rock.GetComponent<Collider>());
            }
        }

        private static void BuildCartoonFruitTree(Transform parent, string name, Vector3 pos, Material trunkMat, Material leafMat, Material fruitMat)
        {
            GameObject tree = new GameObject(name);
            tree.transform.SetParent(parent, false);
            tree.transform.position = pos;

            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Tronco";
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            trunk.transform.localScale = new Vector3(1.1f, 2.2f, 1.1f);
            trunk.GetComponent<Renderer>().sharedMaterial = trunkMat;
            Object.DestroyImmediate(trunk.GetComponent<Collider>());

            Vector3[] crownOffsets =
            {
                new Vector3(0f, 5.4f, 0f),
                new Vector3(-1.5f, 4.6f, 0.8f),
                new Vector3(1.5f, 4.6f, -0.7f),
                new Vector3(0.4f, 4.8f, 1.4f),
                new Vector3(-0.6f, 4.8f, -1.4f)
            };
            for (int c = 0; c < crownOffsets.Length; c++)
            {
                GameObject puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                puff.name = $"Copa_{c}";
                puff.transform.SetParent(tree.transform, false);
                puff.transform.localPosition = crownOffsets[c];
                puff.transform.localScale = Vector3.one * (c == 0 ? 3.8f : 2.9f);
                puff.GetComponent<Renderer>().sharedMaterial = leafMat;
                Object.DestroyImmediate(puff.GetComponent<Collider>());
            }

            Vector3[] fruitOffsets =
            {
                new Vector3(1.8f, 4.9f, 1.2f),
                new Vector3(-1.9f, 5.1f, 1.1f),
                new Vector3(0.2f, 6.2f, 1.6f),
                new Vector3(1.5f, 5.6f, -1.3f),
                new Vector3(-1.4f, 4.3f, -1.5f)
            };
            for (int f = 0; f < fruitOffsets.Length; f++)
            {
                GameObject fruit = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                fruit.name = $"Fruta_{f}";
                fruit.transform.SetParent(tree.transform, false);
                fruit.transform.localPosition = fruitOffsets[f];
                fruit.transform.localScale = Vector3.one * 0.72f;
                fruit.GetComponent<Renderer>().sharedMaterial = fruitMat;
                Object.DestroyImmediate(fruit.GetComponent<Collider>());
            }
        }

        private static void BuildSmilingSun(Transform parent)
        {
            GameObject sun = new GameObject("Sol_Cartoon_Sonriente");
            sun.transform.SetParent(parent, false);
            sun.transform.position = new Vector3(-28f, 22f, -22f);

            Material sunYellow = CreateEmissiveMat("Mat_SC_SunYellow", new Color(1.0f, 0.86f, 0.14f), new Color(0.95f, 0.72f, 0.05f) * 0.35f, 0.2f);
            Material sunOrange = CreateColorMat("Mat_SC_SunRayOrange", new Color(1.0f, 0.56f, 0.08f), 0.2f);
            Material eyeBlack  = CreateColorMat("Mat_SC_SunEyeBlack", new Color(0.08f, 0.08f, 0.10f), 0.3f);

            GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            core.name = "Centro_Sol";
            core.transform.SetParent(sun.transform, false);
            core.transform.localScale = new Vector3(6.2f, 6.2f, 2.5f);
            core.GetComponent<Renderer>().sharedMaterial = sunYellow;
            Object.DestroyImmediate(core.GetComponent<Collider>());

            for (int i = 0; i < 10; i++)
            {
                float ang = i * 36f * Mathf.Deg2Rad;
                GameObject ray = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                ray.name = $"Rayo_{i + 1}";
                ray.transform.SetParent(sun.transform, false);
                ray.transform.localPosition = new Vector3(Mathf.Cos(ang) * 3.7f, Mathf.Sin(ang) * 3.7f, -0.3f);
                ray.transform.localScale = new Vector3(1.8f, 1.8f, 0.8f);
                ray.GetComponent<Renderer>().sharedMaterial = sunOrange;
                Object.DestroyImmediate(ray.GetComponent<Collider>());
            }

            for (int e = -1; e <= 1; e += 2)
            {
                GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                eye.name = e < 0 ? "Ojo_Izq" : "Ojo_Der";
                eye.transform.SetParent(sun.transform, false);
                eye.transform.localPosition = new Vector3(e * 1.1f, 0.5f, 1.25f);
                eye.transform.localScale = new Vector3(0.65f, 0.82f, 0.4f);
                eye.GetComponent<Renderer>().sharedMaterial = eyeBlack;
                Object.DestroyImmediate(eye.GetComponent<Collider>());
            }
        }

        private static ParticleSystem CreateBurstParticles(Transform parent, string name, Vector3 localPos, Color color, int count)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 1.0f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.95f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(4.5f, 9.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.32f, 0.62f);
            main.startColor = color;
            main.gravityModifier = 1.6f;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 1.2f;

            ParticleSystemRenderer psr = go.GetComponent<ParticleSystemRenderer>();
            Shader s = (GraphicsSettings.currentRenderPipeline != null)
                ? (Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit"))
                : Shader.Find("Particles/Standard Unlit");
            if (s != null)
            {
                Material m = new Material(s);
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
                if (m.HasProperty("_Color")) m.SetColor("_Color", color);
                psr.sharedMaterial = m;
            }

            return ps;
        }

        private static void SetupLightingAndSky()
        {
            Shader skyShader = Shader.Find("Video01/StylizedGradientSky");
            if (skyShader != null)
            {
                string skyPath = $"{MatFolder}/Mat_SC_Sky.mat";
                Material skyMat = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
                if (skyMat == null)
                {
                    skyMat = new Material(skyShader);
                    AssetDatabase.CreateAsset(skyMat, skyPath);
                }
                skyMat.SetColor("_TopColor", new Color(0.14f, 0.58f, 0.98f));
                skyMat.SetColor("_HorizonColor", new Color(0.64f, 0.88f, 1.00f));
                skyMat.SetColor("_BottomColor", new Color(0.76f, 0.94f, 1.00f));
                EditorUtility.SetDirty(skyMat);
                RenderSettings.skybox = skyMat;
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.68f, 0.86f, 1.00f);
            RenderSettings.ambientEquatorColor = new Color(0.74f, 0.84f, 0.80f);
            RenderSettings.ambientGroundColor = new Color(0.42f, 0.58f, 0.34f);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.62f, 0.88f, 1.00f);
            RenderSettings.fogStartDistance = 120f;
            RenderSettings.fogEndDistance = 320f;

            Light sun = Object.FindAnyObjectByType<Light>();
            if (sun != null)
            {
                sun.intensity = 1.08f;
                sun.color = new Color(1.00f, 0.97f, 0.90f);
                sun.shadows = LightShadows.Soft;
                sun.transform.rotation = Quaternion.Euler(46f, -32f, 0f);
            }
        }

        private static Material CreateAnimatedBlueWaterMat(string name)
        {
            string p = $"{MatFolder}/{name}.mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(p);
            bool hasUrp = GraphicsSettings.currentRenderPipeline != null;
            Shader s = hasUrp
                ? (Shader.Find("Video01/StylizedPinkWater_URP") ?? Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"))
                : Shader.Find("Standard");

            if (m == null)
            {
                m = new Material(s);
                AssetDatabase.CreateAsset(m, p);
            }
            else if (s != null)
            {
                m.shader = s;
            }

            if (hasUrp && s != null && s.name == "Video01/StylizedPinkWater_URP")
            {
                m.SetColor("_ShallowColor", new Color(0.24f, 0.56f, 1.00f, 1f));
                m.SetColor("_DeepColor", new Color(0.06f, 0.24f, 0.88f, 1f));
                m.SetColor("_FoamColor", new Color(0.86f, 0.95f, 1.00f, 1f));
                m.SetFloat("_WaveSpeed", 2.2f);
                m.SetFloat("_WaveScale", 0.95f);
                m.SetFloat("_WaveHeight", 0.06f);
            }
            else
            {
                Texture2D oceanTex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_MVK_Ocean.png");
                ApplySurfaceColor(m, new Color(0.16f, 0.52f, 1.00f, 1f), 0.60f);
                if (oceanTex != null)
                {
                    if (m.HasProperty("_MainTex")) { m.SetTexture("_MainTex", oceanTex); m.SetTextureScale("_MainTex", new Vector2(2f, 4.5f)); }
                    if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", oceanTex); m.SetTextureScale("_BaseMap", new Vector2(2f, 4.5f)); }
                }
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Bounds CalculateCombinedBounds(GameObject go)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            return b;
        }

        private static GameObject CreateCube(string name, Vector3 pos, Vector3 scale, Material mat, bool keepCol)
        {
            GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name;
            g.transform.position = pos;
            g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = mat;
            if (!keepCol) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        private static GameObject CreateChildCube(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.localPosition = localPos;
            g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        private static Material CreateTexMat(string name, string texPath, Color tint, float smooth, Vector2 tiling, bool matteNoSpecular = false)
        {
            Material m = LoadOrCreateLitMat(name);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            ApplySurfaceColor(m, tint, smooth, matteNoSpecular);
            if (tex != null)
            {
                if (m.HasProperty("_MainTex")) { m.SetTexture("_MainTex", tex); m.SetTextureScale("_MainTex", tiling); }
                if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", tex); m.SetTextureScale("_BaseMap", tiling); }
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material CreateColorMat(string name, Color col, float smooth)
        {
            Material m = LoadOrCreateLitMat(name);
            ApplySurfaceColor(m, col, smooth, smooth <= 0.12f);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material CreateEmissiveMat(string name, Color col, Color emission, float smooth)
        {
            Material m = LoadOrCreateLitMat(name);
            ApplySurfaceColor(m, col, smooth, false);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static void ApplySurfaceColor(Material m, Color col, float smooth, bool matteNoSpecular = false)
        {
            if (m.HasProperty("_Color")) m.SetColor("_Color", col);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);

            if (matteNoSpecular)
            {
                if (m.HasProperty("_SpecularHighlights")) m.SetFloat("_SpecularHighlights", 0f);
                if (m.HasProperty("_GlossyReflections")) m.SetFloat("_GlossyReflections", 0f);
                m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
                m.EnableKeyword("_GLOSSYREFLECTIONS_OFF");
            }
            else
            {
                if (m.HasProperty("_SpecularHighlights")) m.SetFloat("_SpecularHighlights", 1f);
                if (m.HasProperty("_GlossyReflections")) m.SetFloat("_GlossyReflections", 1f);
                m.DisableKeyword("_SPECULARHIGHLIGHTS_OFF");
                m.DisableKeyword("_GLOSSYREFLECTIONS_OFF");
            }
        }

        private static void GenerateNaturalTextures()
        {
            CreateNaturalGrassTexture($"{TexFolder}/Tex_SC_NaturalGrass.png");
            CreateYellowHayTexture($"{TexFolder}/Tex_SC_YellowHay.png");
            CreatePaintedPlasterTexture($"{TexFolder}/Tex_SC_PaintedPlaster.png");
            CreateRockNoiseTexture($"{TexFolder}/Tex_SC_RockNoise.png");
            AssetDatabase.Refresh();
        }

        private static void CreateNaturalGrassTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color deepGreen = new Color(0.18f, 0.56f, 0.14f);
            Color midGreen  = new Color(0.32f, 0.74f, 0.18f);
            Color sunGreen  = new Color(0.50f, 0.84f, 0.22f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float patch = Mathf.PerlinNoise(x * 0.045f, y * 0.045f);
                    float blade = Mathf.PerlinNoise(x * 0.42f + 11.3f, y * 0.16f + 4.7f);
                    float fine  = Mathf.PerlinNoise(x * 0.85f + 29.1f, y * 0.85f + 17.2f);
                    Color c = Color.Lerp(deepGreen, midGreen, patch * 0.7f + blade * 0.3f);
                    if (blade > 0.62f) c = Color.Lerp(c, sunGreen, (blade - 0.62f) * 1.4f);
                    c *= (0.90f + fine * 0.20f);
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void CreateYellowHayTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color darkGold   = new Color(0.76f, 0.58f, 0.06f);
            Color brightGold = new Color(0.98f, 0.86f, 0.12f);
            Color lightStraw = new Color(1.00f, 0.96f, 0.48f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // Fibras verticales/curvas tipo monticulo de heno amarillo (fiel a v1.mp4)
                    float wave = Mathf.Sin(y * 0.08f) * 3.5f;
                    float strand = Mathf.PerlinNoise((x + wave) * 0.35f, y * 0.045f);
                    float detail = Mathf.PerlinNoise((x - wave) * 0.75f + 19f, y * 0.12f);
                    Color c = Color.Lerp(darkGold, brightGold, strand);
                    if (detail > 0.60f) c = Color.Lerp(c, lightStraw, (detail - 0.60f) * 1.8f);
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void CreatePaintedPlasterTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n1 = Mathf.PerlinNoise(x * 0.08f, y * 0.08f);
                    float n2 = Mathf.PerlinNoise(x * 0.35f + 7.1f, y * 0.35f + 3.4f);
                    float v = 0.88f + n1 * 0.08f + n2 * 0.06f;
                    tex.SetPixel(x, y, new Color(v, v, v, 1f));
                }
            }
            SavePng(tex, path);
        }

        private static void CreateRockNoiseTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color darkStone  = new Color(0.36f, 0.38f, 0.41f);
            Color midStone   = new Color(0.56f, 0.58f, 0.60f);
            Color lightStone = new Color(0.72f, 0.74f, 0.76f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n1 = Mathf.PerlinNoise(x * 0.06f, y * 0.06f);
                    float n2 = Mathf.PerlinNoise(x * 0.22f + 13f, y * 0.22f + 5f);
                    float crack = Mathf.Abs(Mathf.PerlinNoise(x * 0.12f + 41f, y * 0.12f) - 0.5f);
                    Color c = Color.Lerp(darkStone, midStone, n1);
                    if (n2 > 0.62f) c = Color.Lerp(c, lightStone, (n2 - 0.62f) * 1.4f);
                    if (crack < 0.035f) c *= 0.72f;
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void SavePng(Texture2D tex, string path)
        {
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        }

        private static Material LoadOrCreateLitMat(string name)
        {
            string p = $"{MatFolder}/{name}.mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(p);
            bool hasUrp = GraphicsSettings.currentRenderPipeline != null;
            Shader s = hasUrp
                ? (Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"))
                : Shader.Find("Standard");

            if (m == null)
            {
                m = new Material(s);
                AssetDatabase.CreateAsset(m, p);
            }
            else if (s != null && m.shader != s)
            {
                m.shader = s;
            }
            return m;
        }

        private static void EnsureFolder(string p)
        {
            if (!Directory.Exists(p)) Directory.CreateDirectory(p);
        }
    }
}
#endif
