using System.Collections;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>구슬 퍼즐을 풀었을 때 섬에서 일어나는 일. 구슬을 빼도 남는다.</summary>
    public abstract class YardResult : MonoBehaviour
    {
        [Tooltip("그 일을 비추는 화면. 바로 눈앞이면 비워 둔다")]
        [SerializeField] private Cutscene scene;

        /// <summary>화면을 비추며 실행한다. 구슬 세계가 꺼져도 끝까지 돌도록 섬 쪽에서 돌린다.</summary>
        public Coroutine Play() => StartCoroutine(scene != null ? scene.Play(Run()) : Run());

        /// <summary>여러 일을 하나씩 차례로 일으킨다.</summary>
        public static IEnumerator PlayAll(YardResult[] results)
        {
            foreach (YardResult result in results) yield return result.Play();
        }

        protected abstract IEnumerator Run();
    }
}
