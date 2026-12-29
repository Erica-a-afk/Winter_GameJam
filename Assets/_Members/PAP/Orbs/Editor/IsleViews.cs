using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEditor;
using UnityEngine;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 섬의 고정 카메라를 놓는다. 구슬을 하나씩 꽂아 보며 거북이가 걸어갈 수 있는 자리를 모두 찾고,
    /// 벼랑이나 문에 가려 안 보이는 자리가 있으면 그곳을 더 높이서 내려다보는 카메라를 더한다.
    /// </summary>
    public static class IsleViews
    {
        // 살펴볼 자리의 간격과, 화면 가장자리에 남길 여유
        private const float Step = 1.6f, Enough = 0.26f;
        private const float ExtraHalfX = 10.4f, ExtraHalfZ = 7.6f;
        private const int Most = 40;
        // 문과 우리 속이 비스듬히 보이도록, 판 화면에서는 이만큼까지 더 가려져도 낮은 각도를 고른다. 가려진 자리는 다른 카메라가 맡는다
        private const float Tolerance = 0.04f;
        // 판 화면의 가장자리에 남길 여유와, 보상까지 담으려고 넓혀도 되는 한도
        private const float Edge = 0.1f, MostZoom = 1.3f, PrizeHeight = 1f;
        // 되돌리는 장치의 크기와, 판에서 이만큼 안에 있으면 그 판의 것으로 친다
        private const float ResetHalf = 1.2f, BellBack = 1.9f, BellHeight = 1.8f, ResetReach = 6f;

        // 받침과 비탈의 화면은 그 둘레 이만큼 안에서 걷는 자리가 가장 잘 보이는 각도로 정한다
        private const float NearX = 6f, NearZ = 5f, TurnCost = 0.25f;
        // 내려다볼수록 섬의 모양이 납작해 보여서, 같은 값이면 낮은 각도의 화면을 더한다
        private const float SteepCost = 0.012f;

        private static readonly float[] Pitches = { 50f, 54f, 60f, 66f, 72f, 77f };

        public static List<Object> Create(IslandSite site, IsleParts parts)
        {
            IslandPlan plan = site.Plan;
            Transform root = site.Root;
            // 다 지은 섬들이 아직 같은 자리에 겹쳐 있어, 재는 동안 치워 둔다
            List<GameObject> others = root.parent.Cast<Transform>().Where(isle => isle != root).Select(isle => isle.gameObject).ToList();
            foreach (GameObject isle in others) isle.SetActive(false);
            List<Vector3>[] walks = Walks(site, parts);

            // 판의 화면은 붙들고 있으므로, 판을 푸는 자리가 가장 많이 보이는 각도로 정한다
            IsleLayout layout = IsleLayout.Of(plan);
            foreach (IGrouping<int, Board> seam in layout.Boards.GroupBy(board => board.Seam))
            {
                IslandPlan.Room room = plan.Rooms.First(item => item.Name == "Seam_" + seam.Key);
                Vector2 zone = room.Zone ?? room.Half, middle = room.Center + room.ZoneOffset;
                Vector3[] corners = { At(middle, -zone.x, -zone.y), At(middle, zone.x, -zone.y), At(middle, -zone.x, zone.y), At(middle, zone.x, zone.y) };
                Vector3 At(Vector2 from, float x, float z) => new Vector3(from.x + x, room.Height, from.y + z);
                Vector3[] prizes = Sockets.PrizesNear(layout, seam).Select(at => new Vector3(at.x, room.Height + PrizeHeight, at.y)).ToArray();
                // 되돌리는 발판과 그 뒤의 종도 판의 일부다. 화면 밖으로 잘리면 무엇인지 알 수 없다
                Rect area = seam.First().Area;
                IEnumerable<Vector3> resets = root.GetComponentsInChildren<ResetPlate>(true).Select(plate => root.InverseTransformPoint(plate.transform.position))
                    .Where(at => OrbBoards.Distance(area, new Vector2(at.x, at.z)) < ResetReach)
                    .SelectMany(at => new[] { at + new Vector3(-ResetHalf, 0f, -ResetHalf), at + new Vector3(ResetHalf, 0f, -ResetHalf), at + new Vector3(-ResetHalf, BellHeight, BellBack), at + new Vector3(ResetHalf, BellHeight, BellBack) });
                Vector3[] whole = corners.Concat(resets).ToArray();
                // 발판이 한쪽으로 나가 있으면 화면을 넓히는 대신 그쪽으로 조금 옮긴다. 들어서는 구역은 그대로 둔다
                Vector2 slide = new Vector2((whole.Min(at => at.x) + whole.Max(at => at.x)) * 0.5f - room.Center.x, 0f);
                room.Center += slide;
                room.ZoneOffset -= slide;
                List<(Vector2 Half, float Lower)> frames = Pitches.Select(pitch => Frame(room, pitch, whole, prizes)).ToList();
                var hidden = new int[Pitches.Length];
                int total = 0;
                foreach (Board board in seam)
                {
                    List<Vector3> spots = walks[(int)board.Orb].Where(at => Mathf.Abs(at.x - middle.x) < zone.x && Mathf.Abs(at.z - middle.y) < zone.y).ToList();
                    total += spots.Count;
                    GameObject world = parts.Worlds[(int)board.Orb].Root.gameObject;
                    world.SetActive(true);
                    Physics.SyncTransforms();
                    for (int i = 0; i < Pitches.Length; i++)
                    {
                        (room.Half, room.Lower) = frames[i];
                        Vector3 eye = WorldBuilder.EyeOf(room, Pitches[i]);
                        hidden[i] += spots.Count(at => !CameraArea.Sees(eye, at));
                    }

                    world.SetActive(false);
                }

                int best = System.Array.FindIndex(hidden, count => count <= hidden.Min() + total * Tolerance);
                room.Pitch = Pitches[best];
                (room.Half, room.Lower) = frames[best];
                room.Zone = zone;
            }

            foreach (IslandPlan.Room room in plan.Rooms.Where(item => item.Name == "Seat" || item.Name.StartsWith("Step_")))
            {
                List<Vector3> spots = walks[^1].Where(at => Mathf.Abs(at.x - room.Center.x) < NearX && Mathf.Abs(at.z - room.Center.y) < NearZ).ToList();
                room.Pitch = Pitches.Take(4).Select((pitch, i) => (pitch, Cost: spots.Count(at => !CameraArea.Sees(WorldBuilder.EyeOf(room, pitch), at)) + i * TurnCost)).OrderBy(item => item.Cost).First().pitch;
            }

            List<CameraArea> areas = plan.Rooms.Select(room => WorldBuilder.CreateRoom(root, room)).ToList();
            for (int i = 0; i < walks.Length; i++)
            {
                GameObject world = i < parts.Worlds.Length ? parts.Worlds[i].Root.gameObject : null;
                if (world != null) world.SetActive(true);
                Physics.SyncTransforms();
                Cover(plan, root, areas, walks[i]);
                if (world != null) world.SetActive(false);
            }

            foreach (GameObject isle in others) isle.SetActive(true);
            Physics.SyncTransforms();
            return areas.Select(area => (Object)area).ToList();
        }

        // 판을 푸는 자리와 보상이 모두 들어오는 가장 좁은 화면. 보상까지 담으면 너무 넓어질 때는 판만 담는다
        private static (Vector2 Half, float Lower) Frame(IslandPlan.Room room, float pitch, Vector3[] corners, Vector3[] prizes)
        {
            (Vector2 half, float lower) = (room.Half, room.Lower);
            Quaternion look = Quaternion.Euler(pitch, 0f, 0f);
            (Vector2 Half, float Lower) found = (half, lower);
            foreach (Vector3[] must in new[] { corners.Concat(prizes).ToArray(), corners })
            {
                float most = float.MinValue;
                for (float zoom = 0.8f; zoom <= MostZoom && most < Edge; zoom += 0.04f)
                    for (float shift = -7f; shift <= 7f; shift += 0.5f)
                    {
                        (room.Half, room.Lower) = (half * zoom, lower + shift);
                        Vector3 eye = WorldBuilder.EyeOf(room, pitch);
                        float margin = must.Min(at => CameraArea.GetMargin(eye, look, BuildKit.AreaFov, at, WorldBuilder.ViewAspect));
                        if (margin <= most) continue;
                        most = margin;
                        found = (room.Half, room.Lower);
                    }

                if (most >= Edge) break;
            }

            (room.Half, room.Lower) = (half, lower);
            return found;
        }

        // 구슬 다섯, 그리고 빈자리일 때 걸어갈 수 있는 자리. 문은 모두 열렸다고 본다
        private static List<Vector3>[] Walks(IslandSite site, IsleParts parts)
        {
            Transform root = site.Root;
            Rect whole = site.Plan.Bounds;
            Vector3 spawn = root.Find("SpawnPoint").position;
            Collider wall = root.GetComponentsInChildren<Collider>(true).First(item => item.name == "HoleWall");
            List<Collider> gates = root.GetComponentsInChildren<OrbGate>(true).Select(gate => (Collider)new SerializedObject(gate).FindProperty("blocker").objectReferenceValue).ToList();
            foreach (Collider gate in gates) gate.enabled = false;
            var walks = new List<Vector3>[parts.Worlds.Length + 1];
            for (int i = 0; i < walks.Length; i++)
            {
                GameObject world = i < parts.Worlds.Length ? parts.Worlds[i].Root.gameObject : null;
                if (world != null) world.SetActive(true);
                wall.enabled = world == null;
                Physics.SyncTransforms();
                var points = new List<Vector3>();
                for (float x = whole.xMin - 30f; x < whole.xMax + 30f; x += Step)
                    for (float z = whole.yMin - 30f; z < whole.yMax + 30f; z += Step)
                        if (Physics.Raycast(new Vector3(x, 40f, z), Vector3.down, out RaycastHit hit, 41f, 1, QueryTriggerInteraction.Ignore) && (hit.collider.name == "Terrain" || hit.collider.name.Contains("Bridge"))) points.Add(hit.point);
                WalkPruner.Prune(root, spawn, new List<Vector3>(), points, Enumerable.Repeat(-1, points.Count).ToList());
                walks[i] = points;
                if (world != null) world.SetActive(false);
            }

            wall.enabled = true;
            foreach (Collider gate in gates) gate.enabled = true;
            return walks;
        }

        // 안 보이는 자리를 가장 많이 메우는 카메라부터 하나씩 더한다
        private static void Cover(IslandPlan plan, Transform root, List<CameraArea> areas, List<Vector3> walk)
        {
            List<Vector3> hidden = walk.Where(at => !areas.Any(area => area.IsIndoor ? area.DistanceTo(at) <= 0f : area.GetMargin(at, WorldBuilder.ViewAspect) >= Enough && area.Sees(at))).ToList();
            for (int count = 0; hidden.Count > 0 && count < Most; count++)
            {
                IslandPlan.Room best = null;
                float bestSeen = 0f;
                foreach (Vector3 at in hidden)
                    foreach (float pitch in Pitches.Skip(1))
                    {
                        var room = new IslandPlan.Room { Name = "Clear", Center = new Vector2(at.x, at.z), Half = new Vector2(ExtraHalfX, ExtraHalfZ), Height = at.y, Pitch = pitch };
                        float seen = hidden.Count(point => IsSeen(room, pitch, point)) * (1f - (pitch - Pitches[1]) * SteepCost);
                        if (seen <= bestSeen) continue;
                        (best, bestSeen) = (room, seen);
                    }

                // 처마나 고인돌 바로 밑처럼 어디서도 안 보이는 자리만 남았다
                if (best == null) break;
                plan.Rooms.Add(best);
                areas.Add(WorldBuilder.CreateRoom(root, best));
                hidden.RemoveAll(point => IsSeen(best, best.Pitch, point));
            }
        }

        private static bool IsSeen(IslandPlan.Room room, float pitch, Vector3 at)
        {
            Quaternion look = Quaternion.Euler(pitch, 0f, 0f);
            Vector3 eye = WorldBuilder.EyeOf(room, pitch);
            return CameraArea.GetMargin(eye, look, BuildKit.AreaFov, at, WorldBuilder.ViewAspect) >= Enough && CameraArea.Sees(eye, at);
        }
    }
}
