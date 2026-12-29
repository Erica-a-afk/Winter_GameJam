// 잎과 풀. 양면으로 보이고 바람에 흔들리며 햇빛이 살짝 비친다.
// 정점 색의 알파는 흔들리는 정도. UV가 2 이상이면 잔가지 그림에서 잎 모양을 오려 낸다.
Shader "PAP/Foliage"
{
    Properties
    {
        _LeafTex ("Leaves (RGB 밝기, A 모양)", 2D) = "white" {}
        [Toggle] _Wither ("사막이 되면 잎이 짐", Float) = 1
        [Toggle] _Mood ("Isle Mood", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+1" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "PAPCommon.hlsl"
        #include "PAPMood.hlsl"
        TEXTURE2D(_LeafTex); SAMPLER(sampler_LeafTex);
        CBUFFER_START(UnityPerMaterial)
            float _Wither, _Mood;
        CBUFFER_END
        // z에 그 자리의 잎이 얼마나 졌는지 담는다. 사막에서는 모두 지고, 재가 내리면 듬성듬성해진다. 풀잎은 그대로 둔다
        float3 LeafUV(float2 uv, float3 world)
        {
            if (abs(uv.x) < 1.5 || _Wither < 0.5) return float3(uv, 0);
            float rim;
            float4 mood = IsleMood(world, rim);
            return float3(uv, max(saturate(mood.y - 1.0), saturate(-mood.z) * 0.55));
        }
        // 잎 밖은 버리고, 잎맥과 잎마다 다른 밝기를 돌려준다. 멀어질수록 잎이 사라져 보이지 않게 기준을 낮춘다
        float3 CutLeaf(float3 at)
        {
            float2 uv = at.xy;
            // 잎 뭉텅이의 속은 잎이 반쯤 졌을 때 사라진다
            if (uv.x < -1.5) clip(0.5 - at.z);
            if (uv.x < 1.5) return 1.0;
            // 가지마다 다른 때에 잎이 떨어져 나간다
            clip(ValueNoise(uv * 23.0) * 0.98 + 0.01 - at.z);
            float4 leaf = SAMPLE_TEXTURE2D(_LeafTex, sampler_LeafTex, uv - 2.0);
            float2 size = fwidth(uv) * 512.0;
            clip(leaf.a - 0.45 / (1.0 + 0.3 * log2(max(1.0, max(size.x, size.y)))));
            return leaf.rgb * 1.35;
        }
        float3 Sway(float3 world, float amount)
        {
            float gust = ValueNoise(world.xz * 0.12 - _Time.y * 0.55) * 1.4;
            float flutter = sin(_Time.y * 3.1 + world.x * 1.7 + world.z * 2.3 + world.y * 1.9) * 0.25;
            world.xz += float2(0.75, 0.4) * ((gust + flutter) * amount * 0.2);
            return world;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH

            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float3 uv : TEXCOORD2; float3 color : COLOR; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = Sway(TransformObjectToWorld(v.pos.xyz), v.color.a);
                o.pos = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.color = pow(max(v.color.rgb, 0), 2.2);
                o.uv = LeafUV(v.uv, TransformObjectToWorld(v.pos.xyz));
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float3 n = SafeNormal(i.normal);
                float patch = ValueNoise(i.world.xz * 0.35) - 0.5;
                float3 albedo = i.color * CutLeaf(i.uv) * (1.0 + patch * 0.4 * float3(1.3, 1.0, 0.5));
                float rim;
                if (_Mood > 0.5) ApplyMood(IsleMood(i.world, rim), i.world, n.y * 0.5 + 0.42, 1.0, albedo);
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float shadow = light.shadowAttenuation;
                float lit = saturate((dot(n, light.direction) + 0.3) / 1.3) * shadow;
                float3 view = GetWorldSpaceNormalizeViewDir(i.world);
                float through = pow(saturate(dot(view, -light.direction) * 0.5 + 0.5), 3.0) * shadow;
                float3 ambient = lerp(float3(0.14, 0.14, 0.12), float3(0.31, 0.38, 0.49), n.y * 0.5 + 0.5) * (1.0 + _PAPSkyTint.rgb);
                float3 result = albedo * (light.color * lit + ambient) + albedo * through * light.color * float3(0.7, 0.6, 0.15);
                float haze = saturate((distance(_WorldSpaceCameraPos, i.world) - 45.0) / 650.0) * 0.5;
                return half4(lerp(result, float3(0.36, 0.50, 0.60), haze), 1);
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
            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float3 uv : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                float3 world = Sway(TransformObjectToWorld(v.pos.xyz), v.color.a);
                o.pos = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(world, TransformObjectToWorldNormal(v.normal), _LightDirection)));
                o.uv = LeafUV(v.uv, TransformObjectToWorld(v.pos.xyz));
                return o;
            }
            half4 frag(Varyings i) : SV_Target { CutLeaf(i.uv); return 0; }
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
            struct Attributes { float4 pos : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float3 uv : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.pos = TransformWorldToHClip(Sway(TransformObjectToWorld(v.pos.xyz), v.color.a));
                o.uv = LeafUV(v.uv, TransformObjectToWorld(v.pos.xyz));
                return o;
            }
            half4 frag(Varyings i) : SV_Target { CutLeaf(i.uv); return i.pos.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float3 normal : TEXCOORD0; float3 uv : TEXCOORD1; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.pos = TransformWorldToHClip(Sway(TransformObjectToWorld(v.pos.xyz), v.color.a));
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.uv = LeafUV(v.uv, TransformObjectToWorld(v.pos.xyz));
                return o;
            }
            half4 frag(Varyings i) : SV_Target { CutLeaf(i.uv); return half4(SafeNormal(i.normal), 0); }
            ENDHLSL
        }
    }
}
