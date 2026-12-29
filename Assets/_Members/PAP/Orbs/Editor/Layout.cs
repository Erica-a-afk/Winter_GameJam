using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>판의 생김새. 선돌, 미끄러지는 얼음덩이, 물에 뜬 통나무, 수레, 물길, 용암 길, 얼음판, 용암판</summary>
    public enum BoardKind { Stones, Blocks, Logs, Rails, Water, Lava, Ice, Slabs }

    /// <summary>퍼즐 판 하나. 이름이 같은 비탈의 문을 연다. h2만은 심장을 깨운다.</summary>
    public class Board
    {
        private const float WideCell = 2f, IceCell = 1.6f, SlabCell = 1.9f;

        public readonly string Name, Level;
        public readonly BoardKind Kind;
        public readonly OrbTheme Orb;
        public readonly Rect Area;
        /// <summary>선돌류는 위에서 아래로, 얼음판과 용암판은 아래에서 위로 한 줄씩</summary>
        public string[] Rows;
        public int[] Cells;
        /// <summary>수레의 처음 칸이나 물이 닿아야 하는 칸</summary>
        public Vector2Int[] Spots;
        public Vector2Int Start, Goal;

        public Board(string name, BoardKind kind, OrbTheme orb, string level, Rect area) => (Name, Kind, Orb, Level, Area) = (name, kind, orb, level, area);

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

    /// <summary>아래층에서 위층으로 오르는 비탈. 한가운데에 돌문이 있다.</summary>
    public class Step
    {
        public readonly string Name, From, To;
        public readonly Vector2 Foot, Head;

        public Step(string name, string from, string to, Vector2 foot, Vector2 head) => (Name, From, To, Foot, Head) = (name, from, to, foot, head);

        public Vector2 Middle => (Foot + Head) * 0.5f;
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
        private const float RampHalf = 2f, PondDepth = 1.4f;
        private const string Low = "F";

        public Vector2 Seat, Heart;
        public Vector2? Treasure;
        public Vector3[] Land;
        public Level[] Levels;
        public Step[] Steps;
        public Board[] Boards;
        public Vector2[][] Trails;
        public Brook[] Brooks;
        /// <summary>깊어서 들어갈 수 없는 못. x, z, 반지름</summary>
        public Vector3[] Ponds;

        public static IsleLayout Of(IslandPlan plan) => Layouts.All[plan.Name.Replace("Orb_", "")];

        public float HeightOf(string level) => level == Low ? PlainIsle.Ground : Levels.First(one => one.Name == level).Height;

        /// <summary>층, 해협의 곶, 물길, 비탈을 차례로 새기고 판이 놓일 땅을 고른다. 섬 파일은 바탕 땅과 색만 정하고 이것을 부른다. peaks는 층 위에 솟는 봉우리다.</summary>
        public void Shape(IslandPlan plan, bool isLava = false, Action peaks = null)
        {
            plan.Land = plan.Land.Concat(Land).ToArray();
            foreach (Level level in Levels) plan.Raise(level.Corners, level.Height);
            peaks?.Invoke();
            Straits.Shape(plan, this);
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
                plan.AddRoom("Step_" + step.Name, step.Middle.x, step.Middle.y, 11f, 9.4f, (HeightOf(step.From) + HeightOf(step.To)) * 0.5f, 52f);
            }

            Sockets.Shape(plan, this);
            foreach (Vector3 spot in Spots()) plan.Flats.Add(spot);
            foreach (Vector2[] trail in Trails) plan.AddTrail(0.9f, trail);
        }

        // 받침, 심장, 구슬처럼 둘레가 비어야 하는 자리
        private IEnumerable<Vector3> Spots()
        {
            yield return new Vector3(Seat.x, Seat.y, 3.2f);
            yield return new Vector3(Heart.x, Heart.y, 4.2f);
            if (Treasure is { } treasure) yield return new Vector3(treasure.x, treasure.y, 3.2f);
        }

        /// <summary>그 자리에서 가장 가까운 판까지의 거리. 판 안이면 0</summary>
        public float BoardDistance(Vector2 at) => Boards.Min(board => OrbBoards.Distance(board.Area, at));

        /// <summary>반폭 half짜리 물건을 세울 수 있는 섬 땅인지. 길, 비탈, 판, 물, 빠진 자리, 다른 물건을 모두 비킨다.</summary>
        public bool IsOpen(IslandPlan plan, Vector2 at, float half)
        {
            if (plan.SocketInside(at) > -half - 0.9f || plan.Inland(at) < half + 1f || plan.InWaterway(at) || plan.InRamp(at)) return false;
            if (BoardDistance(at) < half + 1f || plan.TrailDistance(at) < half + 0.4f || plan.BeachWeight(at, out _) > 0.2f) return false;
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
