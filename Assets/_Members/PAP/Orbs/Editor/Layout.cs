using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>판의 생김새. 선돌, 수레, 물길, 용암 길, 얼음판, 용암판, 두 섬의 장치가 섞인 판</summary>
    public enum BoardKind { Stones, Rails, Water, Lava, Ice, Slabs, Mix }

    /// <summary>
    /// 퍼즐 판 하나. 이름은 이음매(a, b, c)와 구슬이고, 한 이음매의 판 다섯은 같은 자리를 번갈아 쓴다.
    /// 섬과 구슬이 같으면 그 장치만의 판, 다르면 두 장치가 섞인 복합 판이다.
    /// </summary>
    public class Board
    {
        private const float WideCell = 2f, IceCell = 1.6f, SlabCell = 1.9f;

        /// <summary>Opens는 풀면 열리는 것. 비탈의 이름이거나, 새 구슬의 우리(orb)거나, 심장 조각의 우리(shard)다</summary>
        public readonly string Name, Level, Opens;
        public readonly BoardKind Kind;
        public readonly OrbTheme Orb;
        public readonly Rect Area;
        /// <summary>선돌류는 위에서 아래로, 얼음판과 용암판과 복합 판은 아래에서 위로 한 줄씩</summary>
        public string[] Rows;
        public int[] Cells;
        /// <summary>수레의 처음 칸이나 물이 닿아야 하는 칸</summary>
        public Vector2Int[] Spots;
        public Vector2Int Start;
        /// <summary>복합 판에서는 바위 수레가 들이받을 누름쇠이고, 없으면 음수다</summary>
        public Vector2Int Goal = -Vector2Int.one;
        /// <summary>복합 판에서 섞인 두 장치의 첫 글자. P 선돌, D 수레, R 물길, I 얼음, V 용암</summary>
        public string Pair;
        /// <summary>복합 판의 선로. 칸마다 x, y, 이어진 방향</summary>
        public int[] Links = new int[0];
        public Vector2Int[] Stones = new Vector2Int[0], Carts = new Vector2Int[0];
        /// <summary>Spots마다 물이나 용암이 닿으면 바뀌는 자리의 글자</summary>
        public string Regions = "";

        public Board(string name, BoardKind kind, OrbTheme orb, string level, Rect area, string opens) => (Name, Kind, Orb, Level, Area, Opens) = (name, kind, orb, level, area, opens);

        /// <summary>이음매의 차례. a, b, c가 0, 1, 2다</summary>
        public int Seam => Name[0] - 'a';

        public float Cell => Kind == BoardKind.Ice ? IceCell : Kind == BoardKind.Slabs ? SlabCell : WideCell;
        /// <summary>남서쪽 구석 칸의 가운데. 섬 기준이다</summary>
        public Vector2 Corner => Area.min + Vector2.one * (Cell * 0.5f);
        public Vector2 At(Vector2Int cell) => Corner + (Vector2)cell * Cell;
    }

    /// <summary>둘러싼 선 안쪽이 모두 같은 높이인 층</summary>
    public class Level
    {
        public readonly string Name;
        public readonly float Height;
        public readonly Vector2[] Corners;

        public Level(string name, float height, params Vector2[] corners) => (Name, Height, Corners) = (name, height, corners);
    }

    /// <summary>아래층에서 위층으로 오르는 비탈. 중간에 쇠창살 문이 있다.</summary>
    public class Step
    {
        public readonly string Name, From, To;
        public readonly Vector2 Foot, Head;
        /// <summary>비탈의 어디쯤에 문이 섰는지. 문을 여는 판에 가까운 쪽이다</summary>
        private readonly float gate;

        public Step(string name, string from, string to, Vector2 foot, Vector2 head, float gate) => (Name, From, To, Foot, Head, this.gate) = (name, from, to, foot, head, gate);

        public Vector2 Gate => Vector2.Lerp(Foot, Head, gate);
        public float Yaw => Mathf.Atan2(Head.x - Foot.x, Head.y - Foot.y) * Mathf.Rad2Deg;
    }

    /// <summary>땅을 얕게 파며 흐르는 물이나 용암. 벼랑을 만나면 폭포가 된다.</summary>
    public class Brook
    {
        public readonly float HalfWidth;
        public readonly Vector2[] Line;

        public Brook(float halfWidth, params Vector2[] line) => (HalfWidth, Line) = (halfWidth, line);
    }

    /// <summary>섬 하나의 층과 비탈과 판. 숫자는 Layouts에 있고, 여기서는 그것을 땅에 새긴다.</summary>
    public class IsleLayout
    {
        public const float BrookDepth = 0.4f, LavaBed = 0.7f;
        // 비탈 가운데와 판 가장자리에서 물가까지 적어도 이만큼은 땅이다
        private const float StepShore = 4.4f, BoardShore = 3.2f;
        private const float RampHalf = 2f, PondDepth = 1.4f, HoleRadius = 5f, DropHalf = 1.4f;
        // 비탈 화면. 문과 비탈 양 끝이 들어올 만큼만 넓다
        private const float StepHalfX = 9.6f, StepHalfZ = 7.4f;
        // 구슬을 꽂는 동안의 화면. 받침이 한가운데에 온다. 받침 앞이 그늘지거나 나무에 가리지 않게 남쪽도 비운다
        private const float SeatHalfX = 8.6f, SeatHalfZ = 6.4f, SeatZoneX = 4.6f, SeatZoneZ = 3.6f, SeatZoneBack = 0.7f, SeatFront = 3.4f;
        private const string Low = "F";
        // 판 둘레에서 풀과 길돌을 비우는 너비
        private const float FloorEdge = 0.45f;

        public Vector2 Seat, Heart;
        public Vector2? Treasure;
        /// <summary>이음매마다 하나씩, 심장 조각을 가둔 우리</summary>
        public Vector2[] Shards;
        public Vector3[] Land;
        public Level[] Levels;
        public Step[] Steps;
        public Board[] Boards;
        public Vector2[][] Trails;
        /// <summary>위층에서 바닷가로 뛰어내리는 지름길. 위와 아래의 자리이고, 벼랑이라 거꾸로 오를 수는 없다</summary>
        public Vector2[][] Drops;
        public Brook[] Brooks;
        /// <summary>깊어서 들어갈 수 없는 못. x, z, 반지름</summary>
        public Vector3[] Ponds;

        /// <summary>거북이 굴의 입구. 둘씩 짝이고 앞은 받침 곁, 뒤는 던지는 곳 곁이다. 땅을 고를 때 Burrows가 빈자리를 찾아 채운다</summary>
        public BurrowSite[] Burrows = Array.Empty<BurrowSite>();
        /// <summary>지름길(s)을 연 판이 굴까지 하나 더 여는지. 아니면 그 판은 지름길 문만 연다</summary>
        public bool HasSecondBurrow = true;
        /// <summary>지름길 계단(g3, s)의 문이 안쪽에서 다가가면 열리는지. 아니면 판을 풀어야만 열린다</summary>
        public bool HasLatches = true;

        public static IsleLayout Of(IslandPlan plan) => Layouts.All[plan.Name.Replace("Orb_", "")];

        public float HeightOf(string level) => level == Low ? PlainIsle.Ground : Levels.First(one => one.Name == level).Height;

        /// <summary>층, 해협의 곶, 물길, 비탈을 차례로 새기고 판이 놓일 땅을 고른다. 섬 파일은 바탕 땅과 색만 정하고 이것을 부른다. peaks는 층 위에 솟는 봉우리다.</summary>
        public void Shape(IslandPlan plan, bool isLava = false, Action peaks = null)
        {
            plan.Land = Land;
            Vector2 heartOfHole = Boards.First(board => board.Seam == 0).Area.center;
            plan.Hole = new Vector3(heartOfHole.x, heartOfHole.y, HoleRadius);
            foreach (Level level in Levels) plan.Raise(level.Corners, level.Height);
            peaks?.Invoke();
            Straits.Shape(plan);
            // 땅이 끊긴 물 위를 지나는 비탈과, 해안선이 모서리를 파먹는 판의 밑을 땅으로 채운다. 비우면 계단과 돌판만 허공에 떠서 거북이가 빠진다
            foreach (Step step in Steps)
            {
                Vector2[] line = { step.Foot, step.Head };
                plan.Firm.Add((p => StepShore - LineDistance(p, line), false));
            }

            foreach (Rect area in Boards.GroupBy(board => board.Seam).Select(seam => seam.First().Area)) plan.Firm.Add((p => BoardShore - OrbBoards.Distance(area, p), true));
            foreach (Vector3 pond in Ponds)
            {
                Vector2 middle = V(pond.x, pond.y);
                plan.Disc(middle, pond.z, plan.Height(middle) - PondDepth, 1.5f);
                plan.Closed.Add(new Vector3(pond.x, pond.y, pond.z - 0.2f));
                plan.Waterways.Add((new[] { middle, middle + V(0.1f, 0f) }, pond.z + 0.9f));
            }

            foreach (Brook brook in Brooks)
            {
                plan.Dip(brook.Line, brook.HalfWidth, isLava ? LavaBed : BrookDepth);
                plan.Waterways.Add((brook.Line, brook.HalfWidth + 0.7f));
                if (isLava) plan.Closed.AddRange(IslandSite.Smoothed(brook.Line, 1.2f).Select(at => new Vector3(at.x, at.y, brook.HalfWidth + 0.4f)));
            }

            foreach (Step step in Steps)
            {
                plan.AddRamp(step.Foot, HeightOf(step.From), step.Head, HeightOf(step.To), RampHalf);
                plan.AddRoom("Step_" + step.Name, (step.Foot.x + step.Head.x) * 0.5f, (step.Foot.y + step.Head.y) * 0.5f, StepHalfX, StepHalfZ, (HeightOf(step.From) + HeightOf(step.To)) * 0.5f, 52f);
            }

            foreach (Vector2[] drop in Drops)
            {
                plan.AddPassage(drop[0], drop[1], DropHalf);
                plan.Flats.Add(new Vector3(drop[0].x, drop[0].y, 1.8f));
                plan.Flats.Add(new Vector3(drop[1].x, drop[1].y, 2.6f));
            }

            Sockets.Shape(plan, this);
            Burrows = Array.Empty<BurrowSite>();
            Burrows = BurrowSite.Find(plan, this);
            plan.AddRoom("Seat", Seat.x, Seat.y, SeatHalfX, SeatHalfZ, HeightOf(Low), 54f, true);
            plan.Rooms[^1].Zone = V(SeatZoneX, SeatZoneZ);
            // 받침 앞뒤에 서도 옆 판의 화면에 밀리지 않게 맨 앞에 둔다. 판 둘레까지는 넘보지 않는다
            plan.Rooms[^1].ZoneOffset = V(0f, SeatZoneBack);
            plan.Rooms.Insert(0, plan.Rooms[^1]);
            plan.Rooms.RemoveAt(plan.Rooms.Count - 1);
            foreach (Vector3 spot in Spots()) plan.Flats.Add(spot);
            foreach (Rect area in Boards.Select(board => board.Area).Distinct()) plan.Floors.Add(Rect.MinMaxRect(area.xMin - FloorEdge, area.yMin - FloorEdge, area.xMax + FloorEdge, area.yMax + FloorEdge));
            foreach (Vector2[] trail in Trails) plan.AddTrail(0.9f, trail);
        }

        // 받침, 심장, 구슬처럼 둘레가 비어야 하는 자리
        private IEnumerable<Vector3> Spots()
        {
            yield return new Vector3(Seat.x, Seat.y, 3.8f);
            yield return new Vector3(Seat.x, Seat.y - SeatFront, 2.6f);
            yield return new Vector3(Heart.x, Heart.y, 4.2f);
            if (Treasure is { } treasure) yield return new Vector3(treasure.x, treasure.y, 3.2f);
            foreach (Vector2 shard in Shards) yield return new Vector3(shard.x, shard.y, 2.9f);
            foreach (BurrowSite burrow in Burrows)
                foreach (Vector2 mouth in burrow.Mouths)
                {
                    yield return new Vector3(mouth.x, mouth.y, BurrowSite.Radius);
                    yield return new Vector3(mouth.x, mouth.y - BurrowSite.Front, 1.3f);
                }
        }

        /// <summary>돌받침이 실제로 덮는 자리(x, z, 반지름). 바닥돌을 겹쳐 깔면 같은 높이의 면끼리 지글거린다</summary>
        public IEnumerable<Vector3> Footprints()
        {
            yield return new Vector3(Seat.x, Seat.y, 2.3f);
            yield return new Vector3(Heart.x, Heart.y, 2.7f);
            if (Treasure is { } treasure) yield return new Vector3(treasure.x, treasure.y, 2.9f);
            foreach (Vector2 shard in Shards) yield return new Vector3(shard.x, shard.y, 2.2f);
            foreach (BurrowSite burrow in Burrows)
                foreach (Vector2 mouth in burrow.Mouths) yield return new Vector3(mouth.x, mouth.y, 2f);
        }

        /// <summary>받침, 심장, 우리처럼 비워 둔 자리까지의 거리. 그 안이면 음수</summary>
        public float SpotDistance(Vector2 at) => Spots().Min(spot => Vector2.Distance(at, V(spot.x, spot.y)) - spot.z);

        /// <summary>그 자리에서 가장 가까운 판까지의 거리. 판 안이면 0</summary>
        public float BoardDistance(Vector2 at) => Boards.Min(board => OrbBoards.Distance(board.Area, at));

        /// <summary>반폭 half짜리 물건을 세울 수 있는 섬 땅인지. 길, 비탈, 판, 물, 빠진 자리, 다른 물건을 모두 비킨다.</summary>
        public bool IsOpen(IslandPlan plan, Vector2 at, float half)
        {
            if (plan.SocketInside(at) > -half - 0.9f || plan.Inland(at) < half + 1f || plan.InWaterway(at) || plan.InRamp(at)) return false;
            if (BoardDistance(at) < half + 2.2f || plan.TrailDistance(at) < half + 0.4f || plan.BeachWeight(at, out _) > 0.2f) return false;
            if (Spots().Any(spot => Vector2.Distance(at, V(spot.x, spot.y)) < spot.z + half) || Steps.Any(step => LineDistance(at, new[] { step.Foot, step.Head }) < half + 3.2f)) return false;
            if (plan.Bare.Any(spot => Vector2.Distance(at, V(spot.x, spot.y)) < spot.z + half) || plan.Closed.Any(spot => Vector2.Distance(at, V(spot.x, spot.y)) < spot.z + half)) return false;
            if (plan.IsBlocked(at, half + 0.9f)) return false;
            float ground = plan.Height(at);
            for (int i = 0; i < 8; i++)
                if (Mathf.Abs(plan.Height(at + V(Mathf.Cos(i * 0.785f), Mathf.Sin(i * 0.785f)) * (half + 0.4f)) - ground) > 0.5f) return false;
            return ground > 1.8f;
        }

        /// <summary>바라는 자리에서 가장 가까운 빈자리. 없으면 null</summary>
        public Vector2? FindOpen(IslandPlan plan, Vector2 at, float half, float farthest = 26f)
        {
            for (float reach = 0f; reach <= farthest; reach += 0.9f)
            {
                int count = Mathf.Max(1, Mathf.CeilToInt(reach * 5f));
                for (int i = 0; i < count; i++)
                {
                    float angle = i * Mathf.PI * 2f / count + reach;
                    Vector2 spot = at + V(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                    if (IsOpen(plan, spot, half)) return spot;
                }
            }

            return null;
        }
    }
}
