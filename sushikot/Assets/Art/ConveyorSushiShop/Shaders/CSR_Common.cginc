// Conveyor Sushi Restaurant - shared helpers for the pack's shaders.
// All shaders in this folder are unlit CG programs (no lighting library), so the same file renders in the
// Built-in Render Pipeline and in URP (URP draws untagged passes as SRPDefaultUnlit).
#ifndef CSR_COMMON_INCLUDED
#define CSR_COMMON_INCLUDED

#include "UnityCG.cginc"

// Optional globals: a scene script may set them; otherwise the defaults below are used.
float4 _CSR_RoomLight;     // rgb = colour of the ceiling lights * intensity, w = 1 when set
float4 _CSR_RoomAmbient;   // rgb = colour of the walls/floor seen in reflections, w = 1 when set

float4 _CSR_TimeOverride;   // y = seconds, w = 1 when set (for offline rendering); otherwise the normal shader time is used
float CSR_Time() { return _CSR_TimeOverride.w > 0.5 ? _CSR_TimeOverride.y : _Time.y; }

float3 CSR_RoomLightColor() { return _CSR_RoomLight.w > 0.5 ? _CSR_RoomLight.rgb : float3(1.0, 0.94, 0.84); }
float3 CSR_RoomAmbientColor() { return _CSR_RoomAmbient.w > 0.5 ? _CSR_RoomAmbient.rgb : float3(0.42, 0.37, 0.31); }

float CSR_Hash(float2 p)
{
    p = frac(p * float2(233.34, 851.73));
    p += dot(p, p + 23.45);
    return frac(p.x * p.y);
}

float CSR_Noise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = CSR_Hash(i);
    float b = CSR_Hash(i + float2(1, 0));
    float c = CSR_Hash(i + float2(0, 1));
    float d = CSR_Hash(i + float2(1, 1));
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

float CSR_Fbm(float2 p)
{
    float s = 0.0, a = 0.5;
    for (int k = 0; k < 4; k++) { s += a * CSR_Noise(p); p = p * 2.03 + 17.1; a *= 0.5; }
    return s;
}

// A fake shop interior seen in a reflection: a ceiling with a grid of bright light panels above,
// warm walls at the horizon and a darker floor below. r = world reflection vector.
float3 CSR_RoomReflection(float3 r, float gridScale)
{
    float3 amb = CSR_RoomAmbientColor();
    float3 lightC = CSR_RoomLightColor();
    float up = r.y;
    float3 c = lerp(amb * 0.45, amb, saturate(up * 2.0 + 0.6));            // floor -> walls
    c = lerp(c, amb * 1.25 + lightC * 0.08, saturate(up * 1.6 - 0.2));      // walls -> ceiling
    if (up > 0.05)
    {
        // project onto a ceiling plane and draw rounded light panels on a grid
        float2 p = r.xz / up * gridScale;
        float2 cell = abs(frac(p) - 0.5);
        float panel = smoothstep(0.26, 0.18, max(cell.x * 0.7, cell.y * 1.6));
        float fade = saturate((up - 0.05) * 3.0) * saturate(1.6 - length(r.xz / up) * 0.18);
        c += lightC * panel * fade * 1.6;
    }
    return c;
}

#endif
