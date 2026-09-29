using Afterlife.Player;
using UnityEngine;

namespace Afterlife.Scanning
{
    /// <summary>
    /// Draws a lightweight futuristic visor while scan view is active.
    /// The overlay uses Unity's immediate-mode GUI and the built-in white texture,
    /// so it requires no extra textures, materials, shaders, or UI packages.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ScanVisorOverlay : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ScanViewToggle scanViewToggle;

        [Header("Transition")]
        [SerializeField, Range(0.05f, 1f)] private float fadeDuration = 0.25f;

        [Header("Visor Appearance")]
        [SerializeField] private Color visorTint = new Color(0f, 0.12f, 0.18f, 0.18f);
        [SerializeField] private Color cyanColour = new Color(0f, 0.95f, 1f, 0.86f);
        [SerializeField] private Color amberColour = new Color(1f, 0.55f, 0.12f, 0.9f);
        [SerializeField, Range(0.001f, 0.02f)] private float frameThickness = 0.004f;
        [SerializeField, Range(0.03f, 0.15f)] private float cornerLength = 0.075f;

        [Header("Animated Sweep")]
        [SerializeField, Range(0.4f, 5f)] private float sweepDuration = 1.8f;
        [SerializeField, Range(0.001f, 0.02f)] private float sweepThickness = 0.003f;

        private float currentAlpha;
        private float transitionStartAlpha;
        private float transitionTargetAlpha;
        private float transitionElapsedTime;
        private bool isTransitioning;

        private GUIStyle leftStatusStyle;
        private GUIStyle rightStatusStyle;
        private int cachedFontSize = -1;

        private void Reset()
        {
            scanViewToggle = GetComponent<ScanViewToggle>();
        }

