using Afterlife.Player;
using Afterlife.Scanning;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameSettingsController gameSettings;
    [SerializeField] private string mainMenuSceneName;

    [Header("Gameplay UI Hidden In Settings")]
    [SerializeField] private GameObject gameplayHud;
    [SerializeField] private ScanVisorOverlay scanningOverlay;

    private bool settingsPresentationActive;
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

    }

    private void Start()
    {
        if (gameSettings != null)
            gameSettings.Closed += BackToPauseMenu;
        FindGameplayPresentationIfNeeded();
        SetPausedPresentation(false);
    }

    private void Update()
    {
        bool escapePressed = Keyboard.current != null &&
                             Keyboard.current.escapeKey.wasPressedThisFrame;
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Keyboard.current == null)
            escapePressed = Input.GetKeyDown(KeyCode.Escape);
#endif

        if (!escapePressed)
            return;

        // The first Escape press while rebinding cancels the rebind instead of
        // closing the entire Settings screen.
        if (PlayerSettingsMenuBridge.EscapeConsumedThisFrame)
            return;

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("PauseMenu could not find a GameManager.");
            return;
        }

        switch (GameManager.Instance.currentState)
        {
            case GameManager.GameState.Playing:
                GameManager.Instance.PauseGame();
                SetPausedPresentation(true);
                break;

            case GameManager.GameState.Paused:
                if (gameSettings != null && gameSettings.IsOpen)
                {
                    gameSettings.Cancel();
                }
                else if (IsSubPanelOpen())
                {
                    BackToPauseMenu();
                }
                else
                {
                    Resume();
                }
                break;
        }
    }

    public void OpenControls()
    {
        if (!IsGamePaused())
            return;

        if (controlsPanel == null)
        {
            Debug.LogWarning("No Controls Panel has been assigned.", this);
            return;
        }

        SetPausePanelActive(false);
        SetPanelActive(controlsPanel, true);
        SetPanelActive(settingsPanel, false);
    }

    public void OpenSettings()
    {
        if (!IsGamePaused())
            return;

        if (gameSettings != null)
        {
            SetPausePanelActive(false);
            SetPanelActive(controlsPanel, false);
            SetPanelActive(settingsPanel, false);
            HideGameplayPresentationForSettings();
            gameSettings.Open();
            return;
        }

        if (settingsPanel == null)
        {
            Debug.LogWarning("No Settings Panel has been assigned.", this);
            return;
        }

        SetPausePanelActive(false);
        SetPanelActive(controlsPanel, false);
        SetPanelActive(settingsPanel, true);
        HideGameplayPresentationForSettings();
    }

    private void OnDestroy()
    {
        if (gameSettings != null)
            gameSettings.Closed -= BackToPauseMenu;
    }

    public void BackToPauseMenu()
    {
        if (!IsGamePaused())
            return;

        SetPausePanelActive(true);
        SetPanelActive(controlsPanel, false);
        SetPanelActive(settingsPanel, false);
        RestoreGameplayPresentation();
    }

    public void Resume()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("PauseMenu could not find a GameManager.");
            return;
        }

        GameManager.Instance.ResumeGame();
        SetPausedPresentation(false);
    }

    public void Restart()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("PauseMenu could not find a GameManager.");
            return;
        }

        SetPausedPresentation(false);
        GameManager.Instance.RestartGame();
    }

    public void ReturnToMainMenu()
    {
        if (string.IsNullOrWhiteSpace(mainMenuSceneName))
        {
            Debug.LogWarning("No main menu scene has been assigned to PauseMenu.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
        {
            Debug.LogWarning("The main menu scene is not available in Build Settings: " + mainMenuSceneName);
            return;
        }

        CloseAllPausePanels();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
        GameManager.ClearSavedProgress();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void SetPausedPresentation(bool isPaused)
    {
        if (isPaused)
        {
            BackToPauseMenu();
        }
        else
        {
            CloseAllPausePanels();
        }

        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    private bool IsGamePaused()
    {
        return GameManager.Instance != null &&
               GameManager.Instance.currentState == GameManager.GameState.Paused;
    }

    private bool IsSubPanelOpen()
    {
        return (controlsPanel != null && controlsPanel.activeSelf) ||
               (settingsPanel != null && settingsPanel.activeSelf);
    }

    private void CloseAllPausePanels()
    {
        SetPausePanelActive(false);
        SetPanelActive(controlsPanel, false);
        SetPanelActive(settingsPanel, false);
        RestoreGameplayPresentation();
    }

    private void FindGameplayPresentationIfNeeded()
    {
        if (gameplayHud == null)
        {
            KingsHudController hudController =
                FindFirstObjectByType<KingsHudController>(FindObjectsInactive.Include);

            if (hudController != null)
            {
                gameplayHud = hudController.gameObject;
            }
        }

        if (scanningOverlay == null)
        {
            scanningOverlay =
                FindFirstObjectByType<ScanVisorOverlay>(FindObjectsInactive.Include);
        }
    }

    private void HideGameplayPresentationForSettings()
    {
        if (settingsPresentationActive)
        {
            return;
        }

        FindGameplayPresentationIfNeeded();
        settingsPresentationActive = true;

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

    private void RestoreGameplayPresentation()
    {
        if (!settingsPresentationActive)
        {
            return;
        }

        if (gameplayHud != null)
        {
            gameplayHud.SetActive(gameplayHudWasActive);
        }

        if (scanningOverlay != null)
        {
            scanningOverlay.enabled = scanningOverlayWasEnabled;
        }

        settingsPresentationActive = false;
    }

    private void SetPausePanelActive(bool isActive)
    {
        SetPanelActive(pausePanel, isActive);
    }

    private void SetPanelActive(GameObject panel, bool isActive)
    {
        if (panel != null)
            panel.SetActive(isActive);
    }
}
