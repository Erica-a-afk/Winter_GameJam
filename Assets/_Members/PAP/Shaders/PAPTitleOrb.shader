// 이름의 O 자리에서 도는 구슬. 한 바퀴를 나눠 찍은 그림판에서 앞뒤 두 장을 골라, 땅을 그 사이 각도만큼 더 돌려 겹친다.
// 그래서 적은 장수로도 끊기지 않고 돈다. _Mix로 다음 구슬의 그림판에 넘어간다.
Shader "PAP/TitleOrb"
{
    Properties
    {
        [PerRendererData] _MainTex ("도는 그림판", 2D) = "white" {}
        _NextTex ("다음 구슬의 그림판", 2D) = "white" {}
        _Turn ("돈 장수", Float) = 0
        _Mix ("다음 구슬로 넘어간 정도", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            // TitleBuilder의 그림판과 같아야 한다: 가로 여덟, 세로 넷, 내려다보는 각도 34도
            #define COLUMNS 8.0
            #define ROWS 4.0
            #define PITCH 0.5934
            // 구슬 속 땅이 한가운데에서 내려와 있는 만큼
            #define GROUND -0.1

            sampler2D _MainTex, _NextTex;
            float _Turn, _Mix;

            struct Attributes { float4 pos : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 pos : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.pos);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            // 땅 위의 자리를 angle만큼 돌려 그 장에서 읽을 곳을 찾는다
            float2 Spin(float2 at, float angle)
            {
                float s, c, tilt = sin(PITCH);
                sincos(angle, s, c);
                float2 ground = float2(at.x, (at.y - GROUND) / tilt);
                ground = float2(ground.x * c + ground.y * s, ground.y * c - ground.x * s);
                float2 to = float2(ground.x, ground.y * tilt + GROUND);
                return to * min(1, 0.97 / max(length(to), 0.001));
            }

            float3 Cell(sampler2D sheet, float index, float2 at, float2 dx, float2 dy)
            {
                float2 size = float2(1 / COLUMNS, 1 / ROWS), cell = float2(fmod(index, COLUMNS), floor(index / COLUMNS));
                return tex2Dgrad(sheet, (cell + at * 0.5 + 0.5) * size, dx, dy).rgb;
            }

            float4 frag(Varyings i) : SV_Target
            {
                float2 at = i.uv * 2 - 1;
                float reach = length(at), edge = fwidth(reach);
                float2 dx = ddx(i.uv) / float2(COLUMNS, ROWS), dy = ddy(i.uv) / float2(COLUMNS, ROWS);
                float count = COLUMNS * ROWS, turn = fmod(_Turn, count), from = floor(turn), t = turn - from, stride = UNITY_TWO_PI / count;
                float next = fmod(from + 1, count);
                float2 back = Spin(at, t * stride), ahead = Spin(at, (t - 1) * stride);
                float3 color = lerp(Cell(_MainTex, from, back, dx, dy), Cell(_MainTex, next, ahead, dx, dy), t);
                float3 other = lerp(Cell(_NextTex, from, back, dx, dy), Cell(_NextTex, next, ahead, dx, dy), t);
                color = lerp(color, other, _Mix);

                // 유리는 돌지 않는다. 테두리는 밝게, 왼쪽 위는 빛을 받아 더 밝게
                float rim = smoothstep(0.84, 0.97, reach), lit = saturate(dot(at, float2(-0.6, 0.8)));
                color = lerp(color, float3(0.96, 0.94, 0.88), rim * (0.68 + 0.27 * lit));
                color += 0.4 * exp(-dot(at - float2(-0.42, 0.52), at - float2(-0.42, 0.52)) * 130);
                return float4(color, i.color.a * saturate((0.985 - reach) / max(edge, 0.0001) + 0.5));
            }
            ENDCG
        }
    }
}
