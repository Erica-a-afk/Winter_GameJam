using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;
using Object = UnityEngine.Object;

namespace PAP.EditorTools
{
    /// <summary>
    /// 밧줄을 태우면 무거운 것이 버튼으로 떨어지는 기중기. 화산에서는 막힌 용암 물길을 터뜨려 밧줄이 타는 것을 배우고,
    /// 강에서는 항아리에 담아 온 용암으로 직접 태운다. 두 곳의 생김새가 같아서 서로를 떠올리게 한다.
    /// </summary>
    public static class HangingWeights
    {
        private const float PulleyHeight = 4.05f;
        private const float PulleyRadius = 0.27f;
        private const float Hang = 3.2f;
        // 화로 쪽 도르래가 버튼 한가운데에서 떨어진 거리
        private const float Side = -1.35f;
        private const float PostZ = 1.75f;
        private const float RopeRadius = 0.052f;
        private const float KnotHeight = 1.06f;
        private const float PlateTop = 0.2f;
        private const float Sunk = 0.16f;
        /// <summary>매단 고리에서 물건 바닥까지의 길이</summary>
        private const float WeightHeight = 1.42f;

        private static readonly Color RopeColor = Hex("B79A68"), Steel = Hex("6C707C"), DarkSteel = Hex("3A3C44"), Oak = Hex("765640"), OakLight = Hex("94764A"), Brass = Hex("D2A24A");

        /// <summary>강의 모루. 화로에 용암을 부으면 떨어진다.</summary>
        public static void Anvil(IslandSite site, Vector2 button, Vector2 brazier, LiftGate gate, Color stone)
        {
            HangingAnvil hanger = Create(site, button, brazier, gate, stone, AnvilShape, out Transform bowl);
            site.Trigger(bowl, "PourSensor", Vector3.up * 1.2f, new Vector3(2.4f, 2.4f, 2.4f));
            FindShot(site, hanger, button, gate, 0f);
        }

        /// <summary>
        /// 화산의 돌덩이. 화로에서 마개 바위까지 돌 물길이 이어져 있고, 마개를 깨면 고여 있던 용암이 흘러와 밧줄을 태운다.
        /// source는 용암이 고인 돌못의 한가운데.
        /// </summary>
        public static void LavaLesson(IslandSite site, Vector2 button, Vector2 brazier, Vector2 source, LiftGate gate, Color stone)
        {
            HangingAnvil hanger = Create(site, button, brazier, gate, stone, BasaltShape, out Transform bowl);
            LavaPlug plug = Reservoir(site, brazier, source, bowl, stone);
            BuildKit.SetFields(plug, ("hanger", hanger));
            BuildKit.SetFields(hanger, ("plug", plug));
            FindShot(site, hanger, button, gate, 1.2f);
        }

        private static void FindShot(IslandSite site, HangingAnvil hanger, Vector2 button, LiftGate gate, float north)
        {
            Vector3 door = gate.transform.localPosition;
            Cutscene scene = site.Scene(site.Root, new Vector3((button.x + door.x) * 0.5f - 1.2f, door.y + 1.4f, (button.y + door.z) * 0.5f + 2f + north), 25f + north * 2f, 42f);
            scene.name = "AnvilScene";
            BuildKit.SetFields(hanger, ("cutscene", scene));
        }

