// Marks on the ground that say where a blow will land. They fill up, and when they are full, it lands.
Shader "Gnomon/Warn"
{
    // uv.x runs 0 to 1 in the direction it fills; uv.y is 1 on the outline.
    Properties { _Tint("Tint", Color) = (1,0.4,0.1,1) _Fill("Filled", Range(0, 1)) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-5" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off ZWrite Off Offset -3,-3 Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Common.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint; float _Fill;
            CBUFFER_END
            struct A { float4 p:POSITION; float2 uv:TEXCOORD0; };
            struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; return o; }
            half4 frag(V i) : SV_Target
            {
                float edge = step(0.5, i.uv.y), full = step(i.uv.x, _Fill), front = full * step(_Fill - 0.06, i.uv.x);
                float beat = 0.8 + 0.2 * sin(_Time.y * 9), body = lerp(0.07, 0.2 + 0.16 * i.uv.x * _Fill, full);
                return half4(_Tint.rgb * (1 + edge * 0.9 + front * 0.8), _Tint.a * max(max(edge * beat, front * 0.6), body));
            }
            ENDHLSL
        }
    }
}
