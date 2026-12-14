Shader "The Locked Room/Lambert Blinn-Phong"
{
    Properties
    {
        _BaseColor ("Surface", Color) = (0.25, 0.85, 0.76, 1)
        _SpecColor ("Highlight", Color) = (0.9, 1, 0.98, 1)
        _Shininess ("Shininess", Range(2, 128)) = 48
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
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _SpecColor;
                float _Shininess;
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

            float3 ShadeLight(Light light, float3 N, float3 V)
            {
                float3 L = normalize(light.direction);
                float diffuse = saturate(dot(N, L));
                if (diffuse <= 0.0) return 0;

                // The halfway direction lies between the light and the viewer.
                float3 H = SafeNormalize(L + V);
                float specular = pow(saturate(dot(N, H)), _Shininess);
                float3 surface = _BaseColor.rgb * diffuse + _SpecColor.rgb * specular;
                return surface * light.color * light.distanceAttenuation;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                float3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                float3 color = _BaseColor.rgb * SampleSH(N);
                color += ShadeLight(GetMainLight(), N, V);

                // URP uses the screen position to find nearby lights in Forward+.
                #if defined(_ADDITIONAL_LIGHTS)
                    InputData inputData = (InputData)0;
                    inputData.positionWS = input.positionWS;
                    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                    uint count = GetAdditionalLightsCount();
                    LIGHT_LOOP_BEGIN(count)
                        Light lamp = GetAdditionalLight(lightIndex, input.positionWS);
                        color += ShadeLight(lamp, N, V);
                    LIGHT_LOOP_END
                #endif

                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
