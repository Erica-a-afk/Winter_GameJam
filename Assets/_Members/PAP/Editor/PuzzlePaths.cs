using System;
using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;
using Object = UnityEngine.Object;

namespace PAP.EditorTools
{
    /// <summary>항아리에 담은 것을 부으면 열리는 길들. 오아시스 판자길, 시든 덤불, 얼음 다리, 용암 돌길, 빙벽과 돌거북.</summary>
    public static class PuzzlePaths
    {
        /// <summary>떠오르기 전과 뒤의 자세가 다른 길 조각.</summary>
        private class Piece
        {
            public Vector3 Start, End;
            public Quaternion StartTurn = Quaternion.identity, EndTurn = Quaternion.identity;
            public Vector3 StartScale = Vector3.one;
            public Action<LowPolyMesh> Build;
        }

        // x축이 A에서 B로 향하는 틀에 조각을 놓고, 떠오르기 전에는 거북이만 막는다
        private static RisingPath Create(IslandSite site, string name, IslandPlan.Passage passage, float level, float width, WalkZone zone, Color spray, bool isFloating, Func<float, float> surface, List<Piece> pieces)
        {
            Vector2 middle = (passage.A + passage.B) * 0.5f, way = passage.B - passage.A;
            float half = way.magnitude * 0.5f;
            Transform holder = BuildKit.Child(site.Root, name, new Vector3(middle.x, level, middle.y));
            holder.localRotation = Quaternion.Euler(0f, -Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg, 0f);
            site.Deck(holder.gameObject, half, width, surface);
            var deck = holder.GetComponent<MeshCollider>();
            deck.enabled = false;
            BoxCollider gap = site.TurtleBlock(holder, Vector3.up, new Vector3(half * 2f - 1.2f, 6f, width + 0.6f));

            var parts = new List<Object>();
            var targets = new List<Object>();
            foreach (Piece piece in pieces)
            {
                GameObject part = BuildKit.Model(holder, "Piece", site.MeshName(name), piece.Start, 0f, piece.Build);
                part.transform.localRotation = piece.StartTurn;
                part.transform.localScale = piece.StartScale;
                Transform target = BuildKit.Child(holder, "Target", piece.End);
                target.localRotation = piece.EndTurn;
                parts.Add(part.transform);
                targets.Add(target);
            }

            ParticleSystem burst = BuildKit.CreateBurst(holder, "Spray", spray, 90, 3.2f);
            var path = holder.gameObject.AddComponent<RisingPath>();
            BuildKit.SetFields(path, ("deck", deck), ("gapBlocker", gap), ("zone", zone), ("spray", burst));
            BuildKit.SetFlag(path, "isFloating", isFloating);
            BuildKit.SetArray(path, "pieces", parts);
            BuildKit.SetArray(path, "targets", targets);
            return path;
        }

        /// <summary>마른 오아시스 바닥에 흩어져 있다가 물이 차면 양쪽 둑을 잇는 판자길.</summary>
        public static RisingPath Raft(IslandSite site, IslandPlan.Passage passage, float waterLevel)
        {
            const float lift = 0.15f, gangway = 3f, bedDrop = -1f;
            float level = waterLevel + lift, half = Vector2.Distance(passage.A, passage.B) * 0.5f;
            float drop = site.Plan.Height(passage.A) + 0.04f - level, slope = -Mathf.Atan2(drop, gangway) * Mathf.Rad2Deg;
            float Surface(float x) => Mathf.Lerp(drop, 0f, (half - Mathf.Abs(x)) / gangway);

            // 양쪽 둑에 비스듬히 걸치는 발판
            var pieces = new List<Piece>();
            for (int s = -1; s <= 1; s += 2)
            {
                int seed = 3 + s;
                pieces.Add(new Piece
                {
                    Start = new Vector3(s * (half - 4.4f), bedDrop + 0.1f, 1.9f), StartTurn = Quaternion.Euler(5f, 38f * s, 6f),
                    End = new Vector3(s * (half - gangway * 0.5f), drop * 0.5f - 0.07f, 0f), EndTurn = Quaternion.Euler(0f, 0f, -s * slope), Build = m => Planks(m, gangway + 0.2f, 2f, seed)
                });
            }

            const int count = 8;
            float length = (half - gangway) * 2f / count;
            for (int i = 0; i < count; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                var end = new Vector3(-half + gangway + (i + 0.5f) * length, -0.07f, side * 0.05f);
                int seed = i + 5;
                pieces.Add(new Piece
                {
                    Start = new Vector3(end.x + 0.2f, bedDrop, side * 1.1f), StartTurn = Quaternion.Euler(side * 7f, 24f * side + i * 9f, i * 3f - 4f),
                    End = end, EndTurn = Quaternion.Euler(0f, side * 2.5f, 0f), Build = m => Planks(m, length - 0.06f, 2.15f, seed)
                });
            }

            return Create(site, "RaftBridge", passage, level, 2.1f, null, new Color(0.86f, 0.97f, 1f, 0.35f), true, Surface, pieces);
        }

