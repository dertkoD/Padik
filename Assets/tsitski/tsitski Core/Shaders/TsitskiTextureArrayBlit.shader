Shader "Hidden/tsitski/Texture Array Blit"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _Mode("Mode", Float) = 0
    }

    SubShader
    {
        Pass
        {
            ZTest Always
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex BlitVertex
            #pragma fragment BlitFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float _Mode;

            struct BlitAttributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct BlitVaryings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            BlitVaryings BlitVertex(BlitAttributes input)
            {
                BlitVaryings output;
                output.positionCS = mul(UNITY_MATRIX_MVP, float4(input.positionOS.xyz, 1.0));
                output.uv = input.uv;
                return output;
            }

            float4 BlitFragment(BlitVaryings input) : SV_Target
            {
                float4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                if (_Mode > 0.5)
                {
                    float3 normal = UnpackNormalMapRGorAG(color, 1.0);
                    return float4(1.0, normal.y * 0.5 + 0.5, 1.0, normal.x * 0.5 + 0.5);
                }
                return color;
            }
            ENDHLSL
        }
    }
}
