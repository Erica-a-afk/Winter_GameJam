// 현실적인 바다. 정점이 실제로 출렁이고, 깊이에 따라 빛이 흡수되며,
// 하늘과 해가 비치고, 물가에는 부서지는 포말이 밀려온다.
Shader "PAP/Sea"
{
    Properties
    {
        _WaveNormal ("Wave Normal", 2D) = "bump" {}
        _FoamTex ("Foam", 2D) = "black" {}
        _Deep ("Deep Scatter", Color) = (0.010, 0.052, 0.074, 1)
        _Shallow ("Shallow Scatter", Color) = (0.032, 0.170, 0.172, 1)
        _Absorb ("Absorption", Vector) = (0.95, 0.27, 0.20, 0)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "PAPCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _WaveNormal_ST, _FoamTex_ST;
                float4 _Deep, _Shallow, _Absorb;
            CBUFFER_END
            TEXTURE2D(_WaveNormal); SAMPLER(sampler_WaveNormal);
            TEXTURE2D(_FoamTex); SAMPLER(sampler_FoamTex);

            // 방향, 파장, 높이가 다른 너울 네 개. 높이 합은 약 0.2m
            static const float4 Swell[4] =
            {
                float4(0.92, 0.39, 24.0, 0.075), float4(0.55, 0.84, 15.0, 0.055),
                float4(-0.30, 0.95, 9.0, 0.038), float4(0.99, -0.12, 6.0, 0.024)
            };

            void Waves(float2 p, out float height, out float2 slope)
            {
                height = 0;
                slope = 0;
                for (int k = 0; k < 4; k++)
                {
                    float number = 6.28318 / Swell[k].z;
                    float phase = dot(Swell[k].xy, p) * number - _Time.y * sqrt(9.8 * number);
                    height += sin(phase) * Swell[k].w;
                    slope += Swell[k].xy * (cos(phase) * Swell[k].w * number);
                }
            }

            struct Varyings { float4 pos : SV_POSITION; float3 world : TEXCOORD0; };
            Varyings vert(float4 pos : POSITION)
            {
                Varyings o;
                o.world = TransformObjectToWorld(pos.xyz);
                float height; float2 slope;
                Waves(o.world.xz, height, slope);
                o.world.y += height;
                o.pos = TransformWorldToHClip(o.world);
                return o;
            }

            float2 Ripple(float2 uv)
            {
                return SAMPLE_TEXTURE2D(_WaveNormal, sampler_WaveNormal, uv).rg * 2.0 - 1.0;
            }

            // 겹쳐 돌린 잡음. 격자 무늬가 보이지 않는다
            float Drift(float2 p)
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

            float3 Sky(float3 direction, float3 world)
            {
                float up = saturate(direction.y);
                float3 sky = lerp(float3(0.58, 0.70, 0.78), float3(0.13, 0.30, 0.54), pow(up, 0.55));
                float cloud = smoothstep(0.42, 0.8, Drift((world.xz + direction.xz * 60.0) * 0.012 + _Time.y * 0.006));
                return lerp(sky, float3(0.80, 0.84, 0.88), cloud * 0.16);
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
                float t = _Time.y;
                float distanceToEye = distance(_WorldSpaceCameraPos, i.world);
                float height; float2 slope;
                Waves(i.world.xz, height, slope);

                // 큰 물결은 멀리서도, 잔물결은 가까이서만
                float2 p = i.world.xz;
                float2 broad = Ripple(p * 0.021 + t * float2(0.008, 0.005)) + Ripple(p.yx * 0.034 - t * float2(0.007, 0.010));
                float2 mid = Ripple(p * 0.083 + t * float2(0.022, -0.014)) + Ripple(p.yx * 0.127 + t * float2(-0.019, 0.021));
                float2 small = Ripple(p * 0.31 + t * float2(0.05, 0.04)) + Ripple(p.yx * 0.43 - t * float2(0.045, 0.06));
                float near = saturate(1.0 - (distanceToEye - 25.0) / 90.0);
                float2 tilt = slope * lerp(0.45, 1.1, near) + broad * lerp(0.05, 0.10, near) + mid * lerp(0.05, 0.13, near) + small * 0.085 * near;
                float3 n = normalize(float3(-tilt.x, 1.0, -tilt.y));
                float3 view = GetWorldSpaceNormalizeViewDir(i.world);

                // 물속은 물결을 따라 일렁이며 비친다
                float2 uv = GetNormalizedScreenSpaceUV(i.pos);
                float flatDepth = max(0, i.world.y - BottomAt(uv).y);
                float2 bentUv = uv + n.xz * (0.05 * saturate(flatDepth)) * saturate(30.0 / distanceToEye);
                float3 bottom = BottomAt(bentUv);
                if (bottom.y > i.world.y) { bentUv = uv; bottom = BottomAt(uv); }
                float depth = max(0, i.world.y - bottom.y);
                float path = min(depth, distance(bottom, i.world)) * 1.35;
                float3 clear = exp(-path * _Absorb.xyz) * (1.0 - smoothstep(2.6, 5.4, depth));

                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float shadow = lerp(0.45, 1.0, light.shadowAttenuation);

                // 얕은 바닥에 어른거리는 빛 그물
                float2 c = bottom.xz * 0.16;
                float caustic = min(SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, c + t * 0.016).g, SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, c * 1.31 - t * 0.019).g);
                float3 below = SampleSceneColor(bentUv) * (1.0 + smoothstep(0.35, 0.8, caustic) * 1.5 * saturate(depth * 2.0) * light.shadowAttenuation);

                float3 scatter = lerp(_Shallow.rgb, _Deep.rgb, 1.0 - exp(-depth * 0.75));
                scatter *= (0.55 + 0.8 * Drift(p * 0.017)) * shadow;
                scatter += _Shallow.rgb * saturate(height * 3.5 + dot(mid, 0.12)) * 0.35 * shadow * near;
                float3 color = below * clear + scatter * (1.0 - clear);

                float facing = saturate(dot(n, view));
                float fresnel = 0.02 + 0.98 * pow(1.0 - facing, 5.0);
                float3 mirror = reflect(-view, n);
                mirror.y = abs(mirror.y);
                color = lerp(color, Sky(mirror, i.world), saturate(fresnel * 1.6 + 0.035));

                // 햇빛 반짝임
                float3 halfway = normalize(view + light.direction);
                float shine = saturate(dot(n, halfway));
                color += light.color * light.shadowAttenuation * (pow(shine, 520.0) * 5.0 + pow(shine, 90.0) * 0.16);

                // 포말: 밀려왔다 빠지는 띠가 부서지며 거품 무늬로 흩어진다
                float2 f = p * 0.19 + n.xz * 0.12;
                float4 lace = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, f + t * float2(0.010, 0.006));
                float4 lace2 = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, f * 2.3 - t * float2(0.012, 0.016));
                float lattice = lace.r * 0.65 + lace2.r * 0.35;
                float wander = ValueNoise(p * 0.16) * 1.0;
                float cycle = frac(t * 0.115 + wander);
                float reach = lerp(1.15, 0.0, cycle);
                float surge = (1.0 - smoothstep(0.0, 0.30, abs(depth - reach))) * smoothstep(0.0, 0.25, cycle) * (1.0 - cycle * 0.35);
                float edge = 1.0 - smoothstep(0.02, 0.34, depth);
                float foam = smoothstep(0.42, 0.75, lattice + max(edge * 0.75, surge * 0.42) - 0.24) * saturate(max(edge * 1.5, surge));
                float caps = smoothstep(0.135, 0.19, height + broad.x * 0.03) * smoothstep(0.55, 0.8, lattice) * 0.35 * near;
                color = lerp(color, float3(0.80, 0.86, 0.88) * (0.45 + 0.75 * shadow), saturate(foam * 0.9 + caps));

                float haze = saturate((distanceToEye - 45.0) / 650.0) * 0.35;
                color = lerp(color, float3(0.20, 0.36, 0.48), haze);
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