        // 가로대 두 개에 널빤지를 얹은 뗏목 한 장. x축 방향으로 길다
        private static void Planks(LowPolyMesh m, float length, float width, int seed)
        {
            int boards = Mathf.Max(3, Mathf.RoundToInt(length / 0.42f));
            for (int i = 0; i < boards; i++)
            {
                float x = -length * 0.5f + (i + 0.5f) * length / boards;
                m.Slab(new Vector3(x, 0f, ((i + seed) % 3 - 1) * 0.05f), new Vector3(length / boards * 0.93f, 0.14f, width - (i * 5 + seed) % 4 * 0.09f), ((i + seed) % 3 - 1) * 1.6f,
                    Shade((i + seed) % 4 == 0 ? Structures.WoodLight : Structures.Wood, 0.86f + (i + seed) % 3 * 0.1f), i + seed, 0.025f, 0.03f);
            }

            for (int s = -1; s <= 1; s += 2)
            {
                m.Tube(new Vector3(-length * 0.5f, -0.13f, s * width * 0.3f), new Vector3(length * 0.5f, -0.13f, s * width * 0.3f), 0.09f, 0.09f, 6, Structures.Wood, Structures.WoodLight);
                m.Tube(new Vector3(-length * 0.32f, 0.075f, s * width * 0.3f - 0.16f), new Vector3(-length * 0.32f, 0.075f, s * width * 0.3f + 0.16f), 0.045f, 0.045f, 6, Hex("B79A68"), Hex("CDB888"));
            }
        }

