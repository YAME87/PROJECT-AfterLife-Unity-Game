Shader "Charles/Settings Lens"
{
    Properties { _MainTex("UI",2D)="white" {} _Strength("Distortion",Float)=0.03 }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; float _Strength;
            struct appdata { float4 vertex:POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
            struct v2f { float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR; };
            v2f vert(appdata v) { v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.color=v.color;return o; }
            fixed4 frag(v2f i):SV_Target
            {
                float2 dims=float2(1920,1080);
                float2 p=(i.uv-.5)*dims;
                float radius=length(dims)*.5;
                float dist2=dot(p/radius,p/radius);
                float2 uv=(p*(1+_Strength*(dist2+dist2*dist2)))/dims+.5;
                if(any(uv<0)||any(uv>1)) return fixed4(0,0,0,1);
                return tex2D(_MainTex,uv)*i.color;
            }
            ENDCG
        }
    }
}
