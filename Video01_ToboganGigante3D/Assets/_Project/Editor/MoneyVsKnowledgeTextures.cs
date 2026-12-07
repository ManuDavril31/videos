#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Video01.EditorTools
{
    /// <summary>
    /// Genera texturas procedurales saturadas estilo YouTube Short "Money vs Knowledge"
    /// (acantilados, pasto brillante, oceano, libro azul "ANI MALS", billetes $, puente de piedra y bote amarillo).
    /// </summary>
    public static class MoneyVsKnowledgeTextures
    {
        public const string TexturesFolder = "Assets/_Project/Textures/MoneyVsKnowledge";

        public static void GenerateAll()
        {
            if (!Directory.Exists(TexturesFolder))
            {
                Directory.CreateDirectory(TexturesFolder);
            }

            CreateOceanTexture($"{TexturesFolder}/Tex_MVK_Ocean.png");
            CreateCliffDirtTexture($"{TexturesFolder}/Tex_MVK_CliffDirt.png");
            CreateBrightGrassTexture($"{TexturesFolder}/Tex_MVK_BrightGrass.png");
            CreateBookCoverTexture($"{TexturesFolder}/Tex_MVK_BookCover.png");
            CreateDollarBillTexture($"{TexturesFolder}/Tex_MVK_DollarBill.png");
            CreateStoneBridgeTexture($"{TexturesFolder}/Tex_MVK_StoneBridge.png");
            CreateYellowWoodTexture($"{TexturesFolder}/Tex_MVK_YellowWood.png");
            CreateHexTileTexture($"{TexturesFolder}/Tex_Zoo_HexTiles.png");
            CreateOrangeBrickTexture($"{TexturesFolder}/Tex_Zoo_OrangeBrick.png");

            AssetDatabase.Refresh();
        }

        private static void CreateOceanTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color deepBlue = new Color(0.08f, 0.48f, 0.90f);
            Color midBlue  = new Color(0.18f, 0.64f, 0.98f);
            Color foam     = new Color(0.75f, 0.92f, 1.00f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float v = y / (float)size;
                    float w1 = Mathf.Sin((u * 6f + v * 2f) * Mathf.PI * 2f);
                    float w2 = Mathf.Cos((u * 3f - v * 5f) * Mathf.PI * 2f);
                    float ripple = (w1 + w2) * 0.5f;
                    Color c = Color.Lerp(deepBlue, midBlue, ripple * 0.5f + 0.5f);
                    if (ripple > 0.72f)
                    {
                        c = Color.Lerp(c, foam, (ripple - 0.72f) / 0.28f * 0.75f);
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void CreateCliffDirtTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color baseSand = new Color(0.68f, 0.54f, 0.36f);
            Color darkRock = new Color(0.49f, 0.37f, 0.23f);
            Color lightSand = new Color(0.78f, 0.65f, 0.45f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n1 = Mathf.PerlinNoise(x * 0.06f, y * 0.09f);
                    float n2 = Mathf.PerlinNoise(x * 0.18f + 13.7f, y * 0.18f + 4.2f);
                    float strata = Mathf.Sin(y * 0.16f + n1 * 4f) * 0.5f + 0.5f;
                    Color c = Color.Lerp(darkRock, baseSand, n1 * 0.6f + strata * 0.4f);
                    if (n2 > 0.65f) c = Color.Lerp(c, lightSand, 0.35f);
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void CreateBrightGrassTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color darkGreen  = new Color(0.16f, 0.66f, 0.12f);
            Color brightLime = new Color(0.44f, 0.90f, 0.16f);
            Color tipYellow  = new Color(0.70f, 0.98f, 0.22f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float blade = Mathf.PerlinNoise(x * 0.22f, y * 0.07f);
                    float patch = Mathf.PerlinNoise(x * 0.05f + 7f, y * 0.05f + 2f);
                    Color c = Color.Lerp(darkGreen, brightLime, blade * 0.7f + patch * 0.3f);
                    if (blade > 0.78f) c = Color.Lerp(c, tipYellow, 0.45f);
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void CreateBookCoverTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color royalBlue = new Color(0.08f, 0.20f, 0.62f);
            Color spineBlue = new Color(0.05f, 0.12f, 0.42f);
            Color goldTrim  = new Color(1.00f, 0.84f, 0.16f);
            Color redBadge  = new Color(0.95f, 0.18f, 0.20f);
            Color cyanBand  = new Color(0.18f, 0.82f, 1.00f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color c = royalBlue;
                    if (x < 28) c = spineBlue;
                    else if (x < 34 || x > size - 16 || y < 16 || y > size - 16) c = goldTrim;
                    else if (y > 165 && y < 215 && x > 48 && x < size - 32)
                    {
                        // Banda superior estilo titulo colorido
                        c = ((x / 18) % 2 == 0) ? goldTrim : cyanBand;
                    }
                    else
                    {
                        // Emblema circular central
                        float dx = (x - 140f) / 42f;
                        float dy = (y - 96f) / 42f;
                        float d = dx * dx + dy * dy;
                        if (d < 1.0f && d > 0.72f) c = goldTrim;
                        else if (d <= 0.72f) c = redBadge;
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void CreateDollarBillTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color billGreen   = new Color(0.32f, 0.78f, 0.30f);
            Color darkBorder  = new Color(0.10f, 0.44f, 0.14f);
            Color paleCenter  = new Color(0.76f, 0.94f, 0.66f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool outerBorder = x < 18 || x > size - 18 || y < 26 || y > size - 26;
                    bool innerLine   = (x >= 24 && x <= 28) || (x >= size - 28 && x <= size - 24) ||
                                       (y >= 32 && y <= 36) || (y >= size - 36 && y <= size - 32);

                    Color c = outerBorder ? darkBorder : billGreen;
                    if (!outerBorder && innerLine) c = paleCenter;

                    // Ovalo central
                    float dx = (x - 128f) / 46f;
                    float dy = (y - 128f) / 58f;
                    float oval = dx * dx + dy * dy;
                    if (oval < 1.0f) c = paleCenter;
                    if (oval < 1.05f && oval > 0.88f) c = darkBorder;

                    // Simbolo $ simplificado en el centro
                    bool verticalBar = Mathf.Abs(x - 128) <= 4 && y >= 84 && y <= 172;
                    bool topCurve    = y >= 146 && y <= 156 && x >= 110 && x <= 146;
                    bool midCurve    = y >= 123 && y <= 133 && x >= 110 && x <= 146;
                    bool botCurve    = y >= 100 && y <= 110 && x >= 110 && x <= 146;
                    bool leftSeg     = x >= 110 && x <= 118 && y >= 126 && y <= 156;
                    bool rightSeg    = x >= 138 && x <= 146 && y >= 100 && y <= 130;

                    if (verticalBar || topCurve || midCurve || botCurve || leftSeg || rightSeg)
                    {
                        c = darkBorder;
                    }

                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void CreateStoneBridgeTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color stoneA = new Color(0.60f, 0.62f, 0.66f);
            Color stoneB = new Color(0.50f, 0.53f, 0.58f);
            Color mortar = new Color(0.32f, 0.34f, 0.38f);

            for (int y = 0; y < size; y++)
            {
                int row = y / 32;
                int offset = (row % 2 == 0) ? 0 : 32;
                for (int x = 0; x < size; x++)
                {
                    int bx = (x + offset) % 64;
                    int by = y % 32;
                    bool isMortar = bx < 4 || by < 4;
                    float n = Mathf.PerlinNoise(x * 0.12f, y * 0.12f);
                    Color c = isMortar ? mortar : Color.Lerp(stoneB, stoneA, n);
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void CreateYellowWoodTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color woodLight = new Color(0.98f, 0.80f, 0.18f);
            Color woodDark  = new Color(0.76f, 0.54f, 0.08f);
            Color seam      = new Color(0.48f, 0.32f, 0.04f);

            for (int y = 0; y < size; y++)
            {
                bool isSeam = (y % 42) < 3;
                for (int x = 0; x < size; x++)
                {
                    float grain = Mathf.PerlinNoise(x * 0.04f, y * 0.25f);
                    Color c = isSeam ? seam : Color.Lerp(woodDark, woodLight, grain);
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void CreateHexTileTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color creamTile   = new Color(0.94f, 0.80f, 0.64f);
            Color lightCream  = new Color(0.97f, 0.86f, 0.72f);
            Color darkDiamond = new Color(0.36f, 0.24f, 0.16f);
            Color grout       = new Color(0.76f, 0.62f, 0.48f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int cx = x % 64;
                    int cy = y % 64;
                    int dx = Mathf.Abs(cx - 32);
                    int dy = Mathf.Abs(cy - 32);
                    bool cornerDiamond = (cx + cy < 16) || ((64 - cx) + cy < 16) || (cx + (64 - cy) < 16) || ((64 - cx) + (64 - cy) < 16);
                    bool seam = cx < 2 || cy < 2 || Mathf.Abs(dx + dy - 48) < 2;

                    Color c = ((x / 64 + y / 64) % 2 == 0) ? creamTile : lightCream;
                    if (seam) c = grout;
                    if (cornerDiamond) c = darkDiamond;
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void CreateOrangeBrickTexture(string path)
        {
            const int size = 256;
            Texture2D tex = new Texture2D(size, size);
            Color brickA = new Color(0.92f, 0.34f, 0.16f);
            Color brickB = new Color(0.84f, 0.26f, 0.12f);
            Color mortar = new Color(0.92f, 0.86f, 0.78f);

            for (int y = 0; y < size; y++)
            {
                int row = y / 32;
                int offset = (row % 2 == 0) ? 0 : 32;
                for (int x = 0; x < size; x++)
                {
                    int bx = (x + offset) % 64;
                    int by = y % 32;
                    bool isMortar = bx < 4 || by < 4;
                    float n = Mathf.PerlinNoise(x * 0.1f, y * 0.1f);
                    tex.SetPixel(x, y, isMortar ? mortar : Color.Lerp(brickB, brickA, n));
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
