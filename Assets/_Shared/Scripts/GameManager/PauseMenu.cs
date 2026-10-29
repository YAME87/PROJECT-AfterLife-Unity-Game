using Afterlife.Scanning;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Esc toggles the pause screen. The screen itself is built in the scene:
// drag its panel and buttons into the fields, no OnClick events needed.
public class PauseMenu : MonoBehaviour
{
    [Header("Pause Screen")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Other Screens")]
    [SerializeField] private GameSettingsController gameSettings;
    [SerializeField] private string mainMenuSceneName = "StartScene_P";

    [Header("Gameplay UI Hidden While Paused (found automatically if empty)")]
    [SerializeField] private GameObject gameplayHud;
    [SerializeField] private ScanVisorOverlay scanningOverlay;

    private bool gameplayHidden;
    private bool gameplayHudWasActive;
    private bool scanningOverlayWasEnabled;

    private void Awake()
    {
#if UNITY_EDITOR
        // Keep prototype controls responsive even when Unity moves focus away
        // from the Game tab while Play Mode is still running.
        InputSystem.settings.editorInputBehaviorInPlayMode =
            InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings.backgroundBehavior =
            InputSettings.BackgroundBehavior.IgnoreFocus;
#endif

        if (resumeButton != null) resumeButton.onClick.AddListener(Resume);
        if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
        if (restartButton != null) restartButton.onClick.AddListener(Restart);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    private void Start()
    {
        if (gameSettings == null)
            gameSettings = FindFirstObjectByType<GameSettingsController>(FindObjectsInactive.Include);
        if (gameSettings != null)
            gameSettings.Closed += BackToPauseMenu;
        FindGameplayUiIfNeeded();
        SetPaused(false);
    }

    private void OnDestroy()
    {
        if (gameSettings != null)
            gameSettings.Closed -= BackToPauseMenu;
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        // The first Escape while rebinding a key only cancels the rebind.
        if (GameSettingsController.EscapeConsumedThisFrame)
            return;

        GameManager manager = GameManager.Instance;
        if (manager == null)
        {
            Debug.LogWarning("PauseMenu could not find a GameManager.");
            return;
        }

        switch (manager.currentState)
        {
            case GameManager.GameState.Playing:
                manager.PauseGame();
                SetPaused(true);
                break;

            case GameManager.GameState.Paused:
                if (gameSettings != null && gameSettings.IsOpen)
                    gameSettings.Cancel();
                else
                    Resume();
                break;
        }
    }

    public void Resume()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.ResumeGame();
        SetPaused(false);
    }

    public void OpenSettings()
    {
        if (!IsGamePaused() || gameSettings == null) return;
        SetActive(pausePanel, false);
        gameSettings.Open();
    }

    public void Restart()
    {
        if (GameManager.Instance == null) return;
        SetPaused(false);
        GameManager.Instance.RestartGame();
    }

    public void ReturnToMainMenu()
    {
        if (!Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
        {
            Debug.LogWarning("The main menu scene is not in Build Settings: " + mainMenuSceneName, this);
            return;
        }

        SetActive(pausePanel, false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
        GameManager.ClearSavedProgress();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Called when the settings screen closes.
    public void BackToPauseMenu()
    {
        if (IsGamePaused())
            SetActive(pausePanel, true);
    }

    private void SetPaused(bool isPaused)
    {
        SetActive(pausePanel, isPaused);
        SetGameplayUiHidden(isPaused);
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    private bool IsGamePaused() =>
        GameManager.Instance != null &&
        GameManager.Instance.currentState == GameManager.GameState.Paused;

    private void FindGameplayUiIfNeeded()
    {
        if (gameplayHud == null)
        {
            KingsHudController hud = FindFirstObjectByType<KingsHudController>(FindObjectsInactive.Include);
            if (hud != null) gameplayHud = hud.gameObject;
        }

        if (scanningOverlay == null)
            scanningOverlay = FindFirstObjectByType<ScanVisorOverlay>(FindObjectsInactive.Include);
    }

    private void SetGameplayUiHidden(bool hidden)
    {
        if (hidden == gameplayHidden) return;
        gameplayHidden = hidden;

        if (hidden)
        {
            FindGameplayUiIfNeeded();
            if (gameplayHud != null)
            {
                gameplayHudWasActive = gameplayHud.activeSelf;
                gameplayHud.SetActive(false);
            }
            if (scanningOverlay != null)
            {
                scanningOverlayWasEnabled = scanningOverlay.enabled;
                scanningOverlay.enabled = false;
            }
        }
        else
        {
            if (gameplayHud != null) gameplayHud.SetActive(gameplayHudWasActive);
            if (scanningOverlay != null) scanningOverlay.enabled = scanningOverlayWasEnabled;
        }
    }

    private static void SetActive(GameObject target, bool isActive)
    {
        if (target != null) target.SetActive(isActive);
    }
}
