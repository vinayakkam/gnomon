#ifndef GNOMON_COMMON
#define GNOMON_COMMON
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

float4 _AmbSky, _AmbGround, _FogCol, _SunGlow, _Focus;
float4 _LampPos[16]; float4 _LampCol[16]; int _LampCount;

float Bayer(float2 p)
{
    uint2 q = (uint2)p & 3; const float m[16] = { 0,8,2,10, 12,4,14,6, 3,11,1,9, 15,7,13,5 };
    return (m[q.y * 4 + q.x] + 0.5) / 16;
}
/// Lets the camera see the player through whatever stands between them.
void SeeThrough(float3 w, float2 px)
{
    float3 a = _WorldSpaceCameraPos, d = _Focus.xyz - a; float len = length(d); d /= len;
    clip(saturate((length(w - a) - 1.3) / 1.5) - Bayer(px) * 0.98);   // nothing may fill the screen by standing right at the camera
    float t = dot(w - a, d); if (t > len - 0.7) return;
    float r = length(w - a - d * max(t, 0)); clip(saturate((r - 0.55) / 0.9) - Bayer(px) * 0.98);
}
/// Normal mapping that needs no tangents in the mesh.
float3 Bump(float3 n, float3 w, float2 uv, float3 t)
{
    float3 dx = ddx(w), dy = ddy(w); float2 ux = ddx(uv), uy = ddy(uv);
    float3 px = cross(dy, n), py = cross(n, dx); float3 T = px * ux.x + py * uy.x, B = px * ux.y + py * uy.y;
    float k = 1 / sqrt(max(max(dot(T, T), dot(B, B)), 1e-12)); return normalize(T * k * t.x + B * k * t.y + n * t.z);
}
float3 Fog(float3 c, float3 w)
{
    float3 v = w - _WorldSpaceCameraPos; float d = length(v); v /= d;
    float f = 1 - exp(-pow(max(d * _FogCol.a, 0), 1.4)); f *= saturate(1.15 - w.y * 0.012);
    float g = pow(saturate(dot(v, _MainLightPosition.xyz)), 6);
    return lerp(c, _FogCol.rgb + _SunGlow.rgb * g * 0.6, f);
}
struct Mat { float3 alb; float spec, gloss, metal, trans, ao; };
float3 Lit(Mat m, float3 n, float3 geo, float3 w)
{
    float3 V = normalize(_WorldSpaceCameraPos - w); Light sun = GetMainLight(TransformWorldToShadowCoord(w + geo * 0.04)); float3 L = sun.direction;
    float nl = saturate(dot(n, L)), nv = saturate(dot(n, V)), at = sun.shadowAttenuation; float3 f0 = lerp(m.spec.xxx, m.alb, m.metal), dif = m.alb * (1 - m.metal);
    float back = saturate(dot(-n, L)) * 0.5 + pow(saturate(dot(-V, L)), 4);
    float3 c = dif * sun.color * at * (nl + m.trans * back * 0.7);
    float3 H = normalize(L + V); c += f0 * sun.color * at * nl * pow(saturate(dot(n, H)), m.gloss) * (m.gloss * 0.12 + 0.6);
    float3 R = reflect(-V, n), env = lerp(_AmbGround.rgb, _AmbSky.rgb * 1.5, saturate(R.y * 0.8 + 0.4));
    c += (dif * lerp(_AmbGround.rgb, _AmbSky.rgb, n.y * 0.5 + 0.5) + env * (f0 * (0.4 + m.metal * 0.6) + pow(1 - nv, 5) * 0.12)) * m.ao;
    for (int k = 0; k < _LampCount; k++)
    {
        float3 v = _LampPos[k].xyz - w; float l = length(v); v /= max(l, 0.01); float a = saturate(1 - pow(max(l / _LampPos[k].w, 0), 2)); a = a * a / (1 + l * l * 0.18);
        float d = saturate(dot(n, v) * 0.8 + 0.2); c += _LampCol[k].rgb * a * (dif * d * 1.6 + f0 * pow(saturate(dot(n, normalize(v + V))), m.gloss) * 2);
    }
    return c;
}
#endif
