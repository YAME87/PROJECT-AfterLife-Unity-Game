using System.Collections;
using Afterlife.Player;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider))]
public class ForestToDesert : MonoBehaviour
{
    [SerializeField, Min(0f)] private float fadeDuration = 0.8f;
    [SerializeField] private AudioSource forestMusic;
    [Tooltip("The FadeOverlay CanvasGroup of the scene's FadeCanvas prefab.")]
    [SerializeField] private CanvasGroup fadeOverlay;

    [Header("Missing Sample Caution")]
    [Tooltip("Inactive panel shown while the player is held back; its text is set in the UI.")]
    [SerializeField] private GameObject cautionPanel;
    [SerializeField, Min(0.1f)] private float cautionMinimumTime = 0.6f;
    [Tooltip("The player is sent back to the last spot at least this far from the exit.")]
    [SerializeField, Min(1f)] private float safeDistance = 2.5f;

    private bool loading;
    private bool cautionShowing;
    private Collider exitTrigger;
    private Transform player;
    private Vector3 lastSafePosition;
    private bool hasSafePosition;

    private void Start()
    {
        if (fadeOverlay == null || cautionPanel == null)
            Debug.LogError("ForestToDesert needs its Fade Overlay and Caution Panel assigned.", this);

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

        // The locks are always released, even if something below throws.
        try
        {
            if (cautionPanel != null)
                cautionPanel.SetActive(true);

            float elapsed = 0f;
            while (elapsed < cautionMinimumTime || !AnyInputPressed())
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            if (cautionPanel != null)
                cautionPanel.SetActive(false);
            if (hasSafePosition && body != null)
            {
                // A CharacterController ignores direct position changes while enabled.
                body.enabled = false;
                body.transform.position = lastSafePosition;
                body.enabled = true;
            }
        }
        finally
        {
            if (controls != null)
                controls.UnlockControls();
            if (manager != null)
                manager.ReleaseOxygen();
            cautionShowing = false;
        }
    }

    private static bool AnyInputPressed()
    {
        return (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
               (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
    }

    private IEnumerator FadeAndLoad(GameManager manager)
    {
        if (forestMusic == null)
        {
            GameObject musicObject = GameObject.Find("Music");
            if (musicObject != null) forestMusic = musicObject.GetComponent<AudioSource>();
        }

        float startingVolume = forestMusic != null ? forestMusic.volume : 0f;
        if (fadeDuration > 0f)
        {
            for (float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = Mathf.Clamp01(elapsed / fadeDuration);
                SetFade(progress);
                if (forestMusic != null) forestMusic.volume = startingVolume * (1f - progress);
                yield return null;
            }
        }

        SetFade(1f);
        if (forestMusic != null) forestMusic.volume = 0f;
        if (manager.currentState != GameManager.GameState.Playing)
        {
            if (forestMusic != null) forestMusic.volume = startingVolume;
            SetFade(0f);
            loading = false;
            yield break;
        }
        manager.LoadLevel("scene_desert");
    }

    // A missing overlay only loses the fade; it must never stop the player leaving.
    private void SetFade(float alpha)
    {
        if (fadeOverlay != null)
            fadeOverlay.alpha = alpha;
    }
}
