// 잎과 풀. 양면으로 보이고 바람에 흔들리며 햇빛이 살짝 비친다.
// 정점 색의 알파는 흔들리는 정도.
Shader "PAP/Foliage"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+1" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "PAPCommon.hlsl"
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

            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float4 color : COLOR; };
            struct Varyings { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float3 color : COLOR; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = Sway(TransformObjectToWorld(v.pos.xyz), v.color.a);
                o.pos = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.color = pow(max(v.color.rgb, 0), 2.2);
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float3 n = SafeNormal(i.normal);
                float patch = ValueNoise(i.world.xz * 0.35) - 0.5;
                float3 albedo = i.color * (1.0 + patch * 0.4 * float3(1.3, 1.0, 0.5));
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float shadow = lerp(0.12, 1.0, light.shadowAttenuation);
                float lit = smoothstep(-0.25, 0.8, dot(n, light.direction)) * shadow;
                float3 view = GetWorldSpaceNormalizeViewDir(i.world);
                float through = pow(saturate(dot(view, -light.direction) * 0.5 + 0.5), 3.0) * shadow;
                float3 ambient = lerp(float3(0.12, 0.13, 0.15), float3(0.22, 0.30, 0.40), n.y * 0.5 + 0.5);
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
            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float4 color : COLOR; };
            float4 vert(Attributes v) : SV_POSITION
            {
                float3 world = Sway(TransformObjectToWorld(v.pos.xyz), v.color.a);
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(world, TransformObjectToWorldNormal(v.normal), _LightDirection)));
            }
            half4 frag() : SV_Target { return 0; }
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
            struct Attributes { float4 pos : POSITION; float4 color : COLOR; };
            float4 vert(Attributes v) : SV_POSITION { return TransformWorldToHClip(Sway(TransformObjectToWorld(v.pos.xyz), v.color.a)); }
            half4 frag(float4 pos : SV_POSITION) : SV_Target { return pos.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float4 color : COLOR; };
            struct Varyings { float4 pos : SV_POSITION; float3 normal : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.pos = TransformWorldToHClip(Sway(TransformObjectToWorld(v.pos.xyz), v.color.a));
                o.normal = TransformObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(Varyings i) : SV_Target { return half4(SafeNormal(i.normal), 0); }
            ENDHLSL
        }
    }
}
