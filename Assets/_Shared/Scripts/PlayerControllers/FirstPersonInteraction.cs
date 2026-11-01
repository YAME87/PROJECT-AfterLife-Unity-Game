using System;
using Afterlife.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Afterlife.Player
{
    /// <summary>
    /// Scans the object at the centre of the player's view when the left mouse
    /// button is pressed in scan view.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FirstPersonInteraction : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private ScanViewToggle scanViewToggle;
        [SerializeField] private PlayerControlState controlState;

        [Header("Scan Settings")]
        [SerializeField, Min(0.1f)] private float scanDistance = 30f;
        [SerializeField] private LayerMask scanLayers = ~0;

        [Header("Raycast Settings")]
        [SerializeField] private QueryTriggerInteraction triggerInteraction =
            QueryTriggerInteraction.Collide;

        private readonly RaycastHit[] raycastHits = new RaycastHit[16];

        public float ScanDistance => scanDistance;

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
        }

        private void Update()
        {
            if (!CanProcessGameplayInput())
            {
                return;
            }

            // A click used to regain focus must not also scan an object.
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                return;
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

        public void SetScanDistance(float value)
        {
            scanDistance = Mathf.Max(0.1f, value);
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

        private void OnValidate()
        {
            scanDistance = Mathf.Max(0.1f, scanDistance);
        }
    }
}
