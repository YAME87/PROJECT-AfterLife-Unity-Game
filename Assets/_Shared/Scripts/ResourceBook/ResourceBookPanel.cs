using System;
using Afterlife.Player;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Shows every resource on one page while the resource book key (E) is held.
/// The layout lives in the scene's ResourceBook UI; this fills each ResourceBookEntry
/// under it from ResourceBookData and marks the ones already collected.
/// </summary>
public sealed class ResourceBookPanel : MonoBehaviour
{
    [SerializeField] private ResourceBookData data;
    [SerializeField] private Canvas canvas;
    [SerializeField] private CanvasGroup group;

    private ResourceBookEntry[] entries;
    private PlayerInputBindings bindings;
    private PlayerControlState controlState;
    private bool isOpen;

    public bool IsOpen => isOpen;

    private void Start()
    {
        if (data == null || canvas == null || group == null)
        {
            Debug.LogError("ResourceBookPanel needs its Data, Canvas and Group assigned.", this);
            enabled = false;
            return;
        }

        entries = GetComponentsInChildren<ResourceBookEntry>(true);
        foreach (ResourceBookEntry view in entries)
        {
            ResourceBookData.Entry entry = Array.Find(data.entries, e => e.resource == view.Resource);
            if (entry != null) view.Fill(entry);
        }

        group.alpha = 0f;
        canvas.enabled = false;
    }

    private void Update()
    {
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
        foreach (ResourceBookEntry view in entries)
        {
            view.SetCollected(manager != null && manager.HasCollected(view.Resource));
        }
    }
}
