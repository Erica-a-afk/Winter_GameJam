using UnityEngine;
using UnityEngine.UI;

namespace PAP
{
    /// <summary>설정창 맨 위에 나란히 놓인 갈래 이름들. 펼친 갈래에는 밑줄이 그어진다.</summary>
    public class SettingsTabs : MonoBehaviour
    {
        private const float OpenAlpha = 1f, ClosedAlpha = 0.5f;

        [Tooltip("SettingsPage의 차례와 같다")]
        [SerializeField] private Text[] names;
        [SerializeField] private Image[] lines;

        public int Count => names.Length;
        public RectTransform Area => (RectTransform)transform;

        public void Show(int open)
        {
            for (int i = 0; i < names.Length; i++)
            {
                names[i].color = new Color(1f, 1f, 1f, i == open ? OpenAlpha : ClosedAlpha);
                lines[i].enabled = i == open;
            }
        }

        /// <summary>화면의 그 자리에 있는 갈래. 없으면 -1</summary>
        public int FindAt(Vector2 point) => System.Array.FindIndex(names, name => RectTransformUtility.RectangleContainsScreenPoint((RectTransform)name.transform.parent, point));
    }
}
