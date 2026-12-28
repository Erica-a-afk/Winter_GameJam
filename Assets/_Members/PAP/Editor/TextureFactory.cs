using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>붓질, 물결, 포말, UI 아이콘처럼 이어 붙여도 티 나지 않는 텍스처를 계산으로 만든다.</summary>
    public static class TextureFactory
    {
        private const int Size = 512;

        /// <summary>R = 붓질 명암, G = 바위 결, BA = 붓질의 기울기.</summary>
        public static Texture2D Brush(string path)
        {
            var random = new System.Random(3);
            float[] paint = Filled(0.5f);
            Strokes(paint, random, 900, 30f, 70f, 7f, 14f, 0.55f, 0f, 6.28f);
            Strokes(paint, random, 3200, 12f, 34f, 2.5f, 6f, 0.4f, 0f, 6.28f);
            float[] strata = Filled(0.5f);
            Strokes(strata, random, 700, 60f, 150f, 3f, 11f, 0.6f, -0.14f, 0.14f);
            Strokes(strata, random, 500, 14f, 50f, 1.2f, 2.6f, 0.7f, 1.2f, 1.9f);

            return Save(path, false, true, (x, y) =>
            {
                float dx = At(paint, x + 1, y) - At(paint, x - 1, y), dy = At(paint, x, y + 1) - At(paint, x, y - 1);
                return new Color(At(paint, x, y), At(strata, x, y), 0.5f - dx * 2f, 0.5f - dy * 2f);
            });
        }

        /// <summary>방향과 파장이 다른 파도 수십 개를 겹친 물결의 기울기.</summary>
        public static Texture2D WaveNormal(string path)
        {
            const int waves = 90;
            var random = new System.Random(8);
            var kx = new int[waves];
            var ky = new int[waves];
            var phase = new float[waves];
            var size = new float[waves];
            for (int i = 0; i < waves; i++)
            {
                float k = Mathf.Lerp(3f, 30f, Mathf.Pow(i / (float)waves, 1.3f));
                float angle = Range(random, -1.25f, 1.25f) + 0.5f;
                kx[i] = Mathf.RoundToInt(Mathf.Cos(angle) * k);
                ky[i] = Mathf.RoundToInt(Mathf.Sin(angle) * k);
                phase[i] = Range(random, 0f, 6.28f);
                size[i] = 0.2f / Mathf.Pow(k, 0.45f);
            }

            return Save(path, false, true, (x, y) =>
            {
                float sx = 0f, sy = 0f;
                for (int i = 0; i < waves; i++)
                {
                    float angle = (kx[i] * x + ky[i] * y) * Mathf.PI * 2f / Size + phase[i];
                    // 봉우리는 뾰족하고 골은 둥글게
                    float slope = Mathf.Cos(angle) * (1f + 0.5f * Mathf.Sin(angle)) * size[i];
                    float length = Mathf.Max(1f, Mathf.Sqrt(kx[i] * kx[i] + ky[i] * ky[i]));
                    sx += slope * kx[i] / length;
                    sy += slope * ky[i] / length;
                }

                return new Color(Mathf.Clamp01(0.5f + sx * 0.5f), Mathf.Clamp01(0.5f + sy * 0.5f), 1f, 1f);
            });
        }

        /// <summary>R = 거품 그물, G = 물 바닥 빛 그물.</summary>
        public static Texture2D Foam(string path)
        {
            Vector2[] large = Cells(9, 21), medium = Cells(19, 22), small = Cells(40, 23), light = Cells(11, 24);
            return Save(path, false, true, (x, y) =>
            {
                float u = x / (float)Size, v = y / (float)Size;
                float bend = 0.012f * Mathf.Sin((u * 3f + v * 2f) * Mathf.PI * 2f) + 0.008f * Mathf.Sin((v * 5f - u * 2f) * Mathf.PI * 2f);
                float net = Edge(large, 9, u + bend, v - bend) * 0.55f + Edge(medium, 19, u - bend, v) * 0.35f + Edge(small, 40, u, v + bend) * 0.25f;
                return new Color(Mathf.Clamp01(net), Mathf.Pow(Edge(light, 11, u + bend * 2f, v + bend), 2f), 0f, 1f);
            });
        }

        private static readonly Color Deep = new Color(0.045f, 0.17f, 0.23f), Teal = new Color(0.10f, 0.36f, 0.42f), Cream = new Color(1f, 0.95f, 0.82f), Brass = new Color(0.93f, 0.70f, 0.34f);

        /// <summary>출구 표시의 둥근 몸통. 놋쇠 테두리 안에 바다빛 바탕, 헤엄치는 거북이와 물결.</summary>
        public static Sprite MarkerBadge(string path)
        {
            Save(path, true, false, (x, y) =>
            {
                float u = (x + 0.5f) / Size * 2f - 1f, v = (y + 0.5f) / Size * 2f - 1f, r = Mathf.Sqrt(u * u + v * v);
                Color color = Color.Lerp(Deep, Teal, Mathf.Clamp01(v * 0.55f + 0.5f - r * 0.15f));
                // 아래쪽 물결 세 줄
                for (int i = 0; i < 3; i++)
                {
                    float wave = Mathf.Abs(v + 0.34f + i * 0.15f - 0.035f * Mathf.Sin(u * 13f + i * 1.7f));
                    color = Color.Lerp(color, Cream, Soft(0.02f - wave) * Soft(0.52f - i * 0.1f - Mathf.Abs(u)) * (0.85f - i * 0.22f));
                }

                // 위로 헤엄쳐 나가는 거북이
                float turtle = Oval(u, v, 0f, 0.12f, 0.215f, 0.255f, 0f);
                turtle = Mathf.Max(turtle, Oval(u, v, 0f, 0.46f, 0.095f, 0.115f, 0f));
                turtle = Mathf.Max(turtle, Oval(Mathf.Abs(u), v, 0.31f, 0.27f, 0.17f, 0.065f, 0.55f));
                turtle = Mathf.Max(turtle, Oval(Mathf.Abs(u), v, 0.23f, -0.1f, 0.105f, 0.05f, -0.75f));
                color = Color.Lerp(color, Cream, Soft(turtle));
                float shell = Mathf.Min(Oval(u, v, 0f, 0.12f, 0.165f, 0.2f, 0f), Mathf.Min(Mathf.Abs(Mathf.Abs(u) - 0.055f), Mathf.Abs(Mathf.Abs(v - 0.12f) - 0.06f)) - 0.008f);
                color = Color.Lerp(color, Teal, Soft(shell) * 0.9f);

                // 놋쇠 테두리와 안쪽 가는 줄
                color = Color.Lerp(color, Color.Lerp(Brass * 0.72f, Brass * 1.08f, v * 0.5f + 0.5f), Soft(0.05f - Mathf.Abs(r - 0.92f)));
                color = Color.Lerp(color, Cream, Soft(0.007f - Mathf.Abs(r - 0.82f)) * 0.5f);
                color.a = Soft(0.97f - r);
                return color;
            });
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>핀 아래로 뾰족하게 내려오는 꼬리.</summary>
        public static Sprite MarkerTail(string path) => Shape(path, (u, v) => (Mathf.Min(0.62f * (v + 1f) * 0.5f - Mathf.Abs(u), 0.98f - v), Brass));

        /// <summary>오른쪽을 가리키는 날렵한 화살촉.</summary>
        public static Sprite MarkerArrow(string path) =>
            Shape(path, (u, v) => (Mathf.Min((0.85f - u) * 0.62f - Mathf.Abs(v), (u + 0.75f - (0.55f - Mathf.Abs(v) * 0.6f)) * 0.8f), Brass));

        /// <summary>퍼져 나가는 고리.</summary>
        public static Sprite MarkerRing(string path) =>
            Shape(path, (u, v) => (0.045f - Mathf.Abs(Mathf.Sqrt(u * u + v * v) - 0.92f), Cream));

        /// <summary>부드러운 그림자.</summary>
        public static Sprite MarkerShadow(string path)
        {
            Save(path, true, false, (x, y) =>
            {
                float u = (x + 0.5f) / Size * 2f - 1f, v = (y + 0.5f) / Size * 2f - 1f;
                float fade = Mathf.Clamp01(1f - Mathf.Sqrt(u * u + v * v));
                return new Color(0.01f, 0.04f, 0.07f, fade * fade * (3f - 2f * fade));
            });
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>가로로 길쭉한 이름표 바탕. 가로세로 비율이 aspect인 칸에 맞춰 그린다.</summary>
        public static Sprite MarkerLabel(string path, float aspect)
        {
            Save(path, true, false, (x, y) =>
            {
                float u = ((x + 0.5f) / Size * 2f - 1f) * aspect, v = (y + 0.5f) / Size * 2f - 1f;
                float edge = 0.94f - new Vector2(Mathf.Max(Mathf.Abs(u) - (aspect - 0.96f), 0f), v).magnitude;
                Color color = Color.Lerp(Deep, Teal, v * 0.25f + 0.3f);
                color = Color.Lerp(color, Brass, Mathf.Clamp01((0.07f - Mathf.Abs(edge - 0.07f)) * 30f));
                color.a = Mathf.Clamp01(edge * 30f) * 0.95f;
                return color;
            });
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>항아리 아이콘. 꾸밈 없이 항아리 모양 하나다.</summary>
        public static Sprite JarIcon(string path) => Shape(path, (u, v) =>
        {
            float jar = Oval(u, v, 0f, -0.16f, 0.56f, 0.6f, 0f);
            // 평평한 바닥, 목, 벌어진 주둥이
            jar = Mathf.Min(jar, v + 0.68f);
            jar = Mathf.Max(jar, Mathf.Min(0.27f - Mathf.Abs(u), 0.26f - Mathf.Abs(v - 0.42f)));
            jar = Mathf.Max(jar, Mathf.Min(0.4f - Mathf.Abs(u), 0.075f - Mathf.Abs(v - 0.7f)));
            // 양쪽 손잡이
            jar = Mathf.Max(jar, 0.06f - Mathf.Abs(new Vector2(Mathf.Abs(u) - 0.44f, v - 0.32f).magnitude - 0.2f));
            const float outline = 0.08f;
            Color color = Color.Lerp(Hex("FFF3DC"), v > -0.12f && v < 0f ? Hex("E8D3A6") : Hex("C47C52"), Soft(jar));
            color.a = 1f;
            return (jar + outline, color);
        });

        private static Sprite Shape(string path, Func<float, float, (float Inside, Color Color)> shape)
        {
            Save(path, true, false, (x, y) =>
            {
                (float inside, Color color) = shape((x + 0.5f) / Size * 2f - 1f, (y + 0.5f) / Size * 2f - 1f);
                color.a = Soft(inside);
                return color;
            });
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // 기울어진 타원. 안쪽이면 양수
        private static float Oval(float u, float v, float cx, float cy, float rx, float ry, float turn)
        {
            float x = u - cx, y = v - cy, cos = Mathf.Cos(turn), sin = Mathf.Sin(turn);
            return (1f - new Vector2((x * cos + y * sin) / rx, (y * cos - x * sin) / ry).magnitude) * Mathf.Min(rx, ry);
        }

        private static float Soft(float distance) => Mathf.Clamp01(distance * 90f + 0.5f);

        private static float[] Filled(float value)
        {
            var values = new float[Size * Size];
            Array.Fill(values, value);
            return values;
        }

        private static float At(float[] values, int x, int y) => values[((y % Size + Size) % Size) * Size + (x % Size + Size) % Size];

        // 양 끝이 가늘고 결이 있는 붓 자국을 겹겹이 찍는다
        private static void Strokes(float[] values, System.Random random, int count, float minLength, float maxLength, float minWidth, float maxWidth, float opacity, float minAngle, float maxAngle)
        {
            for (int i = 0; i < count; i++)
            {
                float cx = Range(random, 0f, Size), cy = Range(random, 0f, Size), angle = Range(random, minAngle, maxAngle);
                float length = Range(random, minLength, maxLength), width = Range(random, minWidth, maxWidth), tone = Range(random, 0.08f, 0.92f);
                float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle), bend = Range(random, -0.25f, 0.25f);
                int reach = Mathf.CeilToInt(length + width);
                for (int dy = -reach; dy <= reach; dy++)
                {
                    for (int dx = -reach; dx <= reach; dx++)
                    {
                        float along = (dx * cos + dy * sin) / length;
                        if (Mathf.Abs(along) > 1f) continue;
                        float across = (-dx * sin + dy * cos - bend * length * along * along) / width;
                        float edge = 1f - along * along - across * across;
                        if (edge <= 0f) continue;
                        float bristle = 0.8f + 0.2f * Mathf.Sin(across * 9f + i);
                        int index = ((((int)cy + dy) % Size + Size) % Size) * Size + (((int)cx + dx) % Size + Size) % Size;
                        values[index] = Mathf.Lerp(values[index], tone, Mathf.Clamp01(edge * 2.5f) * opacity * bristle);
                    }
                }
            }
        }

        private static Vector2[] Cells(int count, int seed)
        {
            var random = new System.Random(seed);
            var points = new Vector2[count * count];
            for (int i = 0; i < points.Length; i++) points[i] = new Vector2(Range(random, 0.08f, 0.92f), Range(random, 0.08f, 0.92f));
            return points;
        }

        // 셀 경계에 가까울수록 1
        private static float Edge(Vector2[] cells, int count, float u, float v)
        {
            float x = u * count, y = v * count;
            int cx = Mathf.FloorToInt(x), cy = Mathf.FloorToInt(y);
            float first = 9f, second = 9f;
            for (int j = -1; j <= 1; j++)
            {
                for (int i = -1; i <= 1; i++)
                {
                    Vector2 point = cells[((cy + j) % count + count) % count * count + ((cx + i) % count + count) % count];
                    float distance = new Vector2(cx + i + point.x - x, cy + j + point.y - y).magnitude;
                    if (distance < first) { second = first; first = distance; }
                    else if (distance < second) second = distance;
                }
            }

            return Mathf.Clamp01(1f - (second - first) * 2.6f);
        }

        private static Texture2D Save(string path, bool isSprite, bool isLinear, Func<int, int, Color> pixel)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing != null) return existing; // 한 번 만든 텍스처는 그대로 쓴다

            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            var pixels = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++) pixels[y * Size + x] = pixel(x, y);
            texture.SetPixels(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = isSprite ? TextureImporterType.Sprite : TextureImporterType.Default;
            if (isSprite) importer.spriteImportMode = SpriteImportMode.Single;
            importer.sRGBTexture = !isLinear;
            importer.alphaIsTransparency = isSprite;
            importer.mipmapEnabled = true;
            importer.anisoLevel = 4;
            importer.wrapMode = isSprite ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
