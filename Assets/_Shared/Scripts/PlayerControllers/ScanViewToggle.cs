using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Afterlife.Player
{
    /// <summary>
    /// Toggles a smoothly eased first-person scan view when Q is pressed.
    /// The optional effects object can later contain scan UI or shader-driven visuals.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ScanViewToggle : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private GameObject scanViewEffects;
        [SerializeField] private PlayerControlState controlState;
        [SerializeField] private PlayerInputBindings inputBindings;

        [Header("View Settings")]
        [SerializeField, Range(20f, 120f)] private float normalFieldOfView = 50f;
        [SerializeField, Range(20f, 120f)] private float scanFieldOfView = 40f;
        [SerializeField, Range(0.05f, 1.5f)] private float transitionDuration = 0.3f;
        [SerializeField] private bool startInScanView;

        [Header("Scanner Reveal")]
        [Tooltip("Only objects within this distance of the player show the scanner "
                 + "reveal. 0 = no limit. Applies to every ScannerRevealTarget.")]
        [SerializeField, Min(0f)] private float revealDistance = 30f;

        public bool IsScanViewActive { get; private set; }
        public float RevealDistance => revealDistance;
        public float NormalFieldOfView => normalFieldOfView;
        public float ScanFieldOfView => scanFieldOfView;
        public float TransitionDuration => transitionDuration;

        public event Action<bool> ScanViewChanged;

        private float transitionStartFieldOfView;
        private float transitionTargetFieldOfView;
        private float transitionElapsedTime;
        private bool isTransitioning;

        private void Awake()
        {
            if (playerCamera == null)
            {
                playerCamera = GetComponentInChildren<Camera>(true);
            }

            if (playerCamera == null)
            {
                Debug.LogError(
                    "ScanViewToggle requires a child camera or an assigned player camera.",
                    this);
                enabled = false;
                return;
            }

            if (controlState == null)
            {
                controlState = GetComponent<PlayerControlState>();
            }

            if (inputBindings == null)
            {
                inputBindings = GetComponent<PlayerInputBindings>();
            }

            ApplyInitialState();
        }

        private void Update()
        {
            // Anything that takes over the screen (dialogue, ending, pause, death)
            // closes scan view; it stays closed until Q is pressed again.
            if (IsScanViewActive && IsGameOutOfPlay())
            {
                SetScanView(false);
            }

            bool scanPressed = false;

            if (CanProcessGameplayInput())
            {
                Keyboard keyboard = Keyboard.current;
                Key scanKey = inputBindings != null
                    ? inputBindings.GetBinding(PlayerInputAction.ScanView)
                    : Key.Q;

                scanPressed = keyboard != null &&
                              scanKey != Key.None &&
                              keyboard[scanKey].wasPressedThisFrame;
#if ENABLE_LEGACY_INPUT_MANAGER
                if (keyboard == null)
                    scanPressed = Input.GetKeyDown(KeyCode.Q);
#endif
            }

            if (scanPressed)
            {
                ToggleScanView();
            }

            UpdateFieldOfViewTransition();
        }

        /// <summary>
        /// Sets scan view explicitly so future UI or gameplay systems can control it too.
        /// </summary>
        public void SetScanView(bool isActive)
        {
            SetScanView(isActive, true);
        }

        public void ToggleScanView()
        {
            SetScanView(!IsScanViewActive);
        }

        public void SetNormalFieldOfView(float value)
        {
            normalFieldOfView = Mathf.Clamp(value, 20f, 120f);

            if (!IsScanViewActive && playerCamera != null)
            {
                SetFieldOfViewImmediately(normalFieldOfView);
            }
        }

        public void SetScanFieldOfView(float value)
        {
            scanFieldOfView = Mathf.Clamp(value, 20f, 120f);

            if (IsScanViewActive && playerCamera != null)
            {
                SetFieldOfViewImmediately(scanFieldOfView);
            }
        }

        public void SetTransitionDuration(float value)
        {
            transitionDuration = Mathf.Clamp(value, 0.05f, 1.5f);
        }

        private void SetScanView(bool isActive, bool notifyListeners)
        {
            IsScanViewActive = isActive;
            transitionStartFieldOfView = playerCamera.fieldOfView;
            transitionTargetFieldOfView = isActive ? scanFieldOfView : normalFieldOfView;
            transitionElapsedTime = 0f;
            isTransitioning = !Mathf.Approximately(
                transitionStartFieldOfView,
                transitionTargetFieldOfView);

            if (!isTransitioning)
            {
                playerCamera.fieldOfView = transitionTargetFieldOfView;
            }

            if (scanViewEffects != null)
            {
                scanViewEffects.SetActive(isActive);
            }

            if (notifyListeners)
            {
                ScanViewChanged?.Invoke(isActive);
            }
        }

        private void ApplyInitialState()
        {
            IsScanViewActive = startInScanView;
            transitionTargetFieldOfView =
                IsScanViewActive ? scanFieldOfView : normalFieldOfView;
            transitionStartFieldOfView = transitionTargetFieldOfView;
            transitionElapsedTime = transitionDuration;
            isTransitioning = false;
            playerCamera.fieldOfView = transitionTargetFieldOfView;

            if (scanViewEffects != null)
            {
                scanViewEffects.SetActive(IsScanViewActive);
            }
        }

        private void SetFieldOfViewImmediately(float value)
        {
            transitionStartFieldOfView = value;
            transitionTargetFieldOfView = value;
            transitionElapsedTime = transitionDuration;
            isTransitioning = false;
            playerCamera.fieldOfView = value;
        }

        private static bool IsGameOutOfPlay()
        {
            global::GameManager manager = global::GameManager.Instance;
            return manager != null &&
                   manager.currentState != global::GameManager.GameState.Playing;
        }

        private bool CanProcessGameplayInput()
        {
            if (controlState != null)
            {
                return controlState.CanProcessGameplayInput;
            }

            return Time.timeScale > 0f &&
                   (global::GameManager.Instance == null ||
                    global::GameManager.Instance.currentState ==
                    global::GameManager.GameState.Playing);
        }

        private void UpdateFieldOfViewTransition()
        {
            if (!isTransitioning)
            {
                return;
            }

            // Unscaled, so the view still eases back while a dialogue holds Time.timeScale at 0.
            transitionElapsedTime += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(transitionElapsedTime / transitionDuration);

            // Smoothstep easing starts and ends gently instead of moving at a constant speed.
            float easedProgress = progress * progress * (3f - (2f * progress));
            playerCamera.fieldOfView = Mathf.Lerp(
                transitionStartFieldOfView,
                transitionTargetFieldOfView,
                easedProgress);

            if (progress >= 1f)
            {
                playerCamera.fieldOfView = transitionTargetFieldOfView;
                isTransitioning = false;
            }
        }

        private void OnValidate()
        {
            normalFieldOfView = Mathf.Clamp(normalFieldOfView, 20f, 120f);
            scanFieldOfView = Mathf.Clamp(scanFieldOfView, 20f, 120f);
            transitionDuration = Mathf.Clamp(transitionDuration, 0.05f, 1.5f);
        }
    }
}
