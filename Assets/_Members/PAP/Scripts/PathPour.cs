using UnityEngine;

namespace PAP
{
    /// <summary>맞는 것을 부으면 길이 생기는 곳. 얼음 틈에는 물, 용암 호수에는 얼음을 붓는다.</summary>
    public class PathPour : MonoBehaviour, IPourTarget
    {
        [SerializeField] private JarContent needed;
        [SerializeField] private RisingPath path;
        [SerializeField] private Cutscene cutscene;

        private bool isDone;

        public bool Accepts(JarContent content) => !isDone && content == needed;

        public void Pour(JarContent content)
        {
            isDone = true;
            StartCoroutine(cutscene.Play(path.Rise()));
        }
    }
}
