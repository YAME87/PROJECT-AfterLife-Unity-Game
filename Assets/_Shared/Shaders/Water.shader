Shader "Custom/Water"
{
    Properties
    {
        _ShallowColor ("Shallow Color" , Color) = (0,0,0,1)
        _DeepColor("Deep Color", Color) = (0,0,0,1)
        _Density ("Density",Range(0,5)) = 0.0

        _FoamColor("Foam Color",Color) =(1,1,1,1)
        _FoamDistance("Foam Distance" , Range(0.01,2)) = 0.4

        _FoamNoise("Foam Noise", 2D) = "white"{}
        _FoamCutoff("Foam Cut Off", Range(0,1)) = 0.7
        _FoamSpeed("Foam Speed", Vector )= (0.03,0.02,0,0)

        _FarColor("Far Color",Color) =(0,0,0,1)
        _FadeStart("Fade Start" , Float) =10
        _FadeEnd("Fade End",Float) = 60

        _NormalMap("Normal Map", 2D) = "bump"{}
        _NormalScale("Normal Scale", Float) = 0.1
        _NormalStrength("Normal Strength",Range(0,2)) =0.5
        _NormalSpeed("Normal Speed",Vector)=(0.03,0.02,-0.02,0.03)

        _SparkleColor("Sparkle Color", Color) =(1,1,1,1)
        _Shininess("Shininess",Range(1,500)) = 200

        _SparkleCutoff("Sparkle Cut off", Range(0,1)) = 0.5
        _RefractionStrength("Refraction Strength", Range(0,0.1)) = 0.02

        [Toggle(_UVFLOW_ON)] _UseUVFlow ("Flow along mesh UV (river)", Float) = 0
        _FlowTiling ("Flow Tiling (x across, y along)", Vector) = (1,4,0,0)
        _FlowSpeed ("Flow Speed", Float) = 0.1
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
        }
        GrabPass { "_WaterGrab" }
        LOD 100
        ZWrite Off


        Pass
        {
            Tags
            {
                "LightMode" = "ForwardBase"
            }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma shader_feature _UVFLOW_ON

            // make fog work
            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            fixed4 _ShallowColor;
            fixed4 _DeepColor;
            float _Density;
            fixed4 _FoamColor;
            float _FoamDistance;
            sampler2D _FoamNoise;
            float4 _FoamNoise_ST;
            float _FoamCutoff;
            float4 _FoamSpeed;

            fixed4 _FarColor;
            float _FadeStart;
            float _FadeEnd;

            sampler2D _NormalMap;
            float _NormalScale;
            float _NormalStrength;
            float4 _NormalSpeed;

            fixed4 _SparkleColor;
            float _Shininess;

            float _SparkleCutoff;
            sampler2D _WaterGrab;
            float _RefractionStrength;

            float4 _FlowTiling;
            float _FlowSpeed;


            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);


            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv :TEXCOORD0;
            };

            struct v2f
            {
                float4 screenPos : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD1;
                float3 worldPos :TEXCOORD2;
                float4 grabPos :TEXCOORD3;
                UNITY_FOG_COORDS(4)
                float2 meshUV : TEXCOORD5;
            };


            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.vertex);
                COMPUTE_EYEDEPTH(o.screenPos.z); // 把水面這個頂點到鏡頭的線性深度存進 z
                o.uv = TRANSFORM_TEX(v.uv, _FoamNoise);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.grabPos = ComputeGrabScreenPos(o.vertex);
                o.meshUV = v.uv;
                UNITY_TRANSFER_FOG(o, o.vertex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                //Normal waves
                #if defined(_UVFLOW_ON)
                //River: follow the mesh UV, scroll along V only
                float2 flowUV = i.meshUV * _FlowTiling.xy;
                float2 normalUV1 = flowUV + float2(0, _Time.y * _FlowSpeed);
                float2 normalUV2 = flowUV * 1.7 + float2(0.3, _Time.y * _FlowSpeed * 0.6);
                #else
                //Lake: world space, scroll in a fixed direction
                float2 standerUV = i.worldPos.xz * _NormalScale;
                float2 normalUV1 = standerUV + _Time.y * _NormalSpeed.xy;
                float2 normalUV2 = standerUV * 1.7 + _Time.y * _NormalSpeed.zw;
                #endif
                float3 normalVector1 = UnpackNormal(tex2D(_NormalMap, normalUV1));
                float3 normalVector2 = UnpackNormal(tex2D(_NormalMap, normalUV2));
                float2 normalDisplacement = (normalVector1.xy + normalVector2.xy) * _NormalStrength;
                float3 N = normalize(float3(normalDisplacement.x, 1, normalDisplacement.y));
                
                //Refraction offset
                float2 offset = normalDisplacement * _RefractionStrength;
                float2 screenUV = i.screenPos.xy / i.screenPos.w;

                //Test: is the offset position behind the water surface?
                float2 testUV = screenUV + offset;
                float testRaw = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, testUV);
                float testDepth = LinearEyeDepth(testRaw);
                float testDiff = testDepth - i.screenPos.z;
                offset *= saturate(testDiff);

                //Depth (with the corrected offset)
                float2 depthUV = screenUV + offset;
                float rawDepth = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, depthUV);
                float sceneDepth = LinearEyeDepth(rawDepth); //non-linear -> Linear
                float depthDiff = sceneDepth - i.screenPos.z;

                //Scene behind the water
                float2 grabUV = i.grabPos.xy / i.grabPos.w + offset;
                fixed3 sceneColor = tex2D(_WaterGrab, grabUV).rgb;
                //Change depth from 0 ~ 1
                float t = 1 - exp(-max(0, depthDiff) * _Density);
                float foamMask = saturate(depthDiff / _FoamDistance);
                
                //Scrolling foam
                float2 scrollUV = i.uv + _Time.y * _FoamSpeed.xy;
                float noise = tex2D(_FoamNoise, scrollUV).r;
                float foam = step(foamMask * _FoamCutoff, noise);
                float distanceThreshold = smoothstep(_FadeStart, _FadeEnd, i.screenPos.z);
               
                //Color mix 
                fixed4 waterColor = lerp(_ShallowColor, _DeepColor, t);
                fixed4 distanceColor = lerp(waterColor, _FarColor, distanceThreshold);
                //Sparkle
                float3 L = normalize(_WorldSpaceLightPos0.xyz);
                float3 V = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 H = normalize(L + V);
                float spec = pow(saturate(dot(N, H)), _Shininess);
                //Posterize light
                float sparkle = step(_SparkleCutoff, spec);
                float4 finalColor = lerp(distanceColor, _FoamColor, foam);
                finalColor.rgb += sparkle * _SparkleColor.rgb * _LightColor0.rgb;
                finalColor.a = saturate(finalColor.a + sparkle);
                UNITY_APPLY_FOG(i.fogCoord, finalColor);
                
                fixed3 underWaterColor = lerp(sceneColor, finalColor.rgb, finalColor.a);
                return fixed4(underWaterColor, 1);
            }
            ENDCG
        }
    }
} 