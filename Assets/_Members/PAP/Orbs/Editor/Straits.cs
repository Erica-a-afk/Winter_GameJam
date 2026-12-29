using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬들이 맞닿는 곳. 다섯 섬이 가운데 바다를 둥글게 두르고, 구슬은 그 고리를 한 방향으로 돈다. 마주 보는 두 곶 사이에 좁은 해협만 남는다.
    /// 던지는 곶은 섬의 높은 층에 이어진 벼랑이고 받는 곶은 낮은 물가라서, 구슬은 언제나 위에서 아래로만 건넌다.
    /// 섬 자리와 곶은 여기서만 정한다.
    /// </summary>
    public static class Straits
    {
        // 해협의 반폭, 물가에서 던지고 받는 자리까지, 곶의 굵기
        private const float HalfGap = 1.7f, StandBack = 4.6f, TipRadius = 6.6f, NeckRadius = 6f, NeckStep = 3.5f;
        private const float HighHalf = 7f, LowHalf = 6.4f;
        // 이웃 섬의 한가운데에서 물가 너머까지
        private const float NeighborReach = 58f;

        public class Strait
        {
            public string From, To;
            /// <summary>곶이 뻗기 시작하는 자리. 섬 기준이다</summary>
            public Vector2 Launch, Nest;
            /// <summary>던지는 곶과 같은 높이인 층의 이름</summary>
            public string Level = "C";
        }

        private static readonly Dictionary<string, Vector2> Places = new Dictionary<string, Vector2>
        {
            ["Plain"] = V(0f, 0f), ["Desert"] = V(7.8f, -80.1f), ["River"] = V(122.8f, -78.3f), ["Ice"] = V(163.9f, -4.4f), ["Volcano"] = V(72.9f, 50f)
        };

        public static readonly Strait[] All =
        {
            new Strait { From = "Plain", Launch = V(4f, -30f), To = "Desert", Nest = V(-1f, 22f) },
            new Strait { From = "Desert", Launch = V(55f, -4f), To = "River", Nest = V(-33f, -9f) },
            new Strait { From = "River", Launch = V(34f, 21f), To = "Ice", Nest = V(-21f, -28f) },
            new Strait { From = "Ice", Launch = V(-34f, 21f), To = "Volcano", Nest = V(33f, -19f) },
            new Strait { From = "Volcano", Launch = V(-31f, -21f), To = "Plain", Nest = V(16f, 19f) }
        };

        public static Vector3 PlaceOf(string isle) => new Vector3(Places[isle].x, 0f, Places[isle].y);

        /// <summary>섬 고리 안쪽의 잔잔한 바다. 거북이가 떠서 기다린다.</summary>
        public static readonly Vector3 Hub = new Vector3(73.48f, 0f, -22.56f);

        /// <summary>그 섬에서 해협으로 뻗는 곶을 땅에 더한다. 던지는 곶은 벼랑 위, 받는 곶은 물가 높이다.</summary>
        public static void Shape(IslandPlan plan, IsleLayout layout)
        {
            string isle = NameOf(plan);
            var land = plan.Land.ToList();
            foreach (Strait strait in All)
            {
                bool isLaunch = strait.From == isle;
                if (!isLaunch && strait.To != isle) continue;
                Vector2 root = isLaunch ? strait.Launch : strait.Nest, middle = Middle(strait) - Places[isle], way = Way(strait) * (isLaunch ? 1f : -1f);
                Vector2 tip = middle - way * (HalfGap + TipRadius), stand = middle - way * (HalfGap + StandBack);
                int count = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(root, tip) / NeckStep));
                for (int i = 0; i <= count; i++) land.Add(Blob(Vector2.Lerp(root, tip, i / (float)count), i == count ? TipRadius : NeckRadius));
                plan.Calm.Add(middle);

                float height = isLaunch ? layout.HeightOf(strait.Level) : plan.BaseHeight;
                plan.Cut(new[] { root, middle }, isLaunch ? HighHalf : LowHalf, height, 1f);
                plan.Flats.Add(Blob(stand, StandBack));
                plan.Bare.Add(Blob(stand, StandBack));
                plan.AddRoom(ThrowViews.NameOf(strait.From, strait.To), middle.x, middle.y, 12f, 8.6f, height, 50f, isLaunch);
                if (!isLaunch) continue;
                // 던지는 돌마루에 서 있는 동안에는 건너편 둥지까지 담은 화면을 붙든다. 구도는 섬을 다 놓은 뒤 ThrowViews가 잡는다
                plan.Rooms[^1].Zone = V(ThrowViews.ZoneHalf, ThrowViews.ZoneHalf);
                plan.Rooms[^1].ZoneOffset = stand - middle;
            }

            plan.Land = land.ToArray();
        }

        /// <summary>벼랑 끝에서 그 섬으로 던지는 자리</summary>
        public static Vector2 LaunchStand(IslandPlan plan, string target, out float yaw) =>
            Stand(All.First(one => one.From == NameOf(plan) && one.To == target), NameOf(plan), 1f, out yaw);

        /// <summary>그 섬에서 건너온 구슬을 받는 자리</summary>
        public static Vector2 NestStand(IslandPlan plan, string source) =>
            Stand(All.First(one => one.To == NameOf(plan) && one.From == source), NameOf(plan), -1f, out _);

        private static Vector2 Stand(Strait strait, string isle, float side, out float yaw)
        {
            Vector2 way = Way(strait) * side;
            yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
            return Middle(strait) - Places[isle] - way * (HalfGap + StandBack);
        }

        /// <summary>그 바다가 다른 섬이나 섬 고리 안쪽보다 이 섬에 딸린 곳인지. radius는 놓을 바위의 크기다</summary>
        public static bool IsOwnSea(IslandPlan plan, Vector2 at, float radius)
        {
            Vector2 place = at + Places[NameOf(plan)];
            return Vector2.Distance(place, new Vector2(Hub.x, Hub.z)) > radius + 18f && Places.All(other => other.Key == NameOf(plan) || Vector2.Distance(place, other.Value) > radius + NeighborReach);
        }

        public static string NameOf(IslandPlan plan) => plan.Name.Replace("Orb_", "");
        private static Vector2 Middle(Strait strait) => (Places[strait.From] + strait.Launch + Places[strait.To] + strait.Nest) * 0.5f;
        private static Vector2 Way(Strait strait) => (Places[strait.To] + strait.Nest - Places[strait.From] - strait.Launch).normalized;
        private static Vector3 Blob(Vector2 at, float radius) => new Vector3(at.x, at.y, radius);
    }
}
