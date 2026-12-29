using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;
using static PAP.Orbs.EditorTools.PlainIsle;
using Object = UnityEngine.Object;

namespace PAP.Orbs.EditorTools
{
    public class DesertRecipe : IsleRecipe
    {
        public override string Name => "Desert";
        public override int Order => 2;
        public override Vector3 Place => new Vector3(-188f, 0f, 14f);
        public override OrbTheme Orb => OrbTheme.Desert;
        public override Color Glass => Hex("F2E4CC");
        public override IslandPlan Plan() => DesertIsle.Plan();
        public override void Build(IslandSite site) => DesertIsle.Build(site);
        public override IsleParts Connect(IslandSite site) => DesertIsle.Connect(site);
    }

    /// <summary>
    /// 둘째 섬. 가운데가 잘려 있고 북쪽에는 큰 계단 피라미드가 서 있다.
    /// 평야 구슬로 서쪽 메사에 뿌리 길이 돋고, 선돌을 맞추면 그 위의 무덤이 열려 사막 구슬을 얻는다.
    /// 사막 구슬로는 수레를 보내 동쪽 골짜기를 메우고, 그 너머에서 평야로 던진다.
    /// </summary>
    public static class DesertIsle
    {
        private const float HoleRadius = 11.6f, Mesa = 7f, Cliff = 11.6f;
        private const float PoolLevel = 1.95f;

        private static readonly Vector2 Seat = V(-3.4f, -17f), Nest = V(54f, -18f), EastLaunch = V(66f, 5f);
        private static readonly Vector2 RootFoot = V(-22.4f, -3f), RootHead = V(-34.2f, -3f), Tomb = V(-49f, 5f), Oasis = V(27f, -21f), Pyramid = V(-4f, 35f), HeartSpot = V(-22f, 27.6f);
        private static readonly Vector2 GapWest = V(23.2f, 0f), GapEast = V(28.8f, 0f), NorthGate = V(9f, 19f), WestGate = V(-22f, 19f), CampGate = V(49.8f, -8f);
        private static readonly Color Sand = Structures.Sandstone;
        // 0번 줄이 동쪽 골짜기까지 간다. 13번 칸이 골짜기 한가운데다
        private static readonly RailTrack Track = new RailTrack(Vector2.zero,
            6, 0, 13, 0,
            0, 0, 6, 0, 3, 0, 3, 2, 0, 0, 0, -2, 3, 1, -2, 1, -1, 1, -1, -1, 0, -2, 0, 1);

        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_Desert", Theme = "Island_Desert", Density = 2.3f, Seed = 21, BaseHeight = PlainIsle.Ground, CoastNoise = 2.4f, Dunes = 0.34f,
                Land = new[]
                {
                    new Vector3(-62f, -18f, 9f), new Vector3(-50f, -22f, 13f), new Vector3(-34f, -28f, 13f), new Vector3(-16f, -28f, 13f), new Vector3(2f, -27f, 13f), new Vector3(-9f, -15f, 11f), new Vector3(20f, -29f, 13f), new Vector3(38f, -26f, 14f), new Vector3(54f, -20f, 13f),
                    new Vector3(-58f, 2f, 14f), new Vector3(-40f, 0f, 17f), new Vector3(-20f, 0f, 18f), new Vector3(0f, 0f, 18f), new Vector3(18f, 0f, 16f), new Vector3(36f, 2f, 15f), new Vector3(52f, 3f, 14f), new Vector3(65f, 4f, 9f),
                    new Vector3(-50f, 20f, 14f), new Vector3(-32f, 22f, 16f), new Vector3(-12f, 28f, 18f), new Vector3(8f, 28f, 17f), new Vector3(-4f, 43f, 14f), new Vector3(34f, 22f, 14f), new Vector3(50f, 19f, 11f), new Vector3(-26f, 38f, 9f), new Vector3(24f, 38f, 9f),
                    // 해안선의 흔들림이 섬 안쪽까지 구덩이를 파지 않게 속을 메운다
                    new Vector3(-27f, -17f, 9f), new Vector3(21f, 16f, 9f), new Vector3(24f, 29f, 9f),
                    new Vector3(-37f, -15f, 8f), new Vector3(12f, 13f, 7f),
                    new Vector3(21f, -18f, 9f), new Vector3(32f, -15f, 9f), new Vector3(-54f, -13f, 9f)
                },
                BeachIn = V(8f, -34f), BeachOut = V(9f, -52f), BeachHalfWidth = 9f, BeachFlare = 3.2f,
                Colors = new Palette
                {
                    SandDry = Hex("DCC08E"), SandWet = Hex("A07E57"), Rock = Hex("7E4D3A"), RockLight = Hex("BC8357"), Mud = Hex("8A6446"),
                    GroundA = Hex("B07F4B"), GroundB = Hex("C4965C"), GroundC = Hex("D6B079"), Path = Hex("B58D60"), GrassDark = Hex("7E7040"), GrassLight = Hex("C2AD6C")
                }
            };

