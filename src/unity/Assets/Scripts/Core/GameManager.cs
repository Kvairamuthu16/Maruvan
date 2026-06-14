using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Maruvan.Systems;
using Maruvan.Player;
using Maruvan.Audio;
using Maruvan.UI;
using Maruvan.Analytics;

namespace Maruvan.Core
{
    public enum GameState
    {
        Boot,
        MainMenu,
        Loading,
        Exploration,
        Combat,
        Stealth,
        Dialogue,
        Cutscene,
        Paused,
        GameOver,
        Victory
    }

    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("System References")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private UIManager uiManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private SaveSystem saveSystem;
        [SerializeField] private QuestSystem questSystem;
        [SerializeField] private AnalyticsService analyticsService;

        [Header("Game Configuration")]
        [SerializeField] private GameConfigSO gameConfig;

        public GameState CurrentState { get; private set; } = GameState.Boot;
        public GameConfigSO Config => gameConfig;

        public event Action<GameState, GameState> OnStateChanged;
        public event Action OnGamePaused;
        public event Action OnGameResumed;

        private GameState _previousState;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeCoreServices();
        }

        private void InitializeCoreServices()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;

            saveSystem?.Initialize();
            analyticsService?.Initialize();
            audioManager?.Initialize();
        }

        private void Start()
        {
            TransitionToState(GameState.MainMenu);
            analyticsService?.TrackEvent("game_session_start");
        }

        private void Update()
        {
            if (Input.GetButtonDown("Pause") && CurrentState is GameState.Exploration or GameState.Combat or GameState.Stealth)
                TogglePause();
        }

        public void TransitionToState(GameState newState)
        {
            if (CurrentState == newState) return;

            _previousState = CurrentState;
            CurrentState = newState;

            OnExitState(_previousState);
            OnEnterState(newState);

            OnStateChanged?.Invoke(_previousState, newState);
        }

        private void OnEnterState(GameState state)
        {
            switch (state)
            {
                case GameState.Exploration:
                    Time.timeScale = 1f;
                    playerController?.EnableInput(true);
                    audioManager?.PlayAmbienceLayer();
                    break;

                case GameState.Combat:
                    audioManager?.TransitionToCombatMusic();
                    analyticsService?.TrackEvent("combat_enter");
                    break;

                case GameState.Stealth:
                    audioManager?.TransitionToStealthMusic();
                    break;

                case GameState.Dialogue:
                    playerController?.EnableInput(false);
                    playerController?.EnableCombat(false);
                    break;

                case GameState.Cutscene:
                    playerController?.EnableInput(false);
                    Time.timeScale = 1f;
                    break;

                case GameState.Paused:
                    Time.timeScale = 0f;
                    uiManager?.ShowPauseMenu(true);
                    OnGamePaused?.Invoke();
                    break;

                case GameState.Loading:
                    uiManager?.ShowLoadingScreen(true);
                    break;
            }
        }

        private void OnExitState(GameState state)
        {
            switch (state)
            {
                case GameState.Paused:
                    Time.timeScale = 1f;
                    uiManager?.ShowPauseMenu(false);
                    OnGameResumed?.Invoke();
                    break;

                case GameState.Loading:
                    uiManager?.ShowLoadingScreen(false);
                    break;

                case GameState.Dialogue:
                    playerController?.EnableInput(true);
                    playerController?.EnableCombat(true);
                    break;
            }
        }

        private void TogglePause()
        {
            if (CurrentState == GameState.Paused)
                TransitionToState(_previousState);
            else
                TransitionToState(GameState.Paused);
        }

        public void LoadScene(string sceneName, Action onComplete = null)
        {
            StartCoroutine(LoadSceneAsync(sceneName, onComplete));
        }

        private IEnumerator LoadSceneAsync(string sceneName, Action onComplete)
        {
            TransitionToState(GameState.Loading);
            var operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            operation.allowSceneActivation = false;

            while (operation.progress < 0.9f)
            {
                uiManager?.UpdateLoadingProgress(operation.progress);
                yield return null;
            }

            operation.allowSceneActivation = true;
            yield return new WaitUntil(() => operation.isDone);

            TransitionToState(GameState.Exploration);
            onComplete?.Invoke();
        }

        public void QuitToMainMenu()
        {
            saveSystem?.SaveGame();
            analyticsService?.TrackEvent("quit_to_menu");
            SceneManager.LoadScene("MainMenu");
            TransitionToState(GameState.MainMenu);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && CurrentState == GameState.Exploration)
                saveSystem?.AutoSave();
        }

        private void OnApplicationQuit()
        {
            saveSystem?.SaveGame();
            analyticsService?.FlushEvents();
        }
    }
}
