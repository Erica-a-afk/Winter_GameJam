using System;
using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;
using Object = UnityEngine.Object;

namespace PAP.EditorTools
{
    /// <summary>물, 얼음, 용암이 닿으면 열리는 길들. 오아시스 판자길, 메워진 구덩이, 얼어붙은 물, 굳은 용암길, 얼음 속의 석판.</summary>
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
        private static RisingPath Create(IslandSite site, string name, IslandPlan.Passage passage, float level, float width, WalkZone zone, Color spray, bool isFloating, Func<float, float> surface, List<Piece> pieces, float inset = 0.6f)
        {
            Vector2 middle = (passage.A + passage.B) * 0.5f, way = passage.B - passage.A;
            float half = way.magnitude * 0.5f;
            Transform holder = BuildKit.Child(site.Root, name, new Vector3(middle.x, level, middle.y));
            holder.localRotation = Quaternion.Euler(0f, -Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg, 0f);
            site.Deck(holder.gameObject, half, width, surface);
            var deck = holder.GetComponent<MeshCollider>();
            deck.enabled = false;
            BoxCollider gap = site.TurtleBlock(holder, Vector3.up, new Vector3((half - inset) * 2f, 6f, width + 0.6f));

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
        public static RisingPath Raft(IslandSite site, IslandPlan.Passage passage, float waterLevel, WalkZone zone)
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

            return Create(site, "RaftBridge", passage, level, 2.1f, zone, new Color(0.86f, 0.97f, 1f, 0.35f), true, Surface, pieces);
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

        /// <summary>얼음을 실은 수레가 빠지면 그 둘레의 용암이 검게 굳고 돌길이 솟는다. cooledRadius까지 식는다.</summary>
        public static RisingPath BasaltPath(IslandSite site, string name, IslandPlan.Passage passage, WalkZone zone, GameObject lava, float cooledRadius)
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
            return path;
        }

        /// <summary>구덩이에 빠져 부서진 수레의 널빤지와 실려 있던 돌이 틈을 메운다.</summary>
        public static RisingPath WreckPath(IslandSite site, string name, Vector2 a, Vector2 b, WalkZone zone)
        {
            float half = Vector2.Distance(a, b) * 0.5f;
            var pieces = new List<Piece>();
            const int count = 7;
            for (int i = 0; i < count; i++)
            {
                float x = Mathf.Lerp(-half, half, (i + 0.5f) / count);
                int seed = i;
                pieces.Add(new Piece
                {
                    Start = new Vector3(x, -1.7f, 0f), End = new Vector3(x, 0f, 0f), StartTurn = Quaternion.Euler(14f - i * 5f, i * 9f, 20f - i * 6f), EndTurn = Quaternion.Euler(0f, (i * 5 % 7 - 3) * 1.6f, 0f),
                    Build = m =>
                    {
                        m.Slab(Vector3.down * 0.05f, new Vector3(half * 2f / count * 1.04f, 0.13f, 1.9f - seed % 3 * 0.16f), 0f, Shade(Structures.Wood, 0.72f + seed * 3 % 4 * 0.1f), seed, 0.03f, 0.03f);
                        if (seed % 2 == 0) m.Slab(new Vector3(0f, -0.03f, 0f), new Vector3(half * 2f / count * 1.06f, 0.12f, 0.14f), 0f, Structures.Iron, seed + 20, 0.02f, 0.01f);
                        m.Rock(new Vector3(0f, -0.55f, (seed % 3 - 1) * 0.5f), new Vector3(0.36f, 0.42f, 0.5f), Shade(Hex("7C7A78"), 0.8f + seed % 3 * 0.12f), seed + 40, 12, seed * 40f, 2);
                    }
                });
            }

            return Create(site, name, new IslandPlan.Passage { A = a, B = b }, IslandPlans.Ground, 2f, zone, new Color(0.62f, 0.58f, 0.52f, 0.2f), false, _ => 0.02f, pieces, 0f);
        }

        /// <summary>쏟아진 물이 찬 기운에 그대로 얼어붙어 틈을 메운 얼음 덩이. from과 to 사이에만 얼음이 생기고, 길은 a에서 b까지 열린다.</summary>
        public static RisingPath FrozenPath(IslandSite site, string name, Vector2 a, Vector2 b, float from, float to, float level, float inset, WalkZone zone)
        {
            float half = Vector2.Distance(a, b) * 0.5f;
            var pieces = new List<Piece>();
            // 옆의 얼음판과 같은 모양의, 금이 가지 않은 한 장이 토막토막 이어지며 언다
            const float overlap = 0.12f;
            int count = Mathf.Max(3, Mathf.RoundToInt((to - from) / 0.55f));
            var sheet = new IceSheet(site.Plan) { Width = 1.72f, Length = to - from + overlap * 2f, Rows = count, Seed = 7 + Mathf.RoundToInt(a.x + a.y), Thickness = 0.7f, IsSnowyNear = false, IsSnowyFar = false, Cover = 0.12f };
            for (int i = 0; i < count; i++)
            {
                int row = i;
                Vector3 center = sheet.Center(1, 0, row);
                // 한 장은 z축으로 길고 길은 x축으로 길다
                var place = new Vector3((from + to) * 0.5f - half + center.z, 0f, -center.x);
                Quaternion turn = Quaternion.Euler(0f, 90f, 0f);
                pieces.Add(new Piece { Start = place + Vector3.down * 1.4f, End = place, StartScale = Vector3.one * 0.001f, StartTurn = turn, EndTurn = turn, Build = m => sheet.Build(m, 1, 0, row) });
            }

            return Create(site, name, new IslandPlan.Passage { A = a, B = b }, level, 1.9f, zone, new Color(0.86f, 0.97f, 1f, 0.2f), false, _ => 0.02f, pieces, inset);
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
    }
}
