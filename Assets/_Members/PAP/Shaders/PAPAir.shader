// 섬마다 다른 공기. 화면 전체를 덮는 판 하나가 깊이를 읽어 안개와 구름 그림자를 얹는다.
// 안개는 거북이 둘레를 비워 두고 바깥으로 갈수록 짙어져서, 풀고 있는 판은 늘 또렷하다. 값은 WorldAir가 넣는다.
Shader "PAP/Air"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+40" }
        Pass
        {
            Name "Air"
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZTest Always
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "PAPCommon.hlsl"

            float4 _PAPFogColor;   // rgb 안개색, a 가장 짙을 때
            float4 _PAPFogGlow;    // rgb 해 쪽을 볼 때 더해지는 빛, a 구름 그림자
            float4 _PAPFogShape;   // x 옅어지기 시작하는 거리, y 다 짙어지는 거리, z 낮게 깔리는 정도, w 결의 뚜렷함
            float4 _PAPFogDrift;   // xy 흘러온 만큼, z 결의 촘촘함
            float4 _PAPFogFocus;   // xyz 거북이 자리

            struct Varyings { float4 pos : SV_POSITION; };

            Varyings vert(float4 pos : POSITION)
            {
                Varyings o;
                o.pos = float4(pos.xy * 2.0, UNITY_NEAR_CLIP_VALUE, 1.0);
                return o;
            }

            float Wisps(float2 p) { return ValueNoise(p) * 0.6 + ValueNoise(p * 2.3 + 7.1) * 0.28 + ValueNoise(p * 5.1 + 3.7) * 0.12; }

            half4 frag(Varyings i) : SV_Target
            {
                clip(_PAPFogColor.a + _PAPFogGlow.a - 0.004);
                float2 uv = GetNormalizedScreenSpaceUV(i.pos);
                float depth = SampleSceneDepth(uv);
                #if !UNITY_REVERSED_Z
                depth = depth * 2.0 - 1.0;
                #endif
                float3 world = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);
                float3 eye = _WorldSpaceCameraPos, ray = world - eye;
                // 바다는 깊이를 남기지 않아 바닥이 읽힌다. 물 높이에서 끊는다
                if (world.y < 0.0 && eye.y > 0.0) ray *= eye.y / max(eye.y - world.y, 1e-3);
                float far = length(ray);
                float3 look = ray / max(far, 1e-3);
                world = eye + look * min(far, 400.0);

                float2 drift = _PAPFogDrift.xy;
                float wisp = Wisps((world.xz + world.y * 0.35 - drift) * _PAPFogDrift.z);
                float away = distance(world, _PAPFogFocus.xyz);
                float ring = smoothstep(_PAPFogShape.x, _PAPFogShape.y, away);
                float low = lerp(1.0, exp(-max(world.y, 0.0) * 0.35), _PAPFogShape.z);
                float fog = _PAPFogColor.a * ring * low * lerp(1.0, smoothstep(0.18, 0.78, wisp) * 1.25, _PAPFogShape.w);
                fog = saturate(fog);

                Light sun = GetMainLight();
                float toward = pow(saturate(dot(look, sun.direction) * 0.5 + 0.5), 5.0);
                float3 color = _PAPFogColor.rgb + _PAPFogGlow.rgb * toward;

                // 넓은 구름 그림자가 땅과 바다를 천천히 지나간다
                float2 cast = world.xz - sun.direction.xz / max(sun.direction.y, 0.2) * world.y;
                float cloud = smoothstep(0.46, 0.72, Wisps((cast - drift * 1.6) * 0.022 + 31.0)) * _PAPFogGlow.a * (1.0 - smoothstep(150.0, 330.0, far));
                return half4(color * fog, 1.0 - (1.0 - fog) * (1.0 - cloud));
            }
            ENDHLSL
        }
    }
}
