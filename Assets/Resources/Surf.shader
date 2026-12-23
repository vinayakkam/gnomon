// Everything solid except the ground: textured, bumpy, lit by the sun and up to 16 lamps.
Shader "Gnomon/Surf"
{
    Properties
    {
        [MainTexture] _MainTex("Texture", 2D) = "white" {} [Normal] _Bump("Bump", 2D) = "bump" {} _Tint("Tint", Color) = (1,1,1,1) _Flash("Flash", Color) = (1,1,1,0)
        _Scale("Repeats per unit", Float) = 1 _Spec("Shine", Float) = 0.03 _Gloss("Tightness", Float) = 16 _Metal("Metal", Float) = 0 _Glow("Glow", Float) = 0
        _Trans("Light through", Float) = 0 _Wind("Wind", Float) = 0 _See("See through", Float) = 0 _Soft("Soft normals", Float) = 0 _Cut("Cut out", Float) = 0 _Dissolve("Dissolve", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Cull Off
        HLSLINCLUDE
        #include "Common.hlsl"
        TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex); TEXTURE2D(_Bump); SAMPLER(sampler_Bump);
        CBUFFER_START(UnityPerMaterial)
        float4 _MainTex_ST, _Tint, _Flash; float _Scale, _Spec, _Gloss, _Metal, _Glow, _Trans, _Wind, _See, _Soft, _Cut, _Dissolve;
        CBUFFER_END
        struct A { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; float4 c:COLOR; };
        // Vertex colour: rgb tints, alpha says how freely the point swings in the wind.
        float3 World(A i)
        {
            float3 w = TransformObjectToWorld(i.p.xyz); float t = _Time.y;
            w.xz += _Wind * i.c.a * (float2(sin(t * 1.7 + w.x * 0.6 + w.z * 0.4), cos(t * 1.3 + w.z * 0.7)) * 0.6 + sin(t * 5 + w.x * 3 + w.z * 2) * 0.18); return w;
        }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            struct V { float4 p:SV_POSITION; float3 n:TEXCOORD0; float2 uv:TEXCOORD1; float3 w:TEXCOORD2; float4 c:COLOR; };
            V vert(A i) { V o; o.w = World(i); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv * _Scale; o.c = i.c; return o; }
            half4 frag(V i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv); clip(t.a - 0.42 * _Cut); if (_See > 0.5) SeeThrough(i.w, i.p.xy);
                float3 g = normalize(i.n); float3 f = cross(ddy(i.w), ddx(i.w)); f *= dot(f, _WorldSpaceCameraPos - i.w) < 0 ? -1 : 1;
                if (_Soft < 0.5 && dot(g, f) < 0) g = -g;
                float3 b = SAMPLE_TEXTURE2D(_Bump, sampler_Bump, i.uv).xyz * 2 - 1; float3 n = _Soft > 0.5 ? g : Bump(g, i.w, i.uv, b);
                float gone = 1; if (_Dissolve > 0) { float3 cell = floor(i.w * 20); gone = frac(sin(dot(cell, float3(12.99, 78.23, 37.72))) * 43758.5) - _Dissolve; clip(gone); }
                Mat m; m.alb = t.rgb * _Tint.rgb * i.c.rgb; m.spec = _Spec; m.gloss = _Gloss; m.metal = _Metal; m.trans = _Trans; m.ao = saturate(0.45 + i.w.y * 0.6);
                float3 c = Lit(m, n, g, i.w) + m.alb * _Glow; c = lerp(c, _Flash.rgb, _Flash.a); if (_Dissolve > 0 && gone < 0.14) c = float3(1.1, 0.45, 2.4); return half4(Fog(c, i.w), 1);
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
            struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(A i) { V o; o.p = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(World(i), _LightDirection, _LightDirection))); o.uv = i.uv * _Scale; return o; }
            half4 frag(V i) : SV_Target { clip(SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).a - 0.42 * _Cut); return 0; }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; float3 w:TEXCOORD1; };
            V vert(A i) { V o; o.w = World(i); o.p = TransformWorldToHClip(o.w); o.uv = i.uv * _Scale; return o; }
            half4 frag(V i) : SV_Target { clip(SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).a - 0.42 * _Cut); if (_See > 0.5) SeeThrough(i.w, i.p.xy); return 0; }
            ENDHLSL
        }
    }
}
