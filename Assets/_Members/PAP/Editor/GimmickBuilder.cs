using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static PAP.EditorTools.IslandPlan;
using static PAP.EditorTools.LowPolyMesh;

namespace PAP.EditorTools
{
    /// <summary>
    /// 섬마다 다른 퍼즐 장치와 조형물을 놓을 때 함께 쓰는 도구. 섬별 배치는 GimmickIslands.cs에 있다.
    /// </summary>
    public static partial class GimmickBuilder
    {
        private const float WaterLevel = 1.7f;

        public static void Build(IslandSite site)
        {
            switch (site.Plan.Name)
            {
                case "Island_Plains": Plains(site); break;
                case "Island_Desert": Desert(site); break;
                case "Island_River": River(site); break;
                case "Island_Ice": Ice(site); break;
                case "Island_Volcano": Volcano(site); break;
            }
        }

        // ---------------------------------------------------------------- 평지

        // ---------------------------------------------------------------- 여러 섬이 함께 쓰는 배치 도구

        /// <summary>조형물을 세우고 상자 하나로 막는다.</summary>
        private static GameObject Put(IslandSite site, string name, float x, float z, float yaw, float height, float width, float depth, System.Action<LowPolyMesh> build, float lift = 0f)
        {
            GameObject thing = site.Place(name, x, z, yaw, build, lift);
            site.Block(thing, Vector3.up * (height * 0.5f), new Vector3(width, height, depth));
            return thing;
        }

        private static void House(IslandSite site, float x, float z, float yaw, int seed)
        {
            GameObject house = site.Place("RuinedHouse", x, z, yaw, m => Structures.RuinedHouse(m, seed));
            site.Block(house, new Vector3(0f, 1.4f, 2f), new Vector3(5.4f, 3.2f, 0.7f));
            site.Block(house, new Vector3(-2.4f, 1.2f, 0f), new Vector3(0.7f, 2.8f, 4f));
            site.Block(house, new Vector3(2.4f, 0.8f, 0.4f), new Vector3(0.7f, 1.9f, 3.2f));
            site.Block(house, new Vector3(-1.6f, 0.6f, -2f), new Vector3(1.9f, 1.6f, 0.7f));
        }

        // x, z, 방향
        private static void Fences(IslandSite site, params Vector3[] spots)
        {
            for (int i = 0; i < spots.Length; i++) Put(site, "Fence", spots[i].x, spots[i].y, spots[i].z, 1f, 4.6f, 0.3f, m => Structures.Fence(m, 4.6f, 3 + i));
        }

        private static GameObject Grow(IslandSite site, Transform holder, string prop, Vector2 at, float scale, float yaw)
        {
            GameObject plant = BuildKit.Spawn(WorldBuilder.Props[prop], holder);
            plant.transform.localPosition = site.Plan.OnGround(at, -0.05f);
            plant.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            plant.transform.localScale = Vector3.one * scale;
            return plant;
        }

        // 물이 빠지면 같이 내려가도록 수면의 자식으로 띄운다
        private static void Float(Transform water, float level, params Vector2[] spots)
        {
            for (int i = 0; i < spots.Length; i++)
            {
                GameObject pads = BuildKit.Spawn(WorldBuilder.Props["LilyPad"], water);
                pads.transform.localPosition = new Vector3(spots[i].x, level, spots[i].y);
                pads.transform.localRotation = Quaternion.Euler(0f, i * 77f, 0f);
                pads.transform.localScale = Vector3.one * (1.1f + i % 3 * 0.25f);
            }
        }

        private static void Lanterns(IslandSite site, Color color, params Vector2[] spots)
        {
            foreach (Vector2 spot in spots)
            {
                GameObject lantern = site.Place("Lantern", spot.x, spot.y, 0f, m => Structures.Lantern(m, color));
                site.Block(lantern, Vector3.up * 0.8f, new Vector3(0.6f, 1.8f, 0.6f));
                var light = BuildKit.Child(lantern.transform, "Light", new Vector3(0f, 1.4f, -0.3f)).gameObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(1f, 0.7f, 0.38f);
                light.range = 5f;
                light.intensity = 4f;
            }
        }

        // ---------------------------------------------------------------- 사막

        // 가운데로 갈수록 어두워지는 소용돌이
        private static void PaintMire(Mesh mesh)
        {
            Vector3[] points = mesh.vertices;
            var colors = new Color[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 p = new Vector2(points[i].x, points[i].z) - IslandPlans.Mire;
                float swirl = Mathf.Sin(p.magnitude * 4.5f + Mathf.Atan2(p.y, p.x) * 2f) * 0.5f + 0.5f;
                colors[i] = Shade(Color.Lerp(Hex("8E6237"), Hex("BE8F54"), swirl * 0.6f + p.magnitude * 0.12f), Mathf.Lerp(0.6f, 1f, p.magnitude / 3f));
            }

            mesh.colors = colors;
            UnityEditor.EditorUtility.SetDirty(mesh);
        }

        private static void StoneBridge(IslandSite site, Passage passage, Color color)
        {
            Vector2 middle = (passage.A + passage.B) * 0.5f, way = passage.B - passage.A;
            float half = way.magnitude * 0.5f;
            GameObject bridge = BuildKit.Model(site.Root, "StoneBridge", site.MeshName("StoneBridge"), new Vector3(middle.x, site.BridgeBase(passage.A, passage.B) - 0.02f, middle.y),
                -Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg, m => Structures.ArchBridge(m, half, 2.1f, color));
            site.Deck(bridge, half, 2.1f, x => Structures.BridgeY(x, half));
        }

