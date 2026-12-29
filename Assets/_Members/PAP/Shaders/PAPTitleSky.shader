// 메인화면의 하늘. 수평선의 빛깔을 바다(PAPSea)에 비치는 하늘과 맞춰 물과 하늘이 이어져 보인다
Shader "PAP/TitleSky"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Background" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "PAPCommon.hlsl"

            struct Varyings { float4 pos : SV_POSITION; float3 way : TEXCOORD0; };

            // 카메라를 따라다니고 늘 가장 먼 곳에 그려진다
            Varyings vert(float4 pos : POSITION)
            {
                Varyings o;
                o.way = normalize(pos.xyz);
                o.pos = TransformWorldToHClip(_WorldSpaceCameraPos + o.way * 10.0);
                #if UNITY_REVERSED_Z
                o.pos.z = o.pos.w * 1e-6;
                #else
                o.pos.z = o.pos.w * 0.999999;
                #endif
                return o;
            }

            float Cloud(float2 p)
            {
                float sum = 0, weight = 0.5;
                for (int k = 0; k < 5; k++)
                {
                    sum += ValueNoise(p) * weight;
                    p = mul(float2x2(0.80, 0.60, -0.60, 0.80), p) * 2.07 + 13.7;
                    weight *= 0.5;
                }
                return sum / 0.96875;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 way = normalize(i.way);
                float up = saturate(way.y);
                float3 sky = lerp(float3(0.62, 0.72, 0.78), float3(0.11, 0.32, 0.60), pow(up, 0.55));
                // 평평한 구름층을 올려다본 모양. 수평선 가까이에서는 뭉개지므로 옅어진다
                float2 p = way.xz / (up + 0.12) * 1.1 + _Time.y * 0.004;
                float cloud = smoothstep(0.46, 0.78, Cloud(p)) * smoothstep(0.02, 0.16, up);
                return half4(lerp(sky, float3(0.84, 0.88, 0.91), cloud * 0.55), 1);
            }
            ENDHLSL
        }
    }
}
