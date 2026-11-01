using System;
using UnityEngine;

namespace Afterlife.Player
{
    /// <summary>
    /// Provides one place for gameplay systems to decide whether player input is allowed.
    /// Pause, mission results, and temporary locks such as dialogue all use this state.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerControlState : MonoBehaviour
    {
        [SerializeField] private bool controlsEnabled = true;

        private int temporaryLockCount;
        private bool lastInputAvailability;

        public bool ControlsEnabled => controlsEnabled;
        public int TemporaryLockCount => temporaryLockCount;

        public bool CanProcessGameplayInput =>
            isActiveAndEnabled &&
            controlsEnabled &&
            temporaryLockCount == 0 &&
            Time.timeScale > 0f &&
            IsGameInPlayingState();

        public event Action<bool> GameplayInputAvailabilityChanged;

        private void Awake()
        {
            lastInputAvailability = CanProcessGameplayInput;
        }

        private void Update()
        {
            NotifyIfAvailabilityChanged();
        }

        /// <summary>
        /// Permanently enables or disables player input until this method is called again.
        /// Suitable for ending sequences and other authoritative game states.
        /// </summary>
        public void SetControlsEnabled(bool isEnabled)
        {
            controlsEnabled = isEnabled;
            NotifyIfAvailabilityChanged();
        }

        /// <summary>
        /// Adds a temporary input lock. Dialogue can call this when it begins.
        /// Every call must be paired with UnlockControls.
        /// </summary>
        public void LockControls()
        {
            temporaryLockCount++;
            NotifyIfAvailabilityChanged();
        }

        /// <summary>
        /// Removes one temporary input lock. Dialogue can call this when it ends.
        /// </summary>
        public void UnlockControls()
        {
            temporaryLockCount = Mathf.Max(0, temporaryLockCount - 1);
            NotifyIfAvailabilityChanged();
        }

        public void ClearTemporaryLocks()
        {
            temporaryLockCount = 0;
            NotifyIfAvailabilityChanged();
        }

        private static bool IsGameInPlayingState()
        {
            return global::GameManager.Instance == null ||
                   global::GameManager.Instance.currentState ==
                   global::GameManager.GameState.Playing;
        }

        private void NotifyIfAvailabilityChanged()
        {
            bool isAvailable = CanProcessGameplayInput;
            if (isAvailable == lastInputAvailability)
            {
                return;
            }

            lastInputAvailability = isAvailable;
            GameplayInputAvailabilityChanged?.Invoke(isAvailable);
        }

    }
}
