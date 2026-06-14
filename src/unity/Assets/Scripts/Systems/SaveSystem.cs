using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using Maruvan.Shapeshifting;

namespace Maruvan.Systems
{
    [Serializable]
    public sealed class GameSaveData
    {
        public string SaveId { get; set; } = Guid.NewGuid().ToString();
        public string PlayerId { get; set; }
        public DateTime SavedAt { get; set; }
        public string Version { get; set; } = Application.version;

        // Player
        public int PlayerLevel { get; set; }
        public float PlayerXP { get; set; }
        public float CurrentHealth { get; set; }
        public int AvailableSkillPoints { get; set; }
        public Vector3 PlayerPosition { get; set; }
        public string LastRegion { get; set; }

        // Shapeshifting
        public List<AnimalForm> UnlockedForms { get; set; } = new();
        public Dictionary<AnimalForm, int> FormMasteryLevels { get; set; } = new();

        // Story
        public int CurrentChapter { get; set; }
        public List<string> CompletedQuests { get; set; } = new();
        public List<string> ActiveQuests { get; set; } = new();
        public Dictionary<string, string> QuestStates { get; set; } = new();
        public Dictionary<string, bool> StoryFlags { get; set; } = new();
        public int DharmaPoints { get; set; }
        public List<string> ChoiceHistory { get; set; } = new();

        // World
        public List<string> DiscoveredLocations { get; set; } = new();
        public List<string> UnlockedFastTravel { get; set; } = new();
        public List<string> CollectedArtifacts { get; set; } = new();
        public List<string> CollectedLore { get; set; } = new();

        // Skills
        public List<string> UnlockedSkills { get; set; } = new();
        public Dictionary<string, float> SkillUpgrades { get; set; } = new();

        // Inventory
        public Dictionary<string, int> Inventory { get; set; } = new();
        public int Currency { get; set; }

        // Settings (saved per-profile)
        public float MasterVolume { get; set; } = 1f;
        public float MusicVolume { get; set; } = 0.8f;
        public float SfxVolume { get; set; } = 1f;
        public int GraphicsQuality { get; set; } = 2;
        public bool ColorBlindMode { get; set; }
        public float UIScale { get; set; } = 1f;
    }

    public sealed class SaveSystem : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private int maxSaveSlots = 3;
        [SerializeField] private float autoSaveInterval = 300f;

        private const string SaveFilePrefix = "maruvan_save_";
        private const string AutoSaveKey = "autosave";
        private string _savePath;
        private GameSaveData _currentSave;
        private float _autoSaveTimer;
        private bool _initialized;

        public GameSaveData CurrentSave => _currentSave;
        public event Action<GameSaveData> OnSaveCompleted;
        public event Action<GameSaveData> OnLoadCompleted;

        public void Initialize()
        {
            _savePath = Path.Combine(Application.persistentDataPath, "saves");
            Directory.CreateDirectory(_savePath);
            _initialized = true;
        }

        private void Update()
        {
            if (!_initialized) return;
            _autoSaveTimer += Time.deltaTime;
            if (_autoSaveTimer >= autoSaveInterval)
            {
                _autoSaveTimer = 0;
                AutoSave();
            }
        }

        public bool SaveGame(int slot = 0)
        {
            if (!_initialized) return false;

            try
            {
                CollectCurrentGameState();
                _currentSave.SavedAt = DateTime.UtcNow;

                string filePath = GetSavePath(slot);
                string json = JsonConvert.SerializeObject(_currentSave, Formatting.Indented);

                // Write to temp file first, then rename (atomic write)
                string tempPath = filePath + ".tmp";
                File.WriteAllText(tempPath, json);
                File.Move(tempPath, filePath, overwrite: true);

                OnSaveCompleted?.Invoke(_currentSave);
                Debug.Log($"[SaveSystem] Game saved to slot {slot}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Save failed: {e.Message}");
                return false;
            }
        }

