#ifndef PAP_MOOD_INCLUDED
#define PAP_MOOD_INCLUDED

// 섬마다 내려앉은 추위(x), 더위(y), 비(z), 숲(w). 값은 Moods.cs가 넣는다. 아무도 넣지 않는 씬에서는 모두 0이다
float4 _IsleSpot[5]; // xy = 섬 한가운데, z = 반폭
float4 _IsleWave[5]; // xy = 물결이 퍼지는 자리, z = 반지름, w = 물결의 빛
float4 _IsleFrom[5], _IsleTo[5];

float4 IsleMood(float3 world, out float rim)
{
    rim = 0;
    for (int k = 0; k < 5; k++)
    {
        float2 d = abs(world.xz - _IsleSpot[k].xy);
        if (max(d.x, d.y) >= _IsleSpot[k].z) continue;
        float reach = distance(world.xz, _IsleWave[k].xy) + (ValueNoise(world.xz * 1.3) - 0.5) * 1.3;
        float t = smoothstep(-0.45, 0.45, _IsleWave[k].z - reach);
        rim = saturate(1.0 - abs(t * 2.0 - 1.0)) * _IsleWave[k].w;
        return lerp(_IsleFrom[k], _IsleTo[k], t);
    }
    return 0;
}

// 눈이 쌓이고, 그을고, 이끼가 끼고, 젖는다. up은 면이 하늘을 보는 정도. 젖은 정도를 돌려준다
float ApplyMood(float4 mood, float3 world, float up, float grain, inout float3 albedo)
{
    float speck = ValueNoise(world.xz * 2.7) * 0.6 + ValueNoise(world.xz * 7.9) * 0.4 - 0.5;
    float gray = dot(albedo, 0.333);
    albedo = lerp(albedo, gray * float3(1.22, 0.86, 0.60), mood.y * 0.55);
    float moss = mood.w * smoothstep(0.55, 0.80, up) * smoothstep(0.38, 0.62, ValueNoise(world.xz * 0.9 + 4.0) + speck * 0.3);
    albedo = lerp(albedo, float3(0.075, 0.135, 0.028) * grain, moss * 0.85);
    albedo = lerp(albedo, albedo * float3(0.74, 0.90, 1.08), mood.x * 0.7);
    float snow = mood.x * smoothstep(0.34, 0.66, up + speck * 0.45);
    albedo = lerp(albedo, float3(0.50, 0.58, 0.67) * lerp(1.0, grain, 0.35), snow * 0.92);
    albedo *= lerp(1.0, 0.52, mood.z);
    return mood.z;
}
#endif
