// 정점 색 위에 붓질 질감을 세 방향에서 입히는 손그림 셰이더.
// 정점 색의 알파는 발광 세기(0 = 발광 없음), UV.x는 물이 들어온 뒤 초록이 되는 정도.
Shader "PAP/Toon"
{
    Properties
    {
        _BrushTex ("Brush (R 붓질, G 바위 결, BA 기울기)", 2D) = "gray" {}
        _Gloss ("Gloss", Range(0, 1)) = 0
        _Brush ("Brush Amount", Range(0, 1)) = 0.5
        _Bump ("Bump", Range(0, 1)) = 0.35
        _Dissolve ("Dissolve", Range(0, 1)) = 0
        _Bloom ("Bloom", Range(0, 1)) = 0
        [HideInInspector] _StencilMark ("Stencil Mark", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "PAPCommon.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BrushTex_ST;
            float _Gloss, _Brush, _Bump, _Dissolve, _Bloom;
        CBUFFER_END
        void ClipDissolve(float2 pixel)
        {
            clip(frac(52.9829189 * frac(dot(pixel, float2(0.06711056, 0.00583715)))) - _Dissolve + 0.001);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            // 거북이와 물건만 _StencilMark = 8. 가려진 부분을 그리는 PAPHidden이 이 표시를 본다
            Stencil { Ref [_StencilMark] WriteMask 8 Comp Always Pass Replace }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            TEXTURE2D(_BrushTex); SAMPLER(sampler_BrushTex);

            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float bloom : TEXCOORD2; float4 color : COLOR; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.pos.xyz);
                o.pos = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.color = v.color;
                o.bloom = v.uv.x;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                ClipDissolve(i.pos.xy);
                float3 n = SafeNormal(i.normal);
                float3 albedo = pow(max(i.color.rgb, 0), 2.2);

                // 세 방향 투영
                float3 w = pow(abs(n), 4.0);
                w /= w.x + w.y + w.z;
                float4 tx = SAMPLE_TEXTURE2D(_BrushTex, sampler_BrushTex, i.world.zy * 0.17);
                float4 ty = SAMPLE_TEXTURE2D(_BrushTex, sampler_BrushTex, i.world.xz * 0.17);
                float4 tz = SAMPLE_TEXTURE2D(_BrushTex, sampler_BrushTex, i.world.xy * 0.17);
                float4 fx = SAMPLE_TEXTURE2D(_BrushTex, sampler_BrushTex, i.world.zy * 0.53 + 0.37);
                float4 fy = SAMPLE_TEXTURE2D(_BrushTex, sampler_BrushTex, i.world.xz * 0.53 + 0.37);
                float4 fz = SAMPLE_TEXTURE2D(_BrushTex, sampler_BrushTex, i.world.xy * 0.53 + 0.37);
                float4 big = tx * w.x + ty * w.y + tz * w.z;
                float4 fine = fx * w.x + fy * w.y + fz * w.z;
                float brush = big.r * 0.6 + fine.r * 0.4 - 0.5;

                // 물이 들어온 뒤 물가가 초록으로 바뀐다
                float green = saturate((i.bloom * 1.35 + brush * 0.7) * _Bloom) * step(0.02, i.bloom) * smoothstep(0.55, 0.85, n.y);
                albedo = lerp(albedo, lerp(float3(0.085, 0.17, 0.035), float3(0.23, 0.33, 0.07), saturate(big.r)), green);

                albedo *= 1.0 + brush * _Brush * 1.5;
                albedo = lerp(albedo, albedo * float3(1.16, 1.0, 0.78), saturate(brush * 2.0) * _Brush);
                albedo = lerp(albedo, albedo * float3(0.84, 0.96, 1.18), saturate(-brush * 2.0) * _Brush);

                // 가파른 면에는 바위 결
                float cliff = 1.0 - smoothstep(0.45, 0.8, abs(n.y));
                float strata = SAMPLE_TEXTURE2D(_BrushTex, sampler_BrushTex, float2((i.world.x + i.world.z) * 0.07, i.world.y * 0.23)).g;
                albedo *= lerp(1.0, 0.62 + strata * 0.72, cliff * _Brush);

                float2 gx = fx.ba - 0.5, gy = ty.ba + fy.ba - 1.0, gz = fz.ba - 0.5;
                n = SafeNormal(n + _Bump * (float3(0, gx.y, gx.x) * w.x + float3(gy.x, 0, gy.y) * w.y + float3(gz.x, gz.y, 0) * w.z));

                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float ndl = dot(n, light.direction);
                float lit = smoothstep(-0.02, 0.62, ndl + brush * 0.22) * light.shadowAttenuation;

                float ao = 1.0;
                #if defined(_SCREEN_SPACE_OCCLUSION)
                ao = SampleAmbientOcclusion(GetNormalizedScreenSpaceUV(i.pos));
                #endif

                // 하늘빛과 땅에서 튀는 따뜻한 빛
                float3 ambient = lerp(float3(0.15, 0.13, 0.17), float3(0.21, 0.29, 0.42), n.y * 0.5 + 0.5);
                float3 result = albedo * (light.color * lit + ambient * ao);

                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.world;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.pos);
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light extra = GetAdditionalLight(lightIndex, i.world);
                    result += albedo * extra.color * (extra.distanceAttenuation * (saturate(dot(n, extra.direction)) * 0.8 + 0.2));
                LIGHT_LOOP_END
                #endif

                float3 view = GetWorldSpaceNormalizeViewDir(i.world);
                float rim = pow(1.0 - saturate(dot(n, view)), 4.0) * saturate(n.y + 0.3) * lit;
                result += rim * light.color * albedo * 0.3;

                float spec = pow(saturate(dot(n, normalize(view + light.direction))), 70.0) * lit;
                result += _Gloss * (spec * light.color * 1.4 + pow(1.0 - saturate(dot(n, view)), 3.0) * float3(0.35, 0.5, 0.62));

                result += pow(max(i.color.rgb, 0), 2.2) * i.color.a * 2.5;

                // 멀수록 옅게 바랜다
                float haze = saturate((distance(_WorldSpaceCameraPos, i.world) - 45.0) / 650.0) * 0.5;
                result = lerp(result, float3(0.36, 0.50, 0.60), haze);
                return half4(result, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; };
            float4 vert(Attributes v) : SV_POSITION
            {
                float3 world = TransformObjectToWorld(v.pos.xyz);
                float3 normal = TransformObjectToWorldNormal(v.normal);
                float4 clip = TransformWorldToHClip(ApplyShadowBias(world, normal, _LightDirection));
                return ApplyShadowClamping(clip);
            }
            half4 frag(float4 pos : SV_POSITION) : SV_Target { ClipDissolve(pos.xy); return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(float4 pos : POSITION) : SV_POSITION { return TransformObjectToHClip(pos.xyz); }
            half4 frag(float4 pos : SV_POSITION) : SV_Target { ClipDissolve(pos.xy); return pos.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; };
            struct Varyings { float4 pos : SV_POSITION; float3 normal : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(v.pos.xyz);
                o.normal = TransformObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(Varyings i) : SV_Target { ClipDissolve(i.pos.xy); return half4(SafeNormal(i.normal), 0); }
            ENDHLSL
        }
    }
}
