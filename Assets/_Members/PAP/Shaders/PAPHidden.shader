// 나무나 건물에 가려진 거북이와 물건을 검은 점무늬로 비춰 보인다. 구슬은 희고 검게 깜빡인다.
// 눈에 보이는 몸은 PAPSurface가 스텐실에 표시해 두므로 그 자리에는 그리지 않는다.
Shader "PAP/Hidden"
{
    Properties
    {
        _Color ("Color", Color) = (0.015, 0.015, 0.03, 1)
        _Rim ("Rim", Color) = (0.10, 0.12, 0.16, 1)
        _Fill ("Fill", Range(0, 1)) = 0.72
        _MinGap ("Min Gap (m)", Float) = 0.45
        [Toggle] _Blink ("희고 검게 깜빡임", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+60" }
        Pass
        {
            Name "Hidden"
            Tags { "LightMode"="UniversalForward" }
            ZTest Always
            ZWrite Off
            Cull Back
            Stencil { Ref 8 ReadMask 8 WriteMask 8 Comp NotEqual Pass Replace }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color, _Rim;
                float _Fill, _MinGap, _Blink;
            CBUFFER_END
            float _PAPShowHidden;

            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; };
            struct Varyings { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.pos.xyz);
                o.pos = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                clip(_PAPShowHidden - 0.5);

                // 발목을 덮는 풀처럼 바로 앞의 얇은 것은 가린 것으로 치지 않는다
                float scene = LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(i.pos)), _ZBufferParams);
                float self = LinearEyeDepth(i.world, UNITY_MATRIX_V);
                clip(self - scene - _MinGap);

                // 4x4 점무늬. 두 픽셀씩 묶어 또렷하게 보인다
                static const float bayer[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
                uint2 cell = uint2(i.pos.xy * 0.5) % 4;
                clip(_Fill - (bayer[cell.y * 4 + cell.x] + 0.5) / 16.0);

                float rim = pow(1.0 - saturate(dot(normalize(i.normal), GetWorldSpaceNormalizeViewDir(i.world))), 2.5);
                if (_Blink > 0.5)
                {
                    // 구슬: 흰색과 검은색을 오가고, 테두리는 늘 반대 색이라 어떤 배경에서도 보인다
                    float white = smoothstep(-0.35, 0.35, sin(_Time.y * 5.5));
                    return half4(lerp(white, 1.0 - white, smoothstep(0.3, 0.55, rim)).xxx, 1);
                }

                return half4(lerp(_Color.rgb, _Rim.rgb, rim), 1);
            }
            ENDHLSL
        }
    }
}
