// 집을 수 있는 물건을 두르는 흰 선. 법선 쪽으로 화면 픽셀만큼 부풀린 뒷면을 그린다.
// 물건이 그려진 자리(스텐실 8)에는 그리지 않아 바깥 윤곽만 남는다.
Shader "PAP/Outline"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 1)
        _Width ("Width (px, 1080p)", Float) = 5.5
        _Grow ("Grow", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+450" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Front
            ZWrite Off
            Stencil { Ref 8 ReadMask 8 Comp NotEqual }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Width, _Grow;
            CBUFFER_END
            struct Attributes { float4 pos : POSITION; float3 normal : NORMAL; };

            float4 vert(Attributes v) : SV_POSITION
            {
                float4 pos = TransformObjectToHClip(v.pos.xyz);
                float2 way = mul((float3x3)UNITY_MATRIX_VP, TransformObjectToWorldNormal(v.normal)).xy;
                way.x *= _ScreenParams.x / _ScreenParams.y;
                way *= rsqrt(max(dot(way, way), 1e-8));
                // 해상도가 달라도 굵기가 같아 보이게 화면 높이를 기준으로 한다
                pos.xy += way * float2(_ScreenParams.y / _ScreenParams.x, 1.0) * (_Width * _Grow * 2.0 / 1080.0) * pos.w;
                return pos;
            }

            half4 frag() : SV_Target { return half4(_Color.rgb, 1); }
            ENDHLSL
        }
    }
}