        private static HangingAnvil Create(IslandSite site, Vector2 button, Vector2 brazier, LiftGate gate, Color stone, Action<LowPolyMesh> weight, out Transform bowlRoot)
        {
            Transform plate = BuildKit.Child(site.Root, "HeavyPlate", site.Plan.OnGround(button));
            HeavyPlate heavy = Plate(site, plate, gate, stone);
            Groove(site, plate.localPosition, gate.transform.localPosition, stone);

            Transform crane = BuildKit.Child(site.Root, "AnvilCrane", plate.localPosition);
            GameObject frame = BuildKit.Model(crane, "Frame", site.MeshName("CraneFrame"), Vector3.zero, 0f, m => Frame(m, stone));
            site.Block(frame, new Vector3(0f, 2f, PostZ), new Vector3(1.3f, 4f, 1f));

            GameObject load = BuildKit.Model(crane, "Anvil", site.MeshName("Weight"), Vector3.up * Hang, 0f, weight);
            BoxCollider body = load.AddComponent<BoxCollider>();
            body.center = Vector3.down * 0.95f;
            body.size = new Vector3(1.2f, 0.9f, 0.7f);
            Transform rest = BuildKit.Child(crane, "AnvilRest", Vector3.up * (PlateTop - Sunk + WeightHeight));

            // 도르래 바퀴의 바깥쪽 홈을 타고 내려오는 밧줄. 원점이 도르래 쪽 끝이고 아래로 뻗는다
            Transform HangRope(string name, Vector3 top, float length) =>
                BuildKit.Model(crane, name, site.MeshName(name), top, 0f, m => m.Rope(Vector3.zero, Vector3.down * length, RopeRadius, RopeColor)).transform;

            Transform hanging = HangRope("HangingRope", Vector3.up * PulleyHeight, PulleyHeight - Hang);
            var corner = new Vector3(Side - PulleyRadius * 0.74f, PulleyHeight, 0f);
            Vector3 tie = site.Plan.OnGround(brazier, KnotHeight) - crane.localPosition;
            Transform tied = HangRope("TiedRope", corner, Vector3.Distance(corner, tie));
            tied.localRotation = Quaternion.FromToRotation(Vector3.down, tie - corner);

            // 밧줄이 가운데 쇠기둥에 묶인 화로. 불이 붙으면 꺼지지 않아 용암을 다시 떠 갈 수 있다
            GameObject bowl = site.Place("RopeBrazier", brazier.x, brazier.y, 0f, m => Brazier(m, stone));
            site.Block(bowl, Vector3.up * 0.5f, new Vector3(1.5f, 1f, 1.5f));
            GameObject flame = BuildKit.CreateFlame(bowl.transform, Vector3.up * 0.8f, 1.2f);
            flame.SetActive(false);
            bowlRoot = bowl.transform;

            var hanger = bowl.AddComponent<HangingAnvil>();
            BuildKit.SetFields(hanger, ("anvil", load.transform), ("rest", rest), ("hangingRope", hanging), ("tiedRope", tied), ("flame", flame), ("dust", site.Dust(plate, Vector3.up * 0.3f, 2.6f)), ("plate", heavy));
            return hanger;
        }

        // 거북이가 올라가면 들썩이기만 하는, 돌테에 박힌 두꺼운 쇠판
        private static HeavyPlate Plate(IslandSite site, Transform plate, LiftGate gate, Color stone)
        {
            BuildKit.Model(plate, "Rim", site.MeshName("HeavyRim"), Vector3.zero, 0f, m =>
            {
                m.Tube(Vector3.down * 0.2f, Vector3.up * 0.01f, 1.4f, 1.4f, 16, Shade(stone, 0.4f), Shade(stone, 0.4f));
                for (int i = 0; i < 12; i++)
                {
                    float angle = i * 30f;
                    Vector3 way = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                    m.Slab(way * 1.36f + Vector3.down * 0.02f, new Vector3(0.7f, 0.2f, 0.36f), angle, Shade(stone, 0.82f + i * 5 % 4 * 0.07f), i + 3, 0.035f, 0.02f);
                }
            });
            GameObject surface = BuildKit.Model(plate, "Surface", site.MeshName("HeavySurface"), Vector3.zero, 0f, m =>
            {
                m.Turned(Vector3.zero, Vector3.up, DarkSteel, 36, new Vector2(1.12f, -0.15f), new Vector2(1.12f, PlateTop - 0.05f), new Vector2(1.07f, PlateTop), new Vector2(0.92f, PlateTop), new Vector2(0.9f, PlateTop - 0.025f), new Vector2(0f, PlateTop - 0.025f));
                // 닳아서 반들거리는 가운데 판과 놋쇠 테
                m.Turned(Vector3.zero, Vector3.up, Steel, 36, new Vector2(0.7f, PlateTop - 0.03f), new Vector2(0.68f, PlateTop + 0.012f), new Vector2(0f, PlateTop + 0.018f));
                m.Turned(Vector3.zero, Vector3.up, Brass, 36, new Vector2(0.8f, PlateTop - 0.03f), new Vector2(0.79f, PlateTop + 0.006f), new Vector2(0.72f, PlateTop + 0.006f), new Vector2(0.71f, PlateTop - 0.03f));
                for (int i = 0; i < 12; i++)
                {
                    float a = i * Mathf.PI / 6f + 0.26f;
                    m.Rivet(new Vector3(Mathf.Cos(a) * 1f, PlateTop, Mathf.Sin(a) * 1f), Vector3.up, 0.045f, Steel);
                }
            });
            BoxCollider disc = surface.AddComponent<BoxCollider>();
            disc.center = Vector3.up * 0.05f;
            disc.size = new Vector3(1.8f, 0.3f, 1.8f);
            var heavy = plate.gameObject.AddComponent<HeavyPlate>();
            BuildKit.SetFields(heavy, ("sensor", site.Trigger(plate, "Sensor", Vector3.up * 0.7f, new Vector3(1.9f, 1.2f, 1.9f))), ("surface", surface.transform), ("gate", gate));
            return heavy;
        }

