// Lightning, sparks and rings of light: thin strands that always turn their face to the camera, white in the middle with a soft glow round them.
Shader "Gnomon/Bolt"
{
    // The normal is the direction of the strand; uv is (side, how far along); uv2.x is the width in metres.
    Properties { _Tint("Tint", Color) = (1,0.7,0.2,1) _Power("Power", Float) = 1 _Reveal("Reached", Float) = 2 _Hot("White in the middle", Range(0, 1)) = 1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+5" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off ZWrite Off Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Common.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Tint; float _Power, _Reveal, _Hot;
            CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; float2 uv2:TEXCOORD1; };
            struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(A i)
            {
                V o; float3 w = TransformObjectToWorld(i.p.xyz), d = TransformObjectToWorldDir(i.n), v = normalize(_WorldSpaceCameraPos - w), s = cross(d, v); s /= max(length(s), 0.05);
                o.p = TransformWorldToHClip(w + s * i.uv.x * i.uv2.x + v * 0.12); o.uv = i.uv; return o;
            }
            half4 frag(V i) : SV_Target
            {
                clip(_Reveal - i.uv.y); float x = abs(i.uv.x), core = smoothstep(0.2, 0.07, x), halo = pow(saturate(1 - x), 3);
                float3 c = _Tint.rgb * halo * 0.9 + lerp(_Tint.rgb, float3(1, 0.9, 0.55), _Hot * smoothstep(0.13, 0.03, x)) * core * 1.7; return half4(c * _Power, saturate((core + halo * 0.35) * _Power * 0.7));
            }
            ENDHLSL
        }
    }
}
