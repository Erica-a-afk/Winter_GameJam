using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>
    /// 얼음 섬 밑의 동굴과 피라미드 지하. 남쪽이 동굴, 북쪽이 돌을 쌓은 지하실이고 사이를 언 돌무더기가 막고 있다.
    /// 물건이 물에 빠진 것으로 여기지 않게, 땅속이 아니라 지도 밖 먼 곳에 땅 위와 같은 높이로 만든다.
    /// </summary>
    public static class UnderPlan
    {
        public const string Name = "Island_Under";
        private const float RockHeight = 4.9f;
        private const float AbyssHeight = -3f;
        // 이보다 북쪽은 반듯하게 돌을 쌓은 피라미드 지하실이다
        public const float MasonryLine = 1.6f;

        private static readonly Vector2 RailOrigin = V(0f, -18f);

        /// <summary>
        /// 첫째 레일: 빈 수레를 구덩이에 떨어뜨려 곁방으로 들어가고, 멈춤 수레를 맞은편에 세운 뒤, 바위 수레를 밀어 북쪽 벽을 뚫는다.
        /// </summary>
        public static readonly RailTrack RamRails = new RailTrack(RailOrigin, -3, 3, 3, 3, -3, 5, 0, 5, 1, 3, 1, 6, 0, 3, 0, 15);
        /// <summary>둘째 레일: 두 수레를 먼저 보내 멈춤 수레로 삼아야 얼음을 실은 셋째 수레가 구름다리 앞에 선다.</summary>
        public static readonly RailTrack IceRails = new RailTrack(RailOrigin, 6, 12, 6, 15, 8, 12, 8, 15, 10, 12, 10, 15, 6, 15, 14, 15, 12, 15, 12, 19);
        /// <summary>셋째 레일: 물 실은 수레로 끊긴 다리를 얼리고, 용암 실은 수레로 건너편 얼음벽을 녹인다.</summary>
        public static readonly RailTrack LavaRails = new RailTrack(RailOrigin, -11, 7, -11, 4, -10, 1, -10, 4, -10, 4, -19, 4, -19, 4, -19, 2);

        /// <summary>구멍으로 떨어지는 자리, 언 웅덩이, 지하 저수조</summary>
        public static readonly Vector2 DropSpot = V(1f, -30.6f), Pond = V(9.4f, -16.4f), Cistern = V(-4.6f, 17.4f);
        public const float PondRadius = 2.7f, CisternRadius = 2.1f;
        /// <summary>계단들의 위아래: 피라미드, 안쪽 설원, 동쪽 언덕, 해변으로 기어 나가는 틈</summary>
        public static readonly Vector2 PyramidNear = V(4.6f, 20.2f), PyramidFar = V(4.6f, 24.4f), MouthANear = V(33f, -12f), MouthAFar = V(37f, -12f), MouthBNear = V(-41f, -6f), MouthBFar = V(-41f, -2f), CrawlNear = V(-8.2f, -31f), CrawlFar = V(-11.6f, -31f);
        /// <summary>첫 틈의 얼음판 줄</summary>
        public static readonly Vector2 RowA = V(0.4f, -25.4f), RowB = V(0.4f, -21f);
        /// <summary>물이 차서 어는 구덩이와 물이 흘러드는 도랑</summary>
        public static readonly Rect Basin = Rect.MinMaxRect(21f, -20.4f, 28f, -4.6f);
        public static readonly Vector2[] Trench = { V(31f, 20.2f), V(33.8f, 19.4f), V(34f, 14f), V(34f, 0f), V(32.6f, -2.4f), V(26f, -2.6f), V(25f, -3.6f), V(25f, -5.2f) };
        /// <summary>얼음 섬 서쪽 구멍으로 뛰어내린 자리. 용암을 싣는 수레 옆이다</summary>
        public static readonly Vector2 MoulinSpot = V(-24f, -15f);
        public const float ChannelLevel = 3.1f;
        /// <summary>끊긴 다리의 양 끝</summary>
        public static readonly Vector2 TrestleEast = V(-24.8f, -10f), TrestleWest = V(-34.7f, -10f);
        /// <summary>구덩이가 얼어붙는 높이</summary>
        public const float IceLevel = IslandPlans.Ground - 0.04f;

        public static IslandPlan Create()
        {
            var plan = new IslandPlan
            {
                Name = Name, Seed = 17, BaseHeight = RockHeight, Cave = Rect.MinMaxRect(-50f, -44f, 44f, 32f), Center = V(0f, -700f),
                Land = new Vector3[0], BeachIn = DropSpot, BeachOut = DropSpot + V(0f, -2.4f), BeachHalfWidth = 0f,
                Colors = new Palette
                {
                    SandDry = Hex("4A5560"), SandWet = Hex("2B333C"), Mud = Hex("6A6A66"), Rock = Hex("46586A"), RockLight = Hex("7F98AC"),
                    GroundA = Hex("6E7F8E"), GroundB = Hex("8296A5"), GroundC = Hex("A9BBC8"), Path = Hex("7E8890"), GrassDark = Hex("566068"), GrassLight = Hex("7E8890")
                },
                // 북쪽 굴은 좁아서 벽이 구불거리면 길이 막힌다
                Rough = p => p.y > MasonryLine || (Mathf.Abs(p.x) < 3.2f && p.y > -4.2f) ? 0f : 1f,
                Tint = at => Shade(at.z > MasonryLine ? new Color(1.4f, 1.12f, 0.84f) : Color.white * 1.2f, at.y > IslandPlans.Ground ? Mathf.Lerp(1f, 0.1f, Smooth((at.y - 3.4f) / 1.2f)) : Mathf.Lerp(1f, 0.03f, Smooth((1.9f - at.y) / 3.6f)))
            };

            const float floor = IslandPlans.Ground;
            void Room(float x0, float x1, float z0, float z1, float height = floor, float edge = 0.6f) =>
                plan.Box(V((x0 + x1) * 0.5f, (z0 + z1) * 0.5f), V((x1 - x0) * 0.5f, (z1 - z0) * 0.5f), height, edge);

            // 떨어지는 방과 첫 틈, 그 너머 레일 방
            Room(-8.4f, 9f, -37f, -21f);
            Room(-5f, 13f, -21.6f, -3f);
            Room(-9f, 10f, RowA.y + 1f, RowB.y - 1f, AbyssHeight, 0.7f);
            // 서쪽 곁방으로 통하는 두 문. 하나에는 바위 수레가 서 있고 하나는 구덩이다
            Room(-15f, -7.2f, -15.4f, -4.6f);
            Room(-9f, -3f, -13.4f, -10.6f);
            Room(-9f, -3f, -9.4f, -6.6f);
            Room(-6.75f, -5.25f, -9.4f, -6.6f, floor - 2f, 0.3f);
            // 문 남쪽의 바위는 낮춰서 레일과 바위 수레가 화면에 드러나게 한다
            Room(-7.6f, -4.4f, -15.6f, -13.4f, floor + 1.1f, 0.4f);
            Room(-37.4f, -34.8f, -14f, -11.6f, floor + 1.1f, 0.4f);
            // 언 웅덩이
            plan.Disc(Pond, PondRadius, floor - 0.12f, 0.7f);
            // 북쪽 지하실로 뚫리는 굴
            Room(-1.35f, 1.35f, -5f, 8f);

            // 셋째 레일 방, 깊은 틈, 건너편 턱과 그 앞의 굴
            Room(-18.6f, -13f, -13.6f, -10.6f);
            Room(-26.6f, -16.4f, -20f, -1f);
            Room(TrestleWest.x + 1f, TrestleEast.x - 1f, -22f, 1f, AbyssHeight, 0.7f);
            Room(-44f, -37f, -18f, -5f);
            Room(-38.6f, -33.2f, -11.4f, -8.6f);

            // 물이 차면 얼어붙는 구덩이가 있는 동쪽 방
            Room(12f, 17f, -9.4f, -6.6f);
            Room(16f, 34f, -20f, -5f);
            Room(Basin.xMin, Basin.xMax, Basin.yMin, Basin.yMax, 0.3f, 0.6f);
            plan.Cut(Trench, 0.55f, ChannelLevel - 0.35f, 0.4f);
            // 물이 쏟아지는 도랑 끝은 바위가 가리지 않는다
            plan.Bare.Add(new Vector3(25f, -4.6f, 1.9f));

            // 피라미드 지하실: 저수조와 계단이 있는 방, 수레 창고, 그 북쪽의 깊은 틈
            Room(-8f, 7f, 7f, 22f, floor, 0.4f);
            plan.Disc(Cistern, CisternRadius, 0.9f, 0.5f);
            Room(6f, 9.4f, 8f, 11f, floor, 0.4f);
            Room(8.6f, 31.4f, 2.4f, 13.8f, floor, 0.4f);
            Room(8.6f, 31.4f, 13.6f, 22.4f, AbyssHeight, 0.5f);

            plan.AddRamp(PyramidNear, floor, PyramidFar, floor + 1.6f, 1.2f);
            plan.AddRamp(MouthANear, floor, MouthAFar, floor + 1.6f, 1.2f);
            plan.AddRamp(MouthBNear, floor, MouthBFar, floor + 1.6f, 1.2f);
            plan.AddRamp(CrawlNear, floor, CrawlFar, floor + 1.4f, 1f);

            RamRails.Flatten(plan);
            IceRails.Flatten(plan);
            LavaRails.Flatten(plan);
            foreach (Vector3 flat in new[] { new Vector3(DropSpot.x, DropSpot.y, 3f), new Vector3(MoulinSpot.x, MoulinSpot.y, 2.2f), new Vector3(0.4f, -26.6f, 2.4f), new Vector3(0.4f, -19.6f, 2.4f), new Vector3(Pond.x, Pond.y, 3.4f), new Vector3(-11f, -10f, 3.4f), new Vector3(-20.4f, -10f, 3f), new Vector3(14.5f, -8f, 2.6f), new Vector3(31f, -12f, 2.6f), new Vector3(-41f, -8f, 2.4f) }) plan.Flats.Add(flat);

            plan.AddPassage(RowA, RowB, 0.95f);
            plan.AddPassage(V(-3.8f, -8f), V(-8.2f, -8f), 1f);
            plan.AddPassage(TrestleEast, TrestleWest, 1f);
            plan.AddPassage(V(Basin.xMin - 1f, -12.4f), V(Basin.xMax + 1f, -12.4f), 6.4f);

            plan.Lock("Alcove", V(-11f, -10f), p => p.x < -6f && p.y > -21f && p.y < 0.6f);
            plan.Lock("Ledge", V(-40f, -12f), p => p.x < -30f && p.y < 0.6f, "Alcove");
            plan.Lock("Basin", V(31f, -12f), p => p.x > Basin.xMin + 1f && p.y < MasonryLine);
            plan.Starts.Add(V(1.6f, 18f));
            plan.Starts.Add(V(-41f, -9f));

            // 퍼즐 하나에 화면 하나. 빈틈없이 맞붙은 네모로 나눠, 퍼즐을 푸는 동안에는 화면이 바뀌지 않는다
            void Shot(string name, float x0, float x1, float z0, float z1)
            {
                plan.AddRoom(name, (x0 + x1) * 0.5f, (z0 + z1) * 0.5f, (x1 - x0) * 0.5f, (z1 - z0) * 0.5f, floor, 60f, true);
                // 기울여 보는 화면은 가까운 남쪽 끝이 먼저 잘린다
                IslandPlan.Room room = plan.Rooms[plan.Rooms.Count - 1];
                (room.Margin, room.Lower) = (1.16f, room.Half.y * 0.16f);
            }

            Shot("Fall", -12.5f, 14f, -38f, -20.4f);
            // 두 문과 곁방, 수레 셋, 막힌 북쪽 벽
            Shot("RamYard", -15.5f, 14f, -20.4f, 2.4f);
            // 끊긴 다리의 양쪽과 얼음벽, 설원으로 나가는 계단
            Shot("Trestle", -45.5f, -15.5f, -20.4f, 1f);
            Shot("Basin", 14f, 38.5f, -21f, -1.6f);
            Shot("Cellar", -10f, 7.6f, 2.4f, 25.6f);
            // 수레 창고, 깊은 틈, 건너편의 끊긴 수로
            Shot("Depot", 7.6f, 32.6f, 1.6f, 22.8f);
            plan.Finish();
            return plan;
        }
    }
}
