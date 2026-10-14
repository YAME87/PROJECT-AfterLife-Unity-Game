Shader "Custom/ResourceGlitchLit"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Base Color", Color) = (1,1,1,1)
        [IntRange] _Pixel ("Pixel Count", Range(5,200)) = 100
        [IntRange] _BandCount ("Band Count", Range(5,50)) = 8
        _GlitchDensity ("Glitch Density", Range(0,1)) = 0.3

        // Updated at runtime according to the player's distance.
        _Proximity ("Proximity", Range(0,1)) = 0.7
        _RarityLevel ("Rarity Level", Range(0,1)) = 0.5
        _VertexDisplacement ("Vertex Displacement", Range(0,0.2)) = 0.1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            Tags { "LightMode"="ForwardBase" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog
            #pragma multi_compile_fwdbase

            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldPosition : TEXCOORD2;
                UNITY_FOG_COORDS(3)
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;

            static const float AMBIENT_STRENGTH = 0.3;
            static const float GLITCH_OFFSET = 0.1;
            static const float GLITCH_BRIGHTNESS = 1.3;
            static const float GLITCH_SPEED = 4.0;
            static const float BURST_DURATION = 0.2;
            static const float NEAR_BURST_INTERVAL = 1.0;
            static const float FAR_BURST_INTERVAL = 5.0;

            float _Pixel;
            float _BandCount;
            float _GlitchDensity;
            float _Proximity;
            float _RarityLevel;
            float _VertexDisplacement;

            float RandCombine(int band, int period)
            {
                return band + period * 131;
            }

            float Hash(int band, int period)
            {
                return frac(sin(RandCombine(band, period) * 3.29) * 5.32);
            }

            float HashOffset(int band, int period)
            {
                return frac(sin(RandCombine(band, period) * 10.35) * 7.23);
            }

            float GetTotalStrength()
            {
                float proximityStrength = lerp(0.3, 1.0, _Proximity);
                float rarityStrength = lerp(0.7, 1.3, _RarityLevel);
                return proximityStrength * rarityStrength;
            }

            int GetCurrentPeriod()
            {
                return floor(_Time.y * GLITCH_SPEED);
            }

            bool IsBandGlitching(int band, int period, float density)
            {
                float interval = lerp(FAR_BURST_INTERVAL, NEAR_BURST_INTERVAL, _Proximity);

                bool burst = fmod(_Time.y, interval) < BURST_DURATION;
                return burst && Hash(band, period) < density;
            }

            v2f vert(appdata v)
            {
                v2f o;
                float2 transformedUV = TRANSFORM_TEX(v.uv, _MainTex);

                float totalStrength = GetTotalStrength();
                float effectiveDensity = saturate(_GlitchDensity * totalStrength);
                int period = GetCurrentPeriod();
                int band = floor(transformedUV.y * _BandCount);
                float randDirection = HashOffset(band, period) * 2.0 - 1.0;

                if (IsBandGlitching(band, period, effectiveDensity))
                {
                    v.vertex.x += randDirection * _VertexDisplacement * totalStrength;
                }

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = transformedUV;
                o.worldPosition = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);

                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float totalStrength = GetTotalStrength();
                float effectiveDensity = saturate(_GlitchDensity * totalStrength);
                float effectiveOffset = GLITCH_OFFSET * totalStrength;
                int period = GetCurrentPeriod();
                int band = floor(i.uv.y * _BandCount);
                float randomDirection = HashOffset(band, period) * 2.0 - 1.0;
                bool isGlitch = IsBandGlitching(band, period, effectiveDensity);

                float2 sampleUV = i.uv;
                if (isGlitch)
                {
                    sampleUV = floor(i.uv * _Pixel) / _Pixel;
                    sampleUV.x += randomDirection * effectiveOffset;
                }

                fixed4 textureColour = tex2D(_MainTex, sampleUV);
                float3 albedo = textureColour.rgb * _Color.rgb;

                float3 normalDirection = normalize(i.worldNormal);
                float3 lightDirection = normalize(UnityWorldSpaceLightDir(i.worldPosition));
                float normalDotLight = saturate(dot(normalDirection, lightDirection));

                float3 ambientLight = UNITY_LIGHTMODEL_AMBIENT.rgb * AMBIENT_STRENGTH;
                float3 directLight = _LightColor0.rgb * normalDotLight;
                float3 litColour = albedo * (ambientLight + directLight);

                if (isGlitch)
                {
                    litColour *= GLITCH_BRIGHTNESS;
                }

                fixed4 col = fixed4(
                    litColour,
                    textureColour.a * _Color.a
                );

                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}
