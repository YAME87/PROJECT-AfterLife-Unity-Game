using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class GradientFog : MonoBehaviour
{
    public Shader fogShader;
    public Texture2D fogRamp;
    public float fogStart = 5f;
    public float fogEnd = 60f;
    [Range(0f, 1f)] public float fogIntensity = 1f;
    [Range(0f, 1f)] public float skyFog = 1f;
    
    //rain fog
    [Header("Rain fog")]
    public Texture2D rainNoise;
    public Color rainColor = new Color(0.85f, 0.9f, 0.95f, 1f);
    public float rainScale = 2f;
    public Vector2 rainSpeed = new Vector2(0.05f, 0.02f);
    [Range(0f, 1f)] public float rainStrength = 0.5f;
    public float rainDistance = 20f;
    
    //Fog sun
    [Header("Sun glow")]
    public Light sun;
    public Color sunColor = new Color(1f, 0.95f, 0.8f, 1f);
    [Range(0f, 1f)] public float sunStrength = 0.6f;
    [Range(1f, 32f)] public float sunPower = 6f;

    private Material material;

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (fogShader == null)
        {
            Graphics.Blit(source, destination);
            return;
        }

        if (material == null)
        {
            material = new Material(fogShader);
        }

        //These names need to be the same as in the shader code.
        float range = Mathf.Max(fogEnd - fogStart, 0.01f);
        material.SetTexture("_FogRamp", fogRamp);
        material.SetFloat("_FogStart", fogStart);
        material.SetFloat("_FogEnd", fogStart + range);
        material.SetFloat("_FogDensity", 2.15f / range);
        material.SetFloat("_FogIntensity", fogIntensity);
        material.SetFloat("_SkyFog", skyFog);
        material.SetTexture("_RainNoise", rainNoise);
        material.SetColor("_RainColor", rainColor);
        material.SetFloat("_RainScale", rainScale);
        material.SetVector("_RainSpeed", rainSpeed);
        material.SetFloat("_RainStrength", rainStrength);
        material.SetFloat("_RainDistance", Mathf.Max(rainDistance, 0.01f));
        
        //Sun glow
        Camera cam = GetComponent<Camera>();
        Vector3[] corners = new Vector3[4];
        cam.CalculateFrustumCorners(new Rect(0, 0, 1, 1), cam.farClipPlane,
            Camera.MonoOrStereoscopicEye.Mono, corners);

        Matrix4x4 rays = Matrix4x4.identity;
        rays.SetRow(0, cam.transform.TransformVector(corners[0])); //bottom left
        rays.SetRow(1, cam.transform.TransformVector(corners[3])); //bottom right
        rays.SetRow(2, cam.transform.TransformVector(corners[1])); //top left
        rays.SetRow(3, cam.transform.TransformVector(corners[2])); //top right
        material.SetMatrix("_FrustumRays", rays);

        Light sunLight = sun != null ? sun : RenderSettings.sun;
        Vector3 sunDir = sunLight != null ? -sunLight.transform.forward : Vector3.up;
        material.SetVector("_SunDir", sunDir);
        material.SetColor("_SunColor", sunColor);
        material.SetFloat("_SunStrength", sunStrength);
        material.SetFloat("_SunPower", sunPower);
        
        Graphics.Blit(source, destination, material);
    }
}