using System.Collections.Generic;
using Charles.SettingsAudio;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace Afterlife.Player
{
    /// <summary>
    /// Connects the shared player settings to Charles's existing Control page.
    /// It adds FOV and mouse sensitivity rows while preserving the existing
    /// control reference, and turns keyboard values into rebind buttons.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerSettingsMenuBridge : MonoBehaviour
    {
        // Must include the game's default FOV (GDD: 30, prefab: 40), or a player who
        // touches the slider can never get back to it.
        private const float MinimumFieldOfView = 30f;
        private const float MaximumFieldOfView = 90f;
        private const float MinimumSensitivity = 0.02f;
        private const float MaximumSensitivity = 0.20f;

        private static readonly PlayerInputAction[] RebindableActions =
        {
            PlayerInputAction.MoveForward,
            PlayerInputAction.MoveBackward,
            PlayerInputAction.MoveLeft,
            PlayerInputAction.MoveRight,
            PlayerInputAction.Jump,
            PlayerInputAction.ScanView,
            PlayerInputAction.Run,
            PlayerInputAction.ResourceBook
        };

        private static readonly string[] KeyTextNames =
        {
            "Forward key",
            "Back key",
            "Left key",
            "Right key",
            "Jump key",
            "Activate Scan Mode key",
            "Run key",
            "Interact key"
        };

        private static readonly string[] ControlLabelNames =
        {
            "Forward",
            "Back",
            "Left",
            "Right",
            "Jump",
            "Activate Scan Mode",
            "Scan",
            "Run",
            "Interact",
            "Pause"
        };

        private static readonly string[] ControlValueNames =
        {
            "Forward key",
            "Back key",
            "Left key",
            "Right key",
            "Jump key",
            "Activate Scan Mode key",
            "Scan key",
            "Run key",
            "Interact key",
            "Pause key"
        };

        private readonly Dictionary<PlayerInputAction, Key> pendingBindings =
            new Dictionary<PlayerInputAction, Key>();
        private readonly Dictionary<PlayerInputAction, TMP_Text> bindingTexts =
            new Dictionary<PlayerInputAction, TMP_Text>();

        private SettingsPanel settingsPanel;
        private Slider fieldOfViewSlider;
        private Slider sensitivitySlider;
        private TMP_Text fieldOfViewValue;
        private TMP_Text sensitivityValue;
        private PlayerInputAction? listeningAction;
        private float pendingFieldOfView;
        private float pendingSensitivity;
        private bool wasOpen;
        private bool initialized;

        private static int escapeConsumedFrame = -1;
        public static bool EscapeConsumedThisFrame =>
            escapeConsumedFrame == Time.frameCount;

        public void Initialize(SettingsPanel panel)
        {
            if (initialized || panel == null)
                return;

            settingsPanel = panel;
            if (!BuildControlPage())
            {
                Debug.LogWarning(
                    "Player settings could not find the expected Control page UI.",
                    this);
                return;
            }

            settingsPanel.ConfirmRequested.AddListener(OnConfirmed);
            settingsPanel.CancelRequested.AddListener(OnCancelled);
            initialized = true;
            LoadSessionValues();
        }

        private void Update()
        {
            if (!initialized)
                return;

            bool isOpen = settingsPanel.presentation != null &&
                          settingsPanel.presentation.activeSelf;
            if (isOpen && !wasOpen)
                LoadSessionValues();

            wasOpen = isOpen;
            if (isOpen && listeningAction.HasValue)
                ReadRebindKey();
        }

        private bool BuildControlPage()
        {
            if (settingsPanel.pages == null || settingsPanel.pages.Length == 0 ||
                settingsPanel.pages[0] == null ||
                settingsPanel.volumeSliders == null ||
                settingsPanel.volumeSliders.Length == 0 ||
                settingsPanel.volumeSliders[0] == null)
                return false;

            Transform controlPage = settingsPanel.pages[0].transform;
            TMP_Text labelTemplate = FindText(controlPage, "Scan");
            TMP_Text valueTemplate = FindText(controlPage, "Scan key");
            if (labelTemplate == null || valueTemplate == null)
                return false;

            if (!CompressExistingControlRows(controlPage))
                return false;

            TMP_Text fovLabel = CreateTextRow(
                labelTemplate,
                controlPage,
                "Player Field of View label",
                "Field of View",
                0f,
                false);
            TMP_Text sensitivityLabel = CreateTextRow(
                labelTemplate,
                controlPage,
                "Player Mouse Sensitivity label",
                "Mouse Sensitivity",
                -55f,
                false);
            fieldOfViewValue = CreateTextRow(
                valueTemplate,
                controlPage,
                "Player Field of View value",
                string.Empty,
                0f,
                true);
            sensitivityValue = CreateTextRow(
                valueTemplate,
                controlPage,
                "Player Mouse Sensitivity value",
                string.Empty,
                -55f,
                true);

            fovLabel.text = "Field of View";
            sensitivityLabel.text = "Mouse Sensitivity";
            fieldOfViewSlider = CreateSlider(
                settingsPanel.volumeSliders[0],
                controlPage,
                "Player Field of View slider",
                0f,
                MinimumFieldOfView,
                MaximumFieldOfView,
                true);
            sensitivitySlider = CreateSlider(
                settingsPanel.volumeSliders[0],
                controlPage,
                "Player Mouse Sensitivity slider",
                -55f,
                MinimumSensitivity,
                MaximumSensitivity,
                false);

            fieldOfViewSlider.onValueChanged.AddListener(SetPendingFieldOfView);
            sensitivitySlider.onValueChanged.AddListener(SetPendingSensitivity);

            for (int index = 0; index < RebindableActions.Length; index++)
            {
                TMP_Text keyText = FindText(controlPage, KeyTextNames[index]);
                if (keyText == null)
                    return false;

                PlayerInputAction action = RebindableActions[index];
                bindingTexts[action] = keyText;
                keyText.raycastTarget = true;

                Button button = keyText.GetComponent<Button>();
                if (button == null)
                    button = keyText.gameObject.AddComponent<Button>();
                button.targetGraphic = keyText;
                button.transition = Selectable.Transition.ColorTint;
                button.navigation = new Navigation { mode = Navigation.Mode.None };
                ColorBlock colours = button.colors;
                colours.normalColor = Color.white;
                colours.highlightedColor = new Color(0.65f, 1f, 0.7f, 1f);
                colours.pressedColor = new Color(0.25f, 0.8f, 0.35f, 1f);
                colours.selectedColor = colours.highlightedColor;
                button.colors = colours;
                button.onClick.AddListener(() => BeginRebind(action));
            }

            return true;
        }

        private static bool CompressExistingControlRows(Transform controlPage)
        {
            for (int index = 0; index < ControlLabelNames.Length; index++)
            {
                TMP_Text label = FindText(controlPage, ControlLabelNames[index]);
                TMP_Text value = FindText(controlPage, ControlValueNames[index]);
                if (label == null || value == null)
                    return false;

                // The settings prefab still names this row "Interact"; E now opens the book.
                if (ControlLabelNames[index] == "Interact")
                    label.text = "Resource Book";

                float rowY = -(index + 2) * 55f;
                PositionTextRow(label, rowY, false);
                PositionTextRow(value, rowY, false);
            }
            return true;
        }

        private static TMP_Text CreateTextRow(
            TMP_Text template,
            Transform parent,
            string objectName,
            string text,
            float rowY,
            bool isValue)
        {
            TMP_Text clone = Instantiate(template, parent);
            clone.name = objectName;
            clone.text = text;
            clone.raycastTarget = false;
            PositionTextRow(clone, rowY, isValue);
            return clone;
        }

        private static void PositionTextRow(
            TMP_Text text,
            float rowY,
            bool isSliderValue)
        {
            RectTransform rect = text.rectTransform;
            rect.anchoredPosition = new Vector2(
                isSliderValue ? 1495f : rect.anchoredPosition.x,
                rowY);
            rect.sizeDelta = new Vector2(
                isSliderValue ? 180f : rect.sizeDelta.x,
                55f);
        }

        private static Slider CreateSlider(
            Slider template,
            Transform parent,
            string objectName,
            float rowY,
            float minimum,
            float maximum,
            bool wholeNumbers)
        {
            Slider slider = Instantiate(template, parent);
            slider.name = objectName;
            slider.onValueChanged.RemoveAllListeners();
            slider.minValue = minimum;
            slider.maxValue = maximum;
            slider.wholeNumbers = wholeNumbers;

            RectTransform rect = slider.transform as RectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(1315f, rowY - 5f);
            rect.sizeDelta = new Vector2(162f, 45f);
            return slider;
        }

        private void LoadSessionValues()
        {
            PlayerSettingsAdapter adapter =
                FindFirstObjectByType<PlayerSettingsAdapter>();
            PlayerInputBindings bindings =
                FindFirstObjectByType<PlayerInputBindings>();

            pendingFieldOfView = adapter != null
                ? adapter.NormalFieldOfView
                : PlayerPrefs.GetFloat(
                    PlayerSettingsAdapter.NormalFovPreference,
                    PlayerSettingsAdapter.FallbackNormalFieldOfView);
            pendingSensitivity = adapter != null
                ? adapter.MouseSensitivity
                : PlayerPrefs.GetFloat(
                    PlayerSettingsAdapter.SensitivityPreference,
                    PlayerSettingsAdapter.FallbackMouseSensitivity);

            fieldOfViewSlider.SetValueWithoutNotify(pendingFieldOfView);
            sensitivitySlider.SetValueWithoutNotify(pendingSensitivity);
            RefreshNumericValues();

            pendingBindings.Clear();
            foreach (PlayerInputAction action in RebindableActions)
            {
                pendingBindings[action] = bindings != null
                    ? bindings.GetBinding(action)
                    : PlayerInputBindings.GetSavedOrDefaultBinding(action);
            }

            listeningAction = null;
            RefreshBindingValues();
        }

        private void SetPendingFieldOfView(float value)
        {
            pendingFieldOfView = value;
            RefreshNumericValues();
        }

        private void SetPendingSensitivity(float value)
        {
            pendingSensitivity = value;
            RefreshNumericValues();
        }

        private void RefreshNumericValues()
        {
            fieldOfViewValue.text = Mathf.RoundToInt(pendingFieldOfView) + " deg";
            sensitivityValue.text = pendingSensitivity.ToString("0.00");
        }

        private void BeginRebind(PlayerInputAction action)
        {
            listeningAction = action;
            RefreshBindingValues();
            bindingTexts[action].text = "Press key...";
        }

        private void ReadRebindKey()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            foreach (KeyControl keyControl in keyboard.allKeys)
            {
                if (!keyControl.wasPressedThisFrame)
                    continue;

                Key key = keyControl.keyCode;
                if (key == Key.Escape)
                {
                    escapeConsumedFrame = Time.frameCount;
                    listeningAction = null;
                    RefreshBindingValues();
                    return;
                }

                if (PlayerInputBindings.IsValidBinding(key))
                    SetPendingBinding(listeningAction.Value, key);
                return;
            }
        }

        private void SetPendingBinding(PlayerInputAction action, Key newKey)
        {
            Key previousKey = pendingBindings[action];
            foreach (PlayerInputAction otherAction in RebindableActions)
            {
                if (otherAction != action && pendingBindings[otherAction] == newKey)
                {
                    pendingBindings[otherAction] = previousKey;
                    break;
                }
            }

            pendingBindings[action] = newKey;
            listeningAction = null;
            RefreshBindingValues();
        }

        private void RefreshBindingValues()
        {
            foreach (PlayerInputAction action in RebindableActions)
            {
                if (!bindingTexts.TryGetValue(action, out TMP_Text text))
                    continue;
                text.text = FormatKey(pendingBindings[action]);
            }
        }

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

        private void OnConfirmed(SettingsDraft ignored)
        {
            PlayerSettingsAdapter adapter =
                FindFirstObjectByType<PlayerSettingsAdapter>();
            if (adapter != null)
            {
                adapter.SetNormalFieldOfView(pendingFieldOfView);
                adapter.SetMouseSensitivity(pendingSensitivity);
            }
            else
            {
                PlayerPrefs.SetFloat(
                    PlayerSettingsAdapter.NormalFovPreference,
                    pendingFieldOfView);
                PlayerPrefs.SetFloat(
                    PlayerSettingsAdapter.SensitivityPreference,
                    pendingSensitivity);
            }

            PlayerInputBindings bindings =
                FindFirstObjectByType<PlayerInputBindings>();
            foreach (PlayerInputAction action in RebindableActions)
            {
                if (bindings != null)
                    bindings.SetBinding(action, pendingBindings[action]);
                else
                    PlayerPrefs.SetInt(
                        PlayerInputBindings.GetPreferenceKey(action),
                        (int)pendingBindings[action]);
            }

            PlayerPrefs.Save();
            listeningAction = null;
        }

        private void OnCancelled()
        {
            listeningAction = null;
            LoadSessionValues();
        }

        private static TMP_Text FindText(Transform root, string objectName)
        {
            foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.gameObject.name == objectName)
                    return text;
            }
            return null;
        }

        private void OnDestroy()
        {
            if (settingsPanel == null)
                return;
            settingsPanel.ConfirmRequested.RemoveListener(OnConfirmed);
            settingsPanel.CancelRequested.RemoveListener(OnCancelled);
        }
    }
}
