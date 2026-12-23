// The Gnomon's shadow: the 3D body itself, flattened onto the ground away from the light.
Shader "Gnomon/Shade"
{
    Properties { _MainTex("Texture", 2D) = "white" {} _Tint("Tint", Color) = (0,0,0,1) _Base("Feet", Vector) = (0,0,0,0) _Cast("Direction and length per height", Vector) = (0,0,1,1) _Scale("", Float) = 1 _Cut("", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off ZWrite Off Offset -2,-2 Blend SrcAlpha OneMinusSrcAlpha
            Stencil { Ref 5 Comp NotEqual Pass Replace }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Common.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST, _Tint, _Base, _Cast; float _Scale, _Cut;
            CBUFFER_END
            struct A { float4 p:POSITION; float2 uv:TEXCOORD0; };
            struct V { float4 p:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(A i)
            {
                V o; float3 r = TransformObjectToWorld(i.p.xyz) - _Base.xyz; float2 side = float2(-_Cast.z, _Cast.x);
                float2 g = side * dot(r.xz, side) * _Base.w + _Cast.xz * (dot(r.xz, _Cast.xz) * 0.5 + max(r.y, 0) * _Cast.w);
                o.p = TransformWorldToHClip(float3(_Base.x + g.x, _Base.y + 0.035, _Base.z + g.y)); o.uv = i.uv * _Scale; return o;
            }
            half4 frag(V i) : SV_Target { clip(SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).a - 0.42 * _Cut); return _Tint; }
            ENDHLSL
        }
    }
}
