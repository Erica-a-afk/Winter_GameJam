using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;
using static PAP.Orbs.EditorTools.PlainIsle;

namespace PAP.Orbs.EditorTools
{
    public class IceRecipe : IsleRecipe
    {
        public override string Name => "Ice";
        public override int Order => 4;
        public override Vector3 Place => new Vector3(215f, 0f, -20f);
        public override OrbTheme Orb => OrbTheme.Ice;
        public override Color Glass => Hex("DDEFF8");
        public override IslandPlan Plan() => IceIsle.Plan();
        public override void Build(IslandSite site) => IceIsle.Build(site);
        public override IsleParts Connect(IslandSite site) => IceIsle.Connect(site);
    }

    /// <summary>
    /// 넷째 섬. 북동쪽에 큰 빙벽이 솟고 바다까지 갈라진 틈이 파고든다.
    /// 강 구슬의 물길로 빙벽 계단을 열어 얼음 구슬을 얻고, 얼음과 사막 구슬로 서쪽의 문 둘을 차례로 열어 화산 섬으로 던진다.
    /// </summary>
    public static class IceIsle
    {
        private const float HoleRadius = 11.6f, Shelf = 6.6f, Berg = 12f;

        private static readonly Vector2 Seat = V(-1f, -18f), Nest = V(-48f, -24f), LaunchAt = V(-54f, 33f), Treasure = V(37f, 29f), HeartSpot = V(47f, -6f);
        private static readonly Vector2 StairGate = V(24f, 18.6f), WestGate = V(-26f, 5f), CapeGate = V(-42f, 16f), ShoreGate = V(-41f, -10f);
        private static readonly Color Stone = Hex("8FA3B2");
        private static readonly RailTrack Track = new RailTrack(Vector2.zero, -3, 0, 10, 0, -1, 0, -1, -3, -1, -2, -3, -2, 3, 0, 3, 3, -2, -2, -2, 2, -1, 0, -1, 2);

        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_Ice", Theme = "Island_Ice", Density = 1.8f, Seed = 26, BaseHeight = PlainIsle.Ground, CoastNoise = 2.9f,
                Land = new[]
                {
                    new Vector3(0f, 0f, 21f), new Vector3(-20f, 2f, 17f), new Vector3(-38f, 2f, 15f), new Vector3(-54f, 4f, 11f), new Vector3(-52f, 20f, 12f), new Vector3(-54f, 32f, 9.4f), new Vector3(-38f, 24f, 14f), new Vector3(-22f, 20f, 13f),
                    new Vector3(-48f, -22f, 13f), new Vector3(-34f, -24f, 13f), new Vector3(-18f, -24f, 14f), new Vector3(0f, -26f, 14f), new Vector3(16f, -26f, 13f), new Vector3(30f, -16f, 14f), new Vector3(46f, -8f, 14f), new Vector3(58f, 0f, 9f),
                    new Vector3(24f, 6f, 16f), new Vector3(40f, 10f, 13f), new Vector3(6f, 28f, 14f), new Vector3(24f, 32f, 14f), new Vector3(38f, 30f, 13f), new Vector3(-8f, 34f, 10f),
                    // 해안선의 흔들림이 섬 안쪽까지 구덩이를 파지 않게 속을 메운다
                    new Vector3(19f, -12f, 9f), new Vector3(-11f, 16f, 9f), new Vector3(34f, -2f, 9f), new Vector3(-44f, -13f, 8f),
                    new Vector3(-29f, -12f, 9f), new Vector3(16f, 19f, 9f), new Vector3(-46f, 12f, 8f), new Vector3(-31f, 13f, 8f), new Vector3(11f, -16f, 8f),
                    new Vector3(-37f, -12f, 7f), new Vector3(-14f, -13f, 7f), new Vector3(30f, 20f, 9f), new Vector3(9f, 16f, 7f),
                    new Vector3(32f, -30f, 9f), new Vector3(43f, -22f, 10f), new Vector3(55f, -14f, 9f)
                },
                BeachIn = V(4f, -31f), BeachOut = V(3f, -50f), BeachHalfWidth = 8.4f, BeachFlare = 3f,
                Colors = new Palette
                {
                    SandDry = Hex("AEB9C2"), SandWet = Hex("6F8091"), Rock = Hex("4F7191"), RockLight = Hex("A5C6DA"),
                    GroundA = Hex("A4BCD0"), GroundB = Hex("C2D3E0"), GroundC = Hex("DDE6EC"), Path = Hex("93A8B8"), GrassDark = Hex("7C939C"), GrassLight = Hex("C5D3D6")
                }
            };

