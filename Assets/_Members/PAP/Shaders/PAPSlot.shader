// 지도에서 섬 자리를 두르는 선. _Strength가 클수록 밝고, 고른 자리(1)에서는 점선이 흐른다. UV: x = 폭(0~1), y = 둘레 거리(m)
Shader "PAP/Slot"
{
    Properties
    {
        _Strength ("Strength", Range(0, 1)) = 0.2
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Strength;
            CBUFFER_END
            struct Attributes { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(v.pos.xyz);
                o.uv = v.uv;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float chosen = smoothstep(0.85, 1.0, _Strength), across = abs(i.uv.x * 2.0 - 1.0);
                float line_ = 1.0 - smoothstep(lerp(0.35, 0.8, chosen), lerp(0.6, 1.0, chosen), across);
                float dash = smoothstep(0.32, 0.36, abs(frac(i.uv.y * 0.36 - _Time.y * 0.45 * chosen) - 0.5));
                return half4(lerp(float3(0.9, 0.96, 1.0), float3(1.5, 1.42, 1.15), chosen), line_ * (1.0 - dash * lerp(0.4, 1.0, chosen)) * _Strength);
            }
            ENDHLSL
        }
    }
}
