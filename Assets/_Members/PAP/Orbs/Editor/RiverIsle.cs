using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;
using static PAP.Orbs.EditorTools.PlainIsle;

namespace PAP.Orbs.EditorTools
{
    public class RiverRecipe : IsleRecipe
    {
        public override string Name => "River";
        public override int Order => 3;
        public override Vector3 Place => new Vector3(110f, 0f, -150f);
        public override OrbTheme Orb => OrbTheme.River;
        public override Color Glass => Hex("D3EDEA");
        public override IslandPlan Plan() => RiverIsle.Plan();
        public override void Build(IslandSite site) => RiverIsle.Build(site);
        public override IsleParts Connect(IslandSite site) => RiverIsle.Connect(site);
        public override void Dress(OrbWorlds world, OrbTheme theme) => RiverPieces.Dress(world, theme);
    }

    /// <summary>
    /// 셋째 섬. 북쪽 절벽에서 떨어진 물이 서쪽 숲을 끼고 바다까지 흐른다.
    /// 사막 구슬의 수레로 절벽 위 계단을 열어 강 구슬을 얻고, 강과 평야 구슬로 동쪽의 문 둘을 차례로 열어 얼음 섬으로 던진다.
    /// </summary>
    public static class RiverIsle
    {
        private const float HoleRadius = 11.6f, Cliff = 6.4f, Crown = 9.6f, Level = 1.95f;

        private static readonly Vector2 Seat = V(-1f, -18f), Nest = V(-46f, 21f), LaunchAt = V(60f, 30f), Treasure = V(4f, 36f), HeartSpot = V(-43f, -15f);
        private static readonly Vector2 StairGate = V(10f, 21.4f), EastGate = V(27f, -7f), CapeGate = V(45f, 14f), RidgeGate = V(27f, 31f);
        private static readonly Vector2[] Stream = { V(-15f, 27f), V(-16f, 21f), V(-22.6f, 13f), V(-24f, 3f), V(-22.4f, -8f), V(-25f, -19f), V(-23f, -29f), V(-25f, -52f) };
        private static readonly Vector2 BridgeWest = V(-27.4f, -2.6f), BridgeEast = V(-19.6f, -2.6f), LowWest = V(-28f, -22.4f), LowEast = V(-20.6f, -22.4f);
        private static readonly Color Stone = Hex("8B8F88");
        private static readonly RailTrack Track = new RailTrack(Vector2.zero, 0, 0, 10, 0, 1, 0, -1, 0, -1, 0, -1, -2, 3, 0, 0, 0, -1, -2, -1, 3, -1, -1, 3, -1, -1, 3, -3, 3);

        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_River", Theme = "Island_River", Density = 1.7f, Seed = 17, BaseHeight = PlainIsle.Ground, CoastNoise = 2.6f,
                Land = new[]
                {
                    new Vector3(0f, 0f, 21f), new Vector3(-20f, 0f, 17f), new Vector3(-38f, -4f, 16f), new Vector3(-52f, 8f, 13f), new Vector3(-46f, 22f, 13f), new Vector3(-30f, 18f, 15f), new Vector3(-44f, -18f, 13f), new Vector3(-26f, -20f, 14f),
                    new Vector3(-6f, -24f, 14f), new Vector3(10f, -26f, 14f), new Vector3(24f, -20f, 13f), new Vector3(38f, -10f, 15f), new Vector3(52f, -2f, 13f), new Vector3(62f, 10f, 9f), new Vector3(60f, 29f, 9.4f), new Vector3(46f, 24f, 14f),
                    new Vector3(34f, 14f, 14f), new Vector3(-12f, 34f, 14f), new Vector3(6f, 36f, 14f), new Vector3(20f, 32f, 13f), new Vector3(34f, 34f, 11f), new Vector3(-28f, 32f, 10f),
                    // 해안선의 흔들림이 섬 안쪽까지 구덩이를 파지 않게 속을 메운다
                    new Vector3(16f, 13f, 11f), new Vector3(20f, 2f, 10f), new Vector3(8f, 20f, 10f), new Vector3(22f, 22f, 9f), new Vector3(-14f, -13f, 8f), new Vector3(-10f, 20f, 8f),
                    new Vector3(-16f, 15f, 7f), new Vector3(-2f, 21f, 10f), new Vector3(21f, -9f, 9f), new Vector3(30f, 24f, 7f),
                    new Vector3(41f, 2f, 10f), new Vector3(57f, 18f, 10f), new Vector3(-46f, -26f, 10f), new Vector3(36f, -25f, 9f), new Vector3(53f, -14f, 10f)
                },
                BeachIn = V(8f, -31f), BeachOut = V(9f, -50f), BeachHalfWidth = 8.6f, BeachFlare = 3.2f,
                Colors = new Palette
                {
                    SandDry = Hex("C6B48E"), SandWet = Hex("84745C"), Mud = Hex("8F7650"), Rock = Hex("4A5258"), RockLight = Hex("868B84"),
                    GroundA = Hex("37593A"), GroundB = Hex("4E7040"), GroundC = Hex("7B8D4E"), Path = Hex("8E7F62"), GrassDark = Hex("2F5134"), GrassLight = Hex("86A05A")
                }
            };

