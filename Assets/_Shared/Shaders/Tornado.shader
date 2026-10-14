// Tornado: opaque, stylised two-colour swirl. No alpha anywhere, so nothing
// inside can show through. Being opaque it also writes depth, which lets the
// GradientFog post effect fog the tornado at its own distance.
// Mesh assumptions: pivot at the base, Y up, radial axis through the origin.
Shader "Custom/Tornado"
{
    Properties
    {
        [Header(Shape)]
        _NoiseTex ("Noise (Repeat wrap)", 2D) = "white" {}
        _Height ("Mesh Height", Float) = 12.5
        _Tiling ("Tiling (around, up)", Vector) = (3, 2, 0, 0)

        [Header(Motion)]
        _Speed ("Spin Speed", Float) = 0.15
        _Rise ("Rise Speed", Float) = 0.3
        _SwayAmount ("Sway Amount", Float) = 0.6
        _SwaySpeed ("Sway Speed", Float) = 1.2

        [Header(Color)]
        _BaseColor ("Base Color", Color) = (0.62, 0.30, 0.26, 1)
        _SecondColor ("Second Color", Color) = (0.95, 0.80, 0.62, 1)
        _RimColor ("Rim Color", Color) = (1, 0.74, 0.45, 1)
        _RimWidth ("Rim Width", Range(0, 1)) = 0.35
        _BaseDarken ("Darken Toward Base", Range(0, 1)) = 0.5

        [Header(Pattern)]
        _Bands ("Tone Bands", Range(2, 6)) = 3
        _BandSoftness ("Band Edge Softness", Range(0.01, 0.5)) = 0.08
        _Bias ("Second Color Amount", Range(0, 0.9)) = 0.4

        [Header(Silhouette)]
        _EdgeFade ("Edge Fade Width (0 = hard)", Range(0, 1)) = 0.3
        _FadeBottom ("Base Fade Height (0 = hard)", Range(0, 0.5)) = 0.05
        _FadeTop ("Top Fade Start (1 = hard)", Range(0.3, 1)) = 0.85
    }
    SubShader
    {
        // Using AlphaTest Queue to block the objects inside the tornado. (Transparent cannot do z buffer calculation)
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        ZWrite On
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            #define SWAY_FREQUENCY 0.4

            sampler2D _NoiseTex;
            float _Height;
            float4 _Tiling;
            float _Speed, _Rise;
            float _SwayAmount, _SwaySpeed;
            fixed4 _BaseColor, _SecondColor, _RimColor;
            float _RimWidth, _BaseDarken;
            float _Bands, _BandSoftness, _Bias;
            float _EdgeFade, _FadeBottom, _FadeTop;

            // Quantise x (0..1) into steps; soft widens the step edge.
            float Posterize (float x, float bands, float soft)
            {
                float q = x * bands;
                return (floor(q) + smoothstep(0.5 - soft, 0.5 + soft, frac(q))) / bands;
            }

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 objPos : TEXCOORD0;      // undeformed, so UVs don't swim
                float3 worldNormal : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.objPos = v.vertex.xyz;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);

                // Sway grows with height squared: base stays planted, top moves most.
                float h = saturate(v.vertex.y / _Height);
                float phase = v.vertex.y * SWAY_FREQUENCY + _Time.y * _SwaySpeed;
                float3 p = v.vertex.xyz;
                p.xz += float2(sin(phase), cos(phase * 0.8)) * _SwayAmount * h * h;

                o.viewDir = _WorldSpaceCameraPos - mul(unity_ObjectToWorld, float4(p, 1)).xyz;
                o.pos = UnityObjectToClipPos(float4(p, 1));
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float t = _Time.y;
                float v = i.objPos.y / _Height;
                float vs = saturate(v);


                float u = atan2(i.objPos.z, i.objPos.x) / UNITY_TWO_PI + 0.5;
                float around = round(_Tiling.x);


                float2 uvA = float2(u * around + t * _Speed,
                                    v * _Tiling.y - t * _Rise);
                float2 uvB = float2(u * (around + 1) - t * _Speed * 0.6,
                                    v * _Tiling.y * 1.7 - t * _Rise * 0.8 + 0.37);
                float n = 0.5 * (tex2Dlod(_NoiseTex, float4(uvA, 0, 0)).r
                               + tex2Dlod(_NoiseTex, float4(uvB, 0, 0)).r);

     
                float x = saturate((n - _Bias) / (1 - _Bias));
                fixed3 col = lerp(_BaseColor.rgb, _SecondColor.rgb,
                                  Posterize(x, _Bands, _BandSoftness));

             
                col *= lerp(1 - _BaseDarken, 1, smoothstep(0, 0.5, vs));

              
                // Horizontal-only Fresnel: the funnel flares outward, so its normals tilt
                // toward vertical and a full 3D dot() would read most of the body as
                // "edge" (= transparent) when seen from ground level.
                float2 nH = i.worldNormal.xz;
                float2 vH = i.viewDir.xz;
                float nLen = length(nH);
                float ndv = abs(dot(nH, vH)) / max(nLen * length(vH), 1e-4);
                ndv = lerp(1, ndv, step(1e-3, nLen));
                float rim = smoothstep(1 - _RimWidth, 1 - _RimWidth + _BandSoftness, 1 - ndv);
                col = lerp(col, _RimColor.rgb, rim * 0.6);

                
                float alpha = smoothstep(0, max(_EdgeFade, 1e-4), ndv)
                            * smoothstep(0, max(_FadeBottom, 1e-4), vs)
                            * (1 - smoothstep(_FadeTop, 1.0001, vs));

                // 4x4 Bayer screen-door dither stands in for alpha blending.
                const float bayer[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
                uint2 px = uint2(i.pos.xy) % 4;
                clip(alpha - (bayer[px.y * 4 + px.x] + 0.5) / 16.0);

                return fixed4(col, 1);
            }
            ENDCG
        }
    }

    // Supplies the shadow-caster pass that writes the tornado into the depth texture.
    Fallback "Legacy Shaders/VertexLit"
}
