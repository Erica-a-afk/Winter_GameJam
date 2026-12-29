using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 구슬을 꽂으면 섬 끝까지 돋아나는 그 구슬의 것들. 사막에 꽃이 피고 평야에 고드름이 선다.
    /// 받침에서 가까운 것부터 퍼져 나가며, 길과 장치 위에는 나지 않는다.
    /// </summary>
    public static class OrbBloom
    {
        private const int Count = 74;
        private const float RingClear = 19f;

        private static readonly string[][] Kinds =
        {
            new[] { "Flower_White", "TallGrass", "Flower_Violet", "Fern", "Bush", "Sapling" },
            new[] { "Cactus_A", "DryShrub", "Agave", "Boulder_Sand", "Cactus_B", "Bones" },
            new[] { "Reed", "Fern", "Mushroom", "TallGrass", "Thicket", "Fern" },
            new[] { "IceShard", "SnowDrift", "Pine_Snow", "FrostBush", "Crystal_A", "SnowDrift" },
            new[] { "Vent", "AshMound", "Obsidian", "Ember_Rock", "CharredLog", "Columns_Basalt" }
        };

        public static void Plant(IslandSite site, IsleParts parts)
        {
            Vector3 seat = site.Root.InverseTransformPoint(parts.Seat.position);
            for (int theme = 0; theme < Kinds.Length; theme++)
            {
                if (parts.Worlds[theme] == null) continue;
                var random = new System.Random(site.Plan.Seed * 7 + theme);
                Transform holder = BuildKit.Child(site.Root, "Bloom_" + (OrbTheme)theme, Vector3.zero);
                Rect area = site.Plan.Bounds;
                var spots = new List<Vector2>();
                for (int i = 0; i < Count * 60 && spots.Count < Count; i++)
                {
                    Vector2 at = V(LowPolyMesh.Range(random, area.xMin, area.xMax), LowPolyMesh.Range(random, area.yMin, area.yMax));
                    if (IsFree(site.Plan, at) && spots.All(other => Vector2.Distance(other, at) > 3f)) spots.Add(at);
                }

                spots.Sort((a, b) => Vector2.Distance(a, V(seat.x, seat.z)).CompareTo(Vector2.Distance(b, V(seat.x, seat.z))));
                var pieces = new List<Object>();
                foreach (Vector2 at in spots)
                {
                    GameObject plant = PlainIsle.Grow(site, holder, Kinds[theme][random.Next(6)], at, LowPolyMesh.Range(random, 1f, 1.6f), LowPolyMesh.Range(random, 0f, 360f));
                    // 돋았다 사라지는 것이라 길을 막지 않는다
                    foreach (Collider collider in plant.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(collider);
                    pieces.Add(plant.transform);
                }

                var effect = holder.gameObject.AddComponent<GrowthEffect>();
                BuildKit.SetArray(effect, "pieces", pieces);
                BuildKit.SetChoice(effect, "theme", theme);
                parts.Effects.Add(effect);
            }
        }

        private static bool IsFree(IslandPlan plan, Vector2 at) =>
            plan.Inland(at) > 1.4f && plan.Height(at) > 1.7f && !plan.IsBlocked(at, 0.9f) && plan.TrailDistance(at) > 1.1f && !plan.InRamp(at) && !plan.InPassage(at) && !plan.InWaterway(at)
            && Vector2.Distance(at, V(plan.Hole.x, plan.Hole.y)) > RingClear && !plan.Flats.Any(flat => Vector2.Distance(at, V(flat.x, flat.y)) < Mathf.Min(flat.z, 4f));
    }
}
