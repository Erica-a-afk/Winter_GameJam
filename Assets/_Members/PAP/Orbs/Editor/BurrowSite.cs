using System;
using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 거북이 굴 하나. 섬에서 가장 자주 오가는 먼 두 곳, 구슬 받침과 던지는 돌마루를 잇는다.
    /// 뒷문(g3)을 연 판은 그 뒷문에서 가까운 돌마루로, 지름길(s)을 연 판은 남은 돌마루로 통하는 굴을 함께 연다.
    /// </summary>
    public class BurrowSite
    {
        /// <summary>입구가 차지하는 둘레와, 드나드는 앞자리까지의 거리</summary>
        public const float Radius = 2.3f, Front = 2.8f;

        private const float Grid = 0.5f, Farthest = 17f, FromSeat = 5.9f, FromStand = 4f, Apart = 5f;
        private const float Shore = 2.7f, HoleRoom = 2.4f, StepRoom = 4.6f, BoardRoom = 2.6f, TrailRoom = 2.2f, Slack = 0.3f;
        // 받침 앞(남쪽)에 서면 받침이 가리므로 되도록 옆과 뒤에 둔다
        private const float SouthCost = 6f;

        public readonly string Opener;
        /// <summary>받침 곁, 돌마루 곁</summary>
        public readonly Vector2[] Mouths;

        private BurrowSite(string opener, params Vector2[] mouths) => (Opener, Mouths) = (opener, mouths);

        public static BurrowSite[] Find(IslandPlan plan, IsleLayout layout)
        {
            Vector2 back = layout.Steps.First(step => step.Name == "g3").Foot;
            Vector2[] stands = Straits.NeighborsOf(Straits.NameOf(plan)).Select(neighbor => Straits.LaunchStand(plan, neighbor, out _)).OrderBy(stand => Vector2.Distance(stand, back)).ToArray();
            var taken = new List<Vector2>();
            var found = new List<BurrowSite>();
            foreach ((string opener, Vector2 stand) in new[] { ("g3", stands[0]), ("s", stands[1]) })
            {
                if (opener == "s" && !layout.HasSecondBurrow) continue;
                Vector2 near = FindSpot(plan, layout, layout.Seat, stand, FromSeat, taken), far = FindSpot(plan, layout, stand, layout.Seat, FromStand, taken);
                found.Add(new BurrowSite(opener, near, far));
            }

            return found.ToArray();
        }

        // 곁에 두려는 곳에서 가까운 평평한 빈자리. 서로 헷갈리지 않게 짝이 있는 쪽으로 조금 기운다
        private static Vector2 FindSpot(IslandPlan plan, IsleLayout layout, Vector2 beside, Vector2 toward, float least, List<Vector2> taken)
        {
            Vector2? best = null;
            float bestCost = float.MaxValue;
            for (float x = -Farthest; x <= Farthest; x += Grid)
                for (float y = -Farthest; y <= Farthest; y += Grid)
                {
                    Vector2 offset = V(x, y), at = beside + offset;
                    float distance = offset.magnitude;
                    if (distance < least || distance > Farthest || taken.Any(other => Vector2.Distance(other, at) < Apart)) continue;
                    float cost = distance - Vector2.Dot(offset.normalized, (toward - beside).normalized) * 1.2f + (y < -1f && Mathf.Abs(x) < 4f ? SouthCost : 0f);
                    if (cost >= bestCost || !IsFree(plan, layout, at, beside)) continue;
                    (best, bestCost) = (at, cost);
                }

            if (best is not { } spot) throw new InvalidOperationException($"{plan.Name}: 거북이 굴을 놓을 빈자리가 {beside} 곁에 없습니다");
            taken.Add(spot);
            return spot;
        }

        private static bool IsFree(IslandPlan plan, IsleLayout layout, Vector2 at, Vector2 beside)
        {
            Vector2 front = at + V(0f, -Front);
            float ground = plan.Height(beside);
            foreach (Vector2 spot in new[] { at, front })
            {
                if (plan.Inland(spot) < (spot == at ? Shore : 1.4f) || plan.SocketInside(spot) > -HoleRoom || layout.BoardDistance(spot) < BoardRoom) return false;
                if (layout.Steps.Any(step => LineDistance(spot, new[] { step.Foot, step.Head }) < StepRoom) || layout.Drops.Any(drop => LineDistance(spot, drop) < StepRoom)) return false;
                if (layout.Ponds.Any(pond => Vector2.Distance(spot, V(pond.x, pond.y)) < pond.z + Radius) || layout.Brooks.Any(brook => LineDistance(spot, brook.Line) < brook.HalfWidth + Radius + 1f)) return false;
            }

            if (layout.SpotDistance(at) < Radius - 0.4f || layout.SpotDistance(front) < 0f) return false;
            if (Vector2.Distance(at, plan.BeachIn) < 9f || layout.Trails.Any(trail => LineDistance(at, trail) < TrailRoom)) return false;
            for (int i = 0; i < 12; i++)
            {
                Vector2 rim = at + V(Mathf.Cos(i * 0.5236f), Mathf.Sin(i * 0.5236f)) * (Radius + 0.3f);
                if (Mathf.Abs(plan.Height(rim) - ground) > Slack || Mathf.Abs(plan.Height(front + (rim - at) * 0.4f) - ground) > Slack) return false;
            }

            return true;
        }
    }
}
