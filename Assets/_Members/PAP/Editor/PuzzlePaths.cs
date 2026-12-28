using System;
using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;
using Object = UnityEngine.Object;

namespace PAP.EditorTools
{
    /// <summary>항아리에 담은 것을 부으면 열리는 길들. 오아시스 판자길, 얼음 다리, 용암 돌길, 빙벽과 돌거북.</summary>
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

        /// <summary>
        /// 얼음 틈 위에 매달린 집채만 한 고드름. 항아리로 맞히면 뿌리가 부러져 틈에 박히고, 평평한 윗면이 건너는 길이 된다.
        /// 고드름은 길 북쪽에 발을 디딘 얼음 아치에 달려 있다.
        /// </summary>
        public static void IcicleBridge(IslandSite site, IslandPlan.Passage passage, WalkZone zone)
        {
            const float hang = 4.2f, archTop = 4.7f, young = 0.6f, foot = 2.7f, width = 2.4f, surface = 0.05f;
            Vector2 middle = (passage.A + passage.B) * 0.5f, way = passage.B - passage.A;
            float half = way.magnitude * 0.5f, level = site.BridgeBase(passage.A, passage.B);
            Transform holder = BuildKit.Child(site.Root, "IcicleBridge", new Vector3(middle.x, level, middle.y));
            // x축은 건너가는 방향, 세계의 +z(북쪽)는 holder의 -z가 되도록 A가 동쪽에 있다
            holder.localRotation = Quaternion.Euler(0f, -Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg, 0f);
            float north = Vector3.Dot(holder.localRotation * Vector3.forward, Vector3.forward) > 0f ? 1f : -1f;
            Color ice = Glow(Hex("8FC4DE"), 0.04f), pale = Hex("D3E9F2"), deep = Hex("5E9CBE");

            GameObject arch = BuildKit.Model(holder, "Arch", site.MeshName("IcicleArch"), Vector3.zero, 0f, m =>
            {
                // 두 발에서 올라와 길 위로 살짝 기운 얼음 아치. 매달린 고드름이 카메라에 가려지지 않게 조금 뒤에 선다. 바람과 볕에 깎여 굵기가 고르지 않다
                const int rows = 34, sides = 16;
                Vector3 Along(float t)
                {
                    float angle = Mathf.PI * t, high = Mathf.Sin(angle);
                    return new Vector3(-Mathf.Cos(angle) * (half + 1.2f), high * archTop - 0.2f, north * (foot * (1f - Mathf.Pow(Mathf.Max(0f, high), 1.6f)) + 0.5f));
                }

                var rings = new List<Vector3[]>();
                for (int r = 0; r <= rows; r++)
                {
                    float t = r / (float)rows, high = Mathf.Max(0f, Mathf.Sin(Mathf.PI * t));
                    Vector3 way = (Along(Mathf.Min(1f, t + 0.01f)) - Along(Mathf.Max(0f, t - 0.01f))).normalized;
                    Vector3 out_ = Vector3.Cross(way, Vector3.forward).normalized, wide = Vector3.Cross(out_, way);
                    float thick = Mathf.Lerp(1.15f, 0.52f, Mathf.Pow(high, 0.7f)) * (0.9f + 0.28f * Mathf.PerlinNoise(t * 9f, 4.3f));
                    var ring = new Vector3[sides];
                    for (int i = 0; i < sides; i++)
                    {
                        float a = i * Mathf.PI * 2f / sides, rough = 0.84f + 0.34f * Mathf.PerlinNoise(Mathf.Cos(a) * 1.5f + 20f + t * 7f, Mathf.Sin(a) * 1.5f + 20f);
                        ring[i] = Along(t) + (out_ * Mathf.Cos(a) + wide * (Mathf.Sin(a) * 1.15f)) * (thick * rough);
                    }

                    rings.Add(ring);
                }

                m.Loft(rings, ice);
                // 아치 등을 따라 얇게 쌓인 눈
                var cap = new List<Vector3[]>();
                for (int r = 0; r <= 18; r++)
                {
                    float t = Mathf.Lerp(0.24f, 0.76f, r / 18f), end = Mathf.Max(0.05f, Mathf.Sqrt(Mathf.Sin(r / 18f * Mathf.PI) + 0.001f));
                    var ring = new Vector3[12];
                    for (int i = 0; i < ring.Length; i++)
                    {
                        float a = i * Mathf.PI * 2f / ring.Length;
                        ring[i] = Along(t) + new Vector3(0f, 0.44f + Mathf.Sin(a) * 0.13f * end, Mathf.Cos(a) * end * (0.4f + 0.16f * Mathf.PerlinNoise(t * 14f, 2f)));
                    }

                    cap.Add(ring);
                }

                m.Loft(cap, Hex("DDE7EF"));

                // 아치에 줄줄이 달린 작은 고드름
                for (int i = 2; i < 11; i++)
                {
                    if (i > 4 && i < 8) continue;
                    float angle = Mathf.PI * i / 12f, high = Mathf.Sin(angle);
                    var root = new Vector3(-Mathf.Cos(angle) * (half + 1.2f), high * archTop - 0.45f, north * foot * (1f - Mathf.Pow(high, 1.6f)));
                    Icicle(m, root, 0.16f + i % 3 * 0.04f, 0.7f + i * 5 % 4 * 0.22f, i, pale);
                }
            });
            for (int s = -1; s <= 1; s += 2) site.Block(arch, new Vector3(s * (half + 1.1f), 1.2f, north * (foot + 0.5f)), new Vector3(1.7f, 2.8f, 1.7f));

            GameObject icicle = BuildKit.Model(holder, "Icicle", site.MeshName("GreatIcicle"), Vector3.up * hang, 0f, m =>
            {
                // 틈의 양쪽 기슭에 걸칠 만큼 넓은 뿌리. 떨어진 뒤에는 이 윗면을 밟는다
                var top = new List<Vector3[]>();
                foreach ((float y, float grow) in new[] { (-0.75f, 0.45f), (-0.5f, 0.72f), (-0.26f, 0.93f), (-0.1f, 1f), (0f, 0.97f) })
                {
                    var ring = new Vector3[18];
                    for (int i = 0; i < ring.Length; i++)
                    {
                        float a = i * Mathf.PI * 2f / ring.Length, ragged = 1f + 0.05f * Mathf.Sin(a * 5f + 1f) + 0.035f * Mathf.Sin(a * 9f);
                        // 네모에 가까운 타원이라야 기슭에 넓게 걸친다
                        float cos = Mathf.Cos(a), sin = Mathf.Sin(a), square = 1f / Mathf.Pow(Mathf.Pow(Mathf.Abs(cos), 3.2f) + Mathf.Pow(Mathf.Abs(sin), 3.2f), 1f / 3.2f);
                        ring[i] = new Vector3(cos * square * half * grow * ragged, y + (y < -0.1f ? 0.06f * Mathf.Sin(a * 3f) : 0f), sin * square * width * 0.56f * grow * ragged);
                    }

                    top.Add(ring);
                }

                m.Loft(top, ice);
                Icicle(m, new Vector3(0f, -0.5f, 0f), 0.95f, 3.2f, 3, ice);
                Icicle(m, new Vector3(-0.95f, -0.5f, 0.3f), 0.42f, 1.7f, 5, pale);
                Icicle(m, new Vector3(0.9f, -0.5f, -0.25f), 0.46f, 2f, 6, pale);
                Icicle(m, new Vector3(0.35f, -0.5f, 0.7f), 0.32f, 1.3f, 8, pale);
            });
            // 뿌리를 아치에 붙들고 있는, 하얗게 금이 간 목. 부러지면 함께 사라진다
            GameObject neck = BuildKit.Model(holder, "Neck", site.MeshName("IcicleNeck"), Vector3.up * hang, 0f, m =>
            {
                for (int i = 0; i < 7; i++)
                {
                    float a = i * 0.9f;
                    m.Rock(new Vector3(Mathf.Cos(a) * 0.34f, 0.16f, Mathf.Sin(a) * 0.3f), new Vector3(0.24f, 0.3f, 0.22f), Shade(Hex("EDF3F7"), 0.95f + i % 2 * 0.06f), 340 + i, 11, i * 50f, 2);
                }
            });
            BoxCollider standing = site.Block(icicle, new Vector3(0f, -1.9f, 0f), new Vector3(1.9f, 3.8f, 1.9f), 0f, true);

            site.Deck(holder.gameObject, half, width - 0.2f, _ => surface);
            var deck = holder.GetComponent<MeshCollider>();
            deck.enabled = false;
            BoxCollider gap = site.TurtleBlock(holder, Vector3.up, new Vector3(half * 2f - 1.4f, 6f, width + 0.8f));
            // 틈 바닥에 쌓인 눈과, 먼저 떨어져 박힌 작은 고드름. 떨어지면 어떻게 되는지 미리 보여 준다
            BuildKit.Model(holder, "OldIcicle", site.MeshName("OldIcicle"), new Vector3(0f, -0.9f, -north * 2.6f), 0f, m =>
            {
                m.Slab(new Vector3(0f, 0.6f, 0f), new Vector3(2.1f, 0.3f, 0.9f), 6f, ice, 4, 0.08f, 0.06f, Quaternion.Euler(0f, 0f, 5f));
                Icicle(m, new Vector3(0f, 0.5f, 0f), 0.4f, 2f, 9, pale);
            });
            ParticleSystem shards = BuildKit.CreateBurst(holder, "Shards", new Color(0.88f, 0.95f, 1f, 0.2f), 70, 3f);
            // 길목에서 올려다보이는 짧은 고드름. 물을 부으면 제 크기로 자란다
            icicle.transform.localScale = Vector3.one * young;
            site.Trigger(icicle.transform, "PourSensor", Vector3.up * ((2f - hang) / young), new Vector3(2.6f, 3.2f, 2.2f) / young);
            ParticleSystem splash = BuildKit.CreateBurst(holder, "Splash", new Color(0.72f, 0.9f, 1f, 0.35f), 60, 2f);
            splash.transform.localPosition = Vector3.up * (hang - 1f);
            Cutscene scene = site.Scene(site.Root, holder.localPosition + Vector3.up * 1.6f, 16f, 36f);
            scene.name = "IcicleScene";
            BuildKit.SetFields(icicle.AddComponent<FallingIcicle>(), ("splash", splash), ("cutscene", scene), ("icicle", icicle.transform), ("neck", neck), ("standing", standing), ("deck", deck), ("gapBlocker", gap), ("zone", zone), ("shards", shards));
        }

