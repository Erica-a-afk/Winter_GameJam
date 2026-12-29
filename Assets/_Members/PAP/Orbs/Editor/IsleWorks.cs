using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;
using Object = UnityEngine.Object;

namespace PAP.Orbs.EditorTools
{
    /// <summary>섬 다섯이 똑같이 거치는 일. 문과 판과 받침을 잇고, 물길을 흘리고, 빈자리를 찾아 조형물을 세운다.</summary>
    public static class IsleWorks
    {
        // 비탈 가운데의 문. 기둥은 비탈 옆으로 꺼진 땅까지 내려간다
        private const float GateWidth = 4.2f, GateDeep = 3.4f, ShoreRoom = 1.6f;
        // 새 구슬의 우리와 심장 조각의 우리. 조각 우리의 빗장은 둘이라 그 이음매의 판 둘을 풀면 열린다
        private const float OrbCage = 3.4f, ShardCage = 2.4f;
        private const int ShardBolts = 2;
        // 바닥에 까는 판석의 반쪽 크기
        private const float TileHalf = 0.4f;
        // 물은 둑보다 이만큼 낮게 흐른다
        private const float Freeboard = 0.16f;

        /// <summary>자리가 없어 세우지 못한 것. 섬을 다 지은 뒤 치운다</summary>
        private const string Skipped = "Skipped";

        /// <summary>문, 판 열다섯, 받침, 심장과 그 조각을 가둔 우리, 구슬, 던지고 받는 곳을 Layouts에 적힌 자리에 놓는다.</summary>
        public static IsleParts Connect(IslandSite site, IsleRecipe recipe)
        {
            IslandPlan plan = site.Plan;
            IsleLayout layout = IsleLayout.Of(plan);
            var parts = new IsleParts();
            Dictionary<string, OrbGate> gates = layout.Steps.ToDictionary(step => step.Name, step => OrbKit.Gate(site, step.Gate, step.Yaw, GateWidth, recipe.Stone, GateDeep));
            if (layout.HasLatches)
                foreach (string shortcut in new[] { "g3", "s" }) OrbKit.Latch(gates[shortcut]);
            if (layout.Treasure is { } treasure)
            {
                parts.Treasure = Dais(site, treasure, Shade(recipe.Stone, 1.08f));
                parts.Cage = OrbKit.Cage(site, treasure, OrbCage, recipe.Stone, 0, out _);
            }

            parts.Heart = OrbKit.Heart(site, layout.Heart, recipe.Orb, Enumerable.Range(0, 6).Select(i => plan.OnGround(layout.Shards[i % 3] + V(i / 3 * 1.1f - 0.55f, 0f), 0.85f)).ToArray());
            ShardResult[] shards = layout.Shards.Select((at, part) => Shard(site, at, part, recipe.Stone, parts.Heart, layout.Boards.First(board => board.Seam == part).Area.center)).ToArray();
            Dictionary<string, YardResult> burrows = layout.Burrows.ToDictionary(burrow => burrow.Opener, burrow => BurrowKit.Build(site, burrow, recipe.Stone, Shade(plan.Colors.GroundB, 0.85f)));
            OrbBoards.Build(site, parts, layout, plan.Seed, board =>
            {
                YardResult opened = board.Opens == "shard" ? shards[board.Seam] : OrbKit.Opens(site, board.Opens == "orb" ? parts.Cage : gates[board.Opens], board.Area.center);
                return burrows.TryGetValue(board.Opens, out YardResult burrow) ? new[] { opened, burrow } : new[] { opened };
            });

            parts.Seat = OrbKit.Seat(site, layout.Seat, V(plan.Hole.x, plan.Hole.y), layout);
            parts.Refuge = BuildKit.Child(site.Root, "Refuge", plan.OnGround(FindRefuge(plan, layout.Seat)));
            // 이제부터 까는 길돌과 풀은 받침과 우리의 바닥을 비킨다
            plan.Paved.AddRange(layout.Footprints());
            foreach (string neighbor in Straits.NeighborsOf(recipe.Name)) parts.Launches.Add((OrbKit.Launch(site, neighbor, recipe.Soft, recipe.Stone), neighbor));

            return parts;
        }

