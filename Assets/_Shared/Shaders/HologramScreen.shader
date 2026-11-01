Shader "Custom/HologramScreen"
{
    Properties
    {
        _MainTex ("Screen Texture", 2D) = "white" {}
        _Color ("Phosphor Color", Color) = (0.2, 1, 0.4, 1)
        _Intensity ("Intensity", Float) = 2
        _ScanlineCount ("Scanline Count", Float) = 200
        _ScanlineStrength ("Scanline Strength", Range(0,1)) = 0.5
        _FlickerAmount ("Flicker", Range(0,0.3)) = 0.05
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha One
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _Intensity;

            float _ScanlineCount;
            float _ScanlineStrength;
            float _FlickerAmount;
            
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float lum = tex2D(_MainTex, i.uv).r;   // 用亮度當文字強度
                float scan = sin(i.uv.y * _ScanlineCount * 3.14159);
                scan = lerp(1, scan * 0.5 + 0.5, _ScanlineStrength);
                lum *= scan;
                float flicker = 1 + sin(_Time.y * 60) * _FlickerAmount;
                lum *= flicker;
                return fixed4(_Color.rgb * lum * _Intensity, lum);
            }
            ENDCG
        }
    }
}