            // 서쪽 메사와 그 위의 붉은 무덤 절벽. 남쪽 면을 파고들어 방이 있다
            plan.Disc(V(-46f, 1f), 14.6f, Mesa);
            plan.Disc(V(-60f, 2f), 13f, Mesa);
            plan.Box(V(-50f, 12.6f), V(11f, 7f), Cliff);
            plan.Disc(V(-60f, 14f), 6f, Cliff + 2f);
            plan.Box(V(Tomb.x, 8.4f), V(3.4f, 5f), Mesa, 0.7f);
            // 피라미드 터와 잘린 자리 사이의 능선. 문은 강 구슬과 얼음 구슬이 하나씩 연다
            plan.Box(V(-30f, 19f), V(5f, 1.6f), 6f);
            plan.Box(V(-6.4f, 19f), V(12.6f, 1.6f), 6f);
            plan.Box(V(19.6f, 19f), V(7.8f, 1.6f), 6f);
            // 동쪽 골짜기. 북쪽 바다에서 들어와 남쪽 능선에서 막힌다
            plan.Cut(new[] { V(27f, 58f), V(25.4f, 34f), V(26.6f, 18f), V(26f, 6f), V(26f, -6.4f) }, 1.9f, -1.2f, 1f);
            plan.Box(V(36f, -8f), V(11f, 1.7f), 6f);
            plan.Box(V(66.6f, -8f), V(14.2f, 1.7f), 6f);
            plan.Disc(V(37f, 10f), 4.4f, 5.4f);
            plan.Disc(V(38f, 11f), 2.6f, 8f);
            plan.Disc(V(50f, 20f), 6f, 5.2f);
            plan.Disc(V(-24f, -21f), 3.2f, 5f);
            // 남동쪽 오아시스
            plan.Disc(Oasis, 5.4f, 0.7f, 2f);
            plan.Waterways.Add((new[] { Oasis + V(0f, -0.1f), Oasis }, 6.2f));

            plan.Hole = new Vector3(0f, 0f, HoleRadius);
            OrbBoards.Prepare(plan);
            foreach (Vector3 spot in new[] { new Vector3(Seat.x, Seat.y, 3f), new Vector3(Nest.x, Nest.y, 3.2f), new Vector3(EastLaunch.x, EastLaunch.y, 4.4f), new Vector3(NorthGate.x, NorthGate.y, 3.4f), new Vector3(WestGate.x, WestGate.y, 3.4f), new Vector3(CampGate.x, CampGate.y, 3.4f), new Vector3(HeartSpot.x, HeartSpot.y, 4f), new Vector3(Tomb.x, 6f, 7f), new Vector3(RootFoot.x, RootFoot.y, 2.4f), new Vector3(RootHead.x, RootHead.y, 2.6f), new Vector3(Pyramid.x, Pyramid.y, 13f) }) plan.Flats.Add(spot);
            foreach (Vector2Int cell in Track.Links.Keys.Where(cell => cell.x > 5))
            {
                Vector2 at = Track.At(cell.x, cell.y);
                plan.Flats.Add(new Vector3(at.x, at.y, 1.6f));
                plan.Bare.Add(new Vector3(at.x, at.y, 2f));
            }

            plan.Flats.Add(new Vector3(GapEast.x + 1.4f, 0f, 2.4f));
            plan.Bare.Add(new Vector3(RootHead.x + 2f, RootHead.y, 2.2f));
            plan.AddPassage(RootFoot + V(-1.4f, 0f), RootHead + V(-0.6f, 0f), 1.15f);
            plan.AddPassage(GapWest, GapEast, 1f);