        // 심장 조각 둘이 놓인 돌단과 그것을 가둔 우리
        private static ShardResult Shard(IslandSite site, Vector2 at, int part, Color stone, HeartResult heart, Vector2 board)
        {
            site.Place("ShardStand", at.x, at.y, 0f, m => m.Turned(Vector3.zero, Vector3.up, Shade(stone, 1.08f), 22, new Vector2(0.85f, -0.1f), new Vector2(0.8f, 0.42f), new Vector2(0.7f, 0.5f), new Vector2(0f, 0.5f)));
            OrbGate gate = OrbKit.Cage(site, at, ShardCage, stone, ShardBolts, out List<Object> bolts);
            var cage = gate.gameObject.AddComponent<ShardCage>();
            BuildKit.SetFields(cage, ("gate", gate), ("heart", heart));
            BuildKit.SetArray(cage, "bolts", bolts);
            BuildKit.SetChoice(cage, "part", part);
            var result = gate.gameObject.AddComponent<ShardResult>();
            BuildKit.SetFields(result, ("cage", cage), ("scene", OrbKit.Reveal(site, gate.transform.localPosition, 0f, board)));
            return result;
        }

        // 조각이 가라앉을 때 거북이가 물러나 설 섬 땅
        private static Vector2 FindRefuge(IslandPlan plan, Vector2 seat)
        {
            var spots = Enumerable.Range(0, 48).Select(i => seat + V(Mathf.Cos(i * 0.7854f), Mathf.Sin(i * 0.7854f)) * (2.8f + i / 8 * 0.4f));
            return spots.OrderBy(at => Mathf.Max(plan.SocketInside(at), -2.6f) * 4f + Mathf.Abs(plan.Height(at) - plan.Height(seat)) * 6f - Mathf.Min(plan.Inland(at), 3f)).First();
        }

        // 섬의 구슬이 놓여 있는 낮은 단
        private static Transform Dais(IslandSite site, Vector2 at, Color stone)
        {
            GameObject dais = site.Place("OrbDais", at.x, at.y, 0f, m => m.Turned(Vector3.zero, Vector3.up, stone, 24, new Vector2(1.15f, -0.1f), new Vector2(1.1f, 0.16f), new Vector2(0.8f, 0.2f), new Vector2(0.76f, 0.34f), new Vector2(0f, 0.36f)));
            return BuildKit.Child(dais.transform, "Treasure", Vector3.up * 0.36f);
        }

        // ---------------------------------------------------------------- 조형물

        /// <summary>바라는 자리에서 가장 가까운 빈자리에 세운다. 길, 비탈, 판, 물, 빠진 자리를 모두 비킨다. 자리가 없으면 세우지 않는다.</summary>
        public static GameObject Put(IslandSite site, string name, float x, float z, float yaw, Vector3 size, Action<LowPolyMesh> build, float lift = 0f, float scale = 1f)
        {
            Vector2? spot = IsleLayout.Of(site.Plan).FindOpen(site.Plan, V(x, z), Mathf.Max(size.x, size.z) * 0.5f * scale);
            return spot is { } at ? Stand(site, name, at, yaw, size, build, lift, scale) : BuildKit.Child(site.Root, Skipped, Vector3.zero).gameObject;
        }

        private static GameObject Stand(IslandSite site, string name, Vector2 at, float yaw, Vector3 size, Action<LowPolyMesh> build, float lift, float scale)
        {
            GameObject thing = site.Place(name, at.x, at.y, yaw, build, lift);
            thing.transform.localScale = Vector3.one * scale;
            site.Block(thing, Vector3.up * (size.y * 0.5f), size);
            // 상자 넓이는 모델을 키운 만큼 다시 잰다
            site.Plan.Obstacles.Last().Half *= scale;
            return thing;
        }

        /// <summary>한 자리를 둥글게 두른 것들. 길이나 판에 걸리는 차례는 비워 둔다.</summary>
        public static void Ring(IslandSite site, string name, Vector2 center, float reach, int count, Vector3 size, Action<LowPolyMesh, int> build, float scale = 1f)
        {
            IsleLayout layout = IsleLayout.Of(site.Plan);
            for (int i = 0; i < count; i++)
            {
                int index = i;
                float angle = (i + 0.5f) * 360f / count;
                Vector2 at = center + V(Mathf.Sin(angle * Mathf.Deg2Rad), Mathf.Cos(angle * Mathf.Deg2Rad)) * reach;
                if (layout.IsOpen(site.Plan, at, Mathf.Max(size.x, size.z) * 0.5f * scale)) Stand(site, name, at, angle, size, m => build(m, index), 0f, scale);
            }
        }

