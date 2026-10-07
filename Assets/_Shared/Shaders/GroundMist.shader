Shader "Custom/GroundMist"
{
    Properties
    {
        _Color("Color" , Color) = (0.7,0.8,0.85,1)
        _Density ("Density", Range(0, 2)) = 0.3
        _NoiseTex ("Noise Texture", 2D) = "white"{}
        _NoiseScale("Noise Scale", Float) = 0.05
        _NoiseSpeed("Noise Speed", Vector) =(0.02,0.01,-0.01,0.015)
        _NoiseStrength("Noise Strength", Range(0,1)) =0.6
        _NearFade ("Near Fade Distance", Float) = 3
    }
    SubShader
    {
        Tags
        {
            "Queue"="Transparent+10"
            "RenderType"="Transparent"
        }
        LOD 100
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work

            #include "UnityCG.cginc"
            fixed4 _Color;
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            
            float _Density;
            sampler2D _NoiseTex;
            float _NoiseScale;
            float4 _NoiseSpeed;
            float _NoiseStrength;
            float _NearFade;
            
            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 screenPos : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.vertex);
                o.worldPos = mul(unity_ObjectToWorld,v.vertex).xyz;
                COMPUTE_EYEDEPTH(o.screenPos.z);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                //Depth (Z buffer)
                float rawDepth = SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.screenPos));
                float screenDepth = LinearEyeDepth(rawDepth);
                float depthDiff = screenDepth - i.screenPos.z;
                
                //density
                float2  noiseUV = i.worldPos.xz * _NoiseScale;
                float noise1 =tex2D(_NoiseTex,  noiseUV + _Time.y * _NoiseSpeed.xy).r;
                float noise2 =tex2D(_NoiseTex,  noiseUV * 1.7 + _Time.y * _NoiseSpeed.zw).r;
                float noise = (noise1 + noise2) * 0.5;
                float density = _Density * lerp(1,noise*2,_NoiseStrength);
                
                //Near Fade
                float nearFade = saturate(i.screenPos.z / _NearFade);
                
                
                
                
                float mist = 1 - exp(-max(0, depthDiff) * density);
                return fixed4(_Color.rgb, _Color.a * mist * nearFade);
            }
            ENDCG
        }
    }
}