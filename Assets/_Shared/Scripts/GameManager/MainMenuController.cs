using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "TestScene";
    [SerializeField] private GameObject settingsPanel;

    private void Start()
    {
        Time.timeScale = 1f;
        SetSettingsVisible(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame()
    {
        if (!Application.CanStreamedLevelBeLoaded(gameplaySceneName))
        {
            Debug.LogWarning(
                "Cannot start the game because the scene is not in the Scene List: " +
                gameplaySceneName,
                this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OpenSettings()
    {
        SetSettingsVisible(true);
    }

    public void CloseSettings()
    {
        SetSettingsVisible(false);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        Debug.Log("Quit Game requested. Quitting only works in a built game.");
#else
        Application.Quit();
#endif
    }

    private void SetSettingsVisible(bool isVisible)
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(isVisible);
        }
    }
}