        /// <summary>둥글게 깐 판석 바닥. 빠진 자리와 판이 놓일 자리에는 깔지 않는다.</summary>
        public static void Pave(IslandSite site, Vector2 center, int rings, Color stone)
        {
            IslandPlan plan = site.Plan;
            IsleLayout layout = IsleLayout.Of(plan);
            float ground = plan.Height(center);
            Vector3[] taken = plan.Paved.Concat(layout.Footprints()).ToArray();
            plan.Paved.Add(new Vector3(center.x, center.y, rings));
            site.Place("Paving", center.x, center.y, 0f, m =>
            {
                for (int ring = 0; ring < rings; ring++)
                {
                    int count = 4 + ring * 7;
                    for (int i = 0; i < count; i++)
                    {
                        float angle = (i + ring % 2 * 0.5f) * 360f / count, reach = 0.6f + ring;
                        Vector3 tile = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0.01f, reach);
                        Vector2 at = center + V(tile.x, tile.z);
                        if ((i * 5 + ring * 3) % 13 == 0 || plan.SocketInside(at) > -0.8f || layout.BoardDistance(at) < 0.8f || taken.Any(spot => Vector2.Distance(at, V(spot.x, spot.y)) < spot.z + TileHalf) || Mathf.Abs(plan.Height(at) - ground) > 0.2f || plan.InWaterway(at)) continue;
                        m.Slab(tile, new Vector3(Mathf.PI * 2f * reach / count * 0.94f, 0.2f, 0.94f), angle, Shade(stone, 0.8f + (i * 5 + ring * 3) % 6 * 0.05f), i + ring * 40, 0.05f, 0.03f);
                    }
                }
            });
        }

        public static GameObject Grow(IslandSite site, Transform holder, string prop, Vector2 at, float scale, float yaw, float lift = -0.05f)
        {
            GameObject plant = BuildKit.Spawn(OrbKit.Prop(prop), holder);
            plant.transform.localPosition = site.Plan.OnGround(at, lift);
            plant.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            plant.transform.localScale = Vector3.one * scale;
            return plant;
        }

        /// <summary>자리가 없어 세우지 못한 것들을 치우고 몇인지 적는다.</summary>
        public static void Sweep(IslandSite site)
        {
            Transform[] skipped = site.Root.Cast<Transform>().Where(child => child.name == Skipped).ToArray();
            foreach (Transform thing in skipped) Object.DestroyImmediate(thing.gameObject);
            if (skipped.Length > 0) Debug.Log($"{site.Plan.Name}: 빈자리가 없어 세우지 못한 조형물 {skipped.Length}개");
        }

        // ---------------------------------------------------------------- 물과 용암

        /// <summary>못을 채우고, 층을 넘어 내려가는 물길에 물을 흘린다. 벼랑에서는 폭포가 되고 밑에서 물보라가 인다.</summary>
        public static void Water(IslandSite site)
        {
            IslandPlan plan = site.Plan;
            IsleLayout layout = IsleLayout.Of(plan);
            foreach (Vector3 pond in layout.Ponds)
            {
                Vector2 middle = V(pond.x, pond.y);
                float reach = pond.z + 1.6f;
                // 한쪽이 바다 벼랑이면 그쪽은 빼고 잰다. 바다 높이에 맞추면 못이 땅 밑으로 꺼진다
                float level = Enumerable.Range(0, 24).Select(i => middle + V(Mathf.Cos(i * 0.2618f), Mathf.Sin(i * 0.2618f)) * (pond.z + 2f)).Where(at => plan.Inland(at) > ShoreRoom).Min(at => plan.Height(at)) - 0.3f;
                site.Pool(site.Root, "Pond", new Rect(middle - Vector2.one * reach, Vector2.one * reach * 2f), level, BuildKit.Lake, p => Vector2.Distance(p, middle) < reach && (Vector2.Distance(p, middle) < pond.z || plan.Inland(p) > ShoreRoom * 0.5f));
                Bank(site, middle, pond.z + 1.7f);
            }

            foreach (Brook brook in layout.Brooks)
            {
                List<Vector3> points = Run(plan, brook, IsleLayout.BrookDepth - Freeboard);
                site.Stream(site.Root, "Brook", points, brook.HalfWidth + 0.45f, BuildKit.Spill);
                for (int i = 6; i < points.Count - 1; i++)
                {
                    // 떨어지던 물이 잔잔해지는 자리가 폭포 밑이다
                    bool isFoot = points[i - 6].y - points[i].y > 1.4f && points[i - 1].y - points[i].y > 0.12f && points[i].y - points[i + 1].y < 0.12f;
                    if (!isFoot) continue;
                    ParticleSystem spray = BuildKit.CreateSpray(site.Root, 1.3f);
                    spray.transform.localPosition = points[i] + Vector3.up * 0.1f;
                    ParticleSystem.MainModule main = spray.main;
                    main.playOnAwake = true;
                    SoundBuilder.Near(site.Root, spray.transform.position, "Loop_Fall", 0.8f, 20f);
                }
            }
        }

