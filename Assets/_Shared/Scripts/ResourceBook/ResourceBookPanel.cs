using Afterlife.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Shows every resource on one page while the resource book key (E) is held.
/// It builds its own UI at runtime and is added automatically to any scene
/// that contains a GameManager.
/// </summary>
public sealed class ResourceBookPanel : MonoBehaviour
{
    private const int Columns = 2;
    private const int Rows = 3;
    private const float CellGapX = 40f;
    private const float CellGapY = 24f;
    private const float PictureAspect = 1f;

    private static readonly Color FallbackFrameColour = new Color(0.01f, 0.06f, 0.15f, 0.94f);
    private static readonly Color PlaceholderColour = new Color(0.1f, 0.2f, 0.32f, 1f);
    private static readonly Color AccentColour = new Color(0.45f, 0.85f, 1f, 1f);
    private static readonly Color BodyColour = new Color(0.85f, 0.95f, 1f, 1f);

    private sealed class Slot
    {
        public GameManager.RequiredResource resource;
        public GameObject collectedBox;
    }

    private readonly System.Collections.Generic.List<Slot> slots =
        new System.Collections.Generic.List<Slot>();

    private ResourceBookData data;
    private GameObject root;
    private Canvas canvas;
    private CanvasGroup group;
    private PlayerInputBindings bindings;
    private PlayerControlState controlState;
    private bool isOpen;

    private static bool hooked;

    public bool IsOpen => isOpen;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Hook()
    {
        if (!hooked)
        {
            hooked = true;
            SceneManager.sceneLoaded += (scene, mode) => Ensure();
        }

        Ensure();
    }

    private static void Ensure()
    {
        if (FindFirstObjectByType<GameManager>() == null ||
            FindFirstObjectByType<ResourceBookPanel>() != null)
        {
            return;
        }

        new GameObject("Resource Book", typeof(ResourceBookPanel));
    }

    private void Start()
    {
        data = Resources.Load<ResourceBookData>(ResourceBookData.ResourcePath);
        if (data == null)
        {
            Debug.LogWarning("Resource book data not found at Resources/" +
                             ResourceBookData.ResourcePath, this);
            enabled = false;
            return;
        }

        Build();
        group.alpha = 0f;
        canvas.enabled = false;
    }

    private void Update()
    {
        if (root == null)
        {
            return;
        }

        if (bindings == null)
        {
            bindings = FindFirstObjectByType<PlayerInputBindings>();
        }

        if (controlState == null)
        {
            controlState = FindFirstObjectByType<PlayerControlState>();
        }

        Key key = bindings != null
            ? bindings.GetBinding(PlayerInputAction.ResourceBook)
            : PlayerInputBindings.GetSavedOrDefaultBinding(PlayerInputAction.ResourceBook);
        Keyboard keyboard = Keyboard.current;
        bool pressed = keyboard != null && keyboard[key].wasPressedThisFrame;
        bool held = keyboard != null && keyboard[key].isPressed;

        if (!isOpen)
        {
            if (pressed && CanOpen())
            {
                SetOpen(true);
            }
        }
        else if (!held || !CanOpen())
        {
            SetOpen(false);
        }

        // Unscaled time so the book still fades out if the game pauses.
        float step = Time.unscaledDeltaTime / Mathf.Max(0.01f, data.fadeDuration);
        group.alpha = Mathf.MoveTowards(group.alpha, isOpen ? 1f : 0f, step);
        canvas.enabled = group.alpha > 0f;
    }

    private bool CanOpen()
    {
        if (controlState != null)
        {
            return controlState.CanProcessGameplayInput;
        }

        GameManager manager = GameManager.Instance;
        return Time.timeScale > 0f &&
               (manager == null || manager.currentState == GameManager.GameState.Playing);
    }

    private void SetOpen(bool open)
    {
        isOpen = open;
        if (open)
        {
            RefreshCollected();
        }
    }

    private void RefreshCollected()
    {
        GameManager manager = GameManager.Instance;
        foreach (Slot slot in slots)
        {
            slot.collectedBox.SetActive(manager != null && manager.HasCollected(slot.resource));
        }
    }

    // ---- UI construction -------------------------------------------------

