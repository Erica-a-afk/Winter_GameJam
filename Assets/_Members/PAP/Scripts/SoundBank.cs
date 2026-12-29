using System;
using UnityEngine;
using UnityEngine.Audio;

namespace PAP
{
    /// <summary>소리마다 번갈아 낼 음원과 내보낼 그룹, 그리고 배경음악 자리를 모아 둔 에셋.</summary>
    public class SoundBank : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            [HideInInspector] public string name;
            public AudioMixerGroup group;
            public AudioClip[] clips;
        }

        [Header("배경음악 (비워 두면 자연 소리만 난다)")]
        [SerializeField] private AudioClip seaMusic;
        [Tooltip("평원, 사막, 강, 얼음, 화산 차례")]
        [SerializeField] private AudioClip[] isleMusic = new AudioClip[5];
        [SerializeField] private AudioClip endingMusic;

        [Header("효과음 (Sound의 차례와 같다. 씬을 다시 지으면 Audio 폴더에서 새로 채운다)")]
        [SerializeField] private Entry[] entries;

        public AudioClip SeaMusic => seaMusic;
        public AudioClip EndingMusic => endingMusic;
        public AudioClip IsleMusic(int isle) => isleMusic[isle];
        public Entry Of(Sound sound) => entries[(int)sound];
    }
}
