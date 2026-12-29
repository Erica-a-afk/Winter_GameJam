#ifndef PAP_COMMON_INCLUDED
#define PAP_COMMON_INCLUDED

// 섬마다 다른 하늘빛. 1에서 벗어난 만큼이다. WorldAir가 넣는다
float4 _PAPSkyTint;

// 길이가 0인 법선을 그냥 normalize하면 깨진 픽셀이 되고, 블룸이 그것을 하얗고 큰 빛으로 퍼뜨린다
float3 SafeNormal(float3 n)
{
    float size = dot(n, n);
    return size > 1e-8 ? n * rsqrt(size) : float3(0, 1, 0);
}

float Hash21(float2 p)
{
    p = frac(p * float2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return frac(p.x * p.y);
}

float2 Hash22(float2 p)
{
    float n = Hash21(p);
    return float2(n, Hash21(p + n + 17.1));
}

float ValueNoise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = Hash21(i);
    float b = Hash21(i + float2(1, 0));
    float c = Hash21(i + float2(0, 1));
    float d = Hash21(i + float2(1, 1));
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

// 셀 경계까지의 거리. 물결 무늬와 용암 균열에 쓴다.
float CellEdge(float2 p, float time)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    float nearest = 8.0;
    float second = 8.0;
    for (int y = -1; y <= 1; y++)
    {
        for (int x = -1; x <= 1; x++)
        {
            float2 o = float2(x, y);
            float2 h = Hash22(cell + o);
            float2 r = o + 0.5 + 0.38 * sin(time + 6.2831 * h) - f;
            float dist = dot(r, r);
            if (dist < nearest) { second = nearest; nearest = dist; }
            else if (dist < second) { second = dist; }
        }
    }
    return sqrt(second) - sqrt(nearest);
}
#endif
