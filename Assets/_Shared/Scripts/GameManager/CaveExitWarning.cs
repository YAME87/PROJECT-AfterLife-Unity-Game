using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Warns the player, as they approach the forest's cave exit, that the way into
// the desert is one-way. Adds itself next to ForestToDesert at scene load, so
// no scene wiring is needed; it can also be added to that object by hand.
[RequireComponent(typeof(ForestToDesert))]
public sealed class CaveExitWarning : MonoBehaviour
{
    [SerializeField, Min(1f)] private float showDistance = 15f;
    [SerializeField, Min(0.05f)] private float fadeDuration = 0.5f;
    [SerializeField, TextArea(2, 3)] private string message =
        "THE CAVE LEADS TO THE DESERT\nThere is no way back. Collect any remaining forest samples first.";

    private Collider trigger;
    private Transform player;
    private CanvasGroup group;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AttachToForestExit()
    {
        if (SceneManager.GetActiveScene().name != "scene_forest")
            return;

        foreach (ForestToDesert exit in FindObjectsByType<ForestToDesert>(FindObjectsSortMode.None))
        {
            if (exit.GetComponent<CaveExitWarning>() == null)
                exit.gameObject.AddComponent<CaveExitWarning>();
        }
    }

    private void Start()
    {
        trigger = GetComponent<Collider>();
        PlayerOxygenConsumption oxygen = FindFirstObjectByType<PlayerOxygenConsumption>();
        if (oxygen != null)
            player = oxygen.transform;

        group = BuildHint();
    }

    private void Update()
    {
        if (group == null || player == null || trigger == null)
            return;

        GameManager manager = GameManager.Instance;
        bool playing = manager != null && manager.currentState == GameManager.GameState.Playing;
        float sqrDistance = trigger.bounds.SqrDistance(player.position);
        bool near = playing && sqrDistance <= showDistance * showDistance;

        group.alpha = Mathf.MoveTowards(group.alpha, near ? 1f : 0f,
            Time.unscaledDeltaTime / fadeDuration);
    }

    private CanvasGroup BuildHint()
    {
        GameObject canvasObject = new GameObject("Cave Exit Warning", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        CanvasGroup canvasGroup = canvasObject.GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        GameObject panel = new GameObject("Panel", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.SetParent(canvasObject.transform, false);
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -140f);
        rect.sizeDelta = new Vector2(820f, 110f);
        Image background = panel.GetComponent<Image>();
        background.color = new Color(0.01f, 0.04f, 0.025f, 0.78f);
        background.raycastTarget = false;

        GameObject label = new GameObject("Text", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.SetParent(rect, false);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(20f, 10f);
        labelRect.offsetMax = new Vector2(-20f, -10f);
        TextMeshProUGUI text = label.GetComponent<TextMeshProUGUI>();
        text.text = message;
        text.fontSize = 26f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(0.85f, 1f, 0.9f, 1f);
        text.raycastTarget = false;

        return canvasGroup;
    }

    private void OnDestroy()
    {
        if (group != null)
            Destroy(group.gameObject);
    }
}
