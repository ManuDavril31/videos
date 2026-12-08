#if UNITY_EDITOR
using System.IO;
using UnityEditor;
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
    /// Construye la escena "Episodio_RescateColores_MrZoo.unity" (16:9, ~6 min) fiel al estilo del video
    /// de referencia (iJWr3PUz94E): 5 Escaleras + Cajas de Regalo, 5 Patos Gigantes + Muro de Ladrillos,
    /// Puente de 5 Carriles + Triciclos + Cubos de Pelotas + Islas de Hongos, 5 Toboganes + 5 Piscinas de Color
    /// y 5 Jaulas de Dos Colores con Barrotes, Conos de Trafico, Botones de Suelo y 10 animales reales.
    /// </summary>
    public static class ColorRescueZooSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Episodio_RescateColores_MrZoo.unity";
        private const string MatFolder = "Assets/_Project/Materials/ColorRescueZoo";
        private const string ModelsFolder = "Assets/_Project/Models/Characters";
        private const string SettingsFolder = "Assets/_Project/Settings";

        private static readonly float[] LanesX = { -11.2f, -5.6f, 0f, 5.6f, 11.2f };

        [MenuItem("Video 01/Pelicula Larga: Rescate de Colores (Estilo Mr Zoo TV)/1. Construir Escena (16:9)")]
        public static void BuildScene()
        {
            MoneyVsKnowledgeTextures.GenerateAll();
            Video01ProceduralTextures.GenerateAllTextures();
            EnsureFolder(MatFolder);
            EnsureFolder("Assets/_Project/Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            SetupLightingAndSky();

            // Materiales base con smoothness controlado (sin brillo blanco quemado)
            Material waterMat  = CreateTexMat("Mat_Zoo_Water", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_MVK_Ocean.png", new Color(0.24f, 0.86f, 0.96f), 0.45f, new Vector2(45f, 95f));
            Material tilesMat  = LoadOrColorMat("Assets/_Project/Materials/Environment/Mat_BaldosasBlancas.mat", Color.white, 0.22f);
            Material hexFloor  = CreateTexMat("Mat_Zoo_HexFloor", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_Zoo_HexTiles.png", Color.white, 0.20f, new Vector2(14f, 24f));
            Material brickMat  = CreateTexMat("Mat_Zoo_Brick", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_Zoo_OrangeBrick.png", Color.white, 0.16f, new Vector2(10f, 1.5f));
            Material hillGrass = CreateTexMat("Mat_Zoo_HillGrass", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_MVK_BrightGrass.png", Color.white, 0.12f, new Vector2(10f, 10f));
            Material pineMat   = CreateColorMat("Mat_Zoo_PineGreen", new Color(0.10f, 0.54f, 0.16f), 0.15f);
            Material trunkMat  = CreateColorMat("Mat_Zoo_TrunkBrown", new Color(0.42f, 0.24f, 0.11f), 0.12f);
            Material cloudMat  = CreateColorMat("Mat_Zoo_CloudWhite", new Color(0.96f, 0.98f, 1.00f), 0.05f);
            Material pinkCobble= CreateColorMat("Mat_Zoo_PinkPlatform", new Color(0.94f, 0.58f, 0.78f), 0.22f);
            Material beakMat   = CreateColorMat("Mat_Zoo_DuckBeak", new Color(0.96f, 0.56f, 0.06f), 0.35f);
            Material wheelMat  = CreateColorMat("Mat_Zoo_Wheel", new Color(0.14f, 0.16f, 0.20f), 0.35f);
            Material goldMat   = CreateEmissiveMat("Mat_Zoo_Gold", new Color(0.96f, 0.80f, 0.10f), new Color(0.65f, 0.48f, 0.04f) * 0.45f, 0.55f);
            Material whiteMat  = CreateColorMat("Mat_Zoo_White", new Color(0.95f, 0.95f, 0.97f), 0.22f);

            Color[] mainCols =
            {
                new Color(0.12f, 0.58f, 1.00f), // 0: Azul
                new Color(0.16f, 0.88f, 0.30f), // 1: Verde
                new Color(0.96f, 0.16f, 0.20f), // 2: Rojo
                new Color(0.98f, 0.22f, 0.78f), // 3: Magenta
                new Color(1.00f, 0.86f, 0.10f)  // 4: Amarillo
            };
            Color[] barCols =
            {
                mainCols[3], // Azul con barrotes Magenta
                mainCols[2], // Verde con barrotes Rojos
                mainCols[0], // Rojo con barrotes Azules
                mainCols[4], // Rosa/Magenta con barrotes Amarillos
                mainCols[1]  // Amarillo con barrotes Verdes
            };

            Material[] colMats = new Material[5];
            Material[] poolMats = new Material[5];
            Material[] barMats = new Material[5];
            for (int i = 0; i < 5; i++)
            {
                colMats[i]  = CreateColorMat($"Mat_Zoo_Col_{i}", mainCols[i], 0.30f);
                poolMats[i] = CreateEmissiveMat($"Mat_Zoo_Pool_{i}", mainCols[i], mainCols[i] * 0.45f, 0.58f);
                barMats[i]  = CreateColorMat($"Mat_Zoo_Bar_{i}", barCols[i], 0.32f);
            }

            // AGUA TURQUESA GLOBAL (mas larga) + ISLAS DE HONGOS DECORATIVAS A LOS LADOS
            GameObject water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "Lago_Turquesa";
            water.transform.position = new Vector3(0f, -1.6f, 110f);
            water.transform.localScale = new Vector3(58f, 1f, 82f);
            water.GetComponent<Renderer>().sharedMaterial = waterMat;
            Object.DestroyImmediate(water.GetComponent<Collider>());

            for (int m = 0; m < 10; m++)
            {
                float mx = (m % 2 == 0) ? -23f : 23f;
                float mz = 56f + m * 12f;
                CreateDecoMushroomIsland($"IslaHongo_{m + 1}", new Vector3(mx, -1.0f, mz), whiteMat, colMats[2]);
            }

            // COLINAS VERDES CON ARBOLES DE PINO A AMBOS LADOS + NUBES BLANCAS EN EL CIELO
            for (int h = 0; h < 11; h++)
            {
                float side = (h % 2 == 0) ? -46f : 46f;
                float hz = 10f + h * 24f;
                GameObject hill = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                hill.name = $"ColinaVerde_{h + 1}";
                hill.transform.position = new Vector3(side, -4.5f, hz);
                hill.transform.localScale = new Vector3(36f, 18f, 38f);
                hill.GetComponent<Renderer>().sharedMaterial = hillGrass;
                Object.DestroyImmediate(hill.GetComponent<Collider>());

                // 2 Arboles de pino estilizados sobre cada colina
                CreatePineTree($"Pino_{h}_A", new Vector3(side * 0.82f, 3.2f, hz - 5f), trunkMat, pineMat);
                CreatePineTree($"Pino_{h}_B", new Vector3(side * 0.90f, 4.0f, hz + 6f), trunkMat, pineMat);
            }

            for (int c = 0; c < 10; c++)
            {
                float cx = ((c % 2 == 0) ? -1f : 1f) * (16f + (c % 3) * 14f);
                float cy = 24f + (c % 3) * 4.5f;
                float cz = 15f + c * 18f;
                GameObject cloud = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                cloud.name = $"NubeCartoon_{c + 1}";
                cloud.transform.position = new Vector3(cx, cy, cz);
                cloud.transform.localScale = new Vector3(13f, 4.8f, 8.5f);
                cloud.GetComponent<Renderer>().sharedMaterial = cloudMat;
                Object.DestroyImmediate(cloud.GetComponent<Collider>());
            }

            // ==================== ZONA 1 y 2: PEDESTAL CAÑON + GUARDIA, PLATAFORMA, 5 ESCALERAS, CAJAS, 5 PATOS Y MURO ====================
            Transform cannonGuardRoot = CreateCannonAndYellowGuard(new Vector3(0f, 1.0f, -8.5f), colMats[2], colMats[4], wheelMat, whiteMat);

            CreateCube("Plataforma_Inicio_Blanca", new Vector3(0f, 0f, 22f), new Vector3(32f, 2f, 44f), tilesMat, false);
            CreateCube("Plataforma_Rosa_Elevada", new Vector3(0f, 3.0f, 3f), new Vector3(32f, 4f, 10f), pinkCobble, false);

            Transform[] giftLids = new Transform[5];
            Transform[] giantDucks = new Transform[5];
            Transform[] duckBeaks = new Transform[5];

            for (int i = 0; i < 5; i++)
            {
                // Escaleras de colores (Z = 8..16)
                for (int step = 0; step < 4; step++)
                {
                    CreateCube($"Escalon_{i}_{step}", new Vector3(LanesX[i], 1.3f + step * 0.85f, 15.5f - step * 1.8f), new Vector3(4.2f, 0.85f, 1.9f), colMats[i], false);
                }

                // Caja de regalo arriba en la plataforma rosa
                CreateCube($"CajaRegalo_{i + 1}", new Vector3(LanesX[i], 6.4f, 3.5f), new Vector3(2.8f, 2.8f, 2.8f), colMats[i], false);
                giftLids[i] = CreateCube($"TapaRegalo_{i + 1}", new Vector3(LanesX[i], 8.0f, 3.5f), new Vector3(3.1f, 0.5f, 3.1f), goldMat, false).transform;

                // Pato Gigante brillante frente al muro de ladrillos (Z = 34)
                giantDucks[i] = CreateGiantDuck($"PatoGigante_{i + 1}", new Vector3(LanesX[i], 1.0f, 34f), colMats[i], beakMat, out duckBeaks[i]);
            }

            // Muro de ladrillos rojo/naranja (Z = 42.5)
            CreateCube("Muro_Ladrillos", new Vector3(0f, 2.1f, 42.5f), new Vector3(32f, 2.2f, 2.2f), brickMat, false);

            // ==================== ZONA 3: 5 CARRILES DE COLORES, TRICICLOS Y CUBOS DE PELOTAS ====================
            Transform[] tricycles = new Transform[5];
            Transform[] trikeSlots = new Transform[5];
            Transform[] ballStacks = new Transform[5];

            string[] soccerMatPaths =
            {
                "Assets/_Project/Materials/Environment/Mat_Pelota_Celeste.mat",
                "Assets/_Project/Materials/Environment/Mat_Pelota_Verde.mat",
                "Assets/_Project/Materials/Environment/Mat_Pelota_Roja.mat",
                "Assets/_Project/Materials/Environment/Mat_Pelota_Magenta.mat",
                "Assets/_Project/Materials/Environment/Mat_Pelota_Amarilla.mat"
            };

            for (int i = 0; i < 5; i++)
            {
                // Puente LARGO de 5 tablones de colores sobre el agua (110m: Z = 44..154, con Collider)
                CreateCube($"CarrilPuente_{i + 1}", new Vector3(LanesX[i], 0.6f, 99f), new Vector3(4.6f, 0.8f, 110f), colMats[i], true);

                // Triciclo de color (Z = 50)
                tricycles[i] = CreateColoredTricycle($"Triciclo_{i + 1}", new Vector3(LanesX[i], 1.0f, 50f), colMats[i], wheelMat, out trikeSlots[i]);

                // Cubo 3x3 de pelotas de futbol con FISICA REAL (Rigidbody) y textura real (Z = 98)
                Material sbMat = LoadOrColorMat(soccerMatPaths[i], mainCols[i], 0.35f);
                ballStacks[i] = CreateSoccerBallCube($"CuboPelotas_{i + 1}", new Vector3(LanesX[i], 1.5f, 98f), sbMat);
            }

            // ==================== ZONA 4 y 5: ISLA HEXAGONAL, 5 TOBOGANES, 5 PISCINAS, 5 BOTONES Y 5 JAULAS ====================
            CreateCube("Isla_Rescate_Hex", new Vector3(0f, 0f, 184f), new Vector3(34f, 2f, 64f), hexFloor, false);

            Transform[] floorBtns = new Transform[5];
            Transform[] cageHinges = new Transform[5];

            for (int i = 0; i < 5; i++)
            {
                // Tobogan acanalado con bordes laterales (Z = 157..170)
                GameObject slideRoot = new GameObject($"Tobogan_{i + 1}");
                slideRoot.transform.position = new Vector3(LanesX[i], 3.2f, 163.5f);
                slideRoot.transform.rotation = Quaternion.Euler(19f, 0f, 0f);
                CreateChildCube("Base", slideRoot.transform, Vector3.zero, new Vector3(4.2f, 0.45f, 14f), colMats[i]);
                CreateChildCube("BordeL", slideRoot.transform, new Vector3(-2.0f, 0.55f, 0f), new Vector3(0.35f, 0.9f, 14f), colMats[i]);
                CreateChildCube("BordeR", slideRoot.transform, new Vector3( 2.0f, 0.55f, 0f), new Vector3(0.35f, 0.9f, 14f), colMats[i]);

                // Piscina rectangular brillante de cambio de color con bordes (Z = 175)
                CreateCube($"PiscinaColor_{i + 1}", new Vector3(LanesX[i], 1.04f, 175f), new Vector3(4.6f, 0.25f, 8.0f), poolMats[i], false);
                CreateCube($"BordePiscinaL_{i + 1}", new Vector3(LanesX[i] - 2.35f, 1.35f, 175f), new Vector3(0.35f, 0.65f, 8.4f), whiteMat, false);
                CreateCube($"BordePiscinaR_{i + 1}", new Vector3(LanesX[i] + 2.35f, 1.35f, 175f), new Vector3(0.35f, 0.65f, 8.4f), whiteMat, false);

                // Boton circular de suelo (Z = 194)
                GameObject rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                rim.name = $"BotonSuelo_{i + 1}";
                rim.transform.position = new Vector3(LanesX[i], 1.18f, 194f);
                rim.transform.localScale = new Vector3(3.4f, 0.28f, 3.4f);
                rim.GetComponent<Renderer>().sharedMaterial = colMats[i];
                Object.DestroyImmediate(rim.GetComponent<Collider>());
                floorBtns[i] = rim.transform;

                // Jaula de 2 colores con puerta de barrotes abatible y cono de trafico arriba (Z = 204)
                cageHinges[i] = CreateTwoToneBarredCage($"Jaula_{i + 1}", new Vector3(LanesX[i], 1.0f, 204f), colMats[i], barMats[i], colMats[(i + 1) % 5]);
            }

            // ==================== 5 HEROES RESCATISTAS + 5 ANIMALES ATRAPADOS (CON TEXTURA ORIGINAL!) ====================
            string[] species = { "Hiena", "Carnero", "Carnero", "Hiena", "Gorila" };
            float[] heights  = { 3.3f,    3.6f,      3.6f,      3.4f,    4.2f };

            CartoonAnimalAnimator[] heroes = new CartoonAnimalAnimator[5];
            CartoonAnimalAnimator[] trapped = new CartoonAnimalAnimator[5];
            for (int i = 0; i < 5; i++)
            {
                bool isGorila = species[i] == "Gorila";
                heroes[i]  = SpawnAnimalWithOriginalTexture(species[i], $"Heroe_{i + 1}_{species[i]}",    new Vector3(LanesX[i], 1.0f, 25f), heights[i], isGorila);
                trapped[i] = SpawnAnimalWithOriginalTexture(species[i], $"Atrapado_{i + 1}_{species[i]}", new Vector3(LanesX[i], 1.0f, 204f), heights[i], isGorila);
                trapped[i].transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            }

            // CAMARA INTELIGENTE + BANCO DE AUDIO + DIRECTOR
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            cam.fieldOfView = 50f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.32f, 0.68f, 1.00f);
            SmartCinematicCamera smartCam = cam.gameObject.GetComponent<SmartCinematicCamera>() ?? cam.gameObject.AddComponent<SmartCinematicCamera>();

            GameObject dirGo = new GameObject("_ColorRescueZooDirector");
            CartoonAudioBank audioBank = dirGo.AddComponent<CartoonAudioBank>();
            ColorPopupBannerUI popupUi = dirGo.AddComponent<ColorPopupBannerUI>();
            ColorRescueZooDirector dir = dirGo.AddComponent<ColorRescueZooDirector>();
            dir.heroAnimals = heroes;
            dir.trappedAnimals = trapped;
            dir.cannonGuardStation = cannonGuardRoot;
            dir.giftLids = giftLids;
            dir.giantDucks = giantDucks;
            dir.duckBeakSlots = duckBeaks;
            dir.tricycles = tricycles;
            dir.tricycleSlots = trikeSlots;
            dir.soccerBallStacks = ballStacks;
            dir.floorButtons = floorBtns;
            dir.cageDoorHinges = cageHinges;
            dir.smartCamera = smartCam;
            dir.audioBank = audioBank;
            dir.popupBanner = popupUi;

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[Rescate Colores MrZoo] Escena lista en: {ScenePath}");
        }

        // ==================== CONSTRUCTORES DE PROPS ====================
        private static Transform CreateGiantDuck(string name, Vector3 pos, Material bodyMat, Material beakMat, out Transform beakSlot)
        {
            GameObject d = new GameObject(name);
            d.transform.position = pos;

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.transform.SetParent(d.transform, false);
            body.transform.localPosition = new Vector3(0f, 2.6f, 0f);
            body.transform.localScale = new Vector3(3.8f, 3.2f, 4.8f);
            body.GetComponent<Renderer>().sharedMaterial = bodyMat;
            Object.DestroyImmediate(body.GetComponent<Collider>());

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.transform.SetParent(d.transform, false);
            head.transform.localPosition = new Vector3(0f, 5.2f, -1.6f);
            head.transform.localScale = Vector3.one * 2.6f;
            head.GetComponent<Renderer>().sharedMaterial = bodyMat;
            Object.DestroyImmediate(head.GetComponent<Collider>());

            CreateChildCube("Pico", d.transform, new Vector3(0f, 4.9f, -3.2f), new Vector3(1.5f, 0.7f, 1.8f), beakMat);

            GameObject slot = new GameObject("SlotPico");
            slot.transform.SetParent(d.transform, false);
            slot.transform.localPosition = new Vector3(0f, 4.8f, -4.1f);
            beakSlot = slot.transform;
            return d.transform;
        }

        private static Transform CreateColoredTricycle(string name, Vector3 pos, Material bodyMat, Material wheelMat, out Transform seatSlot)
        {
            GameObject t = new GameObject(name);
            t.transform.position = pos;
            CreateChildCube("Chasis", t.transform, new Vector3(0f, 0.7f, 0f), new Vector3(2.2f, 0.6f, 3.4f), bodyMat);
            CreateChildCube("Manubrio", t.transform, new Vector3(0f, 1.6f, 1.3f), new Vector3(2.0f, 0.25f, 0.25f), bodyMat);

            Vector3[] wPos = { new Vector3(0f, 0.55f, 1.4f), new Vector3(-1.2f, 0.55f, -1.2f), new Vector3(1.2f, 0.55f, -1.2f) };
            for (int i = 0; i < 3; i++)
            {
                GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                w.transform.SetParent(t.transform, false);
                w.transform.localPosition = wPos[i];
                w.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                w.transform.localScale = new Vector3(1.1f, 0.28f, 1.1f);
                w.GetComponent<Renderer>().sharedMaterial = wheelMat;
                Object.DestroyImmediate(w.GetComponent<Collider>());
            }

            GameObject slot = new GameObject("Asiento_Triciclo");
            slot.transform.SetParent(t.transform, false);
            slot.transform.localPosition = new Vector3(0f, 1.05f, -0.2f);
            seatSlot = slot.transform;
            return t.transform;
        }

        private static Transform CreateCannonAndYellowGuard(Vector3 pos, Material redMat, Material yellowMat, Material blackMat, Material whiteMat)
        {
            GameObject root = new GameObject("Estacion_Canon_GuardiaAmarillo");
            root.transform.position = pos;

            // Pedestal cilindrico rayado (rojo/blanco)
            for (int i = 0; i < 4; i++)
            {
                GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ring.transform.SetParent(root.transform, false);
                ring.transform.localPosition = new Vector3(0f, 1.0f + i * 1.4f, 0f);
                ring.transform.localScale = new Vector3(9.5f, 0.7f, 9.5f);
                ring.GetComponent<Renderer>().sharedMaterial = (i % 2 == 0) ? redMat : whiteMat;
                Object.DestroyImmediate(ring.GetComponent<Collider>());
            }

            // Canon negro con ruedas rojas encima (Y = 6.5)
            GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.name = "Canon_Tubo";
            barrel.transform.SetParent(root.transform, false);
            barrel.transform.localPosition = new Vector3(0f, 7.6f, 0.8f);
            barrel.transform.localRotation = Quaternion.Euler(78f, 0f, 0f);
            barrel.transform.localScale = new Vector3(2.4f, 3.6f, 2.4f);
            barrel.GetComponent<Renderer>().sharedMaterial = blackMat;
            Object.DestroyImmediate(barrel.GetComponent<Collider>());

            CreateChildCube("Canon_Base", root.transform, new Vector3(0f, 6.2f, 0f), new Vector3(3.6f, 1.0f, 5.2f), redMat);
            float[] wx = { -2.1f, 2.1f };
            float[] wz = { -1.6f, 1.6f };
            for (int ix = 0; ix < 2; ix++)
                for (int iz = 0; iz < 2; iz++)
                {
                    GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    w.transform.SetParent(root.transform, false);
                    w.transform.localPosition = new Vector3(wx[ix], 6.0f, wz[iz]);
                    w.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    w.transform.localScale = new Vector3(1.8f, 0.3f, 1.8f);
                    w.GetComponent<Renderer>().sharedMaterial = redMat;
                    Object.DestroyImmediate(w.GetComponent<Collider>());
                }

            // Guardia Amarillo (estilo Squid Game) sentado sobre el canon con mascara negra y triangulo blanco
            GameObject guard = new GameObject("Guardia_Amarillo");
            guard.transform.SetParent(root.transform, false);
            guard.transform.localPosition = new Vector3(0f, 8.8f, -0.5f);
            CreateChildCube("Traje_Cuerpo", guard.transform, new Vector3(0f, 1.4f, 0f), new Vector3(1.7f, 2.4f, 1.2f), yellowMat);
            CreateChildCube("BrazoL", guard.transform, new Vector3(-1.15f, 1.5f, 0.3f), new Vector3(0.55f, 1.8f, 0.55f), yellowMat);
            CreateChildCube("BrazoR", guard.transform, new Vector3( 1.15f, 1.5f, 0.3f), new Vector3(0.55f, 1.8f, 0.55f), yellowMat);
            CreateChildCube("BotaL", guard.transform, new Vector3(-0.55f, 0.2f, 0.5f), new Vector3(0.6f, 0.8f, 0.9f), blackMat);
            CreateChildCube("BotaR", guard.transform, new Vector3( 0.55f, 0.2f, 0.5f), new Vector3(0.6f, 0.8f, 0.9f), blackMat);

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.transform.SetParent(guard.transform, false);
            head.transform.localPosition = new Vector3(0f, 3.2f, 0f);
            head.transform.localScale = Vector3.one * 1.55f;
            head.GetComponent<Renderer>().sharedMaterial = blackMat;
            Object.DestroyImmediate(head.GetComponent<Collider>());
            // Simbolo blanco frontal en la mascara
            CreateChildCube("Triangulo_Mascara", guard.transform, new Vector3(0f, 3.2f, 0.75f), new Vector3(0.65f, 0.65f, 0.12f), whiteMat);

            return root.transform;
        }

        private static Transform CreateSoccerBallCube(string name, Vector3 pos, Material mat)
        {
            GameObject root = new GameObject(name);
            root.transform.position = pos;
            for (int x = -1; x <= 1; x++)
                for (int y = 0; y < 3; y++)
                    for (int z = -1; z <= 1; z++)
                    {
                        GameObject s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        s.transform.SetParent(root.transform, false);
                        s.transform.localPosition = new Vector3(x * 1.05f, y * 1.05f, z * 1.05f);
                        s.GetComponent<Renderer>().sharedMaterial = mat;
                        // Fisica real: empieza kinematic para mantenerse apilado y se suelta al chocar el triciclo
                        Rigidbody rb = s.AddComponent<Rigidbody>();
                        rb.isKinematic = true;
                        rb.mass = 0.6f;
                    }
            return root.transform;
        }

        private static Transform CreateTwoToneBarredCage(string name, Vector3 pos, Material boxMat, Material barMat, Material coneMat)
        {
            GameObject c = new GameObject(name);
            c.transform.position = pos;

            // Caja abierta al frente (Z negativo) con paredes laterales, trasera, piso y techo
            CreateChildCube("Piso", c.transform, new Vector3(0f, 0.15f, 0f), new Vector3(5.0f, 0.3f, 5.4f), boxMat);
            CreateChildCube("Techo", c.transform, new Vector3(0f, 5.6f, 0f), new Vector3(5.0f, 0.4f, 5.4f), boxMat);
            CreateChildCube("ParedL", c.transform, new Vector3(-2.4f, 2.9f, 0f), new Vector3(0.35f, 5.4f, 5.4f), boxMat);
            CreateChildCube("ParedR", c.transform, new Vector3( 2.4f, 2.9f, 0f), new Vector3(0.35f, 5.4f, 5.4f), boxMat);
            CreateChildCube("ParedFondo", c.transform, new Vector3(0f, 2.9f, 2.55f), new Vector3(5.0f, 5.4f, 0.35f), boxMat);

            // Cono de trafico encima de la jaula (como en el video de referencia!)
            GameObject cone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cone.name = "ConoTrafico";
            cone.transform.SetParent(c.transform, false);
            cone.transform.localPosition = new Vector3(0f, 6.7f, 0f);
            cone.transform.localScale = new Vector3(1.6f, 1.0f, 1.6f);
            cone.GetComponent<Renderer>().sharedMaterial = coneMat;
            Object.DestroyImmediate(cone.GetComponent<Collider>());

            // Puerta frontal con barrotes verticales y bisagra en el lado derecho (X = +2.2, Z = -2.55)
            GameObject hinge = new GameObject("PuertaBarrotes_Bisagra");
            hinge.transform.SetParent(c.transform, false);
            hinge.transform.localPosition = new Vector3(2.2f, 0.3f, -2.55f);

            CreateChildCube("MarcoTop", hinge.transform, new Vector3(-2.2f, 5.0f, 0f), new Vector3(4.5f, 0.32f, 0.28f), barMat);
            CreateChildCube("MarcoBot", hinge.transform, new Vector3(-2.2f, 0.15f, 0f), new Vector3(4.5f, 0.32f, 0.28f), barMat);
            for (int b = 0; b < 6; b++)
            {
                float bx = -0.25f - b * 0.78f;
                CreateChildCube($"Barrote_{b}", hinge.transform, new Vector3(bx, 2.6f, 0f), new Vector3(0.18f, 4.9f, 0.18f), barMat);
            }
            return hinge.transform;
        }

        private static void CreatePineTree(string name, Vector3 pos, Material trunkMat, Material leafMat)
        {
            GameObject t = new GameObject(name);
            t.transform.position = pos;
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.transform.SetParent(t.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 1.8f, 0f);
            trunk.transform.localScale = new Vector3(1.1f, 1.8f, 1.1f);
            trunk.GetComponent<Renderer>().sharedMaterial = trunkMat;
            Object.DestroyImmediate(trunk.GetComponent<Collider>());

            for (int tier = 0; tier < 3; tier++)
            {
                GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                foliage.transform.SetParent(t.transform, false);
                foliage.transform.localPosition = new Vector3(0f, 3.8f + tier * 1.9f, 0f);
                float w = 4.6f - tier * 1.15f;
                foliage.transform.localScale = new Vector3(w, 2.5f, w);
                foliage.GetComponent<Renderer>().sharedMaterial = leafMat;
                Object.DestroyImmediate(foliage.GetComponent<Collider>());
            }
        }

        private static void CreateDecoMushroomIsland(string name, Vector3 pos, Material stemMat, Material capMat)
        {
            GameObject r = new GameObject(name);
            r.transform.position = pos;
            GameObject stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stem.transform.SetParent(r.transform, false);
            stem.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            stem.transform.localScale = new Vector3(2.5f, 1.5f, 2.5f);
            stem.GetComponent<Renderer>().sharedMaterial = stemMat;
            Object.DestroyImmediate(stem.GetComponent<Collider>());

            GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            cap.transform.SetParent(r.transform, false);
            cap.transform.localPosition = new Vector3(0f, 2.8f, 0f);
            cap.transform.localScale = new Vector3(6.5f, 2.6f, 6.5f);
            cap.GetComponent<Renderer>().sharedMaterial = capMat;
            Object.DestroyImmediate(cap.GetComponent<Collider>());
        }

        private static CartoonAnimalAnimator SpawnAnimalWithOriginalTexture(string folderName, string objName, Vector3 pos, float height, bool useGorilaAnim)
        {
            GameObject root = new GameObject(objName);
            root.transform.position = pos;
            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);

            string folder = $"{ModelsFolder}/{folderName}";
            GameObject prefab = FindModel(folder);
            Texture2D albedo = FindAlbedoTexture(folder);
            Material m = CreateColorMat($"Mat_Zoo_{objName}", Color.white, 0.25f);
            if (albedo != null)
            {
                m.SetTexture("_BaseMap", albedo);
                EditorUtility.SetDirty(m);
            }

            if (prefab != null)
            {
                GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                inst.transform.SetParent(visual.transform, false);
                inst.transform.localPosition = Vector3.zero;
                NormalizeHeight(inst, height, pos.y);
                foreach (Renderer r in inst.GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = m;
                if (useGorilaAnim)
                {
                    Animator a = inst.GetComponentInChildren<Animator>();
                    if (a != null)
                    {
                        a.applyRootMotion = false;
                        RuntimeAnimatorController ac = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/_Project/Animations/Characters/AC_Gorila.controller");
                        if (ac != null) a.runtimeAnimatorController = ac;
                    }
                }
            }
            CartoonAnimalAnimator caa = root.AddComponent<CartoonAnimalAnimator>();
            caa.visualRoot = visual.transform;
            return caa;
        }

        private static Texture2D FindAlbedoTexture(string folder)
        {
            if (!Directory.Exists(folder)) return null;
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
            foreach (string g in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                string low = p.ToLowerInvariant();
                if (!low.Contains("normal") && !low.Contains("metallic") && !low.Contains("roughness") && !low.Contains("bump"))
                {
                    return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
                }
            }
            return null;
        }

        private static GameObject FindModel(string folder)
        {
            if (!Directory.Exists(folder)) return null;
            GameObject fallback = null;
            foreach (string f in Directory.GetFiles(folder, "*.*", SearchOption.AllDirectories))
            {
                string ext = Path.GetExtension(f).ToLowerInvariant();
                if (ext != ".fbx" && ext != ".glb" && ext != ".gltf") continue;
                string ap = f.Replace("\\", "/");
                int idx = ap.IndexOf("Assets/");
                if (idx >= 0) ap = ap.Substring(idx);
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(ap);
                if (go == null) continue;
                if (ap.ToLowerInvariant().Contains("animated")) return go;
                if (fallback == null) fallback = go;
            }
            return fallback;
        }

        private static void NormalizeHeight(GameObject inst, float targetH, float groundY)
        {
            Renderer[] rs = inst.GetComponentsInChildren<Renderer>(true);
            if (rs.Length == 0) return;
            Bounds b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            if (b.size.y > 0.001f) inst.transform.localScale *= (targetH / b.size.y);
            b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            inst.transform.localPosition -= new Vector3(0f, b.min.y - groundY, 0f);
        }

        private static void SetupLightingAndSky()
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.80f, 0.98f);
            RenderSettings.ambientEquatorColor = new Color(0.55f, 0.62f, 0.68f);
            RenderSettings.ambientGroundColor = new Color(0.32f, 0.36f, 0.32f);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.54f, 0.84f, 1.00f);
            RenderSettings.fogStartDistance = 120f;
            RenderSettings.fogEndDistance = 320f;

            Light sun = Object.FindAnyObjectByType<Light>();
            if (sun != null)
            {
                sun.intensity = 1.05f;
                sun.color = new Color(1.0f, 0.97f, 0.90f);
                sun.shadows = LightShadows.Soft;
                sun.transform.rotation = Quaternion.Euler(42f, -34f, 0f);
            }

#if UNITY_RENDER_PIPELINE_UNIVERSAL
            VolumeProfile prof = AssetDatabase.LoadAssetAtPath<VolumeProfile>($"{SettingsFolder}/Video01_PostProcessProfile.asset");
            if (prof != null)
            {
                GameObject v = new GameObject("_GlobalPostProcessVolume");
                Volume vol = v.AddComponent<Volume>();
                vol.isGlobal = true;
                vol.sharedProfile = prof;
            }
#endif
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

        private static Material LoadOrColorMat(string path, Color fallbackCol, float smooth)
        {
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            return CreateColorMat(Path.GetFileNameWithoutExtension(path), fallbackCol, smooth);
        }

        private static Material CreateTexMat(string name, string texPath, Color tint, float smooth, Vector2 tiling)
        {
            Material m = LoadOrCreateUrpMat(name);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            m.SetColor("_BaseColor", tint);
            m.SetFloat("_Smoothness", smooth);
            if (tex != null) { m.SetTexture("_BaseMap", tex); m.SetTextureScale("_BaseMap", tiling); }
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material CreateColorMat(string name, Color col, float smooth)
        {
            Material m = LoadOrCreateUrpMat(name);
            m.SetColor("_BaseColor", col);
            m.SetFloat("_Smoothness", smooth);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material CreateEmissiveMat(string name, Color col, Color emission, float smooth)
        {
            Material m = LoadOrCreateUrpMat(name);
            m.SetColor("_BaseColor", col);
            m.SetFloat("_Smoothness", smooth);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material LoadOrCreateUrpMat(string name)
        {
            string p = $"{MatFolder}/{name}.mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null)
            {
                Shader s = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                m = new Material(s);
                AssetDatabase.CreateAsset(m, p);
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
