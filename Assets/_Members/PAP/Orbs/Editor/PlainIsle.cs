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
    public class PlainRecipe : IsleRecipe
    {
        public override string Name => "Plain";
        public override int Order => 1;
        public override Vector3 Place => Vector3.zero;
        public override Material Ground => BuildKit.Ground("Orb_Ground_Plain", Surface.Grass, Surface.Dirt);
        public override OrbTheme Orb => OrbTheme.Plain;
        public override Color Glass => Hex("DCEBF2");
        public override System.Func<Vector2, bool> Dry => PlainIsle.IsLakeBed;
        public override IslandPlan Plan() => PlainIsle.Plan();
        public override void Build(IslandSite site) => PlainIsle.Build(site);
        public override IsleParts Connect(IslandSite site) => PlainIsle.Connect(site);
    }

    /// <summary>
    /// 첫 섬. 정상 신전 앞의 샘에서 넘친 물이 바위턱을 타고 고원으로, 다시 호수로 모이고 남쪽 바다로 나간다.
    /// 서쪽이 둥글게 잘려 있고, 거기서 끊긴 선로가 호수 바닥을 지나 동쪽 문까지 이어져 있다.
    /// 평야 구슬로 서쪽 문을 열어 사막으로 던지고, 사막 구슬로 호수를 말려 동쪽을 뚫는다.
    /// </summary>
    public static class PlainIsle
    {
        public const float Ground = 2.4f, Terrace = 5.6f, Summit = 12f;
        private const float HoleRadius = 11.6f;
        // 정상 절벽 중턱에서 폭포를 한 번 받는 바위턱
        private const float Ledge = 8.8f;
        private const float LakeLevel = 1.95f;

        // 잘린 자리와 그 남쪽의 받침, 서쪽 곶의 던지는 곳과 받는 곳
        private static readonly Vector2 Hole = V(-36f, 2f), Seat = V(-32.6f, -15.2f), WestLaunch = V(-65.4f, 7.6f), WestNest = V(-60f, -2.2f), EastLaunch = V(74f, -27.4f);
        private static readonly Vector2 WestGate = V(-53.6f, 3f), LakeGate = V(-18f, 0f), EastGate = V(22f, -8f);
        // 0번 줄이 잘린 자리에서 동쪽으로 나와 호수 바닥을 건넌다. 앞의 네 줄은 섬에 남은 선로다
        private static readonly RailTrack Track = new RailTrack(V(-36f, 0f),
            6, 0, 13, 0, 13, 0, 13, -4, 13, -4, 31, -4,
            -1, 0, 6, 0, 0, 0, 0, 2, 0, 1, 0, -2, 0, -1, -4, -1, 2, 0, 2, 3, 2, 1, 2, -1);
        private static readonly Vector2 Lake = V(3f, -7f), Peak = V(8f, 37f), Fall = V(8f, 23.6f);
        private static readonly Vector2[] Outlet = { V(4f, -13f), V(7f, -20f), V(5f, -28f), V(8f, -36f), V(8f, -50f) };
        private static readonly Vector2[] Brook = { V(8f, 20.4f), V(8.6f, 17f), V(5f, 13f), V(4.4f, 11.8f) };
        private static readonly Vector2 BridgeWest = V(2.6f, -25.6f), BridgeEast = V(9.4f, -25.6f);
        private static readonly Vector2 FordWest = V(4.4f, 15.6f), FordEast = V(10.4f, 13.4f);
        private static readonly Color Stone = Structures.Stone;

        public static IslandPlan Plan()
        {
            var plan = new IslandPlan
            {
                Name = "Orb_Plain", Theme = "Island_Plains", Density = 2.6f, Seed = 8, BaseHeight = Ground, CoastNoise = 2.6f,
                Land = new[]
                {
                    // 남쪽은 두 곶 사이로 강어귀가 파이고, 동남쪽으로 등대 곶이 길게 뻗는다
                    new Vector3(-50f, -18f, 13f), new Vector3(-59f, -25f, 8f), new Vector3(-36f, -26f, 14f), new Vector3(-26f, -25f, 13f), new Vector3(-17f, -28f, 11f), new Vector3(3f, -21f, 11f), new Vector3(24f, -29f, 12f), new Vector3(42f, -24f, 15f), new Vector3(57f, -14f, 12f),
                    new Vector3(66f, -24f, 7.5f), new Vector3(75f, -29f, 6.4f), new Vector3(-64f, 9f, 7f), new Vector3(62f, 12f, 7f), new Vector3(8f, 47f, 11f),
                    new Vector3(-54f, 2f, 14f), new Vector3(-34f, -4f, 18f), new Vector3(-12f, -4f, 18f), new Vector3(10f, -4f, 18f), new Vector3(30f, -4f, 18f), new Vector3(50f, 2f, 16f),
                    new Vector3(-46f, 20f, 15f), new Vector3(-28f, 20f, 17f), new Vector3(-8f, 22f, 17f), new Vector3(12f, 24f, 18f), new Vector3(32f, 22f, 17f), new Vector3(50f, 18f, 13f),
                    new Vector3(-34f, 36f, 11f), new Vector3(-10f, 37f, 12f), new Vector3(10f, 40f, 13f), new Vector3(30f, 36f, 12f)
                },
                BeachIn = V(-27f, -34f), BeachOut = V(-26f, -51f), BeachHalfWidth = 8.6f, BeachFlare = 3.4f,
                Colors = new Palette
                {
                    SandDry = Hex("CDB78C"), SandWet = Hex("94795A"), Rock = Hex("55565C"), RockLight = Hex("8E8A82"),
                    GroundA = Hex("46602F"), GroundB = Hex("66793D"), GroundC = Hex("8B8F4C"), Mud = Hex("8F7650"), Path = Hex("9C8560"), GrassDark = Hex("3F5A2E"), GrassLight = Hex("98A456")
                }
            };

            // 북쪽 고원과 정상. 서쪽 끝은 낮은 선돌 언덕으로 내려간다
            plan.Box(V(12f, 27f), V(34f, 15.5f), Terrace);
            plan.Disc(V(-20f, 24f), 9f, Terrace);
            plan.Disc(V(42f, 18f), 8f, Terrace);
            plan.Disc(Peak, 11.5f, Summit);
            plan.Disc(V(-47f, 21f), 8.4f, 4.2f);
            plan.Disc(V(-49f, 23f), 4.8f, 6f);

            // 서쪽과 호수 사이의 능선. 남쪽 바다까지 이어져 돌아갈 길이 없고, 선로가 지나는 문으로만 나간다
            plan.Box(V(-18f, -25f), V(1.7f, 21.1f), 6.2f);
            plan.Box(V(-18f, 10f), V(1.7f, 6.1f), 6.2f);
            // 서쪽 곶을 농가와 잘린 자리에서 갈라놓는 능선. 북쪽은 고원 벼랑에 닿고 가운데에 문이 있다
            plan.Box(V(-61f, -9.4f), V(9f, 1.4f), 5.4f);
            plan.Box(V(-53.6f, -5.9f), V(1.5f, 4.9f), 5.4f);
            plan.Box(V(-53.6f, 12.4f), V(1.5f, 5.5f), 5.4f);
            // 호수와 동쪽 마을 사이
            plan.Box(V(22f, -29.3f), V(1.6f, 17.4f), 5.6f);
            plan.Box(V(22f, 3.2f), V(1.6f, 7.3f), 5.6f);
            plan.Box(V(45f, -24f), V(9f, 1.4f), 5.2f);

            // 호수, 폭포 밑 골짜기, 바다로 나가는 물길
            plan.Disc(Lake, 11f, 0.6f, 6f);
            plan.Cut(new[] { V(4f, 0f), V(4.1f, 8.4f) }, 2.8f, 0.7f, 1.6f);
            plan.Cut(Outlet, 2.1f, 0.6f, 1.4f);
            plan.Cut(Brook, 1.5f, Terrace - 0.9f, 1.1f);
            // 호수 가운데 섬
            plan.Disc(V(-1.4f, -1.8f), 2.1f, 2.7f, 1.4f);
            // 신전 앞의 샘, 절벽을 파고든 바위턱, 그 위에 고인 웅덩이
            plan.Disc(Fall + V(0f, 0.6f), 3.6f, Ledge, 1.1f);
            plan.Disc(Fall + V(0f, 0.8f), 2f, Ledge - 0.7f, 0.9f);
            plan.Cut(new[] { Fall, Fall + V(0.1f, -1.4f) }, 1.1f, Ledge - 0.6f, 0.8f);
            plan.Disc(Fall + V(0f, 8f), 1.9f, Summit - 0.8f, 0.8f);
            plan.Cut(new[] { Fall + V(0f, 8f), Fall + V(0f, 5.2f) }, 0.9f, Summit - 0.7f, 0.8f);
            foreach (Vector2[] line in new[] { Outlet, Brook, new[] { V(4f, 11f), V(4f, 0f) } }) plan.Waterways.Add((line, 2.6f));
            plan.Waterways.Add((new[] { Fall + V(0f, 8.6f), Fall + V(0.2f, -5f) }, 1.7f));

            plan.AddRamp(V(-31.4f, 17.6f), Ground, V(-25f, 21.6f), Terrace, 2.3f);
            plan.AddRamp(V(33f, 5.6f), Ground, V(33f, 13.6f), Terrace, 2.4f);
            plan.AddRamp(V(30f, 18.6f), Terrace, V(17f, 31.6f), Summit, 2.4f);
            plan.AddRamp(V(-40.4f, 14f), Ground, V(-44f, 17.6f), 4.2f, 1.8f);
            plan.AddRamp(V(-46.4f, 18.6f), 4.2f, V(-48.2f, 21.4f), 6f, 1.6f);
            plan.AddPassage(BridgeWest, BridgeEast, 1.1f);
            plan.AddPassage(FordWest, FordEast, 1.1f);

            // 물이 마르면 갈라진 진흙 바닥이 드러난다
            plan.Bed = p => IsLakeBed(p) ? 1f : 0f;
            plan.BedTop = 2.1f;
            plan.Hole = new Vector3(Hole.x, Hole.y, HoleRadius);
            plan.Flats.Add(new Vector3(Hole.x, Hole.y, HoleRadius + 4f));
            plan.Bare.Add(new Vector3(Hole.x, Hole.y, HoleRadius + 1.6f));
            foreach (Vector3 spot in new[] { new Vector3(Seat.x, Seat.y, 3f), new Vector3(WestLaunch.x, WestLaunch.y, 4.4f), new Vector3(WestNest.x, WestNest.y, 3f), new Vector3(EastLaunch.x, EastLaunch.y, 4f), new Vector3(WestGate.x, WestGate.y, 3.4f), new Vector3(LakeGate.x, LakeGate.y, 3.4f), new Vector3(EastGate.x, EastGate.y, 3.6f) }) plan.Flats.Add(spot);
            // 선로가 지나는 자리. 호수 바닥에서도 소품이 끼어들지 않는다
            foreach (Vector2Int cell in Track.Links.Keys.Where(cell => cell.x > 5))
            {
                Vector2 at = Track.At(cell.x, cell.y);
                plan.Flats.Add(new Vector3(at.x, at.y, 1.5f));
                plan.Bare.Add(new Vector3(at.x, at.y, 2f));
            }
            foreach (Vector2 end in new[] { BridgeWest + V(-1f, 0f), BridgeEast + V(1f, 0f), FordWest, FordEast }) plan.Flats.Add(new Vector3(end.x, end.y, 1.8f));
            plan.Flats.Add(new Vector3(Peak.x, Peak.y, 9f));

            plan.AddTrail(1f, V(-27f, -36f), V(-27f, -26f), V(-31f, -19f), V(-32f, -17.6f));
            plan.AddTrail(1f, V(-25f, -17f), V(-21.6f, -9f), V(-21.4f, -2.4f), V(-14f, -2.4f), V(-13.4f, -12f), V(-5f, -22f), V(1.6f, -25.6f));
            plan.AddTrail(1f, V(10.4f, -25.6f), V(15f, -20f), V(17f, -10.4f), V(22f, -9.4f), V(29f, -9f), V(36f, -8f));
            plan.AddTrail(0.8f, V(-31f, -19f), V(-42f, -18.6f), V(-47f, -14f), V(-50.4f, -7f), V(-50.4f, 0.6f), V(-53.6f, 3f), V(-58f, 3.6f), V(-63f, 6.4f));
            plan.AddTrail(0.8f, V(-38f, 14.4f), V(-34f, 15.6f), V(-32f, 17.4f));
            plan.AddTrail(0.8f, V(-24f, 22.4f), V(-14f, 21f), V(-5f, 17f), V(3.6f, 16f));
            plan.AddTrail(0.9f, V(11f, 13.2f), V(18.6f, 14.6f), V(28f, 16f), V(33f, 14.4f));
            plan.AddTrail(0.9f, V(33f, 5f), V(36f, -1f), V(37f, -7f));
            plan.AddTrail(0.8f, V(33f, 16f), V(38f, 18.6f), V(42f, 20f));
            plan.AddTrail(0.8f, V(50f, -6f), V(56f, -10f), V(54f, -18f), V(44f, -30f), V(30f, -29f));
            plan.AddTrail(0.8f, V(55.4f, -14f), V(65f, -23f), V(73f, -27.6f));
            plan.Finish();
            return plan;
        }

        public static void Build(IslandSite site)
        {
            BuildWater(site);
            Bridge(site, BridgeWest, BridgeEast, 0f);
            Bridge(site, FordWest, FordEast, 0.35f);
            BuildTemple(site);
            BuildMills(site);
            BuildSouth(site);
            BuildWest(site);
            BuildEast(site);
            BuildSea(site);
        }

        /// <summary>퍼즐과 장치. 땅을 온전하게 되돌린 설계도에서 부른다.</summary>
        public static IsleParts Connect(IslandSite site)
        {
            var parts = new IsleParts { Nest = OrbKit.Nest(site, WestNest, "TallGrass", Stone) };
            OrbGate west = OrbKit.Gate(site, WestGate, 90f, 4.6f, Stone), lake = OrbKit.Gate(site, LakeGate, 90f, 5f, Stone), east = OrbKit.Gate(site, EastGate, 90f, 5f, Stone);
            // 고원으로 오르는 계단과 지름길의 문. 얼음 구슬을 얻은 뒤에 열린다
            OrbKit.Gate(site, V(33f, 13f), 0f, 4.6f, Stone, 3.4f);
            OrbKit.Gate(site, V(-25.6f, 21.2f), 58f, 4.4f, Stone, 3.4f);

            // 섬에 남은 선로와 문
            float Lift(Vector2Int cell) => OrbWorlds.IsInside(site.Plan, Track, cell) ? 0.07f : site.Plan.Height(Track.At(cell.x, cell.y)) - Ground;
            GatePlug Plug(string name, int i, int j, OrbGate gate, Cutscene scene)
            {
                Vector2 at = Track.At(i, j);
                var plug = BuildKit.Child(site.Root, name, site.Plan.OnGround(at)).gameObject.AddComponent<GatePlug>();
                BuildKit.SetFields(plug, ("gate", gate), ("scene", scene));
                return plug;
            }

            GatePlug lakePlug = Plug("LakePlug", 9, 0, lake, null), eastPlug = Plug("EastPlug", 29, -4, east, site.Scene(site.Root, new Vector3(EastGate.x - 2f, Ground, EastGate.y), 34f, 50f));

            parts.Worlds[(int)OrbTheme.Plain] = OrbWorlds.Plain(site, new[] { "S.  .", "... .", "....P", ".  .G" }, V(8f, -4.4f), 9, west, site.Scene(site.Root, new Vector3(WestGate.x, Ground, WestGate.y), 32f, 50f));
            parts.Worlds[(int)OrbTheme.Desert] = OrbWorlds.Desert(site, Track, Lift, new[] { (-1, -1, true), (0, -1, false) }, V(5.4f, -6.6f), 5, rails =>
            {
                rails.Join(lakePlug, 9, 0);
                rails.Join(eastPlug, 29, -4);
                rails.LayTrack(site.Root, cell => !OrbWorlds.IsInside(site.Plan, Track, cell)).name = "OldRails";
            });
            parts.Seat = OrbKit.Seat(site, Seat, Hole);
            parts.Refuge = BuildKit.Child(site.Root, "Refuge", site.Plan.OnGround(Seat + V(2.6f, -1.6f)));

            LaunchSpot toDesert = OrbKit.Launch(site, WestLaunch, -92f, Stone);
            parts.Launches.Add((toDesert, "Desert"));
            parts.Launches.Add((OrbKit.Launch(site, EastLaunch, 74f, Stone), "River"));
            parts.Effects.Add(Drain(site));
            parts.Effects.Add(Bloom(site));
            return parts;
        }

        /// <summary>물이 마르면 내려갈 수 있는 호수 바닥</summary>
        public static bool IsLakeBed(Vector2 p) => Vector2.Distance(p, Lake) < 15f || (Mathf.Abs(p.x - 4f) < 4.4f && p.y > -6f && p.y < 9f);

        private static IslandEffect Drain(IslandSite site)
        {
            Transform Part(string name) => site.Root.Find(name);
            var lake = new GameObject("LakeEffect");
            lake.transform.SetParent(site.Root, false);
            var effect = lake.AddComponent<LakeEffect>();
            BuildKit.SetArray(effect, "pools", new Object[] { Part("Lake"), Part("Outlet") });
            BuildKit.SetArray(effect, "falls", new List<Object> { Part("UpperFall").gameObject, Part("Spring").gameObject, Part("LowerFall").gameObject }.Concat(site.Root.GetComponentsInChildren<ParticleSystem>().Where(p => p.name == "Spray" && p.transform.parent == site.Root).Select(p => (Object)p.gameObject)).ToList());
            BuildKit.SetFields(effect, ("scene", site.Scene(site.Root, new Vector3(Lake.x, 1f, Lake.y + 1f), 48f, 52f)));

            // 물이 빠지면 드러나는 것들. 물속에서도 어렴풋이 비친다
            Put(site, "SunkenBoat", 10.4f, -2.4f, 128f, new Vector3(1.5f, 0.8f, 3.4f), m => Landmarks.RowBoat(m, Shade(Structures.Wood, 0.7f)), -0.12f);
            GameObject ribs = site.Place("LakeRibs", 3.2f, -13.2f, 24f, m => Landmarks.GiantRibs(m, Hex("B9B49E"), 4), -0.2f);
            ribs.transform.localScale = Vector3.one * 0.72f;
            for (int i = 0; i < 3; i++) site.Place("SunkenPillar", -3.6f + i * 3.1f, -11.4f - i % 2, 40f * i, m => Structures.FallenPillar(m, Hex("8C8C80"), 30 + i), -0.16f).transform.localScale = Vector3.one * 0.6f;
            return effect;
        }

        // 평야 구슬을 꽂은 동안 받침 둘레와 능선에 피어나는 꽃과 풀
        private static IslandEffect Bloom(IslandSite site)
        {
            Transform holder = BuildKit.Child(site.Root, "Bloom", Vector3.zero);
            var pieces = new List<Object>();
            string[] kinds = { "Flower_White", "TallGrass", "Flower_Violet", "Fern" };
            for (int i = 0; i < 150 && pieces.Count < 80; i++)
            {
                float angle = i * 2.399f, reach = 15.4f + i % 17 * 0.62f;
                Vector2 at = Hole + V(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                if (site.Plan.Inland(at) < 1.6f || site.Plan.IsBlocked(at, 0.7f) || site.Plan.TrailDistance(at) < 0.5f || Vector2.Distance(at, Seat) < 2.6f || site.Plan.InRamp(at) || Track.Links.Keys.Any(cell => Vector2.Distance(at, Track.At(cell.x, cell.y)) < 1.7f)) continue;
                pieces.Add(Grow(site, holder, kinds[i % 4], at, 0.9f + i % 5 * 0.12f, i * 53f).transform);
            }

            var effect = holder.gameObject.AddComponent<GrowthEffect>();
            BuildKit.SetArray(effect, "pieces", pieces);
            return effect;
        }

        // 섬 둘레의 바위기둥, 바위 아치, 곶 끝의 등대
        private static void BuildSea(IslandSite site)
        {
            (float X, float Z, float Radius, float Height)[] stacks =
            {
                (-73f, -14f, 3.4f, 6.5f), (-78f, -7f, 2f, 3.8f), (-68f, 26f, 3f, 5.4f), (-52f, 42f, 3.8f, 8f), (-46f, 48f, 2.2f, 4.6f), (30f, 54f, 3.6f, 7.4f), (52f, 40f, 4f, 9f), (59f, 35f, 2.2f, 5f),
                (76f, 4f, 2.8f, 5.6f), (13f, -45f, 2f, 2.8f), (-4f, -44f, 1.7f, 2.2f), (84f, -21f, 2.2f, 3.6f), (-46f, -45f, 2.4f, 3.4f)
            };
            for (int i = 0; i < stacks.Length; i++) SeaRocks.Stack(site.Root, site.MeshName("SeaStack"), V(stacks[i].X, stacks[i].Z), stacks[i].Radius, stacks[i].Height, site.Plan.Colors, i + 3);
            SeaRocks.Arch(site.Root, site.MeshName("SeaArch"), V(38f, -49f), -12f, 5.4f, 7f, site.Plan.Colors);
            SeaRocks.Arch(site.Root, site.MeshName("SeaArch"), V(-76f, 12f), 64f, 4.2f, 5.6f, site.Plan.Colors);
            Put(site, "Lighthouse", 68.6f, -20.4f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 9f, Hex("C9C2B2"), 31), 0f, 1.15f);
        }

        // ---------------------------------------------------------------- 도우미

        internal static GameObject Put(IslandSite site, string name, float x, float z, float yaw, Vector3 size, Action<LowPolyMesh> build, float lift = 0f, float scale = 1f)
        {
            GameObject thing = site.Place(name, x, z, yaw, build, lift);
            thing.transform.localScale = Vector3.one * scale;
            site.Block(thing, Vector3.up * (size.y * 0.5f), size);
            // 상자 넓이는 모델을 키운 만큼 다시 잰다
            Obstacle spot = site.Plan.Obstacles.Last();
            spot.Half *= scale;
            return thing;
        }

        internal static GameObject Grow(IslandSite site, Transform holder, string prop, Vector2 at, float scale, float yaw, float lift = -0.05f)
        {
            GameObject plant = BuildKit.Spawn(OrbKit.Prop(prop), holder);
            plant.transform.localPosition = site.Plan.OnGround(at, lift);
            plant.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            plant.transform.localScale = Vector3.one * scale;
            return plant;
        }

        private static void House(IslandSite site, float x, float z, float yaw, int seed)
        {
            GameObject house = site.Place("RuinedHouse", x, z, yaw, m => Structures.RuinedHouse(m, seed));
            site.Block(house, new Vector3(0f, 1.4f, 2f), new Vector3(5.4f, 3.2f, 0.7f));
            site.Block(house, new Vector3(-2.4f, 1.2f, 0f), new Vector3(0.7f, 2.8f, 4f));
            site.Block(house, new Vector3(2.4f, 0.8f, 0.4f), new Vector3(0.7f, 1.9f, 3.2f));
            site.Block(house, new Vector3(-1.6f, 0.6f, -2f), new Vector3(1.9f, 1.6f, 0.7f));
        }

        private static void Bridge(IslandSite site, Vector2 a, Vector2 b, float lift)
        {
            Vector2 middle = (a + b) * 0.5f, way = b - a;
            float half = way.magnitude * 0.5f;
            GameObject bridge = BuildKit.Model(site.Root, "StoneBridge", site.MeshName("StoneBridge"), new Vector3(middle.x, site.BridgeBase(a, b) - 0.02f, middle.y), -Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg, m => Structures.ArchBridge(m, half, 2.2f, Stone));
            site.Deck(bridge, half, 2.2f, x => Structures.BridgeY(x, half));
        }

        // ---------------------------------------------------------------- 물

        private static void BuildWater(IslandSite site)
        {
            // 신전 앞의 샘이 넘쳐 절벽을 타고 바위턱에 고였다가, 한 번 더 고원으로 떨어진다. 떨어질수록 물줄기가 퍼진다
            Vector3 lip = new Vector3(Fall.x, 0f, Fall.y);
            Vector3 At(float x, float y, float z) => lip + new Vector3(x, y, z);
            var falls = new List<Vector3>
            {
                At(0f, Summit - 0.35f, 7.6f), At(0f, Summit - 0.37f, 6f), At(0f, Summit - 0.42f, 4.6f), At(0f, Summit - 0.75f, 4f), At(0f, Summit - 1.5f, 3.6f), At(0f, Ledge + 0.7f, 3.2f), At(0f, Ledge - 0.18f, 2.9f),
                At(0f, Ledge - 0.24f, 2f), At(0.1f, Ledge - 0.26f, -1.4f), At(0.15f, Ledge - 0.32f, -2.7f), At(0.15f, Ledge - 0.7f, -3.3f), At(0.2f, Ledge - 1.6f, -3.75f), At(0.2f, Terrace + 0.3f, -4.2f), At(0.2f, Terrace - 0.5f, -4.5f)
            };
            site.Stream(site.Root, "UpperFall", falls, p => p.y > Summit - 0.36f ? 1.35f : p.y > Ledge ? 1.15f : p.y > Ledge - 0.27f ? 1.75f : 1.4f, BuildKit.Spill);
            site.Pool(site.Root, "Spring", new Rect(Fall.x - 3f, Fall.y + 5f, 6f, 6f), Summit - 0.36f, BuildKit.Lake, p => Vector2.Distance(p, Fall + V(0f, 8f)) < 2.6f);
            // 물이 넘어가는 자리마다 물살에 닳은 바위가 양옆을 받친다
            Transform rocks = BuildKit.Child(site.Root, "FallRocks", Vector3.zero);
            (float X, float Y, float Z, float Scale)[] stones =
            {
                (-1.9f, Summit - 0.5f, 4.6f, 0.9f), (1.9f, Summit - 0.5f, 4.4f, 1.05f), (-2.5f, Ledge - 0.3f, 2.4f, 1f), (2.6f, Ledge - 0.3f, 1.8f, 0.8f), (-2f, Ledge - 0.5f, -2.5f, 1.1f), (2.2f, Ledge - 0.5f, -2.4f, 0.95f),
                (-2.3f, Terrace - 0.3f, -4.8f, 1f), (2.5f, Terrace - 0.3f, -5f, 0.85f), (0.5f, Ledge - 0.6f, 0.4f, 0.5f)
            };
            for (int i = 0; i < stones.Length; i++)
            {
                GameObject rock = BuildKit.Spawn(OrbKit.Prop("Boulder_Slate"), rocks);
                rock.transform.localPosition = At(stones[i].X, stones[i].Y, stones[i].Z);
                rock.transform.localRotation = Quaternion.Euler(0f, i * 67f, 0f);
                rock.transform.localScale = Vector3.one * stones[i].Scale;
            }

            var brook = IslandSite.Smoothed(new[] { V(8f, 20.6f), V(8.6f, 17f), V(5f, 13f), V(4.4f, 11.6f) }).Select(p => new Vector3(p.x, Terrace - 0.4f, p.y)).ToList();
            brook.AddRange(new[] { new Vector3(4.3f, Terrace - 0.5f, 10.9f), new Vector3(4.2f, Terrace - 1.1f, 10.2f), new Vector3(4.1f, 3.4f, 9.7f), new Vector3(4.1f, LakeLevel + 0.1f, 9.3f), new Vector3(4.1f, LakeLevel - 0.3f, 9f) });
            site.Stream(site.Root, "LowerFall", brook, 1.55f, BuildKit.Spill);
            GameObject lake = site.Pool(site.Root, "Lake", new Rect(-11f, -20f, 28f, 31f), LakeLevel, BuildKit.Lake, p => p.y < 10f && Vector2.Distance(p, Lake) < (p.y > 0f ? 18f : 12.6f));
            site.Stream(site.Root, "Outlet", site.AtLevel(IslandSite.Smoothed(Outlet), LakeLevel + 0.01f), 2.05f, BuildKit.Water);
            foreach (Vector3 foot in new[] { At(0f, Ledge - 0.1f, 2.8f), At(0.2f, Terrace - 0.3f, -4.5f), new Vector3(4.1f, LakeLevel + 0.1f, 8.9f) })
            {
                ParticleSystem spray = BuildKit.CreateSpray(site.Root, 1.3f);
                spray.transform.localPosition = foot;
                ParticleSystem.MainModule main = spray.main;
                main.playOnAwake = true;
            }

            var pads = new[] { V(-5.6f, -4f), V(-6.6f, -9f), V(7f, -12.4f), V(9f, -4.6f), V(1.6f, -13.6f), V(10f, -8.4f) };
            for (int i = 0; i < pads.Length; i++)
            {
                GameObject pad = BuildKit.Spawn(OrbKit.Prop("LilyPad"), lake.transform);
                pad.transform.localPosition = new Vector3(pads[i].x, LakeLevel + 0.02f, pads[i].y);
                pad.transform.localScale = Vector3.one * (1.2f + i % 3 * 0.35f);
            }

            Transform reeds = BuildKit.Child(site.Root, "Reeds", Vector3.zero);
            for (int i = 0; i < 46; i++)
            {
                float angle = i * 2.399f, reach = 10.2f + i * 7 % 5 * 0.35f;
                Vector2 at = Lake + V(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                float height = site.Plan.Height(at);
                if (height < 1.5f || height > 2.5f || i % 5 == 0) continue;
                Grow(site, reeds, i % 3 == 0 ? "TallGrass" : "Reed", at, 0.9f + i % 4 * 0.12f, i * 47f);
            }

            Grow(site, reeds, "Tree_Autumn", V(-1.6f, -1.6f), 1.35f, 40f);
            Grow(site, reeds, "Bush", V(-0.4f, -2.8f), 0.7f, 10f);
        }

        // ---------------------------------------------------------------- 정상과 고원

        private static void BuildTemple(IslandSite site)
        {
            Vector2 center = Peak;
            site.Plan.Paved.Add(new Vector3(center.x, center.y, 7.4f));
            site.Place("TempleFloor", center.x, center.y, 0f, m =>
            {
                for (int ring = 0; ring < 6; ring++)
                {
                    int count = 6 + ring * 7;
                    for (int i = 0; i < count; i++)
                    {
                        float angle = (i + ring % 2 * 0.5f) * 360f / count;
                        // 샘과 물길이 지나는 남쪽은 비워 둔다
                        Vector3 tile = Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0f, 0.6f + ring * 1.2f);
                        if (tile.z < -2.6f && Mathf.Abs(tile.x) < 2.1f) continue;
                        m.Slab(Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0.02f, 0.6f + ring * 1.2f), new Vector3(Mathf.PI * 2f * (0.6f + ring * 1.2f) / count * 0.95f, 0.26f, 1.14f), angle, Shade(Hex("A29A8C"), 0.82f + (i * 5 + ring * 3) % 6 * 0.05f), i + ring * 40, 0.05f, 0.03f);
                    }
                }
            });
            // 하늘로 선 큰 기둥들. 몇은 부러졌고, 북쪽은 들보가 남아 있다
            for (int i = 0; i < 12; i++)
            {
                float angle = i * 30f + 15f;
                if (Mathf.Abs(Mathf.DeltaAngle(angle, 180f)) < 20f) continue;
                Vector2 at = center + V(Mathf.Sin(angle * Mathf.Deg2Rad), Mathf.Cos(angle * Mathf.Deg2Rad)) * 7f;
                bool isBroken = i is 3 or 4 or 8;
                float tall = isBroken ? 2.4f + i % 3 * 0.8f : 6.6f;
                Put(site, "TemplePillar", at.x, at.y, angle, new Vector3(1.5f, 4f, 1.5f), m => Structures.Pillar(m, tall, 0.62f, Hex("BDB5A6"), isBroken, i + 3));
            }

            site.Place("TempleCrown", center.x, center.y, 0f, m =>
            {
                for (int i = -2; i < 2; i++)
                {
                    float angle = i * 30f + 30f;
                    m.Slab(Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 7f, 6.8f), new Vector3(3.9f, 0.7f, 1.3f), angle, Shade(Hex("BDB5A6"), 0.9f + (i + 4) % 3 * 0.06f), i + 9, 0.08f, 0.04f);
                }
            });
            // 다섯 구슬의 큰 제단
            Put(site, "GreatAltar", center.x, center.y + 1.6f, 0f, new Vector3(4.6f, 1.6f, 4.6f), OrbKit.GreatAltar);
            Put(site, "FallenPillar", 25.4f, 17.4f, 34f, new Vector3(1f, 1f, 4.6f), m => Structures.FallenPillar(m, Hex("BDB5A6"), 18));
        }

        private static void BuildMills(IslandSite site)
        {
            (float X, float Z, float Yaw, float Scale)[] mills = { (42f, 25f, -14f, 1.35f), (31.4f, 32.4f, 8f, 1.6f), (47f, 16f, -22f, 1.1f) };
            foreach ((float x, float z, float yaw, float scale) in mills)
            {
                GameObject tower = Put(site, "Windmill", x, z, yaw, new Vector3(4.2f, 6f, 4.2f), Structures.WindmillTower, 0f, scale);
                GameObject blades = BuildKit.Model(tower.transform, "Blades", "Orb_WindmillBlades", new Vector3(0f, 6f, -2.6f), 0f, Structures.WindmillBlades);
                blades.AddComponent<Spinner>();
            }

            Crops(site, V(36f, 27f), 9, 8, 24f);
            House(site, -12.4f, 27.4f, 16f, 21);
            Put(site, "Crates", 36.6f, 27f, 14f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            Put(site, "Cart", 38f, 15.4f, 60f, new Vector3(2.8f, 1.5f, 1.7f), Structures.Cart);
            Put(site, "Watchtower", -18f, 29.4f, 0f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 6.4f, Stone, 12));
        }

        private static void Crops(IslandSite site, Vector2 corner, int columns, int rows, float yaw)
        {
            Transform holder = BuildKit.Child(site.Root, "WheatField", Vector3.zero);
            for (int x = 0; x < columns; x++)
                for (int z = 0; z < rows; z++)
                {
                    Vector3 offset = Quaternion.Euler(0f, yaw, 0f) * new Vector3(x * 0.72f + z % 2 * 0.2f, 0f, z * 0.66f);
                    Vector2 at = corner + V(offset.x, offset.z);
                    if (site.Plan.Inland(at) < 1.4f || site.Plan.IsBlocked(at, 0.35f) || site.Plan.TrailDistance(at) < 0.9f) continue;
                    Grow(site, holder, "Wheat", at, 0.95f + (x * 5 + z * 3) % 7 * 0.05f, (x * 7 + z * 11) % 5 * 8f - 16f);
                }
        }

        // ---------------------------------------------------------------- 남쪽 해변과 농가

        private static void BuildSouth(IslandSite site)
        {
            Put(site, "RowBoat", -34.6f, -33.4f, 58f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Structures.WoodLight), 0.05f);
            Put(site, "Signpost", -24.8f, -27.4f, 8f, new Vector3(0.4f, 1.6f, 0.4f), m => Landmarks.Signpost(m, 3));
            House(site, -44.6f, -24.6f, 10f, 5);
            House(site, -51f, -14.6f, -16f, 9);
            Put(site, "Well", -46f, -17f, 0f, new Vector3(2f, 1.6f, 2f), Structures.Well);
            Put(site, "Cart", -39f, -21.6f, 24f, new Vector3(2.8f, 1.5f, 1.7f), Structures.Cart);
            Put(site, "Scarecrow", -55f, -22f, 8f, new Vector3(0.5f, 1.8f, 0.5f), Landmarks.Scarecrow);
            Put(site, "Beehives", -23.4f, -22f, -14f, new Vector3(2.8f, 1.2f, 0.9f), Landmarks.Beehives);
            Crops(site, V(-60f, -25f), 10, 8, 6f);
            for (int i = 0; i < 4; i++) Put(site, "Fence", -53f + i * 4.8f, -19.8f - i % 2 * 0.2f, i * 5f - 6f, new Vector3(4.6f, 1f, 0.3f), m => Structures.Fence(m, 4.6f, 3 + i));

            // 호수 남쪽의 옛 다리 터와 야영지
            Put(site, "Trilithon", -7.6f, -22f, 38f, new Vector3(4.4f, 3f, 1f), m => Structures.Trilithon(m, 3.4f, 3.4f, Structures.StoneDark, 21));
            Put(site, "Tent", 15.6f, -28.6f, -30f, new Vector3(2.6f, 2f, 2.8f), m => Landmarks.Tent(m, 2.6f, 2.8f, true));
            Put(site, "Campfire", 18.4f, -25f, 0f, new Vector3(1.2f, 0.5f, 1.2f), Landmarks.Campfire);
        }

        // ---------------------------------------------------------------- 서쪽 선돌 언덕, 동쪽 과수원

        private static void BuildWest(IslandSite site)
        {
            for (int i = 0; i < 8; i++)
            {
                float angle = (i * 45f + 20f) * Mathf.Deg2Rad;
                Put(site, "Menhir", -49f + Mathf.Cos(angle) * 3.7f, 23f + Mathf.Sin(angle) * 3.5f, -angle * Mathf.Rad2Deg + 90f, new Vector3(1f, 2.4f, 0.8f), m => Structures.Menhir(m, 2.6f + i % 3 * 0.6f, 20 + i), 0f, 1.15f);
            }

            Put(site, "Totem", -28f, 12.4f, 14f, new Vector3(1.2f, 3.6f, 1.2f), m => Landmarks.Totem(m, 3.6f, 2));
            Put(site, "Totem", -30.8f, 27f, -10f, new Vector3(1.2f, 3f, 1.2f), m => Landmarks.Totem(m, 2.8f, 4));
            Put(site, "RowBoat", -62f, 12.4f, 30f, new Vector3(1.5f, 0.8f, 3.6f), m => Landmarks.RowBoat(m, Structures.WoodLight), 0.05f);
        }

        private static void BuildEast(IslandSite site)
        {
            // 우물 하나를 둘러싼 버려진 마을과 큰 나무
            Vector2 square = V(41f, -10f);
            site.Plan.Paved.Add(new Vector3(square.x, square.y, 5.2f));
            site.Place("VillageSquare", square.x, square.y, 0f, m =>
            {
                for (int ring = 0; ring < 5; ring++)
                {
                    int count = 4 + ring * 7;
                    for (int i = 0; i < count; i++)
                    {
                        if ((i * 5 + ring * 3) % 13 == 0) continue;
                        float angle = (i + ring % 2 * 0.5f) * 360f / count, reach = 0.6f + ring;
                        m.Slab(Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0.01f, reach), new Vector3(Mathf.PI * 2f * reach / count * 0.94f, 0.2f, 0.94f), angle, Shade(Stone, 0.8f + (i * 5 + ring * 3) % 6 * 0.05f), i + ring * 40, 0.05f, 0.03f);
                    }
                }
            });
            Put(site, "Well", square.x, square.y, 20f, new Vector3(2f, 1.6f, 2f), Structures.Well);
            House(site, 33.6f, -2.4f, 24f, 31);
            House(site, 45.4f, -1.6f, -20f, 33);
            House(site, 34f, -17.6f, 160f, 35);
            House(site, 48.6f, -15f, 105f, 37);
            Put(site, "Scarecrow", 29f, -4f, 20f, new Vector3(0.5f, 1.8f, 0.5f), Landmarks.Scarecrow);
            for (int i = 0; i < 3; i++) Put(site, "Fence", 26.6f + i * 4.7f, 1f - i % 2 * 0.2f, i * 5f - 4f, new Vector3(4.6f, 1f, 0.3f), m => Structures.Fence(m, 4.6f, 23 + i));
            Crops(site, V(26.6f, 2.4f), 8, 4, 0f);
            Transform orchard = BuildKit.Child(site.Root, "Orchard", Vector3.zero);
            for (int x = 0; x < 5; x++)
                for (int z = 0; z < 2; z++)
                {
                    Vector2 at = V(30f + x * 4.6f + z * 1.8f, -31.6f - z * 4f + x % 2 * 0.8f);
                    if (site.Plan.Inland(at) < 1.6f || site.Plan.TrailDistance(at) < 1.4f || site.Plan.Height(at) > 3f) continue;
                    Grow(site, orchard, "Tree_Autumn", at, 0.95f + (x + z) % 3 * 0.1f, x * 50f + z * 31f);
                    site.Plan.Obstacles.Add(new Obstacle { Center = at, Half = Vector2.one * 0.45f });
                }

            Put(site, "Crates", 49.6f, -20.4f, -12f, new Vector3(2.4f, 1.5f, 1.2f), Structures.Crates);
            House(site, 58f, -3f, -24f, 17);
            Put(site, "Watchtower", 55f, 5.6f, 20f, new Vector3(3.7f, 4f, 3.7f), m => Landmarks.Watchtower(m, 5.6f, Stone, 14));
            Put(site, "BrokenWall", 26f, -19f, 74f, new Vector3(4.4f, 1.8f, 0.7f), m => Structures.Masonry(m, Vector3.zero, 4.4f, 2.4f, 0.6f, Stone, 44, 0.4f));
        }
    }
}
