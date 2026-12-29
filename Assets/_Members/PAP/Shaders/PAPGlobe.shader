// 작은 세계를 담은 유리구슬. 가장자리는 빛이 꺾여 또렷하고 가운데는 속이 비친다
Shader "PAP/Globe"
{
    Properties
    {
        _Tint ("Tint", Color) = (0.7, 0.9, 1, 1)
        _Fill ("Fill", Range(0, 1)) = 0.12
        _Glow ("Glow", Range(0, 3)) = 0.8
        _Shine ("Sun Shine", Range(0, 1)) = 1
        [HideInInspector] _StencilMark ("Stencil Mark", Float) = 8
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+420" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite On
            Stencil { Ref [_StencilMark] WriteMask 8 Comp Always Pass Replace }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "PAPCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _Fill, _Glow, _Shine, _StencilMark;
            CBUFFER_END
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
                float3 n = SafeNormal(i.normal), view = GetWorldSpaceNormalizeViewDir(i.world);
                Light light = GetMainLight();
                float facing = saturate(dot(n, view)), edge = pow(1.0 - facing, 2.6);
                float3 mirror = reflect(-view, n);
                float3 sky = lerp(float3(0.10, 0.12, 0.14), float3(0.55, 0.68, 0.80), smoothstep(-0.1, 0.8, mirror.y));
                float shine = pow(saturate(dot(mirror, light.direction)), 420.0) * 3.0 + pow(saturate(dot(mirror, light.direction)), 40.0) * 0.10;
                float breathe = 0.88 + 0.12 * sin(_Time.y * 1.7);
                float cover = saturate(_Fill + edge * 0.75);
                float3 color = _Tint.rgb * (_Fill * 0.8 + edge * _Glow * breathe) + sky * (0.05 + edge * 0.35) + light.color * shine * _Shine;
                return half4(color, cover);
            }
            ENDHLSL
        }
    }
}
