using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering.Universal;

namespace PAP
{
    public enum GameOption { Resume, ScreenSize, FullScreen, Sharpness, Shadows, VSync, Volume, Music, Nature, Effects, Restart, Quit, QuickShow, ShowSpeed, Rescue }

    /// <summary>설정창 위쪽의 갈래. Always는 어느 갈래를 펼쳐도 늘 보인다.</summary>
    public enum SettingsPage { Graphics, Sound, Play, Always }

    /// <summary>
    /// 설정창에서 고르는 값. 고르는 대로 게임에 옮기고, 다음에 켤 때도 남긴다.
    /// 화면 크기와 전체 화면은 유니티가 스스로 기억하므로 따로 저장하지 않는다.
    /// </summary>
    public class GameOptions
    {
        private const string SharpnessKey = "PAP.Sharpness", ShadowKey = "PAP.Shadows", VSyncKey = "PAP.VSync", QuickKey = "PAP.QuickShow", SpeedKey = "PAP.ShowSpeed";
        private const int SmallestHeight = 720, LowShadowMap = 1024;

        // 소리 크기는 0에서 10까지. 믹서에 드러내 둔 값의 이름은 GameOption.Volume부터의 차례와 같다
        private const int Loudest = 10, PlainVolume = 8;
        private const float Silence = -80f;

        private static readonly string[] VolumeNames = { "MasterVolume", "MusicVolume", "NatureVolume", "EffectVolume" };
        private static readonly float[] Scales = { 1f, 0.75f, 0.5f };
        private static readonly string[] ShadowNames = { "높음", "낮음", "끔" };
        // 섬이 바뀌는 연출의 배속
        private static readonly float[] Speeds = { 1.5f, 2f, 3f, 4f };
        private const int PlainSpeed = 1;

        private readonly Light sun;
        private readonly AudioMixer mixer;
        private readonly int[] volumes;
        private readonly UniversalRenderPipelineAsset pipeline;
        private readonly float originalScale;
        private readonly int originalShadowMap, originalVSync;
        private readonly List<Vector2Int> sizes;

        private int size, sharpness, shadow, speed;
        private bool isFull, isSynced, isQuick;

        public GameOptions(Light sun, AudioMixer mixer)
        {
            this.sun = sun;
            this.mixer = mixer;
            volumes = VolumeNames.Select(name => Mathf.Clamp(PlayerPrefs.GetInt(KeyOf(name), PlainVolume), 0, Loudest)).ToArray();
            pipeline = UniversalRenderPipeline.asset;
            originalScale = pipeline.renderScale;
            originalShadowMap = pipeline.mainLightShadowmapResolution;
            originalVSync = QualitySettings.vSyncCount;

            sharpness = Mathf.Clamp(PlayerPrefs.GetInt(SharpnessKey, 0), 0, Scales.Length - 1);
            shadow = Mathf.Clamp(PlayerPrefs.GetInt(ShadowKey, 0), 0, ShadowNames.Length - 1);
            isSynced = PlayerPrefs.GetInt(VSyncKey, originalVSync) > 0;

            isQuick = PlayerPrefs.GetInt(QuickKey, 0) > 0;
            speed = Mathf.Clamp(PlayerPrefs.GetInt(SpeedKey, PlainSpeed), 0, Speeds.Length - 1);

            isFull = Screen.fullScreen;
            var now = new Vector2Int(Screen.width, Screen.height);
            sizes = Screen.resolutions.Select(screen => new Vector2Int(screen.width, screen.height)).Where(screen => screen.y >= SmallestHeight)
                .Append(now).Distinct().OrderBy(screen => screen.x).ThenBy(screen => screen.y).ToList();
            size = sizes.IndexOf(now);
            Apply();
        }

        public static SettingsPage PageOf(GameOption option) => option switch
        {
            GameOption.ScreenSize or GameOption.FullScreen or GameOption.Sharpness or GameOption.Shadows or GameOption.VSync => SettingsPage.Graphics,
            GameOption.Volume or GameOption.Music or GameOption.Nature or GameOption.Effects => SettingsPage.Sound,
            GameOption.QuickShow or GameOption.ShowSpeed => SettingsPage.Play,
            _ => SettingsPage.Always
        };