        // 버튼에서 문까지 돌에 박아 넣은 놋쇠 막대
        public static void Groove(IslandSite site, Vector3 start, Vector3 end, Color stone)
        {
            Vector2 from = new Vector2(start.x, start.z), to = new Vector2(end.x, end.z), way = (to - from).normalized;
            BuildKit.NoShadow(BuildKit.Model(site.Root, "GateGroove", site.MeshName("GateGroove"), Vector3.zero, 0f, m =>
            {
                float yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
                for (float d = 1.72f; d < Vector2.Distance(from, to) - 0.5f; d += 0.5f)
                {
                    Vector3 p = site.Plan.OnGround(from + way * d, 0.015f);
                    m.Slab(p, new Vector3(0.46f, 0.1f, 0.48f), yaw, Shade(stone, 0.72f + Mathf.Repeat(d * 0.37f, 0.2f)), Mathf.RoundToInt(d * 9f), 0.02f, 0.02f);
                    m.Slab(p + Vector3.up * 0.03f, new Vector3(0.1f, 0.07f, 0.5f), yaw, Brass, 3, 0.012f, 0.004f);
                }
            }));
        }

        // 버티는 기둥 하나에 가새를 댄 기중기. 팔 끝 도르래 둘을 밧줄이 넘어간다
        private static void Frame(LowPolyMesh m, Color stone)
        {
            // 막돌을 쌓은 받침
            for (int row = 0; row < 2; row++)
                for (int i = 0; i < 4; i++)
                {
                    float x = i % 2 == 0 ? -0.36f : 0.36f, z = i < 2 ? -0.3f : 0.3f;
                    m.Slab(new Vector3(x * (1f - row * 0.2f), row * 0.28f, PostZ + z * (1f - row * 0.2f)), new Vector3(0.74f - row * 0.14f, 0.3f, 0.62f - row * 0.12f), row * 90f, Shade(stone, 0.8f + (i * 3 + row) % 4 * 0.08f), i + row * 7, 0.05f, 0.04f);
                }

            float beam = PulleyHeight + 0.62f;
            Vector3 foot = new Vector3(0f, 0.2f, PostZ), head = new Vector3(0f, beam + 0.42f, PostZ);
            m.Timber(foot, head, 0.36f, 0.36f, Oak, 4);
            // 앞으로 뻗은 팔과, 그 끝에 걸친 가로대
            m.Timber(new Vector3(0f, beam, PostZ + 0.55f), new Vector3(0f, beam, -0.42f), 0.27f, 0.3f, OakLight, 6);
            m.Timber(new Vector3(0.45f, beam - 0.02f, 0f), new Vector3(Side - 0.4f, beam - 0.02f, 0f), 0.24f, 0.24f, Oak, 7);
            m.Timber(new Vector3(0f, beam - 1.35f, PostZ - 0.1f), new Vector3(0f, beam - 0.1f, 0.42f), 0.17f, 0.2f, Oak, 8);
            for (int s = -1; s <= 1; s += 2) m.Timber(new Vector3(s * 0.62f, 0.3f, PostZ + 0.05f), new Vector3(s * 0.12f, 1.75f, PostZ), 0.17f, 0.17f, OakLight, 9 + s);

            // 이음매를 조인 쇠띠
            m.Strap(new Vector3(0f, 1.7f, PostZ), Vector3.up, Vector3.right, new Vector2(0.19f, 0.19f), 0.11f, DarkSteel);
            m.Strap(new Vector3(0f, beam - 1.3f, PostZ), Vector3.up, Vector3.right, new Vector2(0.19f, 0.19f), 0.11f, DarkSteel);
            m.Strap(new Vector3(0f, beam - 0.24f, PostZ), Vector3.up, Vector3.right, new Vector2(0.19f, 0.19f), 0.1f, DarkSteel);
            m.Strap(new Vector3(0f, beam, 0.3f), Vector3.forward, Vector3.right, new Vector2(0.145f, 0.16f), 0.1f, DarkSteel);
            m.Strap(new Vector3(0f, beam, -0.32f), Vector3.forward, Vector3.right, new Vector2(0.145f, 0.16f), 0.08f, DarkSteel);
            m.Strap(new Vector3(Side - 0.3f, beam - 0.02f, 0f), Vector3.right, Vector3.forward, new Vector2(0.13f, 0.13f), 0.08f, DarkSteel);

            // 매단 밧줄이 바퀴 옆면이 아니라 홈에서 떨어지도록 바퀴를 홈만큼 밀어 놓는다
            const float groove = PulleyRadius * 0.74f;
            m.Pulley(new Vector3(-groove, PulleyHeight, 0f), PulleyRadius, 0.46f, OakLight, DarkSteel);
            m.Pulley(new Vector3(Side, PulleyHeight, 0f), PulleyRadius, 0.46f, OakLight, DarkSteel);
            // 바퀴 위를 타고 넘어 두 도르래 사이를 건너는 밧줄
            var over = new List<Vector3>();
            for (int i = 0; i <= 6; i++) over.Add(new Vector3(-groove + Mathf.Cos(i * 15f * Mathf.Deg2Rad) * groove, PulleyHeight + Mathf.Sin(i * 15f * Mathf.Deg2Rad) * groove, 0f));
            for (int i = 0; i <= 6; i++) over.Add(new Vector3(Side - Mathf.Sin(i * 15f * Mathf.Deg2Rad) * groove, PulleyHeight + Mathf.Cos(i * 15f * Mathf.Deg2Rad) * groove, 0f));
            for (int i = 0; i < over.Count - 1; i++) m.Rope(over[i], over[i + 1], RopeRadius, RopeColor);
        }

