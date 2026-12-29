using UnityEngine;
using UnityEngine.UI;

namespace PAP
{
    /// <summary>설정창의 글자 한 줄. 왼쪽에 이름, 오른쪽 끝에 값이 온다.</summary>
    public class SettingsRow : MonoBehaviour
    {
        private const float PlainAlpha = 0.72f, ChosenAlpha = 1f, LockedAlpha = 0.28f;

        [SerializeField] private GameOption option;
        [SerializeField] private Text label;
        [SerializeField] private Text value;

        public GameOption Option => option;
        public RectTransform Area => (RectTransform)transform;

        public void Show(string text, bool isChosen, bool isLocked)
        {
            value.text = text;
            label.color = value.color = new Color(1f, 1f, 1f, isLocked ? LockedAlpha : isChosen ? ChosenAlpha : PlainAlpha);
        }
    }
}
