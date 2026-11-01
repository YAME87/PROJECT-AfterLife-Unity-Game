using UnityEngine;

namespace Afterlife.Scanning
{
    /// <summary>
    /// Sends the scanner's world position to all Scanner Reveal materials.
    /// A single global vector is cheaper than updating every environment material.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-50)]
    public sealed class ScannerRevealOrigin : MonoBehaviour
    {
        private static readonly int ScannerOriginId =
            Shader.PropertyToID("_ScannerOriginWS");

        [SerializeField] private Transform scanOrigin;
        [SerializeField] private Vector3 localOffset;

        private void Reset()
        {
            scanOrigin = transform;
        }

        private void Awake()
        {
            if (scanOrigin == null)
            {
                scanOrigin = transform;
            }
        }

        private void OnEnable()
        {
            ApplyScannerOrigin();
        }

        private void LateUpdate()
        {
            ApplyScannerOrigin();
        }

        private void ApplyScannerOrigin()
        {
            Transform origin = scanOrigin != null ? scanOrigin : transform;
            Vector3 worldPosition = origin.TransformPoint(localOffset);
            Shader.SetGlobalVector(
                ScannerOriginId,
                new Vector4(worldPosition.x, worldPosition.y, worldPosition.z, 1f)
            );
        }
    }
}
