// 화산의 열기. 화면 전체를 덮는 판 하나가 뒤의 그림을 아지랑이처럼 흔들고, 땅에서 피어오르는 붉은 기운을 얹는다.
// 물과 유리처럼 비치는 것은 뒤 그림에 담기지 않으므로, 그림을 통째로 바꾸지 않고 흔들린 만큼의 차이만 더하고 뺀다.
// 거북이 둘레는 약하게 흔들려서 풀고 있는 판은 또렷하다. 세기는 WorldAir가 넣는다.
Shader "PAP/Heat"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+39" }
        Blend One One
        ZTest Always
        ZWrite Off
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
        #include "PAPCommon.hlsl"

        // 화면 높이에 견준 흔들림 폭, 거북이 곁에 남기는 세기, 붉은 기운의 밝기
        #define SWAY 0.006
        #define NEAR_SHARE 0.55
        #define GLOW 0.2

        float4 _PAPFogShape;
        float4 _PAPFogFocus;
        float _PAPHeat;

        struct Varyings { float4 pos : SV_POSITION; };

        Varyings vert(float4 pos : POSITION)
        {
            Varyings o;
            o.pos = float4(pos.xy * 2.0, UNITY_NEAR_CLIP_VALUE, 1.0);
            return o;
        }

        float3 WorldAt(float2 uv)
        {
            float depth = SampleSceneDepth(uv);
            #if !UNITY_REVERSED_Z
            depth = depth * 2.0 - 1.0;
            #endif
            return ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);
        }

        // 흔들린 그림에서 제 그림을 뺀 차이
        float3 Shift(float2 uv, out float ring, out float low)
        {
            float3 world = WorldAt(uv);
            ring = smoothstep(_PAPFogShape.x * 0.6, _PAPFogShape.y, distance(world, _PAPFogFocus.xyz));
            // 바다 위는 비운다. 물속 바위의 테두리가 검은 줄로 비치고, 붉은 빛이 물빛과 섞여 보라로 뜬다
            float land = smoothstep(-0.7, 0.05, world.y);
            low = exp(-max(world.y - _PAPFogFocus.y, 0.0) * 0.16) * land;

            float aspect = _ScreenParams.x / _ScreenParams.y, time = _Time.y;
            // 결은 옆으로 넓고, 위로 빠르게 피어오른다
            float2 wave = float2(uv.x * aspect * 13.0, uv.y * 24.0 - time * 2.6);
            float2 fine = float2(uv.x * aspect * 30.0 + 9.0, uv.y * 46.0 - time * 4.4);
            float2 sway = float2(ValueNoise(wave) + ValueNoise(fine) * 0.5, ValueNoise(wave + 17.3) + ValueNoise(fine + 5.1) * 0.5) - 0.75;
            sway *= float2(1.0 / aspect, 0.6) * SWAY * 2.0 * land * _PAPHeat * lerp(NEAR_SHARE, 1.0, ring);
            // 흔들린 자리가 바다면 물 밑이 비쳐 바위 가장자리에 흰 테가 생긴다
            float2 to = saturate(uv + sway);
            return (SampleSceneColor(to) - SampleSceneColor(uv)) * smoothstep(-0.7, 0.05, WorldAt(to).y);
        }
        ENDHLSL

        Pass
        {
            Name "HeatAdd"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            half4 frag(Varyings i) : SV_Target
            {
                clip(_PAPHeat - 0.004);
                float2 uv = GetNormalizedScreenSpaceUV(i.pos);
                float ring, low;
                float3 shift = Shift(uv, ring, low);
                // 불길처럼 세로로 길게 일렁이는 붉은 기운
                float aspect = _ScreenParams.x / _ScreenParams.y, time = _Time.y;
                float2 tongue = float2(uv.x * aspect * 5.0 + ValueNoise(float2(uv.y * 5.0 - time * 0.9, 3.0)) * 1.4, uv.y * 2.4 - time * 0.42);
                float rise = ValueNoise(tongue) * 0.65 + ValueNoise(tongue * 2.4 + 11.0) * 0.35;
                float glow = smoothstep(0.38, 0.8, rise) * lerp(0.12, 1.0, ring) * low * GLOW * _PAPHeat;
                return half4(max(shift, 0.0) + float3(1.0, 0.2, 0.05) * glow, 0.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "HeatTake"
            Tags { "LightMode"="UniversalForwardOnly" }
            BlendOp RevSub

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            half4 frag(Varyings i) : SV_Target
            {
                clip(_PAPHeat - 0.004);
                float ring, low;
                return half4(max(-Shift(GetNormalizedScreenSpaceUV(i.pos), ring, low), 0.0), 0.0);
            }
            ENDHLSL
        }
    }
}