        // 물이 흐르다 언 결이 있는 고드름. root에서 아래로 자란다
        private static void Icicle(LowPolyMesh m, Vector3 root, float radius, float length, int seed, Color color)
        {
            var rings = new List<Vector3[]>();
            const int rows = 9, sides = 14;
            for (int r = 0; r <= rows; r++)
            {
                float t = r / (float)rows, thick = Mathf.Max(0.008f, radius * Mathf.Pow(1f - t, 0.75f) * (1f + 0.07f * Mathf.Sin(t * 21f + seed)));
                var ring = new Vector3[sides];
                for (int i = 0; i < sides; i++)
                {
                    float a = i * Mathf.PI * 2f / sides, ridge = 1f + 0.09f * Mathf.Sin(a * 4f + seed + t * 2f);
                    ring[i] = root + new Vector3(Mathf.Cos(a) * thick * ridge + 0.05f * Mathf.Sin(t * 5f + seed), -length * t, Mathf.Sin(a) * thick * ridge);
                }

                rings.Add(ring);
            }

            m.Loft(rings, color);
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

        private static void Pour(IslandSite site, GameObject owner, JarContent needed, RisingPath path, Vector3 target, float distance, float pitch)
        {
            var pour = owner.AddComponent<PathPour>();
            Cutscene scene = site.Scene(site.Root, target, distance, pitch);
            scene.name = "PourScene";
            BuildKit.SetFields(pour, ("path", path), ("cutscene", scene));
            BuildKit.SetChoice(pour, "needed", (int)needed);
        }

        /// <summary>언덕 위, 얼음에 갇힌 석판. 용암으로 녹이면 네 섬의 봉화를 켜라는 그림이 드러난다.</summary>
        public static void FrozenTablet(IslandSite site, Vector2 at, float yaw)
        {
            var size = new Vector2(5.4f, 3.7f);
            (GameObject slab, GameObject foot, List<Object> flames) = Reliefs.BeaconTale(site, at, yaw, size, Hex("7C858C"));
            GameObject ice = BuildKit.Model(slab.transform, "Ice", site.MeshName("TabletIce"), Vector3.zero, 0f, m =>
            {
                // 석판을 통째로 삼킨 덩이와 발치에 엉긴 얼음
                m.Rock(new Vector3(-0.1f, 1.95f, 0f), new Vector3(4.3f, 3.2f, 1.2f), Color.white, 71, 22, 8f, 3);
                for (int i = 0; i < 6; i++)
                {
                    // 두 귀퉁이에 몰리고 가운데는 낮다
                    float side = i < 3 ? -1f : 1f, step = i % 3;
                    m.Rock(new Vector3(side * (3.3f - step * 1.05f), 0.5f - step * 0.12f, -0.5f - step * 0.14f), new Vector3(1f - step * 0.12f, 1.5f - step * 0.45f + (i == 4 ? 0.3f : 0f), 0.75f), Color.white, 80 + i, 13, i * 47f, 2);
                }
            });
            var renderer = ice.GetComponent<Renderer>();
            renderer.sharedMaterial = BuildKit.IceBlock;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            ParticleSystem steam = BuildKit.CreateBurst(foot.transform, "Steam", new Color(0.9f, 0.96f, 1f, 0.3f), 90, 3.4f);
            steam.transform.localPosition = new Vector3(0f, 1.2f, -0.6f);
            BuildKit.SetFields(foot.AddComponent<FrozenTablet>(), ("ice", renderer), ("steam", steam));
            BuildKit.SetArray(foot.GetComponent<FrozenTablet>(), "flames", flames);
            site.Scene(site.Root, foot.transform.localPosition + new Vector3(0f, 1.7f, 0.6f), 15f, 34f, yaw).name = "TabletScene";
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
