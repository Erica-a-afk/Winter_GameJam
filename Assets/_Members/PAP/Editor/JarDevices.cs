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
        // 과녁에는 빨강, 검정, 하양만 쓴다. 사진 재질의 색이 섞이지 않게 무늬 없는 재질로 칠한다
        public static readonly Color Red = Glow(Hex("C2161B"), 0.06f), Black = Glow(Hex("161616"), 0.06f), White = Glow(Hex("F0F0F0"), 0.06f);
        // 과녁의 띠. 바깥에서부터 안쪽 순서
        private static readonly Color[] TargetRings = { Red, White, Red, White, Red };

        /// <summary>
        /// 나무 다리 위에 선 커다란 과녁. 살짝 위를 보고 있어 내려다보는 화면에서도 둥근 면이 다 보인다. 맞으면 빙글빙글 돈다.
        /// 어디를 맞혀도 되게 감지 상자는 다리 밑까지 내려온다.
        /// </summary>
        public static Transform StandingWheel(IslandSite site, Vector2 at, out Transform blades)
        {
            const float tilt = 22f;
            var head = new Vector3(0f, 2.25f, 0f);
            GameObject stand = site.Place("StandingWheel", at.x, at.y, 0f, m =>
            {
                m.Slab(Vector3.up * 0.1f, new Vector3(1.1f, 0.34f, 1.1f), 0f, Black, 1, 0.07f, 0.04f);
                m.Slab(Vector3.up * 0.34f, new Vector3(0.74f, 0.2f, 0.74f), 45f, White, 2, 0.05f, 0.03f);
                // 뒤로 버틴 세 다리와 굴대
                for (int s = -1; s <= 1; s += 2) m.Timber(new Vector3(s * 0.62f, 0f, -0.1f), head + new Vector3(s * 0.1f, 0f, 0.26f), 0.16f, 0.14f, Black, 3 + s);
                m.Timber(new Vector3(0f, 0f, 0.95f), head + Vector3.forward * 0.34f, 0.16f, 0.14f, Black, 6);
                m.Timber(new Vector3(-0.46f, 0.72f, 0.02f), new Vector3(0.46f, 0.72f, 0.02f), 0.12f, 0.1f, Black, 7);
                m.Tube(head + Vector3.forward * 0.4f, head + Vector3.back * 0.06f, 0.1f, 0.1f, 8, Black, Black);
            });
            GameObject board = BuildKit.Model(stand.transform, "Target", site.MeshName("TargetBoard"), head + Vector3.back * 0.14f, 0f, m =>
            {
                const float radius = 1.42f;
                m.Tube(Vector3.forward * 0.1f, Vector3.back * 0.06f, radius + 0.05f, radius + 0.05f, 28, Black, Black);
                for (int i = 0; i < TargetRings.Length; i++)
                    m.Tube(Vector3.zero, Vector3.back * (0.08f + i * 0.012f), radius * (1f - i * 0.2f), radius * (1f - i * 0.2f), 28, TargetRings[i], TargetRings[i]);

                // 널빤지를 잇댄 틈. 돌 때 도는 것이 보인다
                for (int i = -2; i <= 2; i++)
                {
                    float x = i * 0.5f + 0.06f, reach = Mathf.Sqrt(radius * radius - x * x) * 0.97f;
                    m.Slab(new Vector3(x, 0f, -0.128f), new Vector3(0.022f, reach * 2f, 0.03f), 0f, Black, i + 5, 0.004f, 0f);
                }

                // 둘레를 조인 쇠테의 못
                for (int i = 0; i < 12; i++)
                {
                    float a = i * Mathf.PI / 6f;
                    m.Blob(new Vector3(Mathf.Cos(a) * (radius - 0.1f), Mathf.Sin(a) * (radius - 0.1f), -0.09f), Vector3.one * 0.045f, Black, Black, i, 0f, 1);
                }
            });
            board.transform.localRotation = Quaternion.Euler(tilt, 0f, 0f);
            blades = board.transform;
            site.Block(stand, Vector3.up * 1.8f, new Vector3(2.3f, 3.6f, 1.4f));
            return stand.transform;
        }

        /// <summary>stand에 선 과녁을 항아리로 맞히면 at의 돌우물에서 바람이 솟아 landing이 있는 zone까지 띄운다.</summary>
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
                // 과녁에서 우물까지 이어진 쇠관
                m.Tube(pipe * 1.8f + Vector3.up * 0.08f, foot - pipe * 0.4f + Vector3.up * 0.08f, 0.13f, 0.13f, 8, Black, Black);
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

            // 우물이 아니라 서 있는 과녁을 맞혀야 돈다
            var pinwheel = StandingWheel(site, stand, out Transform blades).gameObject.AddComponent<Pinwheel>();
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

        /// <summary>한 번 밟으면 문이 열린 채로 남는 버튼.</summary>
        public static void Button(IslandSite site, Vector3 position, LiftGate gate)
        {
            Transform holder = BuildKit.Child(site.Root, "Button", position);
            Transform plate = Plate(site, holder);
            BoxCollider sensor = site.Trigger(holder, "Sensor", new Vector3(0f, 0.6f, 0f), new Vector3(2.8f, 1.3f, 2.8f));
            BuildKit.SetFields(holder.gameObject.AddComponent<PressurePlate>(), ("sensor", sensor), ("plate", plate), ("gate", gate));
        }

        /// <summary>밟으면 눌리는 여덟모 돌판.</summary>
        public static Transform Plate(IslandSite site, Transform holder)
        {
            GameObject plate = BuildKit.Model(holder, "Plate", site.MeshName("Plate"), Vector3.zero, 0f, m =>
            {
                m.Tube(Vector3.down * 0.1f, Vector3.up * 0.1f, 1.2f, 1.12f, 8, Hex("6A6672"), Structures.Gold);
                m.Tube(Vector3.up * 0.1f, Vector3.up * 0.125f, 0.72f, 0.7f, 8, Structures.StoneDark, Structures.Stone);
            });
            plate.AddComponent<BoxCollider>().size = new Vector3(1.7f, 0.2f, 1.7f);
            return plate.transform;
        }

        /// <summary>바람 구멍 위로 부풀어 오른 채 구멍을 막은 용암. 얼음 수레가 용암 줄기를 끊으면 식고, 항아리로 깨면 뚫린다.</summary>
        public static VentPlug SealVent(IslandSite site, Vector2 at)
        {
            const float radius = 1.72f, height = 0.95f;
            Transform holder = BuildKit.Child(site.Root, "VentPlug", site.Plan.OnGround(at));
            float Swell(float reach) => height * Mathf.Sqrt(Mathf.Max(0f, 1f - reach * reach / (radius * radius)));

            GameObject lava = BuildKit.Model(holder, "Lava", site.MeshName("VentLava"), Vector3.zero, 0f, m =>
            {
                var profile = new Vector2[9];
                for (int i = 0; i < profile.Length; i++)
                {
                    float reach = radius * (1f - i / (profile.Length - 1f) * 0.995f);
                    profile[i] = new Vector2(reach, 0.04f + Swell(reach) * 0.92f);
                }

                m.Turned(Vector3.zero, Vector3.up, Color.white, 28, profile);
            });
            lava.GetComponent<Renderer>().sharedMaterial = BuildKit.BowlLava;
            BuildKit.NoShadow(lava);
            var body = lava.AddComponent<MeshCollider>();
            body.sharedMesh = lava.GetComponent<MeshFilter>().sharedMesh;
            body.convex = true;

            // 굳은 껍질. 두 겹으로 둘러 얹힌 검은 돌판 사이로 식은 용암이 비친다
            Transform crust = BuildKit.Child(holder, "Crust", Vector3.zero);
            var pieces = new List<Object>();
            (int count, float reach, float size)[] rings = { (1, 0f, 0.5f), (6, 0.78f, 0.47f), (10, 1.42f, 0.46f) };
            foreach ((int count, float reach, float size) in rings)
                for (int i = 0; i < count; i++)
                {
                    float angle = (i + reach * 0.4f) * Mathf.PI * 2f / count;
                    var spot = new Vector3(Mathf.Cos(angle) * reach, Swell(reach) * 0.93f, Mathf.Sin(angle) * reach);
                    int seed = 700 + pieces.Count;
                    GameObject piece = BuildKit.Model(crust, "Piece", site.MeshName("VentCrust"), spot, 0f, m =>
                        m.Rock(Vector3.zero, new Vector3(size, 0.17f, size * 0.92f), Shade(Hex("37323A"), 0.85f + seed % 4 * 0.1f), seed, 13, angle * Mathf.Rad2Deg, 2));
                    // 둥근 겉면을 따라 바깥으로 기울인다
                    piece.transform.localRotation = Quaternion.FromToRotation(Vector3.up, new Vector3(spot.x, 1.1f, spot.z));
                    pieces.Add(piece.transform);
                }

            BoxCollider shell = site.Block(crust.gameObject, Vector3.up * height * 0.5f, new Vector3(radius * 1.7f, height, radius * 1.7f), 0f, true);
            Rubble rubble = site.FinishRubble(crust, pieces, shell);
            crust.gameObject.SetActive(false);

            BoxCollider gap = site.TurtleBlock(holder, Vector3.up, new Vector3(radius * 2f, 2.4f, radius * 2f));
            ParticleSystem leak = BuildKit.CreateBurst(holder, "Leak", new Color(0.8f, 0.78f, 0.76f, 0.3f), 26, 1.2f);
            leak.transform.localPosition = Vector3.up * height;
            Cutscene scene = site.Scene(site.Root, holder.localPosition, 13f, 46f);
            scene.name = "VentScene";
            var plug = holder.gameObject.AddComponent<VentPlug>();
            BuildKit.SetFields(plug, ("lava", lava.GetComponent<Renderer>()), ("lavaBody", body), ("crust", rubble), ("gapBlocker", gap), ("steam", site.Dust(holder, Vector3.up * 0.8f, 2.6f)), ("leak", leak), ("cutscene", scene));
            return plug;
        }
    }
}
