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

        [Header("View Settings")]
        [SerializeField, Range(20f, 120f)] private float normalFieldOfView = 60f;
        [SerializeField, Range(20f, 120f)] private float scanFieldOfView = 45f;
        [SerializeField, Range(0.05f, 1.5f)] private float transitionDuration = 0.3f;
        [SerializeField] private bool startInScanView;

        public bool IsScanViewActive { get; private set; }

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

            ApplyInitialState();
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;

            bool scanPressed = keyboard != null && keyboard.qKey.wasPressedThisFrame;
#if ENABLE_LEGACY_INPUT_MANAGER
            if (keyboard == null)
                scanPressed = Input.GetKeyDown(KeyCode.Q);
#endif

            if (scanPressed)
            {
                SetScanView(!IsScanViewActive);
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

        private void UpdateFieldOfViewTransition()
        {
            if (!isTransitioning)
            {
                return;
            }

            transitionElapsedTime += Time.deltaTime;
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
