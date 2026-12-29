using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬마다 빠져 있는 자리. 구슬이 없으면 사방이 뜯겨 줄기만 남고, 꽂으면 섬을 빙 둘러 조각들이 차례로 맞물린다.
    /// 모양은 여기서만 정한다. 퍼즐이 걸치는 자리는 Layouts에 있다.
    /// </summary>
    public static class Sockets
    {
        private const float FlatStep = 3f, FlatRadius = 2.3f;

        private static readonly Dictionary<IslandPlan, Vector2[]> Marks = new Dictionary<IslandPlan, Vector2[]>();

        private static readonly Dictionary<string, Socket[]> Maps = new Dictionary<string, Socket[]>
        {
            // 가운데 줄기에서 가지가 뻗은 섬. 북쪽 고원까지 사방에서 깊게 뜯겼다
            ["Plain"] = new[]
            {
                Inner(V(-47.4f, -7.6f), V(-42f, -10f), V(-34f, -8.4f), V(-26.8f, -8.6f), V(-24f, -1f), V(-24.6f, 6f), V(-29.3f, 12.5f), V(-36.4f, 8.9f), V(-41f, 5.4f), V(-48f, 11.2f), V(-46.8f, 2f), V(-47f, -3f)),
                Inner(V(36f, -1f), V(41f, -4.6f), V(48f, -2f), V(49.6f, 3f), V(48.6f, 11f), V(47.6f, 5f), V(43f, 2f), V(39f, 3.6f)),
                Outer(V(-72f, -15.5f), V(-64f, -16f), V(-51.8f, -14.1f), V(-58f, -24f), V(-52f, -30f), V(-46f, -27f), V(-44f, -22f), V(-37.6f, -23.7f), V(-38f, -31f), V(-41f, -38f), V(-46f, -48f), V(-44f, -60f), V(-55f, -67f), V(-68f, -62f), V(-76f, -50f), V(-72f, -40f), V(-77f, -28f)),
                Outer(V(-58.2f, 21.1f), V(-47.6f, 26.7f), V(-46f, 37f), V(-40f, 34f), V(-34f, 35f), V(-30.8f, 27.1f), V(-23.6f, 30.7f), V(-23f, 38f), V(-26f, 45f), V(-22f, 58f), V(-30f, 70f), V(-44f, 74f), V(-58f, 68f), V(-66f, 56f), V(-64f, 45f), V(-70f, 37f), V(-64f, 30f)),
                Outer(V(-18.5f, 33.9f), V(-22f, 26.2f), V(-13f, 25f), V(1.6f, 20.4f), V(-5f, 34f), V(-5f, 39.8f), V(-3.1f, 45.3f), V(4.1f, 49.6f), V(8.6f, 60.9f), V(-3f, 66f), V(-13f, 67f), V(-20f, 61f), V(-17f, 54f), V(-21f, 45f)),
                Outer(V(20.6f, 36.2f), V(26f, 31f), V(30.1f, 25.5f), V(35.6f, 22f), V(43f, 24f), V(49f, 23f), V(52f, 26f), V(51f, 32f), V(52f, 39f), V(49f, 47f), V(43f, 53f), V(35f, 55f), V(28f, 54f), V(13.2f, 59.3f), V(17.6f, 45.2f)),
                Outer(V(60.6f, 2.4f), V(58f, -5f), V(58f, -10.1f), V(64f, -16.9f), V(73f, -14f), V(80f, -17f), V(88f, -13f), V(90f, -3f), V(83f, 4f), V(76f, 3f), V(68f, 5f)),
                Outer(V(27f, -38f), V(27f, -29f), V(27f, -22f), V(31f, -12.4f), V(38.7f, -10.6f), V(46.9f, -9.3f), V(54.8f, -19.6f), V(59.6f, -22.7f), V(67.4f, -29.8f), V(57f, -40f), V(53f, -50f), V(44f, -53f), V(36f, -50f), V(28f, -55f), V(22f, -49f), V(24f, -43f)),
                Outer(V(-13f, -32.9f), V(-12.1f, -23.5f), V(-3.8f, -28.6f), V(1f, -32.7f), V(0f, -42f), V(3f, -50f), V(-1f, -60f), V(-9f, -64f), V(-14f, -56f), V(-12f, -46f))
            },
            // 남쪽 두 만이 크게 파여 닻처럼 생긴 섬
            ["Desert"] = new[]
            {
                Inner(V(-12f, -9f), V(-6f, -12.4f), V(2.2f, -11.4f), V(18.1f, -20.8f), V(12f, -3f), V(11.4f, 3f), V(6.1f, 6.4f), V(0f, 4f), V(-5f, 5f), V(-9.3f, 4.4f), V(-12.6f, 0f)),
                Inner(V(-20f, 7f), V(-12f, 11f), V(-6f, 9f), V(-1f, 8f), V(3f, 10f), V(0f, 14f), V(-6f, 15f), V(-12f, 16f), V(-21f, 14.6f)),
                Outer(V(-76f, -14f), V(-67.8f, -3.6f), V(-49.9f, -9.5f), V(-53.9f, -25.1f), V(-49f, -26f), V(-43f, -31f), V(-36f, -29f), V(-30.5f, -30f), V(-23.4f, -25.8f), V(-12f, -18.8f), V(-7.5f, -30.9f), V(-10.2f, -42.6f), V(-20f, -47f), V(-22f, -56f), V(-36f, -62f), V(-46f, -58f), V(-58f, -64f), V(-70f, -56f), V(-68f, -44f), V(-78f, -36f), V(-82f, -24f)),
                Outer(V(23f, -40f), V(26f, -33f), V(32.7f, -33f), V(38f, -32f), V(45f, -33f), V(50f, -28f), V(58.2f, -26.7f), V(62f, -36f), V(60f, -46f), V(64f, -56f), V(54f, -64f), V(40f, -60f), V(32f, -66f), V(22f, -58f), V(25f, -48f)),
                Outer(V(-66.8f, 21.9f), V(-52.4f, 14.5f), V(-35f, 7.2f), V(-36f, 24f), V(-29.5f, 29.6f), V(-25.1f, 34f), V(-19.4f, 41.8f), V(-24f, 54f), V(-32f, 66f), V(-46f, 70f), V(-58f, 62f), V(-64f, 50f), V(-71f, 39f)),
                Outer(V(9f, 44f), V(11.5f, 35.8f), V(11f, 30f), V(16f, 25.5f), V(21f, 30f), V(20.5f, 38f), V(21f, 46f), V(16f, 55f), V(18f, 65f), V(11f, 74f), V(0f, 73f), V(-4f, 63f), V(-0.4f, 50.3f)),
                Outer(V(37f, 52f), V(32.5f, 42f), V(31.2f, 28.9f), V(34.4f, 10.3f), V(51.6f, 5f), V(59.6f, 16.6f), V(66f, 27f), V(74f, 38f), V(72f, 52f), V(62f, 60f), V(50f, 66f), V(40f, 61f))
            },
            // 강을 사이에 둔 두 강둑. 물가마다 빗살처럼 뜯겼다
            ["River"] = new[]
            {
                Inner(V(-13f, -9f), V(-6f, -12.4f), V(2.4f, -12.4f), V(14.2f, -15.5f), V(12f, -3f), V(11.4f, 3f), V(6f, 6f), V(0f, 5f), V(-5f, 3.6f), V(-9f, 4.4f), V(-12.6f, 0f)),
                Inner(V(-36.4f, 3.7f), V(-29.9f, 2.8f), V(-29f, 9.6f), V(-28.5f, 15.1f), V(-26.4f, 32.7f), V(-39.5f, 19.2f), V(-37.5f, 10.8f)),
                Inner(V(34.6f, -3.5f), V(39f, 1f), V(42f, 6.3f), V(37f, 8f), V(33f, 6f), V(32f, 2f)),
                Outer(V(-70f, -8f), V(-62f, -9f), V(-46f, -8.2f), V(-56.1f, -19.2f), V(-52f, -25f), V(-46f, -23f), V(-40f, -28f), V(-31.3f, -27f), V(-33f, -40f), V(-42f, -50f), V(-54f, -56f), V(-66f, -50f), V(-78f, -44f), V(-82f, -30f), V(-76f, -20f), V(-78f, -12f)),
                Outer(V(-73f, 4f), V(-60.9f, -4f), V(-46f, 7.2f), V(-53.7f, 20.2f), V(-64f, 23f), V(-74f, 21f), V(-82f, 14f), V(-82f, 6f)),
                Outer(V(-16.5f, -30.9f), V(-13f, -26f), V(-5.8f, -23.8f), V(-4f, -31f), V(-6f, -40f), V(-3f, -50f), V(-7f, -60f), V(-15f, -58f), V(-18f, -46f)),
                Outer(V(23f, -38f), V(27f, -30f), V(32f, -25.3f), V(39f, -23f), V(46f, -21f), V(45.3f, -5f), V(59.4f, -11.5f), V(66.1f, -14.5f), V(76f, -19f), V(74f, -30f), V(64f, -35f), V(62f, -46f), V(50f, -52f), V(40f, -48f), V(30f, -54f), V(23f, -47f)),
                Outer(V(49.5f, 1.3f), V(61.2f, 9.4f), V(72.1f, 8.5f), V(84f, 6f), V(90f, -2f), V(84f, -9f), V(74f, -7f), V(62.1f, -7.6f)),
                Outer(V(8f, 42.6f), V(13.5f, 37.8f), V(18f, 34f), V(23.4f, 36.8f), V(25.9f, 43.3f), V(27f, 52f), V(24f, 60f), V(14f, 62f), V(6f, 57f), V(-9.9f, 47.7f)),
                Outer(V(30.5f, 43.5f), V(34.8f, 36.1f), V(40.7f, 30f), V(51.8f, 32.3f), V(48f, 43f), V(47f, 52f), V(44f, 62f), V(35f, 63f), V(32f, 54f))
            },
            // 사방에서 쐐기로 갈라진 별
            ["Ice"] = new[]
            {
                Inner(V(-13f, -9f), V(-6f, -12.4f), V(2.4f, -12.4f), V(14.2f, -15.5f), V(12f, -3f), V(11.4f, 4f), V(8.3f, 14.6f), V(-1.3f, 9.2f), V(-6.2f, 12.5f), V(-12.4f, 11f), V(-12.6f, 0f)),
                Inner(V(27f, -6f), V(32f, -3f), V(38f, -4f), V(41f, 1f), V(37f, 4f), V(32f, 1.6f), V(28f, 2f)),
                Outer(V(-41f, -40f), V(-40f, -33f), V(-36f, -26f), V(-30f, -33f), V(-24f, -28f), V(-18f, -33f), V(-11f, -33f), V(-9f, -44f), V(-14f, -54f), V(-10f, -64f), V(-22f, -70f), V(-34f, -66f), V(-39f, -58f), V(-36f, -48f)),
                Outer(V(18.6f, -37.6f), V(17.1f, -22.6f), V(31.8f, -19.3f), V(36f, -28f), V(43f, -24f), V(50f, -22f), V(52.1f, -10.8f), V(62.3f, -12.5f), V(72f, -19f), V(76f, -30f), V(68f, -38f), V(66f, -48f), V(54f, -56f), V(42f, -52f), V(32f, -60f), V(22f, -54f), V(19f, -46f)),
                Outer(V(-44.6f, 0.6f), V(-52f, 10f), V(-62.9f, 10f), V(-76f, 10f), V(-90f, 13f), V(-94f, 3f), V(-86f, -6f), V(-72f, -6f), V(-56.6f, -5.5f)),
                Outer(V(-17.2f, 43f), V(-18.9f, 31.9f), V(-14.7f, 17.5f), V(-0.2f, 14f), V(17.4f, 17.8f), V(24.4f, 32.9f), V(28.7f, 47f), V(12f, 56f), V(9f, 70f), V(-4f, 75f), V(-16f, 67f), V(-12f, 54f)),
                Outer(V(43f, 33f), V(44.1f, 14.1f), V(58f, 27f), V(70f, 30f), V(82f, 37f), V(80f, 51f), V(66f, 57f), V(54f, 51f), V(40.3f, 45.7f)),
                Outer(V(53f, -2f), V(61.7f, 3.9f), V(75f, 6f), V(89f, 9f), V(94f, -2f), V(84f, -10f), V(70f, -8f), V(60.3f, -7.9f))
            },
            // 분화구를 두른, 군데군데 끊긴 고리
            ["Volcano"] = new[]
            {
                Inner(V(-13f, -9f), V(-6f, -12.4f), V(2.4f, -12.9f), V(15.4f, -16.4f), V(12f, -3f), V(11.4f, 3f), V(6.3f, 8.4f), V(0f, 5f), V(-5f, 4.1f), V(-9f, 4.4f), V(-12.6f, 0f)),
                Inner(V(-19f, 9f), V(-13f, 8f), V(-7f, 9.2f), V(-1f, 8.4f), V(3.9f, 12.4f), V(-3f, 30f), V(-10f, 24f), V(-14f, 12.6f), V(-19f, 14f)),
                Inner(V(29.7f, -15.9f), V(38.2f, -17.5f), V(48.2f, -17.9f), V(52.6f, -6.7f), V(42.7f, 1.8f), V(35.4f, -2.8f), V(28.1f, -5.8f)),
                Inner(V(17f, 5f), V(21f, 3f), V(30.8f, 4.3f), V(23f, 11f), V(17.4f, 22f), V(11f, 10.3f)),
                Outer(V(19f, -38f), V(20.2f, -28.5f), V(29f, -30f), V(35f, -32f), V(40f, -30f), V(43f, -37f), V(40f, -46f), V(43f, -54f), V(36f, -60f), V(26f, -56f), V(19f, -48f)),
                Outer(V(58f, -9f), V(57f, -3f), V(53f, 1f), V(55f, 7f), V(61f, 9f), V(62f, 16f), V(60f, 24f), V(49.2f, 37.4f), V(68f, 40f), V(80f, 44f), V(94f, 38f), V(98f, 24f), V(92f, 12f), V(94f, 0f), V(82f, -8f), V(70f, -5f)),
                Outer(V(-54f, 29f), V(-46f, 30f), V(-38.9f, 20.1f), V(-30.7f, 26.2f), V(-31f, 35f), V(-34f, 44f), V(-31f, 54f), V(-36f, 66f), V(-48f, 68f), V(-58f, 59f), V(-56f, 46f), V(-63f, 37f)),
                Outer(V(-74f, 4f), V(-64.1f, 12.4f), V(-48.6f, 14.2f), V(-41.1f, -3.2f), V(-54f, -9f), V(-64f, -9f), V(-74f, -10f), V(-82f, -6f), V(-84f, 5f), V(-79f, 11f)),
                Outer(V(-21f, -37f), V(-20f, -27.5f), V(-11.8f, -25f), V(-7f, -31f), V(-8f, -42f), V(-4f, -52f), V(-8f, -59f), V(-17f, -60f), V(-20f, -53f), V(-18f, -46f)),
                Outer(V(-45f, -38f), V(-47.9f, -27.6f), V(-38f, -28f), V(-32f, -32.6f), V(-35f, -44f), V(-32f, -53f), V(-38f, -60f), V(-46f, -57f), V(-46f, -50f))
            }
        };

        private static Socket Inner(params Vector2[] line) => new Socket(line, false);
        private static Socket Outer(params Vector2[] line) => new Socket(line, true);

        /// <summary>빠진 자리를 섬에 새기고, 판이 걸치는 땅을 평평하게 비운다.</summary>
        public static void Shape(IslandPlan plan, IsleLayout layout)
        {
            plan.Sockets.AddRange(Maps[Straits.NameOf(plan)]);
            plan.Flats.Add(new Vector3(plan.Hole.x, plan.Hole.y, plan.Hole.z));
            foreach (Board board in layout.Boards)
            {
                // 벼랑이 가까운 판도 있어서 큰 원 하나 대신 작은 원 여럿으로 덮는다
                Rect area = board.Area;
                for (float x = area.xMin + 1.5f; x < area.xMax; x += FlatStep)
                    for (float z = area.yMin + 1.5f; z < area.yMax; z += FlatStep)
                    {
                        plan.Flats.Add(new Vector3(x, z, FlatRadius));
                        plan.Bare.Add(new Vector3(x, z, FlatRadius));
                    }

                plan.AddRoom("Board_" + board.Name, area.center.x, area.center.y - 0.6f, 11f, 9.4f, layout.HeightOf(board.Level), 54f);
            }

            foreach (Socket socket in plan.Sockets.Where(piece => piece.IsOuter)) plan.AddRoom("Piece", socket.Box.center.x, socket.Box.center.y, socket.Box.width * 0.5f + 1f, socket.Box.height * 0.5f + 1f, Mathf.Max(PlainIsle.Ground, plan.Height(socket.Box.center)), 56f);
        }

        /// <summary>바깥 조각마다 큰 풍경이 서는 자리. 물가와 판과 비탈과 벼랑에서 가장 먼 곳이다. 가운데 구멍의 중심 기준</summary>
        public static Vector2[] Landmarks(IslandPlan plan)
        {
            if (Marks.TryGetValue(plan, out Vector2[] known)) return known;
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

                return best - hole;
            }).ToArray();
        }
    }
}
