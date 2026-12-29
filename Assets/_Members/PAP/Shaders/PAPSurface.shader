// 정점 색으로 물들이고, 사진 재질에서 얻은 결과 요철, 거칠기를 입히는 셰이더.
// 정점 색의 알파는 발광 세기(0 = 발광 없음), UV0.x는 물이 들어온 뒤 초록이 되는 정도.
// 조형물의 UV1: x = 재질 번호, y = 1이면 zw에 적힌 좌표(m)로 입히고 0이면 세 방향에서 입힌다.
// 지형의 UV1: x = 흙길, y = 모래의 양.
Shader "PAP/Surface"
{
    Properties
    {
        _DetailTex ("Detail (RGB 평균 대비 밝기 절반, A 그늘)", 2DArray) = "gray" {}
        _ShapeTex ("Shape (A,G 기울기, R 거칠기, B 금속)", 2DArray) = "gray" {}
        _Layer ("Layer (-1 = 정점에 적힌 번호)", Float) = -1
        [Toggle] _Terrain ("Terrain", Float) = 0
        _PathLayer ("Path Layer", Float) = 5
        _ShoreLayer ("Shore Layer", Float) = 6
        _CliffLayer ("Cliff Layer", Float) = 0
        _Detail ("Detail", Range(0, 1)) = 1
        _Bump ("Bump", Range(0, 2)) = 1
        _Smooth ("Extra Smoothness", Range(0, 1)) = 0
        _Dissolve ("Dissolve", Range(0, 1)) = 0
        _Bloom ("Bloom", Range(0, 1)) = 0
        [Toggle] _Mood ("Isle Mood", Float) = 1
        _Moss ("Moss", Range(0, 1)) = 1
        _Cover ("눈, 모래, 재가 덮이는 정도", Range(0, 1)) = 1
        [HideInInspector] _StencilMark ("Stencil Mark", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        HLSLINCLUDE
        #pragma target 3.5
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "PAPCommon.hlsl"
        #include "PAPMood.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float _Layer, _Terrain, _PathLayer, _ShoreLayer, _CliffLayer, _Detail, _Bump, _Smooth, _Dissolve, _Bloom, _Mood, _Moss, _Cover;
        CBUFFER_END
        void ClipDissolve(float2 pixel)
        {
            clip(frac(52.9829189 * frac(dot(pixel, float2(0.06711056, 0.00583715)))) - _Dissolve + 0.001);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            // 거북이와 물건만 _StencilMark = 8. 가려진 부분을 그리는 PAPHidden이 이 표시를 본다
            Stencil { Ref [_StencilMark] WriteMask 8 Comp Always Pass Replace }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            TEXTURE2D_ARRAY(_DetailTex); SAMPLER(sampler_DetailTex);
            TEXTURE2D_ARRAY(_ShapeTex); SAMPLER(sampler_ShapeTex);

            // 재질마다 사진 한 장이 덮는 너비(m)의 역수. 순서는 Surface enum과 같다
            static const float Tiling[13] = { 0.21, 0.42, 0.62, 0.8, 0.26, 0.24, 0.19, 0.15, 0.2, 1.1, 0.7, 2.2, 1.0 };
            static const float Plain = 12;

            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; float4 surface : TEXCOORD1; };
            struct Varyings
            {
                float4 pos : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float bloom : TEXCOORD2;
                float3 local : TEXCOORD3; float3 localNormal : TEXCOORD4; float4 surface : TEXCOORD5; float4 color : COLOR;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.pos.xyz);
                o.pos = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                // 움직이는 물건에서 결이 미끄러지지 않도록 물건을 기준으로 입힌다
                o.local = v.pos.xyz;
                o.localNormal = v.normal;
                o.color = v.color;
                o.bloom = v.uv.x;
                o.surface = v.surface;
                return o;
            }

            struct Texel { float3 tint; float ao, rough, metal; float2 slope; };

            Texel Load(float2 uv, float layer)
            {
                float4 a = SAMPLE_TEXTURE2D_ARRAY(_DetailTex, sampler_DetailTex, uv, layer), b = SAMPLE_TEXTURE2D_ARRAY(_ShapeTex, sampler_ShapeTex, uv, layer);
                Texel t;
                t.tint = a.rgb * 2.0;
                t.ao = a.a;
                t.rough = b.r;
                t.metal = b.b;
                t.slope = float2(b.a, b.g) * 2.0 - 1.0;
                return t;
            }

            Texel Mix(Texel a, Texel b, float t)
            {
                a.tint = lerp(a.tint, b.tint, t);
                a.ao = lerp(a.ao, b.ao, t);
                a.rough = lerp(a.rough, b.rough, t);
                a.metal = lerp(a.metal, b.metal, t);
                a.slope = lerp(a.slope, b.slope, t);
                return a;
            }

            // 경계가 뿌옇게 섞이지 않고, 밝은 알갱이부터 드러나게 한다
            float Edge(float weight, Texel over)
            {
                return smoothstep(0.35, 0.65, weight + (dot(over.tint, 0.333) - 1.0) * 0.35 * saturate(weight * (1.0 - weight) * 4.0));
            }

            // 넓은 땅에서 같은 무늬가 되풀이되어 보이지 않게, 크기와 방향이 다른 것을 얼룩덜룩 섞는다
            Texel Ground(float2 p, float layer)
            {
                float scale = Tiling[(int)layer];
                Texel t = Load(p * scale, layer), other = Load(float2(p.y, -p.x) * scale * 0.61 + 0.37, layer);
                other.slope = float2(-other.slope.y, other.slope.x);
                return Mix(t, other, smoothstep(0.35, 0.65, ValueNoise(p * 0.23)));
            }

            // 세 방향에서 입힌다. 기울기는 바로 법선에 더할 수 있게 돌려준다
            Texel Triplanar(float3 p, float3 n, float layer, out float3 bend)
            {
                float3 w = pow(abs(n), 5.0);
                w /= w.x + w.y + w.z;
                p *= Tiling[(int)layer];
                Texel x = Load(p.zy, layer), y = Load(p.xz + 0.31, layer), z = Load(p.xy + 0.67, layer);
                bend = float3(0, x.slope.y, x.slope.x) * w.x + float3(y.slope.x, 0, y.slope.y) * w.y + float3(z.slope, 0) * w.z;
                Texel t = Mix(x, z, w.z / max(w.x + w.z, 1e-4));
                return Mix(t, y, w.y);
            }

            half4 frag(Varyings i) : SV_Target
            {
                ClipDissolve(i.pos.xy);
                float3 n = SafeNormal(i.normal), base = pow(max(i.color.rgb, 0), 2.2), albedo = base, bend = 0;
                float wide = ValueNoise(i.world.xz * 0.17) * 0.6 + ValueNoise(i.world.xz * 0.55 + 9.0) * 0.4 - 0.5;
                Texel t;

                if (_Terrain > 0.5)
                {
                    float2 p = i.world.xz;
                    // 두 섬이 맞물린 땅은 꼭짓점에 두 재질(z = 앞 + 뒤 * 16)과 섞이는 정도(w)가 적혀 있다
                    if (_Layer >= 0) t = Ground(p, _Layer);
                    else
                    {
                        float pair = round(i.surface.z), second = floor(pair / 16.0);
                        t = Ground(p, pair - second * 16.0);
                        if (i.surface.w > 0.003)
                        {
                            Texel over = Ground(p, second);
                            t = Mix(t, over, Edge(i.surface.w, over));
                        }
                    }

                    // 물이 들어온 뒤 물가가 초록으로 바뀐다
                    float green = saturate((i.bloom * 1.35 + wide * 0.7) * _Bloom) * step(0.02, i.bloom) * smoothstep(0.55, 0.85, n.y);
                    if (green > 0.01)
                    {
                        t = Mix(t, Load(p * Tiling[4], 4), green);
                        albedo = lerp(albedo, float3(0.10, 0.165, 0.035), green);
                    }

                    Texel path = Load(p * Tiling[(int)_PathLayer], _PathLayer), shore = Load(p * Tiling[(int)_ShoreLayer], _ShoreLayer);
                    t = Mix(t, path, Edge(i.surface.x, path) * (1.0 - green));
                    t = Mix(t, shore, Edge(i.surface.y, shore));
                    bend = float3(t.slope.x, 0, t.slope.y);

                    float cliff = smoothstep(0.86, 0.68, n.y);
                    if (cliff > 0.01)
                    {
                        float3 rockBend;
                        Texel rock = Triplanar(i.world, n, _CliffLayer, rockBend);
                        cliff = Edge(cliff, rock);
                        t = Mix(t, rock, cliff);
                        bend = lerp(bend, rockBend * 1.4, cliff);
                    }
                }
                else
                {
                    float layer = _Layer >= 0 ? _Layer : round(i.surface.x);
                    if (layer >= Plain)
                    {
                        t.tint = 1;
                        t.ao = 1;
                        t.rough = 0.72;
                        t.metal = 0;
                        t.slope = 0;
                    }
                    else if (i.surface.y > 0.5)
                    {
                        // 판자와 기둥은 결이 길이를 따라간다. 좌표가 늘어나는 쪽을 화면에서 재서 요철의 방향을 구한다
                        float2 uv = i.surface.zw;
                        t = Load(uv * Tiling[(int)layer], layer);
                        float3 px = ddx(i.world), py = ddy(i.world);
                        float2 ux = ddx(uv), uy = ddy(uv);
                        float3 cy = cross(py, n), cx = cross(n, px);
                        float3 tangent = cy * ux.x + cx * uy.x, along = cy * ux.y + cx * uy.y;
                        float size = rsqrt(max(max(dot(tangent, tangent), dot(along, along)), 1e-12));
                        bend = (tangent * t.slope.x + along * t.slope.y) * size;
                    }
                    else
                    {
                        t = Triplanar(i.local, SafeNormal(i.localNormal), layer, bend);
                        bend = TransformObjectToWorldDir(bend, false);
                    }
                }

                albedo *= lerp(1.0, t.tint, _Detail);
                // 볕에 바랜 곳과 때가 낀 곳
                albedo *= 1.0 + wide * 0.34;
                float rim = 0, wet = 0;
                float4 mood = IsleMood(i.world, rim);
                mood.w *= _Moss;
                mood.x *= _Cover;
                mood.z = max(mood.z, mood.z * _Cover);
                // 사막의 모래는 땅에만 두껍게 덮인다. 땅 위에 선 것들은 제 빛깔이 남아야 무엇인지 보인다
                float dust = saturate(mood.y - 1.0);
                mood.y = min(mood.y, 1.0) * lerp(1.0, lerp(0.6, 1.0, _Terrain) * _Cover, dust) + dust * lerp(0.42, 1.0, _Terrain) * _Cover;
                if (_Mood > 0.5) wet = ApplyMood(mood, i.world, n.y - _Terrain * saturate(i.surface.x) * 0.52, dot(t.tint, 0.333), albedo);
                n = SafeNormal(n + bend * _Bump * (1.0 - wet * 0.4));

                float ao = lerp(1.0, t.ao, _Detail);
                #if defined(_SCREEN_SPACE_OCCLUSION)
                ao *= SampleAmbientOcclusion(GetNormalizedScreenSpaceUV(i.pos));
                #endif

                float smooth = lerp(saturate(1.0 - t.rough) * 0.8, 0.9, max(_Smooth, wet * 0.55)), alpha = 1;
                BRDFData brdf;
                InitializeBRDFData(albedo, t.metal, 0.0, smooth, alpha, brdf);
                float3 view = GetWorldSpaceNormalizeViewDir(i.world);
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float3 result = LightingPhysicallyBased(brdf, light, n, view);

                // 하늘빛과 땅에서 튀는 빛, 하늘이 비친 반사
                float3 ambient = lerp(float3(0.17, 0.15, 0.13), float3(0.31, 0.38, 0.49), n.y * 0.5 + 0.5) * (1.0 + _PAPSkyTint.rgb);
                float3 mirrored = reflect(-view, n);
                float3 sky = lerp(float3(0.10, 0.09, 0.08), float3(0.42, 0.52, 0.66), smoothstep(-0.2, 0.7, mirrored.y)) * (1.0 + _PAPSkyTint.rgb);
                float fresnel = pow(1.0 - saturate(dot(n, view)), 4.0);
                result += (brdf.diffuse * ambient + sky * lerp(brdf.specular, brdf.grazingTerm, fresnel) * (0.25 + smooth * 0.75)) * ao;

                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = i.world;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.pos);
                uint count = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light extra = GetAdditionalLight(lightIndex, i.world);
                    result += LightingPhysicallyBased(brdf, extra, n, view) + brdf.diffuse * extra.color * (extra.distanceAttenuation * 0.15);
                LIGHT_LOOP_END
                #endif

                result += base * i.color.a * 2.5 + float3(0.55, 0.72, 0.80) * rim * 0.55;

                // 멀수록 옅게 바랜다
                float haze = saturate((distance(_WorldSpaceCameraPos, i.world) - 45.0) / 650.0) * 0.5;
                result = lerp(result, float3(0.36, 0.50, 0.60), haze);
                return half4(result, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; };
            float4 vert(Attributes v) : SV_POSITION
            {
                float3 world = TransformObjectToWorld(v.pos.xyz);
                float3 normal = TransformObjectToWorldNormal(v.normal);
                float4 clip = TransformWorldToHClip(ApplyShadowBias(world, normal, _LightDirection));
                return ApplyShadowClamping(clip);
            }
            half4 frag(float4 pos : SV_POSITION) : SV_Target { ClipDissolve(pos.xy); return 0; }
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
            float4 vert(float4 pos : POSITION) : SV_POSITION { return TransformObjectToHClip(pos.xyz); }
            half4 frag(float4 pos : SV_POSITION) : SV_Target { ClipDissolve(pos.xy); return pos.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; };
            struct Varyings { float4 pos : SV_POSITION; float3 normal : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(v.pos.xyz);
                o.normal = TransformObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(Varyings i) : SV_Target { ClipDissolve(i.pos.xy); return half4(SafeNormal(i.normal), 0); }
            ENDHLSL
        }
    }
}
