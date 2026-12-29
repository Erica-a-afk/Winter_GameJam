using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;
using static PAP.Orbs.EditorTools.PlainIsle;

namespace PAP.Orbs.EditorTools
{
    public class VolcanoRecipe : IsleRecipe
    {
        public override string Name => "Volcano";
        public override int Order => 5;
        public override Vector3 Place => new Vector3(120f, 0f, 122f);
        public override OrbTheme Orb => OrbTheme.Volcano;
        public override Color Glass => Hex("F0D8C8");
        public override IslandPlan Plan() => VolcanoIsle.Plan();
        public override void Build(IslandSite site) => VolcanoIsle.Build(site);
        public override IsleParts Connect(IslandSite site) => VolcanoIsle.Connect(site);
    }

    /// <summary>
    /// 다섯째 섬. 북쪽에 화산이 솟아 용암이 동쪽 바다로 흘러내린다.
    /// 얼음 구슬로 동쪽 대장간의 문을 열어 화산 구슬을 얻고, 화산과 강 구슬로 서쪽의 문 둘을 차례로 열어 평야로 돌려보낸다.
    /// </summary>
    public static class VolcanoIsle
    {
        private const float HoleRadius = 11.6f, LavaLevel = 1.9f;
        // 화산의 반지름과 높이, 산비탈에 파인 용암 골의 깊이와 반폭, 그 안에 차오른 용암의 두께
        private const float ConeRadius = 22f, ConeTop = 27f, BowlHeight = 18.4f, BedDepth = 0.7f, BedHalfWidth = 1.9f, LavaDepth = 0.3f;

        private static readonly Vector2 Seat = V(-1f, -18f), Nest = V(47f, -25f), LaunchAt = V(-57f, -27f), Treasure = V(53f, 25f), HeartSpot = V(-41f, 12f), Crater = V(-2f, 41f);
        private static readonly Vector2 ForgeGate = V(41f, 13f), WestGate = V(-26f, -5f), CapeGate = V(-43f, -14f), ShoreGate = V(-26f, -26f);
        private static readonly Vector2[] Flow = { V(4f, 37f), V(10f, 32f), V(17f, 28f), V(23f, 28f), V(29f, 32f), V(32f, 40f), V(34f, 58f) };
        // 화구 안에서 시작해 바다까지 가는 용암 한 줄기
        private static readonly Vector2[] Spill = new[] { Crater + V(1.6f, -1f) }.Concat(Flow).ToArray();
        private static readonly Color Stone = Hex("6E6468");
        private static readonly RailTrack Track = new RailTrack(Vector2.zero, -2, 0, 10, 0, 0, 0, 0, 3, 0, 3, 0, 1, 0, 1, 3, 1);

        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_Volcano", Theme = "Island_Volcano", Density = 1.9f, Seed = 33, BaseHeight = PlainIsle.Ground, CoastNoise = 2.6f,
                Land = new[]
                {
                    new Vector3(0f, 0f, 21f), new Vector3(-20f, 0f, 17f), new Vector3(-38f, 0f, 15f), new Vector3(-52f, 4f, 12f), new Vector3(-40f, 14f, 14f), new Vector3(-24f, 20f, 15f), new Vector3(-56f, -26f, 9.6f), new Vector3(-42f, -26f, 13f),
                    new Vector3(-26f, -24f, 13f), new Vector3(-8f, -26f, 14f), new Vector3(10f, -26f, 14f), new Vector3(28f, -22f, 14f), new Vector3(46f, -22f, 13f), new Vector3(24f, 0f, 16f), new Vector3(40f, 0f, 15f), new Vector3(54f, 6f, 11f),
                    new Vector3(46f, 22f, 13f), new Vector3(56f, 26f, 10f), new Vector3(30f, 20f, 13f), new Vector3(12f, 28f, 16f), new Vector3(-4f, 38f, 18f), new Vector3(-20f, 36f, 12f), new Vector3(20f, 38f, 13f),
                    // 해안선의 흔들림이 섬 안쪽까지 구덩이를 파지 않게 속을 메운다
                    new Vector3(-14f, -15f, 9f), new Vector3(-9f, 20f, 9f), new Vector3(18f, -13f, 9f),
                    new Vector3(17f, 13f, 9f), new Vector3(0f, 20f, 8f), new Vector3(37f, -13f, 8f),
                    new Vector3(61f, 17f, 9f), new Vector3(23f, -33f, 8f)
                },
                BeachIn = V(5f, -31f), BeachOut = V(4f, -50f), BeachHalfWidth = 8.4f, BeachFlare = 3f,
                Colors = new Palette
                {
                    SandDry = Hex("55504F"), SandWet = Hex("322F33"), Rock = Hex("2C2931"), RockLight = Hex("5F565A"),
                    GroundA = Hex("474045"), GroundB = Hex("5A5052"), GroundC = Hex("75665F"), Path = Hex("80726E"), HasEmberCracks = true, GrassDark = Hex("40362F"), GrassLight = Hex("7D6248")
                }
            };