        /// <summary>골을 따라 바다까지 흘러내리는 용암.</summary>
        public static void Lava(IslandSite site)
        {
            foreach (Brook brook in IsleLayout.Of(site.Plan).Brooks)
                site.Stream(site.Root, "LavaRiver", Run(site.Plan, brook, IsleLayout.LavaBed - 0.3f), p => (brook.HalfWidth + 0.6f) * Mathf.Clamp01((p.y + 1.4f) / 1.3f), BuildKit.Lava);
        }

        // 땅을 따라 내려가는 수면. 벼랑 끝에서는 조금 더 나아간 뒤 떨어진다
        private static List<Vector3> Run(IslandPlan plan, Brook brook, float depth)
        {
            var points = new List<Vector3>();
            List<Vector2> line = IslandSite.Smoothed(brook.Line, 0.4f);
            for (int i = 0; i < line.Count; i++)
            {
                float inland = plan.Inland(line[i]);
                float level = Mathf.Max(plan.Height(line[i]), plan.Height(line[Mathf.Max(0, i - 2)])) + depth;
                if (points.Count > 0) level = Mathf.Min(level, points[^1].y);
                points.Add(new Vector3(line[i].x, inland < 0.6f ? Mathf.Lerp(-0.6f, level, (inland + 1f) / 1.6f) : level, line[i].y));
                // 바다 밑으로 들어가면 멈춘다. 더 가면 물 밑에 네모난 판이 비친다
                if (inland < -1f) break;
            }

            return points;
        }

        // 못가의 갈대와 바위
        private static void Bank(IslandSite site, Vector2 middle, float reach)
        {
            IslandPlan plan = site.Plan;
            bool isDry = plan.Theme == "Island_Desert";
            Transform bank = BuildKit.Child(site.Root, "Bank", Vector3.zero);
            for (int i = 0; i < reach * 5f; i++)
            {
                float angle = i * 2.399f;
                Vector2 at = middle + V(Mathf.Cos(angle), Mathf.Sin(angle)) * (reach + i * 7 % 5 * 0.36f);
                if (i % 5 == 0 || plan.SocketInside(at) > -0.5f || plan.TrailDistance(at) < 0.7f || plan.InRamp(at)) continue;
                bool isPalm = isDry && i % 3 == 0;
                Grow(site, bank, isPalm ? "Palm" : i % 7 == 1 ? isDry ? "Boulder_Sand" : "Boulder_Slate" : i % 3 == 1 ? "Reed" : "TallGrass", at, isPalm ? 1f + i % 4 * 0.13f : i % 7 == 1 ? 0.6f : 0.9f + i % 4 * 0.12f, i * 47f);
                if (isPalm) plan.Obstacles.Add(new Obstacle { Center = at, Half = Vector2.one * 0.4f });
            }
        }

        // ---------------------------------------------------------------- 둘레 바다

        /// <summary>섬을 멀찍이 두른 바위기둥과 아치. 해협과 해변 앞, 조각이 솟을 바다는 비운다.</summary>
        public static void Sea(IslandSite site, int count)
        {
            IslandPlan plan = site.Plan;
            var random = new System.Random(plan.Seed * 13);
            var placed = new List<Vector2>();
            Vector2 middle = plan.Bounds.center;
            for (int i = 0; i < 900 && placed.Count < count; i++)
            {
                bool isArch = placed.Count % 6 == 4;
                float radius = isArch ? 6.4f : Range(random, 1.8f, 4f), angle = Range(random, 0f, 360f);
                Vector2 way = V(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)), at = middle + way * Range(random, 30f, 80f);
                if (plan.Inland(at) > -radius - 3f || plan.Inland(at) < -22f || plan.SocketInside(at) > -radius - 3.4f || plan.Calm.Any(strait => Vector2.Distance(strait, at) < 20f) || !Straits.IsOwnSea(plan, at, radius)) continue;
                if (LineDistance(at, new[] { plan.BeachIn, plan.BeachOut, plan.BeachOut * 2f - plan.BeachIn }) < 15f || placed.Any(other => Vector2.Distance(other, at) < 13f)) continue;
                if (isArch) SeaRocks.Arch(site.Root, site.MeshName("SeaArch"), at, angle, 4.8f, 6.4f, plan.Colors);
                else SeaRocks.Stack(site.Root, site.MeshName("SeaStack"), at, radius, radius * 2.2f, plan.Colors, plan.Seed + placed.Count);
                placed.Add(at);
            }
        }
    }
}
