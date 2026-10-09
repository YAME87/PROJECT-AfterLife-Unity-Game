using System;
using Afterlife.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Afterlife.Player
{
    /// <summary>
    /// Sends an interaction to the object at the centre of the player's view when F is pressed.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FirstPersonInteraction : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private ScanViewToggle scanViewToggle;
        [SerializeField] private PlayerControlState controlState;
        [SerializeField] private PlayerInputBindings inputBindings;

        [Header("Interaction Settings")]
        [SerializeField, Min(0.1f)] private float interactionDistance = 3f;
        [SerializeField] private LayerMask interactionLayers = ~0;

        [Header("Scan Settings")]
        [SerializeField, Min(0.1f)] private float scanDistance = 30f;
        [SerializeField] private LayerMask scanLayers = ~0;

        [Header("Raycast Settings")]
        [SerializeField] private QueryTriggerInteraction triggerInteraction =
            QueryTriggerInteraction.Collide;

        private readonly RaycastHit[] raycastHits = new RaycastHit[16];
        private IInteractable currentTarget;

        public float InteractionDistance => interactionDistance;
        public float ScanDistance => scanDistance;
        public IInteractable CurrentTarget => currentTarget;
        public string CurrentInteractionPrompt =>
            currentTarget != null ? currentTarget.InteractionPrompt : string.Empty;

        public event Action<string> InteractionPromptChanged;
        public event Action<bool> ScanAttempted;

        private void Awake()
        {
            if (playerCamera == null)
            {
                playerCamera = Camera.main;
            }

            if (scanViewToggle == null)
            {
                scanViewToggle = GetComponent<ScanViewToggle>();
            }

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
            if (!CanProcessGameplayInput())
            {
                SetCurrentTarget(null);
                return;
            }

            RefreshInteractionTarget();

            // A click used to regain focus must not also scan an object.
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            Key interactKey = inputBindings != null
                ? inputBindings.GetBinding(PlayerInputAction.Interact)
                : Key.F;

            bool interactPressed = keyboard != null &&
                                   interactKey != Key.None &&
                                   keyboard[interactKey].wasPressedThisFrame;
#if ENABLE_LEGACY_INPUT_MANAGER
            if (keyboard == null)
                interactPressed = Input.GetKeyDown(KeyCode.F);
#endif

            if (interactPressed)
            {
                TryInteract();
            }

            Mouse mouse = Mouse.current;
            bool scanPressed = mouse != null && mouse.leftButton.wasPressedThisFrame;
#if ENABLE_LEGACY_INPUT_MANAGER
            if (mouse == null)
                scanPressed = Input.GetMouseButtonDown(0);
#endif

            if (scanViewToggle != null &&
                scanViewToggle.IsScanViewActive &&
                scanPressed)
            {
                TryScan();
            }
        }

        public bool TryScan()
        {
            if (!TryGetScanTarget(out IScannable target))
            {
                ScanAttempted?.Invoke(false);
                return false;
            }

            target.Scan(gameObject);
            ScanAttempted?.Invoke(true);
            return true;
        }

        /// <summary>
        /// Attempts to interact with the object currently at the centre of the view.
        /// </summary>
        public bool TryInteract()
        {
            if (!CanProcessGameplayInput() ||
                !TryGetTarget(out IInteractable target))
            {
                return false;
            }

            target.Interact(gameObject);
            RefreshInteractionTarget();
            return true;
        }

        /// <summary>
        /// Finds the interactable object currently targeted by the player.
        /// This can later be reused by a crosshair or interaction-prompt UI.
        /// </summary>
        public bool TryGetTarget(out IInteractable target)
        {
            target = null;

            if (!TryGetHitCollider(
                    interactionDistance,
                    interactionLayers,
                    out Collider hitCollider))
            {
                return false;
            }

            target = FindTarget<IInteractable>(hitCollider);
            return target != null;
        }

        public bool TryGetScanTarget(out IScannable target)
        {
            target = null;

            if (!CanProcessGameplayInput() ||
                !TryGetHitCollider(scanDistance, scanLayers, out Collider hitCollider))
            {
                return false;
            }

            target = FindTarget<IScannable>(hitCollider);
            return target != null;
        }

        public void SetInteractionDistance(float value)
        {
            interactionDistance = Mathf.Max(0.1f, value);
        }

        public void SetScanDistance(float value)
        {
            scanDistance = Mathf.Max(0.1f, value);
        }

        private void RefreshInteractionTarget()
        {
            TryGetTarget(out IInteractable target);
            SetCurrentTarget(target);
        }

        private void SetCurrentTarget(IInteractable target)
        {
            if (ReferenceEquals(currentTarget, target))
            {
                return;
            }

            currentTarget = target;
            InteractionPromptChanged?.Invoke(CurrentInteractionPrompt);
        }

        private bool TryGetHitCollider(
            float maximumDistance,
            LayerMask layers,
            out Collider hitCollider)
        {
            hitCollider = null;

            if (playerCamera == null)
            {
                return false;
            }

            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            int hitCount = Physics.RaycastNonAlloc(
                ray,
                raycastHits,
                maximumDistance,
                layers,
                triggerInteraction);

            float closestDistance = float.PositiveInfinity;

            for (int index = 0; index < hitCount; index++)
            {
                RaycastHit hit = raycastHits[index];
                Collider candidate = hit.collider;

                if (candidate == null || candidate.transform.root == transform.root)
                {
                    continue;
                }

                if (hit.distance < closestDistance)
                {
                    closestDistance = hit.distance;
                    hitCollider = candidate;
                }
            }

            return hitCollider != null;
        }

        private static T FindTarget<T>(Collider hitCollider) where T : class
        {
            MonoBehaviour[] behaviours =
                hitCollider.GetComponentsInParent<MonoBehaviour>(true);

            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (behaviour is T target)
                {
                    return target;
                }
            }

            return null;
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
            SetCurrentTarget(null);
        }

        private void OnValidate()
        {
            interactionDistance = Mathf.Max(0.1f, interactionDistance);
            scanDistance = Mathf.Max(0.1f, scanDistance);
        }
    }
}