        /// <summary>얼음 섬을 가른 깊은 틈. 물을 부으면 그 자리에서 얼어 다리가 된다.</summary>
        public static void FrostBridge(IslandSite site, IslandPlan.Passage passage)
        {
            float level = site.BridgeBase(passage.A, passage.B), half = Vector2.Distance(passage.A, passage.B) * 0.5f;
            var pieces = new List<Piece>();
            const int count = 8;
            for (int i = 0; i < count; i++)
            {
                float x = Mathf.Lerp(-half + 0.3f, half - 0.3f, (i + 0.5f) / count), width = (half * 2f - 0.4f) / count;
                int seed = 60 + i;
                pieces.Add(new Piece
                {
                    // 흘러온 물이 그 자리에서 얼어 붙으며 두꺼워진다. 고드름은 아래로 자란다
                    Start = new Vector3(x, 0f, 0f), StartScale = Vector3.zero, End = new Vector3(x, 0f, 0f),
                    Build = m =>
                    {
                        Color ice = Glow(Hex("9CCFE6"), 0.1f);
                        m.Slab(new Vector3(0f, -0.14f, 0f), new Vector3(width * 1.03f, 0.32f, 2.5f + seed % 3 * 0.14f), 0f, ice, seed, 0.05f, 0.05f);
                        // 아래로 자란 고드름
                        for (int k = -1; k <= 1; k++) m.Tube(new Vector3(0f, -0.28f, k * 0.8f), new Vector3(0.05f * k, -1f - (seed * 3 + k) % 4 * 0.35f, k * 0.72f), 0.26f, 0f, 6, Shade(ice, 0.95f), Hex("D7EEF6"));
                    }
                });
            }

            RisingPath path = Create(site, "FrostBridge", passage, level, 2.1f, site.Zone("Lake"), new Color(0.8f, 0.94f, 1f, 0.4f), false, _ => 0.02f, pieces);
            // 부은 물이 이쪽 기슭에서 건너편까지 흘러 나가는 물줄기. 얼음이 다 자라면 사라진다
            GameObject flow = BuildKit.Model(path.transform, "PouredWater", site.MeshName("PouredWater"), new Vector3(-half, 0f, 0f), 0f, m =>
            {
                Color water = Glow(Hex("5FB4D2"), 0.14f), foam = Glow(Hex("D3EEF5"), 0.14f);
                const int steps = 14;
                float Edge(int k, float s) => s * (0.72f + Mathf.Sin(k * 1.9f + s) * 0.16f);
                for (int k = 0; k < steps; k++)
                {
                    float x0 = half * 2f * k / steps, x1 = half * 2f * (k + 1) / steps;
                    m.Quad(new Vector3(x0, 0.05f, Edge(k, -1f)), new Vector3(x0, 0.05f, Edge(k, 1f)), new Vector3(x1, 0.05f, Edge(k + 1, 1f)), new Vector3(x1, 0.05f, Edge(k + 1, -1f)), k % 3 == 0 ? foam : water);
                    // 양옆으로 틈 아래까지 흘러넘친다
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Vector3 a = new Vector3(x0, 0.05f, Edge(k, s)), b = new Vector3(x1, 0.05f, Edge(k + 1, s)), drop = new Vector3(0f, -1.1f - k * 5 % 4 * 0.5f, s * 0.22f);
                        m.Quad(a, b, b + drop, a + drop, water);
                        m.Quad(b, a, a + drop, b + drop, water);
                    }
                }
            });
            BuildKit.NoShadow(flow);
            flow.transform.localScale = new Vector3(0f, 1f, 1f);
            BuildKit.SetFields(path, ("flow", flow.transform));
            // 오래전에 이 자리에서 흐르다 얼어붙은 물. 양쪽 기슭에 짧게 남아, 물이 닿으면 어떻게 되는지 보여 준다
            for (int s = -1; s <= 1; s += 2)
            {
                BuildKit.Model(path.transform, "OldIce", site.MeshName("OldIce"), new Vector3(s * (half - 0.75f), -0.16f, 0f), s < 0 ? 0f : 180f, m =>
                {
                    Color old = Glow(Hex("8CC1DB"), 0.08f);
                    for (int k = -2; k <= 2; k++)
                    {
                        float reach = 0.75f + (k * k * 3 + 2) % 4 * 0.2f;
                        m.Slab(new Vector3(reach * 0.5f - 0.3f, 0f, k * 0.5f), new Vector3(reach, 0.2f, 0.54f), k * 4f, Shade(old, 0.94f + (k + 2) % 3 * 0.05f), k + 9, 0.05f, 0.04f);
                        m.Tube(new Vector3(reach - 0.42f, -0.06f, k * 0.5f), new Vector3(reach - 0.3f, -1.1f - (k + 2) * 3 % 4 * 0.4f, k * 0.5f), 0.2f, 0f, 6, old, Hex("D7EEF6"));
                    }
                });
            }

            // 틈 위를 지나는 항아리는 높이 날아도 걸리게 넉넉히 잡는다
            BoxCollider sensor = site.Trigger(path.transform, "PourSensor", new Vector3(0f, 1.5f, 0f), new Vector3(4.2f, 8f, 9f));
            Pour(site, sensor.gameObject, JarContent.Water, path, path.transform.localPosition, 24f, 48f);
        }

