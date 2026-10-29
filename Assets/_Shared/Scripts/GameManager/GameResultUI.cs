using Afterlife.Scanning;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class GameResultUI : MonoBehaviour
{
    [Header("Result Panels")]
    [SerializeField] private GameObject missionCompletePanel;
    [SerializeField] private GameObject missionFailedPanel;

    [Header("Buttons (drag in, no OnClick needed)")]
    [SerializeField] private Button retryButton;
    [SerializeField] private Button[] mainMenuButtons;

    [Header("Gameplay Presentation")]
    [SerializeField] private GameObject gameplayHud;
    [SerializeField] private ScanVisorOverlay scanningOverlay;

    [Header("Navigation")]
    [SerializeField] private string mainMenuSceneName = "StartScene_P";

    private GameManager.GameState? lastState;

    private void Awake()
    {
        if (retryButton != null) retryButton.onClick.AddListener(RestartGame);
        foreach (Button button in mainMenuButtons)
            if (button != null) button.onClick.AddListener(ReturnToMainMenu);
    }

    private void Start()
    {
        FindGameplayPresentationIfNeeded();
        SetPanelActive(missionCompletePanel, false);
        SetPanelActive(missionFailedPanel, false);
    }

    private void Update()
    {
        GameManager gameManager = GameManager.Instance;
        if (gameManager == null || lastState == gameManager.currentState)
        {
            return;
        }

        lastState = gameManager.currentState;

        switch (gameManager.currentState)
        {
            case GameManager.GameState.MissionComplete:
                ShowEnding();
                break;

            case GameManager.GameState.Failed:
                ShowResult(missionFailedPanel);
                break;

            default:
                SetPanelActive(missionCompletePanel, false);
                SetPanelActive(missionFailedPanel, false);
                break;
        }
    }

    public void RestartGame()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RetryCurrentScene();
        else if (Application.CanStreamedLevelBeLoaded("scene_forest"))
        {
            GameManager.ClearSavedProgress();
            Time.timeScale = 1f;
            SceneManager.LoadScene("scene_forest");
        }
    }

    public void ShowEnding()
    {
        ShowResult(missionCompletePanel);
    }

    public void ReturnToMainMenu()
    {
        if (!Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
        {
            Debug.LogWarning(
                "The main menu scene is not available in the scene list: " +
                mainMenuSceneName,
                this);
            return;
        }

        Time.timeScale = 1f;
        GameManager.ClearSavedProgress();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void ShowResult(GameObject panelToShow)
    {
        SetPanelActive(missionCompletePanel, panelToShow == missionCompletePanel);
        SetPanelActive(missionFailedPanel, panelToShow == missionFailedPanel);

        FindGameplayPresentationIfNeeded();
        SetPanelActive(gameplayHud, false);

        if (scanningOverlay != null)
        {
            scanningOverlay.enabled = false;
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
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

    private static void SetPanelActive(GameObject panel, bool isActive)
    {
        if (panel != null)
        {
            panel.SetActive(isActive);
        }
    }
}
