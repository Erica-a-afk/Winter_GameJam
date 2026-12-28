// 거북이 머리 둘레로 퍼지는 물결 고리. 파티클 색의 알파로 옅어진다.
Shader "PAP/Ripple"
{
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
            struct Attributes { float4 pos : POSITION; float4 color : COLOR; };
            struct Varyings { float4 pos : SV_POSITION; float4 color : COLOR; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(v.pos.xyz);
                o.color = v.color;
                return o;
            }
            half4 frag(Varyings i) : SV_Target { return half4(0.85, 0.93, 0.95, i.color.a); }
            ENDHLSL
        }
    }
}
