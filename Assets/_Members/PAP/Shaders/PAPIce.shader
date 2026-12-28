// 언 호수. 맑고 어두운 얼음 속에 깊이가 다른 금과 서린 성에, 바람에 쓸린 눈가루가 겹쳐 보인다. UV는 쓰지 않고 자리로 그린다
Shader "PAP/Ice"
{
    Properties
    {
        _Deep ("Deep", Color) = (0.045, 0.13, 0.17, 1)
        _Clear ("Clear", Color) = (0.13, 0.30, 0.36, 1)
        _Frost ("Frost", Color) = (0.70, 0.80, 0.85, 1)
        _Center ("Lake Center (xz), Radius", Vector) = (0, 0, 10, 0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "PAPCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Deep, _Clear, _Frost, _Center;
            CBUFFER_END
            struct Attributes { float4 pos : POSITION; };
            struct Varyings { float4 pos : SV_POSITION; float3 world : TEXCOORD0; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.pos.xyz);
                o.pos = TransformWorldToHClip(o.world);
                return o;
            }

            float Cloud(float2 p)
            {
                return ValueNoise(p) * 0.5 + ValueNoise(p * 2.13 + 7.0) * 0.27 + ValueNoise(p * 4.37 + 3.0) * 0.15 + ValueNoise(p * 9.1 + 11.0) * 0.08;
            }

            // 넓은 판이 갈라진 금. 자리를 흔들어 곧은 벌집 모양이 되지 않게 하고, 곳곳에서 끊긴다
            float Crack(float2 p, float width, float broken)
            {
                p += (float2(Cloud(p * 1.9), Cloud(p * 1.9 + 31.0)) - 0.5) * 0.75;
                float edge = CellEdge(p, 0.0), wide = max(fwidth(edge), 1e-4);
                float line_ = 1.0 - smoothstep(width, width + wide * 1.5, edge);
                return line_ * smoothstep(broken, broken + 0.12, Cloud(p * 0.8 + 17.0));
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 view = GetWorldSpaceNormalizeViewDir(i.world);
                float2 p = i.world.xz, sink = -view.xz / max(view.y, 0.2);
                float shore = saturate(length(p - _Center.xy) / _Center.z);

                float3 color = lerp(_Deep.rgb, _Clear.rgb, smoothstep(0.3, 0.72, Cloud((p + sink * 0.5) * 0.32)));
                // 깊은 곳의 희미한 금부터 겉면의 또렷한 금까지, 깊이만큼 어긋나 보인다
                color = lerp(color, _Frost.rgb * 0.55, Crack((p + sink * 0.42) * 0.55 + 5.0, 0.03, 0.42) * 0.35);
                float2 q = (p + sink * 0.12) * 0.24;
                color = lerp(color, _Frost.rgb * 0.8, (1.0 - smoothstep(0.0, 0.16, CellEdge(q + (float2(Cloud(q * 1.9), Cloud(q * 1.9 + 31.0)) - 0.5) * 0.75, 0.0))) * 0.18);
                color = lerp(color, _Frost.rgb, Crack(p * 0.24, 0.006, 0.36) * 0.75);
                color = lerp(color, _Frost.rgb, Crack(p * 0.8 + 21.0, 0.008, 0.56) * 0.4);
                // 얼음에 갇힌 공기 방울
                float2 cell = floor(p * 3.0), spot = Hash22(cell);
                float bubble = 1.0 - smoothstep(0.05, 0.08, length(frac(p * 3.0) - 0.2 - spot * 0.6) / (0.4 + spot.x));
                color = lerp(color, _Frost.rgb, bubble * step(0.72, Hash21(cell + 5.0)) * smoothstep(0.5, 0.7, Cloud(p * 0.5 + 40.0)) * 0.5);

                // 바람결을 따라 쓸려 온 눈가루. 물가로 갈수록 두껍다
                float grain = Cloud(p * 5.0);
                float drift = Cloud(float2(p.x * 0.22 + p.y * 0.1, p.y * 0.62 - p.x * 0.2) + 60.0) + (grain - 0.5) * 0.22;
                float snow = smoothstep(0.66, 0.86, drift) * 0.55;
                snow = max(snow, smoothstep(0.82, 1.0, shore + (drift - 0.5) * 0.45));
                color = lerp(color, float3(0.80, 0.86, 0.91) * (0.9 + grain * 0.2), snow);

                float3 n = SafeNormal(float3((Cloud(p * 1.4) - 0.5) * 0.10, 1.0, (Cloud(p * 1.4 + 50.0) - 0.5) * 0.10));
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float3 sun = light.color * light.shadowAttenuation;
                float3 result = color * (sun * saturate(dot(n, light.direction)) * 0.62 + float3(0.31, 0.38, 0.49));
                float fresnel = 0.03 + 0.97 * pow(1.0 - saturate(dot(n, view)), 5.0), gloss = 1.0 - snow;
                result += (fresnel * float3(0.42, 0.52, 0.66) + pow(saturate(dot(n, SafeNormal(view + light.direction))), 260.0) * sun * 1.2) * gloss;
                return half4(result, 1);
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
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 vert(float4 pos : POSITION) : SV_POSITION { return TransformObjectToHClip(pos.xyz); }
            half4 frag() : SV_Target { return half4(0, 1, 0, 0); }
            ENDHLSL
        }
    }
}
