using System;
using Afterlife.Player;
using Charles.Dialogue;
using Charles.SettingsAudio;
using UnityEngine;
using UnityEngine.UI;

// Applies Charles's settings draft to real audio sources and persists it for WebGL.
public sealed class GameSettingsController : MonoBehaviour
{
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private GameAudio gameAudio;
    [SerializeField] private DialogueSystem dialogue;
    [SerializeField] private AudioSource[] musicSources;

    private const string Prefix = "afterlife.settings.";
    private SettingsDraft current;
    private PlayerSettingsMenuBridge playerSettingsBridge;

    public bool IsOpen => settingsPanel != null && settingsPanel.presentation != null &&
                          settingsPanel.presentation.activeSelf;

    public event Action Closed;

    private void Awake()
    {
        if (settingsPanel == null) settingsPanel = FindFirstObjectByType<SettingsPanel>();
        if (gameAudio == null) gameAudio = FindFirstObjectByType<GameAudio>();
        if (dialogue == null) dialogue = FindFirstObjectByType<DialogueSystem>();

        playerSettingsBridge = GetComponent<PlayerSettingsMenuBridge>();
        if (playerSettingsBridge == null)
            playerSettingsBridge = gameObject.AddComponent<PlayerSettingsMenuBridge>();
        playerSettingsBridge.Initialize(settingsPanel);

        current = new SettingsDraft
        {
            masterVolume = PlayerPrefs.GetFloat(Prefix + "master", 0.8f),
            musicVolume = PlayerPrefs.GetFloat(Prefix + "music", 0.6f),
            effectsVolume = PlayerPrefs.GetFloat(Prefix + "effects", 0.8f),
            dialogueVolume = PlayerPrefs.GetFloat(Prefix + "dialogue", 0.8f),
            language = "English"
        };
        Apply(current);
    }

    private void OnEnable()
    {
        if (settingsPanel == null) return;
        settingsPanel.ConfirmRequested.AddListener(OnConfirmed);
        settingsPanel.CancelRequested.AddListener(OnCancelled);
    }

    private void Start()
    {
        EnsureFullScreenBackground();
        if (settingsPanel != null && settingsPanel.presentation != null)
            settingsPanel.presentation.SetActive(false);
    }

    private void EnsureFullScreenBackground()
    {
        if (settingsPanel == null || settingsPanel.display == null) return;
        RectTransform canvas = settingsPanel.display.transform.parent as RectTransform;
        if (canvas == null || canvas.Find("Full Screen Green Background") != null) return;

        GameObject backdrop = new GameObject("Full Screen Green Background",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform rect = backdrop.GetComponent<RectTransform>();
        rect.SetParent(canvas, false);
        rect.SetAsFirstSibling();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = backdrop.GetComponent<Image>();
        image.color = new Color(0.13333334f, 0.65882355f, 0.23529412f, 1f);
        image.raycastTarget = false;
    }

    private void OnDisable()
    {
        if (settingsPanel == null) return;
        settingsPanel.ConfirmRequested.RemoveListener(OnConfirmed);
        settingsPanel.CancelRequested.RemoveListener(OnCancelled);
    }

    public void Open()
    {
        if (settingsPanel == null)
        {
            Debug.LogWarning("No Charles SettingsPanel is assigned.", this);
            return;
        }

        settingsPanel.SetDraft(current);
        settingsPanel.Open();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Cancel()
    {
        if (settingsPanel != null) settingsPanel.Cancel();
    }

    private void OnConfirmed(SettingsDraft draft)
    {
        current = draft.Copy();
        Apply(current);
        PlayerPrefs.SetFloat(Prefix + "master", current.masterVolume);
        PlayerPrefs.SetFloat(Prefix + "music", current.musicVolume);
        PlayerPrefs.SetFloat(Prefix + "effects", current.effectsVolume);
        PlayerPrefs.SetFloat(Prefix + "dialogue", current.dialogueVolume);
        PlayerPrefs.Save();
        Closed?.Invoke();
    }

    private void OnCancelled()
    {
        Closed?.Invoke();
    }

    private void Apply(SettingsDraft draft)
    {
        AudioListener.volume = Mathf.Clamp01(draft.masterVolume);
        if (gameAudio != null)
        {
            SetSourceVolume(gameAudio.windSource, draft.effectsVolume);
            SetSourceVolume(gameAudio.tornadoSource, draft.effectsVolume);
            SetSourceVolume(gameAudio.warningSource, draft.effectsVolume);
            SetSourceVolume(gameAudio.effectsSource, draft.effectsVolume);
        }

        if (dialogue != null)
            SetSourceVolume(dialogue.voiceSource, draft.dialogueVolume);

        if (musicSources != null)
            foreach (AudioSource source in musicSources)
                SetSourceVolume(source, draft.musicVolume);
    }

    private static void SetSourceVolume(AudioSource source, float value)
    {
        if (source != null) source.volume = Mathf.Clamp01(value);
    }
}
