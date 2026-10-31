using System;
using Afterlife.Player;
using Charles.Dialogue;
using Charles.SettingsAudio;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Serialization;
using UnityEngine.UI;

// The Configure screen. All layout lives in the scene; this only reads the
// Slider / Button references it is given, so the screen can be restyled freely.
public sealed class GameSettingsController : MonoBehaviour
{
    [Serializable]
    public class SliderRow
    {
        public Slider slider;
        public TMP_Text valueLabel;
    }

    [Serializable]
    public class KeyRow
    {
        public PlayerInputAction action;
        public Button button;
        public TMP_Text label;
    }

    [Header("Screen (keep this script OFF this object)")]
    [SerializeField] private GameObject root;

    [Header("Audio Sliders (0 - 1)")]
    [SerializeField] private SliderRow masterVolume;
    [SerializeField] private SliderRow musicVolume;
    [SerializeField] private SliderRow effectsVolume;
    [SerializeField] private SliderRow dialogueVolume;

    [Header("Player Sliders")]
    [SerializeField] private SliderRow fieldOfView;
    [SerializeField] private SliderRow mouseSensitivity;

    [Header("Key Rebinding")]
    [SerializeField] private KeyRow[] keys;

    [Header("Buttons")]
    [SerializeField] private Button applyButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Button resetButton;

    [Header("Audio Targets (found automatically if empty)")]
    [SerializeField] private GameAudio gameAudio;
    [FormerlySerializedAs("dialogue")]
    [SerializeField] private DialogueSystem dialogueSystem;
    [SerializeField] private AudioSource[] musicSources;

    private const string Prefix = "afterlife.settings.";
    private const float DefaultMusicLevel = 0.6f;
    private const float DefaultEffectsLevel = 0.8f;
    private const float MinimumFieldOfView = 30f;
    private const float MaximumFieldOfView = 90f;
    private const float MinimumSensitivity = 0.02f;
    private const float MaximumSensitivity = 0.20f;

    private static int escapeConsumedFrame = -1;

    private PlayerInputAction? listeningAction;
    private readonly System.Collections.Generic.Dictionary<PlayerInputAction, Key> pendingKeys =
        new System.Collections.Generic.Dictionary<PlayerInputAction, Key>();
    private readonly System.Collections.Generic.Dictionary<AudioSource, float> mixVolumes =
        new System.Collections.Generic.Dictionary<AudioSource, float>();

    public static bool EscapeConsumedThisFrame => escapeConsumedFrame == Time.frameCount;

    public bool IsOpen => root != null && root.activeSelf;

    public event Action Closed;

    private void Awake()
    {
        if (gameAudio == null) gameAudio = FindFirstObjectByType<GameAudio>();
        if (dialogueSystem == null) dialogueSystem = FindFirstObjectByType<DialogueSystem>();
        if (musicSources == null || musicSources.Length == 0) musicSources = FindMusicSources();

        Configure(fieldOfView, MinimumFieldOfView, MaximumFieldOfView, true);
        Configure(mouseSensitivity, MinimumSensitivity, MaximumSensitivity, false);
        foreach (SliderRow row in AllRows())
        {
            if (row.slider != null)
                row.slider.onValueChanged.AddListener(_ => RefreshLabels());
        }

        if (applyButton != null) applyButton.onClick.AddListener(Apply);
        if (cancelButton != null) cancelButton.onClick.AddListener(Cancel);
        if (resetButton != null) resetButton.onClick.AddListener(ResetToDefaults);

        if (keys != null)
        {
            foreach (KeyRow row in keys)
            {
                if (row.button == null) continue;
                KeyRow captured = row;
                row.button.onClick.AddListener(() => BeginRebind(captured.action));
            }
        }

        ApplyAudio(SavedVolume("master", 0.8f), SavedVolume("music", 0.6f),
                   SavedVolume("effects", 0.8f), SavedVolume("dialogue", 0.8f));
    }

    private void Start()
    {
        if (root != null) root.SetActive(false);
    }

    private void Update()
    {
        if (IsOpen && listeningAction.HasValue)
            ReadRebindKey();
    }

