// 현실적인 용암. 식어 굳은 검은 껍질판이 녹은 속 위에 떠서 흐르고, 판이 벌어진 틈으로만 뜨거운 속이 드러난다.
// 밝기는 색을 고르지 않고 온도로 정한다: 검은 껍질 → 검붉음 → 주황 → 노랑.
// UV: x = 폭(-1~1), y = 흐름 방향 거리(m)
Shader "PAP/Lava"
{
    Properties
    {
        _Speed ("Speed (m/s)", Float) = 0.45
        _Crust ("Crust Cover", Range(-0.5, 1)) = 0.6
        _Heat ("Heat", Range(0, 2)) = 1
        _Width ("Half Width (m)", Float) = 1.4
        _Cool ("Cooled Spot (x, z, radius)", Vector) = (0, 0, 0, 0)
        [Toggle] _World ("Lake (World UV)", Float) = 0
        _Bank ("Shore Crust", Range(0, 1)) = 1
        _Heave ("출렁이는 정도", Range(0, 1)) = 1
        _Local ("Object Space Scale (0 = World)", Float) = 0
        _DetailTex ("Detail", 2DArray) = "gray" {}
        _ShapeTex ("Shape", 2DArray) = "gray" {}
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
                float _Speed, _Crust, _Heat, _Width, _World, _Bank, _Local, _Heave;
            CBUFFER_END
            TEXTURE2D_ARRAY(_DetailTex); SAMPLER(sampler_DetailTex);
            TEXTURE2D_ARRAY(_ShapeTex); SAMPLER(sampler_ShapeTex);

            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; float3 normal : TEXCOORD2; float2 place : TEXCOORD3; };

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
                // 항아리에 담긴 용암은 들고 다녀도 무늬가 미끄러지지 않는다
                o.place = _Local > 0 ? v.pos.xz * _Local : o.world.xz;
                o.world.y += Heave(o.world.xz) * saturate(o.normal.y * 2.0 - 1.0) * step(_Local, 0.0) * _Heave;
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

            // 껍질판의 가장자리에서 안쪽으로 들어온 거리(음수면 녹은 자리)와 껍질의 두께
            void Skin(float2 p, float2 place, out float inside, out float height)
            {
                float2 bend = float2(Fbm(p * 1.1), Fbm(p * 1.1 + 27.0)) - 0.5;
                float2 fray = float2(ValueNoise(p * 7.0), ValueNoise(p * 7.0 + 9.0)) - 0.5;
                float2 q = p + bend * 1.4 + fray * 0.10;
                float broad = Fbm(place * 0.22 + _Time.y * 0.012);

                // 덜 식은 곳에서는 판이 줄어들어 녹은 못 위를 떠다니는 조각이 된다
                float plate = CellEdge(q * 0.62, _Time.y * 0.10);
                float melt = smoothstep(0.52, 0.76, broad + max(0.0, -_Crust) + (Fbm(q * 0.8 + 60.0) - 0.5) * 0.4) * saturate(1.25 - _Crust);
                float open = lerp(0.13, 0.015, saturate(_Crust)) * smoothstep(0.25, 0.75, broad) * 2.0 + 0.02 + melt * 0.62;
                inside = plate - open;

                // 녹은 못에 새로 엉기는 잔 조각
                float chip = CellEdge(q * 2.1 + 5.0, _Time.y * 0.16);
                inside = max(inside, (chip - 0.34 - 0.5 * ValueNoise(q * 0.9 + 33.0)) * 0.4);
                // 큰 판을 가르는 실금
                float hair = CellEdge(q * 1.55 + 15.0, _Time.y * 0.05);
                inside = min(inside, lerp(0.3, hair * 0.5 - 0.006, smoothstep(0.50, 0.66, Fbm(place * 0.5 + 80.0))));

                // 밀려서 밧줄처럼 주름진 껍질. 판마다 주름의 방향이 휜다
                float rope = sin((q.y + bend.x * 3.0) * 13.0 + Fbm(p * 2.1) * 10.0) * 0.5 + 0.5;
                float thick = smoothstep(0.0, 0.16, inside);
                height = thick * (0.12 + rope * rope * 0.035 + Fbm(p * 4.6) * 0.07);
            }

            // 녹은 속의 온도. 결이 흐름을 따라 늘어지고, 겉에 막 앉는 얇은 막이 어두운 실처럼 얽힌다
            float Molten(float2 p, float shift)
            {
                float2 flow = float2(p.x, p.y - shift * 0.8);
                float2 curl = float2(Fbm(flow * 0.9 + 3.0), Fbm(flow * 0.9 + 51.0)) - 0.5;
                float2 q = flow * float2(1.7, 0.95) + curl * 2.6;
                float body = Fbm(q);
                float vein = 1.0 - abs(Fbm(q * 1.9 + curl * 2.0 + 17.0) * 2.0 - 1.0);
                float thread = 1.0 - abs(Fbm(q * 4.6 + 70.0) * 2.0 - 1.0);
                return saturate(0.66 + (body - 0.5) * 1.15 - pow(vein, 9.0) * 0.34 - pow(thread, 8.0) * 0.14);
            }

            // 온도에 따라 내는 빛. 검붉음 → 붉음 → 주황 → 노랑. 노랑은 가장 뜨거운 곳에만 남긴다
            float3 Radiate(float heat)
            {
                float3 light = lerp(float3(0, 0, 0), float3(0.11, 0.004, 0.0006), smoothstep(0.02, 0.22, heat));
                light = lerp(light, float3(0.62, 0.045, 0.003), smoothstep(0.20, 0.48, heat));
                light = lerp(light, float3(1.55, 0.27, 0.012), smoothstep(0.44, 0.74, heat));
                return lerp(light, float3(2.5, 0.92, 0.09), smoothstep(0.74, 1.0, heat));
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
                float2 p = Drift(i.uv, i.place, shift);
                float inside, height, unused, hx, hy;
                Skin(p, i.place, inside, height);
                const float e = 0.03;
                Skin(p + float2(e, 0), i.place, unused, hx);
                Skin(p + float2(0, e), i.place, unused, hy);
                float2 slope = float2(hx - height, hy - height) / e;

                // 껍질의 결은 바위 사진에서 가져온다. 크기가 다른 두 장을 겹쳐 되풀이되어 보이지 않게 한다
                float4 near = SAMPLE_TEXTURE2D_ARRAY(_DetailTex, sampler_DetailTex, p * 0.55, 0), far = SAMPLE_TEXTURE2D_ARRAY(_DetailTex, sampler_DetailTex, p.yx * 0.23 + 0.4, 8);
                float4 shape = SAMPLE_TEXTURE2D_ARRAY(_ShapeTex, sampler_ShapeTex, p * 0.55, 0), pebble = SAMPLE_TEXTURE2D_ARRAY(_ShapeTex, sampler_ShapeTex, p.yx * 0.23 + 0.4, 8);
                float tone = dot(near.rgb, 0.667) * lerp(1.0, dot(far.rgb, 0.667), 0.7), pit = near.a * far.a;
                slope -= (float2(shape.a, shape.g) * 2.0 - 1.0) * 0.55 + (float2(pebble.g, pebble.a) * 2.0 - 1.0) * 0.5;

                // 기슭에는 식은 껍질이 두껍게 들러붙고, 바위에 닿은 줄만 군데군데 달아오른다
                float depth = max(0, i.world.y - BottomAt(GetNormalizedScreenSpaceUV(i.pos)).y);
                float ragged = Fbm(i.place * 1.9);
                float bank = 1.0 - smoothstep(0.05, 0.42 + ragged * 0.35, depth);
                bank = max(bank, (1.0 - _World) * smoothstep(0.62, 1.0, abs(i.uv.x) + (ragged - 0.5) * 0.5)) * _Bank;

                // 이가 빠진 듯 거친 껍질 가장자리
                float crusted = smoothstep(-0.004, 0.022, inside + (tone - 1.0) * 0.035);
                float molten = Molten(p, shift) * (1.0 - bank * 0.62);
                // 속의 열이 껍질 가장자리로 번진다. 결의 파인 곳일수록 더 붉다
                float conduct = exp(-max(inside, 0.0) * 13.0) * (0.50 - 0.22 * tone) + exp(-max(inside, 0.0) * 3.5) * 0.10 * smoothstep(1.1, 0.6, tone);
                float heat = lerp(molten, conduct * (1.0 - bank * 0.7), crusted);
                float rim = (1.0 - smoothstep(0.0, 0.05, depth)) * smoothstep(0.42, 0.70, ragged) * _Bank;
                heat = max(heat, rim * 0.52);

                // 가파르게 떨어지는 곳은 껍질이 찢겨 속이 드러난다
                heat = saturate(heat + saturate(1.0 - i.normal.y * 1.08) * 0.45 * Fbm(p * float2(3.4, 0.7)));

                // 부풀었다 터지는 거품
                float2 spot = floor(i.place * 0.36), local = frac(i.place * 0.36) - 0.5;
                float beat = frac(_Time.y * 0.16 + Hash21(spot));
                float2 offset = (Hash22(spot + 3.0) - 0.5) * 0.5;
                float ring = length(local - offset) - 0.16 * smoothstep(0.80, 0.97, beat);
                float bubble = step(0.80, beat) * step(0.55, Hash21(spot + 8.0)) * _World * (1.0 - bank);
                heat = max(heat, bubble * (1.0 - smoothstep(0.0, 0.035, abs(ring))) * 0.9 * (1.0 - smoothstep(0.96, 1.0, beat)));

                // 얼음을 부은 자리는 가운데부터 검게 굳어 나간다
                float cooled = 1.0 - smoothstep(_Cool.z - 0.9, _Cool.z, distance(i.world.xz, _Cool.xy) + (ragged - 0.5) * 1.6);
                cooled *= step(0.01, _Cool.z);
                heat *= 1.0 - cooled * 0.93;

                // 껍질은 유리질이 섞인 거친 현무암이라 햇빛에 거뭇하게 번들거린다
                float solid = saturate(1.0 - heat * 2.2);
                float3 n = normalize(float3(-slope.x, 1.0, -slope.y) + float3(i.normal.x, 0, i.normal.z) * 0.8);
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float3 view = GetWorldSpaceNormalizeViewDir(i.world);
                float3 crust = float3(0.036, 0.031, 0.031) * tone * tone * lerp(0.75, 1.25, saturate(height * 5.0));
                crust = lerp(crust, crust * 1.5 + 0.008, cooled);
                float lit = saturate(dot(n, light.direction)) * light.shadowAttenuation;
                float3 color = crust * (light.color * lit * 1.7 + float3(0.26, 0.27, 0.33) * pit);
                float gloss = pow(saturate(dot(n, normalize(view + light.direction))), 34.0);
                color += light.color * gloss * 0.10 * light.shadowAttenuation * solid * (1.35 - shape.r);
                color += float3(0.10, 0.12, 0.16) * pow(1.0 - saturate(dot(n, view)), 4.0) * solid * pit;

                float flicker = 0.95 + 0.05 * sin(_Time.y * 1.3 + ValueNoise(i.place * 0.6) * 12.0);
                color += Radiate(heat) * _Heat * flicker;
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
