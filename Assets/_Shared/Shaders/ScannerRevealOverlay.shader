Shader "Custom/Joey/Scanner Reveal Overlay"
{
    Properties
    {
        [Header(Reveal Shape)]
        [Enum(WorldHeight, 0, WorldRadius, 1)] _RevealShape ("Reveal Shape", Float) = 0
        _RadialMaxDistance ("Radial Maximum Distance", Range(1, 100)) = 25

        [Header(Scanner Reveal)]
        _RevealProgress ("Reveal Progress", Range(0, 1)) = 0
        _RevealColor ("Revealed Colour", Color) = (0.00, 0.55, 1.00, 1)
        _EdgeColor ("Scan Edge Colour", Color) = (0.10, 1.00, 1.00, 1)
        _BaseDarken ("Base Darken", Range(0, 1)) = 0.8
        _RevealFill ("Reveal Fill Brightness", Range(0, 1)) = 0.32
        _GlowIntensity ("Reveal Glow", Range(0, 5)) = 1.5
        _EdgeIntensity ("Edge Glow", Range(0, 8)) = 4
        _EdgeWidth ("Scan Edge Width", Range(0.005, 0.20)) = 0.055
        _RevealSoftness ("Reveal Softness", Range(0.001, 0.10)) = 0.02

        [Header(Procedural Technology Pattern)]
        _PatternScale ("Pattern Scale", Range(0.1, 30)) = 9
        _PatternThickness ("Pattern Line Thickness", Range(0.005, 0.15)) = 0.035
        _PatternSpeed ("Pattern Pulse Speed", Range(0, 5)) = 1.2

        [Header(Irregular Scan Boundary)]
        _NoiseScale ("Boundary Noise Scale", Range(0.1, 10)) = 3.5
        _NoiseStrength ("Boundary Noise Strength", Range(0, 0.30)) = 0.08

        [Header(World Height Mapping  set by ScannerRevealTarget)]
        _RevealMinY ("World Minimum Y", Float) = -0.5
        _RevealMaxY ("World Maximum Y", Float) = 0.5
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            
            Blend One OneMinusSrcAlpha
            Cull Back
            ZWrite Off
            ZTest LEqual
            Offset -1, -1

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            fixed4 _RevealColor;
            fixed4 _EdgeColor;

            float _RevealProgress;
            float _RevealShape;
            float _RadialMaxDistance;
            float _BaseDarken;
            float _RevealFill;
            float _GlowIntensity;
            float _EdgeIntensity;
            float _EdgeWidth;
            float _RevealSoftness;
            float _PatternScale;
            float _PatternThickness;
            float _PatternSpeed;
            float _NoiseScale;
            float _NoiseStrength;
            float _RevealMinY;
            float _RevealMaxY;

            // Supplied once per frame by ScannerRevealOrigin.
            float4 _ScannerOriginWS;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                UNITY_FOG_COORDS(2)
            };

            float Hash21(float2 value)
            {
                value = frac(value * float2(123.34, 456.21));
                value += dot(value, value + 45.32);
                return frac(value.x * value.y);
            }

            float ValueNoise(float2 position)
            {
                float2 cell = floor(position);
                float2 local = frac(position);
                float2 blend = local * local * (3.0 - 2.0 * local);

                float bottom = lerp(Hash21(cell), Hash21(cell + float2(1, 0)), blend.x);
                float top = lerp(Hash21(cell + float2(0, 1)), Hash21(cell + float2(1, 1)), blend.x);
                return lerp(bottom, top, blend.y);
            }

            // Anti-aliased procedural grid lines without a texture.
            float GridLines(float2 coordinates)
            {
                float2 gridUV = coordinates * _PatternScale;
                float2 cell = frac(gridUV);
                float2 distanceToLine = min(cell, 1.0 - cell);
                float2 antiAlias = max(fwidth(gridUV), 0.0001);
                float2 lines = 1.0 - smoothstep(
                    _PatternThickness, _PatternThickness + antiAlias, distanceToLine);
                return saturate(max(lines.x, lines.y));
            }

            // Blends three planar grids so the pattern wraps irregular 3D shapes.
            float TriplanarGrid(float3 position, float3 normal)
            {
                float3 weights = pow(abs(normal), 4.0);
                weights /= max(weights.x + weights.y + weights.z, 0.0001);

                return dot(float3(
                    GridLines(position.yz),
                    GridLines(position.xz),
                    GridLines(position.xy)), weights);
            }

            v2f vert(appdata input)
            {
                v2f output;
                output.pos = UnityObjectToClipPos(input.vertex);
                output.normalWS = UnityObjectToWorldNormal(input.normal);
                output.positionWS = mul(unity_ObjectToWorld, input.vertex).xyz;
                UNITY_TRANSFER_FOG(output, output.pos);
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirectionWS = normalize(_WorldSpaceCameraPos.xyz - input.positionWS);
                float isRadialReveal = step(0.5, _RevealShape);

                // World-height mode (resources): world Y mapped to 0..1 across the
                // combined bounds of every renderer in the object, so multi-part
                // models reveal bottom to top as one piece.
                float height01 = saturate(
                    (input.positionWS.y - _RevealMinY) / max(_RevealMaxY - _RevealMinY, 0.0001));
                float heightNoise = ValueNoise(input.positionWS.xz * _NoiseScale);

                // World-radius mode (environment): XZ distance from the scanner.
                float radial01 = distance(input.positionWS.xz, _ScannerOriginWS.xz)
                    / max(_RadialMaxDistance, 0.0001);
                float radialNoise = ValueNoise(input.positionWS.xz * (_NoiseScale * 0.15));

                float revealCoordinate = lerp(height01, radial01, isRadialReveal)
                    + (lerp(heightNoise, radialNoise, isRadialReveal) - 0.5) * _NoiseStrength;

                float revealMask = 1.0 - smoothstep(
                    _RevealProgress - _RevealSoftness,
                    _RevealProgress + _RevealSoftness,
                    revealCoordinate);
                revealMask *= smoothstep(0.0, 0.03, _RevealProgress);
                revealMask = lerp(
                    revealMask, 1.0,
                    smoothstep(0.97, 1.0, _RevealProgress) * (1.0 - isRadialReveal));

                float edgeMask = 1.0 - smoothstep(
                    _EdgeWidth * 0.35, _EdgeWidth, abs(revealCoordinate - _RevealProgress));
                edgeMask *= smoothstep(0.0, 0.04, _RevealProgress)
                    * (1.0 - smoothstep(0.96, 1.0, _RevealProgress));

                // World-space grid: same density and aligned lines on every part,
                // regardless of each mesh's import scale or rotation.
                float technologyGrid = TriplanarGrid(input.positionWS, normalWS);
                float pulse = 0.82 + 0.18 * sin(
                    (_Time.y * _PatternSpeed * 6.28318)
                    + lerp(height01, radial01, isRadialReveal) * 10.0);
                float fresnel = pow(1.0 - saturate(dot(normalWS, viewDirectionWS)), 3.0);

                float3 glow = _RevealColor.rgb * _GlowIntensity
                    * (_RevealFill + (technologyGrid * pulse) + (fresnel * 0.35));

                fixed4 col = fixed4(
                    glow * revealMask + _EdgeColor.rgb * _EdgeIntensity * edgeMask,
                    revealMask * _BaseDarken);

                fixed4 fogFade = 1.0;
                UNITY_APPLY_FOG_COLOR(input.fogCoord, fogFade, fixed4(0, 0, 0, 0));
                return col * fogFade.r;
            }
            ENDCG
        }
    }

    Fallback Off
}