        // 고리와 거기서 갈라진 밧줄. 짐을 두 군데 감아 매단다
        private static void Sling(LowPolyMesh m, float reach, float top)
        {
            var ring = new List<Vector3>();
            for (int i = 0; i <= 18; i++) ring.Add(new Vector3(Mathf.Sin(i * Mathf.PI / 9f) * 0.1f, -0.1f + Mathf.Cos(i * Mathf.PI / 9f) * 0.1f, 0f));
            m.Bar(ring, _ => 0.024f, Steel, 8);
            m.Coil(new Vector3(0f, 0.09f, 0f), Vector3.up, 0.05f, 0.03f, 4, RopeColor);
            for (int s = -1; s <= 1; s += 2)
                for (int z = -1; z <= 1; z += 2) m.Rope(new Vector3(0f, -0.18f, 0f), new Vector3(s * reach, top, z * 0.2f), 0.034f, RopeColor);
        }

        // 뿔과 꼬리, 잘록한 허리, 벌어진 발이 있는 대장간 모루. 뿔은 +x
        private static void AnvilShape(LowPolyMesh m)
        {
            const float face = -0.5f, foot = -WeightHeight;
            Sling(m, 0.27f, face + 0.02f);
            Vector3[] Section(float y, float x, float z, float corner) => Rounded(new Vector3(0f, y, 0f), Vector3.right * x, Vector3.forward * z, corner);
            Vector3[] Rounded(Vector3 center, Vector3 right, Vector3 up, float corner) => Shapes.Rounded(center, right, up, corner);
            m.Loft(new[]
            {
                Section(foot, 0.5f, 0.34f, 0.05f), Section(foot + 0.11f, 0.5f, 0.34f, 0.05f), Section(foot + 0.15f, 0.47f, 0.31f, 0.06f), Section(foot + 0.22f, 0.36f, 0.24f, 0.08f),
                Section(foot + 0.31f, 0.27f, 0.185f, 0.09f), Section(foot + 0.42f, 0.25f, 0.17f, 0.09f), Section(foot + 0.52f, 0.31f, 0.19f, 0.08f), Section(foot + 0.6f, 0.42f, 0.22f, 0.05f), Section(foot + 0.66f, 0.47f, 0.225f, 0.03f), Section(face - 0.035f, 0.47f, 0.225f, 0.025f)
            }, DarkSteel);
            // 두드려서 반들반들한 윗면
            m.Loft(new[] { Section(face - 0.035f, 0.472f, 0.228f, 0.02f), Section(face - 0.008f, 0.472f, 0.228f, 0.02f), Section(face, 0.462f, 0.218f, 0.02f) }, Shade(Steel, 1.25f));
            // 위로 살짝 들린 뿔
            var horn = new List<Vector3[]>();
            for (int i = 0; i <= 9; i++)
            {
                float t = i / 9f, r = Mathf.Lerp(0.185f, 0.018f, Mathf.Pow(t, 1.35f));
                horn.Add(Rounded(new Vector3(0.44f + t * 0.66f, face - 0.09f - r * 0.92f + t * t * 0.07f, 0f), Vector3.forward * r, Vector3.up * r, r * 0.95f));
            }

            m.Loft(horn, Steel);
            // 아래가 비스듬히 깎인 꼬리와 거기 뚫린 네모 구멍
            m.Loft(new[]
            {
                Rounded(new Vector3(-0.42f, face - 0.16f, 0f), Vector3.forward * 0.225f, Vector3.up * 0.15f, 0.025f), Rounded(new Vector3(-0.62f, face - 0.1f, 0f), Vector3.forward * 0.2f, Vector3.up * 0.095f, 0.025f), Rounded(new Vector3(-0.8f, face - 0.08f, 0f), Vector3.forward * 0.18f, Vector3.up * 0.075f, 0.025f)
            }, Steel);
            m.Loft(new[] { Rounded(new Vector3(-0.6f, face - 0.02f, 0f), Vector3.right * 0.045f, Vector3.forward * 0.045f, 0.01f), Rounded(new Vector3(-0.6f, face - 0.003f, 0f), Vector3.right * 0.045f, Vector3.forward * 0.045f, 0.01f) }, Hex("0B0B0D"));
            for (int s = -1; s <= 1; s += 2) Girdle(m, s * 0.27f, face, -0.86f, 0.235f);
        }

