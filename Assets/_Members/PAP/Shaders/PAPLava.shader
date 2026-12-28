// 현실적인 용암. 식어 굳은 검은 껍질판이 녹은 속 위에 떠서 흐르고, 판이 벌어진 틈으로만 뜨거운 속이 드러난다.
// 밝기는 색을 고르지 않고 온도로 정한다: 검은 껍질 → 검붉음 → 주황 → 노랑.
// UV: x = 폭(-1~1), y = 흐름 방향 거리(m)
Shader "PAP/Lava"
{
    Properties
    {
        _Speed ("Speed (m/s)", Float) = 0.45
        _Crust ("Crust Cover", Range(0, 1)) = 0.6
        _Heat ("Heat", Range(0, 2)) = 1
        _Width ("Half Width (m)", Float) = 1.4
        _Cool ("Cooled Spot (x, z, radius)", Vector) = (0, 0, 0, 0)
        [Toggle] _World ("Lake (World UV)", Float) = 0
    }
    SubShader
    {
        // 바닥 깊이를 읽어 물가에 껍질을 붙이려고 불투명한 것들 다음에 그린다
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-9" }
        Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "PAPCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Cool;
                float _Speed, _Crust, _Heat, _Width, _World;
            CBUFFER_END

            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; float3 normal : TEXCOORD2; };

            // 끈적해서 물보다 훨씬 느리고 낮게 울렁인다
            float Heave(float2 p)
            {
                float t = _Time.y;
                return (sin(dot(p, float2(0.7, 0.4)) - t * 0.42) + sin(dot(p, float2(-0.5, 0.9)) * 1.3 - t * 0.55) * 0.6) * 0.035;
            }

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.pos.xyz);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.world.y += Heave(o.world.xz) * saturate(o.normal.y * 2.0 - 1.0);
                o.pos = TransformWorldToHClip(o.world);
                o.uv = v.uv;
                return o;
            }

            float Fbm(float2 p)
            {
                float sum = 0, weight = 0.5;
                for (int k = 0; k < 4; k++)
                {
                    sum += ValueNoise(p) * weight;
                    p = mul(float2x2(0.80, 0.60, -0.60, 0.80), p) * 2.07 + 13.7;
                    weight *= 0.5;
                }
                return sum / 0.9375;
            }

            // 껍질판이 실려 가는 좌표. 줄기는 가장자리가 가운데보다 뒤처져 활처럼 휘어 있다. 호수는 큰 소용돌이로 천천히 돈다
            float2 Drift(float2 uv, float2 world, float shift)
            {
                if (_World > 0.5)
                {
                    float2 swirl = float2(ValueNoise(world * 0.11 + 3.0), ValueNoise(world * 0.11 + 41.0)) - 0.5;
                    return world + swirl * 5.0 + float2(0.8, 0.6) * shift;
                }
                // 속도 차를 시간에 곱하면 무늬가 끝없이 늘어나므로, 가장자리가 뒤처진 정도는 고정한다
                return float2(uv.x * _Width, uv.y - shift + 0.7 * uv.x * uv.x);
            }

            // 온도(0 식음 ~ 1 녹음)와 껍질의 두께
            void Skin(float2 p, float2 place, out float heat, out float height)
            {
                float2 bend = float2(Fbm(p * 1.1), Fbm(p * 1.1 + 27.0)) - 0.5;
                float2 fray = float2(ValueNoise(p * 6.0), ValueNoise(p * 6.0 + 9.0)) - 0.5;
                float2 q = p + bend * 1.5 + fray * 0.13;
                float broad = Fbm(place * 0.22 + _Time.y * 0.012);

                // 큰 판 사이는 넓게 벌어지고, 판 위의 잔금은 실처럼 가늘다
                float plate = CellEdge(q * 0.62, _Time.y * 0.10);
                float hair = CellEdge(q * 1.75 + 5.0, _Time.y * 0.06);
                float open = lerp(0.20, 0.025, _Crust) * smoothstep(0.25, 0.75, broad) * 2.0 + 0.022;
                float crack = 1.0 - smoothstep(open * 0.35, open + 0.05, plate);
                float thin = (1.0 - smoothstep(0.008, 0.055, hair)) * smoothstep(0.42, 0.72, broad) * 0.55;

                // 껍질이 아직 덮지 못한 뜨거운 자리
                float bare = smoothstep(0.60, 0.80, broad + (Fbm(q * 1.6 + 60.0) - 0.5) * 0.45) * (1.25 - _Crust);
                heat = saturate(max(max(crack, thin), bare));

                // 밧줄처럼 주름진 껍질
                float rope = sin((q.y + bend.x * 2.4) * 11.0 + Fbm(p * 2.3) * 9.0) * 0.5 + 0.5;
                height = smoothstep(0.0, 0.30, plate) * 0.13 + rope * 0.028 + Fbm(p * 4.6) * 0.075;
                height *= 1.0 - heat * 0.85;
            }

            // 흑체가 온도에 따라 내는 빛
            float3 Radiate(float heat)
            {
                float3 light = lerp(float3(0, 0, 0), float3(0.20, 0.008, 0.001), smoothstep(0.04, 0.30, heat));
                light = lerp(light, float3(0.95, 0.13, 0.010), smoothstep(0.25, 0.62, heat));
                return lerp(light, float3(1.75, 0.62, 0.11), smoothstep(0.62, 1.0, heat));
            }

            float3 BottomAt(float2 uv)
            {
                float raw = SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                raw = lerp(UNITY_NEAR_CLIP_VALUE, 1, raw);
                #endif
                return ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
            }

            half4 frag(Varyings i) : SV_Target
            {
                float shift = _Time.y * _Speed;
                float2 p = Drift(i.uv, i.world.xz, shift);
                float heat, height, unused, hx, hy;
                Skin(p, i.world.xz, heat, height);
                const float e = 0.035;
                Skin(p + float2(e, 0), i.world.xz, unused, hx);
                Skin(p + float2(0, e), i.world.xz, unused, hy);
                float2 slope = float2(hx - height, hy - height) / e;

                // 기슭에는 식은 껍질이 두껍게 들러붙고, 바위에 닿은 줄만 달아오른다
                float depth = max(0, i.world.y - BottomAt(GetNormalizedScreenSpaceUV(i.pos)).y);
                float ragged = Fbm(i.world.xz * 1.9);
                float bank = 1.0 - smoothstep(0.05, 0.42 + ragged * 0.35, depth);
                bank = max(bank, (1.0 - _World) * smoothstep(0.62, 1.0, abs(i.uv.x) + (ragged - 0.5) * 0.5));
                heat *= 1.0 - bank * 0.72;
                float rim = (1.0 - smoothstep(0.0, 0.055, depth)) * smoothstep(0.35, 0.65, ragged);
                heat = max(heat, rim * 0.62);

                // 가파르게 떨어지는 곳은 껍질이 찢겨 속이 드러난다
                heat = saturate(heat + saturate(1.0 - i.normal.y * 1.08) * 0.38 * Fbm(p * float2(3.4, 0.7)));

                // 부풀었다 터지는 거품
                float2 spot = floor(i.world.xz * 0.36), inside = frac(i.world.xz * 0.36) - 0.5;
                float beat = frac(_Time.y * 0.16 + Hash21(spot));
                float2 offset = (Hash22(spot + 3.0) - 0.5) * 0.5;
                float ring = length(inside - offset) - 0.16 * smoothstep(0.80, 0.97, beat);
                float bubble = step(0.80, beat) * step(0.55, Hash21(spot + 8.0)) * _World * (1.0 - bank);
                heat = max(heat, bubble * (1.0 - smoothstep(0.0, 0.035, abs(ring))) * 0.9 * (1.0 - smoothstep(0.96, 1.0, beat)));

                // 얼음을 부은 자리는 가운데부터 검게 굳어 나간다
                float cooled = 1.0 - smoothstep(_Cool.z - 0.9, _Cool.z, distance(i.world.xz, _Cool.xy) + (ragged - 0.5) * 1.6);
                cooled *= step(0.01, _Cool.z);
                heat *= 1.0 - cooled * 0.93;

                // 껍질은 유리질이 섞인 거친 현무암이라 햇빛에 거뭇하게 번들거린다
                float3 n = normalize(float3(-slope.x, 1.0, -slope.y) + float3(i.normal.x, 0, i.normal.z) * 0.8);
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float3 view = GetWorldSpaceNormalizeViewDir(i.world);
                float grain = Fbm(p * 9.0);
                float3 crust = lerp(float3(0.012, 0.010, 0.010), float3(0.062, 0.052, 0.050), grain * 0.7 + saturate(height * 3.0) * 0.4);
                crust = lerp(crust, crust * 1.5 + 0.008, cooled);
                float lit = saturate(dot(n, light.direction)) * light.shadowAttenuation;
                float3 color = crust * (light.color * lit * 1.5 + float3(0.20, 0.20, 0.25));
                float gloss = pow(saturate(dot(n, normalize(view + light.direction))), 26.0);
                color += light.color * gloss * 0.075 * light.shadowAttenuation * (1.0 - heat) * (0.4 + grain);

                // 틈 둘레의 껍질도 속의 열로 붉게 비친다
                float flicker = 0.93 + 0.07 * sin(_Time.y * 1.7 + ValueNoise(i.world.xz * 0.6) * 12.0);
                color += Radiate(heat * (0.90 + 0.10 * Fbm(p * 3.0 - shift * 0.5))) * _Heat * flicker;
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