    public void Open()
    {
        if (root == null)
        {
            Debug.LogWarning("GameSettingsController has no Root assigned.", this);
            return;
        }

        LoadSavedValues();
        root.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Apply()
    {
        PlayerPrefs.SetFloat(Prefix + "master", Value(masterVolume, 0.8f));
        PlayerPrefs.SetFloat(Prefix + "music", Value(musicVolume, 0.6f));
        PlayerPrefs.SetFloat(Prefix + "effects", Value(effectsVolume, 0.8f));
        PlayerPrefs.SetFloat(Prefix + "dialogue", Value(dialogueVolume, 0.8f));
        ApplyAudio(Value(masterVolume, 0.8f), Value(musicVolume, 0.6f),
                   Value(effectsVolume, 0.8f), Value(dialogueVolume, 0.8f));

        float fov = Value(fieldOfView, PlayerSettingsAdapter.FallbackNormalFieldOfView);
        float sensitivity = Value(mouseSensitivity, PlayerSettingsAdapter.FallbackMouseSensitivity);
        PlayerSettingsAdapter adapter = FindFirstObjectByType<PlayerSettingsAdapter>();
        if (adapter != null)
        {
            adapter.SetNormalFieldOfView(fov);
            adapter.SetMouseSensitivity(sensitivity);
        }
        else
        {
            PlayerPrefs.SetFloat(PlayerSettingsAdapter.NormalFovPreference, fov);
            PlayerPrefs.SetFloat(PlayerSettingsAdapter.SensitivityPreference, sensitivity);
        }

        PlayerInputBindings bindings = FindFirstObjectByType<PlayerInputBindings>();
        foreach (var pair in pendingKeys)
        {
            if (bindings != null)
                bindings.SetBinding(pair.Key, pair.Value);
            else
                PlayerPrefs.SetInt(PlayerInputBindings.GetPreferenceKey(pair.Key), (int)pair.Value);
        }

        PlayerPrefs.Save();
        Close();
    }

    public void Cancel()
    {
        Close();
    }

    // Puts defaults on screen only; the player still has to press Apply.
    public void ResetToDefaults()
    {
        Set(masterVolume, 0.8f);
        Set(musicVolume, 0.6f);
        Set(effectsVolume, 0.8f);
        Set(dialogueVolume, 0.8f);
        Set(fieldOfView, PlayerSettingsAdapter.FallbackNormalFieldOfView);
        Set(mouseSensitivity, PlayerSettingsAdapter.FallbackMouseSensitivity);

        if (keys != null)
            foreach (KeyRow row in keys)
                pendingKeys[row.action] = PlayerInputBindings.GetDefaultBinding(row.action);

        listeningAction = null;
        RefreshLabels();
    }

    private void Close()
    {
        listeningAction = null;
        if (root != null) root.SetActive(false);
        Closed?.Invoke();
    }

    private void LoadSavedValues()
    {
        Set(masterVolume, SavedVolume("master", 0.8f));
        Set(musicVolume, SavedVolume("music", 0.6f));
        Set(effectsVolume, SavedVolume("effects", 0.8f));
        Set(dialogueVolume, SavedVolume("dialogue", 0.8f));

        PlayerSettingsAdapter adapter = FindFirstObjectByType<PlayerSettingsAdapter>();
        Set(fieldOfView, adapter != null
            ? adapter.NormalFieldOfView
            : PlayerPrefs.GetFloat(PlayerSettingsAdapter.NormalFovPreference,
                                   PlayerSettingsAdapter.FallbackNormalFieldOfView));
        Set(mouseSensitivity, adapter != null
            ? adapter.MouseSensitivity
            : PlayerPrefs.GetFloat(PlayerSettingsAdapter.SensitivityPreference,
                                   PlayerSettingsAdapter.FallbackMouseSensitivity));

        PlayerInputBindings bindings = FindFirstObjectByType<PlayerInputBindings>();
        pendingKeys.Clear();
        if (keys != null)
        {
            foreach (KeyRow row in keys)
            {
                pendingKeys[row.action] = bindings != null
                    ? bindings.GetBinding(row.action)
                    : PlayerInputBindings.GetSavedOrDefaultBinding(row.action);
            }
        }

        listeningAction = null;
        RefreshLabels();
    }

    private void RefreshLabels()
    {
        SetText(masterVolume, Percent(masterVolume));
        SetText(musicVolume, Percent(musicVolume));
        SetText(effectsVolume, Percent(effectsVolume));
        SetText(dialogueVolume, Percent(dialogueVolume));
        SetText(fieldOfView, Mathf.RoundToInt(Value(fieldOfView, 0f)) + " deg");
        SetText(mouseSensitivity, Value(mouseSensitivity, 0f).ToString("0.00"));

        if (keys == null) return;
        foreach (KeyRow row in keys)
        {
            TMP_Text text = KeyLabel(row);
            if (text == null || !pendingKeys.TryGetValue(row.action, out Key key)) continue;
            text.text = listeningAction == row.action ? "Press key..." : FormatKey(key);
        }
    }

    private void BeginRebind(PlayerInputAction action)
    {
        listeningAction = action;
        RefreshLabels();
    }

    private void ReadRebindKey()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        foreach (KeyControl control in keyboard.allKeys)
        {
            if (!control.wasPressedThisFrame) continue;

            Key key = control.keyCode;
            if (key == Key.Escape)
            {
                // Esc only cancels the rebind, it must not also close the screen.
                escapeConsumedFrame = Time.frameCount;
                listeningAction = null;
            }
            else if (PlayerInputBindings.IsValidBinding(key))
            {
                SetPendingKey(listeningAction.Value, key);
            }
            RefreshLabels();
            return;
        }
    }

