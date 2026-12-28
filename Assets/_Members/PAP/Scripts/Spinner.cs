using UnityEngine;

namespace PAP
{
    /// <summary>물레방아처럼 쉬지 않고 도는 것.</summary>
    public class Spinner : MonoBehaviour
    {
        private const float DegreesPerSecond = 24f;

        private void Update() => transform.Rotate(0f, 0f, DegreesPerSecond * Time.deltaTime, Space.Self);
    }
}
