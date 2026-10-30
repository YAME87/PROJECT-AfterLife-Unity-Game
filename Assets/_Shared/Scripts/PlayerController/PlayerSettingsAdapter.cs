using UnityEngine;

namespace Afterlife.Player
{
    /// <summary>
    /// Unity-UI-friendly entry points for player settings. Sliders, toggles, and text
    /// fields can call these public methods from their OnValueChanged/OnEndEdit events.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerSettingsAdapter : MonoBehaviour
    {
        public const string SensitivityPreference =
            "Afterlife.Player.MouseSensitivity";
        public const string NormalFovPreference =
            "Afterlife.Player.NormalFieldOfView";
        public const string ScanFovPreference =
            "Afterlife.Player.ScanFieldOfView";
        public const string HeadBobPreference =
            "Afterlife.Player.HeadBobEnabled";

        // Bump when the FOV defaults change: saved FOV values from an older
        // version are dropped once, so every player starts from the new defaults.
        public const string FovDefaultsVersionPreference =
            "Afterlife.Player.FovDefaultsVersion";
        public const int CurrentFovDefaultsVersion = 3;

        public const float FallbackMouseSensitivity = 0.08f;
        public const float FallbackNormalFieldOfView = 60f;
        public const float FallbackScanFieldOfView = 50f;

        [Header("References")]
        [SerializeField] private FirstPersonLook firstPersonLook;
        [SerializeField] private ScanViewToggle scanViewToggle;
        [SerializeField] private PlayerInputBindings inputBindings;
        [SerializeField] private PlayerHeadBob headBob;

        private float defaultMouseSensitivity;
        private float defaultNormalFieldOfView;
        private float defaultScanFieldOfView;
        private bool defaultHeadBobEnabled;

        public float MouseSensitivity => firstPersonLook != null
            ? firstPersonLook.MouseSensitivity
            : PlayerPrefs.GetFloat(
                SensitivityPreference,
                FallbackMouseSensitivity);

        public float NormalFieldOfView => scanViewToggle != null
            ? scanViewToggle.NormalFieldOfView
            : PlayerPrefs.GetFloat(
                NormalFovPreference,
                FallbackNormalFieldOfView);

        private void Awake()
        {
            FindReferencesIfNeeded();
            RememberDefaults();
            MigrateFovPreferences();
            ApplySavedSettings();
        }

        private static void MigrateFovPreferences()
        {
            if (PlayerPrefs.GetInt(FovDefaultsVersionPreference, 0) >=
                CurrentFovDefaultsVersion)
            {
                return;
            }

            PlayerPrefs.DeleteKey(NormalFovPreference);
            PlayerPrefs.DeleteKey(ScanFovPreference);
            PlayerPrefs.SetInt(
                FovDefaultsVersionPreference,
                CurrentFovDefaultsVersion);
            PlayerPrefs.Save();
        }

        public void SetMouseSensitivity(float value)
        {
            if (firstPersonLook == null)
            {
                return;
            }

            firstPersonLook.SetMouseSensitivity(value);
            PlayerPrefs.SetFloat(
                SensitivityPreference,
                firstPersonLook.MouseSensitivity);
            PlayerPrefs.Save();
        }

        public void SetNormalFieldOfView(float value)
        {
            if (scanViewToggle == null)
            {
                return;
            }

            scanViewToggle.SetNormalFieldOfView(value);
            PlayerPrefs.SetFloat(
                NormalFovPreference,
                scanViewToggle.NormalFieldOfView);
            PlayerPrefs.Save();
        }

        public void SetScanFieldOfView(float value)
        {
            if (scanViewToggle == null)
            {
                return;
            }

            scanViewToggle.SetScanFieldOfView(value);
            PlayerPrefs.SetFloat(
                ScanFovPreference,
                scanViewToggle.ScanFieldOfView);
            PlayerPrefs.Save();
        }

        public void SetHeadBobEnabled(bool isEnabled)
        {
            if (headBob == null)
            {
                return;
            }

            headBob.SetHeadBobEnabled(isEnabled);
            PlayerPrefs.SetInt(HeadBobPreference, isEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void RebindMoveForward(string keyName) =>
            Rebind(PlayerInputAction.MoveForward, keyName);

        public void RebindMoveBackward(string keyName) =>
            Rebind(PlayerInputAction.MoveBackward, keyName);

        public void RebindMoveLeft(string keyName) =>
            Rebind(PlayerInputAction.MoveLeft, keyName);

        public void RebindMoveRight(string keyName) =>
            Rebind(PlayerInputAction.MoveRight, keyName);

        public void RebindRun(string keyName) =>
            Rebind(PlayerInputAction.Run, keyName);

        public void RebindJump(string keyName) =>
            Rebind(PlayerInputAction.Jump, keyName);

        public void RebindScanView(string keyName) =>
            Rebind(PlayerInputAction.ScanView, keyName);

        public void RebindResourceBook(string keyName) =>
            Rebind(PlayerInputAction.ResourceBook, keyName);

        public void ResetPlayerSettings()
        {
            PlayerPrefs.DeleteKey(SensitivityPreference);
            PlayerPrefs.DeleteKey(NormalFovPreference);
            PlayerPrefs.DeleteKey(ScanFovPreference);
            PlayerPrefs.DeleteKey(HeadBobPreference);

            firstPersonLook?.SetMouseSensitivity(defaultMouseSensitivity);
            scanViewToggle?.SetNormalFieldOfView(defaultNormalFieldOfView);
            scanViewToggle?.SetScanFieldOfView(defaultScanFieldOfView);
            headBob?.SetHeadBobEnabled(defaultHeadBobEnabled);
            inputBindings?.ResetToDefaults();
            PlayerPrefs.Save();
        }

        private void Rebind(PlayerInputAction action, string keyName)
        {
            if (inputBindings == null)
            {
                Debug.LogWarning(
                    "PlayerSettingsAdapter cannot find PlayerInputBindings.",
                    this);
                return;
            }

            inputBindings.TrySetBinding(action, keyName);
        }

        private void FindReferencesIfNeeded()
        {
            if (firstPersonLook == null)
            {
                firstPersonLook = GetComponent<FirstPersonLook>();
            }

            if (scanViewToggle == null)
            {
                scanViewToggle = GetComponent<ScanViewToggle>();
            }

            if (inputBindings == null)
            {
                inputBindings = GetComponent<PlayerInputBindings>();
            }

            if (headBob == null)
            {
                headBob = GetComponent<PlayerHeadBob>();
            }
        }

        private void RememberDefaults()
        {
            defaultMouseSensitivity = firstPersonLook != null
                ? firstPersonLook.MouseSensitivity
                : FallbackMouseSensitivity;
            defaultNormalFieldOfView = scanViewToggle != null
                ? scanViewToggle.NormalFieldOfView
                : FallbackNormalFieldOfView;
            defaultScanFieldOfView = scanViewToggle != null
                ? scanViewToggle.ScanFieldOfView
                : FallbackScanFieldOfView;
            defaultHeadBobEnabled = headBob == null || headBob.HeadBobEnabled;
        }

        private void ApplySavedSettings()
        {
            if (firstPersonLook != null)
            {
                firstPersonLook.SetMouseSensitivity(
                    PlayerPrefs.GetFloat(
                        SensitivityPreference,
                        defaultMouseSensitivity));
            }

            if (scanViewToggle != null)
            {
                scanViewToggle.SetNormalFieldOfView(
                    PlayerPrefs.GetFloat(
                        NormalFovPreference,
                        defaultNormalFieldOfView));
                scanViewToggle.SetScanFieldOfView(
                    PlayerPrefs.GetFloat(
                        ScanFovPreference,
                        defaultScanFieldOfView));
            }

            if (headBob != null)
            {
                headBob.SetHeadBobEnabled(
                    PlayerPrefs.GetInt(
                        HeadBobPreference,
                        defaultHeadBobEnabled ? 1 : 0) != 0);
            }
        }
    }
}
