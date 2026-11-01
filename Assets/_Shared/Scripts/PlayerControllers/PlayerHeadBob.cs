using UnityEngine;

namespace Afterlife.Player
{
    /// <summary>
    /// Adds a small local camera motion while the grounded player is walking or running.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(FirstPersonMovement))]
    public sealed class PlayerHeadBob : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private FirstPersonMovement movement;
        [SerializeField] private PlayerControlState controlState;

        [Header("Walk Bob")]
        [SerializeField, Min(0f)] private float walkFrequency = 1.7f;
        [SerializeField, Min(0f)] private float walkVerticalAmplitude = 0.025f;
        [SerializeField, Min(0f)] private float walkHorizontalAmplitude = 0.012f;

        [Header("Run Bob")]
        [SerializeField, Min(0f)] private float runFrequency = 2.35f;
        [SerializeField, Min(0f)] private float runVerticalAmplitude = 0.04f;
        [SerializeField, Min(0f)] private float runHorizontalAmplitude = 0.02f;

        [Header("Comfort")]
        [SerializeField] private bool headBobEnabled = true;
        [SerializeField, Range(0f, 2f)] private float intensity = 1f;
        [SerializeField, Min(0.01f)] private float returnSpeed = 12f;

        private Vector3 restingLocalPosition;
        private float bobCycle;

        public bool HeadBobEnabled => headBobEnabled;
        public float Intensity => intensity;

        private void Awake()
        {
            if (movement == null)
            {
                movement = GetComponent<FirstPersonMovement>();
            }

            if (controlState == null)
            {
                controlState = GetComponent<PlayerControlState>();
            }

            if (cameraPivot == null)
            {
                Camera playerCamera = GetComponentInChildren<Camera>(true);
                if (playerCamera != null)
                {
                    cameraPivot = playerCamera.transform;
                }
            }

            if (cameraPivot == null)
            {
                Debug.LogError(
                    "PlayerHeadBob requires an assigned camera pivot or child camera.",
                    this);
                enabled = false;
                return;
            }

            restingLocalPosition = cameraPivot.localPosition;
        }

        private void LateUpdate()
        {
            if (cameraPivot == null)
            {
                return;
            }

            bool shouldBob = headBobEnabled &&
                             intensity > 0f &&
                             movement != null &&
                             movement.IsMoving &&
                             movement.IsGrounded &&
                             CanProcessGameplayInput();

            Vector3 targetPosition = restingLocalPosition;

            if (shouldBob)
            {
                bool isRunning = movement.IsRunning;
                float frequency = isRunning ? runFrequency : walkFrequency;
                float verticalAmplitude = isRunning
                    ? runVerticalAmplitude
                    : walkVerticalAmplitude;
                float horizontalAmplitude = isRunning
                    ? runHorizontalAmplitude
                    : walkHorizontalAmplitude;

                bobCycle += Time.deltaTime * frequency * Mathf.PI * 2f;
                targetPosition += new Vector3(
                    Mathf.Sin(bobCycle * 0.5f) * horizontalAmplitude * intensity,
                    Mathf.Sin(bobCycle) * verticalAmplitude * intensity,
                    0f);
            }
            else
            {
                bobCycle = 0f;
            }

            float smoothing = 1f - Mathf.Exp(-returnSpeed * Time.deltaTime);
            cameraPivot.localPosition = Vector3.Lerp(
                cameraPivot.localPosition,
                targetPosition,
                smoothing);
        }

        public void SetHeadBobEnabled(bool isEnabled)
        {
            headBobEnabled = isEnabled;
        }

        public void SetIntensity(float value)
        {
            intensity = Mathf.Clamp(value, 0f, 2f);
        }

        public void RecenterImmediately()
        {
            bobCycle = 0f;
            if (cameraPivot != null)
            {
                cameraPivot.localPosition = restingLocalPosition;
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

        private void OnDisable()
        {
            RecenterImmediately();
        }

        private void OnValidate()
        {
            walkFrequency = Mathf.Max(0f, walkFrequency);
            walkVerticalAmplitude = Mathf.Max(0f, walkVerticalAmplitude);
            walkHorizontalAmplitude = Mathf.Max(0f, walkHorizontalAmplitude);
            runFrequency = Mathf.Max(0f, runFrequency);
            runVerticalAmplitude = Mathf.Max(0f, runVerticalAmplitude);
            runHorizontalAmplitude = Mathf.Max(0f, runHorizontalAmplitude);
            intensity = Mathf.Clamp(intensity, 0f, 2f);
            returnSpeed = Mathf.Max(0.01f, returnSpeed);
        }
    }
}
