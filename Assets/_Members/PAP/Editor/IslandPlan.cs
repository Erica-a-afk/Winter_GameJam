using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>섬의 색 모음.</summary>
    public class Palette
    {
        public bool HasEmberCracks;
        public Color Mud, SandDry, SandWet, Rock, RockLight, GroundA, GroundB, GroundC, Path, GrassDark, GrassLight;
    }

    /// <summary>
    /// 섬 하나의 설계도. 원을 이어 붙인 땅 위에 단(높이), 비탈, 협곡을 차례로 새기고,
    /// 가파른 곳과 물가를 따라 거북이용 투명 벽과 걸을 수 있는 자리를 계산한다. 좌표는 모두 섬 기준이다.
    /// </summary>
    public class IslandPlan
    {
        private const float GridStep = 0.5f;
        private const float WallStep = 0.5f;
        // 물가의 벽에서 이만큼 안에 바다가 있어야 뛰어내릴 수 있다
        private const float SeaReach = 4.5f;
        private const float WalkStep = 0.55f;
        // 지하의 방바닥이 이보다 높아지면 벽으로 본다
        private const float CaveRise = 0.7f;
        private const float CoastMargin = 1f;
        private const float MaxSlope = 0.72f;
        private const float LowestGround = 1.75f;
        private const float RampEnds = 0.4f;
        // 디딤돌 바깥으로 땅이 더 나오는 너비. 좁으면 계단 끝을 밟다가 빠진다
        private const float RampShoulder = 0.8f;
        // 디딤돌 밑의 땅을 꺼뜨리는 깊이
        private const float RampSink = 0.25f;
        private const float RampClearEnds = 1.3f;
        private const float RampClearSide = 0.5f;
        private const float TurtleRadius = 0.36f;
        private const float SeaFloor = -6f;
        private const float SeaSlope = 0.62f;
        private const float HoleFloor = -4f;

        private class Feature
        {
            public Func<Vector2, float> Weight;
            public Func<Vector2, float> Height;
        }

        public class Ramp
        {
            public Vector2 A, B;
            public float HeightA, HeightB, HalfWidth;
        }

        /// <summary>벽을 비워 두는 길. 다리가 놓이는 자리다.</summary>
        public class Passage
        {
            public Vector2 A, B;
            public float HalfWidth;
        }

        public class Trail
        {
            public Vector2[] Points;
            public float HalfWidth;
        }

        /// <summary>고정 카메라 하나가 비추는 구역.</summary>
        public class Room
        {
            public string Name;
            public Vector2 Center, Half;
            public float Height, Pitch;
            public bool IsIndoor;
            /// <summary>이 화면을 붙들고 있을 구역의 반쪽 크기. 비워 두면 비추는 넓이와 같다</summary>
            public Vector2? Zone;
            /// <summary>그 구역의 가운데가 화면 가운데에서 비켜난 정도</summary>
            public Vector2 ZoneOffset;
            /// <summary>화면에 두는 여유와, 구역 가운데에서 남쪽으로 내려 비추는 거리</summary>
            public float Margin = 1.08f, Lower;
        }

        /// <summary>처음에는 닫혀 있는 구역.</summary>
        public class Locked
        {
            public string Name;
            public Vector2 Center;
            /// <summary>들어오는 길목이 있는 구역. 처음부터 열린 땅이면 null</summary>
            public string Parent;
            public Func<Vector2, bool> Contains;
        }

        public class Obstacle
        {
            public Vector2 Center, Half;
            public float Yaw;
            /// <summary>문이나 부서지는 벽처럼 나중에 사라지는 것</summary>
            public bool IsTemporary;
        }

        public string Name;
        public Vector2 Center;
        public int Seed;
        public float BaseHeight;
        public float CoastNoise = 1.3f;
        public float Dunes;
        public Palette Colors;
        public Vector3[] Land; // x, z, 반지름
        /// <summary>해안선이 파고들면 안 되는 자리. 안쪽으로 들어온 거리를 돌려준다. IsMerged면 조각이 붙었을 때만 땅이다</summary>
        public readonly List<(Func<Vector2, float> Inside, bool IsMerged)> Firm = new List<(Func<Vector2, float>, bool)>();
        public Vector2 BeachIn, BeachOut;
        public float BeachHalfWidth = 5f;
        /// <summary>바다 쪽으로 갈수록 벌어지는 정도. 0이면 곧은 해변</summary>
        public float BeachFlare;
        /// <summary>소품의 종류를 빌려 올 섬 이름. 비우면 자기 이름</summary>
        public string Theme;
        /// <summary>소품을 얼마나 더 빽빽하게 놓는지</summary>
        public float Density = 1f;

        public readonly List<Ramp> Ramps = new List<Ramp>();
        public readonly List<Passage> Passages = new List<Passage>();
        public readonly List<Trail> Trails = new List<Trail>();
        public readonly List<Room> Rooms = new List<Room>();
        public readonly List<Locked> LockedAreas = new List<Locked>();
        public readonly List<Obstacle> Obstacles = new List<Obstacle>();
        /// <summary>바닷가 흔들림을 없애 거리가 정확해야 하는 곳. 돌을 던져 넘기는 해협.</summary>
        public readonly List<Vector2> Calm = new List<Vector2>();
        /// <summary>굴곡 없이 평평하고 소품도 놓지 않는 곳. 다리 끝, 문, 퍼즐 자리. x, z, 반지름</summary>
        public readonly List<Vector3> Flats = new List<Vector3>();
        /// <summary>바위나 나무가 끼어들면 안 되는 물길과 그 반폭</summary>
        public readonly List<(Vector2[] Line, float HalfWidth)> Waterways = new List<(Vector2[], float)>();
        /// <summary>돌을 깔아 풀이 나지 않는 원. x, z, 반지름</summary>
        public readonly List<Vector3> Paved = new List<Vector3>();
        /// <summary>판석을 깐 네모난 자리. 풀이 돌을 뚫고 나오지 않고 길돌도 겹치지 않는다</summary>
        public readonly List<Rect> Floors = new List<Rect>();
        /// <summary>이미 깔린 디딤돌. 나중에 까는 길돌이 겹치지 않게 한다. x, z, 반지름</summary>
        public readonly List<Vector3> Stones = new List<Vector3>();
        /// <summary>걸어 들어갈 수 없는 원. x, z, 반지름</summary>
        public readonly List<Vector3> Closed = new List<Vector3>();
        /// <summary>물이 들어온 뒤 초록이 되는 정도</summary>
        public Func<Vector2, float> Green;
        /// <summary>말라붙은 강바닥인 정도</summary>
        public Func<Vector2, float> Bed;
        /// <summary>이보다 높은 땅은 강바닥 색으로 칠하지 않는다</summary>
        public float BedTop = 1.6f;
        /// <summary>바다 없이 바위 속을 파낸 지하면 그 전체 넓이. 땅 위의 섬이면 null</summary>
        public Rect? Cave;
        /// <summary>해변에서 걸어서는 닿지 않는, 따로 떨어진 땅의 시작 자리</summary>
        public readonly List<Vector2> Starts = new List<Vector2>();
        /// <summary>나중에 메워지는 자리처럼, 땅에서는 알 수 없지만 물건이 놓여도 되는 곳과 그 구역</summary>
        public readonly List<(Vector3 Point, string Zone)> Rests = new List<(Vector3, string)>();
        /// <summary>벼랑이라도 바위를 세우지 않는 자리(x, z, 반지름). 레일과 수레가 바위에 가리지 않게 한다.</summary>
        public readonly List<Vector3> Bare = new List<Vector3>();
        /// <summary>벽 선이 구불거리는 정도. 0이면 반듯한 방이 된다</summary>
        public Func<Vector2, float> Rough;
        /// <summary>자리마다 땅에 덧칠하는 색</summary>
        public Func<Vector3, Color> Tint;

        /// <summary>섬에서 빠져 있는 자리들. 바깥 자리는 섬 밖까지 넓어지는 땅이라 IsCut이 아닐 때만 섬에 붙는다</summary>
        public readonly List<Socket> Sockets = new List<Socket>();
        /// <summary>가운데 구멍의 중심과 대략의 반지름. 퍼즐 자리를 재는 기준이다</summary>
        public Vector3 Hole;
        /// <summary>구슬을 꽂기 전의 모습. 빠진 자리가 모두 비어 있다</summary>
        public bool IsCut;
        /// <summary>물이 마르면 바닥까지 내려갈 수 있는 자리. 평소에는 비워 둔다</summary>
        public Func<Vector2, bool> Dry;

        private readonly List<Feature> features = new List<Feature>();
        // 이미 새긴 땅을 그 높이에서 얕게 파는 것들
        private readonly List<Feature> dips = new List<Feature>();

        // ---------------------------------------------------------------- 설계 도구

        public static float Smooth(float t) => Mathf.SmoothStep(0f, 1f, t);
        public static Vector2 V(float x, float z) => new Vector2(x, z);

        public void Box(Vector2 center, Vector2 half, float height, float edge = 1f)
        {
            Add(p =>
            {
                Vector2 d = new Vector2(Mathf.Abs(p.x - center.x) - half.x, Mathf.Abs(p.y - center.y) - half.y);
                float outside = Vector2.Max(d, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(d.x, d.y), 0f);
                return Smooth(0.5f - (outside + Wobble(p)) / edge);
            }, _ => height);
        }

        public void Disc(Vector2 center, float radius, float height, float edge = 1f) =>
            Add(p => Smooth(0.5f - (Vector2.Distance(p, center) - radius + Wobble(p)) / edge), _ => height);

        /// <summary>둘러싼 선 안쪽을 통째로 한 높이로 올린 층. 가장자리는 벼랑이 된다.</summary>
        public void Raise(Vector2[] corners, float height, float edge = 1f)
        {
            var area = new Socket(corners, false);
            Add(p => area.Away(p) > edge + 1f ? 0f : Smooth(0.5f + (area.Inside(p) - Wobble(p) * 0.6f) / edge), _ => height);
        }

        /// <summary>층을 넘나드는 얕은 골. 땅의 높낮이를 그대로 따라가며 depth만큼만 판다.</summary>
        public void Dip(Vector2[] line, float halfWidth, float depth, float edge = 1.4f)
        {
            Vector2[] smooth = IslandSite.Smoothed(line, 1f).ToArray();
            dips.Add(new Feature { Weight = p => Smooth(0.5f - (LineDistance(p, smooth) - halfWidth + Wobble(p) * 0.4f) / edge), Height = _ => depth });
        }

        /// <summary>뾰족한 봉우리. foot은 봉우리가 선 땅의 높이이고, 비우면 섬의 바닥이다.</summary>
        public void Peak(Vector2 center, float radius, float height, float power = 1.2f, float? foot = null)
        {
            float ground = foot ?? BaseHeight;
            Add(p => Vector2.Distance(p, center) < radius ? 1f : 0f, p =>
            {
                float angle = Mathf.Atan2(p.y - center.y, p.x - center.x);
                float r = Vector2.Distance(p, center) / radius * (1f + 0.09f * Mathf.Sin(angle * 5f + Seed) + 0.05f * Mathf.Sin(angle * 11f));
                return ground + (height - ground) * Mathf.Pow(Mathf.Clamp01(1f - r), power);
            });
        }

        public void Cut(Vector2[] line, float halfWidth, float height, float edge = 0.9f) =>
            Add(p => Smooth(0.5f - (LineDistance(p, line) - halfWidth + Wobble(p) * 0.7f) / edge), _ => height);

        public void AddRamp(Vector2 a, float heightA, Vector2 b, float heightB, float halfWidth = 2f)
        {
            Ramps.Add(new Ramp { A = a, B = b, HeightA = heightA, HeightB = heightB, HalfWidth = halfWidth });
            Add(p =>
            {
                float t = Project(p, a, b, out float side);
                float ends = Smooth((Mathf.Min(t, 1f - t) * Vector2.Distance(a, b) + 0.5f) / 0.5f);
                return ends * Smooth((halfWidth + RampShoulder - Mathf.Abs(side)) / 0.7f);
            }, p =>
            {
                float t = Project(p, a, b, out float side), end = Mathf.Min(t, 1f - t) * Vector2.Distance(a, b);
                // 디딤돌 밑의 땅은 조금 꺼뜨려서 모래나 풀이 돌 위로 올라오지 않게 한다. 거북이는 IslandDresser가 까는 비탈을 밟는다
                float sink = RampSink * Smooth((halfWidth + 0.2f - Mathf.Abs(side)) / 0.4f) * Smooth(end / 0.6f);
                return Mathf.Lerp(heightA, heightB, Mathf.Clamp01(t)) - sink;
            });
        }

        public void AddRoom(string name, float x, float z, float halfX, float halfZ, float height, float pitch = 54f, bool isIndoor = false) =>
            Rooms.Add(new Room { Name = name, Center = V(x, z), Half = V(halfX, halfZ), Height = height, Pitch = pitch, IsIndoor = isIndoor });

        public void Lock(string name, float x, float z, float halfX, float halfZ, string parent = null) =>
            Lock(name, V(x, z), p => Mathf.Abs(p.x - x) < halfX && Mathf.Abs(p.y - z) < halfZ, parent);

        /// <summary>네모로 나눌 수 없는 구역은 안쪽인지 묻는 식으로 정한다.</summary>
        public void Lock(string name, Vector2 center, Func<Vector2, bool> contains, string parent = null) =>
            LockedAreas.Add(new Locked { Name = name, Center = center, Contains = contains, Parent = parent });

        public void AddTrail(float halfWidth, params Vector2[] points) => Trails.Add(new Trail { Points = points, HalfWidth = halfWidth });

        public void AddPassage(Vector2 a, Vector2 b, float halfWidth) => Passages.Add(new Passage { A = a, B = b, HalfWidth = halfWidth });

        private void Add(Func<Vector2, float> weight, Func<Vector2, float> height) => features.Add(new Feature { Weight = weight, Height = height });

        private float Wobble(Vector2 p) =>
            (0.42f * Mathf.Sin(p.x * 0.55f + Seed) * Mathf.Sin(p.y * 0.62f + Seed * 1.7f) + 0.2f * Mathf.Sin(p.x * 1.5f + p.y * 1.1f + Seed * 2f)) * (Rough == null ? 1f : Rough(p));

        private static float Project(Vector2 p, Vector2 a, Vector2 b, out float side)
        {
            Vector2 way = b - a;
            float length = way.magnitude;
            way /= length;
            Vector2 offset = p - a;
            side = offset.x * way.y - offset.y * way.x;
            return Vector2.Dot(offset, way) / length;
        }

        public static float LineDistance(Vector2 p, Vector2[] line)
        {
            float best = float.MaxValue;
            for (int i = 0; i < line.Length - 1; i++)
            {
                Vector2 way = line[i + 1] - line[i];
                float t = Mathf.Clamp01(Vector2.Dot(p - line[i], way) / way.sqrMagnitude);
                best = Mathf.Min(best, Vector2.Distance(p, line[i] + way * t));
            }

            return best;
        }

        // ---------------------------------------------------------------- 높이

        /// <summary>해안선에서 안쪽으로 들어온 거리. 음수면 바다.</summary>
        public float Inland(Vector2 p)
        {
            if (Cave != null) return 50f;
            float calm = 1f;
            foreach (Vector2 spot in Calm) calm = Mathf.Min(calm, Smooth((Vector2.Distance(p, spot) - 7f) / 6f));

            float blend = 0.01f + 4f * calm, inland = float.MinValue;
            foreach (Vector3 blob in Land)
            {
                float d = blob.z - Vector2.Distance(p, new Vector2(blob.x, blob.y));
                if (inland < -1000f) { inland = d; continue; }
                float h = Mathf.Max(blend - Mathf.Abs(inland - d), 0f) / blend;
                inland = Mathf.Max(inland, d) + h * h * blend * 0.25f;
            }

            if (!IsCut)
                foreach (Socket socket in Sockets)
                {
                    // 조각이 너무 멀어 땅에 보탬이 없으면 재지 않는다
                    if (!socket.IsOuter || -socket.Away(p) < inland - blend) continue;
                    float d = socket.Inside(p), h = Mathf.Max(blend - Mathf.Abs(inland - d), 0f) / blend;
                    inland = Mathf.Max(inland, d) + h * h * blend * 0.25f;
                }

            float noise = (Mathf.PerlinNoise(p.x * 0.11f + Seed * 13f, p.y * 0.11f + 60f) - 0.5f) * 2.2f
                        + (Mathf.PerlinNoise(p.x * 0.34f + 20f, p.y * 0.34f + Seed * 5f) - 0.5f) * 0.9f;
            inland += noise * CoastNoise * calm;
            foreach ((Func<Vector2, float> inside, bool isMerged) in Firm)
                if (!isMerged || !IsCut) inland = Mathf.Max(inland, inside(p));
            return inland;
        }

        public float BeachWeight(Vector2 p, out float height)
        {
            float t = Project(p, BeachIn, BeachOut, out float side);
            float inner = InnerBeachHeight;
            if (Cave != null)
            {
                height = inner;
                return 0f;
            }

            height = t < 0.45f ? Mathf.Lerp(inner, 0.35f, Smooth(t / 0.45f)) : Mathf.LerpUnclamped(0.35f, -1.3f, (t - 0.45f) / 0.55f);
            // 만처럼 벌어진 해변은 안쪽 끝도 둥글게 휜다
            float curve = BeachFlare * (0.0011f * side * side + (BeachFlare > 0f ? 0.012f * Mathf.Sin(side * 0.9f + Seed) : 0f));
            float ends = Smooth((t - curve) * Vector2.Distance(BeachIn, BeachOut) / 1f + 0.5f);
            float half = BeachHalfWidth + BeachFlare * Mathf.Clamp(t - 0.3f, -0.4f, 0.7f) + 0.6f * Mathf.Sin(t * 9f + Seed);
            return ends * Smooth((1.3f - t) / 0.5f) * Smooth((half - Mathf.Abs(side)) / 1.6f);
        }

        private float InnerBeachHeight { get; set; }

        /// <summary>모든 땅을 새긴 뒤 한 번 부른다.</summary>
        public void Finish() => InnerBeachHeight = Relief(BeachIn);

        private float Relief(Vector2 p)
        {
            float height = BaseHeight;
            foreach (Feature feature in features)
            {
                float weight = feature.Weight(p);
                if (weight > 0f) height = Mathf.Lerp(height, feature.Height(p), weight);
            }

            foreach (Feature dip in dips) height -= dip.Weight(p) * dip.Height(p);
            return height;
        }

        public float Height(Vector2 p)
        {
            float d = Inland(p), height;
            if (d < 0f) height = Mathf.Max(d * SeaSlope, SeaFloor - 0.2f);
            else
            {
                height = Relief(p);
                float roll = Cave != null ? 0f : (Mathf.PerlinNoise(p.x * 0.17f + Seed, p.y * 0.17f + 9f) - 0.5f) * 0.22f;
                if (Dunes > 0f) roll += Dunes * Mathf.Pow(Mathf.Sin(p.x * 0.26f + p.y * 0.48f + Mathf.Sin(p.x * 0.3f) * 0.8f) * 0.5f + 0.5f, 2f);
                foreach (Vector3 flat in Flats) roll *= Smooth(Vector2.Distance(p, new Vector2(flat.x, flat.y)) - flat.z);
                // 계단과 그 위아래 발치에는 모래 언덕이 쌓이지 않는다
                foreach (Ramp ramp in Ramps) roll *= Smooth((LineDistance(p, new[] { ramp.A, ramp.B }) - ramp.HalfWidth - 0.5f) / 1.5f);
                height = (height + roll) * (height > 0f ? Smooth(d / 0.9f) : 1f);
            }

            float weight = BeachWeight(p, out float beach);
            if (weight > 0f && d > -12f) height = Mathf.Lerp(height, beach, weight);
            if (!IsCut || Sockets.Count == 0) return height;
            return Mathf.Lerp(height, Mathf.Min(height, HoleFloor), Smooth(0.5f + SocketInside(p) / 1.1f));
        }

        /// <summary>빠진 자리의 테두리에서 안쪽으로 들어온 거리. 음수면 섬에 남은 땅이거나 바다다.</summary>
        public float SocketInside(Vector2 p)
        {
            float best = -50f;
            foreach (Socket socket in Sockets)
                if (-socket.Away(p) > best) best = Mathf.Max(best, socket.Inside(p));
            return best < -12f ? best : best - Wobble(p) * 1.2f - (Mathf.PerlinNoise(p.x * 0.34f + Seed, p.y * 0.34f + 40f) - 0.5f) * 1.6f;
        }

        /// <summary>빠진 자리의 테두리를 따라가는 선분들. level만큼 안쪽을 지난다.</summary>
        public void SocketEdge(float level, float step, Action<Vector2, Vector2> onSegment) => Contour(SocketInside, level, step, 6f, onSegment);

        /// <summary>빠진 자리의 테두리에서 섬 쪽을 가리키는 방향</summary>
        public Vector2 SocketOutward(Vector2 p) =>
            new Vector2(SocketInside(p - V(0.4f, 0f)) - SocketInside(p + V(0.4f, 0f)), SocketInside(p - V(0f, 0.4f)) - SocketInside(p + V(0f, 0.4f))).normalized;

        public bool IsPaved(Vector2 p) => SocketInside(p) > -1.4f || Paved.Exists(spot => Vector2.Distance(p, new Vector2(spot.x, spot.y)) < spot.z) || Floors.Exists(floor => floor.Contains(p));

        /// <summary>반지름이 radius인 돌을 다른 돌과 겹치지 않게 놓을 수 있으면 자리를 차지하고 true.</summary>
        public bool ClaimStone(Vector2 p, float radius)
        {
            if (IsPaved(p) || Stones.Exists(stone => Vector2.Distance(p, new Vector2(stone.x, stone.y)) < stone.z + radius)) return false;
            Stones.Add(new Vector3(p.x, p.y, radius));
            return true;
        }

        public Vector3 OnGround(Vector2 p, float lift = 0f) => new Vector3(p.x, Height(p) + lift, p.y);

        private Vector2 Gradient(Vector2 p, float step = 0.3f) =>
            new Vector2(Height(p + V(step, 0f)) - Height(p - V(step, 0f)), Height(p + V(0f, step)) - Height(p - V(0f, step))) / (2f * step);

        // ---------------------------------------------------------------- 걸을 수 있는 곳

        /// <summary>양수면 거북이가 걸을 수 있다. 0인 곳을 따라 투명 벽을 세운다.</summary>
        public float Walkable(Vector2 p)
        {
            foreach (Passage passage in Passages)
            {
                float t = Project(p, passage.A, passage.B, out float side);
                if (t > 0f && t < 1f && Mathf.Abs(side) < passage.HalfWidth) return Mathf.Min(1f, passage.HalfWidth - Mathf.Abs(side) + 0.1f);
            }

            // 계단은 옆 벼랑의 가파름에 휩쓸려 막히면 안 된다
            foreach (Ramp ramp in Ramps)
            {
                float inside = RampInside(ramp, p, RampEnds);
                if (inside > 0f) return Mathf.Min(1f, inside + 0.1f);
            }

            float open = MaxSlope - Gradient(p).magnitude;
            float beachSide = Project(p, BeachIn, BeachOut, out float lateral);
            bool onBeach = beachSide > 0f && beachSide < 1.2f && Mathf.Abs(lateral) < BeachHalfWidth;
            open = Mathf.Min(open, onBeach ? Mathf.Min(BeachHalfWidth - 0.9f - Mathf.Abs(lateral), (1.2f - beachSide) * 5f) : Inland(p) - CoastMargin);
            // 강바닥, 협곡 바닥처럼 평평해도 내려가면 안 되는 낮은 곳
            if (!onBeach && (Dry == null || !Dry(p))) open = Mathf.Min(open, Height(p) - LowestGround);
            // 지하에서는 방 바깥의 평평한 바위 천장 위도 걸을 수 없다
            if (Cave != null) open = Mathf.Min(open, IslandPlans.Ground + CaveRise - Height(p));
            foreach (Vector3 closed in Closed) open = Mathf.Min(open, Vector2.Distance(p, new Vector2(closed.x, closed.y)) - closed.z);
            return open;
        }

        public Rect Bounds
        {
            get
            {
                if (Cave != null) return Cave.Value;
                Vector2 min = Vector2.one * float.MaxValue, max = Vector2.one * float.MinValue;
                foreach (Vector3 blob in Land)
                {
                    min = Vector2.Min(min, new Vector2(blob.x - blob.z, blob.y - blob.z));
                    max = Vector2.Max(max, new Vector2(blob.x + blob.z, blob.y + blob.z));
                }

                foreach (Socket socket in Sockets)
                {
                    if (!socket.IsOuter) continue;
                    min = Vector2.Min(min, socket.Box.min);
                    max = Vector2.Max(max, socket.Box.max);
                }

                return Rect.MinMaxRect(min.x - 3f, min.y - 3f, max.x + 3f, max.y + 3f);
            }
        }

        /// <summary>걸을 수 있는 땅의 경계를 따라 세운 벽.</summary>
        /// <summary>isSea를 정하면 바다로 뛰어내리는 물가의 벽(true)이나 그 밖의 벽(false)만 세운다.</summary>
        public Mesh BuildWalls(bool? isSea = null)
        {
            var mesh = new LowPolyMesh();
            Contour(Walkable, 0f, WallStep, 2f, (a, b) =>
            {
                if (isSea != null && IsSeaEdge((a + b) * 0.5f, Vector2.Perpendicular(b - a).normalized) != isSea) return;
                Vector3 a0 = new Vector3(a.x, -2f, a.y), b0 = new Vector3(b.x, -2f, b.y), up = Vector3.up * 18f;
                mesh.Quad(a0, b0, b0 + up, a0 + up, Color.white);
                mesh.Quad(a0, a0 + up, b0 + up, b0, Color.white);
            });
            return mesh.ToMesh();
        }

        // 걸을 수 있는 땅의 가장자리에서 바깥으로 곧장 나아가면 다시 땅을 밟지 않고 바다에 떨어지는지
        private bool IsSeaEdge(Vector2 at, Vector2 side)
        {
            Vector2 way = Walkable(at + side * WallStep) < Walkable(at - side * WallStep) ? side : -side;
            for (float d = WallStep; d < SeaReach; d += WallStep)
            {
                if (Walkable(at + way * d) > 0f) return false;
                if (Inland(at + way * d) < 0f) return true;
            }

            return false;
        }

        // 격자 값이 level을 지나는 선분들을 찾는다
        private void Contour(Func<Vector2, float> field, float level, float step, float margin, Action<Vector2, Vector2> onSegment)
        {
            Rect area = Bounds;
            int nx = Mathf.CeilToInt((area.width + margin * 2f) / step), nz = Mathf.CeilToInt((area.height + margin * 2f) / step);
            var values = new float[nx + 1, nz + 1];
            Vector2 P(int x, int z) => new Vector2(area.xMin - margin + x * step, area.yMin - margin + z * step);
            for (int x = 0; x <= nx; x++)
                for (int z = 0; z <= nz; z++) values[x, z] = field(P(x, z)) - level;

            var cuts = new Vector2[2];
            var corner = new Vector2[3];
            var value = new float[3];
            for (int x = 0; x < nx; x++)
            {
                for (int z = 0; z < nz; z++)
                {
                    for (int half = 0; half < 2; half++)
                    {
                        corner[0] = P(x, z); value[0] = values[x, z];
                        corner[1] = P(x + 1, z + 1); value[1] = values[x + 1, z + 1];
                        corner[2] = half == 0 ? P(x + 1, z) : P(x, z + 1);
                        value[2] = half == 0 ? values[x + 1, z] : values[x, z + 1];
                        int found = 0;
                        for (int e = 0; e < 3 && found < 2; e++)
                        {
                            float a = value[e], b = value[(e + 1) % 3];
                            if (a > 0f == b > 0f) continue;
                            cuts[found++] = Vector2.Lerp(corner[e], corner[(e + 1) % 3], a / (a - b));
                        }

                        if (found == 2 && (cuts[0] - cuts[1]).sqrMagnitude > 1e-6f) onSegment(cuts[0], cuts[1]);
                    }
                }
            }
        }

        /// <summary>해변에서 걸어서(잠긴 구역 포함) 닿는 자리와 그 자리가 속한 잠긴 구역 번호.</summary>
        public void BakeWalk(List<Vector3> points, List<int> zones)
        {
            var seen = new HashSet<Vector2Int>();
            var queue = new Queue<Vector2Int>();
            foreach (Vector2 spot in Starts.Prepend(BeachIn))
            {
                var start = Vector2Int.RoundToInt(spot / WalkStep);
                if (seen.Add(start)) queue.Enqueue(start);
            }

            Rect area = Bounds;
            while (queue.Count > 0)
            {
                Vector2Int cell = queue.Dequeue();
                Vector2 p = (Vector2)cell * WalkStep;
                if (!area.Contains(p)) continue;
                if (cell.x % 2 == 0 && cell.y % 2 == 0 && Walkable(p) > 0.12f && Height(p) > 0.25f && !InPassage(p) && !IsBlocked(p, 0.55f))
                {
                    points.Add(OnGround(p));
                    zones.Add(ZoneAt(p));
                }

                foreach (Vector2Int step in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                    if (!seen.Contains(cell + step) && IsOpen(p + (Vector2)step * (WalkStep * 0.5f)) && IsOpen((Vector2)(cell + step) * WalkStep) && seen.Add(cell + step)) queue.Enqueue(cell + step);
            }
        }

        private bool IsOpen(Vector2 p) => Walkable(p) > 0f && !IsBlocked(p, TurtleRadius, true);

        private int ZoneAt(Vector2 p)
        {
            // 안쪽 구역을 나중에 적으므로 뒤에서부터 찾는다
            for (int i = LockedAreas.Count - 1; i >= 0; i--)
                if (LockedAreas[i].Contains(p)) return i;

            return -1;
        }

        // 계단 옆선까지 남은 거리. 바깥이면 음수
        private static float RampInside(Ramp ramp, Vector2 p, float ends)
        {
            float t = Project(p, ramp.A, ramp.B, out float side) * Vector2.Distance(ramp.A, ramp.B);
            return t < -ends || t > Vector2.Distance(ramp.A, ramp.B) + ends ? -1f : ramp.HalfWidth - Mathf.Abs(side);
        }

        /// <summary>계단과 그 위아래 발치. 바위나 나무를 놓지 않는다.</summary>
        public bool InRamp(Vector2 p)
        {
            foreach (Ramp ramp in Ramps)
                if (RampInside(ramp, p, RampClearEnds) > -RampClearSide) return true;
            return false;
        }

        public bool InWaterway(Vector2 p)
        {
            foreach ((Vector2[] line, float halfWidth) in Waterways)
                if (LineDistance(p, line) < halfWidth) return true;
            return false;
        }

        public bool InPassage(Vector2 p)
        {
            foreach (Passage passage in Passages)
            {
                float t = Project(p, passage.A, passage.B, out float side);
                if (t > 0f && t < 1f && Mathf.Abs(side) < passage.HalfWidth + 0.3f) return true;
            }

            return false;
        }

        public bool IsBlocked(Vector2 p, float margin, bool permanentOnly = false)
        {
            foreach (Obstacle obstacle in Obstacles)
            {
                if (permanentOnly && obstacle.IsTemporary) continue;
                Vector2 offset = p - obstacle.Center;
                float angle = obstacle.Yaw * Mathf.Deg2Rad, cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
                float x = offset.x * cos - offset.y * sin, z = offset.x * sin + offset.y * cos;
                if (Mathf.Abs(x) < obstacle.Half.x + margin && Mathf.Abs(z) < obstacle.Half.y + margin) return true;
            }

            return false;
        }

        public float TrailDistance(Vector2 p)
        {
            float best = float.MaxValue;
            foreach (Trail trail in Trails) best = Mathf.Min(best, LineDistance(p, trail.Points) - trail.HalfWidth);
            return best;
        }

        /// <summary>해변에서 바닷물이 시작되는 자리.</summary>
        public Vector2 Shore
        {
            get
            {
                for (float t = 0f; t < 1f; t += 0.01f)
                    if (Height(Vector2.Lerp(BeachIn, BeachOut, t)) < 0.02f) return Vector2.Lerp(BeachIn, BeachOut, t);
                return BeachOut;
            }
        }

        // ---------------------------------------------------------------- 지형 메시

        public Mesh BuildTerrain()
        {
            var mesh = new LowPolyMesh();
            Rect area = Bounds;
            const float skirt = 11f;
            int nx = Mathf.CeilToInt((area.width + skirt * 2f) / GridStep), nz = Mathf.CeilToInt((area.height + skirt * 2f) / GridStep);
            var random = new System.Random(Seed);
            var points = new Vector3[nx + 1, nz + 1];
            for (int x = 0; x <= nx; x++)
            {
                for (int z = 0; z <= nz; z++)
                {
                    var p = new Vector2(area.xMin - skirt + x * GridStep + Range(random, -0.14f, 0.14f), area.yMin - skirt + z * GridStep + Range(random, -0.14f, 0.14f));
                    points[x, z] = OnGround(p);
                }
            }

            var normals = new Vector3[nx + 1, nz + 1];
            var colors = new Color[nx + 1, nz + 1];
            var greens = new float[nx + 1, nz + 1];
            var covers = new Vector2[nx + 1, nz + 1];
            for (int x = 0; x <= nx; x++)
            {
                for (int z = 0; z <= nz; z++)
                {
                    Vector3 across = points[Mathf.Min(x + 1, nx), z] - points[Mathf.Max(x - 1, 0), z];
                    Vector3 along = points[x, Mathf.Min(z + 1, nz)] - points[x, Mathf.Max(z - 1, 0)];
                    normals[x, z] = Vector3.Cross(along, across).normalized;
                    if (points[x, z].y < SeaFloor) continue;
                    var p = new Vector2(points[x, z].x, points[x, z].z);
                    colors[x, z] = Shade(GroundColor(points[x, z], normals[x, z], out covers[x, z]), Occlusion(points, x, z, nx, nz));
                    // 지나다닐 흙길은 풀에 덮이지 않는다
                    greens[x, z] = Green == null ? 0f : Mathf.Clamp01(Green(p)) * (1f - 0.9f * Smooth(0.75f - TrailDistance(p)));
                }
            }

            for (int x = 0; x < nx; x++)
            {
                for (int z = 0; z < nz; z++)
                {
                    bool diagonal = Mathf.Abs(points[x, z].y - points[x + 1, z + 1].y) <= Mathf.Abs(points[x, z + 1].y - points[x + 1, z].y);
                    if (diagonal)
                    {
                        Face(x, z, x, z + 1, x + 1, z + 1);
                        Face(x, z, x + 1, z + 1, x + 1, z);
                    }
                    else
                    {
                        Face(x, z, x, z + 1, x + 1, z);
                        Face(x, z + 1, x + 1, z + 1, x + 1, z);
                    }
                }
            }

            return mesh.ToMesh(true);

            void Face(int ax, int az, int bx, int bz, int cx, int cz)
            {
                Vector3 a = points[ax, az], b = points[bx, bz], c = points[cx, cz];
                if (a.y < SeaFloor && b.y < SeaFloor && c.y < SeaFloor) return;
                Vector3 flat = Vector3.Cross(b - a, c - a).normalized;
                // 비탈은 각지게, 평지는 매끈하게
                float hard = Mathf.InverseLerp(0.9f, 0.65f, flat.y);
                mesh.GroundTri(a, b, c, Mix(ax, az), Mix(bx, bz), Mix(cx, cz), colors[ax, az], colors[bx, bz], colors[cx, cz], greens[ax, az], greens[bx, bz], greens[cx, cz], covers[ax, az], covers[bx, bz], covers[cx, cz]);
                Vector3 Mix(int x, int z) => Vector3.Slerp(normals[x, z], flat, hard);
            }
        }

        // 주변이 높을수록 어둡다. 절벽 밑과 골짜기에 그늘이 진다
        private static float Occlusion(Vector3[,] points, int x, int z, int nx, int nz)
        {
            float hidden = 0f;
            for (int i = 0; i < 16; i++)
            {
                float angle = i * Mathf.PI / 4f, reach = i < 8 ? 2f : 5f;
                int sx = Mathf.Clamp(x + Mathf.RoundToInt(Mathf.Cos(angle) * reach), 0, nx), sz = Mathf.Clamp(z + Mathf.RoundToInt(Mathf.Sin(angle) * reach), 0, nz);
                hidden += Mathf.Clamp01((points[sx, sz].y - points[x, z].y) / (reach * GridStep * 1.6f));
            }

            return 1f - 0.62f * Mathf.Clamp01(hidden / 16f * 1.5f);
        }

        // cover는 (흙길이나 강바닥, 모래)의 양. 셰이더가 이 값으로 재질을 섞는다
        public Color GroundColor(Vector3 at, Vector3 normal, out Vector2 cover)
        {
            var p = new Vector2(at.x, at.z);
            float noise = Mathf.PerlinNoise(p.x * 0.09f + Seed * 7f, p.y * 0.09f + 40f) * 0.65f + Mathf.PerlinNoise(p.x * 0.3f, p.y * 0.3f + Seed * 11f) * 0.35f;
            float fine = Mathf.PerlinNoise(p.x * 1.1f + 90f, p.y * 1.1f + Seed * 3f);

            Color ground = noise < 0.5f ? Color.Lerp(Colors.GroundA, Colors.GroundB, Smooth(noise * 2.4f - 0.2f)) : Color.Lerp(Colors.GroundB, Colors.GroundC, Smooth((noise - 0.5f) * 3f));
            float trail = TrailDistance(p) + (fine - 0.5f) * 1.1f;
            ground = Color.Lerp(ground, Shade(Colors.Path, 0.9f + fine * 0.2f), Smooth(0.6f - trail));

            Color sand = Color.Lerp(Colors.SandWet, Colors.SandDry, Smooth((at.y - 0.05f) / 0.45f));
            float beach = BeachWeight(p, out _) * Smooth((1.25f - at.y + (fine - 0.5f) * 0.6f) / 0.5f + 0.5f);
            if (at.y < 0.1f) beach = 1f;
            ground = Color.Lerp(ground, sand, beach);

            float bed = Bed != null && at.y < BedTop ? Mathf.Clamp01(Bed(p)) : 0f;
            ground = Color.Lerp(ground, Shade(Colors.Mud, 0.72f + fine * 0.3f), bed);
            cover = new Vector2(Mathf.Max(Smooth(0.6f - trail), bed), beach * (1f - bed));

            Color rock = Color.Lerp(Colors.Rock, Colors.RockLight, fine * 0.5f + Mathf.Clamp01(at.y / 6f) * 0.5f);
            Color color = Color.Lerp(ground, rock, Mathf.InverseLerp(0.86f, 0.7f, normal.y));
            if (Colors.HasEmberCracks && at.y > 1.4f && normal.y > 0.9f && trail > 0.6f)
            {
                float vein = Mathf.Abs(Mathf.PerlinNoise(p.x * 0.16f + 7f, p.y * 0.16f + 3f) - 0.5f);
                float heat = Smooth(1f - vein / 0.022f) * Smooth((Mathf.PerlinNoise(p.x * 0.07f, p.y * 0.07f + 50f) - 0.42f) * 6f);
                // 갈라진 용암 틈(GimmickIslands의 Fissures) 둘레가 그을린 자국. 땅 자체는 빛나지 않는다
                color = Color.Lerp(color, Hex("2A1E1C"), heat * 0.7f);
            }

            if (Tint != null) return color * Tint(at);
            return at.y < 0f ? Shade(color, Mathf.Lerp(0.75f, 0.5f, -at.y / 5f)) : color;
        }

        // ---------------------------------------------------------------- 섬 선택 고리

        public Mesh BuildHoverRing()
        {
            var mesh = new LowPolyMesh();
            const float width = 1.3f;
            Contour(Inland, -2.6f, 1.2f, 6f, (a, b) =>
            {
                Vector2 middle = (a + b) * 0.5f;
                Vector2 outward = new Vector2(Inland(middle - V(0.3f, 0f)) - Inland(middle + V(0.3f, 0f)), Inland(middle - V(0f, 0.3f)) - Inland(middle + V(0f, 0.3f))).normalized;
                Vector2 along = Vector2.Perpendicular(outward);
                if (Vector2.Dot(b - a, along) < 0f) (a, b) = (b, a);
                float start = Mathf.Atan2(middle.y, middle.x) * 40f, length = Vector2.Distance(a, b);
                mesh.FlowQuad(At(a), At(a + outward * width), At(b + outward * width), At(b), new Vector2(0, start), new Vector2(1, start), new Vector2(1, start + length), new Vector2(0, start + length));
            });
            return mesh.ToMesh();

            Vector3 At(Vector2 p) => new Vector3(p.x, 0.35f, p.y);
        }

        // ---------------------------------------------------------------- 절벽 바위 자리

        /// <summary>가파른 비탈을 따라 고르게 뽑은 자리. 위 높이와 아래 높이, 비탈 방향을 함께 준다.</summary>
        public void EachCliff(float spacing, Action<Vector2, float, float, Vector2> onCliff)
        {
            Rect area = Bounds;
            var random = new System.Random(Seed + 77);
            var taken = new List<Vector2>();
            const float step = 0.6f;
            for (float x = area.xMin; x < area.xMax; x += step)
            {
                for (float z = area.yMin; z < area.yMax; z += step)
                {
                    var p = new Vector2(x + Range(random, -0.25f, 0.25f), z + Range(random, -0.25f, 0.25f));
                    // 반듯하게 돌을 쌓은 방에는 거친 암벽을 세우지 않는다
                    if (Inland(p) < 0.05f || (Rough != null && Rough(p) < 0.1f)) continue;
                    Vector2 slope = Gradient(p, 0.45f);
                    if (slope.magnitude < 1.5f) continue;
                    Vector2 up = slope.normalized;
                    float high = Height(p + up * 1.1f), low = Height(p - up * 1.1f);
                    if (high - low < 1.1f || InPassage(p) || InRamp(p) || Bare.Exists(spot => Vector2.Distance(p, new Vector2(spot.x, spot.y)) < spot.z) || InWaterway(p) || BeachWeight(p, out _) > 0.35f) continue;
                    if (taken.Exists(other => (other - p).sqrMagnitude < spacing * spacing)) continue;
                    taken.Add(p);
                    onCliff(p, high, Mathf.Max(low, -0.8f), up);
                }
            }
        }
    }
}
