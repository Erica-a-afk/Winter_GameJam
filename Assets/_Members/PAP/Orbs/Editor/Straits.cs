using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬들이 맞닿는 곳. 섬은 고리 모양으로 늘어서고, 마주 보는 두 곶 사이에 좁은 해협만 남는다.
    /// 건너편이 바로 보이는 물가에서 구슬을 던져 넘기고, 거북이는 헤엄쳐 따라간다.
    /// 섬 자리와 곶은 여기서만 정한다. 섬 파일은 OrbBoards.Prepare를 부르기만 하면 곶이 붙는다.
    /// </summary>
    public static class Straits
    {
        // 해협의 반폭, 물가에서 던지고 받는 자리까지, 곶의 굵기
        private const float HalfGap = 1.7f, StandBack = 4.6f, TipRadius = 6.6f, NeckRadius = 6f, NeckStep = 3.5f;
        // 아래로만 던질 수 있는 벼랑. 건너편에서는 너무 높아 되던지지 못한다
        private const float CliffTop = 4.8f, RampLength = 6f;

        public class Strait
        {
            public string From, To;
            /// <summary>곶이 뻗기 시작하는 자리. 섬 기준이다</summary>
            public Vector2 Launch, Nest;
            /// <summary>벼랑 위에서 던지는 곳이면, 벼랑으로 올라오는 비탈의 아래쪽</summary>
            public Vector2? RampFoot;
            public bool IsOneWay => RampFoot != null;
        }

        private static readonly Dictionary<string, Vector2> Places = new Dictionary<string, Vector2>
        {
            ["Plain"] = V(0f, 0f), ["Desert"] = V(-149.8f, 10.3f), ["River"] = V(131.3f, -72.8f), ["Ice"] = V(256.8f, -1.1f), ["Volcano"] = V(130.1f, 57f)
        };

        public static readonly Strait[] All =
        {
            new Strait { From = "Plain", Launch = V(-60f, -2.2f), To = "Desert", Nest = V(54f, -18f) },
            new Strait { From = "Desert", Launch = V(67f, 7f), To = "Plain", Nest = V(-67f, 12f), RampFoot = V(55f, 4.6f) },
            new Strait { From = "Plain", Launch = V(74f, -27.4f), To = "River", Nest = V(-46f, 21f) },
            new Strait { From = "River", Launch = V(60f, 30f), To = "Ice", Nest = V(-48f, -24f) },
            new Strait { From = "Ice", Launch = V(-54f, 33f), To = "Volcano", Nest = V(47f, -25f) },
            new Strait { From = "Volcano", Launch = V(-57f, -27f), To = "Plain", Nest = V(61.4f, 9.6f), RampFoot = V(-45f, -24.6f) }
        };

        public static Vector3 PlaceOf(string isle) => new Vector3(Places[isle].x, 0f, Places[isle].y);

        /// <summary>섬 고리 안쪽의 잔잔한 바다. 거북이가 떠서 기다린다.</summary>
        public static readonly Vector3 Hub = new Vector3(112f, 0f, -2f);

        /// <summary>그 섬에서 해협으로 뻗는 곶을 땅에 더한다.</summary>
        public static void Shape(IslandPlan plan)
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

                Vector2 entry = root;
                if (isLaunch && strait.RampFoot is { } foot)
                {
                    for (int i = 0; i <= count; i++) plan.Disc(Vector2.Lerp(root, tip, i / (float)count), i == count ? TipRadius + 1.6f : NeckRadius, CliffTop);
                    Vector2 up = (root - foot).normalized;
                    plan.AddRamp(foot, plan.BaseHeight, foot + up * RampLength, CliffTop, 2.2f);
                    plan.Flats.Add(Blob(foot, 2.6f));
                    entry = foot;
                }

                plan.Flats.Add(Blob(stand, StandBack));
                plan.Bare.Add(Blob(stand, StandBack));
                plan.AddTrail(1f, entry, root, stand);
                plan.AddRoom("Strait_" + strait.From + strait.To, middle.x, middle.y, 14f, 10f, plan.BaseHeight, 50f);
            }

            plan.Land = land.ToArray();
        }

        /// <summary>물가에서 던지는 자리. at은 섬이 원래 적어 둔 자리로, 가장 가까운 해협을 고르는 데 쓴다.</summary>
        public static Vector2 LaunchStand(IslandPlan plan, Vector2 at, out float yaw)
        {
            string isle = NameOf(plan);
            Strait strait = All.Where(one => one.From == isle).OrderBy(one => Vector2.Distance(one.Launch, at)).First();
            return Stand(strait, isle, 1f, out yaw);
        }

        /// <summary>건너온 구슬을 받는 자리.</summary>
        public static Vector2 NestStand(IslandPlan plan, Vector2 at)
        {
            string isle = NameOf(plan);
            Strait strait = All.Where(one => one.To == isle).OrderBy(one => Vector2.Distance(one.Nest, at)).First();
            return Stand(strait, isle, -1f, out _);
        }

        private static Vector2 Stand(Strait strait, string isle, float side, out float yaw)
        {
            Vector2 way = Way(strait) * side;
            yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
            return Middle(strait) - Places[isle] - way * (HalfGap + StandBack);
        }

        private static string NameOf(IslandPlan plan) => plan.Name.Replace("Orb_", "");
        private static Vector2 Middle(Strait strait) => (Places[strait.From] + strait.Launch + Places[strait.To] + strait.Nest) * 0.5f;
        private static Vector2 Way(Strait strait) => (Places[strait.To] + strait.Nest - Places[strait.From] - strait.Launch).normalized;
        private static Vector3 Blob(Vector2 at, float radius) => new Vector3(at.x, at.y, radius);
    }
}
