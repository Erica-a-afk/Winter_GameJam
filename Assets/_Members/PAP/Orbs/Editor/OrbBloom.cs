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
        private const int Count = 100;
        private const float RingClear = 1.6f;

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
                    string kind = Kinds[theme][random.Next(6)];
                    float scale = LowPolyMesh.Range(random, 1f, 1.6f), yaw = LowPolyMesh.Range(random, 0f, 360f);
                    // 낮고 넓은 것은 벼랑 끝에 놓이면 반쯤 허공에 뜬다. 그런 자리에는 좁은 것을 심는다
                    if (IsFlat(kind, out float reach) && !IsLevel(site.Plan, at, reach * scale)) kind = Kinds[theme].First(other => !IsFlat(other, out _));
                    GameObject plant = IsleWorks.Grow(site, holder, kind, at, scale, yaw);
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

        // 높이가 너비에 못 미치는 큰 것인지. reach는 한가운데에서 끝까지의 거리다
        private static bool IsFlat(string kind, out float reach)
        {
            Bounds bounds = OrbKit.Prop(kind).GetComponentsInChildren<MeshFilter>().Select(part => part.sharedMesh.bounds).Aggregate((a, b) => { a.Encapsulate(b); return a; });
            reach = Mathf.Max(bounds.extents.x, bounds.extents.z);
            return reach > 0.6f && bounds.size.y < reach * 1.5f;
        }

        private static bool IsLevel(IslandPlan plan, Vector2 at, float reach) =>
            Enumerable.Range(0, 16).All(i => Mathf.Abs(plan.Height(at + V(Mathf.Cos(i * 0.785f), Mathf.Sin(i * 0.785f)) * (reach * (i < 8 ? 0.5f : 0.95f))) - plan.Height(at)) < 0.45f);

        private static bool IsFree(IslandPlan plan, Vector2 at) =>
            plan.Inland(at) > 1.4f && plan.Height(at) > 1.7f && !plan.IsBlocked(at, 0.9f) && plan.TrailDistance(at) > 1.1f && !plan.InRamp(at) && !plan.InPassage(at) && !plan.InWaterway(at)
            && plan.SocketInside(at) < -RingClear && !plan.Flats.Any(flat => Vector2.Distance(at, V(flat.x, flat.y)) < Mathf.Min(flat.z, 4f));
    }
}
