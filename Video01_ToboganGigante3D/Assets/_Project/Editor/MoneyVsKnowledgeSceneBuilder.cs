#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Video01.Core;

namespace Video01.EditorTools
{
    /// <summary>
    /// Construye la escena vertical 9:16 "Short_DineroVsConocimiento.unity" inspirada en el Short viral
    /// "Money vs Knowledge" usando tus modelos 3D reales: Carnero (rojo brillante = Conocimiento)
    /// y Gorila (morado/magenta brillante = Dinero).
    /// </summary>
    public static class MoneyVsKnowledgeSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Short_DineroVsConocimiento.unity";
        private const string MatFolder = "Assets/_Project/Materials/MoneyVsKnowledge";
        private const string ModelsFolder = "Assets/_Project/Models/Characters";
        private const string SettingsFolder = "Assets/_Project/Settings";

        [MenuItem("Video 01/Short Dinero vs Conocimiento/1. Construir Escena (9:16)")]
        public static void BuildScene()
        {
            MoneyVsKnowledgeTextures.GenerateAll();
            EnsureFolder(MatFolder);
            EnsureFolder("Assets/_Project/Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            SetupLightingAndSky();

            // Materiales procedurales
            Material oceanMat   = CreateTexMat("Mat_MVK_Ocean", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_MVK_Ocean.png", Color.white, 0.55f, new Vector2(18f, 18f));
            Material dirtMat    = CreateTexMat("Mat_MVK_CliffDirt", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_MVK_CliffDirt.png", Color.white, 0.12f, new Vector2(2f, 2f));
            Material grassMat   = CreateTexMat("Mat_MVK_BrightGrass", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_MVK_BrightGrass.png", Color.white, 0.18f, new Vector2(3f, 3f));
            Material bookMat    = CreateTexMat("Mat_MVK_BookCover", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_MVK_BookCover.png", Color.white, 0.45f, Vector2.one);
            Material pageMat    = CreateColorMat("Mat_MVK_BookPages", new Color(0.96f, 0.95f, 0.90f), 0.15f);
            Material dollarMat  = CreateTexMat("Mat_MVK_DollarBill", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_MVK_DollarBill.png", Color.white, 0.25f, Vector2.one);
            Material bridgeMat  = CreateTexMat("Mat_MVK_StoneBridge", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_MVK_StoneBridge.png", Color.white, 0.22f, new Vector2(3f, 1f));
            Material boatMat    = CreateTexMat("Mat_MVK_YellowWood", $"{MoneyVsKnowledgeTextures.TexturesFolder}/Tex_MVK_YellowWood.png", Color.white, 0.35f, Vector2.one);

            Material diamondMat = CreateEmissiveMat("Mat_MVK_PinkDiamond", new Color(1.00f, 0.22f, 0.78f), new Color(0.95f, 0.16f, 0.68f) * 1.15f, 0.92f);
            Material redGlossMat = CreateColorMat("Mat_MVK_RedAnimal", new Color(0.94f, 0.14f, 0.14f), 0.65f);
            Material purpleGlossMat = CreateColorMat("Mat_MVK_PurpleAnimal", new Color(0.80f, 0.10f, 0.72f), 0.58f);

            // 1. OCEANO
            GameObject ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ocean.name = "Oceano_Azul";
            ocean.transform.position = new Vector3(0f, -1.0f, 10f);
            ocean.transform.localScale = new Vector3(30f, 1f, 30f);
            Renderer oceanRend = ocean.GetComponent<Renderer>();
            oceanRend.sharedMaterial = oceanMat;
            Object.DestroyImmediate(ocean.GetComponent<Collider>());

            // 2. ACANTILADOS IZQUIERDO (CONOCIMIENTO) Y DERECHO (DINERO) + ISLA CENTRAL BAJA
            CreateCliff("Acantilado_Izquierdo_Conocimiento", new Vector3(-8.8f, 3.5f, 0f), new Vector3(6.2f, 9.0f, 7.5f), dirtMat, grassMat);
            CreateCliff("Acantilado_Derecho_Dinero", new Vector3(8.8f, 3.5f, 0f), new Vector3(6.2f, 9.0f, 7.5f), dirtMat, grassMat);
            CreateCliff("Isla_Central_Bebes", new Vector3(0f, 0.0f, 0f), new Vector3(6.6f, 2.0f, 5.2f), dirtMat, grassMat);

            // 3. PERSONAJES REALES (CARNERO ROJO + GORILA MORADO)
            Transform parentKnowledge = SpawnTintedAnimal("Carnero", "Papa_Carnero_Rojo", new Vector3(-8.4f, 8.0f, 0.3f), 2.75f, redGlossMat, false);
            parentKnowledge.rotation = Quaternion.Euler(0f, 90f, 0f);

            Transform babyKnowledge = SpawnTintedAnimal("Carnero", "Bebe_Carnero_Rojo", new Vector3(-1.6f, 1.0f, 0f), 1.45f, redGlossMat, false);
            babyKnowledge.rotation = Quaternion.Euler(0f, -90f, 0f);

            Transform parentMoney = SpawnTintedAnimal("Gorila", "Papa_Gorila_Morado", new Vector3(8.4f, 8.0f, 0.3f), 2.95f, purpleGlossMat, true);
            parentMoney.rotation = Quaternion.Euler(0f, -90f, 0f);

            Transform babyMoney = SpawnTintedAnimal("Gorila", "Bebe_Gorila_Morado", new Vector3(1.6f, 1.0f, 0f), 1.55f, purpleGlossMat, true);
            babyMoney.rotation = Quaternion.Euler(0f, 90f, 0f);

            // 4. PILA DE 8 LIBROS AZULES "ANI MALS" (suben desde Y=1.0 hasta Y=8.0 en X=-1.6)
            const int stackCount = 8;
            float stepH = 7.0f / stackCount;
            Transform[] books = new Transform[stackCount];
            for (int i = 0; i < stackCount; i++)
            {
                float cy = 1.0f + stepH * (i + 0.5f);
                books[i] = CreateBookProp($"Libro_Conocimiento_{i + 1}", new Vector3(-1.6f, cy, 0f), new Vector3(2.3f, stepH * 0.96f, 2.8f), bookMat, pageMat);
                books[i].rotation = Quaternion.Euler(0f, (i % 2 == 0 ? 4f : -5f), 0f);
            }

            // 5. PILA DE 8 FAJOS DE BILLETES VERDES "$" (suben desde Y=1.0 hasta Y=8.0 en X=+1.6)
            Transform[] money = new Transform[stackCount];
            for (int i = 0; i < stackCount; i++)
            {
                float cy = 1.0f + stepH * (i + 0.5f);
                GameObject bill = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bill.name = $"Fajo_Dinero_{i + 1}";
                bill.transform.position = new Vector3(1.6f, cy, 0f);
                bill.transform.localScale = new Vector3(2.4f, stepH * 0.96f, 1.55f);
                bill.transform.rotation = Quaternion.Euler(0f, (i % 2 == 0 ? -4f : 5f), 0f);
                bill.GetComponent<Renderer>().sharedMaterial = dollarMat;
                Object.DestroyImmediate(bill.GetComponent<Collider>());
                money[i] = bill.transform;
            }

            // 6. MATRIZ 3x3 DE DIAMANTES ROSAS BRILLANTES (puente lado derecho: X=3.1..5.5, Y=7.7)
            Transform[] diamonds = new Transform[9];
            int dIdx = 0;
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    float dx = 3.1f + col * 1.15f;
                    float dz = (row - 1) * 1.05f;
                    GameObject gem = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    gem.name = $"Diamante_Rosa_{dIdx + 1}";
                    gem.transform.position = new Vector3(dx, 7.65f, dz);
                    gem.transform.localScale = new Vector3(0.78f, 0.78f, 0.78f);
                    gem.transform.rotation = Quaternion.Euler(45f, 35f, 45f);
                    gem.GetComponent<Renderer>().sharedMaterial = diamondMat;
                    Object.DestroyImmediate(gem.GetComponent<Collider>());
                    diamonds[dIdx++] = gem.transform;
                }
            }

            // 7. PUENTE DE PIEDRA SOLIDO (lado izquierdo: conecta pila de libros X=-1.6 con acantilado X=-5.7)
            Transform stoneBridge = CreateStoneBridge("Puente_Piedra_Conocimiento", new Vector3(-3.9f, 7.82f, 0f), bridgeMat);

            // 8. BOTE AMARILLO DE MADERA EN EL AGUA (debajo del acantilado izquierdo)
            Transform boat = CreateYellowBoat("Bote_Amarillo_Madera", new Vector3(-5.0f, -0.75f, 2.2f), boatMat);

            // 9. CAMARA VERTICAL Y DIRECTOR AUTOMATICO
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            cam.fieldOfView = 52f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.42f, 0.76f, 0.99f);
            cam.transform.position = new Vector3(0f, 9.5f, -21.5f);
            cam.transform.LookAt(new Vector3(0f, 4.5f, 0f));

            GameObject directorGo = new GameObject("_MoneyVsKnowledgeDirector");
            MoneyVsKnowledgeDirector dir = directorGo.AddComponent<MoneyVsKnowledgeDirector>();
            dir.parentKnowledge = parentKnowledge;
            dir.babyKnowledge = babyKnowledge;
            dir.parentMoney = parentMoney;
            dir.babyMoney = babyMoney;
            dir.bookStack = books;
            dir.moneyStack = money;
            dir.diamondGrid = diamonds;
            dir.stoneBridge = stoneBridge;
            dir.yellowBoat = boat;
            dir.oceanRenderer = oceanRend;
            dir.showCamera = cam;

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[Short Dinero vs Conocimiento] Escena lista en: {ScenePath}. Presiona Play o usa '2. Grabar Video MP4 (1080x1920)'.");
        }

        private static void CreateCliff(string name, Vector3 pos, Vector3 scale, Material dirtMat, Material grassMat)
        {
            GameObject root = new GameObject(name);
            root.transform.position = pos;

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Roca";
            body.transform.SetParent(root.transform, false);
            body.transform.localScale = scale;
            body.GetComponent<Renderer>().sharedMaterial = dirtMat;

            // Capa superior de pasto verde brillante
            GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cube);
            top.name = "Pasto_Superior";
            top.transform.SetParent(root.transform, false);
            top.transform.localPosition = new Vector3(0f, scale.y * 0.5f + 0.08f, 0f);
            top.transform.localScale = new Vector3(scale.x + 0.35f, 0.42f, scale.z + 0.35f);
            top.GetComponent<Renderer>().sharedMaterial = grassMat;
            Object.DestroyImmediate(top.GetComponent<Collider>());
        }

        private static Transform CreateBookProp(string name, Vector3 pos, Vector3 scale, Material coverMat, Material pageMat)
        {
            GameObject root = new GameObject(name);
            root.transform.position = pos;

            GameObject cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cover.name = "Tapa_Azul";
            cover.transform.SetParent(root.transform, false);
            cover.transform.localScale = scale;
            cover.GetComponent<Renderer>().sharedMaterial = coverMat;
            Object.DestroyImmediate(cover.GetComponent<Collider>());

            GameObject pages = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pages.name = "Paginas";
            pages.transform.SetParent(root.transform, false);
            pages.transform.localPosition = new Vector3(0.08f, 0f, 0f);
            pages.transform.localScale = new Vector3(scale.x * 0.94f, scale.y * 0.72f, scale.z * 0.94f);
            pages.GetComponent<Renderer>().sharedMaterial = pageMat;
            Object.DestroyImmediate(pages.GetComponent<Collider>());

            return root.transform;
        }

        private static Transform CreateStoneBridge(string name, Vector3 pos, Material bridgeMat)
        {
            GameObject root = new GameObject(name);
            root.transform.position = pos;

            GameObject deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
            deck.name = "Base_Piedra";
            deck.transform.SetParent(root.transform, false);
            deck.transform.localScale = new Vector3(4.6f, 0.42f, 2.5f);
            deck.GetComponent<Renderer>().sharedMaterial = bridgeMat;
            Object.DestroyImmediate(deck.GetComponent<Collider>());

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rail.name = side < 0 ? "Baranda_Frontal" : "Baranda_Trasera";
                rail.transform.SetParent(root.transform, false);
                rail.transform.localPosition = new Vector3(0f, 0.42f, side * 1.12f);
                rail.transform.localScale = new Vector3(4.6f, 0.48f, 0.24f);
                rail.GetComponent<Renderer>().sharedMaterial = bridgeMat;
                Object.DestroyImmediate(rail.GetComponent<Collider>());
            }

            return root.transform;
        }

        private static Transform CreateYellowBoat(string name, Vector3 pos, Material boatMat)
        {
            GameObject root = new GameObject(name);
            root.transform.position = pos;

            GameObject hull = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hull.name = "Casco";
            hull.transform.SetParent(root.transform, false);
            hull.transform.localScale = new Vector3(3.6f, 0.75f, 1.85f);
            hull.GetComponent<Renderer>().sharedMaterial = boatMat;
            Object.DestroyImmediate(hull.GetComponent<Collider>());

            GameObject bench = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bench.name = "Asiento";
            bench.transform.SetParent(root.transform, false);
            bench.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            bench.transform.localScale = new Vector3(0.65f, 0.16f, 1.7f);
            bench.GetComponent<Renderer>().sharedMaterial = boatMat;
            Object.DestroyImmediate(bench.GetComponent<Collider>());

            return root.transform;
        }

        private static Transform SpawnTintedAnimal(string folderName, string objectName, Vector3 pos, float targetHeight, Material tintMat, bool useGorilaAnimator)
        {
            GameObject root = new GameObject(objectName);
            root.transform.position = pos;

            string folder = $"{ModelsFolder}/{folderName}";
            GameObject prefab = FindAnyModelInFolder(folder);
            if (prefab != null)
            {
                GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                model.name = $"Modelo_{folderName}";
                model.transform.SetParent(root.transform, false);
                model.transform.localPosition = Vector3.zero;
                NormalizeHeightAndGround(model, targetHeight);

                // Aplica el color brillante saturado estilo ColorCrittersTV conservando si hay detalles o brillo
                foreach (Renderer r in model.GetComponentsInChildren<Renderer>(true))
                {
                    r.sharedMaterial = tintMat;
                }

                if (useGorilaAnimator)
                {
                    Animator anim = model.GetComponentInChildren<Animator>();
                    if (anim != null)
                    {
                        anim.applyRootMotion = false;
                        RuntimeAnimatorController ac = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/_Project/Animations/Characters/AC_Gorila.controller");
                        if (ac != null) anim.runtimeAnimatorController = ac;
                    }
                }
            }
            else
            {
                // Fallback por si falta el modelo
                GameObject fallback = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                fallback.transform.SetParent(root.transform, false);
                fallback.transform.localPosition = new Vector3(0f, targetHeight * 0.5f, 0f);
                fallback.transform.localScale = new Vector3(targetHeight * 0.5f, targetHeight * 0.5f, targetHeight * 0.5f);
                fallback.GetComponent<Renderer>().sharedMaterial = tintMat;
            }

            return root.transform;
        }

        private static GameObject FindAnyModelInFolder(string folder)
        {
            if (!Directory.Exists(folder)) return null;
            string[] files = Directory.GetFiles(folder, "*.*", SearchOption.AllDirectories);
            GameObject fallback = null;
            foreach (string f in files)
            {
                string ext = Path.GetExtension(f).ToLowerInvariant();
                if (ext != ".fbx" && ext != ".glb" && ext != ".gltf") continue;
                string assetPath = f.Replace("\\", "/");
                int idx = assetPath.IndexOf("Assets/");
                if (idx >= 0) assetPath = assetPath.Substring(idx);
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                if (go == null) continue;
                if (assetPath.ToLowerInvariant().Contains("animated")) return go;
                if (fallback == null) fallback = go;
            }
            return fallback;
        }

        private static void NormalizeHeightAndGround(GameObject instance, float targetHeight)
        {
            Renderer[] rends = instance.GetComponentsInChildren<Renderer>(true);
            if (rends.Length == 0) return;
            Bounds b = rends[0].bounds;
            for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
            if (b.size.y > 0.001f)
            {
                instance.transform.localScale *= (targetHeight / b.size.y);
            }
            b = rends[0].bounds;
            for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
            float bottomOffset = b.min.y - instance.transform.parent.position.y;
            instance.transform.localPosition -= new Vector3(0f, bottomOffset, 0f);
        }

        private static void SetupLightingAndSky()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.58f, 0.84f, 1.00f);
            RenderSettings.fogStartDistance = 42f;
            RenderSettings.fogEndDistance = 135f;

            Light sun = Object.FindAnyObjectByType<Light>();
            if (sun != null)
            {
                sun.intensity = 1.35f;
                sun.color = new Color(1.0f, 0.98f, 0.92f);
                sun.shadows = LightShadows.Soft;
                sun.transform.rotation = Quaternion.Euler(46f, -30f, 0f);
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

        private static Material CreateTexMat(string name, string texPath, Color tint, float smoothness, Vector2 tiling)
        {
            Material m = LoadOrCreateUrpMat(name);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            m.SetColor("_BaseColor", tint);
            m.SetFloat("_Smoothness", smoothness);
            if (tex != null)
            {
                m.SetTexture("_BaseMap", tex);
                m.SetTextureScale("_BaseMap", tiling);
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material CreateColorMat(string name, Color col, float smoothness)
        {
            Material m = LoadOrCreateUrpMat(name);
            m.SetColor("_BaseColor", col);
            m.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material CreateEmissiveMat(string name, Color col, Color emission, float smoothness)
        {
            Material m = LoadOrCreateUrpMat(name);
            m.SetColor("_BaseColor", col);
            m.SetFloat("_Smoothness", smoothness);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material LoadOrCreateUrpMat(string name)
        {
            string path = $"{MatFolder}/{name}.mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                Shader s = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                m = new Material(s);
                AssetDatabase.CreateAsset(m, path);
            }
            return m;
        }

        private static void EnsureFolder(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }
    }
}
#endif
