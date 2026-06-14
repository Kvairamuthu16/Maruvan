using System;
using System.Collections.Generic;
using UnityEngine;
using Maruvan.Shapeshifting;

namespace Maruvan.Player
{
    [Serializable]
    public struct LevelUpRewards
    {
        public int SkillPoints;
        public int FormMasteryTokens;
        public float HealthIncrease;
    }

    public sealed class PlayerStats : MonoBehaviour
    {
        [Header("Base Stats")]
        [SerializeField] private float baseMaxHealth = 100f;
        [SerializeField] private float baseMaxStamina = 100f;
        [SerializeField] private float baseAttackDamage = 15f;
        [SerializeField] private float baseDefense = 10f;
        [SerializeField] private float baseMoveSpeed = 5f;

        [Header("Leveling")]
        [SerializeField] private int maxLevel = 50;
        [SerializeField] private AnimationCurve xpCurve;
        [SerializeField] private LevelUpRewards[] levelRewards;

        [Header("Regeneration")]
        [SerializeField] private float healthRegenRate = 2f;
        [SerializeField] private float healthRegenDelay = 8f;
        [SerializeField] private float staminaRegenRate = 15f;

        private float _currentHealth;
        private float _currentStamina;
        private float _currentXP;
        private int _currentLevel = 1;
        private int _availableSkillPoints;
        private float _healthRegenDelayTimer;

        // Modifiers (from forms, equipment, skills)
        private FormStatModifiers _activeFormModifiers;
        private readonly Dictionary<string, float> _permanentBonuses = new();

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => (baseMaxHealth + GetPermanentBonus("health")) * _activeFormModifiers.HealthMultiplier;
        public float CurrentStamina => _currentStamina;
        public float MaxStamina => baseMaxStamina;
        public float HealthPercent => _currentHealth / MaxHealth;
        public float StaminaPercent => _currentStamina / MaxStamina;
        public float DamageMultiplier => (1f + GetPermanentBonus("damage") / 100f) * _activeFormModifiers.DamageMultiplier;
        public float DefenseMultiplier => 1f + GetPermanentBonus("defense") / 100f;
        public float SpeedMultiplier => _activeFormModifiers.SpeedMultiplier;
        public bool IsAlive => _currentHealth > 0;
        public int Level => _currentLevel;
        public int SkillPoints => _availableSkillPoints;
        public float XPProgress => _currentXP / GetXPForNextLevel();

        public event Action<float, float> OnHealthChanged;
        public event Action<float> OnStaminaChanged;
        public event Action<int> OnLevelUp;
        public event Action OnDeath;

        private void Awake()
        {
            _currentHealth = MaxHealth;
            _currentStamina = MaxStamina;
            _activeFormModifiers = new FormStatModifiers
            {
                SpeedMultiplier = 1f,
                HealthMultiplier = 1f,
                DamageMultiplier = 1f,
                StealthMultiplier = 1f,
                JumpMultiplier = 1f
            };
        }

        private void Update()
        {
            RegenerateHealth();
            RegenerateStamina();
        }

        private void RegenerateHealth()
        {
            if (_currentHealth >= MaxHealth) return;

            _healthRegenDelayTimer -= Time.deltaTime;
            if (_healthRegenDelayTimer > 0) return;

            Heal(healthRegenRate * Time.deltaTime);
        }

        private void RegenerateStamina()
        {
            if (_currentStamina >= MaxStamina) return;
            _currentStamina = Mathf.Min(MaxStamina, _currentStamina + staminaRegenRate * Time.deltaTime);
            OnStaminaChanged?.Invoke(_currentStamina);
        }

        public void TakeDamage(float damage, Vector3 sourcePosition)
        {
            if (!IsAlive) return;

            float actualDamage = damage / DefenseMultiplier;
            _currentHealth = Mathf.Max(0, _currentHealth - actualDamage);
            _healthRegenDelayTimer = healthRegenDelay;

            OnHealthChanged?.Invoke(_currentHealth, MaxHealth);

            if (_currentHealth <= 0)
            {
                OnDeath?.Invoke();
                GameManager.Instance?.TransitionToState(Core.GameState.GameOver);
            }
        }

        public void Heal(float amount)
        {
            _currentHealth = Mathf.Min(MaxHealth, _currentHealth + amount);
            OnHealthChanged?.Invoke(_currentHealth, MaxHealth);
        }

        public bool UseStamina(float amount)
        {
            if (_currentStamina < amount) return false;
            _currentStamina -= amount;
            OnStaminaChanged?.Invoke(_currentStamina);
            return true;
        }

        public void GainXP(float amount)
        {
            if (_currentLevel >= maxLevel) return;

            _currentXP += amount;
            float xpNeeded = GetXPForNextLevel();

            while (_currentXP >= xpNeeded && _currentLevel < maxLevel)
            {
                _currentXP -= xpNeeded;
                _currentLevel++;
                OnLevelUp?.Invoke(_currentLevel);
                ApplyLevelUpRewards();
                xpNeeded = GetXPForNextLevel();
            }
        }

        private float GetXPForNextLevel()
        {
            return xpCurve != null
                ? xpCurve.Evaluate(_currentLevel) * 100f
                : _currentLevel * 150f + 100f;
        }

        private void ApplyLevelUpRewards()
        {
            if (_currentLevel - 1 < levelRewards.Length)
            {
                var reward = levelRewards[_currentLevel - 1];
                _availableSkillPoints += reward.SkillPoints;
                baseMaxHealth += reward.HealthIncrease;
                _currentHealth = Mathf.Min(_currentHealth + reward.HealthIncrease, MaxHealth);
            }
            else
            {
                _availableSkillPoints += 1;
            }
        }

        public void ApplyFormModifiers(FormStatModifiers modifiers)
        {
            _activeFormModifiers = modifiers;
            // Clamp health to new max if needed
            _currentHealth = Mathf.Min(_currentHealth, MaxHealth);
        }

        public void AddPermanentBonus(string stat, float value)
        {
            if (_permanentBonuses.ContainsKey(stat))
                _permanentBonuses[stat] += value;
            else
                _permanentBonuses[stat] = value;
        }

        private float GetPermanentBonus(string stat) =>
            _permanentBonuses.GetValueOrDefault(stat, 0f);

        public void SpendSkillPoint()
        {
            if (_availableSkillPoints > 0)
                _availableSkillPoints--;
        }

        public void FullRestore()
        {
            _currentHealth = MaxHealth;
            _currentStamina = MaxStamina;
            OnHealthChanged?.Invoke(_currentHealth, MaxHealth);
            OnStaminaChanged?.Invoke(_currentStamina);
        }
    }
}