        // 짐을 한 바퀴 감은 밧줄
        private static void Girdle(LowPolyMesh m, float x, float top, float bottom, float half)
        {
            var corners = new[] { new Vector3(x, top + 0.03f, -half * 0.8f), new Vector3(x, top - 0.02f, -half - 0.03f), new Vector3(x, bottom + 0.06f, -half - 0.03f), new Vector3(x, bottom - 0.02f, -half * 0.7f), new Vector3(x, bottom - 0.02f, half * 0.7f), new Vector3(x, bottom + 0.06f, half + 0.03f), new Vector3(x, top - 0.02f, half + 0.03f), new Vector3(x, top + 0.03f, half * 0.8f) };
            for (int i = 0; i < corners.Length; i++) m.Rope(corners[i], corners[(i + 1) % corners.Length], 0.036f, RopeColor);
        }

        // 쇠띠를 두른 여섯모 현무암 기둥 토막
        private static void BasaltShape(LowPolyMesh m)
        {
            const float top = -0.48f;
            Color basalt = Hex("5A5260");
            Sling(m, 0.34f, top);
            var rings = new List<Vector3[]>();
            float[] sizes = { 0.52f, 0.56f, 0.55f, 0.57f, 0.55f, 0.5f }, heights = { -WeightHeight, -WeightHeight + 0.05f, -1.15f, -0.85f, top - 0.05f, top };
            for (int r = 0; r < sizes.Length; r++)
            {
                var ring = new Vector3[6];
                for (int i = 0; i < 6; i++) ring[i] = new Vector3(Mathf.Cos(i * Mathf.PI / 3f) * sizes[r], heights[r] + (i * 5 % 3 - 1) * 0.012f, Mathf.Sin(i * Mathf.PI / 3f) * sizes[r]);
                rings.Add(ring);
            }

            m.Loft(rings, basalt);
            foreach (float y in new[] { -0.68f, -1.2f })
            {
                Vector3[] Band(float height, float grow) => rings[0].Select(p => new Vector3(p.x / 0.52f * (0.565f + grow), height, p.z / 0.52f * (0.565f + grow))).ToArray();
                m.Loft(new[] { Band(y - 0.05f, 0f), Band(y - 0.05f, 0.02f), Band(y + 0.05f, 0.02f), Band(y + 0.05f, 0f) }, DarkSteel, false, false);
                for (int i = 0; i < 6; i++)
                {
                    Vector3 way = Quaternion.Euler(0f, 30f + i * 60f, 0f) * Vector3.right;
                    m.Rivet(way * 0.508f + Vector3.up * y, way, 0.034f, Steel);
                }
            }
        }

