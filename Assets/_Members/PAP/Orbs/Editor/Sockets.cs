using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬마다 빠져 있는 자리. 구슬을 꽂으면 네 조각이 한꺼번에 솟아 맞물리고, 바깥 조각은 섬 밖까지 넓어진다.
    /// 모양과 퍼즐이 걸치는 자리는 여기서만 정한다. 섬 파일은 OrbBoards.Prepare를 부르기만 하면 된다.
    /// </summary>
    public static class Sockets
    {
        /// <summary>섬 하나의 빠진 자리들</summary>
        private class Map
        {
            public readonly List<Socket> Pieces = new List<Socket>();
            public readonly List<(Vector2 A, Vector2 B)> Ridges = new List<(Vector2, Vector2)>();
            /// <summary>원래 자리에서 옮긴 만큼: 선돌, 물길, 얼음, 용암</summary>
            public Vector2[] Shifts = new Vector2[4];

            public Map(params Action<Map>[] parts)
            {
                foreach (Action<Map> part in parts) part(this);
            }
        }

        private static readonly Dictionary<string, Map> Maps = new Dictionary<string, Map>
        {
            // 서남쪽 만에 선돌, 서북쪽 곶에 용암, 동쪽 마을의 작은 구멍에 얼음
            ["Plain"] = new Map(
                Inner(V(-49f, -8f), V(-42f, -10.6f), V(-34f, -8.4f), V(-28f, -7f), V(-24f, -1f), V(-24.6f, 6f), V(-30f, 9.6f), V(-36f, 8f), V(-41f, 5.4f), V(-45f, 6.6f), V(-48.6f, 2f)),
                Inner(V(36f, -1f), V(41f, -4.6f), V(48f, -2f), V(53f, 3f), V(52f, 8f), V(47.6f, 5f), V(43f, 2f), V(39f, 3.6f)),
                Outer(V(-70f, -17f), V(-63f, -19f), V(-58f, -23f), V(-60f, -28f), V(-52f, -30f), V(-46f, -27f), V(-41f, -32f), V(-42f, -41f), V(-47f, -50f), V(-44f, -60f), V(-55f, -67f), V(-68f, -62f), V(-76f, -50f), V(-72f, -40f), V(-75f, -28f)),
                Outer(V(-57f, 31f), V(-51f, 31f), V(-46f, 37f), V(-40f, 34f), V(-33f, 37f), V(-29f, 43f), V(-24f, 48f), V(-22f, 58f), V(-30f, 70f), V(-44f, 74f), V(-58f, 68f), V(-66f, 56f), V(-64f, 45f), V(-70f, 37f), V(-64f, 30f)),
                Boards(V(-5f, -32f), V(-3f, 0f), V(72f, -9f), V(-12f, 42f))
            ),
            // 북쪽 작은 구멍에 선돌, 서남쪽에 얼음, 동남쪽에 용암
            ["Desert"] = new Map(
                Inner(V(-13f, -9f), V(-6f, -12.4f), V(2f, -10.4f), V(8f, -9f), V(12f, -3f), V(11.4f, 3f), V(6f, 5.4f), V(0f, 4f), V(-5f, 5f), V(-9f, 4f), V(-12.6f, 0f)),
                Inner(V(-21f, 9.4f), V(-12f, 11f), V(-6f, 9f), V(-1f, 8f), V(3f, 10f), V(0f, 14f), V(-6f, 15f), V(-12f, 16f), V(-21f, 14.6f)),
                Outer(V(-70f, -27f), V(-62f, -25f), V(-55f, -29f), V(-49f, -26f), V(-43f, -31f), V(-36f, -29f), V(-30f, -34f), V(-22f, -36f), V(-18f, -44f), V(-24f, -56f), V(-36f, -62f), V(-46f, -58f), V(-58f, -64f), V(-70f, -56f), V(-68f, -44f), V(-76f, -36f)),
                Outer(V(20f, -38f), V(27f, -35f), V(33f, -37f), V(38f, -32f), V(45f, -33f), V(50f, -28f), V(57f, -29f), V(64f, -34f), V(62f, -46f), V(66f, -56f), V(54f, -64f), V(40f, -60f), V(32f, -66f), V(22f, -58f), V(24f, -48f)),
                Boards(V(3f, 11f), V(-3f, 0f), V(-46f, -38f), V(38f, -24f))
            ),
            // 북쪽 작은 구멍에 얼음, 숲 너머 서남쪽에 용암, 동문 밖 남쪽에 선돌
            ["River"] = new Map(
                Inner(V(-13f, -9f), V(-6f, -12.4f), V(2f, -10.4f), V(8f, -9f), V(12f, -3f), V(11.4f, 3f), V(6f, 6f), V(0f, 5f), V(-5f, 3.6f), V(-9f, 4.4f), V(-12.6f, 0f)),
                Inner(V(-13f, 9f), V(-8f, 8f), V(-3f, 9f), V(3f, 9.4f), V(5f, 13f), V(1f, 15f), V(-5f, 13f), V(-10f, 14f)),
                Outer(V(-70f, -8f), V(-61f, -8f), V(-54f, -13f), V(-52.4f, -19f), V(-49.4f, -23.6f), V(-46f, -23f), V(-40f, -28f), V(-34f, -30f), V(-34f, -40f), V(-42f, -50f), V(-54f, -56f), V(-66f, -50f), V(-78f, -44f), V(-82f, -30f), V(-76f, -20f), V(-78f, -12f)),
                Outer(V(23f, -36f), V(26f, -31f), V(33f, -28f), V(39f, -23f), V(46f, -21f), V(52f, -16f), V(60f, -14f), V(66f, -8f), V(76f, -14f), V(74f, -28f), V(64f, -34f), V(62f, -46f), V(50f, -52f), V(40f, -48f), V(29f, -54f), V(23f, -46f)),
                Ridge(V(27f, -30f), V(26f, -58f)),
                Boards(V(54f, -24f), V(-3f, 0f), V(-10f, 3f), V(-56f, -17f))
            ),
            // 동쪽 작은 구멍에 용암, 서남쪽에 선돌, 동남쪽 큰 만에 얼음
            ["Ice"] = new Map(
                Inner(V(-13f, -9f), V(-6f, -12.4f), V(2f, -10.4f), V(8f, -9f), V(12f, -3f), V(11.4f, 4f), V(6f, 8f), V(0f, 6f), V(-5f, 3.6f), V(-9f, 4.4f), V(-12.6f, 0f)),
                Inner(V(27f, -6f), V(32f, -3f), V(38f, -4f), V(41f, 1f), V(37f, 4f), V(32f, 1.6f), V(28f, 2f)),
                Outer(V(-45f, -40f), V(-42f, -33f), V(-36f, -30f), V(-30f, -33f), V(-24f, -30f), V(-18f, -33f), V(-10f, -34f), V(-9f, -44f), V(-14f, -54f), V(-10f, -64f), V(-22f, -70f), V(-34f, -66f), V(-40f, -58f), V(-38f, -48f)),
                Outer(V(18f, -36f), V(24f, -31f), V(30f, -33f), V(36f, -28f), V(43f, -24f), V(50f, -22f), V(56f, -14f), V(62f, -10f), V(72f, -14f), V(76f, -26f), V(68f, -36f), V(66f, -48f), V(54f, -56f), V(42f, -52f), V(32f, -60f), V(20f, -54f), V(16f, -44f)),
                Boards(V(-14f, -31f), V(-3f, 0f), V(42f, -34f), V(24f, 8f))
            ),
            // 북쪽 작은 구멍에 선돌, 동남쪽에 얼음, 동쪽 바다에 용암
            ["Volcano"] = new Map(
                Inner(V(-13f, -9f), V(-6f, -12.4f), V(2f, -10.4f), V(8f, -9f), V(12f, -3f), V(11.4f, 3f), V(6f, 6.4f), V(0f, 5f), V(-5f, 3.6f), V(-9f, 4.4f), V(-12.6f, 0f)),
                Inner(V(-19f, 9f), V(-13f, 8f), V(-7f, 9.2f), V(-1f, 8.4f), V(2.4f, 12f), V(-3f, 15.4f), V(-9f, 14.6f), V(-14f, 12.6f), V(-19f, 14f)),
                Outer(V(18f, -38f), V(23f, -32f), V(29f, -30f), V(35f, -32f), V(41f, -30f), V(46f, -36f), V(44f, -46f), V(48f, -54f), V(38f, -60f), V(26f, -56f), V(18f, -48f)),
                Outer(V(58f, -9f), V(57f, -3f), V(53f, 1f), V(55f, 7f), V(61f, 9f), V(62f, 16f), V(66f, 22f), V(64f, 30f), V(68f, 40f), V(80f, 44f), V(94f, 38f), V(98f, 24f), V(92f, 12f), V(94f, 0f), V(82f, -8f), V(70f, -5f)),
                Ridge(V(62f, 13f), V(102f, 15f)),
                Boards(V(-3f, 11f), V(-3f, 0f), V(25f, -39f), V(46f, 11f))
            )
        };

        // 판이 차지하는 넓이. 가운데 구멍의 중심 기준: 선돌, 물길, 얼음, 용암, 수레
        private static readonly Rect[] Slots = { new Rect(-15f, -3f, 10f, 8f), new Rect(-13.5f, -14.5f, 11.2f, 11.4f), new Rect(1.4f, 3.4f, 11f, 10.8f), new Rect(2.4f, -13f, 11.2f, 9.4f), new Rect(6f, -1.2f, 14f, 2.4f) };
        private const float RidgeHeight = 6f, RidgeHalf = 1.6f, RidgeClear = 8f;

        private static Action<Map> Inner(params Vector2[] line) => map => map.Pieces.Add(new Socket(line, false));
        private static Action<Map> Outer(params Vector2[] line) => map => map.Pieces.Add(new Socket(line, true));
        /// <summary>섬의 능선을 바깥 조각까지 이어 문을 돌아가는 길을 막는다</summary>
        private static Action<Map> Ridge(Vector2 a, Vector2 b) => map => map.Ridges.Add((a, b));
        private static Action<Map> Boards(Vector2 stones, Vector2 channel, Vector2 ice, Vector2 lava) => map => map.Shifts = new[] { stones, channel, ice, lava };

        private static Map Of(IslandPlan plan) => Maps[plan.Name.Replace("Orb_", "")];

        public static Vector2 Shift(IslandPlan plan, int board) => Of(plan).Shifts[board];

        private static Rect SlotOf(IslandPlan plan, int board)
        {
            Rect slot = Slots[board];
            if (board < 4) slot.position += Shift(plan, board);
            return slot;
        }

        /// <summary>섬 쪽에 흩어진 조각들이 놓인 자리까지의 거리. 가운데 구멍의 중심 기준</summary>
        public static float SlotDistance(IslandPlan plan, Vector2 p) => Enumerable.Range(0, Slots.Length).Min(i => OrbBoards.Distance(SlotOf(plan, i), p));

        /// <summary>빠진 자리를 섬에 새기고, 판이 걸치는 땅을 평평하게 비운다.</summary>
        public static void Shape(IslandPlan plan)
        {
            Map map = Of(plan);
            var hole = new Vector2(plan.Hole.x, plan.Hole.y);
            plan.Sockets.AddRange(map.Pieces);
            foreach ((Vector2 a, Vector2 b) in map.Ridges) plan.Cut(new[] { a, b }, RidgeHalf, RidgeHeight, 1f);
            plan.Flats.Add(new Vector3(hole.x, hole.y, plan.Hole.z + 4f));
            for (int i = 0; i < 4; i++)
            {
                Rect slot = SlotOf(plan, i);
                Vector2 middle = hole + slot.center;
                float reach = slot.size.magnitude * 0.5f;
                plan.Flats.Add(new Vector3(middle.x, middle.y, reach));
                plan.Bare.Add(new Vector3(middle.x, middle.y, reach + 1f));
                plan.AddRoom("Board_" + (OrbTheme)(i == 0 ? 0 : i == 1 ? 2 : i == 2 ? 3 : 4), middle.x, middle.y - 0.6f, 11f, 9.4f, PlainIsle.Ground, 54f);
            }

            foreach (Socket socket in map.Pieces.Where(piece => piece.IsOuter)) plan.AddRoom("Piece", socket.Box.center.x, socket.Box.center.y, socket.Box.width * 0.5f + 1f, socket.Box.height * 0.5f + 1f, PlainIsle.Ground, 56f);
        }

        /// <summary>바깥 조각마다 큰 풍경이 서는 자리. 물가와 판과 능선에서 가장 먼 곳이다. 가운데 구멍의 중심 기준</summary>
        public static Vector2[] Landmarks(IslandPlan plan)
        {
            Map map = Of(plan);
            var hole = new Vector2(plan.Hole.x, plan.Hole.y);
            float Room(Socket socket, Vector2 at) => Mathf.Min(socket.Inside(at), SlotDistance(plan, at - hole), map.Ridges.Count == 0 ? 99f : map.Ridges.Min(ridge => IslandPlan.LineDistance(at, new[] { ridge.A, ridge.B })) - RidgeClear + 4f);
            return map.Pieces.Where(piece => piece.IsOuter).Select(socket =>
            {
                Vector2 best = socket.Box.center;
                for (float x = socket.Box.xMin; x < socket.Box.xMax; x += 1.5f)
                    for (float z = socket.Box.yMin; z < socket.Box.yMax; z += 1.5f)
                        if (Room(socket, V(x, z)) > Room(socket, best)) best = V(x, z);
                return best - hole;
            }).ToArray();
        }
    }
}
