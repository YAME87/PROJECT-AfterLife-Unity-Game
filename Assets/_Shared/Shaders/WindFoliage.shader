// Upgrade NOTE: replaced 'defined UNITY_APPLY_FOG' with 'defined (UNITY_APPLY_FOG)'

Shader "Unlit/Foildge"
{
    Properties
    {
        [Header(Texture)][Space]
    
        _MainTex ("Texture", 2D) = "white" {}
        _CutOfThreshold ("Alpha Threshold", Float) = 0
        /*
          [BlendOp max] might work when my scene is not "pure white"
        */

        [Header(Wind)]  [Space]
    
        [Toggle(_HEIGHTSWAY_ON)] _UseHeightSway ("Enable Wind", Float) = 1
        
        //General Wind
        _WindDirection("Wind direction", Vector) = (1,0,0,0)
        _WindSpeed("Wind speed", Range(0,30)) = 1.0
        _WindStrength ("Wind Strength", Range(0,30)) = 0.0

        //Height Map
        _ObjectHeight("Object height",Float) = 4.0
        _WindHeightThreshold("Wind Height Threshold", Range(1,6)) = 2.5
        
        [Header(Wind Noise)]
        
        _NoiseScale("Noise scale",Range(0,50))=1
        _NoiseSpeed("Noise Speed",Float ) = 0.02
        _NoiseStrength("Noise Strength",Range(0,1) ) =0.05
        
        [Header(Leave Breathing)]
        [Toggle(_BREATHING_ON)] _UseBreathing ("Enable Breathing", Float) = 0
        //Breathing felling
        _BreathDirection("Breath Direction",Vector)=(0,0,0,0)
        _BreathSpeed("Breath Speed", Float) = 0.8
        _BreathAmount("Breath Amound", Range(0,0.1))=0.03
        
        [Header(Color)]
        //Gradient Coloring
        /*
        Logic
            * <-- Tip Color --------
           * *                      | --> Gradient (Top-Down, Linear)
          * * * <--- Base Color----

        */
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _TipColor("Tip Color",Color) = (0,0,0,1)
        _PlaceHolder("Place holder", Range(0.0,1.0)) = 0.5
        
        [Header(Shadow)]
        //Shadow Reciving
         [Toggle(_RECEVINGSHADOW)] _RecevingShadow ("Is Object Effect by Shadow", Float) = 1



    }
    SubShader
    {
        //Subshader layer
        cull Off
        LOD 100
        //Pass Layer(Main pass) 
        Pass
        {
            Name "Main Shader"
            Tags {"LightMode" = "ForwardBase" }
            
            CGPROGRAM
          
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog
            #pragma shader_feature _HEIGHTSWAY_ON
            #pragma shader_feature _BREATHING_ON
            
        
            #include "UnityCG.cginc"
            #include "Cgics/WindDisplacement.cginc"
            
            //Reciving Shadow
            #include "AutoLight.cginc" // This is to make the code more easy to measure the shadow for different light type
            #pragma multi_compile_fwdbase
            #pragma shader_feature _RECEVINGSHADOW

            //Gradien Color
            float4 _BaseColor;
            float4 _TipColor;
            float _PlaceHolder;
            
            float _RecevingShadow;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f //This is just a name, you don't have to change
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                SHADOW_COORDS(2)
                
                float4 pos: SV_POSITION; // change it because the name sapce of the Macro
               
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _CutOfThreshold;


            v2f vert(appdata v)
            {
                v2f o;

                v.vertex.xyz = ApplyWindDisplacement(v.vertex.xyz);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                
                UNITY_TRANSFER_FOG(o, o.pos);
                TRANSFER_SHADOW(o);

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.uv);

                //Cut the black off
                clip(col - _CutOfThreshold);

                //Apply Gradien Color   
                float gradientFactor = saturate(i.uv.y + (_PlaceHolder - 0.5) );
                float4 blendColor = lerp(_BaseColor, _TipColor, gradientFactor);
                
                //Apply Shadow
                #if defined (_RECEVINGSHADOW)
                float shadow = SHADOW_ATTENUATION(i);
                shadow = lerp(1.0,shadow,_RecevingShadow);
                blendColor.rgb *= shadow;
                #endif
                
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, blendColor);
                

                return blendColor;
            }
            ENDCG
            //Why not using fall back ? -> My shadow need to move and clip, Fallback just for static object
            
        }
        
        Pass
        {
          
            
            //Unity recored the tag
            Name "ShadowCaster"
            
            Tags
            {
               "LightMode" = "ShadowCaster"
            }
            
          
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature _HEIGHTSWAY_ON
            #pragma shader_feature _BREATHING_ON
            //Shadow caster
            #pragma multi_compile_shadowcaster

            #include "UnityCG.cginc"
            #include "Cgics/WindDisplacement.cginc"

            //Gradien Color
            float4 _BaseColor;
            float4 _TipColor;
            float _PlaceHolder;
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _CutOfThreshold;
            
            //-------------------------------------------------
            
            struct v2f //This is just a name, you don't have to change
            {
                float2 uv : TEXCOORD1;
              
                V2F_SHADOW_CASTER;
                
            };
            
            v2f vert(appdata_base v)
            {
                v2f o; //v2f 是上面那個struct
                v.vertex.xyz = ApplyWindDisplacement(v.vertex.xyz);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Cut of the shadow hole
                fixed4 col = tex2D(_MainTex, i.uv);
                clip(col - _CutOfThreshold);
                SHADOW_CASTER_FRAGMENT(i)
            }
            ENDCG
        }
    }

}