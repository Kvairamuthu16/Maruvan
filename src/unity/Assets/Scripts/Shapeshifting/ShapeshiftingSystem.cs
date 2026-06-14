using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Maruvan.Core;
using Maruvan.Player;
using Maruvan.Audio;

namespace Maruvan.Shapeshifting
{
    public enum AnimalForm
    {
        Human = 0,
        Eagle = 1,
        Tiger = 2,
        Snake = 3,
        Monkey = 4,
        Wolf = 5,
        Elephant = 6,
        Yali = 10,
        Garuda = 11,
        NagaGuardian = 12,
        ShadowPeacock = 13
    }

    [Serializable]
    public struct FormTransitionData
    {
        public AnimalForm targetForm;
        public float transitionDuration;
        public ParticleSystem transitionVFX;
        public AudioClip transformSound;
    }

    public sealed class ShapeshiftingSystem : MonoBehaviour
    {
        [Header("Form Definitions")]
        [SerializeField] private List<FormDefinition> availableForms;

        [Header("Shift Energy")]
        [SerializeField] private float maxShiftEnergy = 100f;
        [SerializeField] private float shiftEnergyRegenRate = 5f;
        [SerializeField] private float shiftEnergyRegenDelay = 3f;
        [SerializeField] private float formMaintenanceCostPerSecond = 3f;

        [Header("Transition")]
        [SerializeField] private float baseTransitionTime = 2.0f;
        [SerializeField] private AnimationCurve transitionSpeedByMastery;
        [SerializeField] private GameObject transitionVFXPrefab;
        [SerializeField] private AudioClip[] transformationAudioClips;

        [Header("UI")]
        [SerializeField] private GameObject transformWheelPrefab;

        private PlayerStats _playerStats;
        private PlayerController _playerController;
        private Animator _animator;

        private AnimalForm _currentForm = AnimalForm.Human;
        private AnimalForm _previousForm = AnimalForm.Human;
        private float _currentShiftEnergy;
        private float _regenDelayTimer;
        private bool _isTransforming;
        private bool _transformWheelOpen;
        private GameObject _transformWheelInstance;

        private readonly Dictionary<AnimalForm, FormDefinition> _formDefinitions = new();
        private readonly Dictionary<AnimalForm, int> _formMasteryLevels = new();
        private readonly HashSet<AnimalForm> _unlockedForms = new();

        public AnimalForm CurrentForm => _currentForm;
        public float ShiftEnergy => _currentShiftEnergy;
        public float MaxShiftEnergy => maxShiftEnergy;
        public float ShiftEnergyPercent => _currentShiftEnergy / maxShiftEnergy;
        public bool IsTransforming => _isTransforming;

        public event Action<AnimalForm, AnimalForm> OnFormChanged;
        public event Action<float> OnShiftEnergyChanged;
        public event Action<AnimalForm> OnFormUnlocked;

        private void Awake()
        {
            _playerStats = GetComponent<PlayerStats>();
            _playerController = GetComponent<PlayerController>();
            _animator = GetComponent<Animator>();

            _currentShiftEnergy = maxShiftEnergy;

            // Human form always unlocked
            _unlockedForms.Add(AnimalForm.Human);

            foreach (var form in availableForms)
            {
                _formDefinitions[form.FormType] = form;
                _formMasteryLevels[form.FormType] = 0;
            }
        }

        private void Update()
        {
            RegenerateShiftEnergy();

            if (_currentForm != AnimalForm.Human && !_isTransforming)
                DrainShiftEnergy(formMaintenanceCostPerSecond * Time.deltaTime);
        }

        private void RegenerateShiftEnergy()
        {
            if (_currentShiftEnergy >= maxShiftEnergy) return;

            _regenDelayTimer -= Time.deltaTime;
            if (_regenDelayTimer > 0) return;

            float regenAmount = shiftEnergyRegenRate * Time.deltaTime;
            AddShiftEnergy(regenAmount);
        }

        public void DrainShiftEnergy(float amount)
        {
            _currentShiftEnergy = Mathf.Max(0, _currentShiftEnergy - amount);
            _regenDelayTimer = shiftEnergyRegenDelay;
            OnShiftEnergyChanged?.Invoke(_currentShiftEnergy);

            if (_currentShiftEnergy <= 0 && _currentForm != AnimalForm.Human)
                StartCoroutine(ForceRevertToHuman());
        }

        public void AddShiftEnergy(float amount)
        {
            _currentShiftEnergy = Mathf.Min(maxShiftEnergy, _currentShiftEnergy + amount);
            OnShiftEnergyChanged?.Invoke(_currentShiftEnergy);
        }

        private IEnumerator ForceRevertToHuman()
        {
            yield return PerformTransition(AnimalForm.Human, forced: true);
        }

        public void OpenTransformWheel()
        {
            if (_isTransforming) return;

            _transformWheelOpen = true;
            Time.timeScale = 0.2f;

            if (_transformWheelInstance == null)
                _transformWheelInstance = Instantiate(transformWheelPrefab);

            _transformWheelInstance.SetActive(true);
            // TransformWheelUI component handles the rest
        }

