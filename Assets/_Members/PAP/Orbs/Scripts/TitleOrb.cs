using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace PAP.Orbs
{
    /// <summary>
    /// 메인화면 이름의 O 자리에 든 구슬. 오른쪽으로 천천히 돌다가, 가끔 휙 빨리 돌면서 다른 지역의 구슬로 바뀐다.
    /// 무엇으로 언제 바뀔지는 그때그때 다르다.
    /// </summary>
    public class TitleOrb : MonoBehaviour
    {
        /// <summary>그림판에 담긴, 한 바퀴를 나눈 장수. 가로 여덟, 세로 넷이다</summary>
        public const int Columns = 8, Rows = 4, Frames = Columns * Rows;

        private const float TurnTime = 11f;
        // 한 구슬이 머무는 시간
        private const float ShortStay = 2.4f, LongStay = 4.6f;
        // 바뀔 때 더 도는 바퀴와 걸리는 시간. 가장 빠른 한가운데에서 모습이 넘어간다
        private const float ExtraTurns = 1f, ChangeTime = 1.3f, MixTime = 0.4f;
        private const float PuffScale = 0.09f;

        private static readonly int NextId = Shader.PropertyToID("_NextTex"), TurnId = Shader.PropertyToID("_Turn"), MixId = Shader.PropertyToID("_Mix");

        [SerializeField] private RawImage picture;
        [Tooltip("구슬마다 한 바퀴를 나눠 찍은 그림판")]
        [SerializeField] private Texture2D[] sheets;

        private Material look;
        private int current;
        private float turn, extra, stay;
        private bool isChanging;

        private void Awake()
        {
            // 돌린 값이 에셋에 남지 않게 따로 떠서 쓴다
            look = new Material(picture.material);
            picture.material = look;
            current = Random.Range(0, sheets.Length);
            picture.texture = sheets[current];
            stay = Random.Range(ShortStay, LongStay);
        }

        private void OnDestroy() => Destroy(look);

        private void Update()
        {
            turn = (turn + Time.deltaTime * Frames / TurnTime) % Frames;
            look.SetFloat(TurnId, (turn + extra) % Frames);
            if (isChanging) return;
            stay -= Time.deltaTime;
            if (stay <= 0f) Change();
        }

        private void Change()
        {
            isChanging = true;
            // 지금 것을 뺀 나머지에서 고른다
            int next = (current + Random.Range(1, sheets.Length)) % sheets.Length;
            look.SetTexture(NextId, sheets[next]);
            DOTween.Sequence().SetLink(gameObject)
                .Append(DOTween.To(() => extra, value => extra = value, ExtraTurns * Frames, ChangeTime).SetEase(Ease.InOutCubic))
                .Insert((ChangeTime - MixTime) * 0.5f, DOVirtual.Float(0f, 1f, MixTime, mix => look.SetFloat(MixId, mix)).SetEase(Ease.InOutSine))
                .Insert(0f, picture.rectTransform.DOPunchScale(Vector3.one * PuffScale, ChangeTime, 1, 0f))
                .OnComplete(() =>
                {
                    current = next;
                    picture.texture = sheets[current];
                    look.SetFloat(MixId, 0f);
                    extra = 0f;
                    stay = Random.Range(ShortStay, LongStay);
                    isChanging = false;
                });
        }
    }
}
