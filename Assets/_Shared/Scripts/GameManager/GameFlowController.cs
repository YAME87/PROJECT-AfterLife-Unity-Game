using Afterlife.Player;
using Charles.Dialogue;
using Charles.SettingsAudio;
using UnityEngine;
using UnityEngine.InputSystem;

// Connects the reusable Charles dialogue/audio prefabs to a gameplay scene.
[DefaultExecutionOrder(100)]
public sealed class GameFlowController : MonoBehaviour
{
    [SerializeField] private DialogueSystem dialogue;
    [SerializeField] private GameAudio gameAudio;
    [SerializeField] private bool playLandingOnStart;
    [SerializeField] private bool advanceToDesertAfterForestSurvey;
    [SerializeField, Min(0.1f)] private float footstepInterval = 0.48f;

    private GameManager gameManager;
    private CharacterController playerController;
    private ScanViewToggle scanView;
    private float nextFootstepTime;
    private bool lastLowOxygen;
    private bool lastAudioPaused;
    private bool levelAdvanceStarted;

    public static GameFlowController Instance { get; private set; }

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

        // Milestone 1 route: the cave exit can replace this handoff once placed.
        if (advanceToDesertAfterForestSurvey && !levelAdvanceStarted &&
            !gameManager.IsTutorialOxygenPaused &&
            gameManager.currentState == GameManager.GameState.Playing &&
            gameManager.requiredRareResourceAmount > 0 &&
            gameManager.currentRareResourceCount >= gameManager.requiredRareResourceAmount)
        {
            levelAdvanceStarted = true;
            gameManager.LoadLevel("scene_desert");
            return;
        }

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
        if (id == "ending") gameManager.CompleteEnding();
        else gameManager.EndDialogue();
    }

    private void OnDialogueCancelled(string id)
    {
        if (id == "ending") gameManager.CompleteEnding();
        else gameManager.EndDialogue();
    }

    private void OnDialogueCue(string cue)
    {
        if (cue == "ending.blood")
        {
            gameManager.ShowDeathEffect();
            if (gameAudio != null) gameAudio.PlayBoom();
        }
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
