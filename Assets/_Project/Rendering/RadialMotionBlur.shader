Shader "Hidden/Padik/Radial Motion Blur"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Radial Motion Blur"
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _PadikRadialBlur;

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                float2 radial = uv - 0.5;
                float distanceFromCenter = length(radial);
                float radius = 2.0 * distanceFromCenter;
                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                if (radius <= _PadikRadialBlur.y)
                    return color;

                int samples = clamp((int)_PadikRadialBlur.z, 5, 7);
                float displacement = _PadikRadialBlur.x * smoothstep(_PadikRadialBlur.y, 1.0, radius);
                float2 stepUV = radial * (displacement / (distanceFromCenter * (samples - 1)));

                [loop]
                for (int tap = 1; tap < samples; ++tap)
                    color += SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv - stepUV * tap, 0);

                return color / samples;
            }
            ENDHLSL
        }
    }
}