        private void Awake()
        {
            if (scanViewToggle == null)
            {
                scanViewToggle = GetComponent<ScanViewToggle>();
            }

            if (scanViewToggle == null)
            {
                Debug.LogError(
                    "ScanVisorOverlay requires a ScanViewToggle reference.",
                    this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (scanViewToggle != null)
            {
                scanViewToggle.ScanViewChanged += HandleScanViewChanged;
            }
        }

        private void Start()
        {
            if (scanViewToggle == null)
            {
                return;
            }

            currentAlpha = scanViewToggle.IsScanViewActive ? 1f : 0f;
            transitionStartAlpha = currentAlpha;
            transitionTargetAlpha = currentAlpha;
            transitionElapsedTime = fadeDuration;
            isTransitioning = false;
        }

        private void OnDisable()
        {
            if (scanViewToggle != null)
            {
                scanViewToggle.ScanViewChanged -= HandleScanViewChanged;
            }
        }

        private void Update()
        {
            if (!isTransitioning)
            {
                return;
            }

            transitionElapsedTime += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(transitionElapsedTime / fadeDuration);
            float easedProgress = progress * progress * (3f - (2f * progress));

            currentAlpha = Mathf.Lerp(
                transitionStartAlpha,
                transitionTargetAlpha,
                easedProgress);

            if (progress >= 1f)
            {
                currentAlpha = transitionTargetAlpha;
                isTransitioning = false;
            }
        }

        private void OnGUI()
        {
            if (currentAlpha <= 0.001f || Event.current.type != EventType.Repaint)
            {
                return;
            }

            float screenWidth = Screen.width;
            float screenHeight = Screen.height;

            if (screenWidth <= 0f || screenHeight <= 0f)
            {
                return;
            }

            Color previousColour = GUI.color;
            int previousDepth = GUI.depth;
            GUI.depth = -1000;

            float shortestSide = Mathf.Min(screenWidth, screenHeight);
            float marginX = screenWidth * 0.035f;
            float marginY = screenHeight * 0.055f;
            float thickness = Mathf.Max(2f, shortestSide * frameThickness);
            float bracketLength = shortestSide * cornerLength;

            DrawRectangle(
                new Rect(0f, 0f, screenWidth, screenHeight),
                visorTint);

            DrawLensShading(screenWidth, screenHeight);
            DrawCornerBrackets(
                screenWidth,
                screenHeight,
                marginX,
                marginY,
                bracketLength,
                thickness);
            DrawCentralReticle(screenWidth, screenHeight, shortestSide, thickness);
            DrawSweepLine(
                screenWidth,
                screenHeight,
                marginX,
                marginY,
                shortestSide);
            DrawStatusLabels(screenWidth, screenHeight, marginX, marginY, shortestSide);

            GUI.color = previousColour;
            GUI.depth = previousDepth;
        }

        private void HandleScanViewChanged(bool isActive)
        {
            transitionStartAlpha = currentAlpha;
            transitionTargetAlpha = isActive ? 1f : 0f;
            transitionElapsedTime = 0f;
            isTransitioning = !Mathf.Approximately(
                transitionStartAlpha,
                transitionTargetAlpha);

            if (!isTransitioning)
            {
                currentAlpha = transitionTargetAlpha;
            }
        }

        private void DrawLensShading(float screenWidth, float screenHeight)
        {
            Color shade = new Color(0f, 0.025f, 0.05f, 0.28f);
            float sideWidth = screenWidth * 0.055f;
            float bandHeight = screenHeight * 0.045f;

            DrawRectangle(new Rect(0f, 0f, screenWidth, bandHeight), shade);
            DrawRectangle(
                new Rect(0f, screenHeight - bandHeight, screenWidth, bandHeight),
                shade);
            DrawRectangle(new Rect(0f, 0f, sideWidth, screenHeight), shade);
            DrawRectangle(
                new Rect(screenWidth - sideWidth, 0f, sideWidth, screenHeight),
                shade);
        }

        private void DrawCornerBrackets(
            float screenWidth,
            float screenHeight,
            float marginX,
            float marginY,
            float length,
            float thickness)
        {
            // Top-left.
            DrawRectangle(new Rect(marginX, marginY, length, thickness), cyanColour);
            DrawRectangle(new Rect(marginX, marginY, thickness, length), cyanColour);

            // Top-right.
            DrawRectangle(
                new Rect(screenWidth - marginX - length, marginY, length, thickness),
                cyanColour);
            DrawRectangle(
                new Rect(screenWidth - marginX - thickness, marginY, thickness, length),
                cyanColour);

            // Bottom-left.
            DrawRectangle(
                new Rect(marginX, screenHeight - marginY - thickness, length, thickness),
                cyanColour);
            DrawRectangle(
                new Rect(marginX, screenHeight - marginY - length, thickness, length),
                cyanColour);

            // Bottom-right.
            DrawRectangle(
                new Rect(
                    screenWidth - marginX - length,
                    screenHeight - marginY - thickness,
                    length,
                    thickness),
                cyanColour);
            DrawRectangle(
                new Rect(
                    screenWidth - marginX - thickness,
                    screenHeight - marginY - length,
                    thickness,
                    length),
                cyanColour);
        }

        private void DrawCentralReticle(
            float screenWidth,
            float screenHeight,
            float shortestSide,
            float thickness)
        {
            float centreX = screenWidth * 0.5f;
            float centreY = screenHeight * 0.5f;
            float gap = shortestSide * 0.012f;
            float segmentLength = shortestSide * 0.022f;
            Color reticleColour = cyanColour;
            reticleColour.a *= 0.78f;

            DrawRectangle(
                new Rect(
                    centreX - gap - segmentLength,
                    centreY - (thickness * 0.5f),
                    segmentLength,
                    thickness),
                reticleColour);
            DrawRectangle(
                new Rect(
                    centreX + gap,
                    centreY - (thickness * 0.5f),
                    segmentLength,
                    thickness),
                reticleColour);
            DrawRectangle(
                new Rect(
                    centreX - (thickness * 0.5f),
                    centreY - gap - segmentLength,
                    thickness,
                    segmentLength),
                reticleColour);
            DrawRectangle(
                new Rect(
                    centreX - (thickness * 0.5f),
                    centreY + gap,
                    thickness,
                    segmentLength),
                reticleColour);

            float centreDotSize = Mathf.Max(2f, shortestSide * 0.004f);
            DrawRectangle(
                new Rect(
                    centreX - (centreDotSize * 0.5f),
                    centreY - (centreDotSize * 0.5f),
                    centreDotSize,
                    centreDotSize),
                amberColour);
        }

        private void DrawSweepLine(
            float screenWidth,
            float screenHeight,
            float marginX,
            float marginY,
            float shortestSide)
        {
            float sweepProgress = Mathf.PingPong(
                Time.unscaledTime / sweepDuration,
                1f);
            float sweepY = Mathf.Lerp(
                marginY,
                screenHeight - marginY,
                sweepProgress);
            float lineThickness = Mathf.Max(1f, shortestSide * sweepThickness);

            Color glowColour = cyanColour;
            glowColour.a *= 0.15f;
            DrawRectangle(
                new Rect(
                    marginX,
                    sweepY - (lineThickness * 3f),
                    screenWidth - (marginX * 2f),
                    lineThickness * 6f),
                glowColour);

            Color lineColour = cyanColour;
            lineColour.a *= 0.6f;
            DrawRectangle(
                new Rect(
                    marginX,
                    sweepY - (lineThickness * 0.5f),
                    screenWidth - (marginX * 2f),
                    lineThickness),
                lineColour);
        }

        private void DrawStatusLabels(
            float screenWidth,
            float screenHeight,
            float marginX,
            float marginY,
            float shortestSide)
        {
            int fontSize = Mathf.Clamp(Mathf.RoundToInt(shortestSide * 0.022f), 11, 24);
            EnsureStatusStyles(fontSize);

            Color labelColour = cyanColour;
            labelColour.a *= currentAlpha;
            leftStatusStyle.normal.textColor = labelColour;
            rightStatusStyle.normal.textColor = labelColour;

            float labelHeight = Mathf.Max(24f, screenHeight * 0.04f);
            GUI.color = Color.white;
            GUI.Label(
                new Rect(marginX + 8f, marginY + 6f, screenWidth * 0.45f, labelHeight),
                "UECA // OPTICAL SURVEY ARRAY",
                leftStatusStyle);
            GUI.Label(
                new Rect(
                    screenWidth * 0.5f,
                    marginY + 6f,
                    screenWidth * 0.5f - marginX - 8f,
                    labelHeight),
                "SPECTRAL MAPPING // ACTIVE",
                rightStatusStyle);
        }

        private void EnsureStatusStyles(int fontSize)
        {
            if (leftStatusStyle != null && cachedFontSize == fontSize)
            {
                return;
            }

            cachedFontSize = fontSize;
            leftStatusStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperLeft,
                fontSize = fontSize,
                fontStyle = FontStyle.Bold
            };
            rightStatusStyle = new GUIStyle(leftStatusStyle)
            {
                alignment = TextAnchor.UpperRight
            };
        }

        private void DrawRectangle(Rect rectangle, Color colour)
        {
            colour.a *= currentAlpha;
            GUI.color = colour;
            GUI.DrawTexture(rectangle, Texture2D.whiteTexture);
        }

        private void OnValidate()
        {
            fadeDuration = Mathf.Clamp(fadeDuration, 0.05f, 1f);
            frameThickness = Mathf.Clamp(frameThickness, 0.001f, 0.02f);
            cornerLength = Mathf.Clamp(cornerLength, 0.03f, 0.15f);
            sweepDuration = Mathf.Clamp(sweepDuration, 0.4f, 5f);
            sweepThickness = Mathf.Clamp(sweepThickness, 0.001f, 0.02f);
        }
    }
}
