using UnityEngine;

namespace PAP
{
    /// <summary>게임의 시간이 흐르는 빠르기. 설정창은 시간을 멈추고, 섬이 바뀌는 연출은 고른 배속만큼 빨리 감는다.</summary>
    public static class Pace
    {
        private static float quick = 1f;
        private static bool isHurried, isStopped;

        /// <summary>연출의 배속. 설정에서 고른다</summary>
        public static float Quick
        {
            set
            {
                quick = value;
                Apply();
            }
        }

        /// <summary>빨리 감아도 되는 연출이 나오는 중인지</summary>
        public static bool IsHurried
        {
            set
            {
                isHurried = value;
                Apply();
            }
        }

        public static void Stop()
        {
            isStopped = true;
            Apply();
        }

        public static void Go()
        {
            isStopped = false;
            Apply();
        }

        /// <summary>연출이나 설정창이 끝나기 전에 씬이 닫혀도 다음 씬은 제 빠르기로 시작한다.</summary>
        public static void Reset()
        {
            isHurried = isStopped = false;
            Apply();
        }

        private static void Apply() => Time.timeScale = isStopped ? 0f : isHurried ? quick : 1f;
    }
}
