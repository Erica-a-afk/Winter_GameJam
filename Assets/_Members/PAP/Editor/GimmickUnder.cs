using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>얼음 동굴과 피라미드 지하의 배치. 거북이가 못 가는 곳의 일을 수레가 대신 한다.</summary>
    public static partial class GimmickBuilder
    {
        private static readonly Color Frost = Hex("A5C6DA"), CellarStone = Hex("B08A5E");

        private static void Under(IslandSite site)
        {
            Backdrop(site);
            CellarWalls(site);
            CaveIce(site);

            ThinIce.Arrival(site, "Hole", UnderPlan.DropSpot, Vector2.up);
            ThinIce.Arrival(site, "Moulin", UnderPlan.MoulinSpot, Vector2.up);
            ThinIce.Stairs(site, "Pyramid", UnderPlan.PyramidNear, UnderPlan.PyramidFar, 1f, true, CellarStone);
            ThinIce.Stairs(site, "MouthA", UnderPlan.MouthANear, UnderPlan.MouthAFar, 1f, true, Frost);
            ThinIce.Stairs(site, "MouthB", UnderPlan.MouthBNear, UnderPlan.MouthBFar, 1f, true, Frost);
            ThinIce.Stairs(site, "Crawl", UnderPlan.CrawlNear, UnderPlan.CrawlFar, 0.8f, true, Frost);

            // 낭떠러지에 빠진 항아리는 던지기 전으로 되돌아간다
            Chasm(site, -9f, 10f, UnderPlan.RowA.y + 0.6f, UnderPlan.RowB.y - 0.6f);
            Chasm(site, -34.4f, -25.4f, -22f, 1f);
            Chasm(site, 8.8f, 31.2f, 14f, 22.2f);
            Chasm(site, UnderPlan.Basin.xMin + 0.3f, UnderPlan.Basin.xMax - 0.3f, UnderPlan.Basin.yMin, UnderPlan.Basin.yMax);

            RamYard(site);
            IceDepot(site);
            LavaTrestle(site);
        }

        private static void Chasm(IslandSite site, float x0, float x1, float z0, float z1) =>
            site.Trigger(site.Root, "Abyss", new Vector3((x0 + x1) * 0.5f, 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, 1.3f, z1 - z0)).gameObject.AddComponent<Abyss>();

        // ---------------------------------------------------------------- 첫째 레일

        private static void RamYard(IslandSite site)
        {
            var rails = new RailSet(site, "RamYard", UnderPlan.RamRails);
            rails.AddCart(-3, 3, true);
            rails.AddCart(0, 5);
            rails.AddCart(1, 6);

            var pit = rails.AddStop<RailGap>("Pit", -3, 5);
            BuildKit.SetFields(pit, ("path", PuzzlePaths.WreckPath(site, "CartBridge", V(-4.5f, -8f), V(-7.5f, -8f), site.Zone("Alcove"))));
            BuildKit.SetNumber(pit, "depth", 1.75f);

            var plug = rails.AddStop<RailPlug>("FrozenRubble", 0, 11);
            Rubble rubble = site.CrackedStone(plug.transform, "Stones", 2.9f, 2.7f, 1f, V(0.1f, 1.1f), Hex("93A9B8"), 23, 0.3f);
            BuildKit.SetFields(plug, ("rubble", rubble), ("draft", Draft(plug.transform)));
            rails.Finish(V(8f, -6.4f), new Vector2Int(-3, 5));
        }

        // 막힌 틈에서 지하실 쪽으로 새어 나오는 찬 바람. 눈가루가 바닥을 훑고 지나간다
        private static ParticleSystem Draft(Transform plug)
        {
            Transform mouth = BuildKit.Child(plug, "DraftMouth", new Vector3(0f, 0.7f, 0.9f));
            ParticleSystem draft = BuildKit.CreateBurst(mouth, "Draft", new Color(0.93f, 0.97f, 1f, 0.12f), 0);
            ParticleSystem.MainModule main = draft.main;
            main.loop = true;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 3.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.6f, 3.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.07f);
            main.gravityModifier = 0.02f;
            ParticleSystem.EmissionModule emission = draft.emission;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            emission.rateOverTime = 90f;
            ParticleSystem.ShapeModule shape = draft.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(2f, 1.2f, 0.2f);
            shape.rotation = Vector3.zero;
            shape.randomDirectionAmount = 0.12f;
            return draft;
        }

        // ---------------------------------------------------------------- 둘째 레일

        private static void IceDepot(IslandSite site)
        {
            const float duct = 20.6f;
            var rails = new RailSet(site, "IceDepot", UnderPlan.IceRails);
            foreach (int i in new[] { 6, 8, 10 }) rails.AddCart(i, 12);

            // 한 칸이 무너져 물이 새는 수로교. 물은 저절로 흐르지만 틈에서 다 떨어진다
            foreach ((float from, float to) in new[] { (8.4f, 23f), (25f, 31.6f) })
                BuildKit.Model(site.Root, "Aqueduct", site.MeshName("CellarAqueduct"), new Vector3((from + to) * 0.5f, UnderPlan.ChannelLevel - 0.28f, duct), 90f, m => Structures.Aqueduct(m, to - from, 5.8f));
            float level = UnderPlan.ChannelLevel;
            site.Stream(site.Root, "Source", Enumerable.Range(0, 30).Select(i => new Vector3(8.4f + i * 0.5f, level, duct)).ToList(), 1.35f, BuildKit.Water);
            GameObject leak = site.Stream(site.Root, "Leak", new[] { new Vector3(22.8f, level, duct), new Vector3(23.1f, level - 0.1f, duct), new Vector3(23.4f, level - 0.7f, duct), new Vector3(23.6f, level - 2.2f, duct), new Vector3(23.7f, -2.6f, duct) }, 1.2f, BuildKit.Spill);

            GameObject patch = BuildKit.Model(site.Root, "IcePatch", site.MeshName("IcePatch"), new Vector3(24f, level - 0.5f, duct), 0f, m =>
            {
                for (int i = 0; i < 9; i++) m.Rock(new Vector3((i % 3 - 1) * 0.72f, i / 3 * 0.04f - 0.15f, (i / 3 - 1) * 0.95f), new Vector3(0.62f, 0.42f, 0.66f), Hex(i % 2 == 0 ? "9CCFE6" : "CDE4EE"), 200 + i, 11, i * 40f, 2);
                for (int s = -1; s <= 1; s += 2) m.Rock(new Vector3(0f, 0.32f, s * 1.5f), new Vector3(1.05f, 0.46f, 0.34f), Hex("B9DCEA"), 220 + s, 12, 0f, 2);
            });
            patch.SetActive(false);

            // 메운 뒤에 흐를 물. 도랑을 돌아 얼음 동굴의 구덩이로 떨어진다
            List<Vector3> way = IslandSite.Smoothed(new[] { V(22.8f, duct) }.Concat(UnderPlan.Trench).ToArray()).Select(p => new Vector3(p.x, level, p.y)).ToList();
            Vector3 lip = way[way.Count - 1];
            way.AddRange(new[] { lip + new Vector3(0f, -0.25f, -0.4f), lip + new Vector3(0f, -1.1f, -0.7f), lip + new Vector3(0f, -2.6f, -0.85f) });
            Transform holder = BuildKit.Child(site.Root, "ChannelFlow", Vector3.zero);
            FlowFront flow = CreateFlood(holder, way.Select(p => new Vector4(p.x, p.y, p.z, 0.5f)).ToList(), 0.35f, site.Stream(holder, "ChannelStream", way, p => p.x < 30.6f && p.z > 19f ? 1.35f : 0.52f, BuildKit.Spill));

            Rect basin = UnderPlan.Basin;
            GameObject water = Sheet(site, "BasinWater", new Vector3(basin.center.x, 0.36f, basin.yMax + 0.3f), basin.width + 1f, basin.height + 0.8f, BuildKit.Lake);
            water.SetActive(false);
            GameObject ice = Sheet(site, "BasinIce", new Vector3(basin.center.x, UnderPlan.IceLevel, basin.yMax + 0.3f), basin.width + 1f, basin.height + 0.8f, BuildKit.IceMaterial);
            ice.AddComponent<MeshCollider>().sharedMaterial = BuildKit.IceSlide;
            ice.AddComponent<IceSurface>();
            // 수로에서 쏟아지는 물. 여기에 항아리를 던지면 저수조까지 돌아가지 않아도 되고, 얼음판에 떨어지며 바로 언다
            Vector3 fall = lip + new Vector3(0f, -0.5f, -0.6f);
            Transform spout = BuildKit.Child(ice.transform, "SpoutWater", fall - ice.transform.localPosition);
            spout.gameObject.AddComponent<BoxCollider>().size = new Vector3(1.1f, 1.8f, 1.1f);
            spout.gameObject.AddComponent<FreshWater>();
            ice.SetActive(false);
            for (float x = basin.xMin + 0.6f; x < basin.xMax; x += 1.1f)
                for (float z = basin.yMin + 1.4f; z < basin.yMax - 2.4f; z += 1.1f) site.Plan.Rests.Add((new Vector3(x, UnderPlan.IceLevel, z), "Basin"));

            BoxCollider blocker = site.TurtleBlock(site.Root, new Vector3(basin.center.x, IslandPlans.Ground + 1f, basin.center.y), new Vector3(basin.width + 0.2f, 6f, basin.height + 1f));
            var channel = rails.AddStop<BrokenChannel>("BrokenChannel", 12, 19);
            BuildKit.SetFields(channel, ("patch", patch.transform), ("leak", leak), ("flow", flow), ("pitWater", water.transform), ("pitIce", ice.transform), ("gapBlocker", blocker), ("zone", site.Zone("Basin")),
                ("channelScene", site.Scene(site.Root, new Vector3(26f, IslandPlans.Ground, 17f), 22f, 50f)), ("pitScene", site.Scene(site.Root, new Vector3(basin.center.x, IslandPlans.Ground, basin.center.y + 1.5f), 26f, 54f)));
            BuildKit.SetNumber(channel, "fillHeight", UnderPlan.IceLevel - 0.05f);
            rails.Finish(V(28.6f, 5.4f), new Vector2Int(12, 19));
        }

        // 북쪽 끝을 축으로 하는 네모난 수면. z 비율을 늘리면 북쪽부터 번져 간다
        private static GameObject Sheet(IslandSite site, string name, Vector3 north, float width, float length, Material material)
        {
            const float step = 0.6f;
            var mesh = new LowPolyMesh();
            for (float x = -width * 0.5f; x < width * 0.5f - 0.01f; x += step)
                for (float z = -length; z < -0.01f; z += step)
                {
                    float right = Mathf.Min(x + step, width * 0.5f), top = Mathf.Min(z + step, 0f);
                    mesh.FlowQuad(new Vector3(x, 0f, z), new Vector3(x, 0f, top), new Vector3(right, 0f, top), new Vector3(right, 0f, z), V(x, z) * 0.3f, V(x, top) * 0.3f, V(right, top) * 0.3f, V(right, z) * 0.3f);
                }

            GameObject sheet = BuildKit.Part(site.Root, name, BuildKit.SaveMesh(site.MeshName(name), mesh.ToMesh(true)), material);
            sheet.transform.localPosition = north;
            BuildKit.NoShadow(sheet);
            return sheet;
        }

        // ---------------------------------------------------------------- 셋째 레일

        private static void LavaTrestle(IslandSite site)
        {
            var rails = new RailSet(site, "LavaTrestle", UnderPlan.LavaRails);
            rails.AddCart(-11, 7);
            rails.AddCart(-10, 1);

            Vector2 east = UnderPlan.TrestleEast, west = UnderPlan.TrestleWest;
            float gapEast = east.x + 29f, gapWest = east.x + 31f;
            // 끊긴 자리 양옆에 남은 널빤지 바닥
            BuildKit.Model(site.Root, "TrestleBoards", site.MeshName("TrestleBoards"), new Vector3(0f, IslandPlans.Ground, east.y), 0f, m =>
            {
                int seed = 0;
                for (float x = east.x - 0.2f; x > west.x; x -= 0.42f)
                {
                    seed++;
                    if (x < -28.8f && x > -31.2f) continue;
                    m.Slab(new Vector3(x, -0.05f, 0f), new Vector3(0.38f, 0.1f, 1.9f + seed * 5 % 4 * 0.08f), (seed * 7 % 5 - 2) * 1.4f, Shade(Structures.Wood, 0.62f + seed * 3 % 5 * 0.07f), seed, 0.02f, 0.03f);
                }
            });
            var gap = rails.AddStop<RailGap>("TrestleGap", -15, 4);
            BuildKit.SetFields(gap, ("path", PuzzlePaths.FrozenPath(site, "FrozenTrestle", east, west, gapEast, gapWest, IslandPlans.Ground, 0.3f, null)));
            BuildKit.SetChoice(gap, "needed", (int)JarContent.Water);
            BuildKit.SetNumber(gap, "depth", 1.5f);

            var wall = rails.AddStop<IceWall>("IceWall", -18, 4);
            GameObject ice = BuildKit.Model(wall.transform, "Ice", site.MeshName("IceWall"), Vector3.zero, 0f, m =>
            {
                m.Rock(new Vector3(0f, 1.15f, 0f), new Vector3(0.95f, 1.75f, 1.75f), Color.white, 91, 20, 0f, 3);
                for (int s = -1; s <= 1; s += 2) m.Rock(new Vector3(0.35f, 0.5f, s * 0.85f), new Vector3(0.8f, 0.95f, 0.7f), Color.white, 95 + s, 13, s * 30f, 2);
            });
            var renderer = ice.GetComponent<Renderer>();
            renderer.sharedMaterial = BuildKit.IceBlock;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            BoxCollider blocker = site.Block(wall.gameObject, Vector3.up * 1.4f, new Vector3(1.5f, 3f, 3f), 0f, true);
            ParticleSystem steam = BuildKit.CreateBurst(wall.transform, "Steam", new Color(0.9f, 0.96f, 1f, 0.3f), 70, 2.6f);
            steam.transform.localPosition = Vector3.up * 1f;
            BuildKit.SetFields(wall, ("ice", renderer), ("blocker", blocker), ("steam", steam), ("zone", site.Zone("Ledge")));
            rails.Finish(V(-18.2f, -4.4f), new Vector2Int(-15, 4));
        }

        // ---------------------------------------------------------------- 바위와 돌벽

        private static void CaveIce(IslandSite site)
        {
            ThinIce.Walk(site, UnderPlan.RowA, UnderPlan.RowB, 2);
            IceSheet(site, UnderPlan.Pond, UnderPlan.PondRadius + 0.8f);
            // 웅덩이와 얼어붙은 구덩이가 한 재질을 쓰므로 둘 다 맑은 얼음으로 보이게 넓게 잡는다
            Vector2 middle = site.Plan.Center + V(17f, -13f);
            BuildKit.IceMaterial.SetVector("_Center", new Vector4(middle.x, middle.y, 17f, 0f));

            Transform holder = BuildKit.Child(site.Root, "CaveProps", Vector3.zero);
            // 구멍으로 함께 쏟아진 얼음과 눈
            (string Prop, float X, float Z, float Scale)[] things =
            {
                ("SnowDrift", 1f, -30.4f, 2.2f), ("SnowDrift", 3f, -31.6f, 1.6f), ("SnowDrift", -1.4f, -32f, 1.7f), ("IceShard", 3.4f, -29.4f, 1.6f), ("IceShard", -1.8f, -29.8f, 1.3f), ("IceShard", 2f, -33f, 1.4f),
                ("SnowDrift", -24.6f, -15.6f, 1.6f), ("SnowDrift", -23f, -16.2f, 1.2f), ("IceShard", -1f, 6.2f, 1f), ("IceShard", 0.9f, 6.8f, 0.8f), ("SnowDrift", 0.2f, 6.3f, 1.2f), ("SnowDrift", -0.8f, 8f, 0.9f), ("SnowDrift", 1.2f, 8.6f, 0.7f),
                ("IceShard", 20.2f, -18.6f, 1.4f), ("IceShard", 29f, -6.6f, 1.2f), ("IceShard", -24f, -18.4f, 1.5f), ("IceShard", -17.4f, -18.6f, 1.2f), ("IceShard", -43f, -16.4f, 1.4f)
            };
            for (int i = 0; i < things.Length; i++) Grow(site, holder, things[i].Prop, V(things[i].X, things[i].Z), things[i].Scale, i * 67f);

            Vector3[] pillars = { new Vector3(-6.6f, -35.4f, 2.8f), new Vector3(7.4f, -35.2f, 3.2f), new Vector3(11.8f, -20.2f, 2.8f), new Vector3(17.4f, -6.4f, 2.6f), new Vector3(32.6f, -18.6f, 3f), new Vector3(-23.8f, -2.4f, 2.8f), new Vector3(-42.6f, -17f, 3f) };
            for (int i = 0; i < pillars.Length; i++) Put(site, "IcePillar", pillars[i].x, pillars[i].y, i * 50f, 3f, 1.5f, 1.5f, m => Structures.IcePillar(m, pillars[i].z, 130 + i));
            Put(site, "Crates", 11.6f, -5.2f, -14f, 1.5f, 2.4f, 1.2f, Structures.Crates);
            Put(site, "Crates", -13.8f, -5.8f, 90f, 1.5f, 2.4f, 1.2f, Structures.Crates);
        }

        // 피라미드 지하실의 돌벽과 바닥, 저수조
        private static void CellarWalls(IslandSite site)
        {
            const float height = 2.7f;
            var walls = new LowPolyMesh();
            int seed = 300;
            void Wall(float x0, float z0, float x1, float z1)
            {
                Vector2 a = V(x0, z0), b = V(x1, z1);
                Structures.Masonry(walls, new Vector3((x0 + x1) * 0.5f, IslandPlans.Ground - 0.1f, (z0 + z1) * 0.5f), Vector2.Distance(a, b), height, 0.6f, Shade(CellarStone, 0.86f), seed++, 0.03f, x0 == x1 ? 90f : 0f);
            }

            Wall(-8f, 7f, -8f, 22f);
            Wall(-8f, 22f, 3.2f, 22f);
            Wall(6f, 22f, 7f, 22f);
            Wall(7f, 11f, 7f, 22f);
            Wall(7f, 7f, 7f, 8f);
            Wall(-8f, 7f, -1.3f, 7f);
            Wall(1.3f, 7f, 7f, 7f);
            Wall(7f, 8f, 8.8f, 8f);
            Wall(7f, 11f, 8.8f, 11f);
            Wall(8.7f, 2.4f, 31.4f, 2.4f);
            Wall(8.7f, 2.4f, 8.7f, 8f);
            Wall(8.7f, 11f, 8.7f, 13.6f);
            Wall(31.4f, 2.4f, 31.4f, 13.6f);
            BuildKit.Part(site.Root, "CellarWalls", BuildKit.SaveMesh(site.MeshName("CellarWalls"), walls.ToMesh()), BuildKit.Solid);

            var random = new System.Random(88);
            GameObject floor = BuildKit.Model(site.Root, "CellarFloor", site.MeshName("CellarFloor"), Vector3.zero, 0f, m =>
            {
                foreach (Rect room in new[] { Rect.MinMaxRect(-8f, 7f, 7f, 22f), Rect.MinMaxRect(7f, 8f, 8.8f, 11f), Rect.MinMaxRect(8.8f, 2.4f, 31.4f, 13.2f) })
                    for (float x = room.xMin + 0.75f; x < room.xMax; x += 1.5f)
                        for (float z = room.yMin + 0.7f; z < room.yMax; z += 1.4f)
                        {
                            Vector2 p = V(x, z);
                            if (Vector2.Distance(p, UnderPlan.Cistern) < UnderPlan.CisternRadius + 0.7f || site.Plan.Height(p) < IslandPlans.Ground - 0.1f || site.Plan.InRamp(p) || random.NextDouble() < 0.06) continue;
                            m.Slab(new Vector3(x, IslandPlans.Ground - 0.045f, z), new Vector3(1.46f, 0.12f, 1.36f), Range(random, -1f, 1f), Shade(Hex("A07D58"), Range(random, 0.66f, 0.9f)), random.Next(), 0.035f, 0.02f);
                        }
            });
            BuildKit.NoShadow(floor);

            Vector2 cistern = UnderPlan.Cistern;
            float reach = UnderPlan.CisternRadius;
            BuildKit.Model(site.Root, "CisternRim", site.MeshName("CisternRim"), new Vector3(cistern.x, IslandPlans.Ground, cistern.y), 0f, m =>
            {
                for (int i = 0; i < 16; i++)
                {
                    float a = i * Mathf.PI / 8f;
                    m.Slab(new Vector3(Mathf.Cos(a) * (reach + 0.2f), 0.02f, Mathf.Sin(a) * (reach + 0.2f)), new Vector3(0.9f, 0.2f, 0.5f), -a * Mathf.Rad2Deg + 90f, Shade(CellarStone, 0.9f + i % 3 * 0.09f), i, 0.05f, 0.03f);
                }
            });
            MakeFresh(site.Pool(site.Root, "CisternWater", new Rect(cistern.x - 3f, cistern.y - 3f, 6f, 6f), IslandPlans.Ground - 0.22f, BuildKit.Lake, p => Vector2.Distance(p, cistern) < reach + 0.4f));

            for (int s = 0; s < 2; s++) Put(site, "CellarPots", -6.6f + s * 12.4f, 8.6f + s * 4.6f, s * 40f, 1f, 1.4f, 1.2f, m => Landmarks.Pots(m, 40 + s));
            Put(site, "FallenPillar", -5f, 11.6f, 74f, 1f, 4.6f, 1f, m => Structures.FallenPillar(m, CellarStone, 41));
        }

        // 바깥의 새까만 바위와, 햇빛이 몇 군데로만 떨어지게 하는 보이지 않는 천장
        private static void Backdrop(IslandSite site)
        {
            Rect area = site.Plan.Bounds;
            BuildKit.NoShadow(BuildKit.Model(site.Root, "Backdrop", site.MeshName("Backdrop"), new Vector3(area.center.x, -9f, area.center.y), 0f, m => m.Slab(Vector3.zero, new Vector3(420f, 0.2f, 420f), 0f, Hex("0A0D11"), 1, 0.01f, 0f)));

            const float lid = 12f, cell = 0.15f, margin = 14f;
            // x, z, 반지름. 구멍이 난 천장, 웅덩이 위, 구덩이 위, 끊긴 수로 위, 다리 위, 저수조 위, 곁방, 서쪽 구멍 밑, 물이 쏟아지는 도랑 끝
            Vector3[] pools = { new Vector3(1f, -30.4f, 3.4f), new Vector3(3f, -10f, 3.2f), new Vector3(25f, -11f, 3.6f), new Vector3(21f, 9f, 3.4f), new Vector3(25f, 19f, 2.6f), new Vector3(-21f, -10f, 3.2f), new Vector3(-41f, -11.4f, 2.6f), new Vector3(-2f, 15f, 3.2f), new Vector3(-11f, -10f, 2f), new Vector3(UnderPlan.MoulinSpot.x, UnderPlan.MoulinSpot.y, 1.8f), new Vector3(25f, -5.4f, 1.7f) };
            // 햇빛은 비스듬히 들어오므로 구멍은 빛이 떨어질 자리에서 해 쪽으로 물러나 있다
            Vector3 sun = Quaternion.Euler(WorldBuilder.SunAngles) * Vector3.forward;
            Vector3 slant = sun * ((lid - IslandPlans.Ground) / -sun.y);
            var mesh = new LowPolyMesh();
            for (float x = area.xMin - margin; x < area.xMax + margin; x += cell)
            {
                // 구멍을 만날 때까지 한 줄을 길게 이어 붙인다
                float from = area.yMin - margin, end = area.yMax + margin;
                for (float z = from; z < end; z += cell)
                {
                    if (!IsHole(x, z)) continue;
                    Strip(x, from, z);
                    from = z + cell;
                }

                Strip(x, from, end);
            }

            bool IsHole(float x, float z)
            {
                Vector2 lit = V(x + cell * 0.5f + slant.x, z + cell * 0.5f + slant.z);
                float ragged = Mathf.PerlinNoise(x * 0.5f + 60f, z * 0.5f + 60f) * 1.8f + Mathf.PerlinNoise(x * 1.7f + 90f, z * 1.7f + 90f) * 0.6f - 1.2f;
                return pools.Any(pool => Vector2.Distance(lit, V(pool.x, pool.y)) < pool.z + ragged);
            }

            void Strip(float x, float from, float to)
            {
                if (to - from < 0.01f) return;
                Vector3 a = new Vector3(x, lid, from), b = new Vector3(x, lid, to), c = b + Vector3.right * cell, d = a + Vector3.right * cell;
                mesh.Quad(a, b, c, d, Color.black);
                mesh.Quad(a, d, c, b, Color.black);
            }

            GameObject roof = BuildKit.Part(site.Root, "Ceiling", BuildKit.SaveMesh(site.MeshName("Ceiling"), mesh.ToMesh()), BuildKit.Solid);
            roof.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        }
    }
}
