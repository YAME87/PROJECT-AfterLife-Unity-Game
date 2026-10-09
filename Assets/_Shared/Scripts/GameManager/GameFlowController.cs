using System.Collections;
using Afterlife.Player;
using Charles.Dialogue;
using Charles.SettingsAudio;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Connects the reusable Charles dialogue/audio prefabs to a gameplay scene.
[DefaultExecutionOrder(100)]
public sealed class GameFlowController : MonoBehaviour
{
    [SerializeField] private DialogueSystem dialogue;
    [SerializeField] private GameAudio gameAudio;
    [SerializeField] private bool playLandingOnStart;
    [SerializeField, Min(0.1f)] private float footstepInterval = 0.48f;

    [Header("Ending (chip detonates, then cut back to the cabin)")]
    [SerializeField] private string cabinSceneName = "StartScene_P";
    [SerializeField, Min(0f)] private float deathHoldTime = 1.5f;
    [SerializeField, Min(0f)] private float endingFadeTime = 1.2f;
    [SerializeField, Min(0f)] private float blackHoldTime = 1f;

    private GameManager gameManager;
    private CharacterController playerController;
    private ScanViewToggle scanView;
    private float nextFootstepTime;
    private bool lastLowOxygen;
    private bool lastAudioPaused;
    private bool endingStarted;

    public static GameFlowController Instance { get; private set; }

    public bool IsDialoguePlaying => dialogue != null && dialogue.IsPlaying;

    // Set by the start scene so the next gameplay scene continues the dialogue.
    private static string pendingStartDialogue;

    public static void QueueStartDialogue(string id)
    {
        pendingStartDialogue = id;
    }

    private void Awake()
    {
        Instance = this;
        if (dialogue == null) dialogue = FindFirstObjectByType<DialogueSystem>();
        if (gameAudio == null) gameAudio = FindFirstObjectByType<GameAudio>();
        playerController = FindFirstObjectByType<CharacterController>();
        scanView = FindFirstObjectByType<ScanViewToggle>();
    }

    private void Start()
    {
        gameManager = GameManager.Instance;
        if (gameManager == null)
        {
            Debug.LogError("GameFlowController requires a GameManager.", this);
            enabled = false;
            return;
        }

        gameManager.MissionSurveyCompleted += OnMissionSurveyCompleted;
        if (dialogue != null)
        {
            dialogue.completed.AddListener(OnDialogueCompleted);
            dialogue.cancelled.AddListener(OnDialogueCancelled);
            dialogue.cueRequested.AddListener(OnDialogueCue);
        }

        if (gameAudio != null) gameAudio.SetWind(true);
        if (playLandingOnStart) PlayDialogue("landing");

        if (!string.IsNullOrEmpty(pendingStartDialogue))
        {
            string id = pendingStartDialogue;
            pendingStartDialogue = null;
            PlayDialogue(id);
        }
    }

    private void Update()
    {
        if (gameManager == null) return;

        if (gameAudio == null) return;

        bool audioPaused = gameManager.currentState != GameManager.GameState.Playing;
        if (audioPaused != lastAudioPaused)
        {
            gameAudio.SetPaused(audioPaused);
            lastAudioPaused = audioPaused;
        }

        if (audioPaused) return;

        bool lowOxygen = !gameManager.IsTutorialOxygenPaused &&
                         gameManager.currentOxygen <= 15f;
        if (lowOxygen != lastLowOxygen)
        {
            gameAudio.SetLowOxygen(lowOxygen);
            lastLowOxygen = lowOxygen;
        }

        if (playerController != null && playerController.isGrounded &&
            playerController.velocity.sqrMagnitude > 0.5f &&
            Time.time >= nextFootstepTime)
        {
            gameAudio.PlayFootstep();
            nextFootstepTime = Time.time + footstepInterval;
        }

        if (scanView != null && scanView.IsScanViewActive &&
            Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            gameAudio.PlayScan();
        }
    }

    public bool PlayDialogue(string id)
    {
        if (gameManager == null || dialogue == null || !gameManager.BeginDialogue())
            return false;

        if (dialogue.Play(id)) return true;
        gameManager.EndDialogue();
        return false;
    }

    public void EnterTornado()
    {
        if (gameAudio != null) gameAudio.SetInsideTornado(true);
        PlayDialogue("tornado");
    }

    public void ExitTornado()
    {
        if (gameAudio != null) gameAudio.SetInsideTornado(false);
    }

    private void OnMissionSurveyCompleted()
    {
        if (dialogue == null || !dialogue.Play("ending"))
        {
            gameManager.CompleteEnding();
        }
    }

    private void OnDialogueCompleted(string id)
    {
        if (id == "ending") StartEnding();
        else gameManager.EndDialogue();
    }

    private void OnDialogueCancelled(string id)
    {
        if (id == "ending") StartEnding();
        else gameManager.EndDialogue();
    }

    private void OnDialogueCue(string cue)
    {
    }

    private void StartEnding()
    {
        if (endingStarted) return;
        endingStarted = true;

        if (!Application.CanStreamedLevelBeLoaded(cabinSceneName))
        {
            Debug.LogWarning("Ending scene is not in the Scene List: " + cabinSceneName, this);
            gameManager.ShowDeathEffect();
            gameManager.CompleteEnding();
            return;
        }

        StartCoroutine(EndingSequence());
    }

    // Time is frozen during the ending, so everything here runs on unscaled time.
    private IEnumerator EndingSequence()
    {
        gameManager.ShowDeathEffect();
        if (gameAudio != null) gameAudio.PlayBoom();
        yield return new WaitForSecondsRealtime(deathHoldTime);

        GameObject canvasObject = new GameObject("Ending Fade", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasGroup));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 600;
        CanvasGroup group = canvasObject.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = true;

        GameObject imageObject = new GameObject("Black Overlay", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.SetParent(canvasObject.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        imageObject.GetComponent<Image>().color = Color.black;

        for (float t = 0f; t < endingFadeTime; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Clamp01(t / endingFadeTime);
            yield return null;
        }
        group.alpha = 1f;
        yield return new WaitForSecondsRealtime(blackHoldTime);

        // The cabin scene plays the next recruit's greeting, then returns to the menu.
        StartSequence.QueueEpilogue();
        GameManager.ClearSavedProgress();
        Time.timeScale = 1f;
        SceneManager.LoadScene(cabinSceneName);
    }

    private void OnDestroy()
    {
        if (gameManager != null)
            gameManager.MissionSurveyCompleted -= OnMissionSurveyCompleted;
        if (dialogue != null)
        {
            dialogue.completed.RemoveListener(OnDialogueCompleted);
            dialogue.cancelled.RemoveListener(OnDialogueCancelled);
            dialogue.cueRequested.RemoveListener(OnDialogueCue);
        }
        if (Instance == this) Instance = null;
    }
}