        // 휜 쇠다리 셋이 받친 무쇠 그릇. 숯 한가운데 기둥에 밧줄이 묶여 있다
        private static void Brazier(LowPolyMesh m, Color stone)
        {
            for (int i = 0; i < 9; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 40f, 0f) * Vector3.forward;
                m.Slab(way * 0.52f + Vector3.down * 0.01f, new Vector3(0.44f, 0.16f, 0.5f), i * 40f, Shade(stone, 0.74f + i * 5 % 4 * 0.08f), i, 0.035f, 0.03f);
            }

            m.Tube(Vector3.down * 0.1f, Vector3.up * 0.06f, 0.36f, 0.34f, 12, Shade(stone, 0.7f), Shade(stone, 0.8f));
            // 겉에서 테두리를 넘어 안쪽 바닥까지 한 번에 깎은 그릇
            m.Turned(Vector3.zero, Vector3.up, DarkSteel, 32, new Vector2(0.1f, 0.36f), new Vector2(0.3f, 0.39f), new Vector2(0.52f, 0.5f), new Vector2(0.67f, 0.68f), new Vector2(0.72f, 0.84f), new Vector2(0.77f, 0.85f), new Vector2(0.785f, 0.88f), new Vector2(0.77f, 0.91f), new Vector2(0.69f, 0.91f), new Vector2(0.65f, 0.82f), new Vector2(0.58f, 0.68f), new Vector2(0f, 0.6f));
            m.Turned(Vector3.zero, Vector3.up, Steel, 32, new Vector2(0.67f, 0.665f), new Vector2(0.7f, 0.67f), new Vector2(0.725f, 0.75f), new Vector2(0.69f, 0.755f));
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI / 8f;
                var way = new Vector3(Mathf.Cos(a), 0.25f, Mathf.Sin(a));
                m.Rivet(new Vector3(way.x * 0.712f, 0.712f, way.z * 0.712f), way.normalized, 0.03f, Shade(Steel, 1.25f));
            }

