// The valley floor and hills: grass, trodden earth and cobbles blended by vertex colour, rock wherever it is steep.
Shader "Gnomon/Ground"
{
    Properties { _Grass("Grass", 2D) = "white" {} _GrassN("", 2D) = "bump" {} _Dirt("Dirt", 2D) = "white" {} _DirtN("", 2D) = "bump" {} _Rock("Rock", 2D) = "white" {} _RockN("", 2D) = "bump" {} _Cobble("Cobble", 2D) = "white" {} _CobbleN("", 2D) = "bump" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Common.hlsl"
        struct A { float4 p:POSITION; float3 n:NORMAL; float4 c:COLOR; };
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            TEXTURE2D(_Grass); TEXTURE2D(_GrassN); TEXTURE2D(_Dirt); TEXTURE2D(_DirtN); TEXTURE2D(_Rock); TEXTURE2D(_RockN); TEXTURE2D(_Cobble); TEXTURE2D(_CobbleN); SAMPLER(sampler_Grass);
            struct V { float4 p:SV_POSITION; float3 n:TEXCOORD0; float3 w:TEXCOORD1; float4 c:COLOR; };
            V vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.n = i.n; o.c = i.c; return o; }
            #define T(t, uv) SAMPLE_TEXTURE2D(t, sampler_Grass, uv)
            half4 frag(V i) : SV_Target
            {
                float3 n = normalize(i.n); float2 u = i.w.xz / 6; float big = T(_Dirt, i.w.xz / 47).a, mid = T(_Dirt, i.w.zx / 17).a;
                // Alpha holds the height of each texture, so stones poke out of earth and earth lies between grass.
                float4 g = T(_Grass, u), d = T(_Dirt, u * 1.1), c = T(_Cobble, u * 1.5); float3 gn = T(_GrassN, u).xyz * 2 - 1, dn = T(_DirtN, u * 1.1).xyz * 2 - 1, cn = T(_CobbleN, u * 1.5).xyz * 2 - 1;
                g.rgb *= lerp(float3(0.72, 0.8, 0.62), float3(1.3, 1.18, 0.95), saturate(big * 1.6 - 0.3)) * (0.75 + mid * 0.5); d.rgb *= 0.7 + mid * 0.6;
                float k = saturate((i.c.r * 1.7 - 0.35 + (d.a - g.a) * 0.9 + (mid - 0.5) * 0.5) * 2.5); float3 alb = lerp(g.rgb, d.rgb, k), tn = lerp(gn, dn, k); float gloss = 8, spec = 0.02;
                k = saturate((i.c.g * 2 - 0.75 + (c.a - 0.45) * 1.2) * 4); alb = lerp(alb, c.rgb, k); tn = lerp(tn, cn, k); spec = lerp(spec, 0.05, k); gloss = lerp(gloss, 24, k);
                float3 wn = normalize(n + float3(tn.x, 0, tn.y) * 0.9);
                // Rock, projected from the side the slope faces.
                float2 q = pow(abs(n.xz) + 0.001, 4); q /= q.x + q.y; float4 r = T(_Rock, i.w.zy / 5.3) * q.x + T(_Rock, i.w.xy / 5.3) * q.y; float4 r2 = T(_Rock, i.w.zy / 17 + 0.37) * q.x + T(_Rock, i.w.xy / 17 + 0.37) * q.y; r.rgb *= 0.68 + r2.a * 0.62; r.a = r.a * 0.65 + r2.a * 0.35;
                float3 nx = T(_RockN, i.w.zy / 5.3).xyz * 2 - 1, nz = T(_RockN, i.w.xy / 5.3).xyz * 2 - 1;
                float s = saturate((1 - n.y - 0.2 + (r.a - 0.5) * 0.22) * 9); alb = lerp(alb, r.rgb * (0.8 + mid * 0.4), s);
                float3 rw = normalize(n + (float3(0, nx.y, nx.x) * q.x + float3(nz.x, nz.y, 0) * q.y) * 0.85); wn = normalize(lerp(wn, rw, s));
                alb = lerp(alb, alb * 0.45, saturate(-i.w.y * 4)); spec = lerp(spec, 0.3, saturate(-i.w.y * 6)); // wet banks
                Mat m; m.alb = alb; m.spec = spec; m.gloss = gloss; m.metal = 0; m.trans = 0; m.ao = i.c.b;
                return half4(Fog(Lit(m, wn, n, i.w), i.w), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float3 _LightDirection;
            float4 vert(A i) : SV_POSITION { return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(i.p.xyz), i.n, _LightDirection))); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(A i) : SV_POSITION { return TransformObjectToHClip(i.p.xyz); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
