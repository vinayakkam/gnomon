Shader "Gnomon/Sky"
{
    Properties { _Noise("Clouds", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Common.hlsl"
            TEXTURE2D(_Noise); SAMPLER(sampler_Noise); float _Night;
            struct A { float4 p:POSITION; };
            struct V { float4 p:SV_POSITION; float3 d:TEXCOORD0; };
            V vert(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.d = i.p.xyz; return o; }
            float N(float2 u) { return SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, u, 0).a; }
            half4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.d), L = _MainLightPosition.xyz; float h = saturate(d.y), s = saturate(dot(d, L));
                float3 c = lerp(_FogCol.rgb, _AmbSky.rgb * float3(0.75, 0.95, 1.25) * 1.15, pow(h, 0.45)); c += _SunGlow.rgb * (pow(s, 6) * 0.45 + pow(s, 60) * 0.7 + smoothstep(0.9993, 0.9996, s) * 14);
                if (d.y > 0.01)
                {
                    float2 u = d.xz / (d.y + 0.18) * 0.09 + _Time.y * 0.0006; float n = N(u) * 0.55 + N(u * 2.7 + 0.3) * 0.3 + N(u * 7) * 0.15; float k = smoothstep(0.5, 0.72, n) * smoothstep(0.01, 0.16, d.y);
                    float3 cl = _AmbSky.rgb * 1.1 + _MainLightColor.rgb * (0.4 + 0.5 * saturate(1.5 - n * 1.5)) + _SunGlow.rgb * pow(s, 8); c = lerp(c, cl, k * 0.8);
                }
                if (_Night > 0 && d.y > 0)
                {
                    // Square stars on a grid of cells around the sky; a few are big, and they twinkle.
                    float3 q = d * 70, cell = floor(q); float r = frac(sin(dot(cell, float3(12.99, 78.23, 37.72))) * 43758.5); float3 f = abs(frac(q) - 0.5); float size = r > 0.994 ? 0.34 : 0.2;
                    c += step(0.965, r) * step(max(f.x, max(f.y, f.z)), size) * lerp(float3(1, 0.85, 0.6), float3(0.7, 0.85, 1.2), frac(r * 531)) * (0.8 + 0.4 * sin(_Time.y * 2 + r * 900)) * _Night * saturate(d.y * 6) * 1.6;
                }
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
