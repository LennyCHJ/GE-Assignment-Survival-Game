Shader "Custom/WorldSpaceSandGrassBlend"
{
    Properties
    {
        _SandTex ("Sand Texture", 2D) = "white" {}
        _GrassTex ("Grass Texture", 2D) = "white" {}
        _NoiseTex ("Noise Texture", 2D) = "white" {}
        _Scale ("World Projection Scale", Float) = 0.1
        _BlendSmoothness ("Blend Smoothness", Range(0.01, 1.0)) = 0.2
        _BlendHeight ("Blend Height Threshold", Float) = 0.0
    }

    SubShader
    {
        Tags 
        { 
            "RenderType"="Opaque" 
            "RenderPipeline"="UniversalPipeline" 
            "Queue"="Geometry+0" 
        }
        LOD 100
        
        // ... rest of your pass code ...

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS   : POSITION;
                float3 normalOS     : NORMAL;
                float2 uv           : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS   : SV_POSITION;
                float3 positionWS   : TEXCOORD1;
                float2 uv           : TEXCOORD0;
            };

            // Texture declarations
            Texture2D _SandTex;
            SamplerState sampler_SandTex;

            Texture2D _GrassTex;
            SamplerState sampler_GrassTex;

            Texture2D _NoiseTex;
            SamplerState sampler_NoiseTex;

            // Material properties batch
            CBUFFER_START(UnityPerMaterial)
                float _Scale;
                float _BlendSmoothness;
                float _BlendHeight;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // Use world XZ coordinates for seamless projection across objects
                float2 worldUV = input.positionWS.xz * _Scale;

                // Sample noise texture to create an organic, patchy transition
                float noise = _NoiseTex.Sample(sampler_NoiseTex, worldUV).r;

                // Combine world Y position with the noise factor
                float heightFactor = input.positionWS.y + (noise * 1.5);
                
                // Create a smooth transition mask using smoothstep
                float blend = smoothstep(_BlendHeight - _BlendSmoothness, _BlendHeight + _BlendSmoothness, heightFactor);

                // Sample textures (using standard UVs or world UVs depending on preference)
                half4 sandColor = _SandTex.Sample(sampler_SandTex, input.uv);
                half4 grassColor = _GrassTex.Sample(sampler_GrassTex, input.uv);

                // Lerp between sand and grass based on the calculated blend factor
                half4 finalColor = lerp(sandColor, grassColor, blend);

                return finalColor;
            }
            ENDHLSL
        }
    }
}