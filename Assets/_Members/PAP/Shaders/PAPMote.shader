// 공기에 떠다니는 것. 눈송이, 모래알, 꽃가루, 물안개, 재와 불티.
Shader "PAP/Mote"
{
    Properties
    {
        _Glow ("Glow", Float) = 1
        _Soft ("Soft Edge", Range(0.05, 1)) = 0.6
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+45" }
        Pass
        {
            Name "Mote"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Glow, _Soft;
            CBUFFER_END

            struct Attributes { float4 pos : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float eye : TEXCOORD1; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.pos.xyz);
                o.pos = TransformWorldToHClip(world);
                o.color = v.color;
                o.uv = v.uv * 2.0 - 1.0;
                o.eye = distance(world, _WorldSpaceCameraPos);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float body = 1.0 - smoothstep(1.0 - _Soft, 1.0, length(i.uv));
                // 렌즈 바로 앞을 지나는 것은 화면을 가리지 않게 지운다
                return half4(i.color.rgb * _Glow, i.color.a * body * smoothstep(3.0, 7.0, i.eye));
            }
            ENDHLSL
        }
    }
}
