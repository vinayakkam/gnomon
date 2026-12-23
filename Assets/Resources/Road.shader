// The evening road: flowing bands of colour with a white-hot heart. It is light, so it only ever adds to what is behind it.
Shader "Gnomon/Road"
{
    // uv.x runs round the tube, uv.y is metres along it.
    Properties { _Power("Power", Float) = 1 _Flow("Metres a second", Float) = 30 _Core("White", Range(0, 1)) = 0 _Head("Grown to", Float) = 1000 _Inside("Seen from inside", Range(0, 1)) = 0 _Fade("Fades out by", Float) = 60 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off ZWrite Off Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Common.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Power, _Flow, _Core, _Head, _Inside, _Fade;
            CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; };
            struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; float3 n:TEXCOORD1; float3 w:TEXCOORD2; };
            V vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv; return o; }
            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5); }
            float Streak(float u, float v, float n) { float a = floor(u * n), k = frac(v); k = k * k * (3 - 2 * k); return lerp(Hash(float2(a, floor(v))), Hash(float2(a, floor(v) + 1)), k); }
            half4 frag(V i) : SV_Target
            {
                clip(_Head - i.uv.y);
                float t = _Time.y, v = i.uv.y, h = frac(i.uv.x * 2 + v * 0.018 - t * 0.12);
                float3 c = saturate(abs(frac(floor(h * 14) / 14 + float3(0, 0.667, 0.333)) * 6 - 3) - 1); c = lerp(c, c * c, 0.4) + 0.06;
                float s = Streak(i.uv.x, v * 0.22 - t * _Flow * 0.22, 44), f = Streak(i.uv.x + 0.37, v * 0.5 - t * _Flow * 0.7, 90);
                float light = 0.3 + 0.9 * s * s + 1.7 * pow(f, 7);
                float face = abs(dot(normalize(i.n), normalize(_WorldSpaceCameraPos - i.w))), a = lerp(pow(face, 1.4), 0.75, _Inside);
                a *= lerp(smoothstep(1.5, 6, distance(i.w, _WorldSpaceCameraPos)), 1, _Inside); float tip = smoothstep(4, 0, _Head - v); a *= saturate((_Fade - v) / (_Fade * 0.4));
                c = lerp(c, float3(1, 0.96, 0.88), max(_Core, max(tip, pow(f, 9))));
                float k = a * light * _Power; return half4(c * k * 1.5, saturate(k * 0.45));
            }
            ENDHLSL
        }
    }
}
