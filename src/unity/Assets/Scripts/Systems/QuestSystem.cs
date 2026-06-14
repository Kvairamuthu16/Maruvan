using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Maruvan.Systems
{
    public enum QuestState { Locked, Available, Active, Completed, Failed }
    public enum QuestType { Main, Side, Chain, Discovery, Live }

    [Serializable]
    public sealed class QuestObjective
    {
        public string ObjectiveId;
        public string Description;
        public string TamilDescription;
        public bool IsCompleted;
        public bool IsOptional;
        public int RequiredCount;
        public int CurrentCount;

        public bool IsSatisfied => IsCompleted || (RequiredCount > 0 && CurrentCount >= RequiredCount);
    }

    [Serializable]
    public sealed class QuestReward
    {
        public int XP;
        public int Currency;
        public List<string> ItemIds;
        public List<string> UnlockIds;
        public int DharmaPoints;
        public string FormAbilityUnlock;
    }

    [CreateAssetMenu(fileName = "Quest", menuName = "Maruvan/Quest")]
    public class QuestSO : ScriptableObject
    {
        public string QuestId;
        public string QuestName;
        public string TamilName;
        [TextArea(2, 4)] public string Description;
        public QuestType Type;
        public int Chapter;
        public Sprite QuestIcon;

        public List<string> PrerequisiteQuestIds;
        public List<string> RequiredFlags;

        public List<QuestObjective> Objectives;
        public QuestReward Reward;

        public string NextQuestInChain;
        public bool IsTimeLimited;
        public int TimeLimitDays;
    }

    public sealed class QuestSystem : MonoBehaviour
    {
        [Header("Quest Library")]
        [SerializeField] private List<QuestSO> allQuests;

        private readonly Dictionary<string, QuestState> _questStates = new();
        private readonly Dictionary<string, QuestSO> _questLookup = new();
        private readonly Dictionary<string, QuestObjective[]> _activeObjectives = new();
        private readonly Dictionary<string, bool> _storyFlags = new();

        private int _dharmaPoints;
        public int DharmaPoints => _dharmaPoints;

        public event Action<QuestSO> OnQuestStarted;
        public event Action<QuestSO> OnQuestCompleted;
        public event Action<QuestSO, QuestObjective> OnObjectiveCompleted;
        public event Action<int> OnDharmaChanged;

        private void Awake()
        {
            foreach (var quest in allQuests)
            {
                _questLookup[quest.QuestId] = quest;
                _questStates[quest.QuestId] = QuestState.Locked;
            }

            // Main story chapter 1 always available
            UnlockQuest("main_ch1_awakening");
        }

        public bool StartQuest(string questId)
        {
            if (!_questLookup.TryGetValue(questId, out var quest)) return false;
            if (_questStates[questId] != QuestState.Available) return false;

            _questStates[questId] = QuestState.Active;

            // Deep copy objectives for tracking
            _activeObjectives[questId] = quest.Objectives
                .Select(o => new QuestObjective
                {
                    ObjectiveId = o.ObjectiveId,
                    Description = o.Description,
                    TamilDescription = o.TamilDescription,
                    RequiredCount = o.RequiredCount,
                    IsOptional = o.IsOptional
                }).ToArray();

            OnQuestStarted?.Invoke(quest);
            GameManager.Instance?.analyticsService?.TrackEvent("quest_started", questId);
            return true;
        }

        public void UnlockQuest(string questId)
        {
            if (!_questLookup.ContainsKey(questId)) return;
            if (_questStates[questId] != QuestState.Locked) return;

            _questStates[questId] = QuestState.Available;
        }

        public void CompleteObjective(string questId, string objectiveId, int progress = 1)
        {
            if (!_activeObjectives.TryGetValue(questId, out var objectives)) return;

            var objective = Array.Find(objectives, o => o.ObjectiveId == objectiveId);
            if (objective == null || objective.IsCompleted) return;

            if (objective.RequiredCount > 1)
            {
                objective.CurrentCount += progress;
                objective.IsCompleted = objective.CurrentCount >= objective.RequiredCount;
            }
            else
            {
                objective.IsCompleted = true;
            }

            if (objective.IsCompleted && _questLookup.TryGetValue(questId, out var quest))
            {
                OnObjectiveCompleted?.Invoke(quest, objective);
                CheckQuestCompletion(questId);
            }
        }

        private void CheckQuestCompletion(string questId)
        {
            if (!_activeObjectives.TryGetValue(questId, out var objectives)) return;

            bool allRequired = objectives.Where(o => !o.IsOptional).All(o => o.IsCompleted);
            if (!allRequired) return;

            CompleteQuest(questId);
        }

        private void CompleteQuest(string questId)
        {
            if (!_questLookup.TryGetValue(questId, out var quest)) return;

            _questStates[questId] = QuestState.Completed;
            _activeObjectives.Remove(questId);

            GrantReward(quest.Reward);
            SetFlag($"quest_{questId}_complete", true);

            OnQuestCompleted?.Invoke(quest);

            // Unlock chain continuation
            if (!string.IsNullOrEmpty(quest.NextQuestInChain))
                UnlockQuest(quest.NextQuestInChain);

            // Scan for any quests unlocked by this completion
            ScanForUnlockableQuests();

            GameManager.Instance?.analyticsService?.TrackEvent("quest_completed", questId);
        }

        private void GrantReward(QuestReward reward)
        {
            if (reward == null) return;

            var stats = FindObjectOfType<Player.PlayerStats>();
            stats?.GainXP(reward.XP);

            AddDharma(reward.DharmaPoints);

            foreach (var unlockId in reward.UnlockIds ?? new List<string>())
                ProcessUnlock(unlockId);
        }

        private void ProcessUnlock(string unlockId)
        {
            if (unlockId.StartsWith("form_"))
            {
                string formName = unlockId.Substring(5);
                if (Enum.TryParse<Shapeshifting.AnimalForm>(formName, out var form))
                    FindObjectOfType<Shapeshifting.ShapeshiftingSystem>()?.UnlockForm(form);
            }
            else if (unlockId.StartsWith("ability_"))
            {
                // Handle ability unlock
            }
            else if (unlockId.StartsWith("location_"))
            {
                SetFlag($"location_unlocked_{unlockId.Substring(9)}", true);
            }
        }

        private void ScanForUnlockableQuests()
        {
            foreach (var quest in allQuests)
            {
                if (_questStates[quest.QuestId] != QuestState.Locked) continue;

                if (ArePrerequisitesMet(quest))
                    UnlockQuest(quest.QuestId);
            }
        }

        private bool ArePrerequisitesMet(QuestSO quest)
        {
            foreach (var prereq in quest.PrerequisiteQuestIds ?? new List<string>())
                if (_questStates.GetValueOrDefault(prereq) != QuestState.Completed) return false;

            foreach (var flag in quest.RequiredFlags ?? new List<string>())
                if (!_storyFlags.GetValueOrDefault(flag, false)) return false;

            return true;
        }

        public void SetFlag(string key, bool value)
        {
            _storyFlags[key] = value;
            ScanForUnlockableQuests();
        }

        public bool GetFlag(string key) => _storyFlags.GetValueOrDefault(key, false);

        public void AddDharma(int amount)
        {
            _dharmaPoints += amount;
            OnDharmaChanged?.Invoke(_dharmaPoints);
        }

        public QuestState GetQuestState(string questId) =>
            _questStates.GetValueOrDefault(questId, QuestState.Locked);

        public List<QuestSO> GetActiveQuests() =>
            _questStates.Where(kv => kv.Value == QuestState.Active)
                        .Select(kv => _questLookup[kv.Key]).ToList();

        public List<string> GetCompletedQuestIds() =>
            _questStates.Where(kv => kv.Value == QuestState.Completed).Select(kv => kv.Key).ToList();

        public List<string> GetActiveQuestIds() =>
            _questStates.Where(kv => kv.Value == QuestState.Active).Select(kv => kv.Key).ToList();

        public Dictionary<string, bool> GetAllFlags() => new Dictionary<string, bool>(_storyFlags);

        public void LoadFromSave(SaveSystem.GameSaveData save)
        {
            _dharmaPoints = save.DharmaPoints;

            foreach (var flag in save.StoryFlags)
                _storyFlags[flag.Key] = flag.Value;

            foreach (var questId in save.CompletedQuests)
                _questStates[questId] = QuestState.Completed;

            foreach (var questId in save.ActiveQuests)
            {
                _questStates[questId] = QuestState.Active;
                if (_questLookup.TryGetValue(questId, out var quest))
                    StartQuest(questId);
            }

            ScanForUnlockableQuests();
        }
    }
}
