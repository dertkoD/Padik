Shader "Hidden/Padik/Pickup Outline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        TEXTURE2D_X(_PickupMask);

        half4 _WeaponOutlineColor;
        half4 _HealthOutlineColor;
        float4 _PickupOutline;
        float2 _PickupGlow;
        float4 _PickupOutlineRegion;

        struct MaskAttributes
        {
            float3 positionOS : POSITION;
            float2 uv : TEXCOORD0;
            half4 color : COLOR;
        };

        struct MaskVaryings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            half alpha : TEXCOORD1;
            float depth : TEXCOORD2;
        };

        MaskVaryings MaskVertex(MaskAttributes input)
        {
            MaskVaryings output;
            VertexPositionInputs position = GetVertexPositionInputs(input.positionOS);
            output.positionCS = position.positionCS;
            output.depth = -position.positionVS.z;
            output.uv = input.uv;
            output.alpha = input.color.a;
            return output;
        }

        float EyeDepth(uint2 pixel)
        {
            float depth = LoadSceneDepth(pixel);
            return unity_OrthoParams.w > 0.5 ? LinearDepthToEyeDepth(depth) : LinearEyeDepth(depth, _ZBufferParams);
        }

        float DepthTolerance(float depth)
        {
            return max(0.006, depth * 0.001);
        }

        float2 WriteMask(MaskVaryings input, float kind)
        {
            clip(EyeDepth(uint2(input.positionCS.xy)) - input.depth + DepthTolerance(input.depth));
            return float2(kind, input.depth);
        }

        float2 WeaponMesh(MaskVaryings input) : SV_Target { return WriteMask(input, 1.0); }
        float2 HealthMesh(MaskVaryings input) : SV_Target { return WriteMask(input, 2.0); }

        void ClipSprite(MaskVaryings input)
        {
            clip(SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a * input.alpha - 0.1);
        }

        float2 WeaponSprite(MaskVaryings input) : SV_Target
        {
            ClipSprite(input);
            return WriteMask(input, 1.0);
        }

        float2 HealthSprite(MaskVaryings input) : SV_Target
        {
            ClipSprite(input);
            return WriteMask(input, 2.0);
        }

        struct ScreenVaryings { float4 positionCS : SV_POSITION; };

        ScreenVaryings ScreenVertex(uint vertexID : SV_VertexID)
        {
            ScreenVaryings output;
            output.positionCS = GetFullScreenTriangleVertexPosition(vertexID);
            return output;
        }

        half4 OutlineFragment(ScreenVaryings input) : SV_Target
        {
            float2 viewport = input.positionCS.xy / _PickupOutline.zw;
            float outerRadius = _PickupOutline.x + _PickupGlow.x;
            float2 padding = (outerRadius + 2.0) / _PickupOutline.zw;
            if (any(viewport < _PickupOutlineRegion.xy - padding) || any(viewport > _PickupOutlineRegion.zw + padding))
                return 0;

            int2 pixel = int2(input.positionCS.xy);
            float2 center = LOAD_TEXTURE2D_X(_PickupMask, pixel).rg;
            if (center.x > 0.0)
                return 0;

            float depth = EyeDepth(uint2(pixel));
            float radius = _PickupOutline.x;
            int search = (int)ceil(outerRadius);
            float best = outerRadius + 0.5;
            float kind = 0.0;
            float bestDepth = 1e10;
            int2 last = int2(_PickupOutline.zw) - 1;

            [loop] for (int y = -search; y <= search; ++y)
            {
                if (abs(y) > best)
                    continue;
                int span = (int)sqrt(max(0.0, best * best - y * y));
                [loop] for (int x = -span; x <= span; ++x)
                {
                    float distanceSquared = x * x + y * y;
                    if (distanceSquared > best * best || distanceSquared == 0)
                        continue;

                    int2 samplePixel = pixel + int2(x, y);
                    if (any(samplePixel < 0) || any(samplePixel > last))
                        continue;

                    float2 value = LOAD_TEXTURE2D_X(_PickupMask, samplePixel).rg;
                    if (value.x == 0.0 || value.y > depth + DepthTolerance(value.y))
                        continue;

                    float distance = sqrt(distanceSquared);
                    if (distance == best && value.y >= bestDepth)
                        continue;

                    best = distance;
                    bestDepth = value.y;
                    kind = value.x;
                }
            }

            half3 color = kind == 2.0 ? _HealthOutlineColor.rgb : _WeaponOutlineColor.rgb;
            float core = saturate(radius + 0.5 - best);
            float glow = _PickupGlow.y * (1.0 - smoothstep(0.0, max(0.001, _PickupGlow.x), best - radius));
            float opacity = _PickupGlow.x > 0.0 ? lerp(glow, 1.0, core) : core;
            return half4(color, kind > 0.0 ? _PickupOutline.y * opacity : 0.0);
        }
        ENDHLSL

        Pass
        {
            Name "Weapon Mesh Mask"
            ZWrite On
            ZTest LEqual
            HLSLPROGRAM
            #pragma vertex MaskVertex
            #pragma fragment WeaponMesh
            ENDHLSL
        }

        Pass
        {
            Name "Health Mesh Mask"
            ZWrite On
            ZTest LEqual
            HLSLPROGRAM
            #pragma vertex MaskVertex
            #pragma fragment HealthMesh
            ENDHLSL
        }

        Pass
        {
            Name "Weapon Sprite Mask"
            ZWrite On
            ZTest LEqual
            Cull Off
            HLSLPROGRAM
            #pragma vertex MaskVertex
            #pragma fragment WeaponSprite
            ENDHLSL
        }

        Pass
        {
            Name "Health Sprite Mask"
            ZWrite On
            ZTest LEqual
            Cull Off
            HLSLPROGRAM
            #pragma vertex MaskVertex
            #pragma fragment HealthSprite
            ENDHLSL
        }

        Pass
        {
            Name "Outline Composite"
            ZWrite Off
            ZTest Always
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma vertex ScreenVertex
            #pragma fragment OutlineFragment
            ENDHLSL
        }
    }
}
