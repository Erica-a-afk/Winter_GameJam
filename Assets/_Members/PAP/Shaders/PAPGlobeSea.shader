// 구슬 속의 작은 바다. 물가는 바닥이 비치는 옥빛에서 깊은 쪽으로 갈수록 짙어지고, 물결에 하늘과 해가 비치며, 섬 둘레로 포말이 밀려온다.
// 유리 옆으로는 물속이 보인다. 유리보다 먼저 그려야 해서 화면의 깊이 대신 정점에 적어 둔 물 깊이를 쓴다.
Shader "PAP/GlobeSea"
{
    Properties
    {
        _WaveNormal ("Wave Normal", 2D) = "bump" {}
        _FoamTex ("Foam", 2D) = "black" {}
        _Deep ("Deep", Color) = (0.006, 0.085, 0.175, 1)
        _Shallow ("Shallow", Color) = (0.045, 0.400, 0.420, 1)
        _Absorb ("Absorption", Float) = 0.30
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+410" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite On
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "PAPCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _WaveNormal_ST, _FoamTex_ST;
                float4 _Deep, _Shallow;
                float _Absorb;
            CBUFFER_END
            TEXTURE2D(_WaveNormal); SAMPLER(sampler_WaveNormal);
            TEXTURE2D(_FoamTex); SAMPLER(sampler_FoamTex);

            // data.x 물 깊이(섬의 미터), data.y 수면이면 1, 물속 벽이면 0
            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float2 data : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float3 local : TEXCOORD1; float3 normal : TEXCOORD2; float2 data : TEXCOORD3; };

            // 구슬 하나를 지름 2로 보는 자리에서 일렁이는 너울
            float Swell(float2 p)
            {
                float t = _Time.y;
                return sin(dot(p, float2(7.1, 3.0)) - t * 1.1) * 0.5 + sin(dot(p, float2(-4.0, 9.3)) - t * 1.4) * 0.3 + sin(dot(p, float2(13.0, -6.0)) - t * 1.9) * 0.2;
            }

            Varyings vert(Attributes v)
            {
                Varyings o;
                float3 at = v.pos.xyz;
                o.local = at;
                // 물속 벽은 위쪽 끝만 수면을 따라 움직여 틈이 벌어지지 않는다
                at.y += Swell(at.xz) * 0.0022 * lerp(1.0 - v.data.x, 1.0, v.data.y);
                o.world = TransformObjectToWorld(at);
                o.pos = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.data = v.data;
                return o;
            }

            float2 Ripple(float2 uv) { return SAMPLE_TEXTURE2D(_WaveNormal, sampler_WaveNormal, uv).rg * 2.0 - 1.0; }

            float3 Sky(float up) { return lerp(float3(0.48, 0.66, 0.80), float3(0.10, 0.30, 0.60), pow(saturate(up), 0.5)); }

            half4 Surface(Varyings i)
            {
                float t = _Time.y, depth = max(0, i.data.x);
                float2 p = i.local.xz;
                float2 broad = Ripple(p * 0.9 + t * float2(0.010, 0.007)) + Ripple(p.yx * 1.4 - t * float2(0.009, 0.012));
                float2 mid = Ripple(p * 3.1 + t * float2(0.024, -0.016)) + Ripple(p.yx * 4.3 + t * float2(-0.021, 0.025));
                float2 fine = Ripple(p * 6.5 + t * float2(0.05, 0.04)) + Ripple(p.yx * 8.5 - t * float2(0.045, 0.06));
                float2 tilt = broad * 0.050 + mid * 0.035 + fine * 0.012;
                float3 n = normalize(TransformObjectToWorldNormal(normalize(float3(-tilt.x, 1.0, -tilt.y))));
                float3 view = GetWorldSpaceNormalizeViewDir(i.world);
                Light light = GetMainLight();

                // 붉은빛부터 사라져 얕은 곳은 모래가 비치는 옥빛, 깊은 곳은 짙은 남빛이 된다
                float seen = depth / max(0.35, dot(view, normalize(TransformObjectToWorldNormal(float3(0, 1, 0)))));
                float cover = 1.0 - exp(-seen * _Absorb);
                float3 body = lerp(_Shallow.rgb, _Deep.rgb, smoothstep(0.4, 9.0, depth + broad.x * 0.8));
                body *= 0.75 + 0.5 * ValueNoise(p * 5.0 + broad * 0.3);
                // 햇빛을 머금은 물마루
                body += _Shallow.rgb * saturate(dot(mid, normalize(light.direction.xz + 0.001)) * 0.5) * 0.30;
                body *= 0.35 + 0.75 * light.color * saturate(light.direction.y + 0.35);

                float facing = saturate(dot(n, view)), fresnel = saturate(0.03 + 0.97 * pow(1.0 - facing, 5.0));
                float3 mirror = reflect(-view, n);
                float3 color = body * cover;
                color = lerp(color, Sky(abs(mirror.y)), fresnel * 0.85);
                cover = lerp(cover, 1.0, fresnel * 0.85);
                float shine = saturate(dot(n, normalize(view + light.direction)));
                color += light.color * (pow(shine, 420.0) * 3.5 + pow(shine, 60.0) * 0.08);

                // 물가를 따라 부서지며 밀려왔다 빠지는 포말
                float2 f = p * 7.0 + n.xz * 0.2;
                float lace = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, f + t * 0.012).r * 0.6 + SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, f * 2.3 - t * 0.016).r * 0.4;
                float cycle = frac(t * 0.12 + ValueNoise(p * 6.0));
                float surge = (1.0 - smoothstep(0.0, 0.45, abs(depth - lerp(1.7, 0.0, cycle)))) * smoothstep(0.0, 0.25, cycle);
                float edge = 1.0 - smoothstep(0.05, 0.75, depth);
                float foam = saturate(smoothstep(0.30, 0.65, lace + edge * 0.45 + surge * 0.22 - 0.22) * max(edge, surge * 0.7));
                color = lerp(color, float3(0.80, 0.87, 0.89) * (0.45 + 0.55 * light.color), foam * 0.85);
                return half4(color, lerp(cover, 1.0, foam * 0.85));
            }

            // 유리 너머로 보이는 물속. 수면 가까이는 밝고 바닥으로 갈수록 어두워지며, 빛줄기가 흔들린다
            half4 Wall(Varyings i)
            {
                float t = _Time.y, down = saturate(i.data.x);
                float3 n = SafeNormal(i.normal), view = GetWorldSpaceNormalizeViewDir(i.world);
                Light light = GetMainLight();
                float around = atan2(i.local.z, i.local.x);
                float3 color = lerp(_Shallow.rgb * 0.95, _Deep.rgb, smoothstep(0.0, 0.55, down));
                color = lerp(color, _Deep.rgb * 0.45, smoothstep(0.45, 1.0, down));
                float shafts = ValueNoise(float2(around * 9.0 + down * 1.5 + t * 0.10, t * 0.16)) * ValueNoise(float2(around * 17.0 - t * 0.13, 3.0 + t * 0.11));
                color += _Shallow.rgb * shafts * 1.1 * exp(-down * 4.5);
                float2 c = float2(around * 1.2, down * 2.4);
                float net = min(SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, c + t * 0.014).g, SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, c * 1.31 - t * 0.017).g);
                color += _Shallow.rgb * smoothstep(0.35, 0.8, net) * 0.8 * exp(-down * 6.0);
                color *= 0.55 + 0.6 * light.color * saturate(dot(n, light.direction) * 0.5 + 0.5);
                // 유리에 닿은 물 끝이 살짝 말려 올라가 빛난다
                color += float3(0.45, 0.62, 0.66) * (1.0 - smoothstep(0.0, 0.022, down)) * 0.55;
                color += Sky(0.5) * pow(1.0 - saturate(dot(n, view)), 4.0) * 0.25;
                return half4(color, 1);
            }

            half4 frag(Varyings i) : SV_Target { return i.data.y > 0.5 ? Surface(i) : Wall(i); }
            ENDHLSL
        }
    }
}
