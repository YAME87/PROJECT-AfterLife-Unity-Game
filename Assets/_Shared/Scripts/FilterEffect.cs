using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Camera))]
[DisallowMultipleComponent]
public sealed class FilterEffect : MonoBehaviour
{
    public enum EffectState
    {
        Off,
        Mild,
        Critical
    }

    [SerializeField] private Shader shader;
    [SerializeField] private EffectState state;
    [SerializeField, Min(0.01f)] private float transitionSpeed = 4f;
    [Header("Mild Settings")]
    [SerializeField, Range(0f, 1f)]
    private float mildRedStrength = 0.24f;

    [SerializeField, Range(0f, 0.5f)]
    private float mildPulseAmount = 0.08f;

    [SerializeField, Range(0f, 2f)]
    private float mildPulseSpeed = 0.55f;

    [Header("Critical Settings")]
    [SerializeField, Range(0f, 1f)]
    private float criticalRedStrength = 0.62f;

    [SerializeField, Range(0f, 0.5f)]
    private float criticalPulseAmount = 0.18f;

    [SerializeField, Range(0f, 2f)]
    private float criticalPulseSpeed = 1.05f;

    [Header("Death Blood Settings")]
    [SerializeField] private Texture2D bloodTexture;
    [SerializeField] private bool isDead;
    [SerializeField, Range(0f, 1f)] private float bloodOpacity = 0.5f;

    private static readonly int BloodTexId = Shader.PropertyToID("_BloodTex");
    private static readonly int DeathEffectId = Shader.PropertyToID("_DeathEffect");
    private static readonly int BloodOpacityId = Shader.PropertyToID("_BloodOpacity");
    private static readonly int RedVignetteStrengthId = Shader.PropertyToID("_red_vignette_strength");
    private static readonly int PulseAmountId = Shader.PropertyToID("_PulseAmount");
    private static readonly int PulseSpeedId = Shader.PropertyToID("_PulseSpeed");

    private Material material;
    private float redVignetteStrength;
    private float pulseAmount;
    private float pulseSpeed;

    public EffectState State => state;

    public void SetState(EffectState newState)
    {
        state = newState;
    }

    //Call with true on death and false on respawn.
    public void SetDead(bool dead)
    {
        isDead = dead;
    }

    private void OnEnable()
    {
        EnsureMaterial();
    }

    private void OnDisable()
    {
        if (material == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Destroy(material);
        }
        else
        {
            DestroyImmediate(material);
        }

        material = null;
    }

    private void OnValidate()
    {
        if (shader == null || shader.name == "Hidden/Kings/LowOxygenEffect")
        {
            shader = Shader.Find("Hidden/Kings/FilterEffect");
        }
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (!EnsureMaterial())
        {
            Graphics.Blit(source, destination);
            return;
        }

        GetTargets(out float targetRedVignetteStrength, out float targetPulseAmount, out float targetPulseSpeed);
        float deltaTime = Application.isPlaying ? Time.unscaledDeltaTime : 1f;
        float step = transitionSpeed * deltaTime;
        redVignetteStrength = Mathf.MoveTowards(redVignetteStrength, targetRedVignetteStrength, step);
        pulseAmount = Mathf.MoveTowards(pulseAmount, targetPulseAmount, step);
        pulseSpeed = Mathf.MoveTowards(pulseSpeed, targetPulseSpeed, step);

        bool showBlood = isDead && bloodTexture != null && bloodOpacity > 0f;
        if (!showBlood && redVignetteStrength <= 0.0001f && targetRedVignetteStrength <= 0.0001f)
        {
            Graphics.Blit(source, destination);
            return;
        }

        material.SetFloat(RedVignetteStrengthId, redVignetteStrength);
        material.SetFloat(PulseAmountId, pulseAmount);
        material.SetFloat(PulseSpeedId, pulseSpeed);
        material.SetTexture(BloodTexId, bloodTexture != null ? bloodTexture : Texture2D.blackTexture);
        material.SetFloat(DeathEffectId, showBlood ? 1f : 0f);
        material.SetFloat(BloodOpacityId, Mathf.Clamp01(bloodOpacity));
        Graphics.Blit(source, destination, material);
    }

    private bool EnsureMaterial()
    {
        if (material != null)
        {
            return true;
        }

        if (shader == null || shader.name == "Hidden/Kings/LowOxygenEffect")
        {
            shader = Shader.Find("Hidden/Kings/FilterEffect");
        }

        if (shader == null || !shader.isSupported)
        {
            return false;
        }

        material = new Material(shader)
        {
            hideFlags = HideFlags.HideAndDontSave
        };
        return true;
    }

    private void GetTargets(out float targetRedVignetteStrength, out float targetPulseAmount, out float targetPulseSpeed)
    {
        switch (state)
        {
            case EffectState.Mild:
                targetRedVignetteStrength = mildRedStrength;
                targetPulseAmount = mildPulseAmount;
                targetPulseSpeed = mildPulseSpeed;
                break;

            case EffectState.Critical:
                targetRedVignetteStrength = criticalRedStrength;
                targetPulseAmount = criticalPulseAmount;
                targetPulseSpeed = criticalPulseSpeed;
                break;
            default:
                targetRedVignetteStrength = 0f;
                targetPulseAmount = 0f;
                targetPulseSpeed = 0f;
                break;
        }
    }
}
