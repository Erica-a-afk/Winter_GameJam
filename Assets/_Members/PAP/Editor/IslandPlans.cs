using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>
    /// 다섯 섬의 배치도. 평지가 맨 위, 그 아래 왼쪽에 강과 오른쪽에 사막, 맨 아래 왼쪽에 화산과 오른쪽에 얼음이 놓인다.
    /// 강-평지, 강-사막, 평지-사막, 사막-얼음은 서로 던져 넘기고, 얼음→화산과 화산→강은 높은 절벽에서 아래로만 던진다.
    /// 무언가 든 항아리는 약 5m 날아가고 거북이는 물가 1.4m 안쪽까지만 가므로 해협 폭은 2.2m로 고정한다.
    /// </summary>
    public static class IslandPlans
    {
        public const float Ground = 2.4f;
        private const float Strait = 2.2f;

        // 해협을 마주 보는 바닷가 (각 섬 기준)
        private static readonly Vector2 RiverNorth = V(20f, 30f), RiverEast = V(50.4f, 5.6f), RiverSouth = V(-37.8f, -27.3f);
        private static readonly Vector2 PlainsRiver = V(-34f, -29.2f), PlainsDesert = V(24f, -26.6f);
        private static readonly Vector2 DesertRiver = V(-49f, 14f), DesertPlains = V(-23.6f, 41f), DesertIce = V(-38f, -26.9f);
        // 평지와 사막이 마주 보는 물가는 서쪽으로 이만큼 더 이어진다
        private static readonly Vector2 WideShore = V(-6f, 0f);
        private static readonly Vector2 IceDesert = V(20f, 35f), IceVolcano = V(-40.6f, 0f);
        private static readonly Vector2 VolcanoIce = V(40.6f, -10f), VolcanoRiver = V(2f, 33f);

        public static List<IslandPlan> All()
        {
            IslandPlan plains = Plains(), desert = Desert(), river = River(), ice = Ice(), volcano = Volcano();
            river.Center = V(-34f, 12f);
            plains.Center = river.Center + RiverNorth + V(0f, Strait) - PlainsRiver;
            desert.Center = river.Center + RiverEast + V(Strait, 0f) - DesertRiver;
            volcano.Center = river.Center + RiverSouth - V(0f, Strait) - VolcanoRiver;
            ice.Center = volcano.Center + VolcanoIce + V(Strait, 0f) - IceVolcano;
            CheckStrait("평지와 사막", plains.Center + PlainsDesert, desert.Center + DesertPlains);
            CheckStrait("사막과 얼음", desert.Center + DesertIce, ice.Center + IceDesert);

            var plans = new List<IslandPlan> { plains, desert, river, ice, volcano };
            foreach (IslandPlan plan in plans) plan.Finish();
            return plans;
        }

        private static void CheckStrait(string name, Vector2 upper, Vector2 lower)
        {
            Vector2 slip = upper - lower - V(0f, Strait);
            if (slip.magnitude > 0.05f) Debug.LogError($"{name} 사이 해협이 {slip}만큼 어긋났습니다.");
        }

        // 거북이 한 마리가 던질 자리. 평평하게 비우고 해안선을 고정한다
        private static void ThrowSpot(IslandPlan plan, Vector2 coast, Vector2 inward)
        {
            plan.Calm.Add(coast);
            Vector2 spot = coast + inward * 3f;
            plan.Flats.Add(new Vector3(spot.x, spot.y, 3.4f));
        }

        // 바람을 타고 오르내리는 자리. 벼랑을 따라 세운 투명 벽을 여기만 비워서 뛰어내릴 수도 있다
        private static void WindWay(IslandPlan plan, Vector2 low, Vector2 high)
        {
            plan.AddPassage(low, high, 1.3f);
            plan.Flats.Add(new Vector3(low.x, low.y, 2.6f));
            plan.Flats.Add(new Vector3(high.x, high.y, 1.8f));
        }

        // ---------------------------------------------------------------- 평지

        /// <summary>벼랑 단의 높이. 평지의 언덕과 낭떠러지 건너편이 같은 높이다</summary>
        public const float Ledge = 4.4f;
        /// <summary>구멍 난 물통이 매달린 문이 막고 있는 길목. 사막 물가 바로 맞은편이다</summary>
        public static readonly Vector2 CoveGate = V(24f, -22.9f);
        private const float RidgeLine = -9.2f;
        public static readonly Vector2 PlainsBeacon = V(27.6f, 10f);
        /// <summary>골짜기에 걸리는 도개교의 양 끝, 그 다리를 내리는 건너편 바람개비, 다리를 고정하는 걸쇠 발판</summary>
        public static readonly Vector2 DrawbridgeWest = V(-3.4f, 6.6f), DrawbridgeEast = V(3.4f, 6.6f), BridgeWheel = V(4f, 10.2f), BridgeLatch = V(6.8f, 7.8f);

        // 왼쪽 아래 초원에서 시작해 금 간 벽, 낮은 언덕, 골짜기의 도개교를 지나 벼랑 끝에서 남쪽 물가로 내려온다.
        // 물가는 돌기둥을 넘어뜨리면 시작 초원과도 이어지고, 물통 문 너머에 봉화가 있다
        private static IslandPlan Plains()
        {
            var plan = new IslandPlan
            {
                Name = "Island_Plains", Seed = 3, BaseHeight = Ground,
                Land = new[]
                {
                    new Vector3(-34f, -17.2f, 12f), new Vector3(-46f, -12f, 11f), new Vector3(-22f, -13f, 11f),
                    new Vector3(-46f, 6f, 13f), new Vector3(-30f, 10f, 15f), new Vector3(-16f, 8f, 13f), new Vector3(-36f, 16f, 11f), new Vector3(0f, 10f, 13f),
                    new Vector3(14f, 8f, 14f), new Vector3(26f, 10f, 14f), new Vector3(14f, 16f, 11f), new Vector3(40f, 2f, 14f), new Vector3(36f, 14f, 11f), new Vector3(50f, -2f, 13f),
                    new Vector3(-10f, -19.5f, 8f), new Vector3(2f, -20f, 7.5f), new Vector3(12f, -18.5f, 8f), new Vector3(18f, -17.6f, 9f), new Vector3(24f, -17.6f, 9f), new Vector3(8f, -9f, 7.5f), new Vector3(30f, -9f, 7f)
                },
                BeachIn = V(-49f, -16.4f), BeachOut = V(-64f, -17f), BeachHalfWidth = 4.6f,
                Colors = new Palette
                {
                    SandDry = Hex("CDB78C"), SandWet = Hex("94795A"), Rock = Hex("55565C"), RockLight = Hex("8E8A82"),
                    GroundA = Hex("4C6434"), GroundB = Hex("66793D"), GroundC = Hex("8B8F4C"), Mud = Hex("8F7650"), Path = Hex("9C8560"), GrassDark = Hex("3F5A2E"), GrassLight = Hex("98A456")
                }
            };
            ThrowSpot(plan, PlainsRiver, Vector2.up);
            ThrowSpot(plan, PlainsDesert, Vector2.up);
            ThrowSpot(plan, PlainsDesert + WideShore, Vector2.up);

            // 시작 초원을 가두는 바위 능선과, 한가운데 금 간 벽 자리
            plan.Box(V(-35f, -7.4f), V(27f, 1.4f), 6f);
            plan.Box(V(-12.4f, -11f), V(1.5f, 6f), 6f);
            plan.Box(V(-30f, -7.4f), V(2.1f, 3f), Ground, 0.7f);
            plan.Flats.Add(new Vector3(-30f, -7.4f, 3.4f));

            // 거석 언덕과 밀밭
            plan.Disc(V(-38f, 18f), 7.4f, 4.1f);
            plan.Disc(V(-39.5f, 20f), 4.2f, 5.3f);
            plan.AddRamp(V(-32.4f, 7.4f), Ground, V(-34.6f, 12.4f), 4.1f, 1.7f);
            plan.AddRamp(V(-34.4f, 17f), 4.1f, V(-37f, 19f), 5.3f, 1.5f);
            plan.Flats.Add(new Vector3(-51f, 8f, 5f));

            // 낮은 바람개비로 오르는 언덕, 골짜기, 건너편 벼랑. 골짜기에 떨어지면 비탈로 언덕에 되돌아온다
            plan.Box(V(-9f, 8f), V(6.5f, 15f), Ledge);
            plan.Box(V(7f, 9f), V(4.6f, 15f), Ledge);
            plan.Cut(new[] { V(0f, -14f), V(0f, 34f) }, 2.1f, Ground);
            plan.AddRamp(V(0.8f, 14f), Ground, V(-5.4f, 14f), Ledge, 1.4f);
            WindWay(plan, V(-18.8f, 6f), V(-13.4f, 6f));
            // 도개교가 내려오는 자리와, 골짜기 건너편에서 다리를 움직이는 바람개비 자리
            plan.AddPassage(DrawbridgeWest, DrawbridgeEast, 1f);
            plan.Flats.Add(new Vector3(DrawbridgeWest.x - 0.6f, DrawbridgeWest.y, 2f));
            plan.Flats.Add(new Vector3(DrawbridgeEast.x + 0.6f, DrawbridgeEast.y, 2f));
            plan.Flats.Add(new Vector3(BridgeWheel.x, BridgeWheel.y, 3f));
            plan.Flats.Add(new Vector3(BridgeLatch.x, BridgeLatch.y, 2.4f));

            // 벼랑 끝에서 남쪽 물가로 내려가는 계단과, 물가와 초원을 가르는 둔덕
            // 둔덕을 계단 양옆까지 붙인다. 사이에 도랑이 남으면 계단에서 미끄러진 거북이가 갇힌다
            plan.Box(V(4.2f, -8.4f), V(3.6f, 3.6f), Ledge);
            plan.Box(V(11.6f, -7.8f), V(2.5f, 3.8f), Ledge);
            plan.AddRamp(V(9f, -12.8f), Ground, V(7.2f, -4.4f), Ledge, 1.9f);
            plan.Box(V(-5f, -20f), V(6f, 9f), Ledge);
            plan.AddRamp(V(6.8f, -19.4f), Ground, V(0.2f, -19.4f), Ledge, 1.8f);
            // 둔덕 위에서 넘어뜨리면 초원으로 내려가는 비탈이 되는 돌기둥 자리
            plan.AddPassage(V(-8.7f, -20f), V(-16.9f, -20f), 1f);
            plan.Flats.Add(new Vector3(-7.9f, -20f, 2.2f));
            plan.Flats.Add(new Vector3(-17.5f, -20f, 2.2f));

            // 물가와 동쪽 땅을 가르는 바위 능선. 남쪽 끝의 트인 물가를 물통 문이 막고 있다
            plan.Box(V(12.8f, -7.6f), V(1.3f, 3.2f), Ledge);
            plan.Box(V(15.8f, RidgeLine), V(4.4f, 1.1f), Ledge);
            plan.Box(V(19.6f, -15.8f), V(1.1f, 7.1f), Ledge);
            plan.Box(V(28.4f, -23.4f), V(1.1f, 2.4f), Ledge);
            plan.Flats.Add(new Vector3(CoveGate.x, CoveGate.y, 3f));

            plan.Flats.Add(new Vector3(PlainsBurrow.x, PlainsBurrow.y - 2f, 2.6f));

            // 봉화 언덕과 과수원 연못
            plan.Disc(V(26.6f, 10f), 6.3f, Ledge);
            plan.AddRamp(V(26f, -0.4f), Ground, V(26f, 5f), Ledge, 1.7f);
            plan.Flats.Add(new Vector3(PlainsBeacon.x, PlainsBeacon.y, 3f));
            plan.Disc(V(48f, 6.4f), 3.4f, 1.1f, 1.2f);
            plan.Disc(V(37f, 17f), 4.8f, 3.9f);

            plan.AddTrail(0.9f, V(-48f, -16.4f), V(-40f, -16.5f), V(-32f, -15.6f), V(-30f, -12f), V(-30f, -3f), V(-27f, 3f), V(-20f, 6f));
            plan.AddTrail(0.7f, V(-32f, -15.6f), V(-34f, -26.6f));
            plan.AddTrail(0.7f, V(-27f, 3f), V(-37f, 2.6f), V(-46f, 3f));
            plan.AddTrail(0.6f, V(-27f, 3f), V(-32f, 6.6f), V(-35f, 13f), V(-34.8f, 16.8f));
            plan.AddTrail(0.8f, V(-13f, 6f), V(-8f, 6.6f), V(-4f, 6.6f));
            plan.AddTrail(0.8f, V(4f, 6.6f), V(7.4f, 5f), V(7.4f, -4f), V(9f, -12.8f), V(13f, -18f), V(16.6f, -23.6f));
            plan.AddTrail(0.8f, V(-30f, -15.8f), V(-24f, -17.2f), V(-17f, -20f), V(-8f, -20f), V(0f, -19.4f), V(7f, -19.4f), V(13f, -18f));
            // 문에서 북쪽 봉화 언덕으로
            plan.AddTrail(0.8f, V(24f, -21.4f), V(24.6f, -14f), V(28f, -4f), V(32f, -1f), V(42f, -1.6f), V(51f, -7f));
            plan.AddTrail(0.7f, V(28f, -4f), V(26f, -0.4f), V(26.4f, 7f));

            plan.Lock("Field", V(-34f, 8f), p => p.y > -7.4f);
            plan.Lock("Hill", V(-9f, 8f), p => p.y > -6.5f && p.x > -16f, "Field");
            plan.Lock("Ledge", V(7f, 9f), p => p.y > -6.5f ? p.x > 2.6f : p.x > -10.6f, "Hill");
            plan.Lock("East", V(36f, 0f), p => p.x > 28.4f || (p.x > 11.8f && p.y > RidgeLine) || (p.x > 19.6f && p.y > CoveGate.y), "Ledge");

            // 위에는 금 간 벽, 아래에는 바다 건너 강에 놓인 항아리가 한 화면에 들어온다
            plan.AddRoom("Meadow", -38f, -22f, 23.4f, 15.6f, Ground, 50f);
            plan.AddRoom("Farm", -45f, 4.6f, 13f, 9.5f, Ground, 50f);
            plan.AddRoom("StoneHill", -36f, 17.4f, 13f, 8f, 3.6f, 50f);
            plan.AddRoom("FirstWind", -19f, 4f, 14f, 9.5f, 3f, 50f);
            plan.AddRoom("Gorge", 0f, 6.6f, 14.5f, 10f, 3.6f, 52f);
            // 사막 쪽 물가와 물통 문이 한 화면에 들어온다
            plan.AddRoom("Cove", 20f, -19.6f, 16f, 11f, Ground, 52f);
            plan.AddRoom("Shortcut", -4f, -19f, 14.5f, 10f, 3f, 52f);
            plan.AddRoom("BeaconHill", 23f, 6f, 14f, 10f, 3f, 50f);
            plan.AddRoom("Orchard", 42f, 3f, 13.5f, 10f, Ground, 50f);
            plan.AddRoom("SouthOrchard", 34f, -9f, 14f, 10f, Ground, 52f);
            return plan;
        }

        // ---------------------------------------------------------------- 사막

        /// <summary>사막 한가운데를 가로지르는 메마른 강. 강의 둑이 무너지면 물이 들어와 오아시스가 된다</summary>
        public static readonly Vector2 Oasis = V(5f, 2f);
        public const float OasisRadius = 9.5f;
        public static readonly Vector2[] DryRiver = { V(-44f, 9f), V(-36f, 8f), V(-28f, 6f), V(-20f, 6f), V(-12f, 6f), V(-4f, 4.5f), V(5f, 2f), V(18f, 1f), V(28f, 3f), V(44f, 4.5f) };
        // 마른 강에서 북쪽 물가까지 갈라져 나온 돌수로. 길과 만나는 데서는 땅 밑으로 지난다.
        // 물이 들어오면 평지로 던지는 물가 바로 옆에 샘이 차오른다
        public static readonly Vector2[] SpringStream = { V(-21f, 6f), V(-21f, 11f), V(-21.2f, 16f), V(-21.3f, 19.6f), V(-20.4f, 24f), V(-19.2f, 28f) };
        private static readonly Vector2[] SpringSouth = { V(-21f, 6f), V(-21f, 14f) }, SpringNorth = { V(-21.4f, 18.6f), V(-20.4f, 24f), V(-19.2f, 28f), V(-18.8f, 30f) };
        public static readonly Vector2 Spring = V(-18.6f, 31.4f);
        public const float SpringRadius = 3f;
        private const float SpringWidth = 0.95f;
        private static readonly Vector2[] DryRiverHead ={ V(-54f, 9f), V(-43f, 9f) };
        private static readonly Vector2[] DryRiverWest = { V(-43f, 9f), V(-36f, 8f), V(-27f, 6.2f) };
        private static readonly Vector2[] DryRiverEast = { V(13f, 1.4f), V(18f, 1f), V(28f, 3f), V(43f, 4.4f) };

        // 강에서 던진 항아리가 닿는 곶을 사막에서 떼어 놓은 마른 도랑. 곶 끝의 죽은 나무가 쓰러지면 건너는 다리가 된다
        private static readonly Vector2[] Gully = { V(-43.7f, 30f), V(-43.7f, 10.6f) };
        /// <summary>쓰러진 나무다리의 양 끝. 나무는 A 쪽에 서 있다</summary>
        public static readonly Vector2 LogWest = V(-46.3f, 14.8f), LogEast = V(-41.1f, 14.8f);

        public static readonly Vector2 PyramidSpot = V(27f, -13f);
        /// <summary>피라미드 앞방에서 지하로 내려가는 계단의 위와 아래</summary>
        public static readonly Vector2 CellarTop = PyramidSpot + V(4.7f, -4.5f), CellarEnd = PyramidSpot + V(8.7f, -4.5f);
        /// <summary>물을 부으면 피라미드 문까지 수로로 흐르는 돌그릇</summary>
        public static readonly Vector2 WaterBowl = V(19.6f, -24.4f);
        public static readonly Vector2 Mire = V(27f, 21f);

        // 메마른 강이 남쪽(해변, 피라미드, 얼음 쪽 곶)과 북쪽(샘과 평지 쪽 물가)을 갈라 놓는다. 둑을 부숴 물이 들어와야 판자길로 건넌다.
        // 강 쪽 곶은 도랑 너머에 따로 떨어져 있다
        private static IslandPlan Desert()
        {
            var plan = new IslandPlan
            {
                Name = "Island_Desert", Seed = 8, BaseHeight = Ground, Dunes = 0.3f, CoastNoise = 1.1f,
                Land = new[]
                {
                    new Vector3(6f, 25f, 11f), new Vector3(20f, 26f, 11f), new Vector3(36f, 22f, 12f), new Vector3(-10f, 27f, 12f), new Vector3(-24f, 24f, 12f), new Vector3(-37f, 14f, 12f),
                    new Vector3(-36f, 0f, 12f), new Vector3(-8f, -5f, 11f), new Vector3(-26f, -3f, 11f), new Vector3(14f, -4f, 11f), new Vector3(2f, 8f, 14f), new Vector3(20f, 6f, 14f), new Vector3(38f, 4f, 13f), new Vector3(-16f, 10f, 13f),
                    new Vector3(40f, -14f, 12f), new Vector3(26f, -18f, 15f), new Vector3(26f, -28f, 10f), new Vector3(8f, -14f, 14f), new Vector3(-8f, -18f, 12f), new Vector3(-22f, -12f, 13f), new Vector3(-38f, -14.9f, 12f), new Vector3(DesertPlains.x, 31.5f, 9.5f), new Vector3(DesertPlains.x + WideShore.x, 31.5f, 9.5f)
                },
                BeachIn = V(6f, -21.5f), BeachOut = V(5f, -36.5f), BeachHalfWidth = 5.4f,
                Colors = new Palette
                {
                    SandDry = Hex("D9BD8A"), SandWet = Hex("A07E57"), Rock = Hex("7E4D3A"), RockLight = Hex("BC8357"), Mud = Hex("8A6446"),
                    GroundA = Hex("B07F4B"), GroundB = Hex("C4965C"), GroundC = Hex("D6B079"), Path = Hex("C09A6B"), GrassDark = Hex("7E7040"), GrassLight = Hex("C2AD6C")
                }
            };
            ThrowSpot(plan, DesertRiver, Vector2.right);
            ThrowSpot(plan, DesertPlains, Vector2.down);
            ThrowSpot(plan, DesertPlains + WideShore, Vector2.down);
            ThrowSpot(plan, DesertIce, Vector2.up);

            // 붉은 바위 메사. 동쪽 끝 메사가 강바닥 끝을 막는다
            plan.Disc(V(39f, 26f), 5.2f, 6.5f);
            plan.Disc(V(40f, 27f), 3f, 8.8f);
            plan.Disc(V(-33f, 22.6f), 3f, 5f);
            plan.Disc(V(-43f, -9.6f), 3f, 5.2f);
            plan.Disc(V(47f, -18f), 3.2f, 5f);

            plan.Cut(DryRiver, 2f, 0.45f, 0.8f);
            plan.Cut(DryRiverWest, 3.3f, 0.45f, 1f);
            plan.Cut(DryRiverEast, 3.3f, 0.45f, 1f);
            plan.Disc(Oasis, OasisRadius, 0.5f, 1.4f);
            plan.Disc(V(11f, 0.4f), 2.3f, -0.1f, 1.2f);
            plan.Cut(SpringSouth, SpringWidth, 0.55f, 0.7f);
            plan.Cut(SpringNorth, SpringWidth, 0.55f, 0.7f);
            plan.Disc(Spring, SpringRadius, 0.4f, 1f);
            plan.Waterways.Add((SpringSouth, 2.4f));
            plan.Waterways.Add((SpringNorth, 2.4f));
            plan.Waterways.Add((new[] { Spring + V(0f, -0.1f), Spring }, 4.6f));
            // 강바닥과 만나는 데는 바위가 막아 물이 들지 않는다
            plan.Cut(Gully, 1.5f, 0.5f, 0.7f);
            plan.Disc(V(-43.7f, 11.8f), 1.5f, 3.6f, 0.7f);
            plan.Cut(DryRiverHead, 1.05f, 1.25f, 0.6f);
            plan.Disc(V(49f, 4.6f), 4.8f, 6.4f);
            plan.Waterways.Add((new[] { V(-45.5f, 9f), V(-54f, 9f) }, 2.7f));

            // 물이 차면 떠올라 오아시스를 가로지르는 판자길. 남쪽과 북쪽을 잇는 길은 이것뿐이다
            plan.AddPassage(V(5f, -8.8f), V(5f, 12.8f), 1f);
            plan.Flats.Add(new Vector3(5f, -9.8f, 2f));
            plan.Flats.Add(new Vector3(5f, 13.8f, 2f));

            // 쓰러진 나무가 놓이는 자리
            plan.AddPassage(LogWest, LogEast, 0.8f);
            plan.Flats.Add(new Vector3(LogWest.x, LogWest.y, 2.4f));
            plan.Flats.Add(new Vector3(LogEast.x + 1.4f, LogEast.y, 3.4f));

            // 남쪽 기슭에서 북쪽으로 넘어지는 돌기둥 자리. 다른 통로의 번호가 밀리지 않게 맨 뒤에 둔다
            plan.AddPassage(V(-37.5f, 2.9f), V(-37.5f, 13.9f), 1f);
            plan.Flats.Add(new Vector3(-37.5f, 2f, 2.2f));
            plan.Flats.Add(new Vector3(-37.5f, 14.4f, 2.2f));

            // 피라미드 터와 돌그릇, 앞방 동쪽에서 지하로 내려가는 계단
            plan.Box(PyramidSpot, V(10.2f, 8f), Ground, 1.4f);
            plan.AddRamp(CellarTop, Ground, CellarEnd, Ground - 1.6f, 1.1f);
            for (int x = 21; x <= 33; x += 6)
                for (int z = -27; z <= -7; z += 5) plan.Flats.Add(new Vector3(x, z, 4.2f));
            plan.Flats.Add(new Vector3(WaterBowl.x, WaterBowl.y, 3f));

            plan.Flats.Add(new Vector3(DesertBurrow.x, DesertBurrow.y - 2f, 2.8f));

            // 모래 늪
            plan.Disc(Mire, 3f, Ground - 0.9f, 1f);
            plan.Closed.Add(new Vector3(Mire.x, Mire.y, 3.5f));

            plan.AddTrail(1f, V(6f, -20f), V(4f, -14f), V(-6f, -10f), V(-15f, -6f));
            plan.AddTrail(1f, V(6f, -19f), V(14f, -25.6f), V(27f, -26.4f), V(27f, -21f));
            plan.AddTrail(0.8f, V(-6f, -10f), V(-18f, -12f), V(-30f, -14f), V(-37f, -17f), V(-38f, -24.4f));
            plan.AddTrail(0.7f, V(4f, -14f), V(5f, -9f));
            plan.AddTrail(0.6f, V(27f, -26.4f), V(39f, -24f), V(43f, -14f), V(42f, -4f));
            plan.AddTrail(0.9f, V(-14f, 16f), V(-4f, 21f), V(3f, 28f));
            plan.AddTrail(0.7f, V(5f, 13.6f), V(2f, 24f));
            plan.AddTrail(0.8f, V(-14f, 16f), V(-26f, 17f), V(-37f, 15.4f), V(-40.4f, 14.8f));
            plan.AddTrail(0.8f, V(-26f, 17f), V(-26.4f, 24f), V(-25f, 31f), V(DesertPlains.x, 38f));
            plan.AddTrail(0.6f, V(-4f, 21f), V(9f, 21f), V(19f, 25.4f), V(27f, 26.8f), V(33f, 22f), V(32f, 14f));

            // 피라미드 앞방과, 버튼을 눌러야 들어가는 벽화의 방
            plan.Lock("Hall", PyramidSpot.x, PyramidSpot.y, 9.4f, 6.9f);
            plan.Lock("Mural", PyramidSpot.x, PyramidSpot.y + 2.65f, 9.4f, 4.25f, "Hall");
            // 물이 들어와 판자길이 떠야 건너가는 북쪽과, 나무가 쓰러져야 이어지는 강 쪽 곶
            Vector2[] northSide = DryRiver.Concat(new[] { V(60f, 4.5f), V(60f, 60f), V(-60f, 60f), V(-60f, 9f) }).ToArray();
            plan.Lock("North", V(-4f, 21f), p => IsInside(p, northSide));
            plan.Lock("Cape", V(-47.4f, 14f), p => p.x < -43.7f && p.y > 9f, "North");
            plan.Starts.Add(V(-4f, 21f));

            plan.Green = p => Smooth(1f - (BankDistance(p) - 0.5f) / 8f);
            plan.Bed = p => Smooth(0.6f - BankDistance(p));

            plan.AddRoom("Inside", PyramidSpot.x, PyramidSpot.y, 10.2f, 7.3f, Ground, 66f, true);
            plan.AddRoom("Landing", 3f, -26f, 16.5f, 12f, Ground, 50f);
            plan.AddRoom("Pyramid", 26f, -25.5f, 14f, 8.4f, 3.4f, 40f);
            plan.AddRoom("Oasis", 4f, 1f, 16f, 12f, Ground, 50f);
            plan.AddRoom("Crossing", -17f, 3.5f, 13f, 9.5f, Ground, 50f);
            plan.AddRoom("Temple", -30f, -8f, 13.5f, 9f, Ground, 48f);
            plan.AddRoom("IceCape", -36f, -20f, 14f, 10f, Ground, 54f);
            plan.AddRoom("EastRuins", 44f, -13f, 11f, 9.5f, 3f, 48f);
            plan.AddRoom("NorthDunes", 5f, 26f, 14.5f, 9.5f, Ground, 52f);
            // 샘, 던지는 물가, 바다 건너 물통 문이 한 화면에 들어온다
            plan.AddRoom("PlainsShore", -23.6f, 36.4f, 15.5f, 10.8f, Ground, 52f);
            plan.AddRoom("Camp", -19f, 21f, 13f, 9f, Ground, 50f);
            plan.AddRoom("RiverCliff", -45f, 14f, 14.5f, 9f, Ground, 54f);
            plan.AddRoom("NorthEast", 31f, 20f, 13.5f, 9.5f, Ground, 50f);
            return plan;
        }

        /// <summary>메마른 강, 오아시스, 샘 가장자리까지의 거리. 안쪽이면 음수.</summary>
        public static float BankDistance(Vector2 p) => Mathf.Min(RiverBankDistance(p), SpringBankDistance(p));

        /// <summary>북쪽 물가의 샘과 거기로 이어진 수로의 가장자리까지의 거리.</summary>
        public static float SpringBankDistance(Vector2 p) =>
            Mathf.Min(LineDistance(p, SpringSouth) - SpringWidth, LineDistance(p, SpringNorth) - SpringWidth, Vector2.Distance(p, Spring) - SpringRadius);

        public static float RiverBankDistance(Vector2 p) =>
            Mathf.Min(LineDistance(p, DryRiver) - 2f, LineDistance(p, DryRiverWest) - 3.3f, LineDistance(p, DryRiverEast) - 3.3f, Vector2.Distance(p, Oasis) - OasisRadius);

        // ---------------------------------------------------------------- 강

        public static readonly Vector2[] RiverMain = { V(-4.6f, 15.3f), V(-5.6f, 9f), V(-9.8f, 0f), V(-8.4f, -9.8f), V(-12.6f, -19.6f), V(-15.4f, -38f) };
        public static readonly Vector2[] RiverBranch = { V(-4.4f, 13.3f), V(2.8f, 7.5f), V(11.2f, 4.2f), V(22.4f, 2.8f) };
        private static readonly Vector2[] RiverSpill = { V(40.4f, 0.6f), V(52.4f, 0.6f) };
        /// <summary>호수 한가운데 봉화섬</summary>
        public static readonly Vector2 LakeIsle = V(32f, 3.4f);
        /// <summary>항아리가 놓여 있는 야영지</summary>
        public static readonly Vector2 JarSpot = V(20f, 26.8f);
        /// <summary>바람개비 마당 입구의 물통 문. 바로 남쪽이 호수라 물을 떠서 곧장 부을 수 있다</summary>
        public static readonly Vector2 YardGate = V(28.4f, 14.6f), YardWheel = V(31.6f, 18.6f);
        /// <summary>금 간 둑이 바로 앞에 보이는 던지는 자리</summary>
        public static readonly Vector2 DamSpot = V(48.3f, 4.3f);
        /// <summary>봉화섬으로 가는 돌길 앞의 문과, 그 문을 여는 버튼, 모루의 밧줄이 묶인 화로</summary>
        public static readonly Vector2 CausewayGate = V(32f, -2.5f), AnvilButton = V(28.2f, -5f), AnvilBrazier = V(24.8f, -5.4f);
        public const float CliffHeight = 5.4f;
        /// <summary>둑이 있을 때의 호수 수면</summary>
        public const float LakeLevel = 2.05f;

        // 남쪽 해변에서 돌다리를 건너 물통 문에 막힌 바람개비 옆을 지나야 북쪽 끝의 항아리에 닿는다. 바람개비로 오르는 절벽 너머 동쪽 끝이 사막을 마주 본다
        private static IslandPlan River()
        {
            var plan = new IslandPlan
            {
                Name = "Island_River", Seed = 13, BaseHeight = Ground, CoastNoise = 1.5f,
                Land = new[]
                {
                    new Vector3(33.6f, 5.6f, 16.8f), new Vector3(20f, 18f, 12f), new Vector3(16.8f, 10f, 14f), new Vector3(-1.4f, 14f, 19.6f), new Vector3(-19.6f, 19.6f, 14f), new Vector3(7f, -8.4f, 15.4f),
                    new Vector3(-11.2f, -8.4f, 15.4f), new Vector3(-30.8f, 0f, 16.8f), new Vector3(-37.8f, -15.4f, 11.9f), new Vector3(-40.6f, 11.2f, 9.8f), new Vector3(39.2f, 15.4f, 8.4f)
                },
                BeachIn = V(8f, -17f), BeachOut = V(10f, -32f), BeachHalfWidth = 5f,
                Colors = new Palette
                {
                    SandDry = Hex("C6B48E"), SandWet = Hex("84745C"), Mud = Hex("8F7650"), Rock = Hex("4A5258"), RockLight = Hex("868B84"),
                    GroundA = Hex("37593A"), GroundB = Hex("4E7040"), GroundC = Hex("7B8D4E"), Path = Hex("8E7F62"), GrassDark = Hex("2F5134"), GrassLight = Hex("86A05A")
                }
            };
            ThrowSpot(plan, RiverEast, Vector2.left);
            ThrowSpot(plan, RiverNorth, Vector2.down);
            ThrowSpot(plan, RiverSouth, Vector2.up);

            // 폭포가 떨어지는 절벽
            plan.Disc(V(-5.4f, 23.6f), 8f, 6.6f, 0.9f);
            plan.Disc(V(-12f, 26f), 4.4f, 8.6f);
            plan.Disc(V(1.8f, 25f), 3.4f, 8f);
            plan.Cut(new[] { V(-5.4f, 25.8f), V(-4.8f, 13.8f) }, 1.2f, 5.9f, 0.6f);
            plan.Disc(V(-4.6f, 13f), 2.8f, 0.9f, 0.8f);
            plan.Cut(RiverBranch, 1.2f, 1f, 0.7f);
            plan.Cut(RiverMain, 1.5f, 1f, 0.7f);
            // 서쪽 숲 언덕 두 단과 이끼 늪
            plan.Disc(V(-37f, 5f), 7.6f, 4.2f);
            plan.Disc(V(-40.4f, 8.4f), 4f, 5.6f);
            plan.AddRamp(V(-24.4f, 2.4f), Ground, V(-30.2f, 3.4f), 4.2f, 1.7f);
            plan.AddRamp(V(-34.4f, 5f), 4.2f, V(-37.8f, 7f), 5.6f, 1.5f);
            plan.Disc(V(-24f, -8f), 3f, 1.1f, 1.2f);

            // 다리에서 북쪽 끝으로 곧장 못 가게 막는 바위 능선. 동쪽으로 돌아가다 바람개비를 보게 된다
            plan.Box(V(11.4f, 20.6f), V(6.4f, 1.2f), 4.4f);
            plan.Box(V(19.4f, 20f), V(2.6f, 1.2f), 4.4f);
            // 바람개비 마당을 막는 능선. 가운데 트인 자리를 물통 문이 메운다
            plan.Box(V(28.4f, 22.6f), V(0.9f, 5.4f), 4.4f);
            plan.Box(V(28.4f, 9.6f), V(0.9f, 2.6f), 4.4f);
            plan.Flats.Add(new Vector3(YardGate.x, YardGate.y, 2.6f));
            plan.Flats.Add(new Vector3(YardWheel.x, YardWheel.y, 1.6f));
            plan.BedTop = 4f;
            // 물에 잠겼거나 잠겼던 땅. 물이 빠지면 풀이 아니라 젖은 진흙이 드러난다
            plan.Bed = p => Smooth((LakeLevel + 0.12f - plan.Height(p)) / 0.2f) * Smooth(plan.Inland(p) - 0.8f) * (1f - plan.BeachWeight(p, out _));

            // 바람개비로 오르는 절벽과, 거기서 둑 옆으로 내려가는 길
            plan.Disc(V(41f, 15f), 5.6f, CliffHeight);
            plan.Disc(V(41f, 11.6f), 3.6f, CliffHeight);
            WindWay(plan, V(32.4f, 14.6f), V(37.8f, 14.6f));

            // 둑 호수, 양쪽 바위, 물이 빠져나갈 길. 남쪽 둑가는 바위로 막아 거기서는 둑에 닿지 않는다
            plan.Box(V(32.4f, 3.2f), V(11.4f, 4.8f), 0.9f);
            plan.Disc(V(40.6f, -5.4f), 4.2f, 5.2f);
            plan.Box(V(44.6f, -5f), V(1.7f, 2f), 5.4f);
            plan.Box(V(44.8f, 10.1f), V(1.2f, 0.9f), 5.4f);
            // 바위보다 나중에 새겨야 바위가 비탈을 덮지 않는다
            plan.AddRamp(V(47.7f, 7f), Ground, V(45.6f, 13.6f), CliffHeight, 1.2f);
            plan.Cut(RiverSpill, 1.05f, 1.2f, 0.6f);
            plan.Disc(LakeIsle, 2.9f, Ground, 1.2f);
            // 문에서 봉화섬까지 물 위로 이어진 돌길. 봉화로 가는 길은 이것 하나다
            Vector2 south = V(LakeIsle.x, -2.9f);
            plan.Cut(new[] { south + V(0f, 0.6f), LakeIsle }, 1.5f, Ground, 0.8f);
            plan.Disc(LakeIsle, 2.3f, Ground, 1.2f);

            plan.Waterways.Add((RiverSpill, 2.7f));
            plan.Waterways.Add((new[] { V(-5.4f, 26f), V(-4.7f, 14f) }, 2.2f));
            plan.AddPassage(V(7f, 2.7f), V(7f, 9.1f), 1f);
            plan.Flats.Add(new Vector3(7f, 1.9f, 1.6f));
            plan.Flats.Add(new Vector3(7f, 9.9f, 1.6f));
            plan.AddPassage(V(-5.6f, -5.6f), V(-12.4f, -5.6f), 1f);
            plan.Flats.Add(new Vector3(-5f, -5.6f, 1.6f));
            plan.Flats.Add(new Vector3(-13f, -5.6f, 1.6f));
            plan.AddPassage(south, LakeIsle + V(0f, -1.6f), 1f);
            plan.Flats.Add(new Vector3(south.x, south.y, 1.8f));
            plan.Flats.Add(new Vector3(AnvilButton.x, AnvilButton.y, 3f));
            plan.Flats.Add(new Vector3(AnvilBrazier.x, AnvilBrazier.y, 2f));
            plan.Flats.Add(new Vector3(LakeIsle.x, LakeIsle.y, 3f));
            // 절벽에서 동쪽 끝으로 내려가는 비탈. 해안에 바짝 붙어 있어서 통로로 뚫어 둔다
            plan.AddPassage(V(47.5f, 7.4f), V(46.1f, 12.8f), 0.9f);
            plan.Flats.Add(new Vector3(JarSpot.x, JarSpot.y, 1.6f));
            plan.Flats.Add(new Vector3(DamSpot.x, DamSpot.y, 1.8f));
            // 절벽 서쪽 끝에서 마당으로 넘어지는 돌기둥 자리
            plan.AddPassage(V(38.6f, 10.6f), V(30.6f, 10.6f), 1f);
            plan.Flats.Add(new Vector3(39.4f, 10.6f, 2f));
            plan.Flats.Add(new Vector3(31f, 11f, 1.8f));

            // 모루가 버튼을 눌러야 열리는 문 뒤의 돌길과, 물을 부어야 들어가는 바람개비 마당
            plan.Lock("Causeway", V(32f, -1f), p => (Mathf.Abs(p.x - CausewayGate.x) < 1.8f && p.y > CausewayGate.y && p.y < 0.4f) || Vector2.Distance(p, LakeIsle) < 3.4f);
            plan.Lock("Yard", V(33f, 14f), p => p.x > YardGate.x && p.y > 7.6f);
            plan.Lock("Cliff", V(44f, 12f), p => (p.x > 45.4f && p.y > 1.8f) || Vector2.Distance(p, V(41f, 15f)) < 6f || Vector2.Distance(p, V(41f, 11.6f)) < 4f, "Yard");

            plan.AddTrail(0.9f, V(8f, -16f), V(7f, -6f), V(7f, 10f), V(13f, 14f), V(20f, 14.8f), V(24f, 15f), V(24.8f, 19f), V(24f, 23f), V(20.4f, 26f));
            plan.AddTrail(0.8f, V(24f, 15f), V(32f, 14.6f));
            plan.AddTrail(0.7f, V(38f, 14.6f), V(44f, 14.6f), V(46f, 13f), V(47.6f, 7f));
            plan.AddTrail(0.8f, V(7f, -5.6f), V(-4f, -5.6f), V(-14f, -5.6f), V(-24f, 2.2f), V(-31f, 3.6f), V(-34.6f, 5f));
            plan.AddTrail(0.7f, V(-14f, -5.6f), V(-20f, -13f), V(-31f, -14f), V(-36.6f, -18f), V(-37.8f, -24.6f));
            plan.AddTrail(0.7f, V(7f, -5.6f), V(19f, -6.6f), V(25f, -7.6f), V(30.4f, -7.4f), V(32f, -4f));

            plan.AddRoom("Landing", 8f, -21.4f, 16.5f, 12f, Ground, 52f);
            plan.AddRoom("Waterfall", -1.4f, 12f, 14f, 9.5f, 3.4f, 42f);
            plan.AddRoom("Mill", -11f, -7f, 13f, 9f, Ground, 50f);
            plan.AddRoom("Wind", 32f, 11.6f, 13.5f, 9.6f, 3.4f, 50f);
            plan.AddRoom("Lake", 33f, 1f, 14.5f, 9.5f, Ground, 52f);
            plan.AddRoom("Dam", 43.4f, 6.4f, 13.5f, 10f, 3.6f, 54f);
            // 다리를 건너자마자 항아리로 가는 길, 바람개비, 항아리가 한 화면에 들어온다
            plan.AddRoom("PlainsCape", 20.4f, 15.4f, 18.4f, 14f, Ground, 54f);
            plan.AddRoom("Forest", -31f, 2f, 14f, 10f, 3.4f, 48f);
            plan.AddRoom("VolcanoShore", -35f, -18.6f, 14f, 10.5f, Ground, 54f);
            return plan;
        }

        // ---------------------------------------------------------------- 얼음

        /// <summary>얼음에 갇힌 석판</summary>
        public static readonly Vector2 TabletSpot = V(-8.6f, 20.2f);
        /// <summary>동굴에서만 올라올 수 있는 동쪽 언덕의 봉화</summary>
        public static readonly Vector2 IceBeacon = V(31.6f, 18.6f);
        /// <summary>항아리를 들고 밟으면 통째로 꺼지는 바닥과, 그 옆의 얼음판 줄이 지나는 x</summary>
        public static readonly Vector2 ThinFloorSpot = V(21.3f, 25f), ThinFloorSize = V(7.4f, 8f);
        public const float SideRow = 16.5f;
        /// <summary>얼음판을 깐 자리의 양 끝: 해변에서 안쪽, 안쪽에서 석판 언덕</summary>
        public static readonly Vector2 InnerRowA = V(-6.5f, -18.9f), InnerRowB = V(-6.5f, -11f), TabletRowA = V(-6.4f, 6.5f), TabletRowB = V(-6.4f, 11.1f);
        /// <summary>안쪽 설원에서 서쪽으로 건너는, 물통이 끌어 올리는 다리의 양 끝</summary>
        public static readonly Vector2 HoistA = V(-14.1f, 1.1f), HoistB = V(-19.9f, 1.1f);
        /// <summary>지하의 용암 수레 방으로 뛰어내리는 얼음 구멍과, 얼음과 화산을 잇는 좁은 굴의 양쪽 입구</summary>
        public static readonly Vector2 Moulin = V(-30f, -6.4f), IceBurrow = V(-34.4f, 5.4f), VolcanoBurrow = V(34.4f, -4.2f);
        /// <summary>평지와 사막이 마주 보는 물가를 잇는 좁은 굴의 양쪽 입구</summary>
        public static readonly Vector2 PlainsBurrow = V(15.6f, -13.4f), DesertBurrow = V(-33.4f, 35.6f);
        /// <summary>동굴로 드나드는 두 계단의 위와 아래, 동굴 첫 방에서 기어 나오는 자리</summary>
        public static readonly Vector2 MouthATop = V(6f, -1f), MouthAEnd = V(6f, 3f), MouthBTop = V(35.6f, 19f), MouthBEnd = V(35.6f, 23f), CrawlSpot = V(15.5f, -17.4f);
        // 항아리가 떨어지는 북동쪽 곶 바로 앞에서 섬을 가르고, 안쪽 설원을 감싸며 남서쪽 바다까지 이어진 틈
        private static readonly Vector2[] Crevasse =
        {
            V(6f, 38f), V(10.4f, 27f), V(13f, 19.6f), V(16.4f, 12f), V(17.6f, 4f), V(16f, -5f), V(10f, -12.5f), V(0f, -14.5f), V(-12f, -15f), V(-24f, -17.4f), V(-40f, -24f)
        };

        private static readonly Vector2[] IcicleGap = { V(-20.6f, 26f), V(-18.4f, 18f), V(-17f, 9f), V(-17f, 1f), V(-16.8f, -6f), V(-17.6f, -12f), V(-18f, -17.4f) };
        private static readonly Vector2[] TabletGap = { V(19f, 9.4f), V(6f, 8.6f), V(-6.4f, 8.8f), V(-19f, 9.6f) };

        // 얼음판 한 줄이 걸리는 틈과 양쪽 발치
        private static void AddRow(IslandPlan plan, Vector2 a, Vector2 b, float halfWidth = 0.95f)
        {
            Vector2 way = (b - a).normalized;
            // 벼랑 끝의 비탈까지 덮어야 문턱에 투명 벽이 남지 않는다
            plan.AddPassage(a - way * 0.8f, b + way * 0.8f, halfWidth);
            plan.Flats.Add(new Vector3((a - way).x, (a - way).y, 2.4f));
            plan.Flats.Add(new Vector3((b + way).x, (b + way).y, 2.4f));
        }

        /// <summary>꼭짓점을 이은 땅 안쪽인지. 줄기나 틈으로 둘러싸인 구역에 쓴다.</summary>
        private static bool IsInside(Vector2 p, Vector2[] corners)
        {
            bool isInside = false;
            for (int i = 0, k = corners.Length - 1; i < corners.Length; k = i++)
                if (corners[i].y > p.y != corners[k].y > p.y && p.x < Mathf.LerpUnclamped(corners[i].x, corners[k].x, (p.y - corners[i].y) / (corners[k].y - corners[i].y))) isInside = !isInside;
            return isInside;
        }

        // 틈으로 조각난 빙하. 틈마다 한 칸짜리 얇은 얼음판이 걸려 있어 맨몸으로는 어디든 가지만 항아리는 들고 건너지 못한다.
        // 사막에서 온 항아리를 들고 북동쪽 곶의 넓은 바닥을 밟으면 지하동굴로 떨어지고, 동굴을 풀어야 항아리가 안쪽 설원으로 올라온다
        private static IslandPlan Ice()
        {
            var plan = new IslandPlan
            {
                Name = "Island_Ice", Seed = 21, BaseHeight = Ground, CoastNoise = 2.1f,
                Land = new[]
                {
                    new Vector3(-23.8f, 0f, 16.8f), new Vector3(0f, 8.4f, 18.2f), new Vector3(20f, 23f, 12f), new Vector3(32f, 19f, 9.5f), new Vector3(40f, 25f, 6.4f), new Vector3(11.2f, -11.2f, 16.8f),
                    new Vector3(28f, -21f, 11.2f), new Vector3(39f, -29.4f, 7f), new Vector3(-9.8f, -21f, 11.9f), new Vector3(-17f, -32f, 7f), new Vector3(-8.4f, 20f, 11f), new Vector3(28f, 0f, 11.2f), new Vector3(8f, 23f, 8f), new Vector3(24.6f, 10.6f, 9f)
                },
                BeachIn = V(6f, -20f), BeachOut = V(6f, -35f), BeachHalfWidth = 5f,
                Colors = new Palette
                {
                    SandDry = Hex("AEB9C2"), SandWet = Hex("6F8091"), Rock = Hex("4F7191"), RockLight = Hex("A5C6DA"),
                    GroundA = Hex("A4BCD0"), GroundB = Hex("C2D3E0"), GroundC = Hex("DDE6EC"), Path = Hex("93A8B8"), GrassDark = Hex("7C939C"), GrassLight = Hex("C5D3D6")
                }
            };
            ThrowSpot(plan, IceDesert, Vector2.down);
            ThrowSpot(plan, IceVolcano, Vector2.right);

            plan.Disc(V(-9f, 22f), 6.4f, 4.6f);
            plan.Disc(V(-12.4f, 26.4f), 2.4f, 6.4f);
            plan.Flats.Add(new Vector3(TabletSpot.x, TabletSpot.y, 3.6f));
            // 봉화가 있는 동쪽 언덕. 오르는 길이 없어 동굴로만 올라온다
            plan.Disc(V(34f, 19.6f), 6.8f, 5.2f);
            plan.Flats.Add(new Vector3(33.6f, 19f, 5f));
            // 사막에서 온 항아리가 떨어지는 곶과 섬 사이의 목. 양옆은 얼음 벽이고 바닥은 통째로 꺼진다
            plan.Box(V(11.8f, 25f), V(3.2f, 4.6f), 5.4f);
            plan.Box(V(27.8f, 25.4f), V(2.8f, 5.4f), 6f);
            plan.Peak(V(33f, -24f), 7.5f, 10.5f, 0.9f);
            plan.Peak(V(-14f, -27f), 6.4f, 8.6f, 0.9f);
            plan.Peak(V(-27f, 10.5f), 5f, 7f, 0.9f);

            // 화산과 높이가 같은 서쪽 물가. 서로 마주 던지고, 얼음 구멍은 지하로, 좁은 굴은 화산으로 이어진다
            plan.Disc(Moulin, 1.45f, 0.2f, 0.5f);
            plan.AddPassage(Moulin + V(2.8f, 0f), Moulin - V(2.8f, 0f), 1.2f);
            plan.AddPassage(Moulin + V(0f, 2.8f), Moulin - V(0f, 2.8f), 1.2f);
            plan.Flats.Add(new Vector3(Moulin.x, Moulin.y - 3.8f, 2.2f));
            plan.Flats.Add(new Vector3(IceBurrow.x, IceBurrow.y - 2f, 3f));

            // 섬을 조각내는 틈들. 얼음판이 걸리는 자리는 한 번에 던져 넘기지 못하게 더 넓다
            plan.Cut(Crevasse, 1.6f, -1.6f);
            plan.Box((InnerRowA + InnerRowB) * 0.5f, V(3.2f, 3.35f), -1.6f, 0.6f);
            plan.Cut(TabletGap, 1.75f, -1.6f, 0.6f);
            plan.Cut(IcicleGap, 1.15f, -1.6f, 0.6f);
            plan.Box((HoistA + HoistB) * 0.5f, V(2.3f, 3f), -1.6f, 0.6f);
            AddRow(plan, InnerRowA, InnerRowB);
            AddRow(plan, TabletRowA, TabletRowB);
            AddRow(plan, HoistA, HoistB);
            // 얼음판을 건넌 다음에야 석판 언덕을 오르기 시작한다
            plan.AddRamp(V(-6.6f, 12.4f), Ground, V(-7.8f, 17f), 4.6f, 1.6f);

            // 꺼지는 바닥과, 그 서쪽 벽을 따라 놓인 얼음판 줄. 바닥이 꺼진 뒤에도 맨몸으로는 드나든다
            plan.Box(V(20.3f, 25f), V(5.1f, 3.3f), 0.2f, 0.6f);
            Vector2 half = ThinFloorSize * 0.5f;
            AddRow(plan, V(SideRow, 20.9f), V(SideRow, 29.1f), 0.85f);
            plan.AddPassage(ThinFloorSpot - V(0f, half.y + 1.4f), ThinFloorSpot + V(0f, half.y + 1.4f), half.x - 0.15f);
            foreach (float z in new[] { 19.4f, 30.6f }) plan.Flats.Add(new Vector3(20.6f, z, 4.6f));

            // 동굴로 내려가는 계단들
            plan.AddRamp(MouthATop, Ground, MouthAEnd, Ground - 1.6f, 1.2f);
            plan.Flats.Add(new Vector3(MouthATop.x, MouthATop.y - 2f, 3f));
            plan.AddRamp(MouthBTop, 5.2f, MouthBEnd, 3.6f, 1.2f);
            plan.Flats.Add(new Vector3(CrawlSpot.x, CrawlSpot.y, 2.4f));

            Vector2[] innerSide = Crevasse.Concat(new[] { V(-60f, -24f), V(-60f, 50f), V(6f, 50f) }).ToArray();
            Vector2[] westSide = IcicleGap.Concat(new[] { V(-60f, -24f), V(-60f, 50f) }).ToArray();
            plan.Lock("West", V(-25f, 0f), p => IsInside(p, innerSide) && IsInside(p, westSide));
            plan.Lock("EastHill", IceBeacon, p => plan.Height(p) > 3.4f && Vector2.Distance(p, V(34f, 19.6f)) < 7.6f || (Mathf.Abs(p.x - MouthBTop.x) < 1.4f && p.y > MouthBTop.y && p.y < MouthBEnd.y + 0.6f));
            plan.Starts.Add(V(33.6f, 17f));
            plan.Starts.Add(V(-26f, 0f));

            // 바깥쪽: 해변에서 동쪽을 돌아 사막이 보이는 곶까지
            plan.AddTrail(0.9f, V(6f, -19f), V(16f, -14f), V(24f, -7f), V(25f, 3f), V(22.6f, 12f), V(20f, 19.6f));
            plan.AddTrail(0.8f, V(6f, -19.4f), V(-2f, -20f), V(-6.5f, -19f));
            // 안쪽: 동굴 입구에서 석판 언덕과 서쪽 절벽으로
            plan.AddTrail(0.8f, V(-6.5f, -10.8f), V(-3f, -5f), V(6f, -2.4f));
            plan.AddTrail(0.8f, V(6f, -2.4f), V(-2f, 1.4f), V(-6.4f, 6.3f));
            plan.AddTrail(0.8f, V(-2f, 1.4f), V(-12f, 1.1f));
            plan.AddTrail(0.8f, V(-20.4f, 1.1f), V(-26f, 0f), V(-37f, 0f));
            plan.AddTrail(0.6f, V(-27.6f, 0f), V(-28.4f, -3.4f));
            plan.AddTrail(0.6f, V(-33f, 0f), V(-34.4f, 3f));

            plan.AddRoom("FrozenShore", 5f, -24.4f, 16.5f, 12f, Ground, 52f);
            plan.AddRoom("Snowfield", 4f, -2f, 14.5f, 9.5f, Ground, 54f);
            // 물통, 물에 처박힌 다리, 건너편이 한 화면에 들어온다
            plan.AddRoom("WestGap", -16f, 0.8f, 12.5f, 8.6f, Ground, 52f);
            plan.AddRoom("TabletHill", -7.4f, 16.6f, 13f, 9.6f, 3.5f, 50f);
            plan.AddRoom("DesertCape", 19.6f, 26.6f, 13.5f, 10f, Ground, 56f);
            plan.AddRoom("EastHill", 34f, 19f, 11f, 8f, 5.2f, 48f);
            plan.AddRoom("IceTeeth", 27f, -8f, 13.5f, 10f, Ground, 48f);
            plan.AddRoom("VolcanoCape", -33f, -0.6f, 14f, 10.5f, Ground, 54f);
            return plan;
        }

        // ---------------------------------------------------------------- 화산

        /// <summary>강을 내려다보는 분화구 절벽의 높이</summary>
        public const float CraterHeight = 6.4f;
        /// <summary>절벽 위 분화구 웅덩이</summary>
        public static readonly Vector2 CraterPool = V(3.4f, 16f);
        /// <summary>화구에서 동쪽 땅을 감아 호수로 드는 용암 줄기. 세 번째 점부터는 땅을 파고 흐른다</summary>
        public static readonly Vector2[] LavaStream = { V(20.6f, 18.4f), V(24.5f, 14.7f), V(27.6f, 11f), V(30f, 4f), V(29.2f, -2.5f), V(26.4f, -7.4f), V(22f, -8.6f), V(17.5f, -8.6f), V(10.6f, -6.4f) };
        /// <summary>
        /// 얼음 쪽 곶에서 온 항아리로 푸는 수레 터. 원점은 용암이 끊어 놓은 마지막 칸이고 레일은 거기서 남쪽으로 뻗는다.
        /// 구덩이를 수레로 메우고, 바위 수레로 막힌 데를 뚫고, 얼음을 실은 수레를 용암에 빠뜨리는 순서다
        /// </summary>
        public static readonly RailTrack ForgeRails = new RailTrack(V(22f, -8.6f), 0, 0, 0, -5, 0, -5, 2, -5, 0, -4, 3, -4, 0, -3, 3, -3);
        /// <summary>남쪽 기슭의 작은 용암 웅덩이</summary>
        public static readonly Vector2 VeinPool = V(7f, -20f);

        /// <summary>안쪽 섬으로 가는 둑길 앞의 문과, 그 문을 여는 버튼, 밧줄이 묶인 화로, 용암이 고인 돌못</summary>
        public static readonly Vector2 LessonGate = V(13.4f, -1f), LessonButton = V(18f, 2.2f), LessonBrazier = V(14.6f, 2.4f), LessonSource = V(14.4f, 7.4f);

        // 용암 호수를 두른 고리. 호수 안쪽 섬에서 바람을 타야 북쪽 분화구 절벽에 오르고, 거기서만 강으로 던질 수 있다
        private static IslandPlan Volcano()
        {
            var plan = new IslandPlan
            {
                Name = "Island_Volcano", Seed = 30, BaseHeight = Ground, CoastNoise = 1.9f,
                Land = new[]
                {
                    new Vector3(0f, 0f, 22.4f), new Vector3(-14f, 18f, 13f), new Vector3(2f, 18f, 15f), new Vector3(20f, 19f, 12f), new Vector3(26f, 10f, 13f), new Vector3(28f, -10f, 12.6f),
                    new Vector3(14f, -19f, 13f), new Vector3(-12f, -20f, 12f), new Vector3(-30f, -10f, 14f), new Vector3(-32f, 10f, 13f)
                },
                BeachIn = V(-36f, 9f), BeachOut = V(-51f, 10f), BeachHalfWidth = 4.6f,
                Colors = new Palette
                {
                    SandDry = Hex("55504F"), SandWet = Hex("322F33"), Rock = Hex("2C2931"), RockLight = Hex("5F565A"),
                    GroundA = Hex("474045"), GroundB = Hex("5A5052"), GroundC = Hex("75665F"), Path = Hex("80726E"), HasEmberCracks = true, GrassDark = Hex("40362F"), GrassLight = Hex("7D6248")
                }
            };
            ThrowSpot(plan, VolcanoIce, Vector2.left);
            ThrowSpot(plan, VolcanoRiver, Vector2.down);

            plan.Disc(V(0f, 0f), 12f, 0.6f, 1f);
            plan.Disc(V(0f, 0f), 5.4f, Ground, 0.9f);
            // 호숫가에서 안쪽 섬까지 이어진 바위 둑길
            plan.Box(V(9f, -1f), V(5f, 1.5f), Ground);
            plan.Flats.Add(new Vector3(0f, 0f, 5.8f));
            plan.Peak(V(20f, 19f), 11.5f, 14f, 1.05f);
            plan.Disc(V(20f, 19f), 1.9f, 10.4f, 0.8f);
            plan.Disc(V(-33f, -13f), 4.4f, 5f);
            plan.Disc(V(-34f, -14f), 2.4f, 6.8f);
            plan.Disc(V(11f, -25f), 3.8f, 4.8f);

            // 안쪽 섬에서 북쪽 바다까지 이어지는 분화구 절벽. 옆은 용암과 벼랑이라 바람을 타야만 오른다
            plan.Box(V(2f, 19f), V(5.6f, 14.6f), CraterHeight);
            plan.Disc(CraterPool, 2.2f, CraterHeight - 1.3f, 0.9f);
            plan.Flats.Add(new Vector3(CraterPool.x, CraterPool.y, 3f));
            WindWay(plan, V(1.6f, 1.6f), V(1.6f, 7f));

            // 화구에서 동쪽으로 흘러내려 호수로 드는 용암 줄기. 얼음에서 온 항아리가 떨어지는 곶과 호숫가를 가른다
            plan.Cut(LavaStream.Skip(2).ToArray(), 1.7f, 1.2f);
            foreach (Vector2 p in new[] { V(22.6f, 16.6f), V(24.4f, 14.8f), V(26.2f, 12.8f), V(27.6f, 11f) }) plan.Closed.Add(new Vector3(p.x, p.y, 2f));

            // 수레가 나란히 선 마당과, 용암까지 난 좁은 바위 틈. 틈 앞에는 구덩이가 있다
            ForgeRails.Flatten(plan);
            plan.Flats.Add(new Vector3(25f, -15.6f, 5.4f));
            plan.Box(V(18.9f, -11.7f), V(1.9f, 1.7f), 5f, 0.7f);
            plan.Box(V(25.1f, -11.7f), V(1.9f, 1.7f), 5f, 0.7f);
            plan.Box(V(22f, -12.6f), V(1.3f, 0.95f), Ground - 2f, 0.4f);

            plan.Flats.Add(new Vector3(VolcanoBurrow.x, VolcanoBurrow.y - 2f, 3f));

            // 남쪽의 작은 용암 웅덩이
            plan.Disc(VeinPool, 2.6f, 0.8f, 1f);
            // 화구에서 흘러내린 용암 줄기는 걸어서 넘지 못한다
            foreach (Vector2 p in new[] { V(10.6f, 9.4f), V(12f, 11f), V(13.6f, 12.8f), V(15.2f, 14.6f) }) plan.Closed.Add(new Vector3(p.x, p.y, 1.8f));
            plan.AddPassage(V(13.6f, -1f), V(4f, -1f), 1f);
            plan.Flats.Add(new Vector3(14.4f, -1f, 1.8f));
            plan.AddPassage(V(22f, -11f), V(22f, -5.9f), 1f);
            plan.AddPassage(V(22f, -14f), V(22f, -11.2f), 1f);
            plan.Flats.Add(new Vector3(22f, -4.9f, 2.4f));
            // 안쪽 섬에서 서쪽 기슭으로 넘어지는 돌기둥 자리
            plan.AddPassage(V(-4.4f, -1f), V(-14.2f, -1f), 1f);
            plan.Flats.Add(new Vector3(-14.8f, -1f, 2.2f));
            Vector2[] lakeShore = LavaStream.Concat(new[] { V(-2f, -7f), V(-7f, 0f), V(-2f, 7f), V(9.6f, 8f), V(12.6f, 11.6f), V(15.8f, 14.8f) }).ToArray();
            plan.Lock("Shore", V(19f, 0f), p => IsInside(p, lakeShore));
            // 밧줄에 매단 돌이 버튼을 눌러야 열리는 문 너머의 안쪽 섬
            plan.Lock("Core", V(4f, 0f), p => p.x < LessonGate.x && IsInside(p, lakeShore), "Shore");
            plan.Lock("Crater", 2f, 19f, 6.2f, 15f, "Core");
            // 문 옆 호숫가의 좁은 턱으로 돌아 들어가지 못한다
            foreach (Vector2 p in new[] { V(12.2f, -3.2f), V(12.2f, 1.2f) }) plan.Closed.Add(new Vector3(p.x, p.y, 1.1f));
            foreach (Vector2 p in new[] { LessonButton, LessonBrazier, LessonSource }) plan.Flats.Add(new Vector3(p.x, p.y, 3f));

            plan.AddTrail(0.9f, V(-35f, 9f), V(-25f, 4f), V(-18f, -4f), V(-15f, -13f), V(-2f, -16f), V(13f, -14.4f), V(20f, -15.6f), V(26f, -15.6f), V(31f, -11.4f), V(37f, -10f));
            plan.AddTrail(0.8f, V(22f, -5.6f), V(21f, -2.5f), V(17f, -1.2f), V(13f, -1f), V(3f, -1f));
            plan.AddTrail(0.7f, V(-25f, 4f), V(-16f, 14f), V(-8f, 18f));
            plan.AddTrail(0.6f, V(-15f, -13f), V(-26f, -9f));
            plan.AddTrail(0.8f, V(1.6f, 7f), V(-0.6f, 14f), V(0f, 22f), V(2f, 30f));

            plan.AddRoom("Crater", 0f, 0f, 15f, 10.5f, Ground, 56f);
            plan.AddRoom("RiverCliff", 2f, 22f, 14f, 10.5f, CraterHeight, 52f);
            plan.AddRoom("AshShore", -36f, 9f, 14f, 9.4f, Ground, 50f);
            plan.AddRoom("WestRim", -28f, -10f, 13f, 9f, Ground, 52f);
            plan.AddRoom("SouthRim", 0f, -21f, 15f, 8.5f, Ground, 48f);
            // 용암 물길, 매단 돌, 버튼, 문이 한 화면에 들어온다
            plan.AddRoom("Forge", 17f, 1.6f, 9f, 7f, Ground, 52f);
            plan.AddRoom("EastRim", 22f, -5f, 13f, 10f, Ground, 50f);
            // 수레 터, 구덩이, 막힌 틈, 그 너머 용암이 한 화면에 들어온다
            plan.AddRoom("CartYard", 24f, -13.4f, 13f, 9.4f, Ground, 58f);
            plan.AddRoom("IceShore", 35f, -10f, 13.5f, 10f, Ground, 52f);
            return plan;
        }
    }
}
