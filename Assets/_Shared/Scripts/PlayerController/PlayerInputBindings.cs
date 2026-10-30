using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Afterlife.Player
{
    public enum PlayerInputAction
    {
        MoveForward,
        MoveBackward,
        MoveLeft,
        MoveRight,
        Run,
        Jump,
        ScanView,
        ResourceBook
    }

    /// <summary>
    /// Stores the player's keyboard bindings and persists changes through PlayerPrefs.
    /// A settings UI can call the rebind methods with values such as "W" or "LeftShift".
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInputBindings : MonoBehaviour
    {
        public const string PreferencePrefix = "Afterlife.Player.Binding.";

        [Header("Movement")]
        [SerializeField] private Key moveForwardKey = Key.W;
        [SerializeField] private Key moveBackwardKey = Key.S;
        [SerializeField] private Key moveLeftKey = Key.A;
        [SerializeField] private Key moveRightKey = Key.D;
        [SerializeField] private Key runKey = Key.LeftShift;
        [SerializeField] private Key jumpKey = Key.Space;

        [Header("Actions")]
        [SerializeField] private Key scanViewKey = Key.Q;
        [SerializeField] private Key resourceBookKey = Key.E;

        public event Action<PlayerInputAction, Key> BindingChanged;

        private void Awake()
        {
            LoadBindings();
        }

        public Key GetBinding(PlayerInputAction action)
        {
            Key binding = action switch
            {
                PlayerInputAction.MoveForward => moveForwardKey,
                PlayerInputAction.MoveBackward => moveBackwardKey,
                PlayerInputAction.MoveLeft => moveLeftKey,
                PlayerInputAction.MoveRight => moveRightKey,
                PlayerInputAction.Run => runKey,
                PlayerInputAction.Jump => jumpKey,
                PlayerInputAction.ScanView => scanViewKey,
                PlayerInputAction.ResourceBook => resourceBookKey,
                _ => Key.None
            };

            return IsValidBinding(binding) ? binding : GetDefaultBinding(action);
        }

        public static Key GetSavedOrDefaultBinding(PlayerInputAction action)
        {
            Key fallback = GetDefaultBinding(action);
            Key saved = (Key)PlayerPrefs.GetInt(
                GetPreferenceKey(action),
                (int)fallback);
            return IsValidBinding(saved) ? saved : fallback;
        }

        public void SetBinding(PlayerInputAction action, Key key)
        {
            if (!IsValidBinding(key))
            {
                Debug.LogWarning("Cannot bind " + action + " to " + key + ".", this);
                return;
            }

            switch (action)
            {
                case PlayerInputAction.MoveForward:
                    moveForwardKey = key;
                    break;
                case PlayerInputAction.MoveBackward:
                    moveBackwardKey = key;
                    break;
                case PlayerInputAction.MoveLeft:
                    moveLeftKey = key;
                    break;
                case PlayerInputAction.MoveRight:
                    moveRightKey = key;
                    break;
                case PlayerInputAction.Run:
                    runKey = key;
                    break;
                case PlayerInputAction.Jump:
                    jumpKey = key;
                    break;
                case PlayerInputAction.ScanView:
                    scanViewKey = key;
                    break;
                case PlayerInputAction.ResourceBook:
                    resourceBookKey = key;
                    break;
                default:
                    return;
            }

            PlayerPrefs.SetInt(GetPreferenceKey(action), (int)key);
            PlayerPrefs.Save();
            BindingChanged?.Invoke(action, key);
        }

        public bool TrySetBinding(PlayerInputAction action, string keyName)
        {
            if (string.IsNullOrWhiteSpace(keyName))
            {
                return false;
            }

            string normalizedName = keyName.Replace(" ", string.Empty);
            if (!Enum.TryParse(normalizedName, true, out Key key) ||
                !IsValidBinding(key))
            {
                Debug.LogWarning(
                    "Unknown keyboard binding '" + keyName + "' for " + action + ".",
                    this);
                return false;
            }

            SetBinding(action, key);
            return true;
        }

        public void RebindMoveForward(string keyName) =>
            TrySetBinding(PlayerInputAction.MoveForward, keyName);

        public void RebindMoveBackward(string keyName) =>
            TrySetBinding(PlayerInputAction.MoveBackward, keyName);

        public void RebindMoveLeft(string keyName) =>
            TrySetBinding(PlayerInputAction.MoveLeft, keyName);

        public void RebindMoveRight(string keyName) =>
            TrySetBinding(PlayerInputAction.MoveRight, keyName);

        public void RebindRun(string keyName) =>
            TrySetBinding(PlayerInputAction.Run, keyName);

        public void RebindJump(string keyName) =>
            TrySetBinding(PlayerInputAction.Jump, keyName);

        public void RebindScanView(string keyName) =>
            TrySetBinding(PlayerInputAction.ScanView, keyName);

        public void RebindResourceBook(string keyName) =>
            TrySetBinding(PlayerInputAction.ResourceBook, keyName);

        public void ResetToDefaults()
        {
            foreach (PlayerInputAction action in Enum.GetValues(typeof(PlayerInputAction)))
            {
                SetBindingWithoutSaving(action, GetDefaultBinding(action));
                PlayerPrefs.DeleteKey(GetPreferenceKey(action));
                BindingChanged?.Invoke(action, GetBinding(action));
            }

            PlayerPrefs.Save();
        }

        private void LoadBindings()
        {
            foreach (PlayerInputAction action in Enum.GetValues(typeof(PlayerInputAction)))
            {
                string preferenceKey = GetPreferenceKey(action);
                if (!PlayerPrefs.HasKey(preferenceKey))
                {
                    continue;
                }

                Key savedKey = (Key)PlayerPrefs.GetInt(
                    preferenceKey,
                    (int)GetBinding(action));

                if (IsValidBinding(savedKey))
                {
                    SetBindingWithoutSaving(action, savedKey);
                }
            }
        }

        private void SetBindingWithoutSaving(PlayerInputAction action, Key key)
        {
            switch (action)
            {
                case PlayerInputAction.MoveForward:
                    moveForwardKey = key;
                    break;
                case PlayerInputAction.MoveBackward:
                    moveBackwardKey = key;
                    break;
                case PlayerInputAction.MoveLeft:
                    moveLeftKey = key;
                    break;
                case PlayerInputAction.MoveRight:
                    moveRightKey = key;
                    break;
                case PlayerInputAction.Run:
                    runKey = key;
                    break;
                case PlayerInputAction.Jump:
                    jumpKey = key;
                    break;
                case PlayerInputAction.ScanView:
                    scanViewKey = key;
                    break;
                case PlayerInputAction.ResourceBook:
                    resourceBookKey = key;
                    break;
            }
        }

        public static bool IsValidBinding(Key key)
        {
            return key != Key.None && Enum.IsDefined(typeof(Key), key);
        }

        public static Key GetDefaultBinding(PlayerInputAction action)
        {
            return action switch
            {
                PlayerInputAction.MoveForward => Key.W,
                PlayerInputAction.MoveBackward => Key.S,
                PlayerInputAction.MoveLeft => Key.A,
                PlayerInputAction.MoveRight => Key.D,
                PlayerInputAction.Run => Key.LeftShift,
                PlayerInputAction.Jump => Key.Space,
                PlayerInputAction.ScanView => Key.Q,
                PlayerInputAction.ResourceBook => Key.E,
                _ => Key.None
            };
        }

        public static string GetPreferenceKey(PlayerInputAction action)
        {
            return PreferencePrefix + action;
        }
    }
}