            // 북동쪽 빙벽과 그 뒤로 솟은 빙산
            plan.Box(V(26f, 32.6f), V(24f, 11f), Shelf);
            plan.Disc(V(10f, 33f), 7.4f, Berg);
            plan.Peak(V(22f, 40f), 8.6f, 19f, 0.85f);
            plan.Peak(V(48f, 36f), 6.4f, 13f, 0.85f);
            plan.Peak(V(-10f, 32f), 8f, 11f, 0.9f);
            // 서쪽을 가르는 능선들
            // 서문 북쪽은 바다까지 이어져야 문을 돌아가는 샛길이 없다
            plan.Box(V(-26f, 23f), V(1.7f, 15.4f), 6.2f);
            plan.Box(V(-26f, -4f), V(1.7f, 6.4f), 6.2f);
            plan.Box(V(-32f, -10f), V(6.4f, 1.5f), 5.8f);
            plan.Box(V(-55f, -10f), V(11.4f, 1.5f), 5.8f);
            plan.Box(V(-33f, 16f), V(6.4f, 1.5f), 5.8f);
            plan.Box(V(-56f, 16f), V(11.4f, 1.5f), 5.8f);
            plan.Peak(V(-57f, 5f), 5.4f, 8f, 0.9f);
            plan.Peak(V(34f, -22f), 6f, 8.6f, 0.9f);
            // 넓은 눈밭이 하얗게만 보이지 않게 솟은 바위 턱
            plan.Disc(V(-13f, 20.8f), 2.4f, 4.6f);
            plan.Disc(V(45f, -18f), 2.6f, 4.8f);
            plan.Disc(V(-57f, -18f), 2.4f, 4.4f);

            // 바다에서 파고든 푸른 틈. 끝이 막혀 있어 돌아가면 된다
            plan.Cut(new[] { V(38f, -34f), V(37f, -14f), V(33f, -8f) }, 1.5f, -1.8f, 0.9f);
            plan.Cut(new[] { V(-14f, -44f), V(-13f, -28f), V(-16f, -22.6f) }, 1.4f, -1.8f, 0.9f);
            plan.Cut(new[] { V(66f, 12f), V(50f, 8f), V(42f, 6.4f) }, 1.4f, -1.8f, 0.9f);
            plan.AddRamp(V(24f, 15.6f), PlainIsle.Ground, V(24f, 24.4f), Shelf, 2.2f);

            plan.Hole = new Vector3(0f, 0f, HoleRadius);
            OrbBoards.Prepare(plan);
            Track.Flatten(plan);
            foreach (Vector3 spot in new[] { new Vector3(Seat.x, Seat.y, 3f), new Vector3(Nest.x, Nest.y, 3.4f), new Vector3(LaunchAt.x, LaunchAt.y, 4.4f), new Vector3(Treasure.x, Treasure.y, 3.4f), new Vector3(HeartSpot.x, HeartSpot.y, 4f), new Vector3(WestGate.x, WestGate.y, 3.4f), new Vector3(CapeGate.x, CapeGate.y, 3.4f), new Vector3(ShoreGate.x, ShoreGate.y, 3.4f) }) plan.Flats.Add(spot);

