// 강물과 용암이 같이 쓰는 흐르는 표면. UV: x = 폭(-1~1), y = 흐름 방향 거리(m)
Shader "PAP/Flow"
{
    Properties
    {
        _ColorA ("Base", Color) = (0.13, 0.50, 0.64, 1)
        _ColorB ("Light", Color) = (0.36, 0.80, 0.78, 1)
        _ColorC ("Line", Color) = (0.95, 0.98, 0.96, 1)
        _Speed ("Speed", Float) = 1.4
        _Stretch ("Stretch", Float) = 0.45
        _Glow ("Glow", Float) = 1
        _CellAmount ("Cell Amount", Range(0, 1)) = 0.12
        _EdgeWidth ("Edge Width", Range(0, 0.6)) = 0.16
        [Toggle] _World ("Lake (World UV)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "PAPCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _ColorA, _ColorB, _ColorC;
                float _Speed, _Stretch, _Glow, _EdgeWidth, _CellAmount, _World;
            CBUFFER_END
            struct Attributes { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.pos.xyz);
                o.pos = TransformWorldToHClip(o.world);
                o.uv = v.uv;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float t = _Time.y * _Speed;
                i.uv = lerp(i.uv, i.world.xz * float2(0.7, 1.0), _World);
                float2 p = float2(i.uv.x * 1.4, (i.uv.y - t) * _Stretch);
                float n = ValueNoise(p * 2.0) * 0.65 + ValueNoise(p * 5.0) * 0.35;
                float3 color = lerp(_ColorA.rgb, _ColorB.rgb, smoothstep(0.25, 0.8, n));
                float edgeNoise = ValueNoise(float2(i.uv.x * 3.0, (i.uv.y - t * 0.6) * 1.8)) * 0.14;
                float edge = smoothstep(1.0 - _EdgeWidth, 1.0 - _EdgeWidth + 0.05, abs(i.uv.x) * 0.82 + edgeNoise) * (1.0 - _World);
                float cell = 1.0 - smoothstep(0.03, 0.11, CellEdge(p * float2(1.6, 2.2), _Time.y * 0.4));
                float streak = smoothstep(0.66, 0.74, ValueNoise(float2(i.uv.x * 5.0 + 9.0, (i.uv.y - t * 1.25) * 0.7)));
                color = lerp(color, _ColorC.rgb, streak * 0.35);
                color = lerp(color, _ColorC.rgb, max(edge, cell * _CellAmount));
                return half4(color * _Glow, 1);
            }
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 vert(float4 pos : POSITION) : SV_POSITION { return TransformObjectToHClip(pos.xyz); }
            half4 frag(float4 pos : SV_POSITION) : SV_Target { return pos.z; }
            ENDHLSL
        }
    }
}
