using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Small, temporary prompts during the first forest encounter.
public sealed class ForestTutorialHints : MonoBehaviour
{
    [SerializeField, Min(0.05f)] private float fadeDuration = 0.6f;

    private CanvasGroup movementHint;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name != "scene_forest")
        {
            enabled = false;
            return;
        }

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
            "WASD  MOVE     SHIFT  RUN     SPACE  JUMP\nQ  SCAN MODE     LEFT CLICK  SCAN\nHOLD E  RESOURCE BOOK");
        movementHint.alpha = 1f;
    }

    private void Update()
    {
        GameManager manager = GameManager.Instance;
        if (manager == null || movementHint == null) return;

        bool playing = manager.currentState == GameManager.GameState.Playing;
        bool showMovement = playing && !manager.HasTutorialPlantBeenScanned;
        float step = Time.unscaledDeltaTime / fadeDuration;
        movementHint.alpha = Mathf.MoveTowards(movementHint.alpha, showMovement ? 1f : 0f, step);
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
        rect.sizeDelta = new Vector2(620f, 150f);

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
