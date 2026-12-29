using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEditor;
using UnityEngine;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 고정 카메라와 판 사이에 선 장식을 치운다. 판의 칸, 되돌리는 발판, 받침, 던지는 곳은 언제나 훤히 보여야 한다.
    /// 문, 판의 돌, 우리처럼 게임에 쓰이는 것은 건드리지 않는다.
    /// </summary>
    public static class Sightlines
    {
        // 가장 낮게 내려다보는 화면의 각도. 여기서 안 가리면 더 높은 화면에서도 안 가린다
        private const float LowPitch = 50f, LookReach = 30f;
        // 나무와 덤불은 네모 상자보다 속이 비어 있어서 줄여서 잰다
        private const float LeafFit = 0.72f;
        // 이보다 넓은 것은 장식이 아니라 풍경이라 알리기만 한다
        private const float MostWide = 6f, CellGap = 2f, PlateRoom = 1.7f, TargetLift = 0.35f;
        private static readonly string[] Kept = { "Puzzle_", "ResetPlate", "LaunchSpot", "Terrain", "OrbBridge" };

        public static void Clear(IslandSite site, IsleLayout layout)
        {
            Transform root = site.Root;
            List<Vector3> targets = Targets(site, layout);
            Vector3 toEye = Quaternion.Euler(LowPitch, 0f, 0f) * Vector3.back;
            // 되돌리는 발판과 그 뒤의 손잡이 위에 걸친 것도 치운다
            Vector3[] plates = root.GetComponentsInChildren<ResetPlate>(true).SelectMany(plate => new[] { plate.transform.position, plate.transform.position + Vector3.forward * 1.6f })
                // 굴의 문 앞을 막고 선 것도 치운다
                .Concat(layout.Burrows.SelectMany(burrow => burrow.Mouths).SelectMany(mouth => new[] { 2.6f, 4.2f }.Select(front => root.TransformPoint(site.Plan.OnGround(mouth + Vector2.down * front))))).ToArray();
            var gone = new List<string>();
            var wide = new HashSet<string>();
            foreach (GameObject thing in Decor(root))
            {
                Renderer[] looks = thing.GetComponentsInChildren<Renderer>();
                bool isLeafy = PrefabUtility.IsPartOfPrefabInstance(thing);
                bool isHiding = looks.Any(look =>
                {
                    Bounds bounds = look.bounds;
                    if (plates.Any(at => new Vector2(Mathf.Max(0f, Mathf.Abs(at.x - bounds.center.x) - bounds.extents.x), Mathf.Max(0f, Mathf.Abs(at.z - bounds.center.z) - bounds.extents.z)).magnitude < PlateRoom)) return true;
                    if (isLeafy) bounds.extents *= LeafFit;
                    return targets.Any(at => bounds.IntersectRay(new Ray(at, toEye), out float far) && far < LookReach);
                });
                if (!isHiding) continue;
                if (looks.Max(look => Mathf.Max(look.bounds.size.x, look.bounds.size.z)) > MostWide)
                {
                    wide.Add(thing.name);
                    continue;
                }

                foreach (BoxCollider block in thing.GetComponentsInChildren<BoxCollider>())
                {
                    Vector3 at = root.InverseTransformPoint(block.transform.position);
                    site.Plan.Obstacles.RemoveAll(obstacle => Vector2.Distance(obstacle.Center, new Vector2(at.x, at.z)) < 0.1f);
                }

                gone.Add(thing.name);
                Object.DestroyImmediate(thing);
            }

            foreach (GrowthEffect growth in root.GetComponentsInChildren<GrowthEffect>(true)) Forget(growth);

            Debug.Log($"{site.Plan.Name} 판을 가려서 치움 {gone.Count}: {string.Join(", ", gone.Distinct())}" + (wide.Count > 0 ? " / 넓어서 남김: " + string.Join(", ", wide) : ""));
        }

        // 치운 풀을 돋아날 차례에서도 뺀다. 빈 칸이 남으면 시작하자마자 오류가 난다
        private static void Forget(GrowthEffect growth)
        {
            var saved = new SerializedObject(growth);
            SerializedProperty pieces = saved.FindProperty("pieces");
            for (int i = pieces.arraySize - 1; i >= 0; i--)
                if (pieces.GetArrayElementAtIndex(i).objectReferenceValue == null) pieces.DeleteArrayElementAtIndex(i);
            saved.ApplyModifiedPropertiesWithoutUndo();
        }

        private static List<Vector3> Targets(IslandSite site, IsleLayout layout)
        {
            var targets = new List<Vector3>();
            foreach (Rect area in layout.Boards.GroupBy(board => board.Seam).Select(seam => seam.First().Area))
            {
                float height = layout.HeightOf(layout.Boards.First(board => board.Area == area).Level) + TargetLift;
                for (float x = area.xMin + CellGap * 0.5f; x < area.xMax; x += CellGap)
                    for (float z = area.yMin + CellGap * 0.5f; z < area.yMax; z += CellGap) targets.Add(site.Root.TransformPoint(new Vector3(x, height, z)));
            }

            IEnumerable<Transform> spots = site.Root.GetComponentsInChildren<ResetPlate>(true).Select(plate => plate.transform).Concat(site.Root.GetComponentsInChildren<LaunchSpot>(true).Select(spot => spot.transform));
            foreach (Vector3 at in spots.Select(spot => spot.position).Append(site.Root.TransformPoint(site.Plan.OnGround(layout.Seat))))
                for (int x = -1; x <= 1; x++)
                    for (int z = 0; z <= 1; z++) targets.Add(at + new Vector3(x * 0.8f, TargetLift, z * 1.5f));
            return targets;
        }

        // 부딪히는 상자를 두른 조형물과 프리팹 소품. 스크립트가 붙은 것은 장치라서 뺀다
        private static List<GameObject> Decor(Transform root) => root.GetComponentsInChildren<Transform>().Where(item =>
        {
            if (item == root || item.GetComponentInChildren<Renderer>() == null || item.GetComponentInChildren<MonoBehaviour>() != null) return false;
            bool isProp = PrefabUtility.IsAnyPrefabInstanceRoot(item.gameObject), isStatue = item.GetComponent<MeshRenderer>() != null && item.Find("Block") != null;
            if (!isProp && !isStatue) return false;
            for (Transform up = item; up != root; up = up.parent)
                if (Kept.Any(up.name.StartsWith) || (up != item && (up.GetComponent<OrbGate>() != null || up.GetComponent<HeartResult>() != null || PrefabUtility.IsPartOfPrefabInstance(up)))) return false;
            return true;
        }).Select(item => item.gameObject).ToList();
    }
}