            // 화산과 기슭의 용암 언덕
            plan.Peak(Crater, ConeRadius, ConeTop, 1.02f);
            plan.Disc(Crater, 3f, BowlHeight, 1.6f);
            // 서문 북쪽 능선은 용암 언덕을 지나 바다까지 이어져야 샛길이 없다. 언덕이 능선을 덮도록 먼저 새긴다
            plan.Box(V(-26f, 34f), V(1.7f, 16f), 6.2f);
            plan.Peak(V(-24f, 31f), 9f, 10f, 0.95f);
            // 용암이 흐르는 골. 화구 테두리부터 파 내려가야 줄기가 산에 묻히지 않는다
            foreach (Vector2 at in IslandSite.Smoothed(Spill))
            {
                float away = Vector2.Distance(at, Crater);
                if (away < 2f || away > ConeRadius) continue;
                float slope = PlainIsle.Ground + (ConeTop - PlainIsle.Ground) * (1f - away / ConeRadius);
                plan.Disc(at, BedHalfWidth, Mathf.Clamp(slope - BedDepth, 1f, BowlHeight), 0.8f);
            }

            plan.Cut(Flow.Skip(2).ToArray(), 2.3f, 1f, 1.1f);
            plan.Waterways.Add((Spill, 3.2f));
            // 동북쪽 대장간 터를 가르는 능선
            plan.Box(V(30.6f, 13f), V(8f, 1.6f), 6f);
            plan.Box(V(56f, 13f), V(12.4f, 1.6f), 6f);
            plan.Box(V(27.6f, 20f), V(1.7f, 8f), 6f);
            // 서쪽을 가르는 능선들
            plan.Box(V(-26f, 10.9f), V(1.7f, 13.3f), 6.2f);
            plan.Box(V(-26f, -15.6f), V(1.7f, 8f), 6.2f);
            plan.Box(V(-26f, -36f), V(1.7f, 7.4f), 6.2f);
            plan.Box(V(-33f, -14f), V(7.2f, 1.5f), 5.8f);
            plan.Box(V(-57f, -14f), V(11.4f, 1.5f), 5.8f);
            plan.Disc(V(-53f, 6f), 4.6f, 5.4f);
            plan.Disc(V(-54.6f, 7f), 2.6f, 8f);
            plan.Disc(V(34f, -8.6f), 3.4f, 4.8f);

            plan.Hole = new Vector3(0f, 0f, HoleRadius);
            OrbBoards.Prepare(plan);
            Track.Flatten(plan);
            foreach (Vector3 spot in new[] { new Vector3(Seat.x, Seat.y, 3f), new Vector3(Nest.x, Nest.y, 3.4f), new Vector3(LaunchAt.x, LaunchAt.y, 4.4f), new Vector3(Treasure.x, Treasure.y, 3.4f), new Vector3(HeartSpot.x, HeartSpot.y, 4f), new Vector3(ForgeGate.x, ForgeGate.y, 3.4f), new Vector3(WestGate.x, WestGate.y, 3.4f), new Vector3(CapeGate.x, CapeGate.y, 3.4f), new Vector3(ShoreGate.x, ShoreGate.y, 3.4f) }) plan.Flats.Add(spot);