        public void AutoSave()
        {
            SaveGame(-1); // -1 = autosave slot
        }

        public bool LoadGame(int slot = 0)
        {
            if (!_initialized) return false;

            try
            {
                string filePath = GetSavePath(slot);
                if (!File.Exists(filePath))
                {
                    Debug.LogWarning($"[SaveSystem] No save found in slot {slot}");
                    return false;
                }

                string json = File.ReadAllText(filePath);
                _currentSave = JsonConvert.DeserializeObject<GameSaveData>(json);

                if (_currentSave == null)
                {
                    Debug.LogError("[SaveSystem] Save file corrupted");
                    return false;
                }

                ApplySaveToGame();
                OnLoadCompleted?.Invoke(_currentSave);
                Debug.Log($"[SaveSystem] Game loaded from slot {slot}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Load failed: {e.Message}");
                return false;
            }
        }

        public bool HasSave(int slot = 0) => File.Exists(GetSavePath(slot));

        public DateTime? GetSaveTimestamp(int slot)
        {
            string filePath = GetSavePath(slot);
            if (!File.Exists(filePath)) return null;

            try
            {
                string json = File.ReadAllText(filePath);
                var data = JsonConvert.DeserializeObject<GameSaveData>(json);
                return data?.SavedAt;
            }
            catch { return null; }
        }

        public void DeleteSave(int slot)
        {
            string filePath = GetSavePath(slot);
            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        public void NewGame(string playerId)
        {
            _currentSave = new GameSaveData
            {
                PlayerId = playerId,
                PlayerLevel = 1,
                CurrentChapter = 1,
                UnlockedForms = new List<AnimalForm> { AnimalForm.Human }
            };
        }

        private void CollectCurrentGameState()
        {
            if (_currentSave == null) return;

            var player = FindObjectOfType<Player.PlayerController>();
            var stats = FindObjectOfType<Player.PlayerStats>();
            var shapeshifting = FindObjectOfType<ShapeshiftingSystem>();
            var questSystem = FindObjectOfType<QuestSystem>();

            if (stats != null)
            {
                _currentSave.PlayerLevel = stats.Level;
                _currentSave.CurrentHealth = stats.CurrentHealth;
                _currentSave.AvailableSkillPoints = stats.SkillPoints;
            }

            if (player != null)
                _currentSave.PlayerPosition = player.transform.position;

            if (questSystem != null)
            {
                _currentSave.CompletedQuests = questSystem.GetCompletedQuestIds();
                _currentSave.ActiveQuests = questSystem.GetActiveQuestIds();
                _currentSave.StoryFlags = questSystem.GetAllFlags();
                _currentSave.DharmaPoints = questSystem.DharmaPoints;
            }
        }

        private void ApplySaveToGame()
        {
            var stats = FindObjectOfType<Player.PlayerStats>();
            var shapeshifting = FindObjectOfType<ShapeshiftingSystem>();
            var questSystem = FindObjectOfType<QuestSystem>();

            if (stats != null)
                stats.Heal(_currentSave.CurrentHealth - stats.CurrentHealth);

            if (shapeshifting != null)
            {
                foreach (var form in _currentSave.UnlockedForms)
                    shapeshifting.UnlockForm(form);
            }

            if (questSystem != null)
                questSystem.LoadFromSave(_currentSave);
        }

        public void SetFlag(string key, bool value)
        {
            if (_currentSave == null) return;
            _currentSave.StoryFlags[key] = value;
        }

        public bool GetFlag(string key) => _currentSave?.StoryFlags.GetValueOrDefault(key, false) ?? false;

        private string GetSavePath(int slot)
        {
            string filename = slot == -1 ? $"{SaveFilePrefix}{AutoSaveKey}.json" : $"{SaveFilePrefix}slot{slot}.json";
            return Path.Combine(_savePath, filename);
        }
    }
}
