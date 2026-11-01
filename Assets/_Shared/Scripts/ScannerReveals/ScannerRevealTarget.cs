using System.Collections.Generic;
using Afterlife.Player;
using UnityEngine;
using UnityEngine.Rendering;

namespace Afterlife.Scanning
{
    /// <summary>
    /// Drives the scanner reveal on every mesh renderer of this object and its
    /// children with one timer, so multi-part models reveal and conceal together.
    /// In overlay mode each part gets a hidden twin renderer that draws the shared
    /// overlay on every submesh; the original materials are never touched.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ScannerRevealTarget : MonoBehaviour
    {
        private static readonly int RevealProgressId =
            Shader.PropertyToID("_RevealProgress");
        private static readonly int RevealMinYId = Shader.PropertyToID("_RevealMinY");
        private static readonly int RevealMaxYId = Shader.PropertyToID("_RevealMaxY");

        [Header("References")]
        [SerializeField] private ScanViewToggle scanViewToggle;
        [Tooltip("Leave empty to use every mesh renderer on this object and its children.")]
        [SerializeField] private Renderer[] targetRenderers;

        [Header("Overlay")]
        [Tooltip("Shared Scanner Reveal Overlay material. Leave empty to animate the "
                 + "renderers' own Scanner Reveal materials instead.")]
        [SerializeField] private Material overlayMaterial;
        [Tooltip("Fit the world-space reveal height to the combined bounds of all "
                 + "target renderers.")]
        [SerializeField] private bool fitHeightToBounds = true;

        [Header("Scan Completion Visual")]
        [Tooltip("Material every part switches to once collected, in both views.")]
        [SerializeField] private Material scannedMaterial;
        [Tooltip("Optional object deactivated once collected.")]
        [SerializeField] private GameObject scanEffectObject;

        [Header("Reveal Transition")]
        [SerializeField, Range(0.05f, 5f)] private float revealDuration = 1.1f;
        [SerializeField, Range(0.05f, 5f)] private float concealDuration = 0.45f;
        [SerializeField, Range(0f, 1f)] private float normalRevealProgress;
        [SerializeField, Range(0f, 1f)] private float scanRevealProgress = 1f;

        public float CurrentRevealProgress { get; private set; }

        private MaterialPropertyBlock propertyBlock;
        private Renderer[] overlayRenderers;
        private float transitionStartProgress;
        private float transitionTargetProgress;
        private float transitionElapsedTime;
        private float currentTransitionDuration;
        private bool isTransitioning;
        private bool isSubscribed;
        private bool isScanned;
        private bool isOverlayVisible;
        private bool isRevealWanted;
        private Bounds revealBounds;
        private bool hasRevealBounds;

        private bool UsesOverlay => overlayMaterial != null;

        // Overlay mode animates the twins; legacy mode animates the originals.
        private Renderer[] AnimatedRenderers =>
            UsesOverlay ? overlayRenderers : targetRenderers;

        private void Awake()
        {
            propertyBlock = new MaterialPropertyBlock();
            CollectRenderers();

            if (UsesOverlay)
            {
                CreateOverlayRenderers();
            }
        }

        private void OnEnable()
        {
            TrySubscribe();
        }

        private void Start()
        {
            if (scanViewToggle == null)
            {
                scanViewToggle = FindFirstObjectByType<ScanViewToggle>();
            }

            if (scanViewToggle == null)
            {
                Debug.LogError(
                    "ScannerRevealTarget requires a ScanViewToggle in the scene.",
                    this);
                enabled = false;
                return;
            }

            if (UsesOverlay && !overlayMaterial.HasProperty(RevealProgressId))
            {
                Debug.LogError(
                    "ScannerRevealTarget's overlay material must use a shader with "
                    + "the _RevealProgress property.",
                    this);
                enabled = false;
                return;
            }

            if (targetRenderers.Length == 0)
            {
                Debug.LogError(
                    UsesOverlay
                        ? "ScannerRevealTarget found no mesh renderers on this object "
                          + "or its children."
                        : "ScannerRevealTarget found no renderer whose material has "
                          + "the _RevealProgress property. Assign an overlay material "
                          + "or use the Scanner Reveal shader.",
                    this);
                enabled = false;
                return;
            }

            if (isScanned)
            {
                return;
            }

            TrySubscribe();

            hasRevealBounds = TryGetCombinedBounds(out revealBounds);
            isRevealWanted = ShouldReveal();
            CurrentRevealProgress = isRevealWanted
                ? scanRevealProgress
                : normalRevealProgress;
            transitionStartProgress = CurrentRevealProgress;
            transitionTargetProgress = CurrentRevealProgress;
            isTransitioning = false;
            ApplyRevealProgress();
        }

        private void Update()
        {
            // Re-checked while scanning so objects reveal as the player walks into
            // range and conceal as they walk out.
            if (!isScanned && scanViewToggle.IsScanViewActive)
            {
                RefreshReveal();
            }

            if (!isTransitioning)
            {
                return;
            }

            transitionElapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(
                transitionElapsedTime / currentTransitionDuration);

            // Smoothstep easing creates a gentle start and finish and also allows
            // Q to reverse the reveal cleanly while it is still moving.
            float easedProgress = progress * progress * (3f - (2f * progress));
            CurrentRevealProgress = Mathf.Lerp(
                transitionStartProgress,
                transitionTargetProgress,
                easedProgress);
            ApplyRevealProgress();

            if (progress >= 1f)
            {
                CurrentRevealProgress = transitionTargetProgress;
                isTransitioning = false;
                ApplyRevealProgress();
            }
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        /// <summary>
        /// Switches every part to the scanned material immediately, whether or not
        /// scan view is active, and stops reacting to scan view from then on.
        /// </summary>
        public void MarkScanned()
        {
            if (isScanned)
            {
                return;
            }

            isScanned = true;
            isTransitioning = false;
            Unsubscribe();

            if (overlayRenderers != null)
            {
                foreach (Renderer twin in overlayRenderers)
                {
                    if (twin != null)
                    {
                        twin.enabled = false;
                    }
                }
            }

            if (scannedMaterial != null && targetRenderers != null)
            {
                // Every slot is replaced so multi-material parts change completely.
                foreach (Renderer target in targetRenderers)
                {
                    if (target != null)
                    {
                        target.sharedMaterials =
                            FilledArray(scannedMaterial, target.sharedMaterials.Length);
                    }
                }
            }

            if (scanEffectObject != null)
            {
                scanEffectObject.SetActive(false);
            }
        }

        private void HandleScanViewChanged(bool isScanViewActive)
        {
            RefreshReveal();
        }

        private void RefreshReveal()
        {
            bool shouldReveal = ShouldReveal();
            if (shouldReveal == isRevealWanted)
            {
                return;
            }

            isRevealWanted = shouldReveal;
            float targetProgress = shouldReveal ? scanRevealProgress : normalRevealProgress;
            float duration = shouldReveal ? revealDuration : concealDuration;
            BeginTransition(targetProgress, duration);
        }

        private bool ShouldReveal()
        {
            if (!scanViewToggle.IsScanViewActive)
            {
                return false;
            }

            float maxDistance = scanViewToggle.RevealDistance;
            if (maxDistance <= 0f || !hasRevealBounds)
            {
                return true;
            }

            // Measured to the nearest point of the object, not its pivot.
            Vector3 playerPosition = scanViewToggle.transform.position;
            return revealBounds.SqrDistance(playerPosition) <= maxDistance * maxDistance;
        }

        private void BeginTransition(float targetProgress, float duration)
        {
            transitionStartProgress = CurrentRevealProgress;
            transitionTargetProgress = Mathf.Clamp01(targetProgress);
            transitionElapsedTime = 0f;
            currentTransitionDuration = Mathf.Max(0.05f, duration);
            isTransitioning = !Mathf.Approximately(
                transitionStartProgress,
                transitionTargetProgress);

            if (!isTransitioning)
            {
                CurrentRevealProgress = transitionTargetProgress;
                ApplyRevealProgress();
            }
        }

        private void ApplyRevealProgress()
        {
            Renderer[] animated = AnimatedRenderers;
            if (animated == null || propertyBlock == null || isScanned)
            {
                return;
            }

            // Twins cost an extra draw, so they only render while revealed.
            bool showOverlay = CurrentRevealProgress > 0f;
            if (UsesOverlay && showOverlay != isOverlayVisible)
            {
                // Measured on each reveal so objects that moved still fit.
                if (showOverlay && fitHeightToBounds)
                {
                    ApplyCombinedHeight(animated);
                }

                isOverlayVisible = showOverlay;
            }

            foreach (Renderer target in animated)
            {
                if (target == null)
                {
                    continue;
                }

                if (UsesOverlay)
                {
                    target.enabled = showOverlay;
                }

                target.GetPropertyBlock(propertyBlock);
                propertyBlock.SetFloat(RevealProgressId, CurrentRevealProgress);
                target.SetPropertyBlock(propertyBlock);
            }
        }

        private void CollectRenderers()
        {
            Renderer[] candidates = targetRenderers != null && targetRenderers.Length > 0
                ? targetRenderers
                : GetComponentsInChildren<Renderer>(true);

            var renderers = new List<Renderer>(candidates.Length);
            foreach (Renderer candidate in candidates)
            {
                // Particles, lines, trails and UI have no mesh to overlay.
                if (!(candidate is MeshRenderer || candidate is SkinnedMeshRenderer))
                {
                    continue;
                }

                if (!UsesOverlay
                    && (candidate.sharedMaterial == null
                        || !candidate.sharedMaterial.HasProperty(RevealProgressId)))
                {
                    continue;
                }

                renderers.Add(candidate);
            }

            targetRenderers = renderers.ToArray();
        }

        // Each twin shares its source's mesh with the overlay on every submesh,
        // so multi-material parts are fully covered.
        private void CreateOverlayRenderers()
        {
            overlayRenderers = new Renderer[targetRenderers.Length];
            for (int i = 0; i < targetRenderers.Length; i++)
            {
                overlayRenderers[i] = CreateOverlayRenderer(targetRenderers[i], overlayMaterial);
            }
        }

        private static Renderer CreateOverlayRenderer(Renderer source, Material material)
        {
            var twinObject = new GameObject(source.name + " (Scan Overlay)");
            twinObject.layer = source.gameObject.layer;
            twinObject.transform.SetParent(source.transform, false);

            Renderer twin;
            Mesh mesh;
            if (source is SkinnedMeshRenderer skinnedSource)
            {
                var skinnedTwin = twinObject.AddComponent<SkinnedMeshRenderer>();
                skinnedTwin.sharedMesh = skinnedSource.sharedMesh;
                skinnedTwin.bones = skinnedSource.bones;
                skinnedTwin.rootBone = skinnedSource.rootBone;
                skinnedTwin.localBounds = skinnedSource.localBounds;
                twin = skinnedTwin;
                mesh = skinnedSource.sharedMesh;
            }
            else
            {
                source.TryGetComponent(out MeshFilter sourceFilter);
                mesh = sourceFilter != null ? sourceFilter.sharedMesh : null;
                twinObject.AddComponent<MeshFilter>().sharedMesh = mesh;
                twin = twinObject.AddComponent<MeshRenderer>();
            }

            int submeshCount = mesh != null ? Mathf.Max(1, mesh.subMeshCount) : 1;
            twin.sharedMaterials = FilledArray(material, submeshCount);
            twin.shadowCastingMode = ShadowCastingMode.Off;
            twin.receiveShadows = false;
            twin.enabled = false;
            return twin;
        }

        private static Material[] FilledArray(Material material, int count)
        {
            var materials = new Material[count];
            for (int i = 0; i < count; i++)
            {
                materials[i] = material;
            }

            return materials;
        }

        private bool TryGetCombinedBounds(out Bounds combined)
        {
            combined = default;
            bool hasBounds = false;
            foreach (Renderer target in targetRenderers)
            {
                if (target == null)
                {
                    continue;
                }

                if (hasBounds)
                {
                    combined.Encapsulate(target.bounds);
                }
                else
                {
                    combined = target.bounds;
                    hasBounds = true;
                }
            }

            return hasBounds;
        }

        // Combined world bounds let a multi-part object sweep bottom to top as one.
        private void ApplyCombinedHeight(Renderer[] receivers)
        {
            // Also refreshes the distance check's bounds in case the object moved.
            hasRevealBounds = TryGetCombinedBounds(out revealBounds);
            if (!hasRevealBounds || receivers == null)
            {
                return;
            }

            Bounds combined = revealBounds;
            foreach (Renderer receiver in receivers)
            {
                if (receiver == null)
                {
                    continue;
                }

                receiver.GetPropertyBlock(propertyBlock);
                propertyBlock.SetFloat(RevealMinYId, combined.min.y);
                propertyBlock.SetFloat(RevealMaxYId, combined.max.y);
                receiver.SetPropertyBlock(propertyBlock);
            }
        }

        private void TrySubscribe()
        {
            if (scanViewToggle == null || isSubscribed)
            {
                return;
            }

            scanViewToggle.ScanViewChanged += HandleScanViewChanged;
            isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (scanViewToggle == null || !isSubscribed)
            {
                return;
            }

            scanViewToggle.ScanViewChanged -= HandleScanViewChanged;
            isSubscribed = false;
        }

        private void OnValidate()
        {
            revealDuration = Mathf.Max(0.05f, revealDuration);
            concealDuration = Mathf.Max(0.05f, concealDuration);
            normalRevealProgress = Mathf.Clamp01(normalRevealProgress);
            scanRevealProgress = Mathf.Clamp01(scanRevealProgress);
        }
    }
}
