Shader "Kings/Spore Cloud"
{
    Properties
    {
        _MainTex ("Cloud", 2D) = "white" {}
        _Opacity ("Density opacity", Range(0.1, 5)) = 1
        _SoftDistance ("Intersection softness", Range(0.01, 3)) = 0.8
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Destination blend", Float) = 10
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha [_DstBlend]
        Cull Off
        ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_particles
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Opacity;
            float _SoftDistance;
            float4x4 _FogWorldToLocal;
            float3 _FogHalfExtents;
            float3 _FogCentre;
            float _FogFeather;
            float _FogCircular;
            float _FogIrregularity;
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            struct appdata { float4 vertex : POSITION; float4 colour : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 vertex : SV_POSITION; float4 colour : COLOR; float2 uv : TEXCOORD0; float4 projected : TEXCOORD1; float3 worldPosition : TEXCOORD2; };
            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.worldPosition = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.colour = v.colour;
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.projected = ComputeScreenPos(o.vertex);
                COMPUTE_EYEDEPTH(o.projected.z);
                return o;
            }
            float4 frag(v2f i) : SV_Target
            {
                float4 cloud = tex2D(_MainTex, i.uv);
                float4 result = float4(i.colour.rgb * cloud.rgb, saturate(i.colour.a * cloud.a * _Opacity));
                // Clip the full billboard, not just the particle centre: no cloud can render outside the patch.
                float3 localPosition = mul(_FogWorldToLocal, float4(i.worldPosition, 1)).xyz - _FogCentre;
                float3 distanceToEdge = _FogHalfExtents - abs(localPosition);
                // Box patch by default; a cylinder (round footprint) when _FogCircular is 1.
                float boxEdge = min(distanceToEdge.x, distanceToEdge.z);
                // Slow sine wobble pulls the rim and the top inwards by different amounts around
                // the patch, so the fog reads as a loose cloud instead of a filled cylinder.
                float angle = atan2(localPosition.z, localPosition.x);
                float rimWobble = sin(angle * 3 + localPosition.y * 0.8 + _Time.y * 0.30) * 0.5
                                + sin(angle * 7 - _Time.y * 0.20 + 1.7) * 0.3
                                + sin(angle * 13 + localPosition.y * 1.3 + _Time.y * 0.15) * 0.2;
                float topWobble = sin(localPosition.x * 0.9 + _Time.y * 0.25) * 0.5
                                + sin(localPosition.z * 1.3 - _Time.y * 0.18 + 2.1) * 0.5;
                float rimShrink = _FogIrregularity * 0.5 * (rimWobble * 0.5 + 0.5);
                float topShrink = _FogIrregularity * 0.6 * (topWobble * 0.5 + 0.5);
                float roundEdge = _FogHalfExtents.x * (1 - rimShrink) - length(localPosition.xz);
                float topEdge = _FogHalfExtents.y * (1 - 2 * topShrink) - localPosition.y;
                float bottomEdge = _FogHalfExtents.y + localPosition.y;
                float verticalEdge = lerp(distanceToEdge.y, min(topEdge, bottomEdge), _FogCircular);
                float edge = min(lerp(boxEdge, roundEdge, _FogCircular), verticalEdge);
                clip(edge);
                float feather = max(_FogFeather, 0.001);
                float boxFade = smoothstep(0, feather, edge);
                // Fade each side on its own, capped by the patch size, so a wide softness thins
                // the rim and top without also dimming the middle of the cloud.
                float roundFade = smoothstep(0, min(feather, _FogHalfExtents.x * 0.8), roundEdge)
                                * smoothstep(0, min(feather, _FogHalfExtents.y), topEdge)
                                * smoothstep(0, min(feather, 0.35), bottomEdge);
                result.a *= lerp(boxFade, roundFade, _FogCircular);
                #ifdef SOFTPARTICLES_ON
                float sceneDepth = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.projected)));
                result.a *= saturate((sceneDepth - i.projected.z) / _SoftDistance);
                #endif
                return result;
            }
            ENDCG
        }
    }
}
