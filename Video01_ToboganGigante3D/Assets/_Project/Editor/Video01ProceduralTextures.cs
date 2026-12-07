#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Video01.EditorTools
{
    /// <summary>
    /// Genera todas las texturas fieles al video de referencia en Assets/_Project/Textures/:
    /// baldosas blancas, agua rosa, cartel WELCOME, 5 pelotas de futbol de colores,
    /// rodillo rojo con lunares amarillos y 5 huevos con rayas horizontales de colores.
    /// </summary>
    public static class Video01ProceduralTextures
    {
        public const string TexturesFolder = "Assets/_Project/Textures";

        public static void GenerateAllTextures()
        {
            if (!Directory.Exists(TexturesFolder))
            {
                Directory.CreateDirectory(TexturesFolder);
            }

            CreateWhiteTilesTexture($"{TexturesFolder}/Tex_WhiteTiles.png");
            CreatePinkWaterTexture($"{TexturesFolder}/Tex_PinkWater.png");

            // 5 pelotas de futbol gigantes (Zona 2: rojo, verde, amarillo, magenta, celeste)
            CreateSoccerBallTexture($"{TexturesFolder}/Tex_SoccerBall_Red.png", new Color(0.95f, 0.16f, 0.18f), Color.white);
            CreateSoccerBallTexture($"{TexturesFolder}/Tex_SoccerBall_Green.png", new Color(0.16f, 0.80f, 0.25f), Color.white);
            CreateSoccerBallTexture($"{TexturesFolder}/Tex_SoccerBall_Yellow.png", new Color(1.00f, 0.86f, 0.10f), Color.white);
            CreateSoccerBallTexture($"{TexturesFolder}/Tex_SoccerBall_Magenta.png", new Color(0.95f, 0.18f, 0.72f), Color.white);
            CreateSoccerBallTexture($"{TexturesFolder}/Tex_SoccerBall_Cyan.png", new Color(0.18f, 0.78f, 1.00f), Color.white);

            // Rodillo semicilindrico rojo con lunares amarillos (Zona 4, Obstaculo 3)
            CreatePolkaDotTexture($"{TexturesFolder}/Tex_YellowDotRedRoller.png", new Color(0.92f, 0.14f, 0.16f), new Color(1.0f, 0.88f, 0.12f));

            // 5 huevos/domos gigantes con rayas horizontales (Zona 5: verde, rojo, morado, naranja, azul)
            CreateHorizontalStripedEgg($"{TexturesFolder}/Tex_StripedEgg_Green.png", new Color(0.16f, 0.80f, 0.25f));
            CreateHorizontalStripedEgg($"{TexturesFolder}/Tex_StripedEgg_Red.png", new Color(0.95f, 0.18f, 0.20f));
            CreateHorizontalStripedEgg($"{TexturesFolder}/Tex_StripedEgg_Purple.png", new Color(0.62f, 0.22f, 0.88f));
            CreateHorizontalStripedEgg($"{TexturesFolder}/Tex_StripedEgg_Orange.png", new Color(1.00f, 0.52f, 0.08f));
            CreateHorizontalStripedEgg($"{TexturesFolder}/Tex_StripedEgg_Blue.png", new Color(0.14f, 0.56f, 0.98f));

            // Cartel WELCOME azul con letras blancas (Zona 1)
            CreateWelcomeBannerTexture($"{TexturesFolder}/Tex_WelcomeSign.png");

            AssetDatabase.Refresh();
        }

        private static void CreateWhiteTilesTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color tile = new Color(0.92f, 0.94f, 0.97f);
            Color grout = new Color(0.62f, 0.70f, 0.80f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool border = (x % 64 < 5) || (y % 64 < 5);
                    tex.SetPixel(x, y, border ? grout : tile);
                }
            }
            SavePng(tex, path);
        }

        private static void CreateSoccerBallTexture(string path, Color primary, Color secondary)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int gx = x / 32;
                    int gy = y / 32;
                    float lx = (x % 32) / 32f - 0.5f;
                    float ly = (y % 32) / 32f - 0.5f;
                    bool isPatch = ((gx + gy) % 2 == 0) && (lx * lx + ly * ly < 0.17f);
                    tex.SetPixel(x, y, isPatch ? primary : secondary);
                }
            }
            SavePng(tex, path);
        }

        private static void CreateHorizontalStripedEgg(string path, Color stripeColor)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            for (int y = 0; y < size; y++)
            {
                bool isStripe = (y / 22) % 2 == 0;
                Color c = isStripe ? stripeColor : Color.white;
                for (int x = 0; x < size; x++)
                {
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void CreatePolkaDotTexture(string path, Color bg, Color dot)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int row = y / 44;
                    int shiftedX = (x + (row % 2) * 22) % 44;
                    int localY = y % 44;
                    float dx = shiftedX - 22f;
                    float dy = localY - 22f;
                    bool insideDot = (dx * dx + dy * dy) < (11f * 11f);
                    tex.SetPixel(x, y, insideDot ? dot : bg);
                }
            }
            SavePng(tex, path);
        }

        private static void CreatePinkWaterTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color deepPink = new Color(1.0f, 0.30f, 0.68f);
            Color ripplePink = new Color(1.0f, 0.62f, 0.85f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float wave = Mathf.Sin(x * 0.15f + Mathf.Sin(y * 0.08f) * 2f) * Mathf.Cos(y * 0.12f);
                    float t = Mathf.Clamp01((wave + 1f) * 0.5f);
                    tex.SetPixel(x, y, Color.Lerp(deepPink, ripplePink, t * 0.45f));
                }
            }
            SavePng(tex, path);
        }

        private static void CreateWelcomeBannerTexture(string path)
        {
            const int w = 512;
            const int h = 128;
            Texture2D tex = new Texture2D(w, h);
            Color bg = new Color(0.10f, 0.46f, 0.94f);
            Color border = Color.white;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool isEdge = x < 8 || x >= w - 8 || y < 8 || y >= h - 8;
                    tex.SetPixel(x, y, isEdge ? border : bg);
                }
            }

            // Bitmap 5x7 para la palabra "WELCOME"
            string[][] letters =
            {
                new[] { "10001", "10001", "10001", "10101", "10101", "11011", "10001" }, // W
                new[] { "11111", "10000", "10000", "11110", "10000", "10000", "11111" }, // E
                new[] { "10000", "10000", "10000", "10000", "10000", "10000", "11111" }, // L
                new[] { "01111", "10000", "10000", "10000", "10000", "10000", "01111" }, // C
                new[] { "01110", "10001", "10001", "10001", "10001", "10001", "01110" }, // O
                new[] { "10001", "11011", "10101", "10001", "10001", "10001", "10001" }, // M
                new[] { "11111", "10000", "10000", "11110", "10000", "10000", "11111" }  // E
            };

            const int pixelSize = 10;
            int totalTextW = letters.Length * 6 * pixelSize;
            int startX = (w - totalTextW) / 2;
            int startY = (h - 7 * pixelSize) / 2;

            for (int li = 0; li < letters.Length; li++)
            {
                for (int row = 0; row < 7; row++)
                {
                    for (int col = 0; col < 5; col++)
                    {
                        if (letters[li][row][col] != '1') continue;
                        int px = startX + (li * 6 + col) * pixelSize;
                        int py = startY + (6 - row) * pixelSize;
                        for (int dy = 0; dy < pixelSize; dy++)
                        {
                            for (int dx = 0; dx < pixelSize; dx++)
                            {
                                tex.SetPixel(px + dx, py + dy, Color.white);
                            }
                        }
                    }
                }
            }

            SavePng(tex, path);
        }

        private static void SavePng(Texture2D tex, string path)
        {
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
    }
}
#endif