            // 북쪽 절벽과 그 위의 큰 바위. 물이 시작되는 자리다
            plan.Box(V(-2f, 35f), V(27.4f, 11f), Cliff);
            plan.Disc(V(-15f, 37f), 7.4f, Crown);
            plan.Disc(V(20f, 38f), 5f, Crown);
            // 동쪽을 가르는 두 능선
            plan.Box(V(27f, -23f), V(1.6f, 13f), 6f);
            plan.Box(V(27f, 10f), V(1.6f, 14f), 6f);
            plan.Box(V(34f, 14f), V(8f, 1.5f), 5.8f);
            plan.Box(V(61f, 14f), V(13f, 1.5f), 5.8f);
            plan.Disc(V(38f, -2f), 3.6f, 4.8f);
            // 서쪽 숲의 두 단 언덕
            plan.Disc(V(-53f, 6f), 6.4f, 4.4f);
            plan.Disc(V(-55f, 7f), 3.6f, 6.4f);

            // 폭포 밑 웅덩이와 바다까지의 강
            plan.Cut(new[] { V(-15f, 38f), V(-15f, 25f) }, 1.7f, Cliff - 0.7f, 0.9f);
            plan.Disc(V(-15f, 40f), 2.4f, Cliff - 0.7f, 0.8f);
            plan.Disc(V(-15.6f, 20.6f), 3.6f, 0.7f, 1.2f);
            plan.Cut(Stream.Skip(1).ToArray(), 2.5f, 0.6f, 1.2f);
            plan.Waterways.Add((Stream, 3.3f));
            plan.AddRamp(V(10f, 18.4f), PlainIsle.Ground, V(10f, 26.6f), Cliff, 2.2f);
            plan.AddRamp(V(23.4f, 31f), Cliff, V(31f, 31f), PlainIsle.Ground, 2f);
            plan.AddPassage(BridgeWest, BridgeEast, 1.1f);
            plan.AddPassage(LowWest, LowEast, 1.1f);

            plan.Hole = new Vector3(0f, 0f, HoleRadius);
            OrbBoards.Prepare(plan);
            Track.Flatten(plan);
            foreach (Vector3 spot in new[] { new Vector3(Seat.x, Seat.y, 3f), new Vector3(Nest.x, Nest.y, 3.4f), new Vector3(LaunchAt.x, LaunchAt.y, 4.4f), new Vector3(Treasure.x, Treasure.y, 3.4f), new Vector3(HeartSpot.x, HeartSpot.y, 4f), new Vector3(EastGate.x, EastGate.y, 3.4f), new Vector3(CapeGate.x, CapeGate.y, 3.4f) }) plan.Flats.Add(spot);
            foreach (Vector2 end in new[] { BridgeWest + V(-1f, 0f), BridgeEast + V(1f, 0f), LowWest + V(-1f, 0f), LowEast + V(1f, 0f) }) plan.Flats.Add(new Vector3(end.x, end.y, 1.8f));

