using UnityEngine;

// Blurs the whole screen evenly while oxygen is low, using the same state as the red camera filter.
// Shrinks the image in steps and scales it back up, so no shader or depth is involved.
// Keep this above FilterEffect on the camera so the red filter and blood stay sharp.
[RequireComponent(typeof(Camera))]
[DisallowMultipleComponent]
public sealed class LowOxygenBlur : MonoBehaviour
{
    private const int MaxSteps = 6;

    [SerializeField] private FilterEffect filterEffect;
    [SerializeField, Range(0f, 1f)] private float mildStrength = 0.3f;
    [SerializeField, Range(0f, 1f)] private float criticalStrength = 0.6f;
    [SerializeField, Min(0.01f)] private float transitionSpeed = 1f;
    [Tooltip("How far the image shrinks at strength 1. Higher means a wider blur.")]
    [SerializeField, Range(2f, 32f)] private float maxDownscale = 16f;

    private readonly RenderTexture[] steps = new RenderTexture[MaxSteps];
    private float strength;

    private void Update()
    {
        float target = 0f;
        if (filterEffect != null)
        {
            if (filterEffect.State == FilterEffect.EffectState.Mild) target = mildStrength;
            else if (filterEffect.State == FilterEffect.EffectState.Critical) target = criticalStrength;
        }

        strength = Mathf.MoveTowards(strength, target, transitionSpeed * Time.unscaledDeltaTime);
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (strength <= 0.001f)
        {
            Graphics.Blit(source, destination);
            return;
        }

        float downscale = Mathf.Pow(maxDownscale, strength);
        // Each step shrinks by at most half, so bilinear filtering never skips pixels.
        int stepCount = Mathf.Clamp(Mathf.CeilToInt(Mathf.Log(downscale, 2f)), 1, MaxSteps);

        RenderTexture current = source;
        for (int i = 0; i < stepCount; i++)
        {
            float scale = Mathf.Pow(downscale, (i + 1f) / stepCount);
            steps[i] = RenderTexture.GetTemporary(
                Mathf.Max(1, Mathf.RoundToInt(source.width / scale)),
                Mathf.Max(1, Mathf.RoundToInt(source.height / scale)),
                0,
                source.format);
            steps[i].filterMode = FilterMode.Bilinear;
            Graphics.Blit(current, steps[i]);
            current = steps[i];
        }

        for (int i = stepCount - 2; i >= 0; i--)
        {
            Graphics.Blit(current, steps[i]);
            current = steps[i];
        }

        Graphics.Blit(current, destination);

        for (int i = 0; i < stepCount; i++)
        {
            RenderTexture.ReleaseTemporary(steps[i]);
        }
    }
}