        /// <summary>용암 앞에서 얼음을 부으면 그 둘레가 검게 굳고 돌길이 솟는다. cooledRadius까지 식는다.</summary>
        public static void BasaltPath(IslandSite site, string name, IslandPlan.Passage passage, WalkZone zone, GameObject lava, float cooledRadius)
        {
            float level = site.BridgeBase(passage.A, passage.B), half = Vector2.Distance(passage.A, passage.B) * 0.5f;
            var pieces = new List<Piece>();
            const int count = 9;
            for (int i = 0; i < count; i++)
            {
                float x = Mathf.Lerp(-half + 0.2f, half - 0.2f, (i + 0.5f) / count);
                int seed = i;
                pieces.Add(new Piece
                {
                    Start = new Vector3(x, -4.6f, 0f), End = new Vector3(x, 0f, 0f),
                    Build = m =>
                    {
                        for (int k = -1; k <= 1; k++)
                        {
                            float top = 0.02f - (seed * 5 + k * 2 + 7) % 4 * 0.025f;
                            Color rock = Shade(Hex("4B454E"), 0.85f + (seed * 3 + k + 4) % 4 * 0.09f);
                            m.Tube(new Vector3(k % 2 * 0.12f, -3f, k * 0.78f), new Vector3(k % 2 * 0.12f, top, k * 0.78f), 0.66f, 0.62f, 6, Glow(Hex("A8391A"), 0.5f), rock, 0.12f * k);
                        }
                    }
                });
            }

            RisingPath path = Create(site, name, passage, level, 2.1f, zone, new Color(0.9f, 0.92f, 0.95f, 0.3f), false, _ => 0.02f, pieces);
            BuildKit.SetFields(path, ("lava", lava.GetComponent<Renderer>()));
            BuildKit.SetNumber(path, "cooledRadius", cooledRadius);
            // 돌길이 날 자리 앞에서 부을 때만 반응한다. 먼 기슭에서 던진 얼음은 그냥 증발한다
            BoxCollider sensor = site.Trigger(path.transform, "PourSensor", new Vector3(0f, 0.5f, 0f), new Vector3(half * 2f - 2f, 7f, 12f));
            Pour(site, sensor.gameObject, JarContent.Ice, path, path.transform.localPosition, 27f, 52f);
        }

        private static readonly Color Bark = Hex("6B4A2F"), VineDark = Hex("34502B"), VineLight = Hex("72904A");

