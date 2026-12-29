using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PAP.Orbs
{
    /// <summary>
    /// 늘 깔려 있는 바다와 섬의 자연 소리, 가끔 들리는 돌풍이나 얼음 갈라지는 소리, 배경음악.
    /// 구슬을 꽂으면 그 구슬의 세계 소리가 섬의 소리를 덮는다.
    /// </summary>
    public class Soundscape : MonoBehaviour
    {
        private const float FadeTime = 2.6f, MusicFade = 3f;
        private const float ShoreSea = 0.32f, OwnUnderOrb = 0.3f;
        // 가끔 들리는 소리의 사이
        private const float LeastPause = 5f, MostPause = 15f;
        private const float CallPan = 0.7f, LeastCall = 0.45f;

        private static readonly Sound[] SeaCalls = { Sound.Gull, Sound.Wave, Sound.Wave };
        // 차례는 OrbTheme과 같다
        private static readonly Sound[][] IsleCalls =
        {
            new[] { Sound.Gust, Sound.Gust, Sound.Bird, Sound.Creak }, new[] { Sound.SandGust, Sound.SandGust, Sound.Insect }, new[] { Sound.FishJump, Sound.FishJump, Sound.Bird },
            new[] { Sound.Frost, Sound.Frost, Sound.IceCreak }, new[] { Sound.LavaPop, Sound.LavaPop, Sound.Rumble }
        };

        [SerializeField] private SoundBank bank;
        [Tooltip("소리를 듣는 귀. 거북이 자리에서 화면이 보는 쪽을 향한다")]
        [SerializeField] private Transform ears;
        [SerializeField] private Transform turtle;
        [SerializeField] private Camera view;
        [SerializeField] private AudioSource sea;
        [Tooltip("구슬 차례대로, 그 세계에 깔리는 소리")]
        [SerializeField] private AudioSource[] beds;
        [Tooltip("번갈아 쓰며 겹쳐 넘기는 배경음악")]
        [SerializeField] private AudioSource[] music;
        [Tooltip("섬 차례대로. 차례는 구슬과 같다")]
        [SerializeField] private Island[] isles;
        [SerializeField] private MergeSite[] sites;

        private bool isEnding;
        private int playing;
        private float nextCall;

        private void Awake()
        {
            sea.volume = 1f;
            foreach (AudioSource bed in beds) bed.volume = 0f;
            foreach (AudioSource track in music) track.volume = 0f;
            nextCall = LeastPause;
        }

        private void Start() => UseMusic(bank.SeaMusic);

        /// <summary>섬에 들어선다. null이면 바다로 나온다.</summary>
        public void Enter(Island island)
        {
            Isle = Array.IndexOf(isles, island);
            UseMusic(Isle < 0 ? bank.SeaMusic : bank.IsleMusic(Isle));
        }

        /// <summary>마지막 장면. 바다가 멀어지고 풀밭의 소리만 남는다.</summary>
        public void EnterEnding()
        {
            isEnding = true;
            UseMusic(bank.EndingMusic);
        }

        /// <summary>크레딧에서 비추는 섬. 음악은 그대로 이어지고 자연 소리와 공기만 따라간다. null이면 바다.</summary>
        public void Show(Island island)
        {
            isEnding = false;
            Isle = Array.IndexOf(isles, island);
        }

        public void EndMusic() => UseMusic(null);

        /// <summary>지금 있는 섬. 바다면 -1.</summary>
        public int Isle { get; private set; } = -1;

        // 지금 들려야 하는 세계. 꽂힌 구슬이 있으면 그 세계, 없으면 섬 자신
        public int World => isEnding ? (int)OrbTheme.Plain : Isle < 0 ? -1 : (int)(sites[Isle].Current ?? (OrbTheme)Isle);

        private void Update()
        {
            float step = Time.unscaledDeltaTime / FadeTime;
            int world = World;
            Fade(sea, isEnding ? 0f : Isle < 0 ? 1f : ShoreSea, step);
            for (int i = 0; i < beds.Length; i++) Fade(beds[i], i == world ? 1f : i == Isle && !isEnding ? OwnUnderOrb : 0f, step);
            for (int i = 0; i < music.Length; i++) Fade(music[i], i == playing && music[i].clip != null ? 1f : 0f, Time.unscaledDeltaTime / MusicFade);

            if (Time.time < nextCall) return;
            nextCall = Time.time + Random.Range(LeastPause, MostPause);
            Sound[] calls = world < 0 ? SeaCalls : IsleCalls[world];
            SoundPlayer.Play(calls[Random.Range(0, calls.Length)], Random.Range(-CallPan, CallPan), Random.Range(LeastCall, 1f));
        }

        private void LateUpdate() => ears.SetPositionAndRotation(turtle.position, view.transform.rotation);

        private void UseMusic(AudioClip clip)
        {
            if (music[playing].clip == clip) return;
            playing = 1 - playing;
            music[playing].clip = clip;
        }

        // 들리지 않는 동안에는 멈춰 둔다
        private static void Fade(AudioSource source, float volume, float step)
        {
            source.volume = Mathf.MoveTowards(source.volume, volume, step);
            if (source.volume > 0f && !source.isPlaying && source.clip != null) source.Play();
            else if (source.volume <= 0f && source.isPlaying) source.Stop();
        }
    }
}
