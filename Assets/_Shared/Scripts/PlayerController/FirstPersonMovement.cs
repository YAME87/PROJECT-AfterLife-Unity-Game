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
        [Header("References")]
        [SerializeField] private PlayerControlState controlState;
        [SerializeField] private PlayerInputBindings inputBindings;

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
        public bool IsMoving { get; private set; }
        public bool IsGrounded { get; private set; }
        public float HorizontalSpeed { get; private set; }
        public Vector2 MoveInput { get; private set; }

        public float WalkSpeed => walkSpeed;
        public float RunSpeed => runSpeed;
        public float JumpHeight => jumpHeight;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();

            if (controlState == null)
            {
                controlState = GetComponent<PlayerControlState>();
            }

            if (inputBindings == null)
            {
                inputBindings = GetComponent<PlayerInputBindings>();
            }
        }

        private void Update()
        {
            bool canProcessInput = CanProcessGameplayInput();
            Keyboard keyboard = canProcessInput ? Keyboard.current : null;
            MoveInput = canProcessInput ? ReadMoveInput(keyboard) : Vector2.zero;

            bool runKeyHeld = keyboard != null && IsRunKeyPressed(keyboard);
#if ENABLE_LEGACY_INPUT_MANAGER
            if (canProcessInput && keyboard == null)
            {
                runKeyHeld = Input.GetKey(KeyCode.LeftShift) ||
                             Input.GetKey(KeyCode.RightShift);
            }
#endif

            bool wantsToRun = runKeyHeld && MoveInput.sqrMagnitude > 0.01f;
            float currentSpeed = wantsToRun ? runSpeed : walkSpeed;

            Vector3 horizontalDirection =
                (transform.right * MoveInput.x) + (transform.forward * MoveInput.y);
            Vector3 horizontalVelocity = horizontalDirection * currentSpeed;

            IsGrounded = characterController.isGrounded;

            if (IsGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = groundedVelocity;
            }

            bool jumpPressed = keyboard != null && IsJumpKeyPressed(keyboard);
#if ENABLE_LEGACY_INPUT_MANAGER
            if (canProcessInput && keyboard == null)
                jumpPressed = Input.GetKeyDown(KeyCode.Space);
#endif

            if (IsGrounded && jumpPressed)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = horizontalVelocity + (Vector3.up * verticalVelocity);
            characterController.Move(velocity * Time.deltaTime);

            IsGrounded = characterController.isGrounded;
            Vector3 actualHorizontalVelocity = characterController.velocity;
            actualHorizontalVelocity.y = 0f;
            HorizontalSpeed = actualHorizontalVelocity.magnitude;
            IsMoving = canProcessInput && IsGrounded && HorizontalSpeed > 0.05f;
            IsRunning = wantsToRun && IsMoving;
        }

        public void SetWalkSpeed(float value)
        {
            walkSpeed = Mathf.Max(0f, value);
            runSpeed = Mathf.Max(walkSpeed, runSpeed);
        }

        public void SetRunSpeed(float value)
        {
            runSpeed = Mathf.Max(walkSpeed, value);
        }

        public void SetJumpHeight(float value)
        {
            jumpHeight = Mathf.Max(0f, value);
        }

        private Vector2 ReadMoveInput(Keyboard keyboard)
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

            if (IsKeyPressed(keyboard, GetBinding(PlayerInputAction.MoveLeft, Key.A)))
            {
                horizontal -= 1f;
            }

            if (IsKeyPressed(keyboard, GetBinding(PlayerInputAction.MoveRight, Key.D)))
            {
                horizontal += 1f;
            }

            if (IsKeyPressed(keyboard, GetBinding(PlayerInputAction.MoveBackward, Key.S)))
            {
                vertical -= 1f;
            }

            if (IsKeyPressed(keyboard, GetBinding(PlayerInputAction.MoveForward, Key.W)))
            {
                vertical += 1f;
            }

            return Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        }

        private bool IsRunKeyPressed(Keyboard keyboard)
        {
            return IsKeyPressed(
                keyboard,
                GetBinding(PlayerInputAction.Run, Key.LeftShift));
        }

        private bool IsJumpKeyPressed(Keyboard keyboard)
        {
            return WasKeyPressedThisFrame(
                keyboard,
                GetBinding(PlayerInputAction.Jump, Key.Space));
        }

        private Key GetBinding(PlayerInputAction action, Key fallback)
        {
            return inputBindings != null ? inputBindings.GetBinding(action) : fallback;
        }

        private static bool IsKeyPressed(Keyboard keyboard, Key key)
        {
            return keyboard != null && key != Key.None && keyboard[key].isPressed;
        }

        private static bool WasKeyPressedThisFrame(Keyboard keyboard, Key key)
        {
            return keyboard != null &&
                   key != Key.None &&
                   keyboard[key].wasPressedThisFrame;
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

        private void OnDisable()
        {
            MoveInput = Vector2.zero;
            HorizontalSpeed = 0f;
            IsMoving = false;
            IsRunning = false;
        }

        private void OnValidate()
        {
            runSpeed = Mathf.Max(walkSpeed, runSpeed);
            gravity = -Mathf.Max(0.01f, Mathf.Abs(gravity));
            groundedVelocity = -Mathf.Max(0.01f, Mathf.Abs(groundedVelocity));
        }
    }
}
