using System;
using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>나무·바위·선인장 같은 소품 모델.</summary>
    public static class PropModels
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
        private static readonly Color Basalt = Hex("4E475A");
        private static readonly Color Snow = Hex("DDE7EF");

        public static Dictionary<string, Prop> All()
        {
            return new Dictionary<string, Prop>
            {
                ["Tree_A"] = Trunk(m => Tree(m, 1, 1.25f), 0.24f, 1.9f),
                ["Tree_B"] = Trunk(m => Tree(m, 2, 1.0f), 0.22f, 1.6f),
                ["Tree_Autumn"] = Trunk(m => Tree(m, 5, 1.05f, "7E4427", "C98A3E"), 0.22f, 1.6f),
                ["Bush"] = new Prop { Build = Bush, Solid = Solid.Round, Radius = 0.36f, Height = 0.15f },
                ["Grass"] = Decor(m => Grass(m, 3, "4B6A36", "98A552", 0.36f)),
                ["Flower_White"] = Decor(m => Flowers(m, 7, "FFF6E8", "F5C24C")),
                ["Flower_Violet"] = Decor(m => Flowers(m, 9, "A98BE8", "FFE58A")),
                ["Boulder_Slate"] = Round(m => Boulder(m, Slate, 11, true), 0.5f),
                ["Crag_Slate"] = Round(m => Crag(m, Slate, 13, "77853F"), 0.85f),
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
                ["DeadTree"] = Trunk(DeadTree, 0.18f, 1.3f),
                ["SeaRock"] = Decor(SeaRock),
                ["Starfish"] = Decor(Starfish),
                ["Shell"] = Decor(Shell),
                // 섬마다 무리 지어 놓는 작은 것들
                ["Thicket"] = Round(Thicket, 0.7f),
                ["Fern"] = Decor(Fern),
                ["TallGrass"] = Decor(TallGrass),
                ["Mushroom"] = Decor(m => Mushrooms(m, "B4523C", "E8D9B8")),
                ["Log"] = Round(m => Log(m, "4F3B33", "7A6150", "6F8440"), 0.42f),
                ["Stump"] = Round(Stump, 0.36f),
                ["Sapling"] = Trunk(m => Tree(m, 9, 0.55f), 0.12f, 0.8f),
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
                ["Vent"] = Round(Vent, 0.5f)
            };
        }

        // 여러 덩어리가 엉킨 큰 수풀
        private static void Thicket(LowPolyMesh m)
        {
            Color d = Hex("26452A"), l = Hex("7C9548");
            for (int i = 0; i < 6; i++)
            {
                float angle = i * 1.25f, reach = i == 0 ? 0f : 0.62f, size = i == 0 ? 0.74f : 0.46f + i % 3 * 0.07f;
                Vector3 at = new Vector3(Mathf.Cos(angle) * reach, size * 0.72f, Mathf.Sin(angle) * reach), radius = new Vector3(size, size * 0.86f, size);
                m.Blob(at, radius * 0.75f, Shade(d, 0.6f), Shade(d, 0.9f), 11 + i, 0.1f, 2);
                m.LeafCluster(at, radius, d, Color.Lerp(l, d, i % 3 * 0.18f), 150, 0.115f, 21 + i, 0.4f);
            }

            for (int i = 0; i < 7; i++)
            {
                float a = i * 2.4f;
                m.Blob(new Vector3(Mathf.Cos(a) * 0.85f, 0.35f + i % 3 * 0.28f, Mathf.Sin(a) * 0.85f), Vector3.one * 0.045f, Hex("B3402F"), Hex("DE6A4C"), i, 0f, 1);
            }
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

        private static void Mushrooms(LowPolyMesh m, string cap, string stem)
        {
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 1.9f, size = 0.5f + (i * 3 % 5) * 0.14f;
                Vector3 at = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (0.08f + i * 0.055f), top = at + new Vector3(0.02f, 0.24f * size, 0f);
                m.Tube(at + Vector3.down * 0.03f, top, 0.045f * size, 0.035f * size, 6, Shade(Hex(stem), 0.85f), Hex(stem));
                m.Tube(top, top + Vector3.up * 0.11f * size, 0.15f * size, 0.05f * size, 9, Shade(Hex(cap), 0.75f), Hex(cap));
                for (int k = 0; k < 3; k++) m.Blob(top + new Vector3(Mathf.Cos(k * 2.1f) * 0.08f * size, 0.075f * size, Mathf.Sin(k * 2.1f) * 0.08f * size), Vector3.one * 0.018f, Hex("F6EBD2"), Hex("F6EBD2"), k, 0f, 1);
            }
        }

        // 쓰러진 통나무. 윗면에 이끼나 눈이 덮인다
        private static void Log(LowPolyMesh m, string dark, string light, string cover)
        {
            Vector3 a = new Vector3(-0.85f, 0.2f, 0.08f), b = new Vector3(0.85f, 0.24f, -0.08f);
            m.Tube(a, b, 0.24f, 0.2f, 9, Hex(dark), Hex(light));
            m.Tube(a + Vector3.left * 0.01f, a + Vector3.left * 0.03f, 0.18f, 0.17f, 9, Shade(Hex(light), 1.35f), Shade(Hex(light), 1.35f));
            m.Tube(b + Vector3.right * 0.01f, b + Vector3.right * 0.03f, 0.15f, 0.14f, 9, Shade(Hex(light), 1.35f), Shade(Hex(light), 1.35f));
            m.Tube(new Vector3(0.2f, 0.3f, 0f), new Vector3(0.42f, 0.66f, 0.14f), 0.07f, 0.03f, 6, Hex(dark), Hex(light));
            if (cover == null) return;
            m.Blob(new Vector3(-0.3f, 0.41f, 0.03f), new Vector3(0.42f, 0.07f, 0.16f), Shade(Hex(cover), 0.75f), Hex(cover), 4, 0.15f, 2);
            m.Blob(new Vector3(0.5f, 0.42f, -0.05f), new Vector3(0.24f, 0.06f, 0.13f), Shade(Hex(cover), 0.75f), Hex(cover), 6, 0.15f, 2);
        }

        private static void Stump(LowPolyMesh m)
        {
            m.Tube(Vector3.down * 0.1f, Vector3.up * 0.42f, 0.34f, 0.27f, 10, Bark, BarkLight);
            m.Tube(Vector3.up * 0.42f, Vector3.up * 0.44f, 0.24f, 0.23f, 10, Hex("B08D66"), Hex("C9A67A"));
            m.Tube(Vector3.up * 0.44f, Vector3.up * 0.446f, 0.12f, 0.115f, 9, Hex("94704E"), Hex("94704E"));
            for (int i = 0; i < 5; i++) m.Tube(new Vector3(Mathf.Cos(i * 1.257f) * 0.52f, -0.06f, Mathf.Sin(i * 1.257f) * 0.52f), Vector3.up * 0.18f, 0.03f, 0.13f, 6, Bark, Bark);
            m.Blob(new Vector3(-0.2f, 0.22f, -0.2f), new Vector3(0.14f, 0.12f, 0.12f), Hex("4E6B35"), Hex("8A9A4C"), 3, 0.2f, 2);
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

        private static void FrostBush(LowPolyMesh m)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector3 at = new Vector3((i - 1) * 0.28f, 0.24f - Mathf.Abs(i - 1) * 0.06f, i % 2 * 0.12f), radius = Vector3.one * (0.38f - Mathf.Abs(i - 1) * 0.08f);
                m.Blob(at, radius * 0.72f, Hex("3E5C66"), Hex("6E8D96"), 14 + i, 0.1f, 2);
                m.LeafCluster(at, radius, Hex("7FA0AE"), Snow, 110, 0.08f, 31 + i, 0.15f);
            }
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
            for (int i = 0; i < 5; i++) m.Rock(new Vector3(Mathf.Cos(i * 1.257f) * 0.62f, 0.05f, Mathf.Sin(i * 1.257f) * 0.62f), Vector3.one * 0.2f, Basalt, i + 90, 9, i * 40f, 1);
        }

        private static Prop Trunk(Action<LowPolyMesh> build, float radius, float height) =>
            new Prop { Build = build, Solid = Solid.Trunk, Radius = radius, Height = height };

        private static Prop Round(Action<LowPolyMesh> build, float radius) =>
            new Prop { Build = build, Solid = Solid.Round, Radius = radius, Height = radius * 0.5f };

        private static Prop Decor(Action<LowPolyMesh> build) => new Prop { Build = build, Solid = Solid.None };

        private static void Tree(LowPolyMesh m, int seed, float scale, string dark = "2F4A2C", string light = "8E9F4C")
        {
            var random = new System.Random(seed);
            scale *= 1.55f;
            Vector3 bend = new Vector3(Range(random, -0.22f, 0.22f), 0.75f, Range(random, -0.14f, 0.14f)) * scale;
            Vector3 top = bend + new Vector3(Range(random, -0.2f, 0.2f), 0.55f, 0f) * scale;
            m.Tube(Vector3.down * 0.15f, bend, 0.15f * scale, 0.1f * scale, 8, Bark, BarkLight);
            m.Tube(bend, top, 0.1f * scale, 0.06f * scale, 8, BarkLight, BarkLight);
            for (int i = 0; i < 4; i++)
            {
                float angle = i * 1.6f + seed;
                m.Tube(new Vector3(Mathf.Cos(angle) * 0.34f, -0.1f, Mathf.Sin(angle) * 0.34f) * scale, Vector3.up * 0.26f * scale, 0.02f, 0.07f * scale, 5, Bark, Bark);
            }

            Color d = Hex(dark), l = Hex(light);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 1.2566f + Range(random, -0.35f, 0.35f);
                float size = Range(random, 0.42f, 0.58f) * scale;
                Vector3 at = i == 0
                    ? top + Vector3.up * 0.5f * scale
                    : top + new Vector3(Mathf.Cos(angle) * 0.5f, Range(random, -0.02f, 0.34f), Mathf.Sin(angle) * 0.46f) * scale;
                m.Tube(bend, at, 0.05f * scale, 0.02f * scale, 5, Bark, BarkLight);
                var radius = new Vector3(size, size * 0.74f, size);
                m.Blob(at, radius * 0.72f, Shade(d, 0.6f), Shade(d, 0.9f), seed * 7 + i, 0.1f, 2);
                m.LeafCluster(at, radius, d, Color.Lerp(l, d, Range(random, 0f, 0.3f)), 240, 0.088f * scale, seed * 13 + i, 0.55f);
            }
        }

        private static void Bush(LowPolyMesh m)
        {
            Color d = Hex("33502F"), l = Hex("839650");
            Vector4[] lumps = { new Vector4(0f, 0.24f, 0f, 0.42f), new Vector4(0.34f, 0.16f, 0.1f, 0.3f), new Vector4(-0.3f, 0.15f, -0.12f, 0.29f) };
            for (int i = 0; i < lumps.Length; i++)
            {
                Vector3 at = lumps[i], radius = new Vector3(lumps[i].w, lumps[i].w * 0.8f, lumps[i].w);
                m.Blob(at, radius * 0.75f, Shade(d, 0.6f), Shade(d, 0.9f), 3 + i, 0.1f, 2);
                m.LeafCluster(at, radius, d, l, 160, 0.082f, 5 + i, 0.3f);
            }
        }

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

        private static void Flowers(LowPolyMesh m, int seed, string petal, string heart)
        {
            var random = new System.Random(seed);
            Grass(m, seed, "4B6A36", "8A9A50", 0.22f);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 1.35f + seed;
                float distance = Range(random, 0.08f, 0.26f);
                Vector3 at = new Vector3(Mathf.Cos(angle) * distance, Range(random, 0.2f, 0.32f), Mathf.Sin(angle) * distance);
                m.Tube(new Vector3(at.x * 0.6f, 0f, at.z * 0.6f), at, 0.012f, 0.01f, 3, Hex("4F8A3C"), Hex("4F8A3C"));
                for (int p = 0; p < 5; p++)
                {
                    float a = p * 1.2566f;
                    m.Blob(at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.045f, new Vector3(0.035f, 0.016f, 0.035f), Shade(Hex(petal), 0.85f), Hex(petal), i, 0f, 1);
                }

                m.Blob(at + Vector3.up * 0.012f, Vector3.one * 0.025f, Hex(heart), Hex(heart), i, 0f, 1);
            }
        }

        private static void Boulder(LowPolyMesh m, Color color, int seed, bool moss)
        {
            m.Rock(new Vector3(0f, 0.26f, 0f), new Vector3(0.52f, 0.44f, 0.47f), color, seed);
            m.Rock(new Vector3(0.42f, 0.1f, -0.2f), new Vector3(0.22f, 0.19f, 0.2f), color, seed + 1);
            if (moss) m.Blob(new Vector3(-0.08f, 0.56f, 0.04f), new Vector3(0.3f, 0.09f, 0.26f), Hex("4E6B35"), Hex("8A9A4C"), seed, 0.2f);
        }

        private static void Crag(LowPolyMesh m, Color color, int seed, string topColor)
        {
            m.Rock(new Vector3(0f, 0.55f, 0f), new Vector3(0.75f, 1.15f, 0.68f), color, seed, 17);
            m.Rock(new Vector3(0.62f, 0.25f, -0.15f), new Vector3(0.5f, 0.68f, 0.48f), color, seed + 1);
            m.Rock(new Vector3(-0.55f, 0.15f, -0.3f), new Vector3(0.42f, 0.5f, 0.4f), color, seed + 2);
            m.Blob(new Vector3(0f, 1.44f, 0f), new Vector3(0.44f, 0.12f, 0.4f), Shade(Hex(topColor), 0.7f), Hex(topColor), seed, 0.2f);
            m.Blob(new Vector3(0.62f, 0.78f, -0.15f), new Vector3(0.3f, 0.09f, 0.29f), Shade(Hex(topColor), 0.7f), Hex(topColor), seed + 1, 0.2f);
        }

        private static void Reed(LowPolyMesh m)
        {
            Grass(m, 41, "48683C", "95A45A", 0.7f);
            for (int i = 0; i < 3; i++)
            {
                Vector3 at = new Vector3(Mathf.Cos(i * 2.1f) * 0.1f, 0f, Mathf.Sin(i * 2.1f) * 0.1f);
                Vector3 top = at * 1.6f + Vector3.up * (0.55f + i * 0.09f);
                m.Tube(at, top, 0.012f, 0.01f, 4, Hex("6E8F4A"), Hex("6E8F4A"));
                m.Tube(top, top + Vector3.up * 0.16f, 0.032f, 0.028f, 6, Hex("7C4B33"), Hex("95603E"));
            }
        }

        private static void Palm(LowPolyMesh m)
        {
            Vector3 previous = Vector3.down * 0.1f;
            for (int i = 1; i <= 7; i++)
            {
                float t = i / 7f;
                Vector3 next = new Vector3(0.42f * t * t, 1.75f * t, 0f);
                m.Tube(previous, next, 0.13f - 0.05f * t, 0.1f - 0.05f * t, 7, Hex("8A6148"), Hex("C09468"));
                previous = next;
            }

            for (int i = 0; i < 8; i++)
            {
                float angle = i * 0.785f + 0.2f;
                Vector3 dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 side = Vector3.Cross(Vector3.up, dir);
                Vector3 last = previous;
                for (int s = 1; s <= 5; s++)
                {
                    float t = s / 5f;
                    Vector3 next = previous + dir * (0.95f * t) + Vector3.up * (0.3f * Mathf.Sin(t * 2.6f) - 0.42f * t * t);
                    float w0 = 0.19f * Mathf.Sin(((s - 1) / 5f * 0.85f + 0.12f) * Mathf.PI);
                    float w1 = 0.19f * Mathf.Sin((t * 0.85f + 0.12f) * Mathf.PI);
                    Color color = Color.Lerp(Hex("41663F"), Hex("9CAB55"), t);
                    Vector3 droop = Vector3.down * 0.07f;
                    m.Quad(last, next, next + side * w1 + droop, last + side * w0 + droop, color);
                    m.Quad(last, last + side * w0 + droop, next + side * w1 + droop, next, Shade(color, 0.7f));
                    m.Quad(last, last - side * w0 + droop, next - side * w1 + droop, next, Shade(color, 0.92f));
                    m.Quad(last, next, next - side * w1 + droop, last - side * w0 + droop, Shade(color, 0.7f));
                    last = next;
                }
            }

            for (int i = 0; i < 3; i++)
                m.Blob(previous + new Vector3(Mathf.Cos(i * 2.1f), -0.8f, Mathf.Sin(i * 2.1f)) * 0.11f, Vector3.one * 0.085f, Hex("6A4030"), Hex("9A6444"), i, 0.05f, 2);
        }

        private static void Cactus(LowPolyMesh m, bool tall)
        {
            Color d = Hex("3A5F4A"), l = Hex("7D9A62");
            float height = tall ? 1.25f : 0.75f;
            Column(m, Vector3.down * 0.05f, Vector3.up * height, 0.19f, d, l);
            Arm(m, 1f, height * 0.45f, 0.34f, height * 0.38f, d, l);
            if (tall) Arm(m, -1f, height * 0.6f, 0.31f, height * 0.26f, d, l);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.2566f;
                m.Blob(Vector3.up * (height + 0.16f) + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.06f, new Vector3(0.055f, 0.035f, 0.055f), Hex("D9507A"), Hex("FF9CB4"), i, 0f, 1);
            }
        }

        private static void Arm(LowPolyMesh m, float side, float height, float reach, float up, Color d, Color l)
        {
            Vector3 elbow = new Vector3(side * reach, height + 0.05f, 0f);
            m.Tube(Vector3.up * height, elbow, 0.1f, 0.11f, 8, d, d);
            m.Blob(elbow, Vector3.one * 0.13f, d, l, 2, 0f);
            Column(m, elbow, elbow + Vector3.up * up, 0.12f, d, l);
        }

        private static void Column(LowPolyMesh m, Vector3 from, Vector3 to, float radius, Color d, Color l)
        {
            m.Tube(from, to, radius, radius, 10, d, l);
            m.Blob(to, new Vector3(radius, radius * 0.85f, radius), l, l, 1, 0f);
        }

        // 가로 줄무늬가 있는 사암 기둥
        private static void Layered(LowPolyMesh m, int seed)
        {
            string[] bands = { "A85F45", "D08A55", "E5AC6E", "BE7049", "E0A266", "EFC58A" };
            var random = new System.Random(seed);
            float y = -0.1f;
            for (int i = 0; i < bands.Length; i++)
            {
                float height = Range(random, 0.26f, 0.38f);
                float radius = Mathf.Lerp(0.85f, 0.52f, i / 5f) + Range(random, -0.06f, 0.1f);
                m.Tube(new Vector3(0f, y, 0f), new Vector3(Range(random, -0.05f, 0.05f), y + height, 0f), radius, radius * 0.93f, 9, Shade(Hex(bands[i]), 0.9f), Hex(bands[i]), 0.15f);
                y += height;
            }

            m.Rock(new Vector3(0.85f, 0.12f, -0.35f), new Vector3(0.36f, 0.32f, 0.34f), Sandstone, seed);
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

        private static void Pine(LowPolyMesh m, float scale)
        {
            scale *= 1.5f;
            m.Tube(Vector3.down * 0.1f, Vector3.up * 1.9f * scale, 0.11f * scale, 0.03f, 8, Bark, BarkLight);
            var random = new System.Random(Mathf.RoundToInt(scale * 100f));
            for (int i = 0; i < 6; i++)
            {
                float y = (0.38f + i * 0.29f) * scale, radius = (0.72f - i * 0.105f) * scale;
                m.Tube(Vector3.up * y, Vector3.up * (y + 0.42f * scale), radius * 0.72f, 0.02f, 9, Shade(Hex("1F3F42"), 0.7f), Hex("2A5250"), 0.2f);
                int needles = 26 - i * 2;
                for (int n = 0; n < needles; n++)
                {
                    float angle = n * 6.2832f / needles + i * 0.5f + Range(random, -0.1f, 0.1f);
                    var dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    Vector3 tip = dir * (radius * Range(random, 0.85f, 1.12f)) + Vector3.up * (y - 0.05f * scale), root = Vector3.up * (y + 0.3f * scale) + dir * (radius * 0.2f);
                    Vector3 normal = (dir + Vector3.up).normalized;
                    Color snow = Color.Lerp(Hex("B9CEDF"), Snow, Range(random, 0f, 1f)), green = Hex("2C5553");
                    snow.a = 0.3f; green.a = 0.35f;
                    m.Leaves.Leaf((tip + root) * 0.5f, (tip - root) * 0.5f, Vector3.Cross(dir, Vector3.up) * (radius * 0.17f), normal, n % 3 == 0 ? green : snow, n % 3 == 0 ? Shade(green, 1.4f) : Shade(snow, 0.82f));
                }
            }
        }

        private static void SnowBoulder(LowPolyMesh m)
        {
            m.Rock(new Vector3(0f, 0.22f, 0f), new Vector3(0.5f, 0.42f, 0.46f), Hex("7F8FAE"), 37);
            m.Blob(new Vector3(0f, 0.47f, 0f), new Vector3(0.42f, 0.17f, 0.38f), Hex("CBDDEF"), Snow, 6, 0.12f);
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

        private static void Columns(LowPolyMesh m)
        {
            var random = new System.Random(43);
            for (int i = 0; i < 9; i++)
            {
                float angle = i * 2.4f, distance = 0.19f * Mathf.Sqrt(i) * 1.15f;
                Vector3 root = new Vector3(Mathf.Cos(angle) * distance, -0.1f, Mathf.Sin(angle) * distance);
                float height = Range(random, 0.9f, 1.5f) - distance * 1.1f;
                m.Tube(root, root + Vector3.up * height, 0.21f, 0.2f, 6, Shade(Basalt, 0.75f), Shade(Basalt, 1.35f));
            }
        }

        private static void EmberRock(LowPolyMesh m)
        {
            m.Rock(new Vector3(0f, 0.2f, 0f), new Vector3(0.44f, 0.4f, 0.4f), Basalt, 47);
            m.Rock(new Vector3(0.02f, 0.2f, 0f), new Vector3(0.4f, 0.37f, 0.415f), Glow(Hex("F0501E"), 0.35f), 53, 9);
        }

        private static void DeadTree(LowPolyMesh m)
        {
            Color d = Hex("3B323D"), l = Hex("6B5A62");
            Vector3 fork = new Vector3(0.05f, 0.6f, 0f);
            m.Tube(Vector3.down * 0.1f, fork, 0.14f, 0.09f, 6, d, l);
            Branch(m, fork, new Vector3(0.42f, 1.15f, 0.1f), new Vector3(0.6f, 1.6f, 0f), l);
            Branch(m, fork, new Vector3(-0.3f, 1.05f, -0.1f), new Vector3(-0.62f, 1.32f, -0.15f), l);
            Branch(m, fork, new Vector3(0.02f, 1.2f, 0.2f), new Vector3(-0.1f, 1.7f, 0.3f), l);
        }

        private static void Branch(LowPolyMesh m, Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            m.Tube(a, b, 0.075f, 0.045f, 5, color, color);
            m.Tube(b, c, 0.045f, 0f, 5, color, color);
            m.Tube(b, b + (c - a) * 0.25f + Vector3.up * 0.1f, 0.03f, 0f, 4, color, color);
        }

        private static void SeaRock(LowPolyMesh m)
        {
            m.Rock(new Vector3(0f, -0.1f, 0f), new Vector3(0.7f, 0.75f, 0.6f), Slate, 59);
            m.Rock(new Vector3(0.65f, -0.15f, 0.2f), new Vector3(0.42f, 0.45f, 0.4f), Slate, 61);
            m.Blob(new Vector3(-0.03f, 0.5f, 0f), new Vector3(0.36f, 0.1f, 0.3f), Hex("4E6B35"), Hex("8A9A4C"), 8, 0.2f);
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
