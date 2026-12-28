using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

namespace PAP
{
    /// <summary>장치가 움직이는 장면을 고정 카메라로 비추고, 그동안 거북이를 멈춘다.</summary>
    public class Cutscene : MonoBehaviour
    {
        private const int ActivePriority = 40;
        private const int IdlePriority = -1;
        private const float LookPause = 1.3f;
        private const float EndPause = 0.8f;
        private const float ReturnPause = 1.1f;

        /// <summary>장면이 시작되면 true, 끝나면 false.</summary>
        public static event Action<bool> Changed;

        [SerializeField] private CinemachineCamera shot;

        /// <summary>끝나도 돌아오지 않고 그 화면에 머문다. 마지막 장면에 쓴다.</summary>
        public IEnumerator Hold(IEnumerator action)
        {
            Changed?.Invoke(true);
            shot.Priority = ActivePriority;
            yield return action;
        }

        public IEnumerator Play(IEnumerator action)
        {
            Changed?.Invoke(true);
            shot.Priority = ActivePriority;
            yield return new WaitForSeconds(LookPause);
            yield return action;
            yield return new WaitForSeconds(EndPause);
            shot.Priority = IdlePriority;
            yield return new WaitForSeconds(ReturnPause);
            Changed?.Invoke(false);
        }
    }
}
