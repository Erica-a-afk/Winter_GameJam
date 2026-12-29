using System.Collections;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>돌문의 쇠창살 문짝. 퍼즐을 풀면 덜컥 빠져 땅속으로 떨어지고, 바위 수레가 들이받으면 산산이 부서진다. 한 번 열리면 다시 닫히지 않는다.</summary>
    public class OrbGate : MonoBehaviour
    {
        // 걸려 있던 문짝이 덜컥 빠져 조금 내려앉고 흔들린다
        private const float SlipDepth = 0.12f, SlipTime = 0.09f;
        private const float RattleAngle = 1.4f, RattleTime = 0.36f;
        // 제 무게로 점점 빠르게 떨어진다. FallTime은 FallDepth만큼 내려가는 시간이고, 낮은 문짝은 그만큼 빨리 닿는다
        private const float FallDepth = 4.7f, FallTime = 1.7f, HideDepth = 0.06f;
        // 바닥에 닿으면 문틀까지 울린다
        private const float ThudDepth = 0.07f, ThudTime = 0.3f;
        private const int SlipDust = 26, ThudDust = 110;

        private const float BurstReach = 3.6f;
        private const float BurstHeight = 1.6f;
        private const float BurstTime = 0.75f;
        private const float LieTime = 0.8f;
        private const float FadeTime = 0.6f;

        [SerializeField] private Transform door;
        [SerializeField] private Transform[] planks;
        [SerializeField] private Collider blocker;
        [SerializeField] private ParticleSystem dust;

        private bool isOpen;

        /// <summary>열리기 시작했는지</summary>
        public bool IsOpen => isOpen;
        /// <summary>문짝이 다 치워져 지나갈 수 있는지</summary>
        public bool IsClear => !blocker.enabled;

        public IEnumerator Open()
        {
            if (isOpen) yield break;
            isOpen = true;
            float depth = FindDepth();
            Puff(transform.position, SlipDust);
            SoundPlayer.Play(Sound.GateSlip, transform.position);
            yield return DOTween.Sequence()
                .Append(door.DOLocalMoveY(-SlipDepth, SlipTime).SetEase(Ease.InQuad))
                .Append(door.DOPunchRotation(Vector3.forward * RattleAngle, RattleTime, 9, 0.6f))
                .AppendCallback(() => SoundPlayer.Play(Sound.GateFall, transform.position))
                .Append(door.DOLocalMoveY(-depth, FallTime * Mathf.Sqrt(depth / FallDepth)).SetEase(Ease.InQuad))
                .SetLink(gameObject).WaitForCompletion();
            blocker.enabled = false;
            Puff(transform.position, ThudDust);
            SoundPlayer.Play(Sound.GateThud, transform.position);
            yield return transform.DOPunchPosition(Vector3.down * ThudDepth, ThudTime, 9, 0.5f).SetLink(gameObject).WaitForCompletion();
        }

        /// <summary>저장해 둔 대로 이미 열려 있다.</summary>
        public void OpenNow()
        {
            if (isOpen) return;
            isOpen = true;
            blocker.enabled = false;
            door.localPosition = new Vector3(door.localPosition.x, -FindDepth(), door.localPosition.z);
        }

        // 문마다 높이가 달라, 꼭대기가 막 땅에 묻히는 만큼만 내려간다. 더 내려가면 다 사라진 뒤에 늦게 울린다
        private float FindDepth() => planks.Max(plank => plank.GetComponent<Renderer>().bounds.max.y) - door.position.y + HideDepth;

        /// <summary>빗장이 빠져 창살이 한 번 덜컹거린다.</summary>
        public void Rattle()
        {
            SoundPlayer.Play(Sound.BoltRattle, transform.position);
            door.DOPunchRotation(Vector3.forward * RattleAngle, RattleTime, 9, 0.6f).SetLink(gameObject);
        }

        /// <summary>at의 땅에서 먼지가 인다.</summary>
        public void Puff(Vector3 at, int count)
        {
            dust.transform.position = at + Vector3.up * 0.1f;
            dust.Emit(count);
        }

        /// <summary>way 쪽으로 널빤지가 튀어 나간다.</summary>
        public IEnumerator Burst(Vector3 way)
        {
            if (isOpen) yield break;
            isOpen = true;
            blocker.enabled = false;
            dust.Play();
            SoundPlayer.Play(Sound.GateBurst, transform.position);
            Vector3 side = Vector3.Cross(Vector3.up, way);
            for (int i = 0; i < planks.Length; i++)
            {
                Transform plank = planks[i];
                float spread = (i * 7 % planks.Length + 0.5f) / planks.Length;
                Vector3 end = plank.position + way * (BurstReach * (0.5f + spread)) + side * ((spread - 0.5f) * 4f);
                end.y = transform.position.y + 0.1f;
                DOTween.Sequence()
                    .Append(plank.DOJump(end, BurstHeight * (0.6f + spread), 1, BurstTime).SetEase(Ease.Linear))
                    .Join(plank.DORotate(new Vector3(90f, spread * 300f, 40f), BurstTime, RotateMode.FastBeyond360))
                    .AppendInterval(LieTime + spread * 0.4f)
                    .Append(plank.DOScale(0f, FadeTime).SetEase(Ease.InBack))
                    .SetLink(gameObject);
            }

            yield return new WaitForSeconds(BurstTime + LieTime * 0.5f);
        }
    }
}
