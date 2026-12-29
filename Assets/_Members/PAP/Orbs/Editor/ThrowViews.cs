using System.Collections.Generic;
using System.Linq;
using PAP.EditorTools;
using UnityEngine;

namespace PAP.Orbs.EditorTools
{
    /// <summary>
    /// 던지는 곳의 화면. 던지는 돌마루와 건너편 섬의 둥지가 한 화면에 들어오게 잡아, 구슬이 저쪽에 떨어지는 것까지 보인다.
    /// 건너편 섬이 제자리에 놓인 다음에야 잴 수 있어서 섬을 모두 옮긴 뒤에 부른다.
    /// </summary>
    public static class ThrowViews
    {
        /// <summary>돌마루에서 이만큼 안에 서면 이 화면을 붙든다.</summary>
        public const float ZoneHalf = 5f;
        // 화면에 꼭 담는 돌마루의 반쪽 크기. 그 밖은 화면 가장자리의 여유로 보인다
        private const float StandHalf = 4.2f;
        // 화면 가장자리에 남기는 여유, 둥지의 반지름, 구슬이 가장 높이 뜨는 자리
        private const float Edge = 0.12f, NestRadius = 3f, FlyRise = 3.4f;
        // 가려지는 자리가 비슷하면 비스듬한 화면을 고른다. 둥지가 가려지는 것은 더 무겁게 친다
        private const float SteepCost = 0.4f, NestCost = 3f;
        private const int Rings = 3, Around = 12;

        private static readonly float[] Pitches = { 46f, 50f, 54f, 60f, 66f, 72f };

        public static string NameOf(string from, string to) => $"Strait_{from}{to}";

        public static void Fit(Transform isle, string room, Transform launch, Transform nest)
        {
            Physics.SyncTransforms();
            CameraArea area = isle.GetComponentsInChildren<CameraArea>(true).First(item => item.name == "Area_" + room);
            Vector3 stand = launch.position, landing = nest.position;
            List<Vector3> stands = Disc(stand, ZoneHalf), rests = Disc(landing, NestRadius);
            var must = new List<Vector3> { (stand + landing) * 0.5f + Vector3.up * FlyRise };
            must.AddRange(rests);
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2) must.Add(stand + new Vector3(x, 0f, z) * StandHalf);

            (float Pitch, Vector3 Eye, float Cost) best = Pitches.Select((pitch, i) =>
            {
                Vector3 eye = EyeOf(pitch, must);
                return (pitch, eye, stands.Count(at => !CameraArea.Sees(eye, at)) + rests.Count(at => !CameraArea.Sees(eye, at)) * NestCost + i * SteepCost);
            }).OrderBy(view => view.Item3).First();
            area.Shot.transform.SetPositionAndRotation(best.Eye, Quaternion.Euler(best.Pitch, 0f, 0f));
        }

        // 그 각도에서 must가 모두 여유 있게 들어오는 가장 가까운 자리
        private static Vector3 EyeOf(float pitch, List<Vector3> must)
        {
            Quaternion look = Quaternion.Euler(pitch, 0f, 0f);
            float tall = Mathf.Tan(BuildKit.AreaFov * 0.5f * Mathf.Deg2Rad) * (1f - Edge), wide = tall * WorldBuilder.ViewAspect;
            List<Vector3> seen = must.Select(at => Quaternion.Inverse(look) * at).ToList();
            float back = Mathf.Min(Depth(at => at.x, wide), Depth(at => at.y, tall));
            return look * new Vector3(Middle(at => at.x, wide), Middle(at => at.y, tall), back);

            float Low(System.Func<Vector3, float> side, float slope) => seen.Min(at => side(at) + slope * at.z);
            float High(System.Func<Vector3, float> side, float slope) => seen.Max(at => side(at) - slope * at.z);
            float Depth(System.Func<Vector3, float> side, float slope) => (Low(side, slope) - High(side, slope)) / (2f * slope);
            float Middle(System.Func<Vector3, float> side, float slope) => (Low(side, slope) + High(side, slope)) * 0.5f;
        }

        // 그 둘레에서 실제로 땅이 있는 자리
        private static List<Vector3> Disc(Vector3 middle, float radius)
        {
            var points = new List<Vector3> { middle };
            for (int ring = 1; ring <= Rings; ring++)
                for (int i = 0; i < Around; i++)
                {
                    Vector3 at = middle + Quaternion.Euler(0f, i * 360f / Around, 0f) * Vector3.forward * (radius * ring / Rings);
                    if (Physics.Raycast(at + Vector3.up * 1.5f, Vector3.down, out RaycastHit hit, 3f, 1, QueryTriggerInteraction.Ignore)) points.Add(hit.point);
                }

            return points;
        }
    }
}