            plan.AddTrail(1f, V(4f, -33f), V(3f, -25f), V(1f, -20f));
            plan.AddTrail(0.9f, V(1f, -21f), V(-8f, -19f), V(-20f, -18.6f), V(-34f, -21f), V(-46f, -23f));
            plan.AddTrail(0.9f, V(-20f, -18.6f), V(-21.4f, -8f), V(-21.4f, 2f), V(-26f, 5f), V(-34f, 5f), V(-42f, 8f), V(-42f, 16f), V(-45f, 24f), V(-52f, 31f));
            plan.AddTrail(0.8f, V(-41f, -14f), V(-41f, -10f), V(-41f, -4f), V(-37f, 4f));
            plan.AddTrail(0.9f, V(3f, -23f), V(16f, -19f), V(24f, -10f), V(24f, 4f), V(24f, 14f));
            plan.AddTrail(0.8f, V(24f, 25f), V(24f, 29.4f), V(30f, 29.8f), V(35f, 28.8f));
            plan.AddTrail(0.8f, V(25f, 0f), V(36f, -1f), V(43f, -5f));
            plan.Finish();
            return plan;
        }

        public static void Build(IslandSite site)
        {
            // 빙벽을 따라 선 얼음 기둥과 고드름 아치
            Vector2[] pillars = { V(13f, 20.4f), V(17f, 21.4f), V(34f, 20.6f), V(41f, 19.6f), V(-20f, 24f), V(-31f, 22f), V(-34f, -4f), V(28f, -24f), V(52f, -14f), V(56f, 4f), V(-24f, -30f), V(22f, -27f) };
            for (int i = 0; i < pillars.Length; i++)
            {
                int index = i;
                if (site.Plan.Inland(pillars[i]) > 1f && site.Plan.TrailDistance(pillars[i]) > 1.6f) Put(site, "IcePillar", pillars[i].x, pillars[i].y, i * 40f, new Vector3(1.7f, 3f, 1.7f), m => Structures.IcePillar(m, 3.4f + index % 4 * 1.3f, 20 + index));
            }

            GameObject arch = site.Place("IceArch", 24f, 28.2f, 0f, m => Structures.IceArch(m, 7.4f, 5.4f, 5));
            for (int s = -1; s <= 1; s += 2) site.Block(arch, new Vector3(s * 3.7f, 1.4f, 0f), new Vector3(1.8f, 2.8f, 1.8f));
            // 얼음 구슬을 둘러싼 수정들
            for (int i = 0; i < 6; i++)
            {
                float angle = (i * 52f + 10f) * Mathf.Deg2Rad;
                Vector2 at = Treasure + V(Mathf.Cos(angle), Mathf.Sin(angle)) * 4.6f;
                if (site.Plan.TrailDistance(at) > 1.3f) Put(site, "IcePillar", at.x, at.y, i * 33f, new Vector3(1.5f, 3f, 1.5f), m => Structures.IcePillar(m, 2.6f + i % 3, 60 + i));
            }

            // 얼음에 붙들린 난파선, 사람들이 살던 자리
            Put(site, "Shipwreck", 17f, -36.4f, 64f, new Vector3(4f, 3f, 9f), Structures.Shipwreck, -0.4f);
            GameObject igloo = Put(site, "Igloo", 13f, -24.6f, 20f, new Vector3(4.6f, 2.4f, 4.6f), Landmarks.Igloo);
            igloo.name = "Igloo";
            Put(site, "Igloo", -30f, -29f, -50f, new Vector3(4.6f, 2.4f, 4.6f), Landmarks.Igloo);
            Put(site, "FishingSpot", -40f, -30f, 0f, new Vector3(1.6f, 1f, 1.6f), Landmarks.FishingSpot);
            Put(site, "SnowTurtle", -9f, -26f, 30f, new Vector3(2f, 1.2f, 2.4f), Landmarks.SnowTurtle);
            Put(site, "Campfire", -27f, -23.4f, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire);
            Put(site, "Crates", 9.6f, -28.6f, 34f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Put(site, "Signpost", 7.4f, -24.4f, 6f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 14));
            // 서쪽 능선 너머의 옛 문돌과 고래 뼈
            Put(site, "Trilithon", -37f, 24f, 24f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.6f, Stone, 31));
            GameObject ribs = site.Place("WhaleRibs", -47f, -1.6f, 14f, m => Landmarks.GiantRibs(m, Hex("D9DEDC"), 6));
            ribs.transform.localScale = Vector3.one * 1.4f;
            site.Block(ribs, Vector3.up, new Vector3(6f, 2f, 2.4f));
            Put(site, "Watchtower", -61f, 27f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 6.4f, Stone, 36));
            for (int i = 0; i < 5; i++)
            {
                int index = i;
                float angle = (i * 62f - 40f) * Mathf.Deg2Rad;
                Vector2 at = HeartSpot + V(Mathf.Cos(angle), Mathf.Sin(angle)) * 6.6f;
                if (site.Plan.Inland(at) > 1.6f && site.Plan.TrailDistance(at) > 1.5f) Put(site, "Pillar", at.x, at.y, i * 40f, new Vector3(1.4f, 3f, 1.4f), m => Structures.Pillar(m, index % 2 == 0 ? 4.6f : 2.2f, 0.56f, Shade(Stone, 1.1f), index % 2 == 1, 70 + index));
            }

            RiverIsle.BuildSea(site, new[] { (-70f, 14f, 3f, 7f), (-66f, -14f, 2.6f, 5f), (-46f, 46f, 3f, 6.4f), (0f, 52f, 3.6f, 8.6f), (42f, 52f, 3.2f, 7f), (62f, 26f, 3.8f, 9f), (70f, -8f, 2.6f, 5f), (52f, -30f, 3f, 6f), (-30f, -46f, 2.2f, 3.6f) }, V(24f, 58f), V(-74f, -2f), 91);
            Floes(site);
        }

        // 둘레 바다에 떠 있는 유빙
        private static void Floes(IslandSite site)
        {
            var random = new System.Random(8);
            BuildKit.Model(site.Root, "IceFloes", site.MeshName("IceFloes"), Vector3.zero, 0f, m =>
            {
                for (int i = 0, done = 0; i < 400 && done < 46; i++)
                {
                    Vector2 at = V(Range(random, -78f, 78f), Range(random, -56f, 60f));
                    if (site.Plan.Inland(at) > -3f || site.Plan.Inland(at) < -13f || Vector2.Distance(at, V(3f, -48f)) < 11f) continue;
                    float size = Range(random, 1.2f, 3.4f);
                    m.Slab(new Vector3(at.x, 0.06f, at.y), new Vector3(size, 0.6f, size * Range(random, 0.6f, 1f)), Range(random, 0f, 180f), Color.Lerp(Hex("B7D3E2"), Hex("EAF2F6"), Range(random, 0f, 1f)), i, 0.16f, 0.2f);
                    done++;
                }
            });
        }

        public static IsleParts Connect(IslandSite site)
        {
            var parts = new IsleParts { Nest = OrbKit.Nest(site, Nest, "SnowDrift", Stone) };
            OrbGate stair = OrbKit.Gate(site, StairGate, 0f, 4.2f, Stone, 3.4f), west = OrbKit.Gate(site, WestGate, 90f, 4.8f, Stone), cape = OrbKit.Gate(site, CapeGate, 0f, 4.8f, Stone), shore = OrbKit.Gate(site, ShoreGate, 0f, 4.8f, Stone);
            parts.Heart = OrbKit.Heart(site, HeartSpot, OrbTheme.Plain, -24f);

            var boards = new OrbBoards(site, parts, 31);
            boards.Channel(new[] { -1, 0, 2, 0, 0, 0, 9, 0, 0, 1, 12, 1, 1, 1, 11, 1, 1, 0, 12, 1, 2, 0, 12, 0, 2, -1, 1, 0, 1, 2, 12, 1, 2, 2, 12, 1, 2, 3, 6, 0, 3, 3, 6, 1, 3, 2, 3, 0, 4, 2, 8, 0 }, new[] { new Vector2Int(2, -1), new Vector2Int(4, 2) }, OrbKit.Opens(site, stair, 36f));
            boards.Ice(new[] { "....#.", "....G.", "......", "#.....", "...#.." }, new Vector2Int(3, -1), OrbKit.Opens(site, west));
            ResultPlug plug = boards.Plug(Track, 10, 0, OrbKit.Opens(site, cape));
            boards.Rails(Track, cell => 0.07f, new[] { (-3, -2, true), (-2, 1, false), (-1, -1, false) }, V(5.4f, -7f), rails => rails.Join(plug, 10, 0), cell => cell.x < 10);
            boards.Stones(new[] { "S...G", " S ..", ".S G.", "... G" }, parts.Heart);
            boards.Lava(new[] { "ooooo", "oooo ", "oooo ", "ooo  " }, new Vector2Int(1, -1), new Vector2Int(5, 0), OrbKit.Opens(site, shore));

            parts.Seat = OrbKit.Seat(site, Seat, Vector2.zero);
            parts.Refuge = BuildKit.Child(site.Root, "Refuge", site.Plan.OnGround(Seat + V(3f, -1.8f)));
            parts.Treasure = RiverIsle.Dais(site, Treasure, Hex("B8D2E0"));
            parts.Launches.Add((OrbKit.Launch(site, LaunchAt, -42f, Stone), "Volcano"));
            return parts;
        }
    }
}
