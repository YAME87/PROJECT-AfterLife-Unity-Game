using UnityEngine;
using UnityEngine.InputSystem;

namespace Afterlife.Player
{
    /// <summary>
    /// Rotates the player horizontally and the camera pivot vertically from mouse input.
    /// Horizontal rotation is unrestricted; vertical rotation is clamped for comfort.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FirstPersonLook : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private PlayerControlState controlState;

        [Header("Look Settings")]
        [SerializeField, Range(0.01f, 1f)] private float mouseSensitivity = 0.08f;
        [SerializeField, Range(1f, 89f)] private float maximumPitch = 85f;
        [SerializeField] private bool lockCursorOnStart = true;
        [Tooltip("Seconds the view takes to catch up with the mouse. 0 is raw input; above 0.05 starts to feel floaty.")]
        [SerializeField, Range(0f, 0.1f)] private float lookSmoothTime = 0.03f;

        private float pitch;
        // Mouse movement in degrees that has not reached the view yet.
        private Vector2 pendingLook;

        public float MouseSensitivity => mouseSensitivity;
        public float MaximumPitch => maximumPitch;
        public float Yaw => transform.eulerAngles.y;
        public float Pitch => pitch;

        private void Awake()
        {
            if (cameraPivot == null)
            {
                cameraPivot = transform.Find("CameraPivot");
            }

            if (cameraPivot == null)
            {
                Debug.LogError(
                    "FirstPersonLook requires a CameraPivot child or an assigned camera pivot.",
                    this);
                enabled = false;
                return;
            }

            if (controlState == null)
            {
                controlState = GetComponent<PlayerControlState>();
            }

            pitch = NormalizeAngle(cameraPivot.localEulerAngles.x);
        }

        private void Start()
        {
            if (lockCursorOnStart)
            {
                LockCursor();
            }
        }

        private void Update()
        {
            // PauseMenu is the single owner of Escape and cursor visibility.
            // This component only processes look input while gameplay is available.
            if (!CanProcessGameplayInput())
            {
                pendingLook = Vector2.zero;
                return;
            }

            Mouse mouse = Mouse.current;

#if !ENABLE_LEGACY_INPUT_MANAGER
            if (mouse == null)
            {
                return;
            }
#endif

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                pendingLook = Vector2.zero;

                bool leftClick = mouse != null && mouse.leftButton.wasPressedThisFrame;
#if ENABLE_LEGACY_INPUT_MANAGER
                if (mouse == null)
                    leftClick = Input.GetMouseButtonDown(0);
#endif

                if (leftClick)
                {
                    LockCursor();
                }

                return;
            }

            Vector2 mouseDelta = mouse != null ? mouse.delta.ReadValue() : Vector2.zero;
#if ENABLE_LEGACY_INPUT_MANAGER
            if (mouse == null)
            {
                mouseDelta = new Vector2(
                    Input.GetAxisRaw("Mouse X"),
                    Input.GetAxisRaw("Mouse Y"));
            }
#endif

            pendingLook += mouseDelta * mouseSensitivity;

            // Spreads each movement over a few frames. The total turn is unchanged,
            // so aim and sensitivity stay the same, and the result is framerate independent.
            float blend = lookSmoothTime > 0f
                ? 1f - Mathf.Exp(-Time.unscaledDeltaTime / lookSmoothTime)
                : 1f;
            Vector2 lookStep = pendingLook * blend;
            pendingLook -= lookStep;

            float yawChange = lookStep.x;
            float pitchChange = lookStep.y;

            transform.Rotate(0f, yawChange, 0f, Space.Self);

            pitch = Mathf.Clamp(pitch - pitchChange, -maximumPitch, maximumPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        /// <summary>
        /// Points the view directly, for scripted camera turns. Mouse look carries on from here.
        /// </summary>
        public void SetLookAngles(float yaw, float pitchDegrees)
        {
            pendingLook = Vector2.zero;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            pitch = Mathf.Clamp(pitchDegrees, -maximumPitch, maximumPitch);

            if (cameraPivot != null)
            {
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
        }

        public void SetMouseSensitivity(float value)
        {
            mouseSensitivity = Mathf.Clamp(value, 0.01f, 1f);
        }

        public void SetMaximumPitch(float value)
        {
            maximumPitch = Mathf.Clamp(value, 1f, 89f);
            pitch = Mathf.Clamp(pitch, -maximumPitch, maximumPitch);

            if (cameraPivot != null)
            {
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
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

        private static float NormalizeAngle(float angle)
        {
            return angle > 180f ? angle - 360f : angle;
        }

        private static void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private static void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                UnlockCursor();
            }
        }

        private void OnDisable()
        {
            UnlockCursor();
        }

        private void OnValidate()
        {
            mouseSensitivity = Mathf.Clamp(mouseSensitivity, 0.01f, 1f);
            maximumPitch = Mathf.Clamp(maximumPitch, 1f, 89f);
        }
    }
}
