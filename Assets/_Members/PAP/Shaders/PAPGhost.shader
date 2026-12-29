// 구슬이 들어갈 빈자리에 흐리게 비치는 구슬. 유리는 흰 테두리만 남고, 속의 작은 땅은 그 지역의 빛깔로 비친다.
Shader "PAP/Ghost"
{
    Properties
    {
        [Toggle] _Inside ("구슬 속 풍경", Float) = 0
        _Tint ("그 지역의 빛깔", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+50" }
        // 겹친 면이 비쳐 지저분해지지 않게 맨 앞면의 깊이를 먼저 적는다. 유리는 적지 않는다
        Pass
        {
            Name "Front"
            Tags { "LightMode"="SRPDefaultUnlit" }
            ColorMask 0
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Inside;
                half4 _Tint;
            CBUFFER_END
            float4 vert(float4 pos : POSITION) : SV_POSITION { return TransformObjectToHClip(pos.xyz); }
            half4 frag() : SV_Target { clip(_Inside - 0.5); return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "Ghost"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Inside;
                half4 _Tint;
            CBUFFER_END

            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; float4 color : COLOR; };
            struct Varyings { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float3 normal : TEXCOORD1; float3 color : COLOR; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.pos.xyz);
                o.pos = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.color = pow(max(v.color.rgb, 0), 2.2);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float breath = 0.75 + 0.25 * sin(_Time.y * 2.8);
                if (_Inside > 0.5)
                {
                    float light = 0.75 + 0.35 * i.normal.y, gray = dot(i.color, float3(0.3, 0.6, 0.1));
                    return half4(lerp(i.color, _Tint.rgb * (0.55 + gray), 0.7) * light * 1.2, 0.82 * breath);
                }

                float facing = saturate(dot(normalize(i.normal), GetWorldSpaceNormalizeViewDir(i.world)));
                float rim = smoothstep(0.62, 0.25, facing);
                return half4(1, 1, 1, (0.07 + rim * 0.75) * breath);
            }
            ENDHLSL
        }
    }
}
