using System.Collections;
using UnityEngine;

namespace PAP.Orbs
{
    /// <summary>굴 양쪽 입구의 창살이 한꺼번에 걷힌다. 화면은 받침 곁의 입구를 비춘다.</summary>
    public class BurrowResult : YardResult
    {
        [SerializeField] private OrbGate near;
        [SerializeField] private OrbGate far;

        protected override bool HasWork => !near.IsOpen;

        public override void Restore()
        {
            near.OpenNow();
            far.OpenNow();
        }

        protected override IEnumerator Run()
        {
            far.StartCoroutine(far.Open());
            yield return near.Open();
        }
    }
}
