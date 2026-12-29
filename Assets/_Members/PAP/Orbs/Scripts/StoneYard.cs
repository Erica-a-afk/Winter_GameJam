using System.Collections;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>판석이 깔린 선돌 터. 선돌은 판석 위로만 밀리고, 모든 받침에 돌이 앉으면 섬의 문이 열린다.</summary>
    public class StoneYard : MonoBehaviour
    {
        private const float PressDepth = 0.11f;
        private const float PressTime = 0.18f;

        [SerializeField] private float cellSize;
        [Tooltip("판석이 깔린 칸. 돌은 이 칸으로만 밀린다")]
        [SerializeField, HideInInspector] private Vector2Int[] floor;
        [SerializeField, HideInInspector] private Vector2Int[] goals;
        [SerializeField] private PushStone[] stones;
        [Tooltip("밟으면 돌이 모두 처음 자리로 돌아가는 발판")]
        [SerializeField] private BoxCollider resetSensor;
        [SerializeField] private Transform resetPlate;
        [SerializeField] private OrbGate gate;
        [SerializeField] private Cutscene scene;

        private bool isMoving;
        private bool isResetPressed;
        private bool isSolved;

        public Vector3 PlaceOf(Vector2Int cell) => transform.TransformPoint(new Vector3(cell.x * cellSize, 0f, cell.y * cellSize));

        // 다 풀기 전에 구슬을 빼면 처음부터 다시 한다
        private void OnDisable()
        {
            isMoving = false;
            if (isSolved) return;
            foreach (PushStone stone in stones)
                if (stone != null) stone.Snap();
        }

        private void FixedUpdate()
        {
            bool pressed = PressurePlate.HasTurtle(resetSensor);
            if (pressed == isResetPressed) return;
            isResetPressed = pressed;
            resetPlate.DOKill();
            resetPlate.DOLocalMoveY(pressed ? -PressDepth : 0f, PressTime).SetLink(gameObject);
            if (pressed && !isMoving && !isSolved) StartCoroutine(ResetStones());
        }

        public void Push(PushStone stone, Vector3 way)
        {
            if (isMoving || isSolved) return;
            Vector3 local = transform.InverseTransformDirection(way);
            Vector2Int step = Mathf.Abs(local.x) > Mathf.Abs(local.z) ? new Vector2Int((int)Mathf.Sign(local.x), 0) : new Vector2Int(0, (int)Mathf.Sign(local.z));
            Vector2Int next = stone.Cell + step;
            if (floor.Contains(next) && stones.All(other => other.Cell != next)) StartCoroutine(Slide(stone, next));
            else stone.Nudge(way);
        }

        private IEnumerator Slide(PushStone stone, Vector2Int next)
        {
            isMoving = true;
            yield return stone.SlideTo(next).WaitForCompletion();
            if (goals.Contains(next)) yield return stone.Settle().WaitForCompletion();
            isMoving = false;
            if (stones.Any(other => !other.IsSettled)) yield break;
            isSolved = true;
            yield return scene.Play(gate.Open());
        }

        private IEnumerator ResetStones()
        {
            isMoving = true;
            foreach (PushStone stone in stones) stone.Return();
            yield return new WaitForSeconds(0.7f);
            isMoving = false;
        }
    }
}