            for (int i = 0; i < 3; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 120f + 30f, 0f) * Vector3.forward;
                var leg = new[] { new Vector2(0.62f, 0.72f), new Vector2(0.72f, 0.56f), new Vector2(0.66f, 0.36f), new Vector2(0.58f, 0.2f), new Vector2(0.64f, 0.09f), new Vector2(0.78f, 0.07f), new Vector2(0.84f, 0.12f) };
                m.Bar(leg.Select(p => way * p.x + Vector3.up * p.y).ToList(), t => Mathf.Lerp(0.05f, 0.032f, t), DarkSteel);
            }

            var random = new System.Random(8);
            for (int i = 0; i < 26; i++)
            {
                float a = i * 2.4f, reach = 0.115f * Mathf.Sqrt(i + 1f);
                m.Rock(new Vector3(Mathf.Cos(a) * reach, 0.73f + Range(random, 0f, 0.07f), Mathf.Sin(a) * reach), new Vector3(Range(random, 0.07f, 0.12f), Range(random, 0.05f, 0.08f), Range(random, 0.06f, 0.1f)), Shade(Hex("2E2A2C"), Range(random, 0.7f, 1.3f)), i, 9, i * 50f, 2);
            }

            m.Turned(Vector3.zero, Vector3.up, DarkSteel, 14, new Vector2(0.06f, 0.62f), new Vector2(0.055f, KnotHeight + 0.1f), new Vector2(0.09f, KnotHeight + 0.13f), new Vector2(0.075f, KnotHeight + 0.2f), new Vector2(0f, KnotHeight + 0.22f));
            m.Coil(Vector3.up * KnotHeight, Vector3.up, 0.058f, 0.036f, 4, RopeColor);
        }

        // ---------------------------------------------------------------- 용암 물길

        // 비탈에 기댄 돌못과, 금 간 마개, 화로까지 내려오는 돌 물길
        private static LavaPlug Reservoir(IslandSite site, Vector2 brazier, Vector2 source, Transform bowl, Color stone)
        {
            const float level = 1.75f, mouth = 1.5f, plugWidth = 1.95f, plugHeight = 2.15f;
            Color rock = Hex("5C5661");
            Vector2 way = (brazier - source).normalized;
            float yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
            // 물길은 +z로 흐른다
            Transform holder = BuildKit.Child(site.Root, "LavaReservoir", site.Plan.OnGround(source));
            holder.localRotation = Quaternion.Euler(0f, yaw, 0f);
            float length = Vector2.Distance(source, brazier) - 0.62f;

            GameObject wall = BuildKit.Model(holder, "Wall", site.MeshName("ReservoirWall"), Vector3.zero, 0f, m =>
            {
                // 마개가 끼워진 앞쪽만 비우고 검은 바위로 둘러쌌다
                for (int i = 0; i < 11; i++)
                {
                    float angle = (36f + i * 28.8f) * Mathf.Deg2Rad;
                    var spot = new Vector3(Mathf.Sin(angle) * 1.75f, 0.7f, Mathf.Cos(angle) * 1.75f);
                    m.Rock(spot, new Vector3(0.74f, 1.45f + i * 5 % 4 * 0.15f, 0.68f), Shade(rock, 0.82f + i * 3 % 4 * 0.09f), 210 + i, 13, i * 41f, 3);
                }

                for (int s = -1; s <= 1; s += 2)
                    for (int i = 0; i < 3; i++) m.Slab(new Vector3(s * 1.28f, 0.35f + i * 0.72f, mouth), new Vector3(0.62f, 0.74f, 0.72f), s * 4f, Shade(stone, 0.8f + i * 0.12f), 31 + i + s, 0.06f, 0.04f);
            });
            // 마개가 앞으로 나와 있어야 항아리가 벽이 아니라 마개에 맞는다
            site.Block(wall, new Vector3(0f, 1.1f, -0.2f), new Vector3(4.2f, 2.6f, 3f));
            BuildKit.Model(holder, "Pond", site.MeshName("ReservoirPond"), Vector3.up * level, 0f, m => m.FlowQuad(new Vector3(-1.7f, 0f, -1.7f), new Vector3(-1.7f, 0f, 1.35f), new Vector3(1.7f, 0f, 1.35f), new Vector3(1.7f, 0f, -1.7f), new Vector2(-0.51f, -0.51f), new Vector2(-0.51f, 0.4f), new Vector2(0.51f, 0.4f), new Vector2(0.51f, -0.51f)))
                .GetComponent<Renderer>().sharedMaterial = BuildKit.LavaLake;

            // 마개. 틈으로 안쪽 용암이 비쳐 붉다
            Transform plugHolder = BuildKit.Child(holder, "LavaPlug", new Vector3(0f, 0f, mouth));
            plugHolder.localRotation = Quaternion.Euler(0f, 180f, 0f);
            Rubble rubble = site.CrackedStone(plugHolder, "PlugStone", plugWidth, plugHeight, 0.5f, new Vector2(0.05f, 1.55f), Hex("6E6770"), 23);
            GameObject seep = BuildKit.Model(plugHolder, "Seep", site.MeshName("PlugSeep"), Vector3.zero, 0f, m => m.Slab(new Vector3(0f, plugHeight * 0.45f, 0.08f), new Vector3(plugWidth * 0.94f, plugHeight * 0.82f, 0.1f), 0f, Glow(Hex("E2501A"), 0.85f), 3, 0.02f, 0.01f));
            BuildKit.NoShadow(seep);

            // 화로로 내려오는 돌 물길. 오래전에 흐르다 굳은 용암이 바닥에 남아 있다
            float Fall(float z) => Mathf.Lerp(1.2f, 1f, Mathf.InverseLerp(mouth, length, z));
            BuildKit.Model(holder, "Channel", site.MeshName("LavaChannel"), Vector3.zero, 0f, m =>
            {
                int count = Mathf.Max(3, Mathf.RoundToInt((length - mouth) / 0.5f));
                for (int i = 0; i < count; i++)
                {
                    float z = Mathf.Lerp(mouth + 0.3f, length, (i + 0.5f) / count), deep = (length - mouth) / count, top = Fall(z);
                    m.Slab(new Vector3(0f, top * 0.5f - 0.18f, z), new Vector3(0.9f, top, deep * 0.98f), 0f, Shade(stone, 0.66f + i % 3 * 0.07f), i + 50, 0.03f, 0.02f);
                    for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 0.4f, top - 0.02f, z), new Vector3(0.24f, 0.36f, deep * 0.96f), 0f, Shade(stone, 0.86f + (i * 3 + s + 1) % 4 * 0.07f), i * 2 + s + 70, 0.04f, 0.025f);
                    m.Rock(new Vector3((i % 3 - 1) * 0.1f, top - 0.18f, z), new Vector3(0.24f, 0.07f, deep * 0.6f), Shade(Hex("2A2529"), 0.9f + i % 2 * 0.2f), i + 90, 11, 0f, 2);
                }
            });
            site.Block(holder.gameObject, new Vector3(0f, 0.5f, (mouth + length) * 0.5f + 0.2f), new Vector3(1f, 1f, length - mouth - 0.3f));

            // 흘러 내려오는 용암. 마개 자리에서 화로까지 길이로 자란다
            float reach = length - mouth + 0.35f;
            var bed = new List<Vector3>();
            for (int i = 0; i <= 14; i++)
            {
                float z = reach * i / 14f;
                bed.Add(new Vector3(0f, i == 0 ? 1.55f : i == 14 ? 0.86f : Fall(mouth + z) - 0.04f, z));
            }

            GameObject flow = site.Stream(holder, "PlugLava", bed, 0.29f, BuildKit.HotLava);
            flow.transform.localPosition = new Vector3(0f, 0f, mouth - 0.1f);
            flow.SetActive(false);
            GameObject pool = BuildKit.Model(bowl, "BowlLava", site.MeshName("BowlLava"), Vector3.up * 0.62f, 0f, m => m.Blob(Vector3.zero, new Vector3(0.62f, 0.06f, 0.62f), Glow(Hex("B8300F"), 0.45f), Glow(Hex("F07A22"), 0.5f), 9, 0.12f, 3));
            pool.GetComponent<Renderer>().sharedMaterial = BuildKit.BowlLava;
            pool.SetActive(false);

            var light = BuildKit.Child(holder, "LavaGlow", Vector3.up * 2f).gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.42f, 0.14f);
            light.range = 5.5f;
            light.intensity = 9f;

            var plug = plugHolder.gameObject.AddComponent<LavaPlug>();
            BuildKit.SetFields(plug, ("rubble", rubble), ("seep", seep), ("flow", flow.transform), ("bowlLava", pool.transform));
            return plug;
        }
    }
}
