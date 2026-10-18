
Shader "Custom/LowPolyTerrain"
{
    Properties
    {
        _Color ("Terrain Color", Color) = (0.45, 0.65, 0.35, 1)
        _ShadowColor ("Shadow Color", Color) = (0.18, 0.22, 0.16, 1)
        _LightSteps ("Lighting Steps", Range(2, 5)) = 3
        _ShadowStrength ("Shadow Strength", Range(0, 1)) = 1
        _UseVertexColor ("Use Vertex Colors", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "LowPolyForward"
            Tags { "LightMode" = "UniversalForward" }

            Cull Off
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _ShadowColor;
                half _LightSteps;
                half _ShadowStrength;
                half _UseVertexColor;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;

                VertexPositionInputs pos =
                    GetVertexPositionInputs(input.positionOS.xyz);

                output.positionCS = pos.positionCS;
                output.positionWS = pos.positionWS;
                output.color = input.color;

                return output;
            }

            half4 Frag(
                Varyings input,
                FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC
            ) : SV_Target
            {
                // Calculate one normal per triangle face
                float3 normalWS = normalize(
                    cross(
                        ddy(input.positionWS),
                        ddx(input.positionWS)
                    )
                );

                // Correct the normal for back-facing triangles
                normalWS *= IS_FRONT_VFACE(face, 1.0, -1.0);

                // Main directional light and shadow sampling
                float4 shadowCoord =
                    TransformWorldToShadowCoord(input.positionWS);

                Light mainLight = GetMainLight(shadowCoord);

                half NdotL = saturate(
                    dot(normalWS, mainLight.direction)
                );

                // Quantize lighting for a faceted, stylized look
                half steps = max(_LightSteps, 2);
                half diffuse = floor(NdotL * steps) / (steps - 1);
                diffuse = saturate(diffuse);

                half shadow = lerp(
                    1.0h,
                    mainLight.shadowAttenuation,
                    _ShadowStrength
                );

                half lighting = diffuse * shadow;

                // Blend material color with vertex colors
                half3 baseColor = lerp(
                    _Color.rgb,
                    input.color.rgb,
                    _UseVertexColor
                );

                // Apply stylized shadows
                half3 finalColor = lerp(
                    _ShadowColor.rgb,
                    baseColor,
                    lighting
                );

                return half4(finalColor * mainLight.color, 1);
            }
            ENDHLSL
        }

        // Reuse URP's standard shadow-casting pass
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }

    FallBack Off
}
