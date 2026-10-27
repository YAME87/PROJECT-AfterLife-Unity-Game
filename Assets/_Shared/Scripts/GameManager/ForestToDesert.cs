using System.Collections;
using Afterlife.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(BoxCollider))]
public class ForestToDesert : MonoBehaviour
{
    private static readonly Color CautionColour = new Color(1f, 0.84f, 0.1f, 1f);

    [SerializeField, Min(0f)] private float fadeDuration = 0.8f;
    [SerializeField] private AudioSource forestMusic;

    [Header("Missing Sample Caution")]
    [SerializeField, Min(0.1f)] private float cautionMinimumTime = 0.6f;
    [Tooltip("The player is sent back to the last spot at least this far from the exit.")]
    [SerializeField, Min(1f)] private float safeDistance = 2.5f;
    [SerializeField, TextArea(2, 4)] private string cautionMessage =
        "There is no way back from the cave.\nYou have not collected every sample in the forest.\nHold E to check the resource book before you leave.";

    private bool loading;
    private bool cautionShowing;
    private Collider exitTrigger;
    private Transform player;
    private Vector3 lastSafePosition;
    private bool hasSafePosition;

    private void Start()
    {
        exitTrigger = GetComponent<Collider>();
        PlayerOxygenConsumption oxygen = FindFirstObjectByType<PlayerOxygenConsumption>();
        if (oxygen != null)
            player = oxygen.transform;
    }

    private void Update()
    {
        if (player == null || exitTrigger == null || loading || cautionShowing)
            return;

        if (exitTrigger.bounds.SqrDistance(player.position) >= safeDistance * safeDistance)
        {
            lastSafePosition = player.position;
            hasSafePosition = true;
        }
    }

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (loading || cautionShowing || other.GetComponentInParent<PlayerOxygenConsumption>() == null)
            return;

        GameManager manager = GameManager.Instance;
        if (manager == null || manager.currentState != GameManager.GameState.Playing)
            return;

        if (HasMissingForestSamples(manager))
        {
            StartCoroutine(ShowCaution(other.GetComponentInParent<CharacterController>()));
            return;
        }

        loading = true;
        StartCoroutine(FadeAndLoad(manager));
    }

    // The desert is one-way, so every named sample placed in the forest must be in hand.
    private static bool HasMissingForestSamples(GameManager manager)
    {
        foreach (ResourceCollectible collectible in FindObjectsByType<ResourceCollectible>(FindObjectsSortMode.None))
        {
            GameManager.RequiredResource resource = collectible.RequiredResource;
            if (resource != GameManager.RequiredResource.None && !manager.HasCollected(resource))
                return true;
        }

        return false;
    }

    private IEnumerator ShowCaution(CharacterController body)
    {
        cautionShowing = true;
        PlayerControlState controls = FindFirstObjectByType<PlayerControlState>();
        if (controls != null)
            controls.LockControls();
        GameManager manager = GameManager.Instance;
        if (manager != null)
            manager.HoldOxygen();
        ScanViewToggle scanView = FindFirstObjectByType<ScanViewToggle>();
        if (scanView != null)
            scanView.SetScanView(false);

        GameObject canvasObject = BuildCaution();
        float elapsed = 0f;
        while (elapsed < cautionMinimumTime || !AnyInputPressed())
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        Destroy(canvasObject);
        if (hasSafePosition && body != null)
        {
            // A CharacterController ignores direct position changes while enabled.
            body.enabled = false;
            body.transform.position = lastSafePosition;
            body.enabled = true;
        }

        if (controls != null)
            controls.UnlockControls();
        if (manager != null)
            manager.ReleaseOxygen();
        cautionShowing = false;
    }

    private static bool AnyInputPressed()
    {
        return (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
               (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
    }

    private GameObject BuildCaution()
    {
        GameObject canvasObject = new GameObject("Cave Exit Caution", typeof(RectTransform),
            typeof(Canvas));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 400;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform border = CreateCentredImage(canvasObject.transform, "Border",
            CautionColour, new Vector2(924f, 344f));
        CreateCentredImage(border, "Panel", new Color(0.06f, 0.05f, 0.01f, 0.92f),
            new Vector2(912f, 332f));

        GameObject label = new GameObject("Text", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.SetParent(border, false);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(30f, 20f);
        labelRect.offsetMax = new Vector2(-30f, -20f);
        TextMeshProUGUI text = label.GetComponent<TextMeshProUGUI>();
        text.text = "<size=52><b>CAUTION</b></size>\n" + cautionMessage +
                    "\n<size=22>Press any key to continue</size>";
        text.fontSize = 28f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = CautionColour;
        text.raycastTarget = false;

        return canvasObject;
    }

    private static RectTransform CreateCentredImage(Transform parent, string name, Color colour, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer),
            typeof(Image));
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
        Image image = go.GetComponent<Image>();
        image.color = colour;
        image.raycastTarget = false;
        return rect;
    }

    private IEnumerator FadeAndLoad(GameManager manager)
    {
        if (forestMusic == null)
        {
            GameObject musicObject = GameObject.Find("Music");
            if (musicObject != null) forestMusic = musicObject.GetComponent<AudioSource>();
        }

        GameObject canvasObject = new GameObject("Cave Transition Fade", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasGroup));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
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
        Image image = imageObject.GetComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = true;

        float startingVolume = forestMusic != null ? forestMusic.volume : 0f;
        if (fadeDuration > 0f)
        {
            for (float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = Mathf.Clamp01(elapsed / fadeDuration);
                group.alpha = progress;
                if (forestMusic != null) forestMusic.volume = startingVolume * (1f - progress);
                yield return null;
            }
        }

        group.alpha = 1f;
        if (forestMusic != null) forestMusic.volume = 0f;
        if (manager.currentState != GameManager.GameState.Playing)
        {
            if (forestMusic != null) forestMusic.volume = startingVolume;
            Destroy(canvasObject);
            loading = false;
            yield break;
        }
        manager.LoadLevel("scene_desert");
    }
}