            plan.AddTrail(1f, V(8f, -33f), V(6f, -25f), V(1f, -20f));
            plan.AddTrail(0.9f, V(1f, -21f), V(-10f, -20f), V(-19f, -22.4f));
            plan.AddTrail(0.9f, V(-29f, -22.4f), V(-36f, -20f), V(-42f, -9f), V(-36f, -3f), V(-28.6f, -2.6f));
            plan.AddTrail(0.9f, V(-18f, -2.6f), V(-16.6f, -2.6f));
            plan.AddTrail(0.9f, V(-40f, -5f), V(-41f, 8f), V(-45f, 17f));
            plan.AddTrail(0.9f, V(6f, -25f), V(17f, -18f), V(22f, -9f), V(26f, -7f), V(34f, -8f), V(46f, 0f), V(45.4f, 9f), V(45f, 14f), V(47f, 21f), V(57f, 28f));
            // 동문 밖에서 선돌 터와 우물로
            plan.AddTrail(0.8f, V(41f, -7f), V(45f, -11f), V(50f, -14f));
            plan.AddTrail(0.8f, V(46f, 0f), V(50f, -1f), V(52f, -3f));
            plan.AddTrail(0.8f, V(21f, -6f), V(20.4f, 8f), V(12f, 17.4f));
            plan.AddTrail(0.8f, V(10f, 27f), V(7f, 31f), V(4f, 34f));
            plan.AddTrail(0.8f, V(10f, 28.6f), V(22f, 31f));
            plan.AddTrail(0.8f, V(32f, 31f), V(40f, 26f), V(46f, 22f));
            plan.Finish();
            return plan;
        }

        public static void Build(IslandSite site)
        {
            BuildRiver(site);
            foreach ((Vector2 a, Vector2 b) in new[] { (BridgeWest, BridgeEast), (LowWest, LowEast) })
            {
                Vector2 middle = (a + b) * 0.5f;
                float half = Vector2.Distance(a, b) * 0.5f;
                GameObject bridge = BuildKit.Model(site.Root, "StoneBridge", site.MeshName("StoneBridge"), new Vector3(middle.x, site.BridgeBase(a, b) - 0.02f, middle.y), 0f, m => Structures.ArchBridge(m, half, 2.2f, Stone));
                site.Deck(bridge, half, 2.2f, x => Structures.BridgeY(x, half));
            }

            // 강가의 물방앗간과 끊긴 수로
            GameObject mill = Put(site, "WheelHouse", -31.4f, 5.4f, 90f, new Vector3(4.4f, 3f, 3.8f), Structures.WheelHouse);
            BuildKit.Model(mill.transform, "WaterWheel", "Orb_WaterWheel", new Vector3(0f, 1.9f, -3f), 0f, Structures.WaterWheel).AddComponent<Spinner>();
            for (int i = 0; i < 2; i++) Put(site, "Aqueduct", -33f - i * 0.3f, 16f - i * 7.6f + 3f, 0f, new Vector3(3.2f, 2f, 7.4f), m => Structures.Aqueduct(m, 7.4f, 2.4f), -0.2f);
            // 숲속의 옛 성소: 토템, 문돌, 이끼 낀 거석
            float[] angles = { 30f, 90f, 150f, 210f, 330f };
            for (int i = 0; i < angles.Length; i++)
            {
                int index = i;
                Vector2 at = HeartSpot + V(Mathf.Cos(angles[i] * Mathf.Deg2Rad), Mathf.Sin(angles[i] * Mathf.Deg2Rad)) * 7f;
                if (site.Plan.Inland(at) > 1.6f && site.Plan.TrailDistance(at) > 1.4f) Put(site, "Menhir", at.x, at.y, i * 50f, new Vector3(1f, 2f, 0.8f), m => Structures.Menhir(m, 2.4f + index % 3 * 0.7f, 40 + index));
            }

            Put(site, "Totem", -50f, 15f, 30f, new Vector3(1f, 3f, 1f), m => Landmarks.Totem(m, 4.6f, 3));
            Put(site, "Totem", -38.6f, 13f, -20f, new Vector3(1f, 3f, 1f), m => Landmarks.Totem(m, 3.6f, 8));
            Put(site, "Trilithon", -36f, -13f, 70f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.4f, Stone, 12));
            Put(site, "Watchtower", -56f, 18f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 6f, Stone, 22));
            // 절벽 위의 물의 신전 터
            for (int i = 0; i < 6; i++)
            {
                int index = i;
                Vector2 at = Treasure + V(i % 2 * 9f - 4.5f, i / 2 * 3.6f - 2.6f);
                Put(site, "ShrinePillar", at.x, at.y, i * 30f, new Vector3(1.4f, 3f, 1.4f), m => Structures.Pillar(m, index is 1 or 4 ? 2.2f : 4.8f, 0.56f, Shade(Stone, 1.1f), index is 1 or 4, 50 + index));
            }

            Put(site, "ShrineWall", Treasure.x, Treasure.y + 6.6f, 0f, new Vector3(9f, 3f, 0.9f), m => Structures.Masonry(m, Vector3.zero, 9f, 4.2f, 0.9f, Stone, 61, 0.5f));
            // 남쪽 나루와 난파선, 동쪽 망루와 집터
            Put(site, "RowBoat", 0.6f, -34f, -34f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Structures.WoodLight), 0.05f);
            Put(site, "Signpost", 11.6f, -25f, -8f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 9));
            Put(site, "Crates", 16.6f, -27.4f, 20f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Put(site, "Beehives", 17f, -13.6f, 0f, new Vector3(2.6f, 1.2f, 1.2f), Landmarks.Beehives);
            Put(site, "RuinedWall", 39f, -14.4f, 14f, new Vector3(5.6f, 2f, 0.8f), m => Structures.Masonry(m, Vector3.zero, 5.6f, 2.8f, 0.7f, Stone, 71, 0.5f));
            Put(site, "Well", 52f, -5f, 0f, new Vector3(2f, 1.6f, 2f), Structures.Well);
            Put(site, "Watchtower", 61f, 8f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 8f, Stone, 27));
            Put(site, "FallenPillar", 52f, 20f, 40f, new Vector3(1f, 1f, 4.6f), m => Structures.FallenPillar(m, Stone, 81));
            BuildSea(site, new[] { (-68f, 12f, 3.2f, 7f), (-64f, -16f, 2.4f, 4.6f), (-40f, 40f, 3.4f, 7.6f), (6f, 58f, 3f, 6f), (44f, 44f, 3.6f, 8f), (74f, 22f, 2.6f, 5f), (70f, -10f, 2.8f, 5.6f), (40f, -34f, 2.2f, 3.6f), (-42f, -40f, 2.6f, 4.4f) }, V(-2f, 60f), V(66f, -22f), 61);
        }

        /// <summary>둘레 바다의 바위기둥과 아치 둘</summary>
        internal static void BuildSea(IslandSite site, (float X, float Z, float Radius, float Height)[] stacks, Vector2 archA, Vector2 archB, int seed)
        {
            for (int i = 0; i < stacks.Length; i++) SeaRocks.Stack(site.Root, site.MeshName("SeaStack"), V(stacks[i].X, stacks[i].Z), stacks[i].Radius, stacks[i].Height, site.Plan.Colors, i + seed);
            SeaRocks.Arch(site.Root, site.MeshName("SeaArch"), archA, -10f, 5f, 6.6f, site.Plan.Colors);
            SeaRocks.Arch(site.Root, site.MeshName("SeaArch"), archB, 58f, 4.4f, 5.8f, site.Plan.Colors);
        }

        private static void BuildRiver(IslandSite site)
        {
            float top = Cliff - 0.36f;
            var fall = new List<Vector3> { new Vector3(-15f, top, 40f), new Vector3(-15f, top - 0.02f, 32f), new Vector3(-15f, top - 0.06f, 26f), new Vector3(-15.1f, top - 0.5f, 24.8f), new Vector3(-15.2f, 4.2f, 24.2f), new Vector3(-15.3f, Level + 0.2f, 23.6f), new Vector3(-15.4f, Level - 0.3f, 23.2f) };
            site.Stream(site.Root, "RiverFall", fall, 1.75f, BuildKit.Spill);
            site.Pool(site.Root, "FallPool", new Rect(-21f, 15f, 11f, 10f), Level, BuildKit.Lake, p => Vector2.Distance(p, V(-15.6f, 20.6f)) < 4.6f);
            site.Stream(site.Root, "River", site.AtLevel(IslandSite.Smoothed(Stream.Skip(1).ToArray()), Level + 0.01f), 2.9f, BuildKit.Water);
            ParticleSystem spray = BuildKit.CreateSpray(site.Root, 1.5f);
            spray.transform.localPosition = new Vector3(-15.3f, Level + 0.1f, 23f);
            ParticleSystem.MainModule main = spray.main;
            main.playOnAwake = true;
            Transform bank = BuildKit.Child(site.Root, "Bank", Vector3.zero);
            for (int i = 0; i < 6; i++) Grow(site, bank, "Boulder_Slate", V(-15f + (i % 2 * 2f - 1f) * (2.6f + i * 0.2f), 25.6f - i * 1.5f), 0.9f + i % 3 * 0.25f, i * 67f, -0.3f);
            List<Vector2> line = IslandSite.Smoothed(Stream.Skip(1).ToArray(), 1.6f);
            for (int i = 0; i < line.Count; i++)
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector2 way = (line[Mathf.Min(i + 1, line.Count - 1)] - line[Mathf.Max(i - 1, 0)]).normalized, at = line[i] + V(-way.y, way.x) * (s * (2.7f + (i * 7 + s) % 3 * 0.24f));
                    if ((i + s) % 4 == 0 || site.Plan.Height(at) < 1.2f || site.Plan.InPassage(at) || site.Plan.Inland(at) < 1f) continue;
                    Grow(site, bank, i % 3 == 0 ? "TallGrass" : "Reed", at, 0.85f + i % 4 * 0.13f, i * 47f);
                }
        }

        public static IsleParts Connect(IslandSite site)
        {
            var parts = new IsleParts { Nest = OrbKit.Nest(site, Nest, "Fern", Stone) };
            OrbGate stair = OrbKit.Gate(site, StairGate, 0f, 4.2f, Stone, 3.4f), east = OrbKit.Gate(site, EastGate, 90f, 4.8f, Stone), cape = OrbKit.Gate(site, CapeGate, 0f, 4.8f, Stone), ridge = OrbKit.Gate(site, RidgeGate, 90f, 3.9f, Stone, 3.4f);
            parts.Heart = OrbKit.Heart(site, HeartSpot, OrbTheme.Volcano, 30f);

            var boards = new OrbBoards(site, parts, 23);
            // 수레가 누르면 절벽 계단이 열려 강 구슬에 닿는다
            ResultPlug plug = boards.Plug(Track, 10, 0, OrbKit.Opens(site, stair, 36f));
            boards.Rails(Track, cell => 0.07f, new[] { (-1, 3, true), (-1, 2, false) }, V(5.4f, -7f), rails => rails.Join(plug, 10, 0), cell => cell.x < 10);
            boards.Channel(new[] { -1, 1, 2, 0, 0, 1, 12, 1, 0, 2, 3, 1, 1, 2, 12, 0, 1, 1, 13, 1, 1, 0, 9, 0, 0, 0, 3, 1, 0, -1, 1, 0, 2, 1, 12, 0, 2, 0, 12, 1, 3, 0, 9, 0, 3, 1, 6, 0, 4, 1, 8, 0 }, new[] { new Vector2Int(0, -1), new Vector2Int(4, 1) }, OrbKit.Opens(site, east));
            boards.Stones(new[] { "GG ..", ".. .S", " ..SP", " ...." }, OrbKit.Opens(site, cape));
            boards.Ice(new[] { "....#.", "......", ".#...#", "...#..", "#.....", "....#G" }, new Vector2Int(0, -1), OrbKit.Opens(site, ridge));
            boards.Lava(new[] { "  ooo", "ooooo", "ooooo", " oooo" }, new Vector2Int(4, -1), new Vector2Int(5, 2), parts.Heart);

            parts.Seat = OrbKit.Seat(site, Seat, Vector2.zero);
            parts.Refuge = BuildKit.Child(site.Root, "Refuge", site.Plan.OnGround(Seat + V(3f, -1.8f)));
            parts.Treasure = Dais(site, Treasure, Shade(Stone, 1.05f));
            parts.Launches.Add((OrbKit.Launch(site, LaunchAt, 40f, Stone), "Ice"));
            return parts;
        }

        /// <summary>섬의 구슬이 놓여 있는 낮은 단</summary>
        internal static Transform Dais(IslandSite site, Vector2 at, Color stone)
        {
            GameObject dais = site.Place("OrbDais", at.x, at.y, 0f, m => m.Turned(Vector3.zero, Vector3.up, stone, 24, new Vector2(1.15f, -0.1f), new Vector2(1.1f, 0.16f), new Vector2(0.8f, 0.2f), new Vector2(0.76f, 0.34f), new Vector2(0f, 0.36f)));
            return BuildKit.Child(dais.transform, "Treasure", Vector3.up * 0.36f);
        }
    }
}
