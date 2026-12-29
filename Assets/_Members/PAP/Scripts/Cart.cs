using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace PAP
{
    /// <summary>
    /// 레일 위의 수레. 거북이가 몸을 대고 밀면 막힐 때까지 쭉 굴러간다.
    /// 함지에 물·얼음·용암을 부어 실으면 거북이가 못 가는 곳까지 대신 날라 준다. 잘못 실었으면 다른 것을 부어 바꾼다.
    /// </summary>
    public class Cart : MonoBehaviour, IPourTarget, IFireSource, IPushable
    {
        // 이만큼 계속 대고 있어야 밀린다. 스치기만 해서는 움직이지 않는다
        private const float LeanTime = 0.12f;
        private const float LeanGap = 0.15f;
        // 안 밀리는 쪽을 계속 밀면 이 간격으로 덜컹거린다
        private const float RepeatPause = 0.45f;
        private const float HalfSize = 0.75f;
        // 모서리에 걸쳐 서도 민 것으로 치는 폭과, 미는 쪽으로 걸어야 하는 정도. 대각선으로 걸어도 밀린다
        private const float PushWidth = 1.05f;
        private const float PushFacing = 0.55f;
        private const float Speed = 7f;
        private const float WheelRadius = 0.2f;
        private const float TurnTime = 0.14f;
        private const float BumpAngle = 7f;
        private const float BumpTime = 0.32f;
        private const float TipAngle = 58f;
        private const float TipTime = 0.45f;
        private const float TipPause = 0.5f;
        private const float TumbleTime = 0.6f;
        private const float TumbleTilt = 24f;
        private const float ReturnTime = 0.3f;

        [SerializeField] private CartYard yard;
        [SerializeField] private Vector2Int start;
        [Tooltip("바위를 실은 무거운 수레. 막힌 벽을 들이받아 부순다")]
        [SerializeField] private bool isHeavy;
        [Tooltip("가는 쪽으로 도는 바퀴와 굴대")]
        [SerializeField] private Transform frame;
        [SerializeField] private Transform[] axles;
        [SerializeField] private Transform tub;
        [SerializeField] private GameObject water;
        [SerializeField] private GameObject ice;
        [SerializeField] private GameObject lava;
        [SerializeField] private ParticleSystem dust;

        private float leanTimer;
        private float lastLean;
        private bool isRolling;
        private Vector3 heading = Vector3.forward;

        public Vector2Int Start => start;
        // 숨은 땅 위의 수레는 늦게 깨어난다. 그 전에 저장에서 되돌린 칸을 지우지 않게, 정해 준 적이 없을 때만 처음 칸으로 본다
        private Vector2Int? cell;
        public Vector2Int Cell { get => cell ?? start; set => cell = value; }
        public bool IsHeavy => isHeavy;
        public JarContent Content { get; private set; }
        /// <summary>실린 용암은 꺼지지 않아서, 빈 항아리로 다시 떠 갈 수 있다.</summary>
        public bool IsLit => Content == JarContent.Lava && !isRolling;

        public bool Accepts(JarContent content) =>
            !isHeavy && !isRolling && content != JarContent.Empty && content != Content;

        public void Pour(JarContent content) => Load(content);

        public void Load(JarContent content)
        {
            Content = content;
            water.SetActive(content == JarContent.Water);
            ice.SetActive(content == JarContent.Ice);
            lava.SetActive(content == JarContent.Lava);
        }

        /// <summary>from에서 move 쪽으로 걸을 때 이 수레가 밀릴 방향. 수레 뒤에 서 있지 않으면 false.</summary>
        public bool TryFindPush(Vector3 from, Vector3 move, out Vector3 way) => TryFindPush(from - transform.position, yard.transform, move, out way);

        /// <summary>칸을 따라 놓인 1.5m 상자를 offset 자리에서 move 쪽으로 걸어 밀 때의 방향.</summary>
        public static bool TryFindPush(Vector3 offset, Transform grid, Vector3 move, out Vector3 way)
        {
            Vector3 right = grid.right, forward = grid.forward;
            float x = Vector3.Dot(move, right), z = Vector3.Dot(move, forward);
            Vector3 alongX = right * Mathf.Sign(x), alongZ = forward * Mathf.Sign(z);
            bool isXFirst = Mathf.Abs(x) > Mathf.Abs(z);
            way = isXFirst ? alongX : alongZ;
            if (IsBehind(offset, move, way)) return true;
            way = isXFirst ? alongZ : alongX;
            return IsBehind(offset, move, way);
        }

        private static bool IsBehind(Vector3 offset, Vector3 move, Vector3 way) =>
            Vector3.Dot(move, way) > PushFacing && Vector3.Dot(offset, way) < -HalfSize && Mathf.Abs(Vector3.Dot(offset, Vector3.Cross(Vector3.up, way))) < PushWidth;

        /// <summary>굴러온 수레에 깔린 자리에서 비켜설 자리들. 가까운 옆, 반대쪽 옆, 앞, 뒤 순서.</summary>
        public Vector3[] FindWaysOut(Vector3 from, float radius)
        {
            Vector3 side = Vector3.Cross(Vector3.up, heading), offset = from - transform.position;
            if (Vector3.Dot(offset, side) < 0f) side = -side;
            Vector3 sideways = side * Vector3.Dot(offset, side), along = heading * Vector3.Dot(offset, heading), height = transform.position + Vector3.up * offset.y;
            float reach = HalfSize + radius;
            return new[] { height + along + side * reach, height + along - side * reach, height + sideways + heading * reach, height + sideways - heading * reach };
        }

        /// <summary>거북이가 way 쪽으로 몸을 대고 있는 동안 프레임마다 부른다.</summary>
        public void Lean(Vector3 way)
        {
            leanTimer = Time.time - lastLean < LeanGap ? leanTimer + Time.deltaTime : 0f;
            lastLean = Time.time;
            if (isRolling) leanTimer = 0f;
            if (leanTimer < LeanTime) return;
            leanTimer = -RepeatPause;
            yard.Push(this, way);
        }

        public IEnumerator Ride(Vector3[] points, float length)
        {
            isRolling = true;
            // 뒤로 밀리면 차대를 돌리지 않고 바퀴만 거꾸로 굴린다
            float gear = Vector3.Dot(frame.forward, (points[0] - transform.position).normalized) < -0.5f ? -1f : 1f;
            Face(points[0] - transform.position, gear);
            foreach (Transform axle in axles)
                axle.DOLocalRotate(new Vector3(gear * length / WheelRadius * Mathf.Rad2Deg, 0f, 0f), length / Speed, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLink(gameObject);
            SoundPlayer.Follow(transform);
            Vector3 last = transform.position;
            yield return transform.DOPath(points, length / Speed, PathType.Linear).SetEase(Ease.Linear).SetLink(gameObject)
                .OnWaypointChange(index =>
                {
                    if (index < points.Length) Face(points[index] - last, gear);
                    if (index < points.Length) last = points[index];
                })
                .WaitForCompletion();
            isRolling = false;
        }

        /// <summary>선 자리에서 달리던 빠르기 그대로 조금 더 나아간다. 칸은 바뀌지 않는다.</summary>
        public Tween Nose(Vector3 offset) => transform.DOMove(offset, offset.magnitude / Speed).SetRelative().SetEase(Ease.Linear).SetLink(gameObject);

        /// <summary>앞에 닿은 것을 밀며 힘겹게 나아간다.</summary>
        public Tween Shove(Vector3 offset, float time) => transform.DOMove(offset, time).SetRelative().SetEase(Ease.OutCubic).SetLink(gameObject);

        private void Face(Vector3 way, float gear)
        {
            var flat = new Vector3(way.x, 0f, way.z);
            if (flat.sqrMagnitude < 0.01f) return;
            heading = flat.normalized;
            // 비탈진 레일에서는 차대와 함지가 함께 기운다
            if (Mathf.Abs(way.y) < 0.02f) way.y = 0f;
            frame.DORotateQuaternion(Quaternion.LookRotation(way * gear), TurnTime).SetLink(gameObject);
            tub.DORotateQuaternion(Quaternion.FromToRotation(flat, way) * transform.rotation, TurnTime).SetLink(gameObject);
        }

        /// <summary>벽이나 다른 수레에 부딪혀 덜컹한다.</summary>
        public void Bump(Vector3 way)
        {
            dust.Play();
            SoundPlayer.Play(Sound.CartBump, transform.position);
            tub.DOKill(true);
            tub.DOPunchRotation(Vector3.Cross(Vector3.up, way) * BumpAngle, BumpTime, 4, 0.5f).SetLink(gameObject);
        }

        /// <summary>함지를 기울여 실은 것을 쏟는다. 용암은 다 쏟기지 않고 남는다.</summary>
        public IEnumerator Tip(Vector3 way)
        {
            tub.DOKill(true);
            Quaternion level = tub.localRotation, tipped = Quaternion.AngleAxis(TipAngle, Vector3.Cross(Vector3.up, way));
            yield return tub.DORotateQuaternion(tipped, TipTime).SetEase(Ease.InOutSine).SetLink(gameObject).WaitForCompletion();
            if (Content != JarContent.Lava) Load(JarContent.Empty);
            yield return new WaitForSeconds(TipPause);
            tub.DOLocalRotateQuaternion(level, TipTime).SetEase(Ease.InOutSine).SetLink(gameObject);
        }

        /// <summary>레일이 끊긴 자리로 굴러 떨어진다.</summary>
        public IEnumerator Tumble(Vector3 end, Vector3 way)
        {
            isRolling = true;
            Vector3 tilt = Vector3.Cross(Vector3.up, way) * TumbleTilt;
            yield return DOTween.Sequence()
                .Append(transform.DOMoveX(end.x, TumbleTime * 0.6f).SetEase(Ease.Linear))
                .Join(transform.DOMoveZ(end.z, TumbleTime * 0.6f).SetEase(Ease.Linear))
                .Join(transform.DOMoveY(end.y, TumbleTime).SetEase(Ease.InQuad))
                .Join(transform.DORotate(tilt, TumbleTime, RotateMode.WorldAxisAdd).SetEase(Ease.InSine))
                .SetLink(gameObject)
                .WaitForCompletion();
            dust.Play();
        }

        /// <summary>움직이던 것을 모두 멈추고 곧바로 처음 자리에 선다. 레일이 통째로 사라졌을 때 쓴다.</summary>
        public void Snap(Vector3 place)
        {
            transform.DOKill();
            frame.DOKill();
            tub.DOKill();
            transform.SetPositionAndRotation(place, Quaternion.identity);
            transform.localScale = Vector3.one;
            tub.localRotation = Quaternion.identity;
            Cell = start;
            isRolling = false;
        }

        /// <summary>처음 자리로 되돌린다. 실은 것은 그대로 둔다.</summary>
        public IEnumerator Return(Vector3 place)
        {
            isRolling = true;
            yield return transform.DOScale(0f, ReturnTime).SetEase(Ease.InBack).SetLink(gameObject).WaitForCompletion();
            transform.SetPositionAndRotation(place, Quaternion.identity);
            Cell = start;
            dust.Play();
            SoundPlayer.Play(Sound.Nudge, transform.position);
            yield return transform.DOScale(1f, ReturnTime).SetEase(Ease.OutBack).SetLink(gameObject).WaitForCompletion();
            isRolling = false;
        }
    }
}
