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

        [Header("Interaction Settings")]
        [SerializeField, Min(0.1f)] private float interactionDistance = 3f;
        [SerializeField] private LayerMask interactionLayers = ~0;
        [SerializeField] private LayerMask scanLayers = ~0;
        [SerializeField] private QueryTriggerInteraction triggerInteraction =
            QueryTriggerInteraction.Collide;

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
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;

            bool interactPressed = keyboard != null && keyboard.fKey.wasPressedThisFrame;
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
                return false;
            }

            target.Scan(gameObject);
            return true;
        }

        /// <summary>
        /// Attempts to interact with the object currently at the centre of the view.
        /// </summary>
        public bool TryInteract()
        {
            if (!TryGetTarget(out IInteractable target))
            {
                return false;
            }

            target.Interact(gameObject);
            return true;
        }

        /// <summary>
        /// Finds the interactable object currently targeted by the player.
        /// This can later be reused by a crosshair or interaction-prompt UI.
        /// </summary>
        public bool TryGetTarget(out IInteractable target)
        {
            target = null;

            if (!TryGetHitCollider(interactionLayers, out Collider hitCollider))
            {
                return false;
            }

            target = FindTarget<IInteractable>(hitCollider);
            return target != null;
        }

        public bool TryGetScanTarget(out IScannable target)
        {
            target = null;

            if (!TryGetHitCollider(scanLayers, out Collider hitCollider))
            {
                return false;
            }

            target = FindTarget<IScannable>(hitCollider);
            return target != null;
        }

        private bool TryGetHitCollider(LayerMask layers, out Collider hitCollider)
        {
            hitCollider = null;

            if (playerCamera == null)
            {
                return false;
            }

            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

            if (!Physics.Raycast(
                    ray,
                    out RaycastHit hit,
                    interactionDistance,
                    layers,
                    triggerInteraction))
            {
                return false;
            }

            hitCollider = hit.collider;
            return true;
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

        private void OnValidate()
        {
            interactionDistance = Mathf.Max(0.1f, interactionDistance);
        }
    }
}
