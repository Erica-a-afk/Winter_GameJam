using System.Linq;
using UnityEngine;

namespace PAP
{
    /// <summary>섬 하나. 입구 해변, 구역별 고정 카메라, 물건이 놓여도 되는 땅을 알려준다.</summary>
    public class Island : MonoBehaviour
    {
        private const float ReachDistance = 1.3f;
        private const float ReachHeight = 1.3f;
        private const float ClearRadius = 0.32f;
        private const float ClearLift = 0.5f;

        // 화면 반쪽 크기에 대한 비율. 가장자리까지 이만큼 남으면 다음 카메라로 넘긴다
        private const float EdgeMargin = 0.2f;
        // 새 화면에서 이만큼은 더 안쪽에 보여야 바꾼다. 두 화면 사이를 오락가락하지 않게 한다
        private const float SwitchGain = 0.18f;
        private const float IndoorHold = 0.5f;
        // 벼랑이나 문 뒤라 거북이가 안 보이는 화면은 이만큼 멀리 있는 것으로 친다
        private const float HiddenCost = 0.6f;

        // 해협에 빠졌거나 해안 바위에 걸린 항아리를 건너편 땅이 받아 주는 거리와, 던진 자리보다 높아도 되는 정도
        private const float CatchDistance = 4.5f;
        private const float CatchRise = 1.4f;
        private const float CliffDrop = 1.5f;

        [SerializeField] private MeshCollider terrain;
        [Tooltip("입구 해변에서 거북이가 서는 자리")]
        [SerializeField] private Transform spawnPoint;
        [Tooltip("헤엄쳐 온 거북이가 뭍에 닿는 물가")]
        [SerializeField] private Transform shorePoint;
        [SerializeField] private GameObject hoverRing;
        [SerializeField] private CameraArea[] cameraAreas;
        [SerializeField] private WalkZone[] zones;
        [Tooltip("해협 하나를 두고 마주 보는 섬. 이쪽으로 던진 항아리는 살짝 모자라도 건너편이 받아 준다")]
        [SerializeField] private Island[] neighbours;
        [Tooltip("높은 절벽 위에서 내려 던질 때만 닿는 섬")]
        [SerializeField] private Island belowCliff;
        [Tooltip("거북이가 걸어서 갈 수 있는 자리들. 월드를 만들 때 계산해 둔다")]
        [SerializeField, HideInInspector] private Vector3[] walkPoints;
        [Tooltip("walkPoints마다 속한 zones 번호. -1이면 처음부터 열린 땅")]
        [SerializeField, HideInInspector] private int[] walkZones;

        public Transform SpawnPoint => spawnPoint;
        public Transform ShorePoint => shorePoint;

        private Transform visitor;

        /// <summary>
        /// 이 섬의 from에서 던졌는데 건너편 땅까지는 못 간 항아리를 받아 줄 섬. 없으면 null.
        /// 아직 막힌 땅이나 올려다보는 절벽 위로는 받아 주지 않는다.
        /// </summary>
        public Island FindCatcher(Vector3 point, Vector3 from)
        {
            Island catcher = null;
            float nearest = CatchDistance;
            foreach (Island island in neighbours) Try(island, CatchRise);
            if (belowCliff != null) Try(belowCliff, -CliffDrop);
            return catcher;

            void Try(Island island, float maxRise)
            {
                Vector3 landing = island.FindLanding(point);
                float distance = Vector2.Distance(new Vector2(landing.x, landing.z), new Vector2(point.x, point.z));
                if (distance > nearest || landing.y > from.y + maxRise) return;
                nearest = distance;
                catcher = island;
            }
        }

        /// <summary>섬에 올라온 거북이. 떠나면 null로 비운다.</summary>
        public void Visit(Transform turtle) => visitor = turtle;

        public void SetHighlighted(bool highlighted) => hoverRing.SetActive(highlighted);

        /// <summary>위에서 내려다봤을 때 이 섬 위의 점인지. 섬 클릭 판정용.</summary>
        public bool Contains(Vector3 point) => terrain.Raycast(new Ray(new Vector3(point.x, 40f, point.z), Vector3.down), out _, 60f);

        /// <summary>그 자리의 땅 높이. 땅이 없으면 아주 깊은 바다로 친다.</summary>
        public float GetGroundHeight(Vector3 point) =>
            terrain.Raycast(new Ray(new Vector3(point.x, 40f, point.z), Vector3.down), out RaycastHit hit, 60f) ? hit.point.y : -20f;

