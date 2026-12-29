using System;
using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>나무·바위·선인장 같은 소품 모델.</summary>
    public static partial class PropModels
    {
        public enum Solid { None, Trunk, Round }

        public class Prop
        {
            public Action<LowPolyMesh> Build;
            public Solid Solid;
            public float Radius;
            public float Height;
        }

        private static readonly Color Bark = Hex("4F3B33");
        private static readonly Color BarkLight = Hex("7A6150");
        public static readonly Color Slate = Hex("666873");
        private static readonly Color Sandstone = Hex("B07E55");
        private static readonly Color Basalt = Hex("4A464E");
        private static readonly Color Snow = Hex("DDE7EF");

        public static Dictionary<string, Prop> All()
        {
            return new Dictionary<string, Prop>
            {
                ["Tree_A"] = Trunk(m => Tree(m, 1, 1.25f), 0.24f, 1.9f),
                ["Tree_B"] = Trunk(m => Tree(m, 2, 1.0f), 0.22f, 1.6f),
                ["Tree_Autumn"] = Trunk(m => Tree(m, 5, 1.05f, "6E4128", "B9864A"), 0.22f, 1.6f),
                ["Bush"] = new Prop { Build = Bush, Solid = Solid.Round, Radius = 0.36f, Height = 0.15f },
                ["Grass"] = Decor(m => Grass(m, 3, "4B6A36", "98A552", 0.36f)),
                ["Flower_White"] = Decor(m => Flowers(m, 7, "FFF6E8", "F5C24C")),
                ["Flower_Violet"] = Decor(m => Flowers(m, 9, "A98BE8", "FFE58A")),
                ["Boulder_Slate"] = Round(m => Boulder(m, Slate, 11, true), 0.5f),
                ["Crag_Slate"] = Round(m => Crag(m, Slate, 13, true), 0.85f),
                ["Reed"] = Decor(Reed),
                ["Palm"] = Trunk(Palm, 0.16f, 1.8f),
                ["Cactus_A"] = Trunk(m => Cactus(m, true), 0.24f, 1.3f),
                ["Cactus_B"] = Trunk(m => Cactus(m, false), 0.24f, 0.8f),
                ["DryGrass"] = Decor(m => Grass(m, 5, "8C7040", "CDB374", 0.3f)),
                ["Boulder_Sand"] = Round(m => Boulder(m, Sandstone, 17, false), 0.5f),
                ["Crag_Sand"] = Round(m => Layered(m, 19), 0.95f),
                ["Bones"] = Decor(Bones),
                ["Pine_Snow"] = Trunk(m => Pine(m, 1f), 0.24f, 1.9f),
                ["Pine_Small"] = Trunk(m => Pine(m, 0.72f), 0.2f, 1.3f),
                ["Boulder_Snow"] = Round(SnowBoulder, 0.5f),
                ["Crystal_A"] = Round(m => Crystal(m, 23, 1.25f), 0.45f),
                ["Crystal_B"] = Round(m => Crystal(m, 29, 0.8f), 0.32f),
                ["Boulder_Basalt"] = Round(m => Boulder(m, Basalt, 31, false), 0.5f),
                ["Columns_Basalt"] = Round(Columns, 0.65f),
                ["Ember_Rock"] = Round(EmberRock, 0.42f),
                ["DeadTree"] = Trunk(m => DeadTree(m, 3, "3D353A", "776A60"), 0.18f, 1.3f),
                ["SeaRock"] = Decor(SeaRock),
                ["Starfish"] = Decor(Starfish),
                ["Shell"] = Decor(Shell),
                // 섬마다 무리 지어 놓는 작은 것들
                ["Thicket"] = Round(Thicket, 0.7f),
                ["Fern"] = Decor(Fern),
                ["TallGrass"] = Decor(TallGrass),
                ["Mushroom"] = Decor(m => Mushrooms(m, "7A5A40", "CFC2A6")),
                ["Log"] = Round(m => Log(m, "4F3B33", "7A6150", "6F8440"), 0.42f),
                ["Stump"] = Round(Stump, 0.36f),
                ["Sapling"] = Trunk(m => Tree(m, 4, 0.55f), 0.12f, 0.8f),
                ["LilyPad"] = Decor(LilyPads),
                ["HayBale"] = Round(HayBale, 0.55f),
                ["Wheat"] = Decor(Wheat),
                ["Pots"] = Round(m => Landmarks.Pots(m, 3), 0.55f),
                ["DryShrub"] = Decor(DryShrub),
                ["Agave"] = Decor(Agave),
                ["Driftwood"] = Decor(m => Log(m, "8C7660", "B7A184", null)),
                ["SnowDrift"] = Decor(SnowDrift),
                ["FrostBush"] = Round(FrostBush, 0.34f),
                ["SnowLog"] = Round(m => Log(m, "4F4540", "776A60", "F2F7FC"), 0.42f),
                ["IceShard"] = Decor(m => Crystal(m, 37, 0.45f)),
                ["CharredLog"] = Round(m => Log(m, "231E22", "3D353A", null), 0.42f),
                ["Obsidian"] = Decor(Obsidian),
                ["AshMound"] = Decor(AshMound),
                ["Vent"] = Round(Vent, 0.5f),
                // 얼음, 화산, 사막 섬에 모자라던 것
                ["Tree_Frost"] = Trunk(m => DeadTree(m, 8, "4F4540", "776A60", true), 0.18f, 1.3f),
                ["Boulder_Ice"] = Round(IceBoulder, 0.5f),
                ["Tree_Charred"] = Trunk(m => DeadTree(m, 14, "231E22", "3D353A"), 0.18f, 1.3f),
                ["Scoria"] = Round(Scoria, 0.5f),
                ["Tree_Bleached"] = Trunk(m => DeadTree(m, 21, "8C7660", "B7A184"), 0.18f, 1.3f),
                ["Boulder_Slab"] = Round(SlabBoulder, 0.5f)
            };
        }

        private static void Fern(LowPolyMesh m)
        {
            for (int i = 0; i < 9; i++)
            {
                float angle = i * 0.698f + i % 2 * 0.2f, length = 0.62f + i % 3 * 0.12f;
                Vector3 dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)), across = Vector3.Cross(Vector3.up, dir), last = Vector3.zero;
                for (int s = 1; s <= 6; s++)
                {
                    float t = s / 6f;
                    Vector3 at = dir * (length * t) + Vector3.up * (0.52f * Mathf.Sin(t * 2.3f));
                    Color root = Hex("2E5230"), tip = Color.Lerp(Hex("557A3A"), Hex("9BB257"), t);
                    root.a = tip.a = 0.3f * t;
                    m.Leaves.GrassBlade(last, at, across * 0.02f, root, tip);
                    float leaf = 0.2f * (1.1f - t);
                    for (int side = -1; side <= 1; side += 2)
                        m.Leaves.Leaf(at + across * (side * leaf * 0.6f), across * (side * leaf) + dir * 0.05f, dir * 0.055f, Vector3.up, root, tip);
                    last = at;
                }
            }
        }

        private static void TallGrass(LowPolyMesh m)
        {
            var random = new System.Random(61);
            for (int i = 0; i < 46; i++)
            {
                float angle = i * 2.4f, spread = 0.09f * Mathf.Sqrt(i);
                Vector3 dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)), root = dir * spread;
                Vector3 tip = root + dir * Range(random, 0.08f, 0.3f) + Vector3.up * Range(random, 0.5f, 0.95f);
                m.Leaves.GrassBlade(root, tip, Vector3.Cross(dir, Vector3.up) * 0.034f, Hex("2F5134"), Shade(Hex("8FA857"), Range(random, 0.75f, 1.12f)));
            }
        }

        private static void LilyPads(LowPolyMesh m)
        {
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 1.4f, size = 0.17f + i % 3 * 0.05f;
                Vector3 at = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (i * 0.13f) + Vector3.up * (0.02f + i * 0.002f);
                m.Tube(at, at + Vector3.up * 0.012f, size, size * 0.96f, 9, Hex("35603A"), Hex("6F9A4C"));
                if (i % 2 == 1) continue;
                for (int p = 0; p < 6; p++)
                {
                    float a = p * 1.047f;
                    m.Tube(at + Vector3.up * 0.03f, at + new Vector3(Mathf.Cos(a) * 0.075f, 0.085f, Mathf.Sin(a) * 0.075f), 0.024f, 0.004f, 4, Hex("E9A9BC"), Hex("FFF1F2"));
                }
            }
        }

        private static void HayBale(LowPolyMesh m)
        {
            Color straw = Hex("D0AE5C");
            m.Tube(new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), 0.52f, 0.52f, 14, Shade(straw, 0.85f), straw);
            for (int s = -1; s <= 1; s += 2)
                for (int r = 0; r < 3; r++) m.Tube(new Vector3(s * (0.501f + r * 0.004f), 0.5f, 0f), new Vector3(s * (0.506f + r * 0.004f), 0.5f, 0f), 0.42f - r * 0.14f, 0.41f - r * 0.14f, 12, Shade(straw, r % 2 == 0 ? 1.12f : 0.8f), Shade(straw, r % 2 == 0 ? 1.12f : 0.8f));
            for (int i = 0; i < 12; i++)
            {
                float a = i * 0.52f;
                m.Leaves.GrassBlade(new Vector3(-0.4f + i * 0.07f, 0f, Mathf.Sin(a) * 0.4f), new Vector3(-0.5f + i * 0.09f, 0.16f, Mathf.Sin(a) * 0.65f), Vector3.right * 0.02f, Shade(straw, 0.8f), straw);
            }
        }

        private static void Wheat(LowPolyMesh m)
        {
            var random = new System.Random(67);
            for (int i = 0; i < 16; i++)
            {
                Vector3 root = new Vector3(Range(random, -0.3f, 0.3f), 0f, Range(random, -0.16f, 0.16f)), tip = root + new Vector3(Range(random, -0.1f, 0.1f), Range(random, 0.6f, 0.82f), Range(random, -0.08f, 0.08f));
                m.Leaves.GrassBlade(root, tip, Vector3.right * 0.018f, Hex("8D7A3A"), Hex("D9B65C"));
                Color grain = Hex("E2BE62");
                grain.a = 0.45f;
                m.Leaves.Leaf(tip, Vector3.up * 0.1f, Vector3.right * 0.032f, Vector3.back, Shade(grain, 0.8f), grain);
                m.Leaves.Leaf(tip, Vector3.up * 0.1f, Vector3.forward * 0.032f, Vector3.right, Shade(grain, 0.8f), grain);
            }
        }

        private static void DryShrub(LowPolyMesh m)
        {
            var random = new System.Random(71);
            for (int i = 0; i < 12; i++)
            {
                float a = i * 2.4f;
                Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), elbow = dir * 0.2f + Vector3.up * Range(random, 0.2f, 0.36f), end = elbow + dir * Range(random, 0.1f, 0.3f) + Vector3.up * Range(random, 0.08f, 0.3f);
                m.Tube(Vector3.zero, elbow, 0.022f, 0.014f, 4, Hex("6B5138"), Hex("8C6C49"));
                m.Tube(elbow, end, 0.014f, 0.003f, 4, Hex("8C6C49"), Hex("B69A6C"));
                m.Tube(elbow, elbow + Vector3.Cross(dir, Vector3.up) * 0.14f + Vector3.up * 0.15f, 0.011f, 0.003f, 4, Hex("8C6C49"), Hex("B69A6C"));
            }
        }

        private static void Agave(LowPolyMesh m)
        {
            for (int i = 0; i < 14; i++)
            {
                float a = i * 2.4f, lift = Mathf.Lerp(0.15f, 0.95f, i / 14f), length = Mathf.Lerp(0.58f, 0.4f, i / 14f);
                Vector3 dir = new Vector3(Mathf.Cos(a), lift, Mathf.Sin(a)).normalized;
                m.Tube(dir * 0.04f, dir * length * 0.45f, 0.05f, 0.07f, 4, Hex("4E6D58"), Hex("7C9A76"));
                m.Tube(dir * length * 0.45f, dir * length, 0.07f, 0f, 4, Hex("7C9A76"), Hex("C3C98F"));
            }
        }

        private static void SnowDrift(LowPolyMesh m)
        {
            Mound(m, Vector3.zero, new Vector3(1.25f, 0.24f, 0.82f), 12, Hex("C8D6E1"));
            Mound(m, new Vector3(0.75f, 0f, 0.3f), new Vector3(0.8f, 0.15f, 0.6f), 13, Hex("C8D6E1"));
        }

        // 바람이 쌓은 눈이나 재. 가장자리가 땅으로 스르르 이어진다
        private static void Mound(LowPolyMesh m, Vector3 center, Vector3 size, int seed, Color color)
        {
            const int sides = 26, rows = 7;
            var rings = new List<Vector3[]>();
            for (int r = 0; r <= rows; r++)
            {
                float t = 1f - r / (float)rows * 0.96f;
                var ring = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    float a = i * Mathf.PI * 2f / sides, reach = t * (1f + 0.13f * Mathf.Sin(a * 2f + seed) + 0.08f * Mathf.Sin(a * 3f + seed * 2.3f));
                    // 꼭대기가 바람 반대쪽으로 치우친다
                    ring[i] = center + new Vector3((Mathf.Cos(a) * reach + (1f - t) * 0.22f) * size.x, Mathf.Pow(1f - t * t, 1.7f) * size.y - 0.045f, Mathf.Sin(a) * reach * size.z);
                }

                rings.Add(ring);
            }

            m.Loft(rings, color, false);
        }

        private static void Obsidian(LowPolyMesh m)
        {
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.35f, height = i == 0 ? 0.85f : 0.36f + i % 3 * 0.14f;
                Vector3 root = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (i == 0 ? 0f : 0.22f), dir = (Vector3.up + root * 1.3f).normalized;
                m.Tube(root - dir * 0.1f, root + dir * height, 0.15f, 0f, 4, Hex("17141E"), Hex("5B5470"), i * 0.4f);
            }
        }

        private static void AshMound(LowPolyMesh m)
        {
            Mound(m, Vector3.zero, new Vector3(1.05f, 0.2f, 0.8f), 15, Hex("4E474A"));
        }

        // 속이 달아오른 작은 분기공
        private static void Vent(LowPolyMesh m)
        {
            m.Tube(Vector3.down * 0.1f, Vector3.up * 0.55f, 0.72f, 0.3f, 9, Shade(Basalt, 0.7f), Shade(Basalt, 1.2f), 0.2f);
            m.Tube(Vector3.up * 0.54f, Vector3.up * 0.56f, 0.24f, 0.23f, 9, Glow(Hex("C8330F"), 0.5f), Glow(Hex("E85A1C"), 0.55f));
            Rubble(m, Basalt, 0.66f, 5, 90, 0.15f);
        }

        private static Prop Trunk(Action<LowPolyMesh> build, float radius, float height) =>
            new Prop { Build = build, Solid = Solid.Trunk, Radius = radius, Height = height };

        private static Prop Round(Action<LowPolyMesh> build, float radius) =>
            new Prop { Build = build, Solid = Solid.Round, Radius = radius, Height = radius * 0.5f };

        private static Prop Decor(Action<LowPolyMesh> build) => new Prop { Build = build, Solid = Solid.None };

        private static void Grass(LowPolyMesh m, int seed, string dark, string light, float height)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < 14; i++)
            {
                float angle = i * 2.4f;
                Vector3 dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 root = dir * Range(random, 0f, 0.16f);
                Vector3 tip = root + dir * Range(random, 0.05f, 0.2f) + Vector3.up * height * Range(random, 0.6f, 1.15f);
                m.Leaves.GrassBlade(root, tip, Vector3.Cross(dir, Vector3.up) * 0.028f, Hex(dark), Hex(light));
            }
        }

        private static void Bones(LowPolyMesh m)
        {
            Color bone = Hex("F3E6CC"), dark = Hex("CDB596");
            for (int i = 0; i < 4; i++)
            {
                float z = i * 0.26f - 0.4f;
                float size = 0.42f - Mathf.Abs(i - 1.3f) * 0.08f;
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 last = new Vector3(side * size * 0.8f, -0.05f, z);
                    for (int s = 1; s <= 4; s++)
                    {
                        float a = s / 4f * 1.35f;
                        Vector3 next = new Vector3(side * size * Mathf.Cos(a) * 0.95f, size * 1.25f * Mathf.Sin(a), z + s * 0.02f);
                        m.Tube(last, next, 0.05f - s * 0.007f, 0.043f - s * 0.007f, 5, dark, bone);
                        last = next;
                    }
                }
            }
        }

        private static void Crystal(LowPolyMesh m, int seed, float scale)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < 6; i++)
            {
                float angle = i * 1.1f;
                float lean = i == 0 ? 0f : Range(random, 0.18f, 0.42f);
                float height = (i == 0 ? 1.25f : Range(random, 0.5f, 0.95f)) * scale;
                float radius = height * 0.16f;
                Vector3 dir = new Vector3(Mathf.Cos(angle) * lean, 1f, Mathf.Sin(angle) * lean).normalized;
                Vector3 root = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (i == 0 ? 0f : 0.17f * scale);
                Vector3 shoulder = root + dir * height * 0.72f;
                Color deep = Glow(Hex("4F9BD6"), 0.05f), bright = Glow(Hex("BDEBFA"), 0.12f);
                m.Tube(root - dir * 0.1f, shoulder, radius * 0.8f, radius, 6, deep, bright);
                m.Tube(shoulder, root + dir * height, radius, 0f, 6, bright, Glow(Snow, 0.15f));
            }
        }

        private static void Starfish(LowPolyMesh m)
        {
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.2566f;
                m.Tube(Vector3.up * 0.03f, new Vector3(Mathf.Cos(a) * 0.17f, 0.015f, Mathf.Sin(a) * 0.17f), 0.055f, 0.012f, 5, Hex("F07A55"), Hex("FFB07A"));
            }
        }

        private static void Shell(LowPolyMesh m)
        {
            for (int i = 0; i < 6; i++)
            {
                float a = -0.9f + i * 0.36f;
                m.Tube(new Vector3(0f, 0.02f, 0f), new Vector3(Mathf.Sin(a) * 0.14f, 0.05f, Mathf.Cos(a) * 0.14f), 0.015f, 0.035f, 5, Hex("E8A9A0"), Hex("FFF0E2"));
            }
        }
    }
}
