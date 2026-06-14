using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using Maruvan.Core;
using Maruvan.Player;
using Maruvan.Shapeshifting;

namespace Maruvan.UI
{
    public sealed class UIManager : MonoBehaviour
    {
        [Header("Screen References")]
        [SerializeField] private UIDocument mainHUD;
        [SerializeField] private UIDocument pauseMenu;
        [SerializeField] private UIDocument loadingScreen;
        [SerializeField] private UIDocument dialogueUI;
        [SerializeField] private UIDocument notificationUI;
        [SerializeField] private UIDocument transformWheel;
        [SerializeField] private UIDocument mapScreen;
        [SerializeField] private UIDocument skillTreeScreen;

        [Header("HUD Config")]
        [SerializeField] private float notificationDuration = 3f;
        [SerializeField] private bool hideMinimapDefault = true;

        private VisualElement _hudRoot;
        private VisualElement _healthBar;
        private VisualElement _staminaBar;
        private VisualElement _shiftEnergyBar;
        private Label _comboCounter;
        private Label _questTracker;
        private VisualElement _detectionMeter;
        private VisualElement _formIndicator;

        private PlayerStats _playerStats;
        private ShapeshiftingSystem _shapeshifting;
        private Coroutine _notificationCoroutine;

        private void Awake()
        {
            _playerStats = FindObjectOfType<PlayerStats>();
            _shapeshifting = FindObjectOfType<ShapeshiftingSystem>();
        }

        private void Start()
        {
            BindHUDElements();
            SubscribeToEvents();
            ApplyPlayerPreferences();
        }

        private void BindHUDElements()
        {
            if (mainHUD == null) return;
            _hudRoot = mainHUD.rootVisualElement;

            _healthBar = _hudRoot.Q<VisualElement>("health-bar-fill");
            _staminaBar = _hudRoot.Q<VisualElement>("stamina-bar-fill");
            _shiftEnergyBar = _hudRoot.Q<VisualElement>("shift-energy-bar-fill");
            _comboCounter = _hudRoot.Q<Label>("combo-counter");
            _questTracker = _hudRoot.Q<Label>("quest-tracker-text");
            _detectionMeter = _hudRoot.Q<VisualElement>("detection-meter");
            _formIndicator = _hudRoot.Q<VisualElement>("form-indicator");
        }

        private void SubscribeToEvents()
        {
            if (_playerStats != null)
            {
                _playerStats.OnHealthChanged += UpdateHealthBar;
                _playerStats.OnStaminaChanged += UpdateStaminaBar;
                _playerStats.OnLevelUp += ShowLevelUpNotification;
            }

            if (_shapeshifting != null)
            {
                _shapeshifting.OnFormChanged += UpdateFormIndicator;
                _shapeshifting.OnShiftEnergyChanged += UpdateShiftEnergyBar;
                _shapeshifting.OnFormUnlocked += ShowFormUnlockedNotification;
            }

            GameManager.Instance.OnStateChanged += OnGameStateChanged;
        }

        private void OnGameStateChanged(GameState previous, GameState current)
        {
            bool inGame = current is GameState.Exploration or GameState.Combat or GameState.Stealth;
            mainHUD?.rootVisualElement.style.display =
                new StyleEnum<DisplayStyle>(inGame ? DisplayStyle.Flex : DisplayStyle.None);
        }

        private void UpdateHealthBar(float current, float max)
        {
            if (_healthBar == null) return;
            float percent = max > 0 ? current / max : 0;
            _healthBar.style.width = new StyleLength(new Length(percent * 100, LengthUnit.Percent));
            _healthBar.EnableInClassList("health-critical", percent < 0.25f);
        }

        private void UpdateStaminaBar(float current)
        {
            if (_staminaBar == null) return;
            float percent = _playerStats != null ? current / _playerStats.MaxStamina : 0;
            _staminaBar.style.width = new StyleLength(new Length(percent * 100, LengthUnit.Percent));
        }

        private void UpdateShiftEnergyBar(float current)
        {
            if (_shiftEnergyBar == null) return;
            float percent = _shapeshifting != null ? current / _shapeshifting.MaxShiftEnergy : 0;
            _shiftEnergyBar.style.width = new StyleLength(new Length(percent * 100, LengthUnit.Percent));
            _shiftEnergyBar.EnableInClassList("energy-low", percent < 0.2f);
        }

        private void UpdateFormIndicator(AnimalForm previous, AnimalForm current)
        {
            if (_formIndicator == null) return;

            // Remove all form classes
            foreach (AnimalForm form in Enum.GetValues(typeof(AnimalForm)))
                _formIndicator.RemoveFromClassList($"form-{form.ToString().ToLower()}");

            _formIndicator.AddToClassList($"form-{current.ToString().ToLower()}");

            var formLabel = _formIndicator.Q<Label>("form-name");
            if (formLabel != null)
                formLabel.text = GetFormDisplayName(current);
        }