            plan.AddTrail(1f, V(5f, -33f), V(4f, -25f), V(1f, -20f));
            plan.AddTrail(0.9f, V(4f, -24f), V(18f, -21f), V(32f, -20f), V(45f, -24f));
            plan.AddTrail(0.9f, V(24f, -19f), V(24f, -4f), V(34f, 2f), V(41f, 7f), V(41f, 13f), V(44f, 19f), V(51f, 24f));
            plan.AddTrail(0.9f, V(1f, -21f), V(-10f, -20f), V(-20.4f, -16f), V(-21f, -7f), V(-26f, -5f), V(-34f, -5f), V(-42f, -8f), V(-43f, -14f), V(-46f, -21f), V(-54f, -26f));
            plan.AddTrail(0.8f, V(-36f, -4f), V(-39f, 4f), V(-41f, 8f));
            plan.AddTrail(0.8f, V(-15f, -22f), V(-26f, -26f), V(-40f, -25f));
            plan.Finish();
            return plan;
        }

        public static void Build(IslandSite site)
        {
            BuildLava(site);
            // 북동쪽 옛 대장간. 화산 구슬이 불 제단 앞에 놓여 있다
            Put(site, "Forge", 46f, 29f, -14f, new Vector3(5f, 3f, 4f), Structures.Forge);
            Put(site, "FireAltar", 57.6f, 30.6f, 40f, new Vector3(2.4f, 2f, 2.4f), Landmarks.FireAltar);
            Put(site, "MineCart", 38.6f, 24f, 30f, new Vector3(2.2f, 1.4f, 1.2f), Landmarks.MineCart);
            Put(site, "Crates", 50f, 17.6f, 12f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            // 현무암 첨탑들
            Vector2[] spires = { V(-19f, 20.6f), V(18.4f, 19f), V(23f, 14.6f), V(33f, -28f), V(40f, -13f), V(-32f, 20f), V(-48f, 16f), V(-36f, -31f), V(-14f, -29f), V(-34f, 3f), V(16f, -29f) };
            for (int i = 0; i < spires.Length; i++)
            {
                int index = i;
                if (site.Plan.Inland(spires[i]) > 1.4f && site.Plan.TrailDistance(spires[i]) > 1.9f) Put(site, "BasaltSpire", spires[i].x, spires[i].y, i * 40f, new Vector3(2.6f, 3f, 2.6f), m => Structures.BasaltSpire(m, 3f + index % 4 * 1.2f, 10 + index));
            }

            // 서쪽 뜰의 무너진 거상과 심장을 둘러선 기둥
            Put(site, "Colossus", -31.6f, 12f, 120f, new Vector3(3.6f, 4f, 3f), Structures.Colossus, -0.3f, 0.9f);
            for (int i = 0; i < 5; i++)
            {
                int index = i;
                float angle = (i * 60f + 20f) * Mathf.Deg2Rad;
                Vector2 at = HeartSpot + V(Mathf.Cos(angle), Mathf.Sin(angle)) * 6.4f;
                if (site.Plan.Inland(at) > 1.6f && site.Plan.TrailDistance(at) > 1.5f) Put(site, "Pillar", at.x, at.y, i * 40f, new Vector3(1.4f, 3f, 1.4f), m => Structures.Pillar(m, index % 2 == 0 ? 4.8f : 2f, 0.58f, Stone, index % 2 == 1, 60 + index));
            }

            GameObject ribs = site.Place("DragonRibs", -34f, -20f, 8f, m => Landmarks.GiantRibs(m, Hex("8E857E"), 6));
            ribs.transform.localScale = Vector3.one * 1.3f;
            site.Block(ribs, Vector3.up, new Vector3(6f, 2f, 2.2f));
            Put(site, "RowBoat", -3f, -34.4f, 30f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Shade(Structures.Wood, 0.7f)), 0.05f);
            Put(site, "Signpost", 9f, -24.8f, 0f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 19));
            Put(site, "RuinedWall", 21f, -26.6f, 8f, new Vector3(5.6f, 2f, 0.8f), m => Structures.Masonry(m, Vector3.zero, 5.6f, 2.8f, 0.7f, Stone, 73, 0.5f));
            Put(site, "Trilithon", 49f, -15.6f, -20f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.2f, 3.6f, Stone, 41));
            Put(site, "Watchtower", -63f, -22f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 6.4f, Stone, 46), 0f, 0.9f);
            RiverIsle.BuildSea(site, new[] { (-66f, 14f, 3.2f, 7.6f), (-70f, -8f, 2.4f, 5f), (-40f, 38f, 3.4f, 8f), (-20f, 58f, 2.8f, 6f), (52f, 44f, 3.2f, 7f), (72f, 20f, 3f, 6.6f), (70f, -10f, 2.6f, 5f), (62f, -32f, 2.8f, 5.4f), (-20f, -46f, 2f, 3.2f) }, V(-52f, 36f), V(68f, 6f), 121);
        }

        private static void BuildLava(IslandSite site)
        {
            GameObject crater = BuildKit.Model(site.Root, "CraterLava", site.MeshName("CraterLava"), new Vector3(Crater.x, 19f, Crater.y), 0f, m => m.Blob(Vector3.zero, new Vector3(3.4f, 0.3f, 3.4f), Color.white, Color.white, 3, 0.05f, 4));
            crater.GetComponent<Renderer>().sharedMaterial = BuildKit.LavaLake;
            BuildKit.NoShadow(crater);
            // 화구를 넘쳐 산비탈을 타고 골로 흘러드는 용암
            var points = new List<Vector3>();
            foreach (Vector2 p in IslandSite.Smoothed(Spill, 0.7f))
            {
                float inland = site.Plan.Inland(p);
                if (inland < -3f) break;
                float level = Mathf.Max(LavaLevel, site.Plan.Height(p) + LavaDepth);
                if (points.Count > 0) level = Mathf.Min(level, points[^1].y);
                // 끝이 네모나게 잘려 보이지 않게 물속으로 천천히 잠긴다
                points.Add(new Vector3(p.x, Mathf.Lerp(-1.4f, level, Mathf.Clamp01((inland + 2.6f) / 2.6f)), p.y));
            }

            site.Stream(site.Root, "LavaRiver", points, p => Mathf.Lerp(2.7f, 1.3f, Mathf.Clamp01((p.y - 2f) / 4f)) * Mathf.Clamp01((p.y + 1.4f) / 1.3f), BuildKit.Lava);
        }

        public static IsleParts Connect(IslandSite site)
        {
            var parts = new IsleParts { Nest = OrbKit.Nest(site, Nest, "AshMound", Stone) };
            OrbGate forge = OrbKit.Gate(site, ForgeGate, 0f, 4.8f, Stone), west = OrbKit.Gate(site, WestGate, 90f, 4.8f, Stone), cape = OrbKit.Gate(site, CapeGate, 0f, 4.8f, Stone), shore = OrbKit.Gate(site, ShoreGate, 90f, 4.8f, Stone);
            parts.Heart = OrbKit.Heart(site, HeartSpot, OrbTheme.Desert, 24f);

            var boards = new OrbBoards(site, parts, 41);
            boards.Ice(new[] { "...#..", "#.....", "....#.", ".G....", "......", "..#..#" }, new Vector2Int(0, -1), OrbKit.Opens(site, forge));
            boards.Lava(new[] { " ooo", " ooo", " ooo", " ooo" }, new Vector2Int(1, -1), new Vector2Int(4, 1), OrbKit.Opens(site, west));
            boards.Channel(new[] { -1, 2, 2, 0, 0, 2, 6, 1, 0, 3, 11, 1, 1, 3, 14, 1, 2, 3, 9, 1, 2, 2, 9, 0, 1, 2, 9, 1, 1, 1, 9, 0, 0, 1, 3, 1, 0, 0, 5, 0, 0, -1, 1, 0, 1, 4, 4, 0, 0, 4, 4, 0 }, new[] { new Vector2Int(0, -1), new Vector2Int(1, 4), new Vector2Int(0, 4) }, OrbKit.Opens(site, cape));
            ResultPlug plug = boards.Plug(Track, 10, 0, parts.Heart);
            boards.Rails(Track, cell => 0.07f, new[] { (0, 0, true), (3, 0, false), (1, 0, false) }, V(5.4f, -5f), rails => rails.Join(plug, 10, 0), cell => cell.x < 10);
            boards.Stones(new[] { ".....", " P.GG", "SSS .", ". .G." }, OrbKit.Opens(site, shore));

            parts.Seat = OrbKit.Seat(site, Seat, Vector2.zero);
            parts.Refuge = BuildKit.Child(site.Root, "Refuge", site.Plan.OnGround(Seat + V(3f, -1.8f)));
            parts.Treasure = RiverIsle.Dais(site, Treasure, Shade(Stone, 1.1f));
            parts.Launches.Add((OrbKit.Launch(site, LaunchAt, -128f, Stone), "Plain"));
            return parts;
        }
    }
}
