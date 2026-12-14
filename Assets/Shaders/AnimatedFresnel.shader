Shader "The Locked Room/Animated Fresnel"
{
    Properties
    {
        _CoreColor ("Core", Color) = (0.025, 0.28, 0.50, 1)
        _RimColor ("Rim", Color) = (0.48, 1, 0.97, 1)
        _RimPower ("Rim sharpness", Range(0.5, 5)) = 1.6
        _PulseSpeed ("Pulse speed", Range(0, 6)) = 2.5
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }

        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _CoreColor;
                float4 _RimColor;
                float _RimPower;
                float _PulseSpeed;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings Vert(float3 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(normalOS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                float3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);

                // At the silhouette the normal is nearly perpendicular to the view.
                float rim = pow(1.0 - saturate(dot(N, V)), _RimPower);
                float pulse = 1.0 + 0.35 * sin(_Time.y * _PulseSpeed);
                float3 color = _CoreColor.rgb + _RimColor.rgb * rim * pulse * 2.5;
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