        private string GetFormDisplayName(AnimalForm form) => form switch
        {
            AnimalForm.Human => "ஆருல் வர்மன்",
            AnimalForm.Eagle => "சியேன ரூபம்",
            AnimalForm.Tiger => "புலி ரூபம்",
            AnimalForm.Snake => "நாக ரூபம்",
            AnimalForm.Monkey => "கபி ரூபம்",
            AnimalForm.Wolf => "ஊதை ரூபம்",
            AnimalForm.Elephant => "யானை ரூபம்",
            AnimalForm.Yali => "யாளி",
            AnimalForm.Garuda => "கருடன்",
            AnimalForm.NagaGuardian => "நாக காவலன்",
            AnimalForm.ShadowPeacock => "நிழல் மயில்",
            _ => form.ToString()
        };

        public void ShowCombo(int count)
        {
            if (_comboCounter == null) return;
            _comboCounter.text = $"×{count}";
            _comboCounter.style.display = new StyleEnum<DisplayStyle>(count > 1 ? DisplayStyle.Flex : DisplayStyle.None);
        }

        public void UpdateQuestTracker(string questText)
        {
            if (_questTracker != null)
                _questTracker.text = questText;
        }

        public void ShowPauseMenu(bool show)
        {
            if (pauseMenu == null) return;
            pauseMenu.rootVisualElement.style.display =
                new StyleEnum<DisplayStyle>(show ? DisplayStyle.Flex : DisplayStyle.None);
        }

        public void ShowLoadingScreen(bool show)
        {
            if (loadingScreen == null) return;
            loadingScreen.rootVisualElement.style.display =
                new StyleEnum<DisplayStyle>(show ? DisplayStyle.Flex : DisplayStyle.None);
        }

        public void UpdateLoadingProgress(float progress)
        {
            if (loadingScreen == null) return;
            var progressBar = loadingScreen.rootVisualElement.Q<VisualElement>("loading-progress-fill");
            if (progressBar != null)
                progressBar.style.width = new StyleLength(new Length(progress * 100, LengthUnit.Percent));
        }

        public void ShowNotification(string message, float duration = -1)
        {
            if (_notificationCoroutine != null)
                StopCoroutine(_notificationCoroutine);
            _notificationCoroutine = StartCoroutine(ShowNotificationCoroutine(message, duration > 0 ? duration : notificationDuration));
        }

        private IEnumerator ShowNotificationCoroutine(string message, float duration)
        {
            if (notificationUI == null) yield break;

            var label = notificationUI.rootVisualElement.Q<Label>("notification-text");
            if (label != null) label.text = message;

            notificationUI.rootVisualElement.style.display = new StyleEnum<DisplayStyle>(DisplayStyle.Flex);
            notificationUI.rootVisualElement.AddToClassList("notification-in");

            yield return new WaitForSeconds(duration);

            notificationUI.rootVisualElement.RemoveFromClassList("notification-in");
            notificationUI.rootVisualElement.AddToClassList("notification-out");

            yield return new WaitForSeconds(0.3f);
            notificationUI.rootVisualElement.style.display = new StyleEnum<DisplayStyle>(DisplayStyle.None);
            notificationUI.rootVisualElement.RemoveFromClassList("notification-out");
        }

        private void ShowLevelUpNotification(int level) =>
            ShowNotification($"நிலை {level} — Level {level}!", 4f);

        private void ShowFormUnlockedNotification(AnimalForm form) =>
            ShowNotification($"{GetFormDisplayName(form)} unlocked!", 5f);

        private void ApplyPlayerPreferences()
        {
            // Apply accessibility settings from PlayerPrefs
            float uiScale = PlayerPrefs.GetFloat("UIScale", 1f);
            mainHUD?.rootVisualElement.style.scale.value.Scale(new Vector2(uiScale, uiScale));
        }

        private void OnDestroy()
        {
            if (_playerStats != null)
            {
                _playerStats.OnHealthChanged -= UpdateHealthBar;
                _playerStats.OnStaminaChanged -= UpdateStaminaBar;
                _playerStats.OnLevelUp -= ShowLevelUpNotification;
            }
            if (_shapeshifting != null)
            {
                _shapeshifting.OnFormChanged -= UpdateFormIndicator;
                _shapeshifting.OnShiftEnergyChanged -= UpdateShiftEnergyBar;
                _shapeshifting.OnFormUnlocked -= ShowFormUnlockedNotification;
            }
        }
    }
}
