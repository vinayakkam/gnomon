Shader "Gnomon/Water"
{
    Properties { _Bump("Ripples", 2D) = "bump" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-20" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Common.hlsl"
            TEXTURE2D(_Bump); SAMPLER(sampler_Bump);
            struct A { float4 p:POSITION; };
            struct V { float4 p:SV_POSITION; float3 w:TEXCOORD0; };
            V vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); return o; }
            half4 frag(V i) : SV_Target
            {
                float t = _Time.y * 0.03; float3 b = SAMPLE_TEXTURE2D(_Bump, sampler_Bump, i.w.xz / 5 + t).xyz + SAMPLE_TEXTURE2D(_Bump, sampler_Bump, i.w.zx / 3.3 - t * 1.3).xyz - 1;
                float3 n = normalize(float3(b.x * 0.45, 1, b.y * 0.45)), v = normalize(_WorldSpaceCameraPos - i.w); float f = 0.04 + 0.96 * pow(1 - saturate(dot(n, v)), 4);
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.w)); float3 r = reflect(-v, n);
                float3 c = lerp(float3(0.02, 0.07, 0.07) * (_AmbSky.rgb + sun.color * 0.6), lerp(_FogCol.rgb, _AmbSky.rgb * 1.6, saturate(r.y * 1.4)), f);
                c += sun.color * sun.shadowAttenuation * pow(saturate(dot(r, sun.direction)), 160) * 3;
                for (int k = 0; k < _LampCount; k++) { float3 l = _LampPos[k].xyz - i.w; c += _LampCol[k].rgb * pow(saturate(dot(r, normalize(l))), 60) * saturate(1 - length(l) / 14); }
                return half4(Fog(c, i.w), saturate(0.72 + f));
            }
            ENDHLSL
        }
    }
}