        // 꺼져 있다가 물머리부터 밀려드는 물. line은 물머리가 지나는 자리와 반폭(w)
        private static FlowFront CreateFlood(Transform holder, List<Vector4> line, float strength, params GameObject[] waters)
        {
            // 물머리가 간 거리로 바로 찾을 수 있게 1m 간격으로 다시 나눈다
            var route = new List<Vector4> { line[0] };
            float next = 1f, length = 0f;
            for (int i = 1; i < line.Count; i++)
            {
                float piece = Vector3.Distance(line[i - 1], line[i]);
                for (; next <= length + piece; next++) route.Add(Vector4.Lerp(line[i - 1], line[i], (next - length) / piece));
                length += piece;
            }

            var front = holder.gameObject.AddComponent<FlowFront>();
            BuildKit.SetFields(front, ("spray", BuildKit.CreateSpray(holder, strength)));
            BuildKit.SetArray(front, "waters", waters.Select(water => (Object)water.GetComponent<Renderer>()).ToList());
            BuildKit.SetRoute(front, "route", route);
            holder.gameObject.SetActive(false);
            return front;
        }

        // 물건이 빠지면 거품이 일고, 항아리에는 물이 찬다
        private static void MakeFresh(GameObject pool)
        {
            pool.AddComponent<MeshCollider>();
            pool.AddComponent<FreshWater>();
        }

        // ---------------------------------------------------------------- 강

        private static GameObject CreateRiver(IslandSite site, string name, List<Vector3> points, float halfWidth, Vector3 mouth)
        {
            GameObject water = site.Stream(site.Root, name, points, halfWidth, BuildKit.Water);
            water.AddComponent<MeshCollider>();
            var waypoints = new List<Object>();
            for (int i = 2; i < points.Count - 1; i += 3)
            {
                if (points[i].y < WaterLevel - 0.3f) break;
                waypoints.Add(BuildKit.Child(water.transform, "Waypoint_" + waypoints.Count, points[i] + Vector3.up * 0.05f));
            }

            Transform landing = BuildKit.Child(water.transform, "StoneLanding", mouth); // 걸을 수 있는 자리를 계산한 뒤 옮긴다
            var river = water.AddComponent<River>();
            BuildKit.SetFields(river, ("landing", landing));
            BuildKit.SetArray(river, "waypoints", waypoints);
            return water;
        }

        private static void ConnectRiver(GameObject falls, GameObject main)
        {
            var river = falls.AddComponent<River>();
            BuildKit.SetFields(river, ("landing", main.transform.Find("StoneLanding")));
            BuildKit.SetArray(river, "waypoints", main.GetComponentsInChildren<Transform>().Where(child => child.name.StartsWith("Waypoint")).Cast<Object>().ToList());
        }

        // ---------------------------------------------------------------- 얼음과 화산

        private static readonly Vector2 FrozenLake = V(4f, 0f);

        private static GameObject IceSheet(IslandSite site, Vector2 center, float radius)
        {
            float size = Mathf.Ceil(radius) + 0.5f;
            GameObject sheet = site.Pool(site.Root, "Ice", new Rect(center.x - size, center.y - size, size * 2f, size * 2f), IslandPlans.Ground - 0.03f, BuildKit.IceMaterial, p => Vector2.Distance(p, center) < radius);
            PaintIce(sheet.GetComponent<MeshFilter>().sharedMesh);
            sheet.AddComponent<MeshCollider>().sharedMaterial = BuildKit.IceSlide;
            sheet.AddComponent<IceSurface>();
            return sheet;
        }

        // 얼음 속으로 번진 흰 금
        private static void CreateIceCracks(IslandSite site, Transform lake)
        {
            var mesh = new LowPolyMesh();
            var random = new System.Random(12);
            float level = IslandPlans.Ground - 0.02f;
            for (int i = 0; i < 16; i++)
            {
                float angle = Range(random, 0f, 6.28f);
                Vector2 at = FrozenLake + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Range(random, 0.5f, 5f);
                float heading = Range(random, 0f, 6.28f), width = Range(random, 0.03f, 0.075f);
                for (int k = 0; k < 9; k++)
                {
                    heading += Range(random, -0.55f, 0.55f);
                    Vector2 way = new Vector2(Mathf.Cos(heading), Mathf.Sin(heading)), next = at + way * Range(random, 0.4f, 0.9f), side = Vector2.Perpendicular(way) * width * (1f - k / 10f);
                    if (Vector2.Distance(next, FrozenLake) > 7f) break;
                    mesh.Quad(new Vector3(at.x + side.x, level, at.y + side.y), new Vector3(next.x + side.x, level, next.y + side.y), new Vector3(next.x - side.x, level, next.y - side.y), new Vector3(at.x - side.x, level, at.y - side.y), Hex("DCEBF1"));
                    at = next;
                }
            }

            BuildKit.NoShadow(BuildKit.Part(lake, "Cracks", BuildKit.SaveMesh(site.MeshName("Cracks"), mesh.ToMesh()), BuildKit.Toon));
        }

        private static void PaintIce(Mesh mesh)
        {
            Vector3[] points = mesh.vertices;
            var colors = new Color[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                float deep = Mathf.PerlinNoise(points[i].x * 0.35f + 40f, points[i].z * 0.35f + 40f);
                colors[i] = Color.Lerp(Hex("33698A"), Hex("86B2C6"), deep * deep + 0.12f);
            }

            mesh.colors = colors;
            UnityEditor.EditorUtility.SetDirty(mesh);
        }

    }
}