            plan.AddTrail(1f, V(8f, -36f), V(6f, -27f), V(1f, -21f), V(-3f, -19f));
            plan.AddTrail(1f, V(6f, -27f), V(16f, -29f), V(36f, -28f), V(47f, -21f), V(53f, -18.6f));
            plan.AddTrail(0.9f, V(-5f, -18f), V(-15f, -12f), V(-20f, -5f), RootFoot + V(1f, 0f));
            plan.AddTrail(0.9f, RootHead, V(-42f, -3f), V(-48f, 0f), Tomb);
            plan.AddTrail(0.8f, V(17f, -8f), V(20f, -3f), GapWest);
            plan.AddTrail(0.9f, GapEast, V(38f, -1f), V(50f, 1f), V(62f, 4.6f));
            plan.AddTrail(0.8f, V(15f, 6f), V(12f, 13f), V(9f, 17f), V(8f, 24f));
            plan.AddTrail(0.7f, V(-15f, -14f), V(-34f, -27f), V(-50f, -22f));
            plan.Finish();
            return plan;
        }

        public static void Build(IslandSite site)
        {
            BuildPyramid(site);
            BuildSouth(site);
            BuildEast(site);
            BuildWest(site);
            (float X, float Z, float Radius, float Height)[] stacks =
            {
                (-78f, -10f, 3f, 6f), (-74f, 20f, 3.6f, 8f), (-58f, 40f, 3f, 6.4f), (-66f, 34f, 2f, 4f), (44f, 40f, 3.8f, 8.6f), (52f, 35f, 2.2f, 5f), (74f, 18f, 2.6f, 5.4f), (70f, -20f, 2.4f, 4.6f), (-30f, -47f, 2.2f, 3.4f), (36f, -47f, 2f, 3f)
            };
            for (int i = 0; i < stacks.Length; i++) SeaRocks.Stack(site.Root, site.MeshName("SeaStack"), V(stacks[i].X, stacks[i].Z), stacks[i].Radius, stacks[i].Height, site.Plan.Colors, i + 41);
            SeaRocks.Arch(site.Root, site.MeshName("SeaArch"), V(-54f, -44f), 18f, 5f, 6.6f, site.Plan.Colors);
            SeaRocks.Arch(site.Root, site.MeshName("SeaArch"), V(8f, 62f), -8f, 5f, 7f, site.Plan.Colors);
        }

        public static IsleParts Connect(IslandSite site)
        {
            var parts = new IsleParts { Nest = OrbKit.Nest(site, Nest, "DryGrass", Sand) };
            OrbGate tomb = OrbKit.Gate(site, Tomb, 0f, 3.8f, Hex("A9704C"), 0f, 4f);
            OrbGate north = OrbKit.Gate(site, NorthGate, 0f, 4.8f, Sand), side = OrbKit.Gate(site, WestGate, 0f, 4.8f, Sand), camp = OrbKit.Gate(site, CampGate, 0f, 4.8f, Sand);
            // 피라미드 서쪽 뜰의 심장. 강 구슬의 짝이다
            parts.Heart = OrbKit.Heart(site, HeartSpot, OrbTheme.River, 20f);

            float Lift(Vector2Int cell) => OrbBoards.IsInside(site.Plan, Track, cell) ? 0.07f : cell.x > 11 ? 0f : site.Plan.Height(Track.At(cell.x, cell.y)) - PlainIsle.Ground;
            var gap = BuildKit.Child(site.Root, "GullyGap", new Vector3(26f, PlainIsle.Ground, 0f)).gameObject.AddComponent<RailGap>();
            RisingPath path = PuzzlePaths.WreckPath(site, "GullyBridge", GapWest, GapEast, null);
            BuildKit.SetFields(gap, ("path", path), ("cutscene", site.Scene(site.Root, new Vector3(25f, PlainIsle.Ground, 0f), 26f, 52f)));
            BuildKit.SetNumber(gap, "depth", 2.4f);

            var boards = new OrbBoards(site, parts, 14);
            boards.Stones(new[] { ".G. G", ". ...", "PS. .", "..S  " }, OrbKit.Opens(site, tomb, 34f, 46f));
            boards.Rails(Track, Lift, new[] { (-1, 0, false) }, V(5.6f, -5.4f), rails => rails.Join(gap, 13, 0), cell => cell.x < 12);
            boards.Channel(new[] { -1, 3, 2, 0, 0, 3, 12, 0, 0, 2, 9, 1, 1, 2, 6, 1, 1, 3, 12, 1, 2, 3, 13, 1, 2, 4, 4, 0, 3, 3, 6, 1, 3, 2, 5, 0, 3, 1, 9, 0, 2, 1, 6, 0, 2, 0, 6, 1, 3, 0, 11, 1, 3, -1, 1, 0, 4, 0, 8, 0 }, new[] { new Vector2Int(2, 4), new Vector2Int(3, -1), new Vector2Int(4, 0) }, OrbKit.Opens(site, side), parts.Heart);
            boards.Ice(new[] { "......", "..#...", "G#...#", "...#..", "..#..." }, new Vector2Int(5, -1), OrbKit.Opens(site, north));
            boards.Lava(new[] { "oooo", "oooo", " o  " }, new Vector2Int(3, -1), new Vector2Int(1, 3), OrbKit.Opens(site, camp));
            parts.Seat = OrbKit.Seat(site, Seat, Vector2.zero);
            parts.Refuge = BuildKit.Child(site.Root, "Refuge", site.Plan.OnGround(Seat + V(3f, -1.8f)));
            parts.Treasure = BuildKit.Child(site.Root, "TombDais", new Vector3(Tomb.x, Mesa + 0.36f, 9.6f));
            BuildKit.Model(site.Root, "TombStep", site.MeshName("TombStep"), new Vector3(Tomb.x, Mesa, 9.6f), 0f, m => m.Turned(Vector3.zero, Vector3.up, Hex("A9704C"), 24, new Vector2(1.15f, -0.1f), new Vector2(1.1f, 0.16f), new Vector2(0.8f, 0.2f), new Vector2(0.76f, 0.34f), new Vector2(0f, 0.36f)));
            parts.Launches.Add((OrbKit.Launch(site, EastLaunch, 88f, Sand), "Plain"));
            parts.Effects.Add(RootPath(site));
            return parts;
        }

        // 평야 구슬을 꽂으면 메사 벼랑에 굵은 뿌리들이 엉켜 내려와 오르막이 된다
        private static IslandEffect RootPath(IslandSite site)
        {
            Vector3 foot = site.Plan.OnGround(RootFoot), head = new Vector3(RootHead.x, Mesa + 0.02f, RootHead.y), way = head - foot;
            Transform holder = BuildKit.Child(site.Root, "RootPath", foot);
            const int count = 11;
            var pieces = new List<Object>();
            for (int i = 0; i < count; i++)
            {
                int index = i;
                float length = way.magnitude / count;
                Vector3 at = way * ((i + 0.5f) / count);
                GameObject piece = BuildKit.Model(holder, "Root", site.MeshName("Root"), at, 0f, m =>
                {
                    Vector3 along = way.normalized;
                    // 세로로 굽이치는 굵은 뿌리 다섯 가닥과, 그 위에 디딤판처럼 가로누운 가지
                    for (int k = 0; k < 5; k++)
                    {
                        var line = new List<Vector3>();
                        for (int s = 0; s <= 6; s++)
                        {
                            float t = (index + s / 6f) * 0.9f + k * 1.7f;
                            line.Add(along * ((s / 6f - 0.5f) * length * 1.08f) + new Vector3(0f, -0.2f + 0.07f * Mathf.Cos(t * 1.4f), (k - 2) * 0.5f + Mathf.Sin(t) * 0.22f));
                        }

                        m.Bar(line, _ => 0.17f - k % 3 * 0.03f, Shade(Hex("6E5638"), 0.86f + k % 3 * 0.12f), 9);
                    }

                    for (int k = 0; k < 2; k++)
                    {
                        Vector3 rung = along * ((k - 0.5f) * length * 0.5f) + Vector3.down * 0.05f;
                        m.Bar(new[] { rung + new Vector3(0f, -0.12f, -1.28f), rung + new Vector3(0.05f, 0f, -0.5f), rung + new Vector3(-0.04f, 0.01f, 0.45f), rung + new Vector3(0f, -0.14f, 1.3f) }, _ => 0.1f, Shade(Hex("8A6C46"), 0.9f + (index + k) % 3 * 0.1f), 8);
                    }

                    for (int s = -1; s <= 1; s += 2) m.LeafCluster(new Vector3(0f, 0.12f, s * 1.32f), new Vector3(0.5f, 0.3f, 0.3f), Hex("33501F"), Hex("7E9C45"), 60, 0.13f, index * 3 + s + 5, 0.25f);
                });
                pieces.Add(piece.transform);
            }

            float half = way.magnitude * 0.5f;
            Transform deck = BuildKit.Child(holder, "RootBridge", way * 0.5f);
            deck.localRotation = Quaternion.FromToRotation(Vector3.right, way.normalized);
            var box = deck.gameObject.AddComponent<BoxCollider>();
            box.size = new Vector3(half * 2f + 0.5f, 0.24f, 2.7f);
            box.center = Vector3.down * 0.12f;
            box.enabled = false;
            BoxCollider blocker = site.TurtleBlock(holder, new Vector3(-7.2f, 3f, 0f), new Vector3(0.6f, 9f, 3.2f));
            var effect = holder.gameObject.AddComponent<GrowthEffect>();
            BuildKit.SetArray(effect, "pieces", pieces);
            BuildKit.SetFields(effect, ("deck", box), ("blocker", blocker));
            return effect;
        }

        // ---------------------------------------------------------------- 북쪽: 계단 피라미드와 끊긴 수로

        private static void BuildPyramid(IslandSite site)
        {
            const float side = 25f, step = 1.12f, shrink = 1.62f;
            GameObject pyramid = site.Place("StepPyramid", Pyramid.x, Pyramid.y, 0f, m =>
            {
                for (int tier = 0; tier < 14; tier++)
                {
                    float half = side * 0.5f - tier * shrink * 0.5f, y = tier * step;
                    int count = Mathf.Max(2, Mathf.RoundToInt(half * 2f / 1.7f));
                    for (int face = 0; face < 4; face++)
                    {
                        Quaternion turn = Quaternion.Euler(0f, face * 90f, 0f);
                        for (int i = 0; i < count; i++)
                        {
                            float x = -half + (i + 0.5f) * half * 2f / count;
                            // 남쪽 계단이 지나는 자리와, 세월에 떨어져 나간 돌
                            if ((face == 2 && Mathf.Abs(x) < 1.7f) || (tier > 1 && (i * 7 + tier * 11 + face * 5) % 23 == 0)) continue;
                            m.Slab(turn * new Vector3(x, y + step * 0.5f - 0.1f, half - 0.75f), new Vector3(half * 2f / count * 0.985f, step * 1.02f, 1.5f), face * 90f, Shade(Color.Lerp(Sand, Hex("B07F52"), (i * 3 + tier) % 5 * 0.2f), 0.84f + (i * 5 + tier * 3 + face) % 6 * 0.045f), tier * 200 + face * 50 + i, 0.1f, 0.05f);
                        }
                    }
                }

                // 꼭대기까지 곧게 오르는 계단과 양옆 난간
                for (int i = 0; i < 42; i++)
                {
                    float t = i / 42f;
                    m.Slab(new Vector3(0f, t * 14f * step - 0.05f, -side * 0.5f - 0.1f + t * 14f * shrink * 0.5f), new Vector3(2.9f, 0.4f, 0.62f), 0f, Shade(Hex("D3AE7C"), 0.86f + i % 4 * 0.05f), i + 4000, 0.04f, 0.02f);
                    if (i % 3 == 0)
                        for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 1.7f, t * 14f * step + 0.2f, -side * 0.5f - 0.1f + t * 14f * shrink * 0.5f), new Vector3(0.6f, 1.3f, 1.1f), 0f, Shade(Sand, 1.02f), i + 5000 + s, 0.08f, 0.04f);
                }

                // 꼭대기의 작은 사당
                for (int k = 0; k < 4; k++) m.Tube(new Vector3(k % 2 * 2f - 1f, 14f * step - 0.6f, k / 2 * 2f - 1f), new Vector3(k % 2 * 2f - 1f, 14f * step + 1.9f, k / 2 * 2f - 1f), 0.22f, 0.18f, 10, Shade(Sand, 1.08f), Shade(Sand, 1.12f));
                m.Slab(new Vector3(0f, 14f * step + 2.1f, 0f), new Vector3(3f, 0.45f, 3f), 0f, Shade(Sand, 1.05f), 6001, 0.08f, 0.04f);
                m.Slab(new Vector3(0f, 14f * step + 2.6f, 0f), new Vector3(1.8f, 0.6f, 1.8f), 0f, Hex("D2A24A"), 6002, 0.08f, 0.02f);
            });
            site.Block(pyramid, Vector3.up * 3f, new Vector3(side, 6f, side));
            for (int s = -1; s <= 1; s += 2) Put(site, "Obelisk", Pyramid.x + s * 4.6f, 22.4f + 0.2f, 0f, new Vector3(1.5f, 5f, 1.5f), m => Structures.Obelisk(m, 7f, Sand, 5 + s));

            // 북동쪽에서 내려오다 끊긴 수로와 멈춘 물레
            for (int i = 0; i < 2; i++) Put(site, "Aqueduct", 18.6f - i * 0.4f, 31.6f - i * 8.6f + 0f, 0f, new Vector3(3.6f, 2f, 7.6f), m => Structures.Aqueduct(m, 7.6f, 3.4f), 3.6f - i * 0.3f);
            GameObject house = Put(site, "WheelHouse", 20f, 41f, 0f, new Vector3(4.4f, 3f, 3.8f), Structures.WheelHouse);
            BuildKit.Model(house.transform, "WaterWheel", "Orb_WaterWheel", new Vector3(0f, 1.9f, -3f), 0f, Structures.WaterWheel);
            Put(site, "Pillar", -17.6f, 22.6f, 10f, new Vector3(1.4f, 3f, 1.4f), m => Structures.Pillar(m, 5f, 0.6f, Sand, false, 61));
            Put(site, "Pillar", -28.4f, 24.4f, 50f, new Vector3(1.4f, 2f, 1.4f), m => Structures.Pillar(m, 2.6f, 0.6f, Sand, true, 62));
            Put(site, "FallenPillar", -26f, 34f, 70f, new Vector3(1f, 1f, 4.6f), m => Structures.FallenPillar(m, Sand, 63));
        }

        // ---------------------------------------------------------------- 남쪽: 해변, 기둥길, 오아시스

        private static void BuildSouth(IslandSite site)
        {
            // 해변에서 받침까지 늘어선 부러진 기둥길
            Vector2[] road = { V(3.6f, -29f), V(11f, -30.6f), V(1.4f, -24.6f), V(9.4f, -24.4f), V(-7f, -21.6f), V(4f, -16.8f) };
            for (int i = 0; i < road.Length; i++)
            {
                int index = i;
                bool isBroken = i % 3 != 0;
                Put(site, "Pillar", road[i].x, road[i].y, i * 40f, new Vector3(1.5f, 3f, 1.5f), m => Structures.Pillar(m, isBroken ? 2f + index % 2 * 1.4f : 5f, 0.6f, Sand, isBroken, 20 + index));
            }

            // 모래에서 솟은 거대한 돌손
            Put(site, "BuriedHand", -36f, -20.6f, 24f, new Vector3(2.6f, 3f, 2f), m => Landmarks.BuriedHand(m, Sand), -0.3f, 2f);
            Put(site, "RowBoat", 19.6f, -36.4f, -40f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Structures.WoodLight), 0.05f);
            Put(site, "Signpost", 12.6f, -26.8f, 10f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 5));

            // 대상들이 쉬는 오아시스
            site.Pool(site.Root, "OasisWater", new Rect(Oasis.x - 8f, Oasis.y - 8f, 16f, 16f), PoolLevel, BuildKit.Lake, p => Vector2.Distance(p, Oasis) < 7.4f);
            Transform grove = BuildKit.Child(site.Root, "Grove", Vector3.zero);
            for (int i = 0; i < 26; i++)
            {
                float angle = i * 2.399f, reach = 6.1f + i * 7 % 5 * 0.42f;
                Vector2 at = Oasis + V(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                if (site.Plan.TrailDistance(at) < 0.9f || site.Plan.Height(at) < 1.6f) continue;
                bool isPalm = i % 3 == 0;
                Grow(site, grove, isPalm ? "Palm" : i % 3 == 1 ? "Reed" : "TallGrass", at, isPalm ? 1f + i % 4 * 0.13f : 1f, i * 61f);
                if (isPalm) site.Plan.Obstacles.Add(new Obstacle { Center = at, Half = Vector2.one * 0.4f });
            }

            Put(site, "Tent", 36.6f, -20.6f, -36f, new Vector3(3f, 2f, 3.2f), m => Landmarks.Tent(m, 3f, 3.2f, true));
            Put(site, "Tent", 41f, -17.4f, 24f, new Vector3(2.6f, 2f, 2.8f), m => Landmarks.Tent(m, 2.6f, 2.8f, false));
            Put(site, "Campfire", 40f, -22.4f, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire);
            Put(site, "Crates", 43.6f, -20.8f, 14f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Put(site, "Cart", 33.6f, -31.6f, 70f, new Vector3(2.8f, 1.5f, 1.7f), Structures.Cart);
            Put(site, "Pots", 37.4f, -24.6f, 0f, new Vector3(1.6f, 0.9f, 1.4f), m => Landmarks.Pots(m, 7));
            // 옛 도시의 무너진 담
            for (int i = 0; i < 3; i++) Put(site, "BrokenWall", -20f - i * 6.6f, -30.6f + i % 2 * 1.4f, 12f - i * 14f, new Vector3(5.4f, 1.8f, 0.8f), m => Structures.Masonry(m, Vector3.zero, 5.4f, 2.6f, 0.7f, Sand, 81 + i, 0.4f));
            Put(site, "Trilithon", -47f, -24f, -20f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.4f, 3.6f, Sand, 77));
        }

        // ---------------------------------------------------------------- 동쪽 곶과 서쪽 메사

        private static void BuildEast(IslandSite site)
        {
            GameObject ribs = site.Place("GiantRibs", 46f, 7.4f, -10f, m => Landmarks.GiantRibs(m, Hex("DCCFB4"), 6));
            ribs.transform.localScale = Vector3.one * 1.7f;
            for (int s = -1; s <= 1; s += 2) site.Block(ribs, new Vector3(0f, 1f, s * 1.45f), new Vector3(6.4f, 2.4f, 0.6f));
            Put(site, "Watchtower", 57f, 12f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 7f, Sand, 41));
            Put(site, "MineCart", 34f, -3.6f, -30f, new Vector3(2.2f, 1.4f, 1.2f), Landmarks.MineCart);
            Put(site, "BrokenWall", 44f, -4f, 6f, new Vector3(5f, 1.8f, 0.8f), m => Structures.Masonry(m, Vector3.zero, 5f, 2.4f, 0.7f, Sand, 91, 0.4f));
            Put(site, "Obelisk", 58f, -2.4f, 12f, new Vector3(1.4f, 4f, 1.4f), m => Structures.Obelisk(m, 5.4f, Sand, 9), -0.2f);
            Put(site, "BrokenWall", 18f, 9.4f, 70f, new Vector3(4.4f, 1.8f, 0.8f), m => Structures.Masonry(m, Vector3.zero, 4.4f, 2.2f, 0.7f, Sand, 93, 0.4f));
        }

        private static void BuildWest(IslandSite site)
        {
            // 무덤 앞에 늘어선 기둥과 높은 돌기둥. 멀리 아래에서도 보인다
            foreach (int s in new[] { -1, 1 })
            {
                Put(site, "Pillar", Tomb.x + s * 5f, 2.4f, 0f, new Vector3(1.5f, 4f, 1.5f), m => Structures.Pillar(m, s < 0 ? 5.4f : 3f, 0.62f, Hex("B9825A"), s > 0, 100 + s));
                Put(site, "Pillar", Tomb.x + s * 5f, -2.6f, 0f, new Vector3(1.5f, 4f, 1.5f), m => Structures.Pillar(m, s > 0 ? 5.4f : 2.2f, 0.62f, Hex("B9825A"), s < 0, 104 + s));
            }

            Put(site, "Obelisk", -60f, -3.4f, 20f, new Vector3(1.4f, 4f, 1.4f), m => Structures.Obelisk(m, 6f, Hex("B9825A"), 13));
            Put(site, "Pots", -44.4f, 3f, 0f, new Vector3(1.6f, 0.9f, 1.4f), m => Landmarks.Pots(m, 17));
        }
    }
}
