using System.Collections.Generic;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>여러 섬에 되풀이해 나오는 항아리 장치: 바람개비, 마른 그릇, 봉화, 버튼, 밧줄에 매단 모루.</summary>
    public static class JarDevices
    {
        private const int LampCount = 8;
        private const float WindRadius = 1.35f;
        // 거북이가 턱에 걸리지 않고 걸어 올라서도록 땅에 거의 붙인다
        private const float BladeHeight = 0.13f;
        private const float LampHeight = 0.16f;
        // 바람 꼭대기가 벼랑보다 이만큼 높아야, 벼랑으로 건너가며 가라앉아도 끝에 걸리지 않는다
        private const float WindClearance = 1.2f;
        private static readonly Color SailRed = Hex("C2543A"), SailCream = Hex("EADBB4");

        /// <summary>
        /// 기둥 위에 서 있는 커다란 바람개비. 살짝 위를 보고 있어 내려다보는 화면에서도 날개가 다 보인다.
        /// 어디를 맞혀도 되게 감지 상자는 기둥 밑까지 내려온다.
        /// </summary>
        public static Transform StandingWheel(IslandSite site, Vector2 at, Color stone, out Transform blades)
        {
            const float tilt = 22f;
            var head = new Vector3(0f, 2.25f, 0f);
            GameObject stand = site.Place("StandingWheel", at.x, at.y, 0f, m =>
            {
                m.Slab(Vector3.up * 0.1f, new Vector3(1.1f, 0.34f, 1.1f), 0f, Shade(stone, 0.8f), 1, 0.07f, 0.04f);
                m.Slab(Vector3.up * 0.34f, new Vector3(0.74f, 0.2f, 0.74f), 45f, Shade(stone, 0.95f), 2, 0.05f, 0.03f);
                m.Tube(Vector3.up * 0.3f, head + Vector3.forward * 0.12f, 0.12f, 0.09f, 8, Structures.Wood, Structures.WoodLight);
                m.Tube(head + Vector3.forward * 0.3f, head + Vector3.back * 0.06f, 0.12f, 0.12f, 8, Structures.Iron, Structures.Gold);
            });
            GameObject sails = BuildKit.Model(stand.transform, "Blades", site.MeshName("PinwheelBlades"), head + Vector3.back * 0.14f, 0f, m =>
            {
                m.Tube(new Vector3(0f, 0f, 0.08f), new Vector3(0f, 0f, -0.16f), 0.18f, 0.11f, 10, Structures.Gold, Shade(Structures.Gold, 1.2f));
                for (int i = 0; i < 8; i++)
                {
                    // 종이를 접은 듯 한쪽 모서리만 앞으로 휜 날개
                    Quaternion turn = Quaternion.Euler(0f, 0f, i * 45f);
                    Color sail = i % 2 == 0 ? SailRed : SailCream;
                    Vector3 hub = turn * new Vector3(0f, 0.1f, 0f), tip = turn * new Vector3(0.05f, 1.45f, 0.05f), fold = turn * new Vector3(0.6f, 1.08f, -0.18f), root = turn * new Vector3(0.3f, 0.3f, -0.1f);
                    m.Quad(hub, tip, fold, root, sail);
                    m.Quad(hub, root, fold, tip, Shade(sail, 0.8f));
                    m.Tube(hub, tip, 0.035f, 0.025f, 5, Structures.WoodLight, Structures.Wood);
                }
            });
            sails.transform.localRotation = Quaternion.Euler(tilt, 0f, 0f);
            blades = sails.transform;
            site.Block(stand, Vector3.up * 1.8f, new Vector3(2.3f, 3.6f, 1.4f));
            return stand.transform;
        }

        /// <summary>stand에 선 바람개비를 항아리로 맞히면 at의 돌우물에서 바람이 솟아 landing이 있는 zone까지 띄운다.</summary>
        public static Pinwheel Pinwheel(IslandSite site, Vector2 at, Vector2 stand, Vector2 landing, string zone, Color stone)
        {
            Transform holder = BuildKit.Child(site.Root, "WindWell", site.Plan.OnGround(at));
            Vector3 foot = site.Plan.OnGround(stand) - holder.localPosition, pipe = new Vector3(foot.x, 0f, foot.z).normalized;
            BuildKit.Model(holder, "Rim", site.MeshName("WindWellRim"), Vector3.zero, 0f, m =>
            {
                // 바람이 올라오는 어두운 우물과 그 위의 쇠살
                m.Tube(Vector3.up * 0.02f, Vector3.up * 0.05f, 1.6f, 1.6f, 20, Hex("15161B"), Hex("15161B"));
                for (int i = -2; i <= 2; i++)
                {
                    float reach = Mathf.Sqrt(1.56f * 1.56f - i * i * 0.3f);
                    m.Slab(new Vector3(i * 0.55f, 0.09f, 0f), new Vector3(0.1f, 0.07f, reach * 2f), 0f, Structures.Iron, i + 4, 0.02f, 0.01f);
                }

                m.Slab(new Vector3(0f, 0.11f, 0f), new Vector3(3f, 0.06f, 0.12f), 0f, Shade(Structures.Iron, 1.2f), 9, 0.02f, 0.01f);
                // 바람개비에서 우물까지 이어진 쇠관
                m.Tube(pipe * 1.8f + Vector3.up * 0.08f, foot - pipe * 0.4f + Vector3.up * 0.08f, 0.13f, 0.13f, 8, Structures.Gold, Structures.Gold);
                for (int i = 0; i < 16; i++)
                {
                    float a = i * Mathf.PI / 8f;
                    m.Slab(new Vector3(Mathf.Cos(a) * 1.74f, 0f, Mathf.Sin(a) * 1.74f), new Vector3(0.68f, 0.24f, 0.4f), -a * Mathf.Rad2Deg + 90f, Shade(stone, 0.85f + i % 3 * 0.09f), i, 0.05f, 0.03f);
                }

                for (int i = 0; i < LampCount; i++) m.Tube(LampSpot(i) + Vector3.down * 0.2f, LampSpot(i), 0.15f, 0.12f, 8, Shade(stone, 0.55f), Shade(stone, 0.45f));
            });

            // 거북이가 걸어 올라설 수 있게 가장자리가 비탈진 낮은 받침
            var shape = new LowPolyMesh();
            shape.Tube(Vector3.down * 0.05f, Vector3.up * (BladeHeight + 0.02f), 2.6f, 1.6f, 24, stone, stone);
            var floor = BuildKit.Child(holder, "PinwheelBase", Vector3.zero).gameObject.AddComponent<MeshCollider>();
            floor.sharedMesh = BuildKit.SaveMesh("PinwheelBase", shape.ToMesh());
            floor.convex = true;

            var lamps = new List<Object>();
            for (int i = 0; i < LampCount; i++)
            {
                GameObject lamp = BuildKit.Model(holder, "Lamp", "WindLamp", LampSpot(i) + Vector3.up * 0.02f, 0f, m => m.Blob(Vector3.zero, new Vector3(0.13f, 0.09f, 0.13f), Glow(Hex("49B7A8"), 0.7f), Glow(Hex("C6F5E4"), 0.9f), 4, 0f, 2));
                lamp.SetActive(false);
                lamps.Add(lamp);
            }

            float height = site.Plan.Height(landing) - holder.localPosition.y;
            Transform wind = BuildKit.Child(holder, "Wind", Vector3.up * BladeHeight);
            BuildKit.CreateWind(wind, WindRadius, height + WindClearance + 0.4f);
            Transform top = BuildKit.Child(holder, "Top", Vector3.up * (height + WindClearance)), ledge = BuildKit.Child(site.Root, "WindLanding", site.Plan.OnGround(landing));
            var updraft = wind.gameObject.AddComponent<Updraft>();
            BuildKit.SetFields(updraft, ("top", top), ("landing", ledge));
            wind.gameObject.SetActive(false);

            // 우물이 아니라 서 있는 바람개비를 맞혀야 돈다
            var pinwheel = StandingWheel(site, stand, stone, out Transform blades).gameObject.AddComponent<Pinwheel>();
            BuildKit.SetFields(pinwheel, ("blades", blades), ("wind", updraft), ("zone", site.Zone(zone)), ("gustLeaves", BuildKit.CreateGust(holder, height)));
            BuildKit.SetArray(pinwheel, "lamps", lamps);
            return pinwheel;

            Vector3 LampSpot(int index)
            {
                // 화면 아래쪽 가운데에서 시작해 시계 방향으로 꺼진다
                float angle = (-90f - index * 360f / LampCount) * Mathf.Deg2Rad;
                return new Vector3(Mathf.Cos(angle) * 1.74f, LampHeight, Mathf.Sin(angle) * 1.74f);
            }
        }

        /// <summary>물을 부어 항아리를 비우는 마른 그릇.</summary>
        public static void DryBasin(IslandSite site, Vector2 at, Color stone)
        {
            Transform holder = Bowl(site, "DryBasin", at, stone, out Transform water);
            string[] kinds = { "Flower_White", "Flower_Violet" };
            var flowers = new List<Object>();
            for (int i = 0; i < 14; i++)
            {
                float angle = i * 2.4f, reach = 1.25f + i % 3 * 0.3f;
                Vector2 spot = at + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                GameObject flower = BuildKit.Spawn(WorldBuilder.Props[kinds[i % 2]], holder);
                flower.transform.localPosition = site.Plan.OnGround(spot, -0.04f) - holder.localPosition;
                flower.transform.localRotation = Quaternion.Euler(0f, i * 70f, 0f);
                flower.SetActive(false);
                flowers.Add(flower.transform);
            }

            var basin = holder.gameObject.AddComponent<DryBasin>();
            BuildKit.SetFields(basin, ("water", water));
            BuildKit.SetArray(basin, "flowers", flowers);
        }

        /// <summary>무언가를 부을 수 있는 돌그릇의 모양과 감지 구역. 물은 바닥 밑에 숨어 있다가 올라온다.</summary>
        public static Transform Bowl(IslandSite site, string name, Vector2 at, Color stone, out Transform water)
        {
            GameObject bowl = site.Place(name, at.x, at.y, 0f, m =>
            {
                m.Tube(Vector3.down * 0.1f, Vector3.up * 0.16f, 0.6f, 0.86f, 14, Shade(stone, 0.7f), Shade(stone, 0.9f));
                m.Tube(Vector3.up * 0.16f, Vector3.up * 0.18f, 0.8f, 0.8f, 14, Shade(stone, 0.5f), Shade(stone, 0.55f));
                for (int i = 0; i < 10; i++)
                {
                    float a = i * Mathf.PI / 5f;
                    m.Slab(new Vector3(Mathf.Cos(a) * 0.84f, 0.3f, Mathf.Sin(a) * 0.84f), new Vector3(0.56f, 0.4f, 0.24f), -a * Mathf.Rad2Deg + 90f, Shade(stone, 0.92f + i % 3 * 0.08f), i, 0.05f, 0.03f);
                }

                // 마른 바닥에 간 금
                for (int i = 0; i < 5; i++)
                {
                    float a = i * 1.25f + 0.3f;
                    m.Tube(new Vector3(Mathf.Cos(a) * 0.1f, 0.19f, Mathf.Sin(a) * 0.1f), new Vector3(Mathf.Cos(a + 0.3f) * 0.68f, 0.19f, Mathf.Sin(a + 0.3f) * 0.68f), 0.025f, 0.012f, 4, Shade(stone, 0.25f), Shade(stone, 0.25f));
                }
            });
            site.Block(bowl, Vector3.up * 0.25f, new Vector3(1.6f, 0.5f, 1.6f));
            site.Trigger(bowl.transform, "PourSensor", Vector3.up * 1.1f, new Vector3(2.4f, 2.2f, 2.4f));
            GameObject surface = BuildKit.Model(bowl.transform, "Water", "BowlWater", Vector3.zero, 0f, m => m.Tube(Vector3.down * 0.02f, Vector3.up * 0.02f, 0.74f, 0.74f, 16, Glow(Hex("2F8FB5"), 0.2f), Glow(Hex("63BFD6"), 0.25f)));
            water = surface.transform;
            return bowl.transform;
        }

        /// <summary>용암을 부으면 켜지는 봉화대.</summary>
        public static Beacon Beacon(IslandSite site, Vector2 at, Color stone, Vector3 sensorCenter, Vector3 sensorSize, float distance, float pitch)
        {
            GameObject stand = site.Place("Beacon", at.x, at.y, 0f, m =>
            {
                m.Slab(Vector3.up * 0.1f, new Vector3(2.3f, 0.32f, 2.3f), 0f, Shade(stone, 0.75f), 1, 0.08f, 0.04f);
                m.Slab(Vector3.up * 0.38f, new Vector3(1.7f, 0.3f, 1.7f), 45f, Shade(stone, 0.9f), 2, 0.07f, 0.04f);
                for (int i = 0; i < 4; i++)
                {
                    float a = (i * 90f + 45f) * Mathf.Deg2Rad;
                    m.Tube(new Vector3(Mathf.Cos(a) * 0.55f, 0.5f, Mathf.Sin(a) * 0.55f), new Vector3(Mathf.Cos(a) * 0.86f, 1.75f, Mathf.Sin(a) * 0.86f), 0.13f, 0.1f, 6, Structures.Iron, Structures.Gold);
                }

                m.Tube(Vector3.up * 0.5f, Vector3.up * 1.1f, 0.34f, 0.26f, 8, Shade(stone, 0.7f), Shade(stone, 0.95f));
                m.Tube(Vector3.up * 1.1f, Vector3.up * 1.6f, 0.35f, 0.92f, 12, Structures.Iron, Structures.Gold);
                m.Blob(Vector3.up * 1.56f, new Vector3(0.78f, 0.14f, 0.78f), Hex("241F20"), Hex("3C3230"), 4, 0.2f, 2);
            });
            site.Block(stand, Vector3.up * 0.9f, new Vector3(1.5f, 1.8f, 1.5f));
            site.Trigger(stand.transform, "PourSensor", sensorCenter, sensorSize);
            GameObject flame = BuildKit.CreateFlame(stand.transform, Vector3.up * 1.6f, 1.7f);
            BuildKit.Model(flame.transform, "Embers", "BeaconEmbers", Vector3.zero, 0f, m => m.Blob(Vector3.zero, new Vector3(0.76f, 0.16f, 0.76f), Glow(Hex("D8401A"), 0.9f), Glow(Hex("FFB545"), 1f), 9, 0.2f, 3));
            flame.SetActive(false);
            ParticleSystem burst = BuildKit.CreateBurst(stand.transform, "Burst", new Color(1f, 0.5f, 0.14f, 1f), 60, 2.6f);
            burst.transform.localPosition = Vector3.up * 1.6f;
            var beacon = stand.AddComponent<Beacon>();
            BuildKit.SetFields(beacon, ("flame", flame), ("burst", burst));
            site.Scene(stand.transform, stand.transform.localPosition + Vector3.up * 1.2f, distance, pitch).name = "BeaconScene";
            return beacon;
        }

        public static Beacon Beacon(IslandSite site, Vector2 at, Color stone) =>
            Beacon(site, at, stone, Vector3.up * 1.5f, new Vector3(3f, 3.4f, 3f), 19f, 40f);

        /// <summary>
        /// 무거운 버튼 위에 매달린 모루. 밧줄은 도르래 두 개를 지나 화로에 묶여 있고, 화로에 용암을 부으면 끊어진다.
        /// 버튼에서 gate까지 바닥에 홈이 이어져 있다.
        /// </summary>
        public static void Anvil(IslandSite site, Vector2 button, Vector2 brazier, LiftGate gate, Color stone)
        {
            const float pulley = 4.2f, hang = 3.3f, side = -1.3f, knot = 1.02f, plateTop = 0.2f, sunk = 0.16f, anvilHeight = 1.12f;
            Color rope = Hex("B79A68"), dark = Hex("3A3C44"), light = Hex("6C707C");

            // 거북이가 올라가면 들썩이기만 하는 크고 두꺼운 쇠 버튼
            Transform plate = BuildKit.Child(site.Root, "HeavyPlate", site.Plan.OnGround(button));
            BuildKit.Model(plate, "Rim", site.MeshName("HeavyRim"), Vector3.zero, 0f, m => m.Tube(Vector3.down * 0.1f, Vector3.up * 0.07f, 1.5f, 1.42f, 8, Shade(stone, 0.6f), Shade(stone, 0.85f)));
            GameObject surface = BuildKit.Model(plate, "Surface", site.MeshName("HeavySurface"), Vector3.zero, 0f, m =>
            {
                m.Tube(Vector3.down * 0.15f, Vector3.up * plateTop, 1.14f, 1.06f, 8, dark, light);
                m.Tube(Vector3.up * plateTop, Vector3.up * (plateTop + 0.02f), 0.74f, 0.72f, 8, Structures.Gold, Structures.Gold);
            });
            BoxCollider disc = surface.AddComponent<BoxCollider>();
            disc.center = Vector3.up * 0.05f;
            disc.size = new Vector3(1.8f, 0.3f, 1.8f);
            var heavy = plate.gameObject.AddComponent<HeavyPlate>();
            BuildKit.SetFields(heavy, ("sensor", site.Trigger(plate, "Sensor", Vector3.up * 0.7f, new Vector3(1.9f, 1.2f, 1.9f))), ("surface", surface.transform), ("gate", gate));

            // 버튼에서 문까지 이어진 금빛 홈
            Vector3 start = plate.localPosition, end = gate.transform.localPosition;
            Vector2 from = new Vector2(start.x, start.z), to = new Vector2(end.x, end.z), way = (to - from).normalized;
            BuildKit.NoShadow(BuildKit.Model(site.Root, "GateGroove", site.MeshName("GateGroove"), Vector3.zero, 0f, m =>
            {
                float yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
                for (float d = 1.6f; d < Vector2.Distance(from, to) - 0.5f; d += 0.42f)
                {
                    Vector3 p = site.Plan.OnGround(from + way * d, 0.02f);
                    m.Slab(p, new Vector3(0.42f, 0.08f, 0.4f), yaw, Shade(stone, 0.6f), Mathf.RoundToInt(d * 9f), 0.02f, 0.02f);
                    m.Slab(p + Vector3.up * 0.03f, new Vector3(0.15f, 0.07f, 0.42f), yaw, Structures.Gold, 3, 0.01f, 0.01f);
                }
            }));

            // 버튼 뒤에 기둥을 세우고 팔을 앞으로 내민 기중기
            Transform crane = BuildKit.Child(site.Root, "AnvilCrane", plate.localPosition);
            GameObject frame = BuildKit.Model(crane, "Frame", site.MeshName("CraneFrame"), Vector3.zero, 0f, m =>
            {
                m.Slab(new Vector3(0f, 0.15f, 1.7f), new Vector3(1.1f, 0.5f, 1f), 0f, Shade(stone, 0.8f), 2, 0.08f, 0.05f);
                m.Slab(new Vector3(0f, pulley * 0.5f + 0.2f, 1.7f), new Vector3(0.38f, pulley + 0.5f, 0.38f), 0f, Structures.Wood, 4, 0.04f, 0.02f);
                m.Slab(new Vector3(0f, pulley + 0.32f, 0.75f), new Vector3(0.3f, 0.3f, 2.4f), 0f, Structures.WoodLight, 6, 0.04f, 0.02f);
                m.Slab(new Vector3(side * 0.5f, pulley + 0.3f, 0f), new Vector3(-side + 0.7f, 0.24f, 0.26f), 0f, Structures.WoodLight, 7, 0.04f, 0.02f);
                m.Tube(new Vector3(0f, pulley - 0.9f, 1.6f), new Vector3(0f, pulley + 0.2f, 0.6f), 0.1f, 0.1f, 6, Structures.Wood, Structures.WoodLight);
                foreach (float x in new[] { 0f, side }) m.Tube(new Vector3(x, pulley + 0.02f, -0.12f), new Vector3(x, pulley + 0.02f, 0.12f), 0.19f, 0.19f, 10, Structures.Iron, Structures.Gold);
                // 두 도르래 사이를 건너는 밧줄
                m.Tube(new Vector3(0f, pulley + 0.2f, 0f), new Vector3(side, pulley + 0.2f, 0f), 0.05f, 0.05f, 6, rope, rope);
            });
            site.Block(frame, new Vector3(0f, 2f, 1.7f), new Vector3(0.9f, 4f, 0.9f));

            GameObject anvil = BuildKit.Model(crane, "Anvil", site.MeshName("Anvil"), Vector3.up * hang, 0f, m =>
            {
                m.Tube(new Vector3(-0.12f, -0.1f, 0f), new Vector3(0.12f, -0.1f, 0f), 0.1f, 0.1f, 8, Structures.Gold, Structures.Gold);
                m.Slab(new Vector3(0f, -0.38f, 0f), new Vector3(1.15f, 0.4f, 0.62f), 0f, light, 1, 0.06f, 0.03f);
                m.Tube(new Vector3(0.5f, -0.33f, 0f), new Vector3(1.05f, -0.24f, 0f), 0.24f, 0.05f, 8, light, light);
                m.Slab(new Vector3(0f, -0.74f, 0f), new Vector3(0.56f, 0.42f, 0.42f), 0f, dark, 2, 0.05f, 0.03f);
                m.Slab(new Vector3(0f, -anvilHeight + 0.11f, 0f), new Vector3(0.98f, 0.22f, 0.74f), 0f, dark, 3, 0.05f, 0.03f);
                for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(0f, -0.02f, 0f), new Vector3(s * 0.4f, -0.2f, 0f), 0.045f, 0.045f, 6, rope, rope);
            });
            BoxCollider body = anvil.AddComponent<BoxCollider>();
            body.center = Vector3.down * 0.65f;
            body.size = new Vector3(1.1f, 0.9f, 0.66f);
            Transform rest = BuildKit.Child(crane, "AnvilRest", Vector3.up * (plateTop - sunk + anvilHeight));

            Transform HangRope(string name, Vector3 top, float length) =>
                BuildKit.Model(crane, name, site.MeshName(name), top, 0f, m => m.Tube(Vector3.zero, Vector3.down * length, 0.05f, 0.05f, 6, rope, Shade(rope, 0.85f))).transform;

            Transform hangingRope = HangRope("HangingRope", Vector3.up * pulley, pulley - hang);
            var corner = new Vector3(side, pulley, 0f);
            Vector3 tie = site.Plan.OnGround(brazier, knot) - crane.localPosition;
            Transform tiedRope = HangRope("TiedRope", corner, Vector3.Distance(corner, tie));
            tiedRope.localRotation = Quaternion.FromToRotation(Vector3.down, tie - corner);

            // 밧줄이 가운데 쇠고리에 묶인 화로. 불이 붙으면 꺼지지 않아 용암을 다시 떠 갈 수 있다
            GameObject bowl = site.Place("RopeBrazier", brazier.x, brazier.y, 0f, m =>
            {
                m.Slab(Vector3.up * 0.1f, new Vector3(1.5f, 0.3f, 1.5f), 0f, Shade(stone, 0.75f), 1, 0.08f, 0.04f);
                m.Tube(Vector3.up * 0.2f, Vector3.up * 0.5f, 0.3f, 0.3f, 8, Structures.Iron, Structures.Iron);
                m.Tube(Vector3.up * 0.5f, Vector3.up * 0.85f, 0.4f, 0.78f, 12, Structures.Iron, Structures.Gold);
                m.Blob(Vector3.up * 0.82f, new Vector3(0.66f, 0.1f, 0.66f), Hex("241F20"), Hex("3C3230"), 4, 0.2f, 2);
                m.Tube(Vector3.up * 0.8f, Vector3.up * knot, 0.09f, 0.09f, 8, Structures.Iron, Structures.Iron);
                m.Tube(Vector3.up * (knot - 0.12f), Vector3.up * (knot + 0.04f), 0.15f, 0.15f, 8, rope, rope);
            });
            site.Block(bowl, Vector3.up * 0.5f, new Vector3(1.4f, 1f, 1.4f));
            site.Trigger(bowl.transform, "PourSensor", Vector3.up * 1.2f, new Vector3(2.4f, 2.4f, 2.4f));
            GameObject flame = BuildKit.CreateFlame(bowl.transform, Vector3.up * 0.85f, 1.2f);
            flame.SetActive(false);
            Cutscene scene = site.Scene(site.Root, new Vector3((button.x + to.x) * 0.5f - 1.4f, crane.localPosition.y + 1.4f, button.y + 0.8f), 23f, 40f);
            scene.name = "AnvilScene";
            BuildKit.SetFields(bowl.AddComponent<HangingAnvil>(), ("anvil", anvil.transform), ("rest", rest), ("hangingRope", hangingRope), ("tiedRope", tiedRope), ("flame", flame), ("dust", site.Dust(plate, Vector3.up * 0.3f, 2.6f)), ("plate", heavy), ("cutscene", scene));
        }

        /// <summary>거북이나 항아리가 올라가 있는 동안만 문을 여는 버튼.</summary>
        public static void Button(IslandSite site, Vector3 position, LiftGate gate, Vector3 doorwaySize, Vector3 roomCenter, Vector3 roomSize)
        {
            Transform holder = BuildKit.Child(site.Root, "Button", position);
            GameObject plate = BuildKit.Model(holder, "Plate", site.MeshName("Plate"), Vector3.zero, 0f, m =>
            {
                m.Tube(Vector3.down * 0.1f, Vector3.up * 0.1f, 1.2f, 1.12f, 8, Hex("6A6672"), Structures.Gold);
                m.Tube(Vector3.up * 0.1f, Vector3.up * 0.125f, 0.72f, 0.7f, 8, Structures.StoneDark, Structures.Stone);
            });
            var disc = plate.AddComponent<BoxCollider>();
            disc.size = new Vector3(1.7f, 0.2f, 1.7f);
            BoxCollider sensor = site.Trigger(holder, "Sensor", new Vector3(0f, 0.6f, 0f), new Vector3(2.8f, 1.3f, 2.8f));
            BoxCollider doorway = site.Trigger(gate.transform, "Doorway", Vector3.up * 1.4f, doorwaySize);
            BoxCollider room = site.Trigger(gate.transform, "Room", roomCenter, roomSize);
            BuildKit.SetFields(holder.gameObject.AddComponent<PressurePlate>(), ("sensor", sensor), ("doorway", doorway), ("room", room), ("plate", plate.transform), ("gate", gate));
        }
    }
}