    private void Build()
    {
        root = new GameObject("Resource Book Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(CanvasGroup));
        root.transform.SetParent(transform, false);
        group = root.GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;
        canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 95;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform dim = CreateImage(root.transform, "Dim", new Color(0f, 0f, 0f, 0.35f));
        Stretch(dim);

        RectTransform frame = CreateImage(root.transform, "Frame", Color.white);
        frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0.5f, 0.5f);
        frame.sizeDelta = data.panelSize;
        Image frameImage = frame.GetComponent<Image>();
        if (data.frameSprite != null)
        {
            frameImage.sprite = data.frameSprite;
        }
        else
        {
            frameImage.color = FallbackFrameColour;
        }

        Vector2 content = data.panelSize - data.contentPadding * 2f;
        float cellWidth = (content.x - CellGapX * (Columns - 1)) / Columns;
        float cellHeight = (content.y - CellGapY * (Rows - 1)) / Rows;

        int count = Mathf.Min(data.entries.Length, Columns * Rows);
        for (int index = 0; index < count; index++)
        {
            int column = index % Columns;
            int row = index / Columns;
            Vector2 topLeft = new Vector2(
                data.contentPadding.x + column * (cellWidth + CellGapX),
                -(data.contentPadding.y + row * (cellHeight + CellGapY)));
            BuildCell(frame, data.entries[index], topLeft, cellWidth, cellHeight);
        }
    }

    private void BuildCell(
        RectTransform parent,
        ResourceBookData.Entry entry,
        Vector2 topLeft,
        float cellWidth,
        float cellHeight)
    {
        float pictureWidth = Mathf.Min(cellHeight * PictureAspect, cellWidth * 0.4f);
        float pictureHeight = pictureWidth / PictureAspect;

        // Picture (square), vertically centred in the cell.
        RectTransform picture = CreateImage(parent, entry.title + " Picture", Color.white);
        SetTopLeft(picture, topLeft + new Vector2(0f, -(cellHeight - pictureHeight) * 0.5f),
            pictureWidth, pictureHeight);
        Image pictureImage = picture.GetComponent<Image>();
        if (entry.picture != null)
        {
            pictureImage.sprite = entry.picture;
        }
        else
        {
            pictureImage.color = PlaceholderColour;
            TextMeshProUGUI placeholder = CreateText(picture, "Placeholder", "PICTURE 1:1",
                22f, new Color(1f, 1f, 1f, 0.4f), TextAlignmentOptions.Center, false);
            Stretch(placeholder.rectTransform);
        }

        // "Collected" box laid over the picture.
        RectTransform collected = CreateImage(picture, "Collected Box",
            new Color(0.02f, 0.28f, 0.34f, 0.88f));
        collected.anchorMin = new Vector2(0.15f, 0.36f);
        collected.anchorMax = new Vector2(0.85f, 0.64f);
        collected.offsetMin = collected.offsetMax = Vector2.zero;
        TextMeshProUGUI collectedText = CreateText(collected, "Text", "COLLECTED", 26f,
            AccentColour, TextAlignmentOptions.Center, false);
        collectedText.fontStyle = FontStyles.Bold;
        Stretch(collectedText.rectTransform);
        collected.gameObject.SetActive(false);
        slots.Add(new Slot { resource = entry.resource, collectedBox = collected.gameObject });

        // Text block: title, description.
        float textX = pictureWidth + 18f;
        float textWidth = cellWidth - textX;
        RectTransform text = new GameObject(entry.title + " Text", typeof(RectTransform))
            .GetComponent<RectTransform>();
        text.SetParent(parent, false);
        SetTopLeft(text, topLeft + new Vector2(textX, 0f), textWidth, cellHeight);

        TextMeshProUGUI title = CreateText(text, "Title", entry.title, 28f, AccentColour,
            TextAlignmentOptions.TopLeft, false);
        title.fontStyle = FontStyles.Bold;
        title.rectTransform.anchorMin = new Vector2(0f, 1f);
        title.rectTransform.anchorMax = new Vector2(1f, 1f);
        title.rectTransform.pivot = new Vector2(0.5f, 1f);
        title.rectTransform.anchoredPosition = Vector2.zero;
        title.rectTransform.sizeDelta = new Vector2(0f, 36f);

        TextMeshProUGUI description = CreateText(text, "Description", entry.description, 22f,
            BodyColour, TextAlignmentOptions.TopLeft, true);
        description.rectTransform.anchorMin = Vector2.zero;
        description.rectTransform.anchorMax = Vector2.one;
        description.rectTransform.offsetMin = Vector2.zero;
        description.rectTransform.offsetMax = new Vector2(0f, -42f);
    }

    private static RectTransform CreateImage(Transform parent, string name, Color colour)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer),
            typeof(Image));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.color = colour;
        image.raycastTarget = false;
        return go.GetComponent<RectTransform>();
    }

    private static TextMeshProUGUI CreateText(
        Transform parent,
        string name,
        string content,
        float size,
        Color colour,
        TextAlignmentOptions alignment,
        bool autoSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = size;
        text.color = colour;
        text.alignment = alignment;
        text.raycastTarget = false;
        text.enableWordWrapping = true;
        text.overflowMode = TextOverflowModes.Ellipsis;
        if (autoSize)
        {
            text.enableAutoSizing = true;
            text.fontSizeMin = 14f;
            text.fontSizeMax = size;
        }

        return text;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetTopLeft(RectTransform rect, Vector2 position, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(width, height);
    }
}
