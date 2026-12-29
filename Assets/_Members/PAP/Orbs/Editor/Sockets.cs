using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬마다 빠져 있는 자리. 이음매 셋(가운데 하나, 바깥 둘)이 뜯겨 있고, 구슬을 꽂으면 세 곳에 조각이 맞물리며 퍼즐이 나온다.
    /// 모양은 여기서만 정한다. 퍼즐이 걸치는 자리는 Layouts에 있다.
    /// </summary>
    public static class Sockets
    {
        private const float FlatStep = 3f, FlatRadius = 2.3f;
        // 판 둘레에서 비워 두는 너비. 섬에 저절로 나는 덤불이 판에 드나드는 길을 막지 않는다
        private const float Border = 0.6f;
        // 이보다 좁은 자리에는 큰 풍경을 세우지 않는다
        private const float LeastRoom = 2.6f;
        // 이음매 화면. 판에 딱 맞추고, 판이 여는 것이 가까이 있으면 그것까지 담는다
        private const float ViewMargin = 1.3f, ViewReach = 7f, MostX = 11.4f, MostZ = 8.8f, ViewPitch = 54f;

        private static readonly Dictionary<IslandPlan, Vector3[]> Marks = new Dictionary<IslandPlan, Vector3[]>();

        private static readonly Dictionary<string, Socket[]> Maps = new Dictionary<string, Socket[]>
        {
            // 남쪽 골짜기, 동쪽 물가, 북쪽 고원의 벼랑이 뜯겼다
            ["Plain"] = new[]
            {
                Inner(V(-22.4f, -9.4f), V(-24.2f, -7.9f), V(-24.4f, -5.9f), V(-24.9f, -2.3f), V(-27.9f, -0.9f), V(-31.6f, -0.4f), V(-32.8f, -4.5f), V(-32.7f, -7.4f), V(-33.1f, -9.4f), V(-33.4f, -11.7f), V(-33.2f, -14.8f), V(-31f, -16.8f), V(-27.9f, -16.4f), V(-25.1f, -16.1f), V(-20.3f, -17f), V(-21.2f, -12.2f)),
                Outer(V(25.3f, -15f), V(25.2f, -12.8f), V(24.6f, -10.2f), V(23.2f, -6.9f), V(19.8f, -7f), V(16.9f, -7.8f), V(15.8f, -10.9f), V(14.3f, -12.7f), V(14.6f, -15f), V(15.2f, -16.9f), V(12.8f, -22.1f), V(17.2f, -21.5f), V(19.8f, -22.3f), V(22.9f, -22.4f), V(24.4f, -19.6f), V(24.9f, -17.1f)),
                Outer(V(-17.3f, 26.4f), V(-18.8f, 30.4f), V(-24f, 30.7f), V(-26.1f, 31.5f), V(-28.3f, 31.4f), V(-30.1f, 30.8f), V(-32.1f, 30.3f), V(-36.1f, 29.7f), V(-36.5f, 26.4f), V(-37.5f, 22.6f), V(-34.3f, 20.4f), V(-29.7f, 23f), V(-28.3f, 23.2f), V(-26.7f, 22.7f), V(-24.5f, 22.7f), V(-22.9f, 24.2f))
            },
            // 남쪽 물가 두 곳과 서쪽 메사의 가장자리가 뜯겼다
            ["Desert"] = new[]
            {
                Inner(V(8.8f, -12.5f), V(2.2f, -10.5f), V(0.9f, -9.1f), V(-0.6f, -8.1f), V(-2.5f, -8.5f), V(-4f, -8.8f), V(-9f, -5.9f), V(-10.8f, -9f), V(-11.5f, -12.5f), V(-10.6f, -15.8f), V(-6.9f, -16.9f), V(-4.1f, -16.4f), V(-2.5f, -16.2f), V(-0.8f, -16.4f), V(2f, -16.9f), V(6.8f, -16.3f)),
                Outer(V(40.8f, -12.9f), V(39.8f, -9.3f), V(35.2f, -9f), V(33.2f, -8.2f), V(31.3f, -7.9f), V(29.8f, -9.2f), V(28.6f, -10.2f), V(23.4f, -9.6f), V(20.5f, -12.9f), V(21.8f, -16.8f), V(27.6f, -16.6f), V(29.7f, -16.8f), V(31.3f, -17.1f), V(33.2f, -17.5f), V(35.5f, -17.1f), V(39.4f, -16.2f)),
                Outer(V(-33.6f, 11.9f), V(-33.8f, 14.2f), V(-32.8f, 18.4f), V(-36.3f, 19.3f), V(-39.4f, 19.6f), V(-42.2f, 18.8f), V(-44f, 16.5f), V(-44f, 13.8f), V(-44.4f, 11.9f), V(-44.7f, 9.7f), V(-44.7f, 6.6f), V(-42.7f, 3.8f), V(-39.4f, 3.1f), V(-36.5f, 4.9f), V(-36.5f, 9f), V(-35.2f, 10.2f))
            },
            // 남쪽 물가, 동쪽 단, 북쪽 벼랑이 뜯겼다
            ["River"] = new[]
            {
                Inner(V(8.3f, -12.3f), V(3f, -10.6f), V(1.5f, -9.6f), V(0.4f, -8.4f), V(-1.2f, -7f), V(-3.2f, -7.4f), V(-9f, -4.5f), V(-9.3f, -8.9f), V(-9.7f, -12.3f), V(-9f, -15.5f), V(-5.4f, -16.5f), V(-2.8f, -16.2f), V(-1.2f, -16.3f), V(0.6f, -16.7f), V(3.6f, -17.1f), V(8.3f, -16.2f)),
                Outer(V(42.8f, -6f), V(43.6f, -3.5f), V(43.4f, -0.1f), V(40.9f, 2.1f), V(37.6f, 2.3f), V(35.3f, -0.4f), V(33.7f, -2.1f), V(32.2f, -3.8f), V(32.6f, -6f), V(32.9f, -7.9f), V(30.5f, -13f), V(34.4f, -13.6f), V(37.6f, -12.7f), V(40.3f, -12.7f), V(42.7f, -11.1f), V(42.4f, -8f)),
                Outer(V(-6.7f, 22.4f), V(-9.9f, 25.9f), V(-14f, 26.7f), V(-16.4f, 26.8f), V(-18.2f, 26.4f), V(-19.7f, 26.1f), V(-21.7f, 25.9f), V(-26.3f, 25.8f), V(-27.7f, 22.4f), V(-27.4f, 18.6f), V(-23f, 17.6f), V(-20.2f, 17.6f), V(-18.2f, 19.4f), V(-17f, 19.6f), V(-14.7f, 18.9f), V(-11.7f, 19.7f))
            },
            // 골짜기 한가운데, 서쪽 빙벽, 동북쪽 고원이 뜯겼다
            ["Ice"] = new[]
            {
                Inner(V(13.3f, -10.1f), V(12.9f, -7.9f), V(12.7f, -5f), V(11.3f, -1.1f), V(7.6f, -1.1f), V(5.8f, -5.7f), V(4.4f, -6.9f), V(2.5f, -8f), V(2.1f, -10.1f), V(1.8f, -12.5f), V(0.9f, -16.8f), V(4.8f, -16.8f), V(7.6f, -16.4f), V(10.2f, -16.4f), V(12.9f, -15.4f), V(13.8f, -12.7f)),
                Outer(V(-31.3f, -6.1f), V(-31.4f, -4.5f), V(-31.2f, -2.1f), V(-32.8f, -0.1f), V(-35.3f, 2.9f), V(-38.7f, 2.2f), V(-40.8f, -0.6f), V(-40.6f, -3.9f), V(-40.1f, -6.1f), V(-39.9f, -8f), V(-40.1f, -10.9f), V(-38.2f, -13f), V(-35.3f, -13.9f), V(-32.3f, -13.3f), V(-28.9f, -12.5f), V(-28.4f, -9f)),
                Outer(V(39.6f, 21.8f), V(38.7f, 24.7f), V(35.8f, 26f), V(33.4f, 26.2f), V(31.6f, 26.8f), V(29.5f, 26.9f), V(27f, 26.4f), V(20.9f, 26.2f), V(25.6f, 21.8f), V(26.7f, 19.8f), V(28.2f, 18.4f), V(30.1f, 18.3f), V(31.6f, 18.3f), V(34.5f, 14.6f), V(38.3f, 15.1f), V(39.2f, 18.6f))
            },
            // 산기슭, 서쪽 어깨, 분화구 옆 고원이 뜯겼다
            ["Volcano"] = new[]
            {
                Inner(V(15.2f, -9.1f), V(14.8f, -7f), V(15.2f, -3.6f), V(13.6f, 0.4f), V(9.7f, -0.6f), V(7.1f, -2.8f), V(6.9f, -6.3f), V(5.5f, -7.4f), V(3.2f, -9.1f), V(3f, -11.9f), V(2.6f, -16.2f), V(7f, -15.6f), V(9.7f, -15.6f), V(12.6f, -16f), V(15.2f, -14.6f), V(15.7f, -11.6f)),
                Outer(V(-26.1f, 3f), V(-25.2f, 6.2f), V(-26.8f, 9f), V(-30.5f, 8.8f), V(-32.9f, 9.5f), V(-35.6f, 9.7f), V(-38f, 8.1f), V(-38.4f, 5.3f), V(-38.4f, 3f), V(-38.9f, 0.5f), V(-39f, -3.2f), V(-36.9f, -6.7f), V(-32.9f, -4f), V(-30.6f, -2.5f), V(-30.2f, 0.4f), V(-29.4f, 1.6f)),
                Outer(V(33f, 23.3f), V(32.1f, 26.5f), V(28.9f, 27.8f), V(26f, 27f), V(24.5f, 26.8f), V(23f, 27f), V(20.3f, 27.6f), V(15.3f, 27.2f), V(13.5f, 23.3f), V(19f, 21f), V(20.8f, 19.6f), V(23.2f, 20.1f), V(24.5f, 20.3f), V(26.1f, 19.4f), V(30.2f, 17.7f), V(33.1f, 19.8f))
            }
        };

        // 판을 풀 때 거북이가 서는 둘레
        private const float BoardApron = 2f;

        private static Socket Inner(params Vector2[] line) => new Socket(line, false);
        private static Socket Outer(params Vector2[] line) => new Socket(line, true);

        /// <summary>빠진 자리를 섬에 새기고, 판이 걸치는 땅을 평평하게 비운다.</summary>
        public static void Shape(IslandPlan plan, IsleLayout layout)
        {
            plan.Sockets.AddRange(Maps[Straits.NameOf(plan)]);
            plan.Flats.Add(new Vector3(plan.Hole.x, plan.Hole.y, plan.Hole.z));
            foreach (IGrouping<int, Board> seam in layout.Boards.GroupBy(board => board.Seam))
            {
                // 벼랑이 가까운 판도 있어서 큰 원 하나 대신 작은 원 여럿으로 덮는다. 판 둘레 한 칸까지 비운다
                Rect area = seam.First().Area;
                for (float x = area.xMin - Border; x < area.xMax + Border + FlatStep; x += FlatStep)
                    for (float z = area.yMin - Border; z < area.yMax + Border + FlatStep; z += FlatStep)
                    {
                        var spot = new Vector3(Mathf.Min(x, area.xMax + Border), Mathf.Min(z, area.yMax + Border), FlatRadius);
                        plan.Flats.Add(spot);
                        plan.Bare.Add(spot);
                    }

                Rect view = Rect.MinMaxRect(area.xMin - ViewMargin, area.yMin - ViewMargin, area.xMax + ViewMargin, area.yMax + ViewMargin);
                foreach (Vector2 prize in PrizesNear(layout, seam))
                    view = Rect.MinMaxRect(Mathf.Min(view.xMin, prize.x - 1.6f), Mathf.Min(view.yMin, prize.y - 1.6f), Mathf.Max(view.xMax, prize.x + 1.6f), Mathf.Max(view.yMax, prize.y + 1.6f));
                // 판을 푸는 동안에는 옆 화면으로 넘어가지 않고 판 전체가 보인다
                Vector2 half = V(Mathf.Min(MostX, view.width * 0.5f), Mathf.Min(MostZ, view.height * 0.5f));
                Vector2 middle = V(Mathf.Clamp(view.center.x, area.xMax + ViewMargin - half.x, area.xMin - ViewMargin + half.x), Mathf.Clamp(view.center.y, area.yMax + ViewMargin - half.y, area.yMin - ViewMargin + half.y));
                plan.AddRoom("Seam_" + seam.Key, middle.x, middle.y, half.x, half.y, layout.HeightOf(seam.First().Level), ViewPitch, true);
                plan.Rooms[^1].Zone = area.size * 0.5f + V(BoardApron, BoardApron);
                plan.Rooms[^1].ZoneOffset = area.center - middle;
            }
        }

        /// <summary>이음매의 판들이 여는 것 가운데 판과 한 화면에 담을 만큼 가까운 것</summary>
        public static IEnumerable<Vector2> PrizesNear(IsleLayout layout, IEnumerable<Board> seam) =>
            seam.Select(board => PrizeOf(layout, board)).Distinct().Where(prize => OrbBoards.Distance(seam.First().Area, prize) < ViewReach);

        /// <summary>그 판을 풀면 열리는 것이 선 자리</summary>
        public static Vector2 PrizeOf(IsleLayout layout, Board board) => board.Opens switch
        {
            "shard" => layout.Shards[board.Seam],
            "orb" => layout.Treasure.Value,
            _ => layout.Steps.First(step => step.Name == board.Opens).Gate
        };

        /// <summary>바깥 조각마다 큰 풍경이 서는 자리. 물가와 판과 비탈과 벼랑에서 가장 먼 곳이다. 가운데 구멍의 중심 기준이고 z는 둘레에 남은 너비다. 좁은 조각에는 없다</summary>
        public static Vector3[] Landmarks(IslandPlan plan)
        {
            if (Marks.TryGetValue(plan, out Vector3[] known)) return known;
            IsleLayout layout = IsleLayout.Of(plan);
            var hole = new Vector2(plan.Hole.x, plan.Hole.y);
            float Room(Socket socket, Vector2 at)
            {
                float room = Mathf.Min(Mathf.Min(socket.Inside(at), layout.BoardDistance(at)), layout.Steps.Min(step => LineDistance(at, new[] { step.Foot, step.Head })) - 2f);
                if (room < 1f || plan.InWaterway(at)) return room - 50f;
                float ground = plan.Height(at);
                for (int i = 0; i < 16; i++)
                    if (Mathf.Abs(plan.Height(at + V(Mathf.Cos(i * 0.785f), Mathf.Sin(i * 0.785f)) * (i < 8 ? 3f : 5f)) - ground) > 0.7f) room -= i < 8 ? 3f : 0.8f;
                return room;
            }

            return Marks[plan] = plan.Sockets.Where(piece => piece.IsOuter).Select(socket =>
            {
                Vector2 best = socket.Box.center;
                float most = Room(socket, best);
                for (float x = socket.Box.xMin; x < socket.Box.xMax; x += 1.5f)
                    for (float z = socket.Box.yMin; z < socket.Box.yMax; z += 1.5f)
                    {
                        float room = Room(socket, V(x, z));
                        if (room > most) (best, most) = (V(x, z), room);
                    }

                return new Vector3(best.x - hole.x, best.y - hole.y, most);
            }).Where(mark => mark.z > LeastRoom).ToArray();
        }
    }
}
