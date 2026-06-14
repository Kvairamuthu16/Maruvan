using System;
using System.Collections.Generic;
using Maruvan.SharedKernel.Domain;

namespace Maruvan.Progression.Domain
{
    public sealed class PlayerProgression : AggregateRoot
    {
        public Guid PlayerId { get; private set; }
        public int Level { get; private set; } = 1;
        public float CurrentXP { get; private set; }
        public float XPToNextLevel { get; private set; } = 250f;
        public int SkillPoints { get; private set; }
        public int FormMasteryTokens { get; private set; }
        public int DharmaPoints { get; private set; }
        public float CurrentHealth { get; private set; } = 100f;
        public float MaxHealth { get; private set; } = 100f;
        public int Currency { get; private set; }
        public int PremiumCurrency { get; private set; }

        public HashSet<string> UnlockedForms { get; private set; } = [];
        public Dictionary<string, int> FormMasteryLevels { get; private set; } = new();
        public HashSet<string> UnlockedSkills { get; private set; } = [];
        public HashSet<string> CompletedQuests { get; private set; } = [];
        public Dictionary<string, bool> StoryFlags { get; private set; } = new();
        public HashSet<string> CollectedArtifacts { get; private set; } = [];
        public HashSet<string> DiscoveredLocations { get; private set; } = [];
        public string LastRegion { get; private set; } = "chennai";
        public string SaveVersion { get; private set; } = "1.0.0";

        private PlayerProgression() { }

        public static PlayerProgression CreateNew(Guid playerId)
        {
            var prog = new PlayerProgression
            {
                PlayerId = playerId
            };
            prog.UnlockedForms.Add("Human");
            prog.RaiseDomainEvent(new ProgressionCreatedEvent(playerId));
            return prog;
        }

        public Result GainXP(float amount)
        {
            if (amount <= 0) return Result.Failure("XP amount must be positive");

            CurrentXP += amount;

            while (CurrentXP >= XPToNextLevel && Level < 50)
            {
                CurrentXP -= XPToNextLevel;
                LevelUp();
            }

            IncrementVersion();
            RaiseDomainEvent(new XPGainedEvent(PlayerId, amount, Level));
            return Result.Success();
        }

        private void LevelUp()
        {
            Level++;
            XPToNextLevel = CalculateXPForLevel(Level);
            SkillPoints++;
            MaxHealth += 5f;
            CurrentHealth = MaxHealth;

            if (Level % 5 == 0)
                FormMasteryTokens++;

            RaiseDomainEvent(new LevelUpEvent(PlayerId, Level));
        }

        private static float CalculateXPForLevel(int level) => 250f + (level - 1) * 150f;

        public Result UnlockForm(string formId)
        {
            if (UnlockedForms.Contains(formId))
                return Result.Failure("Form already unlocked");

            UnlockedForms.Add(formId);
            FormMasteryLevels[formId] = 0;
            IncrementVersion();
            RaiseDomainEvent(new FormUnlockedEvent(PlayerId, formId));
            return Result.Success();
        }

        public Result GainFormMastery(string formId, int amount)
        {
            if (!UnlockedForms.Contains(formId))
                return Result.Failure("Form not unlocked");

            int current = FormMasteryLevels.GetValueOrDefault(formId, 0);
            if (current >= 5) return Result.Success(); // Already maxed

            FormMasteryLevels[formId] = Math.Min(5, current + amount);
            IncrementVersion();
            return Result.Success();
        }

        public Result UnlockSkill(string skillId)
        {
            if (SkillPoints <= 0) return Result.Failure("No skill points available");
            if (UnlockedSkills.Contains(skillId)) return Result.Failure("Skill already unlocked");

            SkillPoints--;
            UnlockedSkills.Add(skillId);
            IncrementVersion();
            return Result.Success();
        }

        public void CompleteQuest(string questId, int xpReward, int currencyReward, int dharmaChange)
        {
            CompletedQuests.Add(questId);
            GainXP(xpReward);
            AddCurrency(currencyReward);
            AddDharma(dharmaChange);
        }

        public void SetFlag(string key, bool value)
        {
            StoryFlags[key] = value;
            IncrementVersion();
        }

        public void AddCurrency(int amount)
        {
            Currency += amount;
            IncrementVersion();
        }

        public void AddDharma(int amount)
        {
            DharmaPoints += amount;
            IncrementVersion();
        }

        public Result SpendPremiumCurrency(int amount)
        {
            if (PremiumCurrency < amount) return Result.Failure("Insufficient premium currency");
            PremiumCurrency -= amount;
            IncrementVersion();
            return Result.Success();
        }

        public void AddPremiumCurrency(int amount)
        {
            PremiumCurrency += amount;
            IncrementVersion();
        }

        public void UpdateLocation(string region, float health)
        {
            LastRegion = region;
            CurrentHealth = Math.Clamp(health, 0, MaxHealth);
            IncrementVersion();
        }

        public void DiscoverLocation(string locationId)
        {
            DiscoveredLocations.Add(locationId);
            GainXP(50f);
        }

        public void CollectArtifact(string artifactId)
        {
            if (CollectedArtifacts.Add(artifactId))
                GainXP(200f);
        }
    }

    public record ProgressionCreatedEvent(Guid PlayerId) : DomainEvent
    {
        public override string EventType => "progression.created";
    }

    public record XPGainedEvent(Guid PlayerId, float Amount, int CurrentLevel) : DomainEvent
    {
        public override string EventType => "progression.xp_gained";
    }

    public record LevelUpEvent(Guid PlayerId, int NewLevel) : DomainEvent
    {
        public override string EventType => "progression.level_up";
    }

    public record FormUnlockedEvent(Guid PlayerId, string FormId) : DomainEvent
    {
        public override string EventType => "progression.form_unlocked";
    }
}
