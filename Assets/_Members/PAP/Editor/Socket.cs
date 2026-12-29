using System.Linq;
using UnityEngine;

namespace PAP.EditorTools
{
    /// <summary>섬에서 빠져 있는 자리 하나. 몇 개의 점을 부드럽게 이은 닫힌 선이다.</summary>
    public class Socket
    {
        private const int Smoothness = 5;
        // 이보다 먼 자리는 테두리까지 재지 않고 넓이로 어림한다
        private const float Far = 10f;

        /// <summary>섬 밖까지 넓어지는 조각인지. 아니면 섬 안의 구멍이다</summary>
        public readonly bool IsOuter;
        public readonly Rect Box;
        private readonly Vector2[] line;

        public Socket(Vector2[] corners, bool isOuter)
        {
            IsOuter = isOuter;
            int count = corners.Length;
            line = Enumerable.Range(0, count * Smoothness).Select(i => Curve(corners[(i / Smoothness + count - 1) % count], corners[i / Smoothness], corners[(i / Smoothness + 1) % count], corners[(i / Smoothness + 2) % count], i % Smoothness / (float)Smoothness)).ToArray();
            Box = Rect.MinMaxRect(line.Min(p => p.x), line.Min(p => p.y), line.Max(p => p.x), line.Max(p => p.y));
        }

        /// <summary>이 자리를 담은 네모까지의 거리. 네모 안이면 0</summary>
        public float Away(Vector2 p) => new Vector2(Mathf.Max(0f, Mathf.Max(Box.xMin - p.x, p.x - Box.xMax)), Mathf.Max(0f, Mathf.Max(Box.yMin - p.y, p.y - Box.yMax))).magnitude;

        /// <summary>테두리에서 안쪽으로 들어온 거리. 바깥이면 음수</summary>
        public float Inside(Vector2 p)
        {
            float away = Away(p);
            if (away > Far) return -away;
            bool isIn = false;
            float best = float.MaxValue;
            for (int i = 0, j = line.Length - 1; i < line.Length; j = i++)
            {
                Vector2 a = line[j], b = line[i], way = b - a, offset = p - a;
                if (a.y > p.y != b.y > p.y && p.x < way.x * offset.y / way.y + a.x) isIn = !isIn;
                best = Mathf.Min(best, (offset - way * Mathf.Clamp01(Vector2.Dot(offset, way) / way.sqrMagnitude)).sqrMagnitude);
            }

            return isIn ? Mathf.Sqrt(best) : -Mathf.Sqrt(best);
        }

        private static Vector2 Curve(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t) =>
            0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
    }
}
