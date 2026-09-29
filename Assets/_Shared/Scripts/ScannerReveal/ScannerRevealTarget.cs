using Afterlife.Player;
using UnityEngine;

namespace Afterlife.Scanning
{
    /// <summary>
    /// Animates the Scanner Reveal shader when the player enters or leaves scan view.
    /// Each target uses a MaterialPropertyBlock so many resources can safely share
    /// one material while retaining independent reveal progress values.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Renderer))]
    public sealed class ScannerRevealTarget : MonoBehaviour
    {
        private static readonly int RevealProgressId =
            Shader.PropertyToID("_RevealProgress");

        [Header("References")]
        [SerializeField] private ScanViewToggle scanViewToggle;
        [SerializeField] private Renderer targetRenderer;

        [Header("Reveal Transition")]
        [SerializeField, Range(0.05f, 5f)] private float revealDuration = 1.1f;
        [SerializeField, Range(0.05f, 5f)] private float concealDuration = 0.45f;
        [SerializeField, Range(0f, 1f)] private float normalRevealProgress;
        [SerializeField, Range(0f, 1f)] private float scanRevealProgress = 1f;

        public float CurrentRevealProgress { get; private set; }

        private MaterialPropertyBlock propertyBlock;
        private float transitionStartProgress;
        private float transitionTargetProgress;
        private float transitionElapsedTime;
        private float currentTransitionDuration;
        private bool isTransitioning;
        private bool isSubscribed;

        private void Reset()
        {
            targetRenderer = GetComponent<Renderer>();
        }

        private void Awake()
        {
            if (targetRenderer == null)
            {
                targetRenderer = GetComponent<Renderer>();
            }

            propertyBlock = new MaterialPropertyBlock();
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

            if (targetRenderer == null || targetRenderer.sharedMaterial == null)
            {
                Debug.LogError(
                    "ScannerRevealTarget requires a Renderer with a material.",
                    this);
                enabled = false;
                return;
            }

            if (!targetRenderer.sharedMaterial.HasProperty(RevealProgressId))
            {
                Debug.LogError(
                    "ScannerRevealTarget's material must use a shader with "
                    + "the _RevealProgress property.",
                    this);
                enabled = false;
                return;
            }

            TrySubscribe();

            CurrentRevealProgress = scanViewToggle.IsScanViewActive
                ? scanRevealProgress
                : normalRevealProgress;
            transitionStartProgress = CurrentRevealProgress;
            transitionTargetProgress = CurrentRevealProgress;
            isTransitioning = false;
            ApplyRevealProgress();
        }

        private void Update()
        {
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

        private void HandleScanViewChanged(bool isScanViewActive)
        {
            float targetProgress = isScanViewActive
                ? scanRevealProgress
                : normalRevealProgress;
            float duration = isScanViewActive ? revealDuration : concealDuration;
            BeginTransition(targetProgress, duration);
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
            if (targetRenderer == null || propertyBlock == null)
            {
                return;
            }

            targetRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetFloat(RevealProgressId, CurrentRevealProgress);
            targetRenderer.SetPropertyBlock(propertyBlock);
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

            if (targetRenderer == null)
            {
                targetRenderer = GetComponent<Renderer>();
            }
        }
    }
}