        public void CloseTransformWheel()
        {
            _transformWheelOpen = false;
            Time.timeScale = 1f;
            _transformWheelInstance?.SetActive(false);
        }

        public void RequestTransformation(AnimalForm targetForm)
        {
            CloseTransformWheel();

            if (!CanTransformTo(targetForm))
            {
                GameManager.Instance?.uiManager?.ShowNotification("Form not available");
                return;
            }

            if (targetForm == _currentForm)
                targetForm = AnimalForm.Human;

            StartCoroutine(PerformTransition(targetForm));
        }

        private bool CanTransformTo(AnimalForm form)
        {
            if (!_unlockedForms.Contains(form)) return false;
            if (_isTransforming) return false;

            if (!_formDefinitions.TryGetValue(form, out var definition)) return false;
            if (_currentShiftEnergy < definition.TransformationCost) return false;

            return true;
        }

        private IEnumerator PerformTransition(AnimalForm targetForm, bool forced = false)
        {
            _isTransforming = true;
            _previousForm = _currentForm;
            _playerController?.EnableInput(false);
            _playerController?.EnableCombat(false);

            float transitionTime = CalculateTransitionTime(targetForm);

            // Spawn VFX
            if (transitionVFXPrefab != null)
            {
                var vfx = Instantiate(transitionVFXPrefab, transform.position, Quaternion.identity);
                Destroy(vfx, transitionTime + 0.5f);
            }

            // Play audio
            PlayTransformSound(targetForm);

            // Cost
            if (!forced && targetForm != AnimalForm.Human)
            {
                if (_formDefinitions.TryGetValue(targetForm, out var def))
                    DrainShiftEnergy(def.TransformationCost);
            }

            // Transition animation
            _animator?.SetTrigger("TransformStart");
            _animator?.SetInteger("TargetForm", (int)targetForm);

            yield return new WaitForSeconds(transitionTime * 0.5f);

            // Mid-transition: swap visuals
            ApplyFormVisuals(targetForm);

            yield return new WaitForSeconds(transitionTime * 0.5f);

            _currentForm = targetForm;
            _animator?.SetTrigger("TransformComplete");
            _animator?.SetInteger("CurrentForm", (int)targetForm);

            ApplyFormStats(targetForm);

            _isTransforming = false;
            _playerController?.EnableInput(true);
            _playerController?.EnableCombat(targetForm != AnimalForm.Snake);

            OnFormChanged?.Invoke(_previousForm, _currentForm);

            // Award mastery XP
            if (targetForm != AnimalForm.Human)
                GainFormMasteryXP(targetForm, 1);
        }

        private float CalculateTransitionTime(AnimalForm form)
        {
            int masteryLevel = _formMasteryLevels.GetValueOrDefault(form, 0);
            float masteryT = masteryLevel / 5f;
            return Mathf.Lerp(baseTransitionTime, 0.6f, transitionSpeedByMastery.Evaluate(masteryT));
        }

        private void PlayTransformSound(AnimalForm form)
        {
            int index = Mathf.Clamp((int)form, 0, transformationAudioClips.Length - 1);
            if (transformationAudioClips[index] != null)
                AudioManager.Instance?.PlayOneShot(transformationAudioClips[index], transform.position);
        }

        private void ApplyFormVisuals(AnimalForm form)
        {
            if (!_formDefinitions.TryGetValue(form, out var definition)) return;

            // Disable all form renderers first
            foreach (var fd in _formDefinitions.Values)
                fd.FormRoot?.SetActive(false);

            definition.FormRoot?.SetActive(true);
        }

        private void ApplyFormStats(AnimalForm form)
        {
            if (!_formDefinitions.TryGetValue(form, out var definition)) return;
            _playerStats?.ApplyFormModifiers(definition.StatModifiers);
        }

        public void UnlockForm(AnimalForm form)
        {
            if (_unlockedForms.Contains(form)) return;
            _unlockedForms.Add(form);
            OnFormUnlocked?.Invoke(form);
            GameManager.Instance?.analyticsService?.TrackEvent("form_unlocked", form.ToString());
        }

        public void GainFormMasteryXP(AnimalForm form, int amount)
        {
            if (!_formMasteryLevels.ContainsKey(form)) return;

            int current = _formMasteryLevels[form];
            if (current >= 5) return;

            _formMasteryLevels[form] = Mathf.Min(5, current + amount);
        }

        public int GetFormMasteryLevel(AnimalForm form) =>
            _formMasteryLevels.GetValueOrDefault(form, 0);

        public bool IsFormUnlocked(AnimalForm form) => _unlockedForms.Contains(form);

        // Called by AbilitySystem when a form ability is used
        public void OnFormAbilityUsed(AnimalForm form, string abilityId)
        {
            GainFormMasteryXP(form, 2);
        }
    }
}
