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

        [Header("Look Settings")]
        [SerializeField, Range(0.01f, 1f)] private float mouseSensitivity = 0.08f;
        [SerializeField, Range(1f, 89f)] private float maximumPitch = 85f;
        [SerializeField] private bool lockCursorOnStart = true;

        private float pitch;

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
            Keyboard keyboard = Keyboard.current;

            bool escapePressed = keyboard != null &&
                                 keyboard.escapeKey.wasPressedThisFrame;
#if ENABLE_LEGACY_INPUT_MANAGER
            if (keyboard == null)
                escapePressed = Input.GetKeyDown(KeyCode.Escape);
#endif

            if (escapePressed)
            {
                UnlockCursor();
                return;
            }

            if (Time.timeScale == 0f)
                return;

            Mouse mouse = Mouse.current;

            if (mouse == null)
            {
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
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

            float yawChange = mouseDelta.x * mouseSensitivity;
            float pitchChange = mouseDelta.y * mouseSensitivity;

            transform.Rotate(0f, yawChange, 0f, Space.Self);

            pitch = Mathf.Clamp(pitch - pitchChange, -maximumPitch, maximumPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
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
    }
}
