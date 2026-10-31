using Afterlife.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// The forest's only teaching: how to check what to collect (resource book), how to
// put on the scanning goggles and how to scan. Movement, run and jump are left for players to find
// themselves. Each prompt stays until the player has done what it asks.
public sealed class ForestTutorialHints : MonoBehaviour
{
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField, Min(0.05f)] private float fadeDuration = 0.6f;
    [Tooltip("Seconds of play before the first prompt appears.")]
    [SerializeField, Min(0f)] private float startDelay = 2f;

    private PlayerInputBindings bindings;
    private ScanViewToggle scanView;
    private ResourceBookPanel resourceBook;

    private bool bookOpened;
    private bool scanOpened;
    private float playingTime;
    private string shownMessage;

    private void Start()
    {
        if (panel == null || label == null)
        {
            Debug.LogError("ForestTutorialHints needs its Panel and Label assigned.", this);
            enabled = false;
            return;
        }

        panel.alpha = 0f;

        // A retry continues the run, so the player has already been taught.
        if (GameManager.Instance != null && GameManager.Instance.HasCarriedProgress)
            enabled = false;
    }

    private void Update()
    {
        GameManager manager = GameManager.Instance;
        if (manager == null || panel == null) return;

        bool playing = manager.currentState == GameManager.GameState.Playing;
        if (playing) playingTime += Time.unscaledDeltaTime;

        FindReferences();
        if (resourceBook != null && resourceBook.IsOpen) bookOpened = true;
        if (scanView != null && scanView.IsScanViewActive) scanOpened = true;

        string message = playing && playingTime >= startDelay ? ChooseMessage(manager) : null;

        // Fade out, swap the words while invisible, then fade the new prompt in.
        float step = Time.unscaledDeltaTime / fadeDuration;
        if (message != shownMessage)
        {
            panel.alpha = Mathf.MoveTowards(panel.alpha, 0f, step);
            if (panel.alpha <= 0.01f)
            {
                shownMessage = message;
                label.text = message ?? string.Empty;
            }
        }
        else
        {
            panel.alpha = Mathf.MoveTowards(panel.alpha, message != null ? 1f : 0f, step);
        }
    }

    private string ChooseMessage(GameManager manager)
    {
        // The book covers the screen while it is held, so no prompt behind it.
        if (resourceBook != null && resourceBook.IsOpen) return null;

        if (!bookOpened)
            return Prompt("Hold \"" + KeyLabel(PlayerInputAction.ResourceBook) + "\"",
                "check what resource you need to collect.");

        if (!scanOpened || (!scanView.IsScanViewActive && !manager.HasTutorialPlantBeenScanned))
            return Prompt("Press \"" + KeyLabel(PlayerInputAction.ScanView) + "\"",
                "open your scanning goggles");

        if (!manager.HasTutorialPlantBeenScanned)
            return Prompt("Left Click", "scan what you are looking at");

        return null;
    }

    // The key is large and bold; the explanation sits on the line below at normal size.
    private static string Prompt(string keys, string detail = "")
    {
        string title = "<size=40><b>" + keys + "</b></size>";
        return detail.Length > 0 ? title + "\n" + detail : title;
    }

    private string KeyLabel(PlayerInputAction action)
    {
        Key key = bindings != null
            ? bindings.GetBinding(action)
            : PlayerInputBindings.GetSavedOrDefaultBinding(action);
        return key.ToString().Replace("Digit", "").ToUpperInvariant();
    }

    private void FindReferences()
    {
        if (bindings == null) bindings = FindFirstObjectByType<PlayerInputBindings>();
        if (scanView == null) scanView = FindFirstObjectByType<ScanViewToggle>();
        if (resourceBook == null) resourceBook = FindFirstObjectByType<ResourceBookPanel>();
    }
}
