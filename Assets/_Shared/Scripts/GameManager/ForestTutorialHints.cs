using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Small, temporary prompts during the first forest encounter.
public sealed class ForestTutorialHints : MonoBehaviour
{
    [SerializeField] private DialogueTrigger firstBody;
    [SerializeField, Min(1f)] private float bodyPromptDistance = 5f;
    [SerializeField, Min(0.05f)] private float fadeDuration = 0.6f;

    private Transform player;
    private CanvasGroup movementHint;
    private CanvasGroup bodyHint;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name != "scene_forest")
        {
            enabled = false;
            return;
        }

        PlayerOxygenConsumption oxygen = FindFirstObjectByType<PlayerOxygenConsumption>();
        if (oxygen != null) player = oxygen.transform;

        GameObject canvasObject = new GameObject("Forest Tutorial Hints", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        movementHint = CreateHint(canvasObject.transform, "Movement and scanning",
            "WASD  MOVE     SHIFT  RUN     SPACE  JUMP\nQ  SCAN MODE     LEFT CLICK  SCAN");
        bodyHint = CreateHint(canvasObject.transform, "First interaction",
            "BODY FOUND\nMove closer and press F to interact");
        movementHint.alpha = 1f;
        bodyHint.alpha = 0f;
    }

    private void Update()
    {
        GameManager manager = GameManager.Instance;
        if (manager == null || movementHint == null || bodyHint == null) return;

        bool playing = manager.currentState == GameManager.GameState.Playing;
        bool nearBody = playing && player != null && firstBody != null &&
                        !firstBody.HasActivated &&
                        Vector3.Distance(player.position, firstBody.transform.position) <= bodyPromptDistance;
        bool showMovement = playing && !nearBody && !manager.HasTutorialPlantBeenScanned;
        float step = Time.unscaledDeltaTime / fadeDuration;
        movementHint.alpha = Mathf.MoveTowards(movementHint.alpha, showMovement ? 1f : 0f, step);
        bodyHint.alpha = Mathf.MoveTowards(bodyHint.alpha, nearBody ? 1f : 0f, step);
    }

    private static CanvasGroup CreateHint(Transform parent, string name, string message)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer),
            typeof(Image), typeof(CanvasGroup));
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(28f, -100f);
        rect.sizeDelta = new Vector2(620f, 105f);

        Image background = panel.GetComponent<Image>();
        background.color = new Color(0.01f, 0.04f, 0.025f, 0.78f);
        background.raycastTarget = false;
        CanvasGroup group = panel.GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;

        GameObject label = new GameObject("Text", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.SetParent(rect, false);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(16f, 10f);
        labelRect.offsetMax = new Vector2(-16f, -10f);
        TextMeshProUGUI text = label.GetComponent<TextMeshProUGUI>();
        text.text = message;
        text.fontSize = 26f;
        text.color = new Color(0.55f, 1f, 0.72f);
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.enableWordWrapping = false;
        text.raycastTarget = false;
        return group;
    }
}
