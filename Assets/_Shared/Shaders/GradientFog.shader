Shader "Hidden/Kings/GradientFog"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);

            sampler2D _MainTex;
            sampler2D _FogRamp;
            float _FogStart;
            float _FogEnd;
            float _FogDensity;
            float _FogIntensity;
            float _SkyFog;

            //Rain fog
            sampler2D _RainNoise;
            fixed4 _RainColor;
            float _RainScale;
            float4 _RainSpeed;
            float _RainStrength;
            float _RainDistance;

            //Sun
            float4x4 _FrustumRays;
            float4 _SunDir;
            fixed4 _SunColor;
            float _SunStrength;
            float _SunPower;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                //Distance from the camera
                float rawDepth = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv);
                float dist = LinearEyeDepth(rawDepth);
                float fogDist = max(0, dist - _FogStart);

                //Colour: linear, so the ramp maps evenly from near to far
                float rampU = saturate(fogDist / (_FogEnd - _FogStart));
                fixed4 colorRamp = tex2D(_FogRamp, float2(rampU, 0.5));

                //Amount: exponential squared, like the built-in fog
                float x = fogDist * _FogDensity;
                float t = 1 - exp(-x * x);
                float fogAmount = colorRamp.a * t * _FogIntensity;

                //Sky
                float isSky = step(0.999, Linear01Depth(rawDepth));
                fogAmount *= lerp(1, _SkyFog, isSky);
                float3 rayBottom = lerp(_FrustumRays[0].xyz, _FrustumRays[1].xyz, i.uv.x);
                float3 rayTop = lerp(_FrustumRays[2].xyz, _FrustumRays[3].xyz, i.uv.x);
                float3 viewDir = normalize(lerp(rayBottom, rayTop, i.uv.y));
                float sunAmount = pow(saturate(dot(viewDir, _SunDir.xyz)), _SunPower);
                fixed3 fogColor = lerp(colorRamp.rgb, _SunColor.rgb, sunAmount * _SunStrength);


                //Blend the distance fog over the scene
                col.rgb = lerp(col.rgb, fogColor, fogAmount);
                //Rain Fog
                float aspect = _ScreenParams.x / _ScreenParams.y;
                float2 rainUV = i.uv * float2(aspect, 1) * _RainScale + _Time.y * _RainSpeed.xy;
                float rainMask = 1 - tex2D(_RainNoise, rainUV).r;
                float rainDepth = saturate(dist / _RainDistance);
                float rainAmount = rainMask * rainDepth * _RainStrength;

                //Blend the rain over the scene
                col.rgb = lerp(col.rgb, _RainColor.rgb, rainAmount);
                return col;
            }
            ENDCG
        }
    }
}