using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>표면 재질. 순서는 PAPSurface 셰이더와 텍스처 배열의 층 번호와 같다.</summary>
    public enum Surface { Rock, Stone, Wood, Metal, Grass, Dirt, Sand, Snow, Ash, Clay, Bark, Fabric, Plain }

    /// <summary>사진 재질을 셰이더가 쓰는 텍스처 배열로 묶고, 칠한 색을 보고 어떤 재질인지 고른다.</summary>
    public static class Surfaces
    {
        private const string Folder = BuildKit.Root + "/Textures/Surface/";
        private const int Size = 1024;
        private const float SameColor = 0.006f;

        // 색의 비율은 밝기를 바꿔도 그대로라서, 어둡게 칠한 나무도 나무로 알아본다
        private static readonly List<(Vector3 Ratio, Surface Surface)> Known = new List<(Vector3, Surface)>();

        static Surfaces()
        {
            Know(Surface.Wood, "765640", "A07B58", "D3A265", "A08B73", "94764A");
            Know(Surface.Bark, "6E5846", "4F3B33", "7A6150", "6B4A2F", "8C7660", "B7A184", "4F4540", "776A60", "231E22", "3D353A");
            Know(Surface.Metal, "3E3C46", "D2A24A", "3A3C44", "6C707C");
            Know(Surface.Fabric, "B79A68", "CDB888", "B59A6A", "C9A777", "A6523A", "D0AE5C", "C2543A", "EADBB4");
            Know(Surface.Clay, "8C4F36", "C47C52", "E8D3A6", "B5623C", "DB9560");
            Know(Surface.Snow, "EDF3F7", "F2F7FC", "CBDDEF", "C3D5E4", "DDE7EF", "C8D6E1");
            Know(Surface.Ash, "4E474A");
            Know(Surface.Grass, "6F8440");
        }

        private static void Know(Surface surface, params string[] colors)
        {
            foreach (string hex in colors) Known.Add((Ratio(Hex(hex)), surface));
        }

        private static Vector3 Ratio(Color color) => new Vector3(color.r, color.g, color.b) / Mathf.Max(0.001f, color.maxColorComponent);

        /// <summary>칠한 색에 맞는 재질. 모르는 색이면 usual.</summary>
        public static Surface Of(Color color, Surface usual)
        {
            if (color.a > 0.05f) return Surface.Plain; // 빛나는 것에는 결이 없다
            Vector3 ratio = Ratio(color);
            foreach ((Vector3 known, Surface surface) in Known)
                if ((known - ratio).sqrMagnitude < SameColor * SameColor) return surface;
            return usual;
        }

        /// <summary>RGB = 평균 색과 견준 밝기의 절반, A = 그늘.</summary>
        public static Texture2DArray Detail() => Pack("SurfaceDetail", (layer, color, normal, arm, mean) =>
        {
            // 맵마다 정한 색이 살도록 사진의 얼룩덜룩한 색은 일부만 남긴다. 눈 사진은 검은 얼룩까지 누른다
            float hue = layer == Surface.Grass ? 0.5f : 0.3f, depth = layer == Surface.Snow ? 0.3f : 1f;
            var tint = new Vector3(color.r / mean.r, color.g / mean.g, color.b / mean.b);
            float light = (tint.x + tint.y + tint.z) / 3f;
            tint = Vector3.Lerp(Vector3.one, Vector3.Lerp(Vector3.one * light, tint, hue), depth) * 0.5f;
            return new Color(tint.x, tint.y, tint.z, arm.r);
        });

        /// <summary>A, G = 기울기, R = 거칠기, B = 금속.</summary>
        public static Texture2DArray Shape() => Pack("SurfaceShape", (layer, color, normal, arm, mean) => new Color(arm.g, normal.g, arm.b, normal.r));

        private static Texture2DArray Pack(string name, System.Func<Surface, Color, Color, Color, Color, Color> pack)
        {
            string path = $"{BuildKit.Root}/Textures/{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Texture2DArray>(path);
            if (existing != null) return existing; // 한 번 묶은 재질은 그대로 쓴다

            var array = new Texture2DArray(Size, Size, (int)Surface.Plain, TextureFormat.DXT5, true, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 8 };
            for (int layer = 0; layer < (int)Surface.Plain; layer++)
            {
                Color[] color = Read((Surface)layer + "_Color"), normal = Read((Surface)layer + "_Normal"), arm = Read((Surface)layer + "_Arm");
                var mean = new Color(0f, 0f, 0f);
                for (int i = 0; i < color.Length; i++)
                {
                    color[i] = color[i].linear;
                    mean += color[i] / color.Length;
                }

                var pixels = new Color[color.Length];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = pack((Surface)layer, color[i], normal[i], arm[i], mean);
                var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, true, true);
                texture.SetPixels(pixels);
                texture.Apply(true);
                EditorUtility.CompressTexture(texture, TextureFormat.DXT5, TextureCompressionQuality.Normal);
                for (int mip = 0; mip < texture.mipmapCount; mip++) array.SetPixelData(texture.GetPixelData<byte>(mip), mip, layer);
                Object.DestroyImmediate(texture);
            }

            array.Apply(false, true);
            AssetDatabase.CreateAsset(array, path);
            return array;
        }

        private static Color[] Read(string name)
        {
            var photo = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            photo.LoadImage(File.ReadAllBytes(Folder + name + ".jpg"));
            var pixels = new Color[Size * Size];
            bool isExact = photo.width == Size && photo.height == Size;
            if (isExact) pixels = photo.GetPixels();
            else
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++) pixels[y * Size + x] = photo.GetPixelBilinear((x + 0.5f) / Size, (y + 0.5f) / Size);
            Object.DestroyImmediate(photo);
            return pixels;
        }
    }
}
