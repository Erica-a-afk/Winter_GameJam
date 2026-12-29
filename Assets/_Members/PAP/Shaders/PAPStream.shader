// 강·폭포·호수의 물. 바다와 같은 방식으로 깊이를 보고 빛을 흡수하고, 물결이 줄지어 밀려 내려간다.
// UV: x = 폭(-1~1), y = 흐름 방향 거리(m)
Shader "PAP/Stream"
{
    Properties
    {
        _WaveNormal ("Wave Normal", 2D) = "bump" {}
        _FoamTex ("Foam", 2D) = "black" {}
        _Deep ("Deep Scatter", Color) = (0.012, 0.088, 0.112, 1)
        _Shallow ("Shallow Scatter", Color) = (0.045, 0.230, 0.235, 1)
        _Absorb ("Absorption", Vector) = (1.55, 0.50, 0.40, 0)
        _Speed ("Speed (m/s)", Float) = 1.9
        _Height ("Wave Height (m)", Float) = 0.15
        _Foam ("Foam", Range(0, 1)) = 0.4
        _Shore ("Shore Foam", Range(0, 1)) = 1
        _Front ("Flood Front (m)", Float) = 100000
        _Rush ("Flood Scroll (m)", Float) = 0
        _Depth ("Flood Depth (m)", Float) = 0.4
        [Toggle] _World ("Lake (World UV)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-9" }
        Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            ZWrite On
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
                float _Speed, _Height, _Foam, _Shore, _Front, _Rush, _Depth, _World;
            CBUFFER_END
            TEXTURE2D(_WaveNormal); SAMPLER(sampler_WaveNormal);
            TEXTURE2D(_FoamTex); SAMPLER(sampler_FoamTex);

            static const float Spacing = 4.6;

            // 줄지어 밀려오는 물결 한 겹. x = 폭, y = 흐른 거리. 앞은 가파르고 뒤는 길게 늘어진다.
            // 물살이 빠른 가운데가 앞서 나가서 물결이 활처럼 휜다
            float Surge(float2 p, float speed, float spacing, float seed, out float crest)
            {
                float t = _Time.y * speed;
                float along = p.y - t + p.x * p.x * 0.75 + (ValueNoise(float2(p.x * 1.1 + seed, (p.y - t) * 0.45)) - 0.5) * 1.9;
                float cycle = along / spacing;
                float strength = 0.45 + 0.55 * Hash21(float2(floor(cycle), seed));
                float c = frac(cycle);
                float shape = smoothstep(0.25, 0.90, c) * (1.0 - smoothstep(0.90, 1.0, c));
                crest = smoothstep(0.70, 0.92, c) * (1.0 - smoothstep(0.95, 1.0, c)) * strength;
                return shape * strength;
            }

            float RiverHeight(float2 p, out float crest)
            {
                float small;
                float height = Surge(p, _Speed, Spacing, 3.1, crest) + Surge(p * float2(-1.0, 1.0), _Speed * 1.35, Spacing * 0.57, 7.7, small) * 0.4;
                crest = max(crest, small * 0.45);
                return height * _Height;
            }

            // 물머리에서 얼마나 뒤에 있는지(m). 가장자리는 바닥에 쓸려 늦고, 앞줄은 들쭉날쭉하다
            float Lead(float2 p)
            {
                float side = abs(p.x);
                float ragged = (ValueNoise(float2(p.x * 2.3 + 4.0, _Front * 0.35)) - 0.5) * 1.5 + (ValueNoise(float2(p.x * 6.0, _Front * 0.9)) - 0.5) * 0.5;
                return _Front - p.y - 1.5 * min(side * side, 1.0) - 1.1 * max(side - 1.0, 0.0) + ragged;
            }

            // 앞은 절벽처럼 서고 뒤는 길게 눕는 물마루
            float Bore(float lead, float at)
            {
                float d = (lead - at) / (lead < at ? 0.7 : 2.3);
                return exp(-d * d);
            }

            // 마른 바닥에서 원래 수면까지 실제로 차오르는 높이. 큰 물마루 뒤로 두 번 더 밀려온다
            float FloodHeight(float2 p, float lead)
            {
                if (lead > 70.0) return 0.0;
                float fill = 0.45 * smoothstep(-0.9, 0.8, lead) + 0.55 * smoothstep(0.8, 18.0, lead);
                float churn = 0.65 + 0.7 * ValueNoise(float2(p.x * 2.6, p.y * 0.7 - _Time.y * 2.6));
                float bore = Bore(lead, 1.0) * 1.15 * churn + Bore(lead, 7.0) * 0.62 * churn + Bore(lead, 13.5) * 0.34;
                return _Depth * (fill - 1.0) + bore * (_Depth * 0.6 + 0.22);
            }

            // 못과 호수는 잔잔한 너울이 여러 방향에서 겹친다
            float LakeHeight(float2 p)
            {
                float t = _Time.y;
                return (sin(dot(p, float2(0.9, 0.5)) * 1.1 - t * 1.3) + sin(dot(p, float2(-0.45, 0.95)) * 1.7 - t * 1.7) * 0.6 + sin(dot(p, float2(0.98, -0.3)) * 2.9 - t * 2.2) * 0.3) * 0.5 * _Height;
            }

            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 world : TEXCOORD1; float3 normal : TEXCOORD2; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.pos.xyz);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.uv = v.uv;
                float crest;
                float height = _World > 0.5 ? LakeHeight(o.world.xz) : RiverHeight(v.uv, crest) + FloodHeight(v.uv, Lead(v.uv));
                o.world.y += height * saturate(o.normal.y * 1.5 - 0.5);
                o.pos = TransformWorldToHClip(o.world);
                return o;
            }

            float2 Ripple(float2 uv)
            {
                return SAMPLE_TEXTURE2D(_WaveNormal, sampler_WaveNormal, uv).rg * 2.0 - 1.0;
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
                float lead = Lead(i.uv);
                // 아직 물이 닿지 않은 곳은 바닥 밑에 숨어 있지만, 허공을 지나는 수로에서는 잘라 낸다
                if (_World < 0.5) clip(lead + 0.75);

                // UV가 늘어나는 방향을 월드 바닥면에서 구해, 물결의 기울기를 실제 흐름 방향으로 세운다
                float2 wx = ddx(i.world.xz), wy = ddy(i.world.xz);
                float area = wx.x * wy.y - wx.y * wy.x;
                area = abs(area) < 1e-9 ? 1e-9 : area;
                float2 sx = float2(ddx(i.uv.y), ddy(i.uv.y)), cx = float2(ddx(i.uv.x), ddy(i.uv.x));
                float2 downstream = float2(sx.x * wy.y - sx.y * wx.y, sx.y * wx.x - sx.x * wy.x) / area;
                float2 across = float2(cx.x * wy.y - cx.y * wx.y, cx.y * wx.x - cx.x * wy.x) / area;
                downstream /= max(1.0, length(downstream));
                across /= max(1.0, length(across));

                const float e = 0.09;
                float crest = 0, unused, height;
                float2 slope;
                float2 flow; // 거품과 잔물결을 흘려보낼 좌표
                if (_World > 0.5)
                {
                    float2 w = i.world.xz;
                    height = LakeHeight(w);
                    slope = float2(LakeHeight(w + float2(e, 0)) - height, LakeHeight(w + float2(0, e)) - height) / e;
                    flow = w + t * float2(0.10, 0.07);
                }
                else
                {
                    height = RiverHeight(i.uv, crest);
                    slope = downstream * ((RiverHeight(i.uv + float2(0, e), unused) - height) / e) + across * ((RiverHeight(i.uv + float2(e, 0), unused) - height) / e);
                    float swell = FloodHeight(i.uv, lead);
                    slope += downstream * ((FloodHeight(i.uv + float2(0, e), Lead(i.uv + float2(0, e))) - swell) / e) + across * ((FloodHeight(i.uv + float2(e, 0), Lead(i.uv + float2(e, 0))) - swell) / e);
                    // 물머리와 함께 밀려가는 동안에는 거품도 그 속도로 쓸려 간다
                    flow = float2(i.uv.x * 1.7, i.uv.y - t * _Speed - _Rush * 0.85);
                }

                float2 mid = Ripple(flow * float2(0.16, 0.10)) + Ripple(flow.yx * 0.17 + t * 0.03);
                float2 small = Ripple(flow * float2(0.42, 0.27) + t * float2(0.05, -0.04)) + Ripple(flow.yx * 0.51 - t * 0.05);
                float2 tilt = slope * 1.2 + mid * 0.11 + small * 0.09;
                float fall = saturate(1.0 - i.normal.y * 1.15);
                float3 n = normalize(float3(-tilt.x, 1.0, -tilt.y) + float3(i.normal.x, 0, i.normal.z) * 1.5 * fall);
                float3 view = GetWorldSpaceNormalizeViewDir(i.world);

                // 물속 바닥은 물결을 따라 일렁이며 비친다
                float2 uv = GetNormalizedScreenSpaceUV(i.pos);
                float flatDepth = max(0, i.world.y - BottomAt(uv).y);
                float2 bentUv = uv + n.xz * 0.035 * saturate(flatDepth * 1.5);
                float3 bottom = BottomAt(bentUv);
                if (bottom.y > i.world.y) { bentUv = uv; bottom = BottomAt(uv); }
                float depth = max(0, i.world.y - bottom.y);
                float path = min(depth, distance(bottom, i.world)) * 1.7 + 0.12;
                float3 clear = exp(-path * _Absorb.xyz) * (1.0 - fall * 0.7);

                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float shadow = lerp(0.42, 1.0, light.shadowAttenuation);
                float2 c = bottom.xz * 0.2;
                float caustic = min(SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, c + t * 0.02).g, SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, c * 1.31 - t * 0.024).g);
                float3 below = SampleSceneColor(bentUv) * (1.0 + smoothstep(0.35, 0.8, caustic) * 1.3 * light.shadowAttenuation);
                float3 scatter = lerp(_Shallow.rgb, _Deep.rgb, 1.0 - exp(-depth * 0.8)) * shadow;
                // 솟은 물마루는 빛이 비쳐 더 밝고 푸르다
                scatter += _Shallow.rgb * saturate(height / max(_Height, 0.01)) * 0.55 * shadow;
                float3 color = below * clear + scatter * (1.0 - clear);

                float fresnel = 0.02 + 0.98 * pow(1.0 - saturate(dot(n, view)), 5.0);
                float3 mirror = reflect(-view, n);
                float3 sky = lerp(float3(0.58, 0.70, 0.78), float3(0.13, 0.30, 0.54), pow(saturate(abs(mirror.y)), 0.55));
                color = lerp(color, sky, saturate(fresnel * 1.5 + 0.04));
                float shine = saturate(dot(n, normalize(view + light.direction)));
                color += light.color * light.shadowAttenuation * (pow(shine, 420.0) * 4.0 + pow(shine, 70.0) * 0.14);

                // 거품: 부서지는 물마루와 그 뒤에 남는 줄기, 바위에 부딪는 물가, 폭포, 물머리
                float4 lace = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, flow * float2(0.24, 0.15) + n.xz * 0.08);
                float4 lace2 = SAMPLE_TEXTURE2D(_FoamTex, sampler_FoamTex, flow * float2(0.55, 0.34) + 0.37);
                float lattice = lace.r * 0.62 + lace2.r * 0.38;
                // 떨어지는 물은 세로로 길게 찢어져 내린다
                float2 drop = float2(i.uv.x, i.uv.y - t * _Speed * 1.7);
                float streak = ValueNoise(drop * float2(6.0, 0.5)) * 0.5 + ValueNoise(drop * float2(15.0, 0.9) + 3.7) * 0.32 + ValueNoise(drop * float2(34.0, 1.6) + 9.1) * 0.18;
                lattice = lerp(lattice, streak, fall);
                float breathe = 0.5 + 0.5 * sin(t * 1.4 + ValueNoise(i.world.xz * 0.5) * 6.0);
                float edge = 1.0 - smoothstep(0.03, lerp(0.20, 0.42, breathe), depth);
                // 막 지나간 자리는 온통 끓어오르다가 뒤로 갈수록 가라앉고, 뒤따르는 물마루마다 다시 부서진다
                float head = (exp(-max(lead, 0.0) / 6.0) * 1.15 + Bore(lead, 6.4) * 0.35 + Bore(lead, 12.9) * 0.25) * (1.0 - _World);
                float amount = max(max(edge * 0.85 * _Shore, crest * (0.45 + _Foam)), max(fall * 0.7, head));
                amount = max(amount, _Foam * 0.42 * (1.0 - _World));
                float foam = smoothstep(0.46, 0.80, lattice + amount * 0.62 - 0.26) * saturate(amount * 1.7);
                // 무너지는 앞면은 하얗지만, 거품 결이 보이게 완전히 덮지는 않는다
                foam = max(foam, (1.0 - smoothstep(0.2, 1.9, lead)) * (1.0 - _World) * (0.62 + 0.5 * lattice));
                // 거품도 물마루의 굴곡대로 빛을 받아야 두께가 보인다
                float3 swellNormal = normalize(float3(-slope.x, 1.0, -slope.y));
                float facing = saturate(dot(swellNormal, light.direction) * 1.25 + 0.08);
                float3 foamColor = lerp(float3(0.30, 0.42, 0.50), float3(0.95, 1.0, 1.0), facing * shadow) * (0.86 + 0.28 * lattice);
                color = lerp(color, foamColor, saturate(foam * 0.92));
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
