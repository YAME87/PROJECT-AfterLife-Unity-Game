Shader "Hidden/Kings/FilterEffect"
{
    Properties
    {
        //Receives the source image from Graphics.Blit; defaults to white if none is assigned.
        _MainTex ("Texture", 2D) = "white" {}
    }

    SubShader
    {
        // Render both sides of the full-screen surface
        // This is a full-screen post-process, so render it regardless of which side faces the camera.
        Cull Off
         //low oxygen is not the ture object in the scene, is just a screen color so does not write in depth
        ZWrite Off
        // always render the full screen effects 
        ZTest Always

        Pass //when unity execute Graphics.Blit(source, destination, material), it execute pass
        {
            CGPROGRAM
            #pragma vertex vert 
            #pragma fragment frag 
            #pragma target 3.0 //compile for Shader Model 3.0

            #include "UnityCG.cginc"

            sampler2D _BloodTex; //Blood image with a transparent background.
            float _DeathEffect; //0 hides the blood; 1 shows it.
            float _BloodOpacity; //Set from C#; use 0.5 for 50% opacity.

            sampler2D _MainTex; //Original camera 
            float _red_vignette_strength; //Controls the overall strength of the red vignette.
            float _PulseAmount; //controls how much the red vignette grows stronger and weaker during each pulse.
            float _PulseSpeed; // how quickly the red vignette pulse 每秒完成多少次加深/减弱循环

            struct vertIn
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct vertOut
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            vertOut vert(vertIn input)
            {
                vertOut output;

                output.vertex = UnityObjectToClipPos(input.vertex); //where should the vertex locate in the screenplay

                output.uv = input.uv;

                return output;
            }

            fixed4 frag(vertOut input) : SV_Target
            {
                float2 uv = input.uv;

                float aspect = _ScreenParams.x / _ScreenParams.y; //1920/1080

                float2 centered = uv - 0.5; //Move the UV center to the middle of the screen
                centered.x *= aspect; //adjust the width so the red vignette is not stretched.
                //normally it is a (1,1) square, but this is 1920*1080 so it need to strech in horizontal aspect 


                // Maximum distance from the screen center to a corner.
                float maximumRadius = length(float2(0.5 * aspect, 0.5)); 
                // length(centered): Distance from the current pixel to the screen center.
                float radius = length(centered)/maximumRadius;
                //normalization, for smoothstep
                


                // Find which direction this pixel is from the screen center, so red edge can ripple around the screen
                float angle = atan2(centered.y, centered.x);
                //Add a moving waves make the circle not perfect
                float distortion = sin(angle * 7.0 + _Time.y * 0.55) * 0.038; 
                // a sin value
                // 7.0 number of first wave, 0.55 speed of first wave, 0.038 height of first wave
                // shape an edge to smooth the edge of the red vignette
                float edge = smoothstep((0.48 + distortion), 0.98, radius);
                // inside 0.48+distortion, edge = 0
                // between 0.48+distortion and 0.98, increase smoothly from 0-1
                // red vegnitte begins to show, red vegnitte totally shows, distance between pixel to center
                // a edge mask: 0 -> no red 0.5 half red

                fixed4 color = tex2D(_MainTex, uv); //original current color of UV in camera

                float pulse = 1.0 + sin(_Time.y * _PulseSpeed* 6) * _PulseAmount; 
                //base on time, define the strength of red vegnitte (Strong/weak)

                float strength = saturate(edge * _red_vignette_strength * pulse); 
                //final strength, Combine the edge mask, overall red strength, and pulse into a value from 0 to 1.

                float3 redTint = color.rgb * float3(1.18, 0.42, 0.42) + float3(0.19, 0.0, 0.0); //Red color 

                color.rgb = lerp(color.rgb,redTint,strength);

                //Overlay blood after the low-oxygen effect, preserving the scene alpha.
                fixed4 blood = tex2D(_BloodTex, uv);
                float opacity = saturate(blood.a * _DeathEffect * _BloodOpacity); //blood.a blood opacity
                color.rgb = lerp(color.rgb, blood.rgb, opacity);
                return color;
            }

            ENDCG
        }
    }
}


//https://www.valenzacarias.com.ar/shaders/
//https://discussions.unity.com/t/damage-full-screen-red-color-with-burn-blend-effect/817024
//https://github.com/Bapho/reshade-shaders/blob/master/Shaders/VHSPro.fx
//https://docs.unity3d.com/ScriptReference/Graphics.Blit.html
//https://gamedev.stackexchange.com/questions/169233/show-sprites-on-overlap-shader-graph-2d
//https://agatedragon.blog/2024/01/15/shadertoy-vignette/