        /// <summary>
        /// 지금 보여줄 카메라. 거북이가 화면 가장자리에 닿기 전까지는 그대로 두고,
        /// 벗어나기 직전이나 무언가에 오래 가렸을 때(isHidden) 거북이가 가장 잘 보이는 카메라로 바꾼다.
        /// 실내와 퍼즐 판은 들어가는 즉시 바꾸고 나갈 때까지 그대로 둔다.
        /// </summary>
        public CameraArea FindView(Vector3 point, CameraArea current, float aspect, bool isHidden = false)
        {
            foreach (CameraArea area in cameraAreas)
            {
                if (area.IsIndoor && area.DistanceTo(point) <= (area == current ? IndoorHold : 0f)) return area;
            }

            float margin = current == null || current.IsIndoor ? -1f : current.GetMargin(point, aspect);
            if (margin > EdgeMargin && !isHidden) return current;
            if (isHidden) margin -= HiddenCost;

            CameraArea best = null;
            float bestMargin = margin + SwitchGain;
            foreach (CameraArea area in cameraAreas)
            {
                float candidate = area.IsIndoor ? -1f : area.GetMargin(point, aspect);
                if (candidate <= bestMargin) continue;
                if (!area.Sees(point)) candidate -= HiddenCost;
                if (candidate <= bestMargin) continue;
                bestMargin = candidate;
                best = area;
            }

            if (best != null) return best;
            return current != null ? current : FindArea(point);
        }

        /// <summary>그 자리를 화면 한가운데 가장 가깝게 비추는 카메라 구역.</summary>
        public CameraArea FindFacing(Vector3 point) =>
            cameraAreas.Where(area => area.DistanceTo(point) <= 0f).OrderByDescending(area => area.GetMargin(point, 16f / 9f)).FirstOrDefault() ?? FindArea(point);

        /// <summary>그 자리를 맡은 카메라 구역.</summary>
        public CameraArea FindArea(Vector3 point)
        {
            CameraArea nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (CameraArea area in cameraAreas)
            {
                float distance = area.DistanceTo(point);
                if (distance >= nearestDistance) continue;
                nearestDistance = distance;
                nearest = area;
            }

            return nearest;
        }

        /// <summary>여기 놓인 물건을 거북이가 주우러 갈 수 있는지.</summary>
        public bool IsReachable(Vector3 point)
        {
            int nearest = FindNearest(point, false);
            if (nearest < 0) return false;
            Vector3 offset = transform.TransformPoint(walkPoints[nearest]) - point;
            float height = offset.y;
            offset.y = 0f;
            return offset.magnitude < ReachDistance && Mathf.Abs(height) < ReachHeight;
        }

        /// <summary>거북이가 갈 수 있는 빈 땅 중 가장 가까운 곳.</summary>
        public Vector3 FindLanding(Vector3 from)
        {
            int nearest = FindNearest(from, true);
            return nearest < 0 ? spawnPoint.position : transform.TransformPoint(walkPoints[nearest]);
        }

        private int FindNearest(Vector3 point, bool mustBeClear)
        {
            Vector3 local = transform.InverseTransformPoint(point);
            WalkZone start = FindVisitedZone();
            var isClosed = new bool[zones.Length];
            for (int i = 0; i < zones.Length; i++) isClosed[i] = !zones[i].IsReachableFrom(start);

            int nearest = -1;
            float nearestDistance = float.MaxValue;
            for (int i = 0; i < walkPoints.Length; i++)
            {
                if (walkZones[i] >= 0 && isClosed[walkZones[i]]) continue;
                float x = walkPoints[i].x - local.x, z = walkPoints[i].z - local.z;
                float distance = x * x + z * z;
                if (distance >= nearestDistance || (mustBeClear && !IsClear(walkPoints[i]))) continue;
                nearestDistance = distance;
                nearest = i;
            }

            return nearest;
        }

        // 거북이가 지금 서 있는 구역. 처음부터 열린 땅이거나 섬에 없으면 null
        private WalkZone FindVisitedZone()
        {
            if (visitor == null) return null;
            Vector3 local = transform.InverseTransformPoint(visitor.position);
            int nearest = 0;
            for (int i = 1; i < walkPoints.Length; i++)
                if ((walkPoints[i] - local).sqrMagnitude < (walkPoints[nearest] - local).sqrMagnitude) nearest = i;
            return walkZones[nearest] < 0 ? null : zones[walkZones[nearest]];
        }

        private bool IsClear(Vector3 localPoint)
        {
            Vector3 center = transform.TransformPoint(localPoint) + Vector3.up * ClearLift;
            return !Physics.CheckSphere(center, ClearRadius, ~0, QueryTriggerInteraction.Ignore);
        }
    }
}
