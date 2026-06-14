using UnityEngine;

namespace Maruvan.Core
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Maruvan/Game Config")]
    public sealed class GameConfigSO : ScriptableObject
    {
        [Header("Game Settings")]
        public string GameVersion = "1.0.0";
        public int MaxPlayerLevel = 50;
        public bool IsDebugBuild;

        [Header("World Settings")]
        public float DayNightCycleDuration = 1200f;
        public float[] RegionLoadDistances = { 200f, 400f, 800f };

        [Header("Economy")]
        public int StartingCurrency = 100;
        public float XPMultiplierDefault = 1f;
        public float XPMultiplierEvent = 2f;

        [Header("Performance")]
        public int TargetFrameRate = 60;
        public bool DynamicResolutionEnabled = true;
        public float DynamicResolutionMinScale = 0.55f;

        [Header("Backend")]
        public string ApiBaseUrl = "https://api.maruvan.game";
        public float RequestTimeoutSeconds = 15f;
        public bool OfflineModeEnabled = true;

        [Header("Audio")]
        public float DefaultMasterVolume = 1f;
        public float DefaultMusicVolume = 0.8f;
        public float DefaultSfxVolume = 1f;

        [Header("Stealth")]
        public float GlobalDetectionModifier = 1f;
        public bool ForceStealthTutorial = true;

        [Header("Analytics")]
        public bool AnalyticsEnabled = true;
        public float AnalyticsFlushInterval = 60f;
    }
}
