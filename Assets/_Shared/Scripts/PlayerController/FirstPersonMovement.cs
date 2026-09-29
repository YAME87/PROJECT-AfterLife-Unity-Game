using UnityEngine;
using UnityEngine.InputSystem;

namespace Afterlife.Player
{
    /// <summary>
    /// Handles grounded first-person movement with WASD, Shift, and Space.
    /// Camera rotation is intentionally handled by a separate component.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonMovement : MonoBehaviour
    {
        [Header("Horizontal Movement")]
        [SerializeField, Min(0f)] private float walkSpeed = 4f;
        [SerializeField, Min(0f)] private float runSpeed = 7f;

        [Header("Vertical Movement")]
        [SerializeField, Min(0f)] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float groundedVelocity = -2f;

        private CharacterController characterController;
        private float verticalVelocity;

        public bool IsRunning { get; private set; }

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Vector2 moveInput = ReadMoveInput(keyboard);

            bool runKeyHeld = keyboard != null &&
                              (keyboard.leftShiftKey.isPressed ||
                               keyboard.rightShiftKey.isPressed);
#if ENABLE_LEGACY_INPUT_MANAGER
            if (keyboard == null)
            {
                runKeyHeld = Input.GetKey(KeyCode.LeftShift) ||
                             Input.GetKey(KeyCode.RightShift);
            }
#endif

            IsRunning = runKeyHeld && moveInput.sqrMagnitude > 0.01f;
            float currentSpeed = IsRunning ? runSpeed : walkSpeed;

            Vector3 horizontalDirection =
                (transform.right * moveInput.x) + (transform.forward * moveInput.y);
            Vector3 horizontalVelocity = horizontalDirection * currentSpeed;

            bool isGrounded = characterController.isGrounded;

            if (isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = groundedVelocity;
            }

            bool jumpPressed = keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
#if ENABLE_LEGACY_INPUT_MANAGER
            if (keyboard == null)
                jumpPressed = Input.GetKeyDown(KeyCode.Space);
#endif

            if (isGrounded && jumpPressed)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = horizontalVelocity + (Vector3.up * verticalVelocity);
            characterController.Move(velocity * Time.deltaTime);
        }

        private static Vector2 ReadMoveInput(Keyboard keyboard)
        {
            if (keyboard == null)
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return Vector2.ClampMagnitude(
                    new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")),
                    1f);
#else
                return Vector2.zero;
#endif
            }

            float horizontal = 0f;
            float vertical = 0f;

            if (keyboard.aKey.isPressed)
            {
                horizontal -= 1f;
            }

            if (keyboard.dKey.isPressed)
            {
                horizontal += 1f;
            }

            if (keyboard.sKey.isPressed)
            {
                vertical -= 1f;
            }

            if (keyboard.wKey.isPressed)
            {
                vertical += 1f;
            }

            return Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        }

        private void OnValidate()
        {
            runSpeed = Mathf.Max(walkSpeed, runSpeed);
            gravity = -Mathf.Max(0.01f, Mathf.Abs(gravity));
            groundedVelocity = -Mathf.Max(0.01f, Mathf.Abs(groundedVelocity));
        }
    }
}
