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
                float edge = min(distanceToEdge.x, min(distanceToEdge.y, distanceToEdge.z));
                clip(edge);
                result.a *= smoothstep(0, max(_FogFeather, 0.001), edge);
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
