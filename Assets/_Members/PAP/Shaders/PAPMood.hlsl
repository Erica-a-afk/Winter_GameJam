#ifndef PAP_MOOD_INCLUDED
#define PAP_MOOD_INCLUDED

// 섬마다 내려앉은 추위(x), 더위(y), 비(z), 숲(w). 값은 OrbMood.cs가 넣는다. 아무도 넣지 않는 씬에서는 모두 0이다
float4 _IsleSpot[5]; // xy = 섬 한가운데, z = 반폭, w = 세로 반폭(0이면 z와 같다)
float4 _IsleSites[15]; // 섬마다 셋. xy = 옆 섬과 땅을 가르는 기준점, z = 무게
float4 _IsleWave[5]; // xy = 물결이 퍼지는 자리, z = 반지름, w = 물결의 빛
float4 _IsleFrom[5], _IsleTo[5];

// 모래와 눈과 재는 섬을 통째로 덮지 않는다. 바람에 쓸린 듯 군데군데 쌓여서, 그 사이로 섬 본래의 땅과 나무가 넓게 남는다
float DriftOf(float2 at)
{
    float wide = ValueNoise(at * 0.105 + 7.0), blown = ValueNoise(float2(at.x * 0.15 + at.y * 0.07, at.y * 0.40 - at.x * 0.13) + 31.0);
    return smoothstep(0.47, 0.60, wide * 0.62 + blown * 0.38 + (ValueNoise(at * 0.9 + 3.0) - 0.5) * 0.13);
}

float4 IsleMood(float3 world, out float rim)
{
    rim = 0;
    // 섬끼리 맞닿아 범위가 겹친다. 그 가운데 기준점에 가장 가까운 섬 하나만 고르면 경계가 해협과 조각 사이의 바다를 지난다
    int isle = -1;
    float nearest = 0;
    for (int k = 0; k < 5; k++)
    {
        float2 d = abs(world.xz - _IsleSpot[k].xy);
        if (d.x >= _IsleSpot[k].z || d.y >= (_IsleSpot[k].w > 0 ? _IsleSpot[k].w : _IsleSpot[k].z)) continue;
        for (int j = k * 3; j < k * 3 + 3; j++)
        {
            float2 away = world.xz - _IsleSites[j].xy;
            float value = dot(away, away) - _IsleSites[j].z;
            if (isle >= 0 && value >= nearest) continue;
            isle = k;
            nearest = value;
        }
    }

    if (isle < 0) return 0;
    float reach = distance(world.xz, _IsleWave[isle].xy) + (ValueNoise(world.xz * 1.3) - 0.5) * 1.3;
    float t = smoothstep(-0.45, 0.45, _IsleWave[isle].z - reach);
    rim = saturate(1.0 - abs(t * 2.0 - 1.0)) * _IsleWave[isle].w;
    float4 mood = lerp(_IsleFrom[isle], _IsleTo[isle], t);
    // 쌓이지 않은 자리에도 그 세계의 기운은 옅게 돈다. 숲과 비는 섬을 덮어 가리지 않으므로 그대로 둔다
    float thin = lerp(0.16, 1.0, DriftOf(world.xz));
    mood.xy *= thin;
    mood.z = max(mood.z, mood.z * thin);
    return mood;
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
    // 구슬 세계의 사막: 하늘을 보는 면마다 모래가 덮인다. 옛 씬의 더위(1 이하)에서는 나타나지 않는다
    float sand = saturate(mood.y - 1.0) * smoothstep(0.42, 0.72, up + speck * 0.35);
    albedo = lerp(albedo, float3(0.52, 0.35, 0.185) * lerp(1.0, grain, 0.5), sand * 0.88);
    // z가 음수면 비 대신 재가 내려앉는다
    float ash = saturate(-mood.z);
    albedo = lerp(albedo, gray * float3(0.52, 0.50, 0.52), ash * 0.6);
    albedo = lerp(albedo, float3(0.062, 0.056, 0.060) * lerp(1.0, grain, 0.6), ash * smoothstep(0.40, 0.70, up + speck * 0.5) * 0.86);
    float wet = saturate(mood.z);
    albedo *= lerp(1.0, 0.52, wet);
    return wet;
}
#endif
