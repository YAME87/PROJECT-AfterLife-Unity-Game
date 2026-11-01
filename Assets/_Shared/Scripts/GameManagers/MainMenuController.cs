using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "TestScene";

    // Found automatically (the SettingsMenu prefab) when left empty.
    [SerializeField] private GameSettingsController gameSettings;

    private void Start()
    {
        if (gameSettings == null)
            gameSettings = FindFirstObjectByType<GameSettingsController>(FindObjectsInactive.Include);

        Time.timeScale = 1f;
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
        GameManager.ClearSavedProgress();
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OpenSettings()
    {
        if (gameSettings == null)
        {
            Debug.LogWarning("No SettingsMenu was found in this scene, so Settings cannot open.", this);
            return;
        }
        gameSettings.Open();
    }

    public void CloseSettings()
    {
        if (gameSettings != null) gameSettings.Cancel();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        Debug.Log("Quit Game requested. Quitting only works in a built game.");
#else
        Application.Quit();
#endif
    }
}