        /// <summary>
        /// 길목을 가로막은 시든 덤불. 바로 앞에서 물을 부으면 메마른 땅에 풀이 번지고, 줄기가 자라 길 위로 아치를 이룬다.
        /// 길은 z축 방향이고 덤불은 x축으로 늘어서 있다. 붓는 쪽은 -z다.
        /// </summary>
        public static void WitheredThicket(IslandSite site, Vector2 at, float yaw, float dryRadius, WalkZone zone)
        {
            const float halfWidth = 2.7f;
            Color dry = Hex("94764A"), dryTip = Hex("C9AE78");
            Transform holder = BuildKit.Child(site.Root, "WitheredThicket", site.Plan.OnGround(at));
            holder.localRotation = Quaternion.Euler(0f, yaw, 0f);
            Vector2 Spot(Vector2 local)
            {
                Vector3 turned = holder.localRotation * new Vector3(local.x, 0f, local.y);
                return at + new Vector2(turned.x, turned.z);
            }

            // 짝을 이루는 시든 줄기와 푸른 줄기. 푸른 줄기는 길 양옆에서 자라 머리 위로 휘어진다
            var withered = new List<Object>();
            var living = new List<Object>();
            const int stems = 18;
            for (int i = 0; i < stems; i++)
            {
                int seed = i;
                float side = i % 2 == 0 ? -1f : 1f, x = Mathf.Lerp(-halfWidth, halfWidth, i * 5 % stems / (stems - 1f)), z = (i * 7 % 5 - 2) * 0.3f;
                GameObject old = BuildKit.Model(holder, "Withered", site.MeshName("WitheredStem"), new Vector3(x, 0f, z), i * 53f, m =>
                {
                    Vector3 knee = new Vector3(0.34f, 0.85f + seed * 7 % 5 * 0.13f, 0.2f), head = new Vector3(-0.2f, 1.7f + seed * 3 % 4 * 0.24f, 0.36f);
                    m.Tube(Vector3.down * 0.15f, knee, 0.17f, 0.12f, 7, Shade(dry, 0.75f), dry);
                    m.Tube(knee, head, 0.12f, 0.03f, 6, dry, dryTip);
                    m.Tube(knee, knee + new Vector3(0.7f, 0.45f, -0.35f), 0.08f, 0.02f, 5, dry, dryTip);
                    m.Tube(knee * 0.6f, knee * 0.6f + new Vector3(-0.75f, 0.5f, 0.1f), 0.08f, 0.02f, 5, dry, dryTip);
                    m.LeafCluster(head, new Vector3(0.28f, 0.2f, 0.28f), Hex("8A6E3E"), dryTip, 12, 0.15f, seed + 40, 0.1f);
                });
                withered.Add(old.transform);

                float foot = side * (halfWidth - 0.1f + i * 3 % 4 * 0.12f), reach = 2.1f + i * 5 % 4 * 0.3f, top = 2.7f + i * 3 % 5 * 0.24f;
                GameObject green = BuildKit.Model(holder, "Living", site.MeshName("LivingStem"), new Vector3(foot, 0f, (i - stems * 0.5f) * 0.24f), 0f, m =>
                {
                    Vector3 At(float t) => new Vector3(-side * reach * t * t + Mathf.Sin(t * 9f + seed) * 0.09f, Mathf.Sin(t * Mathf.PI * 0.56f) * top - 0.12f, Mathf.Cos(t * 7f + seed) * 0.12f);
                    const int parts = 9;
                    for (int k = 0; k < parts; k++) m.Tube(At(k / (float)parts), At((k + 1f) / parts), Mathf.Lerp(0.17f, 0.05f, k / (float)parts), Mathf.Lerp(0.17f, 0.05f, (k + 1f) / parts), 7, Color.Lerp(Bark, VineDark, 0.4f + k * 0.07f), Color.Lerp(Bark, VineLight, 0.4f + k * 0.07f));
                    for (int k = 2; k <= 6; k++) m.LeafCluster(At(k / 6f) + Vector3.up * 0.05f, new Vector3(0.42f, 0.24f, 0.38f), VineDark, Hex("8DB04E"), 26, 0.19f, seed * 7 + k, 0.35f);
                });
                green.SetActive(false);
                living.Add(green.transform);
            }

            // 아치에 피는 꽃
            var flowers = new List<Object>();
            for (int i = 0; i < 16; i++)
            {
                float t = (i + 0.5f) / 16f, x = Mathf.Lerp(-halfWidth, halfWidth, t);
                Color petal = i % 3 == 0 ? Hex("F3D9E6") : i % 3 == 1 ? Hex("FFF6E8") : Hex("E9A9C4");
                int seed = i;
                GameObject flower = BuildKit.Model(holder, "Blossom", site.MeshName("Blossom"), new Vector3(x, 1.9f + Mathf.Sin(t * Mathf.PI) * 1.3f, (i * 5 % 7 - 3) * 0.33f - 0.2f), i * 40f, m =>
                {
                    for (int k = 0; k < 5; k++)
                    {
                        float angle = k * Mathf.PI * 0.4f + seed;
                        m.Blob(new Vector3(Mathf.Cos(angle) * 0.13f, 0f, Mathf.Sin(angle) * 0.13f), new Vector3(0.11f, 0.05f, 0.11f), Shade(petal, 0.85f), petal, k, 0f, 1);
                    }

                    m.Blob(Vector3.up * 0.04f, Vector3.one * 0.07f, Hex("E5B53C"), Hex("FFDF7A"), 9, 0f, 1);
                });
                flower.SetActive(false);
                flowers.Add(flower.transform);
            }

            // 메마른 땅의 마른 풀과, 그 자리를 채우며 번지는 새 풀
            string[] freshKinds = { "TallGrass", "TallGrass", "Fern", "TallGrass", "Flower_White", "TallGrass", "Fern", "Flower_Violet" };
            var dryGrass = new List<Object>();
            var freshGrass = new List<Object>();
            int tufts = Mathf.RoundToInt(dryRadius * dryRadius * 2.1f);
            for (int i = 0; i < tufts; i++)
            {
                float angle = i * 2.4f, reach = dryRadius * Mathf.Sqrt((i + 0.5f) / tufts);
                var local = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                // 가운데 지나다닐 길은 짧은 풀만 난다
                bool isPath = Mathf.Abs(local.x) < 0.9f;
                if (site.Plan.Walkable(Spot(local)) < 0.15f || site.Plan.IsPaved(Spot(local))) continue;
                if (i % 4 == 0 && !isPath) dryGrass.Add(Plant("DryGrass", local, 1f + i % 3 * 0.2f, i, true));
                freshGrass.Add(Plant(isPath ? "Flower_White" : freshKinds[i % freshKinds.Length], local, isPath ? 0.6f : 0.85f + i * 7 % 5 * 0.12f, i, false));
            }

            Transform Plant(string kind, Vector2 local, float scale, int index, bool isShown)
            {
                GameObject plant = BuildKit.Spawn(WorldBuilder.Props[kind], holder);
                plant.transform.localPosition = new Vector3(local.x, site.Plan.Height(Spot(local)) - holder.localPosition.y - 0.04f, local.y);
                plant.transform.localRotation = Quaternion.Euler(0f, index * 77f, 0f);
                plant.transform.localScale = Vector3.one * scale;
                plant.SetActive(isShown);
                return plant.transform;
            }

            // 부은 물이 고였다가 스며드는 웅덩이. 덤불 앞쪽에 생긴다
            GameObject puddle = BuildKit.Model(holder, "Puddle", site.MeshName("ThicketPuddle"), new Vector3(0f, 0.07f, -1.5f), 0f, m =>
            {
                const int sides = 22;
                Vector3 Rim(int k)
                {
                    float angle = k % sides * Mathf.PI * 2f / sides, radius = 2f + Mathf.Sin(angle * 3f + 1f) * 0.3f + Mathf.Sin(angle * 5f) * 0.16f;
                    return new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius * 0.85f);
                }

                // 가운데는 맑고 가장자리는 흙에 젖어 어둡다
                Color water = Glow(Hex("5FA9C4"), 0.12f), wet = Hex("4B5A48");
                for (int k = 0; k < sides; k++)
                {
                    m.Quad(Rim(k) * 0.05f, Rim(k + 1) * 0.05f, Rim(k + 1) * 0.86f, Rim(k) * 0.86f, water);
                    m.Quad(Rim(k + 1) * 0.05f, Rim(k) * 0.05f, Rim(k) * 0.86f, Rim(k + 1) * 0.86f, water);
                    m.Quad(Rim(k) * 0.86f, Rim(k + 1) * 0.86f, Rim(k + 1) + Vector3.down * 0.05f, Rim(k) + Vector3.down * 0.05f, wet);
                    m.Quad(Rim(k + 1) * 0.86f, Rim(k) * 0.86f, Rim(k) + Vector3.down * 0.05f, Rim(k + 1) + Vector3.down * 0.05f, wet);
                }
            });
            BuildKit.NoShadow(puddle);
            puddle.SetActive(false);

