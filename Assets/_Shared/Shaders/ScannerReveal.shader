Shader "Custom/Joey/Scanner Reveal"
{
    Properties
    {
        _MainTex ("Base Texture", 2D) = "white" {}
        _BaseColor ("Base Colour", Color) = (0.18, 0.20, 0.23, 1)

        [Header(Reveal Shape)]
        [Enum(ObjectHeight, 0, WorldRadius, 1)] _RevealShape ("Reveal Shape", Float) = 0
        _RadialMaxDistance ("Radial Maximum Distance", Range(1, 100)) = 25

        [Header(Scanner Reveal)]
        _RevealProgress ("Reveal Progress", Range(0, 1)) = 0
        _RevealColor ("Revealed Colour", Color) = (0.00, 0.55, 1.00, 1)
        _EdgeColor ("Scan Edge Colour", Color) = (0.10, 1.00, 1.00, 1)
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

        [Header(Object Height Mapping)]
        _RevealMinY ("Object Minimum Y", Float) = -0.5
        _RevealMaxY ("Object Maximum Y", Float) = 0.5
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode" = "ForwardBase" }

            Cull Back
            ZWrite On

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog

            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;

            fixed4 _BaseColor;
            fixed4 _RevealColor;
            fixed4 _EdgeColor;

            float _RevealProgress;
            float _RevealShape;
            float _RadialMaxDistance;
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

            // Supplied once per frame by ScannerRevealOrigin. This global value
            // allows environment materials to expand from the player's position.
            float4 _ScannerOriginWS;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                float3 positionOS : TEXCOORD3;
                float3 normalOS : TEXCOORD4;
                SHADOW_COORDS(5)
                UNITY_FOG_COORDS(6)
            };

            // Small procedural value-noise function. It replaces a sampled noise
            // texture, keeping this prototype lightweight and self-contained.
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

                float bottomLeft = Hash21(cell);
                float bottomRight = Hash21(cell + float2(1.0, 0.0));
                float topLeft = Hash21(cell + float2(0.0, 1.0));
                float topRight = Hash21(cell + float2(1.0, 1.0));

                float bottom = lerp(bottomLeft, bottomRight, blend.x);
                float top = lerp(topLeft, topRight, blend.x);
                return lerp(bottom, top, blend.y);
            }

            // Produces anti-aliased procedural grid lines without a texture.
            float GridLines(float2 coordinates)
            {
                float2 gridUV = coordinates * _PatternScale;
                float2 cell = frac(gridUV);
                float2 distanceToLine = min(cell, 1.0 - cell);
                float2 antiAlias = max(fwidth(gridUV), float2(0.0001, 0.0001));
                float2 lines = 1.0 - smoothstep(
                    _PatternThickness,
                    _PatternThickness + antiAlias,
                    distanceToLine
                );
                return saturate(max(lines.x, lines.y));
            }

            // Blends three planar grids so the pattern remains visible around an
            // irregular 3D resource rather than only on its top-facing polygons.
            float TriplanarGrid(float3 positionOS, float3 normalOS)
            {
                float3 weights = pow(abs(normalOS), 4.0);
                weights /= max(weights.x + weights.y + weights.z, 0.0001);

                float xProjection = GridLines(positionOS.yz);
                float yProjection = GridLines(positionOS.xz);
                float zProjection = GridLines(positionOS.xy);

                return dot(float3(xProjection, yProjection, zProjection), weights);
            }

            v2f vert(appdata input)
            {
                v2f output;
                output.pos = UnityObjectToClipPos(input.vertex);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.normalWS = UnityObjectToWorldNormal(input.normal);
                output.positionWS = mul(unity_ObjectToWorld, input.vertex).xyz;
                output.positionOS = input.vertex.xyz;
                output.normalOS = normalize(input.normal);
                TRANSFER_SHADOW(output)
                UNITY_TRANSFER_FOG(output, output.pos);
                return output;
            }

            fixed4 frag(v2f input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirectionWS = normalize(_WorldSpaceCameraPos.xyz - input.positionWS);

                // Lightweight forward lighting keeps the unrevealed material
                // readable while remaining suitable for WebGL.
                float3 lightDirectionWS = normalize(UnityWorldSpaceLightDir(input.positionWS));
                float shadowAttenuation = SHADOW_ATTENUATION(input);
                float diffuse = saturate(dot(normalWS, lightDirectionWS));
                float3 ambient = ShadeSH9(float4(normalWS, 1.0));

                fixed3 textureColor = tex2D(_MainTex, input.uv).rgb;
                float3 baseAlbedo = textureColor * _BaseColor.rgb;
                float3 baseLighting = ambient + (_LightColor0.rgb * diffuse * shadowAttenuation);
                float3 baseSurface = baseAlbedo * max(baseLighting, float3(0.12, 0.12, 0.12));

                // Map object-space height into 0..1 so Reveal Progress can move
                // predictably from the bottom to the top of the resource.
                float heightRange = max(_RevealMaxY - _RevealMinY, 0.0001);
                float height01 = saturate((input.positionOS.y - _RevealMinY) / heightRange);

                // Object-height mode is used by individual resources.
                float heightBoundaryNoise = ValueNoise(input.positionOS.xz * _NoiseScale);
                float distortedHeight = height01
                    + ((heightBoundaryNoise - 0.5) * _NoiseStrength);

                // World-radius mode is used by ground or environment surfaces.
                // Distance is calculated only on XZ so hills and cliffs share one
                // coherent outward-moving scan wave.
                float radialDistance = distance(
                    input.positionWS.xz,
                    _ScannerOriginWS.xz
                );
                float radialDistance01 = radialDistance / max(_RadialMaxDistance, 0.0001);
                float radialBoundaryNoise = ValueNoise(
                    input.positionWS.xz * (_NoiseScale * 0.15)
                );
                float distortedRadius = radialDistance01
                    + ((radialBoundaryNoise - 0.5) * _NoiseStrength);

                float isRadialReveal = step(0.5, _RevealShape);
                float revealCoordinate = lerp(
                    distortedHeight,
                    distortedRadius,
                    isRadialReveal
                );

                float baseRevealMask = 1.0 - smoothstep(
                    _RevealProgress - _RevealSoftness,
                    _RevealProgress + _RevealSoftness,
                    revealCoordinate
                );

                // Both modes begin fully hidden. Height mode becomes completely
                // revealed at 1; radial mode intentionally stops at its max radius.
                baseRevealMask *= smoothstep(0.0, 0.03, _RevealProgress);
                float heightRevealMask = lerp(
                    baseRevealMask,
                    1.0,
                    smoothstep(0.97, 1.0, _RevealProgress)
                );
                float revealMask = lerp(
                    heightRevealMask,
                    baseRevealMask,
                    isRadialReveal
                );

                float distanceToEdge = abs(revealCoordinate - _RevealProgress);
                float edgeMask = 1.0 - smoothstep(_EdgeWidth * 0.35, _EdgeWidth, distanceToEdge);
                float scanIsMoving = smoothstep(0.0, 0.04, _RevealProgress)
                    * (1.0 - smoothstep(0.96, 1.0, _RevealProgress));
                edgeMask *= scanIsMoving;

                // Environment grids use world space so neighbouring meshes line up.
                // Resource grids remain in object space and follow the object.
                float3 patternPosition = lerp(
                    input.positionOS,
                    input.positionWS,
                    isRadialReveal
                );
                float3 patternNormal = normalize(lerp(
                    input.normalOS,
                    normalWS,
                    isRadialReveal
                ));
                float technologyGrid = TriplanarGrid(patternPosition, patternNormal);
                float patternPhase = lerp(
                    height01,
                    radialDistance01,
                    isRadialReveal
                );
                float pulse = 0.82 + 0.18 * sin(
                    (_Time.y * _PatternSpeed * 6.28318) + (patternPhase * 10.0)
                );

                // A small Fresnel term helps the scanned object read clearly at
                // grazing angles without turning this into a lighting-theme shader.
                float fresnel = pow(1.0 - saturate(dot(normalWS, viewDirectionWS)), 3.0);

                float3 revealedSurface = baseSurface * 0.20;
                revealedSurface += _RevealColor.rgb * _GlowIntensity
                    * (_RevealFill + (technologyGrid * pulse) + (fresnel * 0.35));

                float3 finalColor = lerp(baseSurface, revealedSurface, revealMask);
                finalColor += _EdgeColor.rgb * _EdgeIntensity * edgeMask;

                fixed4 outputColor = fixed4(finalColor, 1.0);
                UNITY_APPLY_FOG(input.fogCoord, outputColor);
                return outputColor;
            }
            ENDCG
        }
    }

    Fallback "Diffuse"
}
