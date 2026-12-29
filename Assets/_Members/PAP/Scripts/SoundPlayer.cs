using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PAP
{
    /// <summary>
    /// 효과음을 낸다. 같은 소리라도 음원과 높이를 조금씩 바꿔 되풀이되는 느낌을 없애고,
    /// 화면에서 일이 일어난 쪽으로 소리를 기울인다. 씬에 없으면 아무 소리도 나지 않을 뿐 게임은 그대로 돈다.
    /// </summary>
    public class SoundPlayer : MonoBehaviour
    {
        // 한꺼번에 일어난 같은 소리는 이 간격으로 하나만 낸다
        private const float RepeatGap = 0.07f;
        private const float PitchSpread = 0.06f, LeastVolume = 0.86f;
        private const float PanReach = 0.55f;
        // 수레가 이만큼 빠르면 구르는 소리가 가장 크다
        private const float RollSpeed = 6f, RollFade = 9f, RollVolume = 0.8f;

        private static SoundPlayer current;

        /// <summary>섬에서 나는 소리를 잠시 내지 않는다. 저장해 둔 섬을 메인화면 뒤에서 되돌리는 동안에 쓴다.</summary>
        public static bool IsHushed { get; set; }

        [SerializeField] private SoundBank bank;
        [SerializeField] private Camera view;
        [Tooltip("효과음을 돌아가며 내는 스피커들")]
        [SerializeField] private AudioSource[] sources;
        [Tooltip("수레가 구르는 동안 이어지는 소리")]
        [SerializeField] private AudioSource roll;

        private float[] lastTimes;
        private int[] lastClips;
        private int next;
        private Transform roller;
        private Vector3 rollerPlace;

        private void Awake()
        {
            int count = Enum.GetValues(typeof(Sound)).Length;
            lastTimes = new float[count];
            lastClips = new int[count];
            Array.Fill(lastTimes, float.MinValue);
            roll.volume = 0f;
        }

        private void OnEnable() => current = this;

        private void OnDisable()
        {
            if (current != this) return;
            current = null;
            IsHushed = false;
        }

        /// <summary>at에서 난 소리. 화면의 그쪽에서 들린다.</summary>
        public static void Play(Sound sound, Vector3 at, float volume = 1f, float delay = 0f)
        {
            if (current == null || IsHushed) return;
            float side = current.view.WorldToViewportPoint(at).x * 2f - 1f;
            current.Emit(sound, Mathf.Clamp(side, -1f, 1f) * PanReach, volume, delay);
        }

        /// <summary>화면 단추처럼 자리가 없는 소리나, pan 쪽 멀리서 들리는 소리.</summary>
        public static void Play(Sound sound, float pan = 0f, float volume = 1f)
        {
            if (current != null) current.Emit(sound, pan, volume, 0f);
        }

        /// <summary>이제부터 이 수레가 움직이는 빠르기만큼 구르는 소리를 낸다. 멈추면 저절로 잦아든다.</summary>
        public static void Follow(Transform cart)
        {
            if (current == null) return;
            current.roller = cart;
            current.rollerPlace = cart.position;
        }

        private void Emit(Sound sound, float pan, float volume, float delay)
        {
            int index = (int)sound;
            float time = Time.unscaledTime + delay;
            if (Mathf.Abs(time - lastTimes[index]) < RepeatGap) return;
            SoundBank.Entry entry = bank.Of(sound);
            if (entry.clips.Length == 0) return;
            lastTimes[index] = time;

            int clip = Random.Range(0, entry.clips.Length);
            if (clip == lastClips[index]) clip = (clip + 1) % entry.clips.Length;
            lastClips[index] = clip;

            AudioSource source = FindFree();
            source.outputAudioMixerGroup = entry.group;
            source.clip = entry.clips[clip];
            source.volume = volume * Random.Range(LeastVolume, 1f);
            source.pitch = 1f + Random.Range(-PitchSpread, PitchSpread);
            source.panStereo = pan;
            source.PlayDelayed(delay);
        }

        // 다 쓰고 있으면 가장 먼저 시작한 것을 끊는다
        private AudioSource FindFree()
        {
            for (int i = 0; i < sources.Length; i++)
            {
                AudioSource source = sources[(next + i) % sources.Length];
                if (source.isPlaying) continue;
                next = (next + i + 1) % sources.Length;
                return source;
            }

            AudioSource oldest = sources[next];
            next = (next + 1) % sources.Length;
            return oldest;
        }

        private void Update()
        {
            float speed = 0f;
            if (roller != null && Time.deltaTime > 0f)
            {
                speed = Vector3.Distance(roller.position, rollerPlace) / Time.deltaTime;
                rollerPlace = roller.position;
                roll.panStereo = Mathf.Clamp(view.WorldToViewportPoint(rollerPlace).x * 2f - 1f, -1f, 1f) * PanReach;
            }

            float power = Mathf.Clamp01(speed / RollSpeed);
            roll.volume = Mathf.Lerp(roll.volume, power * RollVolume, 1f - Mathf.Exp(-RollFade * Time.unscaledDeltaTime));
            roll.pitch = Mathf.Lerp(0.8f, 1f, power);
            if (roll.volume < 0.01f)
            {
                if (roll.isPlaying) roll.Stop();
            }
            else if (!roll.isPlaying) roll.Play();
        }
    }
}
