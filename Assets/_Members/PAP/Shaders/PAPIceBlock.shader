// 무언가를 가둔 두꺼운 얼음 덩이. 뒤에 있는 것이 굴절되어 뿌옇게 비치고, _Melt가 커지면 위에서부터 얇아지며 녹아 내린다
Shader "PAP/IceBlock"
{
    Properties
    {
        _Tint ("Tint", Color) = (0.50, 0.72, 0.80, 1)
        _Frost ("Frost", Color) = (0.74, 0.84, 0.90, 1)
        _Height ("Height", Float) = 4.6
        _Melt ("Melt", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-8" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "PAPCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint, _Frost;
                float _Height, _Melt;
            CBUFFER_END
            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; };
            struct Varyings { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float3 place : TEXCOORD2; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.place = v.pos.xyz;
                // 녹을수록 부피가 안쪽으로 줄어든다
                float3 local = v.pos.xyz * float3(1.0 - 0.10 * _Melt, 1.0 - 0.12 * _Melt, 1.0 - 0.18 * _Melt);
                o.world = TransformObjectToWorld(local);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.pos = TransformWorldToHClip(o.world);
                return o;
            }

            float Cloud(float2 p)
            {
                return ValueNoise(p) * 0.5 + ValueNoise(p * 2.13 + 7.0) * 0.27 + ValueNoise(p * 4.37 + 3.0) * 0.15 + ValueNoise(p * 9.1 + 11.0) * 0.08;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 p = float2(i.place.x + i.place.z * 0.7, i.place.y - i.place.z * 0.5);

                // 녹은 물이 줄줄 흘러내린 자국을 따라 들쭉날쭉하게 사라진다
                float run = Cloud(float2(p.x * 2.6, p.y * 0.35)) - 0.5;
                float left = lerp(_Height + 0.6, -0.8, _Melt) - i.place.y + run * 1.6 * saturate(_Melt * 6.0);
                clip(left);
                float thin = smoothstep(0.0, 1.1, left);

                float3 view = GetWorldSpaceNormalizeViewDir(i.world);
                float3 wave = float3(Cloud(p * 1.7) - 0.5, Cloud(p * 1.7 + 19.0) - 0.5, Cloud(p * 1.7 + 43.0) - 0.5);
                float3 n = SafeNormal(i.normal + wave * 0.75);

                // 뒤에 갇힌 것. 두꺼운 곳일수록 크게 꺾이고 흐리다
                float2 screen = GetNormalizedScreenSpaceUV(i.pos), bend = mul((float3x3)UNITY_MATRIX_V, n).xy * 0.035 * thin;
                float3 behind = 0;
                for (int k = 0; k < 8; k++)
                {
                    float angle = k * 0.785 + Hash21(floor(p * 40.0)) * 0.7;
                    behind += SampleSceneColor(screen + bend + float2(cos(angle) * _ScreenParams.y / _ScreenParams.x, sin(angle)) * (0.003 + (k % 2) * 0.005) * thin) / 8.0;
                }

                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float3 sun = light.color * light.shadowAttenuation;
                float frost = smoothstep(0.40, 0.74, Cloud(p * 0.9 + 60.0)) * 0.42 + smoothstep(0.45, 0.95, i.normal.y) * 0.45;
                // 속의 금과 갇힌 공기 방울
                float2 q = p * 0.85 + wave.xy * 1.6 + view.xy * 0.2;
                float crack = (1.0 - smoothstep(0.0, 0.05, CellEdge(q, 0.0))) * smoothstep(0.42, 0.6, Cloud(p * 0.7 + 17.0));
                float2 cell = floor(p * 5.0), spot = Hash22(cell);
                float bubble = (1.0 - smoothstep(0.04, 0.09, length(frac(p * 5.0) - 0.2 - spot * 0.6))) * step(0.70, Hash21(cell + 5.0));
                frost = saturate(frost + crack * 0.38 + bubble * 0.22) * thin;

                float3 body = _Tint.rgb * (sun * 0.24 + float3(0.12, 0.17, 0.22));
                float3 color = lerp(behind * lerp(1.0, _Tint.rgb * 1.25, thin), body, 0.34 * thin);
                color = lerp(color, _Frost.rgb * (sun * (0.22 + 0.42 * saturate(dot(n, light.direction))) + float3(0.24, 0.30, 0.38)), frost);

                float fresnel = 0.03 + 0.97 * pow(1.0 - saturate(dot(n, view)), 5.0);
                color += fresnel * float3(0.34, 0.44, 0.56) * (1.0 - frost);
                color += pow(saturate(dot(n, SafeNormal(view + light.direction))), 180.0) * sun * 0.9;
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