            BoxCollider blocker = site.Block(holder.gameObject, Vector3.up * 1.4f, new Vector3(halfWidth * 2f + 0.4f, 3.2f, 1.5f), 0f, true);
            // 덤불 바로 앞 땅에 떨어진 물도 받아 준다
            site.Trigger(holder, "PourSensor", new Vector3(0f, 1.5f, -1.2f), new Vector3(halfWidth * 2f, 3f, 1.2f));
            ParticleSystem splash = BuildKit.CreateBurst(holder, "Splash", new Color(0.72f, 0.9f, 1f, 0.35f), 90, 2.4f);
            splash.transform.localPosition = new Vector3(0f, 0.6f, -1f);
            ParticleSystem leaves = BuildKit.CreateBurst(holder, "Leaves", new Color(0.6f, 0.78f, 0.36f, 0f), 80, 2.6f);
            leaves.transform.localPosition = Vector3.up * 1.6f;

            Cutscene scene = site.Scene(site.Root, holder.localPosition + holder.localRotation * new Vector3(0f, 1f, -0.6f), 17f, 40f);
            scene.name = "PourScene";
            var sprout = holder.gameObject.AddComponent<Sprout>();
            BuildKit.SetFields(sprout, ("cutscene", scene), ("puddle", puddle.transform), ("terrain", site.Root.Find("Terrain").GetComponent<Renderer>()), ("splash", splash), ("leaves", leaves), ("blocker", blocker), ("zone", zone));
            BuildKit.SetArray(sprout, "witheredStems", withered);
            BuildKit.SetArray(sprout, "livingStems", living);
            BuildKit.SetArray(sprout, "flowers", flowers);
            BuildKit.SetArray(sprout, "dryGrass", dryGrass);
            BuildKit.SetArray(sprout, "freshGrass", freshGrass);
        }

        private static void Pour(IslandSite site, GameObject owner, JarContent needed, RisingPath path, Vector3 target, float distance, float pitch)
        {
            var pour = owner.AddComponent<PathPour>();
            Cutscene scene = site.Scene(site.Root, target, distance, pitch);
            scene.name = "PourScene";
            BuildKit.SetFields(pour, ("path", path), ("cutscene", scene));
            BuildKit.SetChoice(pour, "needed", (int)needed);
        }

        /// <summary>언덕 오르막을 막은 빙벽. 봉화 네 개가 켜진 뒤 용암으로 녹인다.</summary>
        public static void Glacier(IslandSite site, Vector2 at, float yaw)
        {
            Transform holder = BuildKit.Child(site.Root, "GlacierWall", site.Plan.OnGround(at, -0.2f));
            holder.localRotation = Quaternion.Euler(0f, yaw, 0f);
            GameObject model = BuildKit.Model(holder, "Model", site.MeshName("GlacierWall"), Vector3.zero, 0f, m =>
            {
                for (int i = 0; i < 8; i++)
                {
                    float x = (i - 3.5f) * 0.72f;
                    m.Rock(new Vector3(x, 1.3f + i % 3 * 0.2f, i % 2 * 0.35f - 0.15f), new Vector3(0.72f, 1.75f + i * 5 % 4 * 0.24f, 0.72f), Glow(Shade(Hex("7FB9D8"), 0.92f + i % 3 * 0.07f), 0.1f), i + 70, 13, i * 47f, 2);
                }

                Structures.Symbol(m, 0, new Vector3(0f, 1.6f, -0.98f), 0.55f, Quaternion.identity);
            });
            BoxCollider blocker = site.Block(holder.gameObject, Vector3.up * 1.6f, new Vector3(5.8f, 4.4f, 1.1f), 0f, true);
            ParticleSystem steam = BuildKit.CreateBurst(holder, "Steam", new Color(0.9f, 0.96f, 1f, 0.3f), 90, 3.4f);
            BuildKit.SetFields(holder.gameObject.AddComponent<GlacierWall>(), ("model", model.transform), ("blocker", blocker), ("zone", site.Zone("Glacier")), ("steam", steam));
            var lamps = new List<Object>();
            for (int i = 0; i < 4; i++)
            {
                float x = (i < 2 ? -1f : 1f) * (i % 2 == 0 ? 3.9f : 2.7f), z = i % 2 == 0 ? -1.2f : -1.9f;
                GameObject post = BuildKit.Model(holder, "BeaconLamp", site.MeshName("BeaconLamp"), new Vector3(x, 0.1f, z), 0f, m =>
                {
                    m.Slab(Vector3.up * 0.15f, new Vector3(0.7f, 0.4f, 0.7f), 20f, Hex("8FA6B8"), i + 1, 0.06f, 0.04f);
                    m.Tube(Vector3.up * 0.3f, Vector3.up * 1.25f, 0.13f, 0.1f, 6, Structures.Iron, Structures.Gold);
                    m.Tube(Vector3.up * 1.25f, Vector3.up * 1.5f, 0.12f, 0.34f, 8, Structures.Iron, Structures.Gold);
                });
                site.Block(post, Vector3.up * 0.8f, new Vector3(0.6f, 1.6f, 0.6f));
                GameObject flame = BuildKit.CreateFlame(post.transform, Vector3.up * 1.5f, 0.7f);
                flame.SetActive(false);
                lamps.Add(flame);
            }

            BuildKit.SetArray(holder.GetComponent<GlacierWall>(), "lamps", lamps);
            site.Scene(holder, holder.localPosition + new Vector3(0f, 1f, 1.5f), 24f, 40f).name = "GlacierScene";
        }

        /// <summary>빙하 언덕 위, 머리만 내놓고 얼어붙은 거대 거북.</summary>
        public static void Giant(IslandSite site, Vector2 at)
        {
            const float size = 0.82f;
            Transform holder = BuildKit.Child(site.Root, "FrozenGiant", site.Plan.OnGround(at));
            GameObject giant = BuildKit.Model(holder, "Giant", site.MeshName("Giant"), Vector3.down * 0.35f, 0f, Structures.GiantTurtle);
            giant.transform.localScale = Vector3.one * size;
            GameObject ice = BuildKit.Model(holder, "Ice", site.MeshName("GiantIce"), Vector3.zero, 0f, m =>
            {
                for (int i = 0; i < 11; i++)
                {
                    float angle = (i + 0.5f) / 11f * Mathf.PI * 2f, front = Mathf.Max(0f, -Mathf.Sin(angle));
                    var spot = new Vector3(Mathf.Cos(angle) * 2f, 0.9f, Mathf.Sin(angle) * 2.15f + 0.1f);
                    m.Rock(spot, new Vector3(0.95f, (1.9f + i * 3 % 4 * 0.3f) * (1f - front * 0.55f), 0.95f), Glow(Shade(Hex("86BFDC"), 0.92f + i % 3 * 0.07f), 0.1f), 90 + i, 13, i * 40f, 2);
                }

                m.Rock(new Vector3(0.2f, 2.3f, 0.7f), new Vector3(1.3f, 0.9f, 1.2f), Glow(Hex("A6D4E8"), 0.1f), 104, 13, 20f, 2);
            });
            site.Block(holder.gameObject, new Vector3(0f, 1.5f, 0f), new Vector3(5f, 3.6f, 5.2f));
            ParticleSystem steam = BuildKit.CreateBurst(holder, "Steam", new Color(0.92f, 0.96f, 1f, 0.3f), 110, 4f);
            Cutscene scene = site.Scene(holder, holder.localPosition + new Vector3(0f, 1.4f, -0.5f), 21f, 34f);
            scene.name = "GiantScene";
            BuildKit.SetFields(holder.gameObject.AddComponent<FrozenGiant>(), ("ice", ice.transform), ("giant", giant.transform), ("steam", steam));
        }

        /// <summary>그곳에 무엇이 필요한지 새겨 둔 작은 비석. 0 불, 1 얼음, 3 물방울, 4 바람개비.</summary>
        public static void Hint(IslandSite site, float x, float z, float yaw, int symbol, Color stone)
        {
            GameObject slab = site.Place("HintStone", x, z, yaw, m =>
            {
                m.Slab(Vector3.up * 0.08f, new Vector3(1.3f, 0.24f, 0.8f), 0f, Shade(stone, 0.75f), 1, 0.05f);
                m.Slab(new Vector3(0f, 0.9f, 0.05f), new Vector3(1.05f, 1.6f, 0.34f), 0f, stone, 2, 0.08f, 0.04f);
                Structures.Symbol(m, symbol, new Vector3(0f, 0.95f, -0.17f), 0.42f, Quaternion.identity);
            });
            site.Block(slab, Vector3.up * 0.8f, new Vector3(1.3f, 1.7f, 0.8f));
        }
    }
}