        /// <summary>편집기의 게임 화면은 크기를 바꿀 수 없다.</summary>
        public static bool CanChange(GameOption option) => !Application.isEditor || option is not (GameOption.ScreenSize or GameOption.FullScreen);

        public string ValueOf(GameOption option) => option switch
        {
            GameOption.ScreenSize => $"{sizes[size].x} × {sizes[size].y}",
            GameOption.FullScreen => OnOff(isFull),
            GameOption.Sharpness => $"{Scales[sharpness] * 100f:0}%",
            GameOption.Shadows => ShadowNames[shadow],
            GameOption.VSync => OnOff(isSynced),
            GameOption.QuickShow => OnOff(isQuick),
            GameOption.ShowSpeed => $"{Speeds[speed]:0.#}배",
            GameOption.Volume or GameOption.Music or GameOption.Nature or GameOption.Effects => volumes[IndexOf(option)] == 0 ? "끔" : $"{volumes[IndexOf(option)] * 100 / Loudest}%",
            _ => ""
        };

        /// <summary>옆 값으로 넘긴다. 화면 크기와 전체 화면은 ApplyScreen을 불러야 바뀐다.</summary>
        public void Step(GameOption option, int way)
        {
            switch (option)
            {
                case GameOption.ScreenSize:
                    size = Next(size, sizes.Count);
                    break;
                case GameOption.FullScreen:
                    isFull = !isFull;
                    break;
                case GameOption.Sharpness:
                    sharpness = Next(sharpness, Scales.Length);
                    break;
                case GameOption.Shadows:
                    shadow = Next(shadow, ShadowNames.Length);
                    break;
                case GameOption.VSync:
                    isSynced = !isSynced;
                    break;
                case GameOption.QuickShow:
                    isQuick = !isQuick;
                    break;
                case GameOption.ShowSpeed:
                    speed = Next(speed, Speeds.Length);
                    break;
                case GameOption.Volume or GameOption.Music or GameOption.Nature or GameOption.Effects:
                    volumes[IndexOf(option)] = Next(volumes[IndexOf(option)], Loudest + 1);
                    ApplySound();
                    break;
            }

            Apply();

            int Next(int index, int count) => (index + way + count) % count;
        }

        public void ApplySound()
        {
            for (int i = 0; i < volumes.Length; i++) mixer.SetFloat(VolumeNames[i], volumes[i] == 0 ? Silence : 20f * Mathf.Log10((float)volumes[i] / PlainVolume));
        }

        public void ApplyScreen() =>
            Screen.SetResolution(sizes[size].x, sizes[size].y, isFull ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);

        public void Save()
        {
            PlayerPrefs.SetInt(SharpnessKey, sharpness);
            PlayerPrefs.SetInt(ShadowKey, shadow);
            PlayerPrefs.SetInt(VSyncKey, isSynced ? 1 : 0);
            PlayerPrefs.SetInt(QuickKey, isQuick ? 1 : 0);
            PlayerPrefs.SetInt(SpeedKey, speed);
            for (int i = 0; i < volumes.Length; i++) PlayerPrefs.SetInt(KeyOf(VolumeNames[i]), volumes[i]);
            PlayerPrefs.Save();
        }

        /// <summary>팀 공용 렌더 설정을 빌려 쓰므로 끝나면 원래 값으로 돌려놓는다.</summary>
        public void Restore()
        {
            pipeline.renderScale = originalScale;
            pipeline.mainLightShadowmapResolution = originalShadowMap;
            QualitySettings.vSyncCount = originalVSync;
        }

        private void Apply()
        {
            pipeline.renderScale = originalScale * Scales[sharpness];
            pipeline.mainLightShadowmapResolution = shadow == 0 ? originalShadowMap : LowShadowMap;
            sun.shadows = shadow == 2 ? LightShadows.None : LightShadows.Soft;
            QualitySettings.vSyncCount = isSynced ? 1 : 0;
            Pace.Quick = isQuick ? Speeds[speed] : 1f;
        }

        private static int IndexOf(GameOption option) => option - GameOption.Volume;
        private static string KeyOf(string name) => "PAP." + name;
        private static string OnOff(bool isOn) => isOn ? "켬" : "끔";
    }
}