    // A key already used by another action is swapped, so no action ends up unbound.
    private void SetPendingKey(PlayerInputAction action, Key newKey)
    {
        Key previous = pendingKeys[action];
        foreach (KeyRow row in keys)
        {
            if (row.action != action && pendingKeys[row.action] == newKey)
            {
                pendingKeys[row.action] = previous;
                break;
            }
        }
        pendingKeys[action] = newKey;
        listeningAction = null;
    }

    private void ApplyAudio(float master, float music, float effects, float dialogueLevel)
    {
        AudioListener.volume = Mathf.Clamp01(master);
        if (gameAudio != null)
        {
            SetMixedVolume(gameAudio.windSource, effects, DefaultEffectsLevel);
            SetMixedVolume(gameAudio.tornadoSource, effects, DefaultEffectsLevel);
            SetMixedVolume(gameAudio.warningSource, effects, DefaultEffectsLevel);
            SetMixedVolume(gameAudio.criticalSource, effects, DefaultEffectsLevel);
            SetMixedVolume(gameAudio.effectsSource, effects, DefaultEffectsLevel);
        }

        if (dialogueSystem != null)
            SetSourceVolume(dialogueSystem.voiceSource, dialogueLevel);

        if (musicSources != null)
            foreach (AudioSource source in musicSources)
                SetMixedVolume(source, music, DefaultMusicLevel);
    }

    // A source's Inspector volume is its loudness at the default slider position,
    // so the mix is set per source and the slider scales it from there.
    private void SetMixedVolume(AudioSource source, float level, float defaultLevel)
    {
        if (source == null) return;

        if (!mixVolumes.TryGetValue(source, out float mixVolume))
        {
            mixVolume = source.volume;
            mixVolumes[source] = mixVolume;
        }

        source.volume = Mathf.Clamp01(mixVolume * level / defaultLevel);
    }

    // Scene music lives on an object called "Music" (same convention ForestToDesert uses).
    private static AudioSource[] FindMusicSources()
    {
        GameObject music = GameObject.Find("Music");
        AudioSource source = music != null ? music.GetComponent<AudioSource>() : null;
        return source != null ? new[] { source } : new AudioSource[0];
    }

    private static float SavedVolume(string key, float fallback) =>
        PlayerPrefs.GetFloat(Prefix + key, fallback);

    private static void SetSourceVolume(AudioSource source, float value)
    {
        if (source != null) source.volume = Mathf.Clamp01(value);
    }

    private SliderRow[] AllRows() =>
        new[] { masterVolume, musicVolume, effectsVolume, dialogueVolume, fieldOfView, mouseSensitivity };

    private static void Configure(SliderRow row, float min, float max, bool wholeNumbers)
    {
        if (row == null || row.slider == null) return;
        row.slider.minValue = min;
        row.slider.maxValue = max;
        row.slider.wholeNumbers = wholeNumbers;
    }

    private static float Value(SliderRow row, float fallback) =>
        row != null && row.slider != null ? row.slider.value : fallback;

    private static void Set(SliderRow row, float value)
    {
        if (row != null && row.slider != null) row.slider.SetValueWithoutNotify(value);
    }

    private static void SetText(SliderRow row, string text)
    {
        if (row != null && row.valueLabel != null) row.valueLabel.text = text;
    }

    private static string Percent(SliderRow row) => Mathf.RoundToInt(Value(row, 0f) * 100f) + "%";

    private static TMP_Text KeyLabel(KeyRow row) =>
        row.label != null ? row.label
        : row.button != null ? row.button.GetComponentInChildren<TMP_Text>(true)
        : null;

    private static string FormatKey(Key key)
    {
        return key switch
        {
            Key.LeftShift => "Shift",
            Key.RightShift => "Right Shift",
            Key.LeftCtrl => "Ctrl",
            Key.RightCtrl => "Right Ctrl",
            _ => key.ToString()
        };
    }
}
