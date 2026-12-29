using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.Orbs.EditorTools
{
    /// <summary>구슬 세계의 섬들이 함께 쓰는 것. 소품, 제단, 유리구슬.</summary>
    public static class OrbKit
    {
        public static GameObject Prop(string name) => AssetDatabase.LoadAssetAtPath<GameObject>($"{BuildKit.Root}/Prefabs/Props/{name}.prefab");

        private static readonly Color Stone = Hex("8E8980"), Gold = Hex("D2A24A");

        // ---------------------------------------------------------------- 구슬을 꽂는 받침

        /// <summary>구슬이 앉는 높이. 받침 바닥에서 구슬 한가운데까지</summary>
        private const float SeatHeight = 1.46f;

        // 돌 홈 한가운데에서 판까지 비우는 거리
        private const float GrooveRoom = 0.8f;

        /// <summary>구슬이 꼭 맞게 앉는 낮은 돌받침. 잘린 자리 쪽으로 물길 같은 홈이 이어진다.</summary>
        public static Transform Seat(IslandSite site, Vector2 at, Vector2 hole, IsleLayout layout)
        {
            float yaw = Mathf.Atan2(hole.x - at.x, hole.y - at.y) * Mathf.Rad2Deg, reach = 2f;
            // 돌 홈은 판에 닿기 전에 끝난다. 판까지 뻗으면 타일을 가로질러 뚫고 나온다
            bool IsClear(Vector2 spot) => site.Plan.SocketInside(spot) < -0.6f && layout.BoardDistance(spot) > GrooveRoom;
            while (reach < Vector2.Distance(at, hole) && IsClear(Vector2.MoveTowards(at, hole, reach))) reach += 0.2f;
            for (float d = 2.2f; d < reach; d += 0.9f)
            {
                Vector2 stone = Vector2.MoveTowards(at, hole, d);
                site.Plan.Paved.Add(new Vector3(stone.x, stone.y, 0.8f));
            }

            GameObject stand = site.Place("OrbSeat", at.x, at.y, yaw, m =>
            {
                m.Turned(Vector3.zero, Vector3.up, Stone, 32, new Vector2(0f, -0.3f), new Vector2(1.9f, -0.3f), new Vector2(1.9f, 0.1f), new Vector2(1.8f, 0.16f), new Vector2(1.2f, 0.18f), new Vector2(0f, 0.18f));
                m.Turned(Vector3.zero, Vector3.up, Shade(Stone, 1.08f), 28, new Vector2(0.86f, 0.1f), new Vector2(0.72f, 0.3f), new Vector2(0.5f, 0.42f), new Vector2(0.46f, 0.6f), new Vector2(0.62f, 0.78f), new Vector2(0.8f, 0.92f), new Vector2(0.78f, 1f), new Vector2(0.66f, 0.98f), new Vector2(0.4f, 0.8f), new Vector2(0f, 0.76f));
                m.Turned(Vector3.zero, Vector3.up, Gold, 28, new Vector2(0.77f, 0.99f), new Vector2(0.75f, 1.04f), new Vector2(0.67f, 1.02f), new Vector2(0.65f, 0.98f));
                // 잘린 자리까지 이어지는 돌 홈
                for (float d = 2.2f; d + 0.41f < reach; d += 0.9f)
                    for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 0.42f, 0.03f, d), new Vector3(0.34f, 0.24f, 0.82f), 0f, Shade(Stone, 0.86f + (int)(d * 7f) % 4 * 0.05f), (int)(d * 10f) + s, 0.06f, 0.04f);
            });
            site.Block(stand, new Vector3(0f, 0.7f, 0f), new Vector3(1.3f, 1.4f, 1.3f));
            return BuildKit.Child(stand.transform, "Seat", Vector3.up * SeatHeight);
        }

        // ---------------------------------------------------------------- 문

        /// <summary>
        /// 능선을 뚫고 선 돌문. 문짝은 쇠창살이라 닫혀 있어도 그 너머가 보이고, 열리면 땅속으로 내려간다.
        /// deep은 계단 옆으로 꺼진 땅까지 기둥을 내리는 깊이.
        /// </summary>
        public static OrbGate Gate(IslandSite site, Vector2 at, float yaw, float width, Color stone, float deep = 0f, float tall = 4.6f)
        {
            float doorTall = tall - 1.2f;
            GameObject frame = site.Place("RidgeGate", at.x, at.y, yaw, m =>
            {
                int rows = Mathf.CeilToInt(tall / 0.86f);
                for (int s = -1; s <= 1; s += 2)
                    for (int i = -Mathf.CeilToInt(deep / 0.86f); i < rows; i++) m.Slab(new Vector3(s * (width * 0.5f + 0.7f), 0.4f + i * 0.86f, 0f), new Vector3(1.6f - i * 0.04f, 0.84f, 1.9f - i * 0.06f), i % 2 * 3f, Shade(stone, 0.84f + (i * 3 + s + 1) % 4 * 0.06f), i + s * 20, 0.09f, 0.05f);
                m.Slab(new Vector3(0f, tall, 0f), new Vector3(width + 3.2f, 0.75f, 1.6f), 1f, Shade(stone, 1.02f), 60, 0.12f, 0.05f);
                m.Slab(new Vector3(0f, tall + 0.54f, 0f), new Vector3(width + 1.6f, 0.36f, 1.25f), -1f, Shade(stone, 0.92f), 61, 0.1f, 0.05f);
            });
            for (int s = -1; s <= 1; s += 2) site.Block(frame, new Vector3(s * (width * 0.5f + 0.75f), 2f, 0f), new Vector3(1.5f, 4f, 1.6f));

            Transform door = BuildKit.Child(frame.transform, "Door", Vector3.zero);
            const int count = 10;
            var planks = new List<Object>();
            for (int i = 0; i < count; i++)
            {
                int index = i;
                planks.Add(BuildKit.Model(door, "Plank", $"Orb_GateBar_{width:0.0}_{tall:0.0}_{i}", new Vector3((i - (count - 1) * 0.5f) * width / count, doorTall * 0.5f, 0f), 0f, m =>
                {
                    float half = doorTall * 0.5f - index % 3 * 0.05f;
                    m.Tube(Vector3.down * half, Vector3.up * half, 0.085f, 0.085f, 8, Shade(Structures.Iron, 1f + index % 3 * 0.12f), Structures.Iron);
                    m.Tube(Vector3.up * half, Vector3.up * (half + 0.24f), 0.1f, 0.01f, 8, Structures.Iron, Shade(Structures.Iron, 1.4f));
                    for (int k = 0; k < 3; k++) m.Slab(new Vector3(0f, doorTall * (k * 0.4f - 0.4f), 0f), new Vector3(width / count * 1.02f, 0.14f, 0.13f), 0f, Shade(Structures.Iron, 1.15f), index + k * 20, 0.02f, 0f);
                }).transform);
            }

            BoxCollider blocker = site.Block(frame, new Vector3(0f, 2f, 0f), new Vector3(width + 0.2f, 4f, 0.9f), 0f, true);
            var gate = frame.AddComponent<OrbGate>();
            BuildKit.SetFields(gate, ("door", door), ("blocker", blocker), ("dust", WideDust(site, frame.transform, width, 0.7f, 2.4f)));
            BuildKit.SetArray(gate, "planks", planks);
            return gate;
        }

        // 문 안쪽에서 문을 여는 자리. 비탈 위쪽으로 문에서 이만큼 떨어져 있다
        private static readonly Vector3 LatchPlace = new Vector3(0f, 1.6f, 2.4f), LatchSize = new Vector3(4.4f, 4f, 2.8f);

        /// <summary>문을 안쪽(비탈 위쪽)에서 다가가면 열리게 한다.</summary>
        public static void Latch(OrbGate gate)
        {
            Transform sensor = BuildKit.Child(gate.transform, "Latch", LatchPlace);
            var box = sensor.gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = LatchSize;
            BuildKit.SetFields(sensor.gameObject.AddComponent<GateLatch>(), ("gate", gate));
        }

        // 쇠와 돌이 부딪힌 자리를 따라 넓게 깔리는 돌가루. 그늘에서도 보이게 물보라처럼 옅은 빛깔로 둔다
        private static ParticleSystem WideDust(IslandSite site, Transform parent, float width, float depth, float scale)
        {
            ParticleSystem dust = site.Dust(parent, Vector3.up * 0.1f, scale);
            ParticleSystem.MainModule main = dust.main;
            main.startColor = new Color(0.72f, 0.67f, 0.57f, 0.3f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f * scale, 0.17f * scale);
            main.gravityModifier = 0.3f;
            ParticleSystem.ShapeModule shape = dust.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(width, depth, 0.1f);
            shape.randomDirectionAmount = 0.55f;
            return dust;
        }

        private const float CageTall = 2.5f, BarGap = 0.44f;
        // 빗장은 두 앞기둥의 쇠 걸쇠에 얹혀 있다. 빗장이 빠져도 걸쇠는 남아 몇 개 풀었는지 보인다
        private const float BoltLow = 0.95f, BoltGap = 0.62f, BoltOut = 0.44f;

        /// <summary>
        /// 보상을 가둔 창살 우리. 풀기 전에도 안에 든 것이 훤히 보인다. 열리면 창살은 땅속으로 내려가고 네 기둥만 남는다.
        /// boltCount개의 빗장이 앞을 가로지르며, 판을 풀 때마다 하나씩 빠진다.
        /// </summary>
        public static OrbGate Cage(IslandSite site, Vector2 at, float size, Color stone, int boltCount, out List<Object> bolts)
        {
            float half = size * 0.5f;
            GameObject frame = site.Place("RewardCage", at.x, at.y, 0f, m =>
            {
                m.Slab(Vector3.down * 0.06f, new Vector3(size + 0.7f, 0.2f, size + 0.7f), 0f, Shade(stone, 0.8f), 3, 0.08f, 0.03f);
                for (int i = 0; i < 4; i++)
                {
                    Quaternion turn = Quaternion.Euler(0f, i * 90f, 0f);
                    for (int k = 0; k < 3; k++) m.Slab(turn * new Vector3(half, 0.42f + k * 0.86f, half), new Vector3(0.58f - k * 0.04f, 0.88f, 0.58f - k * 0.04f), i * 90f + k * 3f, Shade(stone, 0.9f + (i + k) % 3 * 0.07f), i * 5 + k, 0.08f, 0.04f);
                    // 들보는 기둥머리 사이에만 걸쳐 모서리에서 서로 겹치지 않는다
                    m.Slab(turn * new Vector3(half, CageTall + 0.2f, half), new Vector3(0.62f, 0.42f, 0.62f), i * 90f, Shade(stone, 0.98f), i + 40, 0.07f, 0.02f);
                    m.Slab(turn * new Vector3(0f, CageTall + 0.18f, half), new Vector3(size - 0.5f, 0.3f, 0.42f), i * 90f, Shade(stone, 1.02f + i % 2 * 0.05f), i + 30, 0.07f, 0.02f);
                }

                for (int i = 0; i < boltCount; i++)
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var hook = new Vector3(s * half, BoltLow + i * BoltGap, -half - BoltOut);
                        m.Slab(hook + new Vector3(0f, 0.02f, 0.15f), new Vector3(0.24f, 0.4f, 0.07f), 0f, Structures.Iron, i * 6 + s + 50, 0.02f, 0f);
                        m.Slab(hook + new Vector3(0f, -0.14f, 0f), new Vector3(0.2f, 0.08f, 0.34f), 0f, Shade(Structures.Iron, 1.1f), i * 6 + s + 51, 0.02f, 0f);
                        m.Slab(hook + new Vector3(0f, -0.05f, -0.15f), new Vector3(0.2f, 0.24f, 0.07f), 0f, Shade(Structures.Iron, 1.25f), i * 6 + s + 52, 0.02f, 0f);
                    }
            });
            for (int i = 0; i < 4; i++) site.Block(frame, Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(half, 1.2f, half), new Vector3(0.6f, 2.4f, 0.6f));

            Transform door = BuildKit.Child(frame.transform, "Door", Vector3.zero);
            var bars = new List<Object>();
            for (int i = 0; i < 4; i++)
                bars.Add(BuildKit.Model(door, "Bars", $"Orb_CageBars_{size:0.0}", Vector3.zero, i * 90f, m =>
                {
                    int count = Mathf.RoundToInt(size / BarGap);
                    for (int k = 1; k < count; k++)
                    {
                        float x = -half + size * k / count;
                        m.Tube(new Vector3(x, 0f, half), new Vector3(x, CageTall, half), 0.05f, 0.05f, 8, Shade(Structures.Iron, 1f + k % 3 * 0.12f), Structures.Iron);
                    }

                    for (int k = 0; k < 2; k++) m.Slab(new Vector3(0f, 0.55f + k * 1.4f, half), new Vector3(size, 0.1f, 0.08f), 0f, Shade(Structures.Iron, 1.2f), k, 0.02f, 0f);
                }).transform);

            bolts = new List<Object>();
            for (int i = 0; i < boltCount; i++)
                bolts.Add(BuildKit.Model(frame.transform, "Bolt", $"Orb_CageBolt_{size:0.0}", new Vector3(0f, BoltLow + i * BoltGap, -half - BoltOut), 0f, m =>
                {
                    m.Tube(Vector3.left * (half + 0.3f), Vector3.right * (half + 0.3f), 0.1f, 0.1f, 10, Gold, Shade(Gold, 1.1f));
                    for (int s = -1; s <= 1; s += 2) m.Tube(new Vector3(s * (half + 0.2f), 0f, 0f), new Vector3(s * (half + 0.36f), 0f, 0f), 0.17f, 0.15f, 10, Shade(Gold, 0.8f), Gold);
                }).transform);

            BoxCollider blocker = site.Block(frame, new Vector3(0f, 1.2f, 0f), new Vector3(size, 2.4f, size), 0f, true);
            var gate = frame.AddComponent<OrbGate>();
            BuildKit.SetFields(gate, ("door", door), ("blocker", blocker), ("dust", WideDust(site, frame.transform, size, size * 0.8f, 1.9f)));
            BuildKit.SetArray(gate, "planks", bars);
            return gate;
        }

        // 열리는 것을 비추는 거리와, 판 쪽으로 당겨 비추는 정도
        private const float RevealDistance = 17f, TowardBoard = 0.25f, MostToward = 2.6f;

        /// <summary>
        /// 문이나 우리가 열리는 모습을 비스듬히 비추는 화면. 정면에서 보면 열리는 것이 납작해 보이므로 yaw(문이 보는 쪽)에서 늘 비켜 선다.
        /// 벼랑에 가리지 않는 각도 가운데, 놀던 화면과 가장 덜 어긋나고 판까지 함께 보이는 것을 고른다.
        /// </summary>
        public static Cutscene Reveal(IslandSite site, Vector3 target, float yaw, Vector2 board)
        {
            Cutscene scene = site.Scene(site.Root, target, RevealDistance, 34f);
            Reveals.Add(new Shot { Site = site, Scene = scene, Target = target, Yaw = yaw, Board = board });
            return scene;
        }

        private class Shot
        {
            public IslandSite Site;
            public Cutscene Scene;
            public Vector3 Target;
            public float Yaw;
            public Vector2 Board;
        }

        private static readonly List<Shot> Reveals = new List<Shot>();
        // 이보다 넓은 것은 네모 상자로 재면 빈 곳까지 막힌 것으로 잡힌다. 나무는 속이 비어 있어 줄여서 잰다
        private const float WidestScreen = 9f, LeafFit = 0.72f, HideCost = 1.5f;
        private static readonly string[] SeeThrough = { "Puzzle_", "Terrain", "OrbBridge", "OrbWorld_", "Bloom_", "LaunchSpot" };

        /// <summary>섬을 다 꾸민 뒤 부른다. 나무, 문기둥, 조형물에 가리지 않는 쪽으로 열리는 장면들의 화면을 잡는다.</summary>
        public static void FrameReveals(IslandSite site)
        {
            var screens = new List<(Transform Owner, Bounds Box)>();
            foreach (MeshRenderer look in site.Root.GetComponentsInChildren<MeshRenderer>())
            {
                Bounds box = look.bounds;
                if (Mathf.Max(box.size.x, box.size.z) > WidestScreen || box.size.y < 0.8f) continue;
                Transform top = look.transform;
                bool isOpen = false;
                for (Transform up = look.transform; up != site.Root; up = up.parent)
                {
                    top = up;
                    // 구슬 속 땅에 선 것도 가린다. 판과 바닥만 뺀다
                    isOpen |= SeeThrough.Any(name => up.name.StartsWith(name) && name != "OrbWorld_");
                }

                if (isOpen) continue;
                if (look.sharedMaterial == BuildKit.Foliage) box.extents *= LeafFit;
                screens.Add((top, box));
            }

            foreach (Shot shot in Reveals.Where(shot => shot.Site == site)) Frame(shot, screens);
            Reveals.RemoveAll(shot => shot.Site == site);
        }

        private static void Frame(Shot shot, List<(Transform Owner, Bounds Box)> screens)
        {
            (IslandSite site, Vector3 target, float yaw, Vector2 board) = (shot.Site, shot.Target, shot.Yaw, shot.Board);
            var toward = new Vector3(board.x - target.x, 0f, board.y - target.z);
            Vector3 focus = target + Vector3.up * 1.4f + Vector3.ClampMagnitude(toward * TowardBoard, MostToward);
            float best = float.MaxValue, bestYaw = 0f, bestPitch = 0f;
            foreach (float pitch in new[] { 34f, 42f, 50f, 58f, 66f })
                foreach (float turn in new[] { 34f, -34f, 22f, -22f, 48f, -48f, 62f, -62f, 118f, -118f, 132f, -132f, 146f, -146f })
                {
                    float angle = Mathf.DeltaAngle(0f, yaw + turn);
                    Vector3 eye = focus - Quaternion.Euler(pitch, angle, 0f) * Vector3.forward * RevealDistance;
                    float cost = Mathf.Abs(angle) / 45f + (pitch - 34f) / 16f;
                    foreach (Vector3 goal in new[] { target + Vector3.up * 0.4f, target + Vector3.up * 2.4f })
                        for (int i = 1; i < 24; i++)
                        {
                            Vector3 at = Vector3.Lerp(eye, goal, i / 25f);
                            if (site.Plan.Height(new Vector2(at.x, at.z)) > at.y) cost += 1f;
                        }

                    foreach (Vector3 goal in new[] { target + Vector3.up * 0.5f, target + Vector3.up * 1.6f, focus })
                    {
                        Vector3 from = site.Root.TransformPoint(goal);
                        var sight = new Ray(from, site.Root.TransformPoint(eye) - from);
                        cost += HideCost * screens.Count(screen => !IsOwn(screen.Owner, target) && screen.Box.IntersectRay(sight, out float far) && far < RevealDistance);
                    }

                    if (cost < best) (best, bestYaw, bestPitch) = (cost, angle, pitch);
                }

            Quaternion look = Quaternion.Euler(bestPitch, bestYaw, 0f);
            shot.Scene.GetComponentInChildren<CinemachineCamera>(true).transform.SetLocalPositionAndRotation(focus - look * Vector3.forward * RevealDistance, look);
        }

        // 열리는 것 자신은 가리는 것으로 치지 않는다
        private static bool IsOwn(Transform owner, Vector3 target) => (owner.localPosition - target).sqrMagnitude < 1f;

        // ---------------------------------------------------------------- 던지는 곳과 받는 곳

        private const float LaunchFloor = 3.5f;

        /// <summary>바다 쪽으로 트인 반달 돌마루. 양옆에 낮은 돌 둘이 서 있다. 해협 양쪽에 똑같이 놓여, 여기서 던지고 건너온 것도 여기서 받는다.</summary>
        public static LaunchSpot Launch(IslandSite site, string target, string soft, Color stone)
        {
            Vector2 at = Straits.LaunchStand(site.Plan, target, out float yaw);
            site.Plan.Paved.Add(new Vector3(at.x, at.y, LaunchFloor));
            GameObject floor = site.Place("LaunchSpot", at.x, at.y, yaw, m =>
            {
                // 한가운데에는 돌로 새긴 구슬이 놓인다
                for (int ring = 1; ring < 3; ring++)
                {
                    int count = 5 + ring * 6;
                    for (int i = 0; i < count; i++)
                    {
                        float angle = (i + ring % 2 * 0.5f) * 360f / count, reach = 0.5f + ring * 1.02f;
                        m.Slab(Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, 0.01f, reach), new Vector3(Mathf.PI * 2f * reach / count * 0.95f, 0.18f, 0.97f), angle, Shade(stone, 0.86f + (i * 5 + ring * 3) % 5 * 0.05f), i + ring * 30, 0.05f, 0.03f);
                    }
                }

                // 구슬이 굴러 나가는 닳은 홈
                for (int i = 0; i < 4; i++)
                    for (int s = -1; s <= 1; s += 2) m.Slab(new Vector3(s * 0.62f, 0.1f, 2.4f + i * 0.62f), new Vector3(0.3f, 0.3f + i * 0.06f, 0.58f), 0f, Shade(stone, 1f + i % 2 * 0.08f), i + s * 10 + 90, 0.06f, 0.03f);
            });
            OrbEmblem.Carve(floor.transform, site.Plan.Name + "_OrbEmblem", stone);
            for (int s = -1; s <= 1; s += 2)
            {
                GameObject horn = BuildKit.Model(floor.transform, "Horn", site.MeshName("LaunchHorn"), new Vector3(s * 3.5f, 0f, 1.7f), 0f, m =>
                {
                    // 던지는 화면에서 거북이를 가리지 않게 낮게 쌓는다
                    for (int i = 0; i < 2; i++) m.Slab(new Vector3(-s * i * i * 0.09f, 0.6f + i * 1.02f, 0f), new Vector3(1.15f - i * 0.2f, 1.08f, 1.2f - i * 0.2f), i * 4f, Shade(stone, 0.9f + i % 2 * 0.08f), i + s, 0.12f, 0.06f, Quaternion.Euler(0f, 0f, s * i * 5f));
                });
                site.Block(horn, Vector3.up * 1.05f, new Vector3(1.1f, 2.1f, 1.1f));
            }

            // 섬 쪽 가장자리의 폭신한 풀이 구슬을 받는 곳임을 알린다
            for (int i = 0; i < 9; i++)
            {
                GameObject tuft = BuildKit.Spawn(Prop(soft), floor.transform);
                float angle = 180f + (i - 4) * 21f;
                tuft.transform.localPosition = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * (3.35f + i % 3 * 0.2f) + Vector3.down * 0.03f;
                tuft.transform.localRotation = Quaternion.Euler(0f, i * 77f, 0f);
                tuft.transform.localScale = Vector3.one * (0.6f + i % 3 * 0.12f);
            }

            BuildCrag(site, floor.transform, at, yaw);
            return floor.AddComponent<LaunchSpot>();
        }

        // 곶 끝의 둥근 땅은 돌마루보다 이만큼 뒤에 한가운데가 있다
        private const float TipBack = 2f;

        /// <summary>
        /// 던지는 벼랑의 앞면. 돌마루 둘레를 비워 두느라 암벽이 서지 않아 맨 흙벽이 드러나는 곳에 층진 바위를 쌓고,
        /// 발치에는 무너진 돌을, 벼랑 끝에는 매달린 뿌리(얼음 섬은 고드름)를 붙인다. 구슬이 나는 앞쪽 바다는 비워 둔다.
        /// </summary>
        private static void BuildCrag(IslandSite site, Transform floor, Vector2 at, float yaw)
        {
            IslandPlan plan = site.Plan;
            float top = floor.localPosition.y;
            bool isIcy = Straits.NameOf(plan) == "Ice";
            var random = new System.Random(plan.Seed + 14);
            BuildKit.Model(floor, "Crag", site.MeshName("LaunchCrag"), Vector3.zero, 0f, m =>
            {
                // 층마다 두께와 내민 정도가 달라서 비바람에 깎인 턱이 생긴다
                int row = 0;
                for (float high = -0.25f; high > -top - 0.4f; row++)
                {
                    float thick = Range(random, 0.7f, 1.5f), ledge = Range(random, -0.15f, 0.45f) - high * 0.05f, tone = Range(random, 0.15f, 0.8f);
                    for (float angle = -62f + Range(random, 0f, 9f); angle < 62f;)
                    {
                        float wide = Range(random, 11f, 24f), middle = angle + wide * 0.5f, reach = Edge(middle);
                        angle += wide;
                        // 군데군데 떨어져 나간 자리
                        if (row > 0 && random.NextDouble() < 0.14) continue;
                        Color color = Shade(Color.Lerp(plan.Colors.Rock, plan.Colors.RockLight, tone), Range(random, 0.88f, 1.1f));
                        var size = new Vector3(reach * wide * Mathf.Deg2Rad * 1.12f, thick * 1.08f, Range(random, 1.5f, 2f));
                        // 줄이 반듯하면 쌓은 담처럼 보인다. 맨 위 줄은 돌마루보다 솟지 않게 내리기만 한다
                        float shift = Range(random, -0.4f, row == 0 ? 0f : 0.3f);
                        size.y *= Range(random, 0.85f, 1.35f);
                        m.Slab(Around(middle, reach - 0.75f + ledge + Range(random, -0.3f, 0.3f), high + shift - size.y * 0.5f), size, middle + Range(random, -13f, 13f), color, row * 40 + (int)middle, 0.18f, 0.16f, Quaternion.Euler(Range(random, -5f, 5f), 0f, Range(random, -6f, 6f)));
                    }

                    high -= thick;
                }

                // 무너져 쌓인 돌. 벼랑에 가까울수록 크다. 건너는 물길 앞에는 작은 것만 둔다
                for (int i = 0; i < 34; i++)
                {
                    float angle = Range(random, -105f, 105f), far = Range(random, 0.1f, 1f);
                    bool isAhead = Mathf.Abs(angle) < 32f;
                    float size = Mathf.Lerp(0.95f, 0.28f, far) * Range(random, 0.75f, 1.15f) * (isAhead ? 0.6f : 1f);
                    Color color = Shade(Color.Lerp(plan.Colors.Rock, plan.Colors.RockLight, Range(random, 0.1f, 0.7f)), Range(random, 0.85f, 1.05f));
                    Vector3 spot = Around(angle, Edge(angle) + 0.3f + far * (isAhead ? 0.8f : 2.1f), -top + size * 0.15f);
                    new Chunk(spot, new Vector3(size, size * 0.72f, size * 0.85f), Quaternion.Euler(Range(random, -24f, 24f), Range(random, 0f, 360f), Range(random, -24f, 24f)), 900 + i, 7, 8).Draw(m, color, 900 + i);
                }

                // 한 틈에서 여러 가닥이 나와 무리를 짓고, 무리 사이는 고르지 않게 비운다
                for (float angle = -60f; angle < 60f; angle += Range(random, 12f, 30f))
                {
                    int strands = random.Next(2, 6);
                    float high = Range(random, -1.5f, -0.6f);
                    for (int i = 0; i < strands; i++)
                    {
                        float side = angle + Range(random, -3.5f, 3.5f);
                        if (isIcy) Icicles(side, Edge(side) + 0.25f);
                        else Root(side, Edge(side), high + Range(random, -0.15f, 0.15f), Range(random, 0.7f, 3.2f));
                    }
                }

                void Icicles(float angle, float reach)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        float side = angle + (k - 1) * 2.6f, tall = Range(random, 0.5f, 1.7f);
                        m.Tube(Around(side, reach, -0.4f), Around(side, reach, -0.4f - tall), Range(random, 0.09f, 0.15f), 0.012f, 6, Hex("CFE6F2"), Hex("9CC6DC"));
                    }
                }

                void Root(float angle, float reach, float high, float tall)
                {
                    const int bends = 9;
                    float thick = Range(random, 0.025f, 0.075f), drift = Range(random, -7f, 7f);
                    Vector3 aside = Quaternion.Euler(0f, angle, 0f) * Vector3.right * Mathf.Sign(drift);
                    Color bark = Shade(Hex("6B4E36"), Range(random, 0.8f, 1.15f));
                    // 바위 틈에서 나와 앞으로 휘었다가 아래로 늘어진다
                    Vector3 last = Around(angle, reach - 0.2f, high);
                    for (int k = 1; k <= bends; k++)
                    {
                        float t = k / (float)bends;
                        Vector3 next = Around(angle + drift * t + Range(random, -0.6f, 0.6f), reach + 0.75f * Mathf.Sin(Mathf.Min(t * 2.6f, 1.57f)) + Range(random, -0.04f, 0.04f), high - tall * Mathf.Pow(t, 1.6f));
                        m.Tube(last, next, thick * (1.22f - t * 0.8f), thick * (1.1f - t * 0.8f), 6, bark, Shade(bark, 0.9f));
                        if (k > 2 && k % 2 == 1) m.Tube(next, next + aside * 0.32f + Vector3.down * 0.4f, thick * 0.4f, 0.01f, 5, bark, Shade(bark, 0.85f));
                        last = next;
                    }
                }
            });

            // 곶 한가운데에서 그 쪽으로 땅이 끝나는 곳까지의 거리
            float Edge(float angle)
            {
                float reach = 3f;
                while (reach < 11f)
                {
                    Vector3 spot = Quaternion.Euler(0f, yaw, 0f) * Around(angle, reach, 0f);
                    if (plan.Inland(at + new Vector2(spot.x, spot.z)) < 0f) break;
                    reach += 0.1f;
                }

                return reach;
            }

            Vector3 Around(float angle, float reach, float y) => new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad) * reach, y, Mathf.Cos(angle * Mathf.Deg2Rad) * reach - TipBack);
        }

        // ---------------------------------------------------------------- 섬의 심장

        private const float HeartDistance = 19f, HeartYaw = 26f, CradleHeight = 2.9f, SeatedRadius = 0.75f;

        /// <summary>
        /// 섬마다 하나씩 있는 빈 돌고리 받침. 고리 조각은 이음매 셋의 우리에 둘씩 갇혀 있다(rests, 차례는 a, b, c, a, b, c).
        /// 고리의 돌빛은 섬의 빛깔이고, 한가운데에는 구슬 받침과 똑같은 금테 그릇이 처음부터 비어 있어 구슬이 들어갈 곳임을 알린다.
        /// </summary>
        public static HeartResult Heart(IslandSite site, Vector2 at, OrbTheme theme, IReadOnlyList<Vector3> rests)
        {
            Color[] tones = { Hex("7E8A5C"), Hex("C39A68"), Hex("5E7F84"), Hex("A9CDE2"), Hex("4A3E46") };
            Color tone = tones[(int)theme];
            GameObject foot = site.Place("IslandHeart", at.x, at.y, 0f, m =>
            {
                m.Turned(Vector3.zero, Vector3.up, Stone, 36, new Vector2(0f, -0.4f), new Vector2(2.3f, -0.4f), new Vector2(2.3f, 0.22f), new Vector2(2.2f, 0.3f), new Vector2(1.5f, 0.32f), new Vector2(1.45f, 0.62f), new Vector2(1.35f, 0.68f), new Vector2(0f, 0.68f));
                m.Turned(Vector3.zero, Vector3.up, Shade(tone, 1.05f), 36, new Vector2(1.9f, 0.31f), new Vector2(1.86f, 0.36f), new Vector2(1.7f, 0.36f), new Vector2(1.66f, 0.31f));
                // 맨 아래 고리 돌을 꿰뚫고 선 기둥과, 고리 한가운데의 그릇
                m.Turned(Vector3.zero, Vector3.up, Shade(Stone, 1.08f), 28, new Vector2(0.27f, 0.6f), new Vector2(0.24f, 1.62f), new Vector2(0.34f, 1.86f), new Vector2(0.62f, 2.2f), new Vector2(0.8f, 2.36f), new Vector2(0.78f, 2.44f), new Vector2(0.66f, 2.42f), new Vector2(0.4f, 2.24f), new Vector2(0f, 2.2f));
                m.Turned(Vector3.zero, Vector3.up, Gold, 28, new Vector2(0.77f, 2.43f), new Vector2(0.75f, 2.48f), new Vector2(0.67f, 2.46f), new Vector2(0.65f, 2.42f));
            });
            site.Block(foot, Vector3.up * 1f, new Vector3(3.4f, 2f, 3.4f));
            Transform ring = BuildKit.Child(foot.transform, "Ring", Vector3.up * CradleHeight);
            const int count = 6;
            const float reach = 1.75f;
            var pieces = new List<Object>();
            var fallen = new List<Object>();
            for (int i = 0; i < count; i++)
            {
                int index = i;
                float middle = (i + 0.5f) * 360f / count;
                Vector3 seat = Quaternion.Euler(0f, 0f, middle) * Vector3.up * reach;
                Transform piece = BuildKit.Model(ring, "HeartPiece", site.MeshName("HeartPiece"), seat, 0f, m =>
                {
                    for (int k = 0; k < 3; k++)
                    {
                        Quaternion turn = Quaternion.Euler(0f, 0f, middle + (k - 1) * 19.6f);
                        // 이웃한 돌끼리는 두께를 달리해 겹친 앞면이 지글거리지 않게 한다. 금띠는 돌 안쪽 면보다 또렷이 튀어나온다
                        float tall = 0.62f + k % 2 * 0.1f, thick = (index * 3 + k) % 2 == 0 ? 0.62f : 0.52f;
                        m.Slab(turn * Vector3.up * reach - seat, new Vector3(0.64f, tall, thick), 0f, Shade(tone, 0.88f + (index + k) % 3 * 0.09f), index * 3 + k, 0.08f, 0.02f, turn);
                        m.Slab(turn * Vector3.up * (reach - tall * 0.5f) - seat, new Vector3(0.44f, 0.12f, 0.26f), 0f, Gold, index * 3 + k + 30, 0.02f, 0f, turn);
                    }
                }).transform;
                pieces.Add(piece);
                Transform rest = BuildKit.Child(foot.transform, "Caged", foot.transform.InverseTransformPoint(site.Root.TransformPoint(rests[i])));
                // 두 조각을 마주 보게 눕혀 끊어진 고리로 읽히게 한다
                rest.localRotation = Quaternion.Euler(0f, i / 3 * 180f - 90f, 0f) * Quaternion.Euler(90f, 0f, 0f) * Quaternion.Euler(0f, 0f, -middle);
                fallen.Add(rest);
            }

            Transform cradle = BuildKit.Child(foot.transform, "Cradle", Vector3.up * CradleHeight);
            var shape = new LowPolyMesh();
            shape.Blob(Vector3.zero, Vector3.one * SeatedRadius, Color.white, Color.white, 1, 0f, 5);
            GameObject ghost = BuildKit.Part(foot.transform, "Ghost", BuildKit.SaveMesh("Orb_Ghost", shape.ToMesh()), BuildKit.GetMaterial("Orb_Ghost", "PAP/Ghost"));
            ghost.transform.localPosition = Vector3.up * CradleHeight;
            BuildKit.NoShadow(ghost);
            var heart = foot.AddComponent<HeartResult>();
            Vector3 look = foot.transform.localPosition + Vector3.up * 2f;
            BuildKit.SetFields(heart, ("ring", ring), ("sparks", Crackle(ring, reach)), ("cradle", cradle), ("ghost", ghost.transform), ("dust", WideDust(site, foot.transform, 0.9f, 0.6f, 1.7f)), ("scene", site.Scene(site.Root, look, HeartDistance, 34f, HeartYaw)));
            BuildKit.SetArray(heart, "pieces", pieces);
            BuildKit.SetArray(heart, "fallen", fallen);
            BuildKit.SetChoice(heart, "theme", (int)theme);
            return heart;
        }

        // 멀리서도 어느 지역의 구슬인지 알아보게 진하게 쓴다
        private static readonly Color[] GhostTints = { Hex("6FA83C"), Hex("E8A24A"), Hex("2F9C96"), Hex("BFE6FF"), Hex("D9482A") };

        /// <summary>고리의 빈자리에 그 섬의 구슬을 흐리게 비춘다. 어느 구슬을 넣어야 하는지 보고 바로 안다.</summary>
        public static void Haunt(HeartResult heart, WorldOrb orb)
        {
            Transform ghost = heart.transform.Find("Ghost"), globe = orb.transform.Find("Model").GetChild(0);
            Transform inside = BuildKit.Child(ghost, "Inside", Vector3.zero);
            Material faint = BuildKit.GetMaterial("Orb_GhostInside_" + orb.Theme, "PAP/Ghost");
            faint.SetFloat("_Inside", 1f);
            faint.SetColor("_Tint", GhostTints[(int)orb.Theme]);
            foreach (MeshFilter part in globe.GetComponentsInChildren<MeshFilter>(true))
            {
                if (part.name == "Glass") continue;
                GameObject copy = BuildKit.Part(inside, part.name, part.sharedMesh, faint);
                copy.transform.SetLocalPositionAndRotation(orb.transform.InverseTransformPoint(part.transform.position), Quaternion.Inverse(orb.transform.rotation) * part.transform.rotation);
                copy.transform.localScale = part.transform.lossyScale;
                BuildKit.NoShadow(copy);
            }

            inside.localScale = Vector3.one * (SeatedRadius / 0.5f);
        }

        // 고리를 따라 튀는 짧은 번개. 떨림이 커서 꼬리가 꺾인 선으로 남는다
        private static ParticleSystem Crackle(Transform ring, float reach)
        {
            var holder = new GameObject("Sparks");
            holder.transform.SetParent(ring, false);
            var sparks = holder.AddComponent<ParticleSystem>();
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = sparks.main;
            main.playOnAwake = false;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.1f, 0.28f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 3.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.12f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.72f, 0.90f, 1f), Color.white);
            main.maxParticles = 160;
            ParticleSystem.EmissionModule emission = sparks.emission;
            emission.rateOverTime = 14f;
            // 고르지 않게 몰아서 튀어야 지지직거린다
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 5, 9, 0, 0.13f) { probability = 0.45f }, new ParticleSystem.Burst(0.4f, 12, 18, 0, 1f) { probability = 0.7f } });
            ParticleSystem.ShapeModule shape = sparks.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = reach - 0.3f;
            shape.radiusThickness = 0.1f;
            shape.randomDirectionAmount = 0.8f;
            ParticleSystem.NoiseModule noise = sparks.noise;
            noise.enabled = true;
            noise.strength = 4.5f;
            noise.frequency = 2.6f;
            noise.scrollSpeed = 3f;
            ParticleSystem.TrailModule trails = sparks.trails;
            trails.enabled = true;
            trails.lifetime = 0.9f;
            trails.minVertexDistance = 0.04f;
            trails.dieWithParticles = true;
            trails.widthOverTrail = 0.5f;
            Material material = BuildKit.GetMaterial("Orb_Spark", "PAP/Mote");
            material.SetFloat("_Glow", 3.2f);
            material.SetFloat("_Soft", 0.7f);
            var renderer = holder.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = renderer.trailMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return sparks;
        }

        /// <summary>문이나 우리가 열리는 결과. board는 그것을 여는 판의 가운데다.</summary>
        public static GateResult Opens(IslandSite site, OrbGate gate, Vector2 board)
        {
            var result = gate.gameObject.AddComponent<GateResult>();
            BuildKit.SetFields(result, ("gate", gate), ("scene", Reveal(site, gate.transform.localPosition, gate.transform.localEulerAngles.y, board)));
            return result;
        }

        // ---------------------------------------------------------------- 유리구슬

        /// <summary>업고 다니는 구슬. 속에는 world를 그대로 줄인 작은 땅이 들어 있다.</summary>
        public static WorldOrb Orb(OrbTheme theme, OrbWorlds world, Color tint)
        {
            const float radius = 0.5f;
            var root = new GameObject("Orb_" + theme);
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            var sphere = root.AddComponent<SphereCollider>();
            sphere.radius = radius;
            sphere.isTrigger = true; // 좁은 길에 놓여도 거북이를 막지 않는다
            Transform model = BuildKit.Child(root.transform, "Model", Vector3.zero);
            GameObject globe = Globe(model, "Orb_" + theme, Vector3.zero, world, tint);
            globe.transform.localPosition = Vector3.zero;
            globe.transform.localScale = Vector3.one * (radius / GlobeRadius);

            var shell = new LowPolyMesh();
            shell.Blob(Vector3.zero, Vector3.one * radius, Color.white, Color.white, 1, 0f, 4);
            var outline = BuildKit.Part(model, "Outline", BuildKit.SaveMesh("Orb_Outline", shell.ToMesh(true)), BuildKit.Outline).GetComponent<Renderer>();
            outline.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            outline.enabled = false;

            var whole = new LowPolyMesh();
            whole.Blob(Vector3.zero, Vector3.one * radius, Color.white, Color.white, 1, 0f, 4);
            Material blink = BuildKit.GetMaterial("Orb_Hidden", "PAP/Hidden");
            blink.SetFloat("_Blink", 1f);
            // 거북이와 같은 점무늬로 비친다
            blink.SetFloat("_Fill", 0.72f);
            var silhouette = BuildKit.Part(model, "Silhouette", BuildKit.SaveMesh("Orb_Silhouette", whole.ToMesh()), blink).GetComponent<Renderer>();
            BuildKit.NoShadow(silhouette.gameObject);

            ParticleSystem dust = BuildKit.CreateBurst(root.transform, "Dust", new Color(0.78f, 0.74f, 0.62f, 0.5f), 26, 1.3f);
            ParticleSystem bubbles = BuildKit.CreateBurst(root.transform, "Bubbles", new Color(0.86f, 0.97f, 1f, 0.35f), 26);
            ParticleSystem glint = BuildKit.CreateGlint(root.transform);
            glint.transform.localPosition = Vector3.up * 9f;
            // 돌고리 안에 높이 놓였을 때 땅에서 손이 닿는 자리
            var handle = BuildKit.Child(root.transform, "Handle", Vector3.down * 1.33f).gameObject.AddComponent<SphereCollider>();
            handle.radius = 1f;
            handle.isTrigger = true;
            handle.enabled = false;
            var orb = root.AddComponent<WorldOrb>();
            BuildKit.SetFields(orb, ("body", body), ("sphere", sphere), ("model", model), ("bubbles", bubbles), ("embers", bubbles), ("outline", outline), ("dust", dust), ("glint", glint), ("silhouette", silhouette), ("handle", handle));
            BuildKit.SetNumber(orb, "restHeight", radius);
            BuildKit.SetChoice(orb, "theme", (int)theme);
            return orb;
        }

        public const float GlobeRadius = 0.78f;

        // 구슬 속 땅덩이의 빛깔. 어느 세계인지 멀리서도 알아본다
        private static readonly Color[] Soils = { Hex("5E7038"), Hex("C79A60"), Hex("4E6638"), Hex("E6EEF4"), Hex("4C434A") };
        // 구슬에 담는 땅의 반지름
        private const float InsideRadius = 12f, SceneryDrop = 0.16f;

        /// <summary>펼쳐진 세계에서 섬 한가운데로 오는 땅을 줄여 담은 유리구슬. 흩어진 조각을 다 담으면 부스러기처럼 작아진다. seat는 구슬의 맨 아래.</summary>
        public static GameObject Globe(Transform parent, string name, Vector3 seat, OrbWorlds world, Color tint)
        {
            Transform globe = BuildKit.Child(parent, name, seat + Vector3.up * (GlobeRadius - 0.3f));
            Transform scenery = BuildKit.Child(globe, "Scenery", Vector3.zero);
            Transform piece = world.Pieces[0];
            Bounds land = piece.GetComponentsInChildren<MeshRenderer>().OrderByDescending(item => item.bounds.size.x * item.bounds.size.z).First().bounds;
            var middle = new Vector3(land.center.x, world.Center.y, land.center.z);
            float scale = GlobeRadius * 0.86f / InsideRadius;
            int parts = 0;
            foreach (MeshRenderer source in piece.GetComponentsInChildren<MeshRenderer>())
            {
                Vector3 apart = source.bounds.center - middle;
                if (new Vector2(apart.x, apart.z).magnitude > InsideRadius * 0.85f) continue;
                // 구슬 안에서 보이지도 않을 만큼 작은 것은 담지 않는다
                if (source.bounds.size.magnitude < InsideRadius * 0.045f) continue;
                var copy = new GameObject(source.name);
                copy.transform.SetParent(scenery, false);
                copy.transform.SetPositionAndRotation(source.transform.position - middle, source.transform.rotation);
                copy.transform.localScale = source.transform.lossyScale;
                copy.transform.localPosition = source.transform.position - middle;
                Mesh shape = source.GetComponent<MeshFilter>().sharedMesh;
                // 땅과 벼랑처럼 구슬보다 큰 것은 유리 안에 들어오는 만큼만 남긴다
                if (source.bounds.size.magnitude > InsideRadius) shape = Trim(shape, source.transform, middle, 1f / scale, $"{name}_Inside_{parts++}");
                copy.AddComponent<MeshFilter>().sharedMesh = shape;
                var renderer = copy.AddComponent<MeshRenderer>();
                renderer.sharedMaterials = source.sharedMaterials;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            scenery.localPosition = Vector3.down * SceneryDrop;
            scenery.localScale = Vector3.one * scale;
            // 작은 땅덩이의 흙과 바위 밑동
            BuildKit.Model(globe, "Earth", "Orb_Globe_Earth_" + world.Theme, Vector3.zero, 0f, m => m.Turned(Vector3.zero, Vector3.up, Soils[(int)world.Theme], 36, new Vector2(0f, -0.62f), new Vector2(0.24f, -0.58f), new Vector2(0.44f, -0.46f), new Vector2(0.6f, -0.28f), new Vector2(0.665f, -0.17f), new Vector2(0f, -0.175f)));

            Seal(globe);
            var ball = new LowPolyMesh();
            ball.Blob(Vector3.zero, Vector3.one * GlobeRadius, Color.white, Color.white, 1, 0f, 5);
            Material glass = BuildKit.GetMaterial("Orb_Glass_" + name, "PAP/Globe");
            glass.SetColor("_Tint", tint);
            glass.SetFloat("_Fill", 0.04f);
            glass.SetFloat("_Glow", 0.6f);
            BuildKit.NoShadow(BuildKit.Part(globe, "Glass", BuildKit.SaveMesh("Orb_Globe", ball.ToMesh()), glass));
            return globe.gameObject;
        }

        /// <summary>구슬 속 풍경은 바깥 섬이 사막이나 설원으로 바뀌어도 제 빛깔을 지킨다. 어느 구슬인지 그 빛깔로 알아보기 때문이다.</summary>
        public static void Seal(Transform inside)
        {
            foreach (MeshRenderer look in inside.GetComponentsInChildren<MeshRenderer>(true))
                look.sharedMaterials = look.sharedMaterials.Select(outer =>
                {
                    if (!outer.HasProperty("_Mood") || outer.name.StartsWith(SealedName)) return outer;
                    Material inner = BuildKit.GetMaterial(SealedName + outer.name, outer.shader.name);
                    inner.CopyPropertiesFromMaterial(outer);
                    inner.SetFloat("_Mood", 0f);
                    if (inner.HasProperty("_Wither")) inner.SetFloat("_Wither", 0f);
                    return inner;
                }).ToArray();
        }

        private const string SealedName = "Orb_Inside_";

        // 유리 밖으로 나가는 삼각형을 뺀 모양. unit은 구슬의 1이 펼친 땅에서 몇 미터인지다
        private static Mesh Trim(Mesh source, Transform place, Vector3 middle, float unit, string name)
        {
            Mesh mesh = Object.Instantiate(source);
            Vector3 center = middle + Vector3.up * (SceneryDrop * unit);
            float reach = GlobeRadius * 0.96f * unit;
            bool[] inside = mesh.vertices.Select(at => (place.TransformPoint(at) - center).magnitude < reach).ToArray();
            int[] corners = mesh.triangles;
            mesh.triangles = Enumerable.Range(0, corners.Length / 3).Where(i => inside[corners[i * 3]] && inside[corners[i * 3 + 1]] && inside[corners[i * 3 + 2]]).SelectMany(i => new[] { corners[i * 3], corners[i * 3 + 1], corners[i * 3 + 2] }).ToArray();
            return BuildKit.SaveMesh(name, mesh);
        }

        public static void GreatAltar(LowPolyMesh m)
        {
            Color stone = Hex("A29A8C");
            for (int tier = 0; tier < 3; tier++)
                m.Turned(new Vector3(0f, tier * 0.34f, 0f), Vector3.up, Shade(stone, 0.9f + tier * 0.06f), 40, new Vector2(0f, -0.2f), new Vector2(2.9f - tier * 0.55f, -0.2f), new Vector2(2.9f - tier * 0.55f, 0.3f), new Vector2(2.8f - tier * 0.55f, 0.36f), new Vector2(0f, 0.36f));
            for (int i = 0; i < 5; i++)
            {
                Vector3 at = Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0f, 1.02f, 1.25f);
                m.Turned(at, Vector3.up, Hex("8E8980"), 18, new Vector2(0f, 0f), new Vector2(0.4f, 0f), new Vector2(0.3f, 0.2f), new Vector2(0.42f, 0.42f), new Vector2(0.44f, 0.5f), new Vector2(0.32f, 0.48f), new Vector2(0f, 0.4f));
            }
        }
    }
}
