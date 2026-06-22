Shader "Unlit/blackURP"
{
    Properties
    {
        _Tint("Tint Color", Color) = (1,1,1,1)
        [Gamma] _Exposure("Exposure", Range(0,8)) = 1
        _Rotation("Rotation (deg)", Range(0,360)) = 0
        [NoScaleOffset] _Tex("Panorama", 2D) = "gray" {}
        _Opacity("Transparency", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off          // 球內看可改 Cull Front
        ZWrite Off
        ZTest LEqual

        Pass
        {
            Name "FORWARD_UNLIT"
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/UnityInstancing.hlsl"

            #define PI         3.14159265
            #define INV_TWO_PI 0.15915494
            #define INV_PI     0.31830988

            TEXTURE2D(_Tex); SAMPLER(sampler_Tex);
            float4 _Tint;
            float  _Exposure;
            float  _Rotation;
            float  _Opacity;

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 dirW       : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float3 RotateY(float3 v, float deg)
            {
                float a = deg * PI / 180.0;
                float s = sin(a), c = cos(a);
                return float3(c*v.x - s*v.z, v.y, s*v.x + c*v.z);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);
                OUT.dirW = TransformObjectToWorldDir(IN.positionOS.xyz);
                OUT.positionCS = TransformObjectToHClip(IN.positionOS);
                return OUT;
            }

            // 世界方向 -> equirect UV
            float2 DirToEquirectUV(float3 d)
            {
                d = normalize(d);
                float u = atan2(d.x, d.z) * INV_TWO_PI + 0.5;
                float v = asin(d.y)       * INV_PI     + 0.5;
                u = frac(u);
                v = saturate(v);
                return float2(u, v);
            }

            half4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(IN);

                float3 dir = normalize(IN.dirW);
                float3 dirR = RotateY(dir, _Rotation);

                float2 uv = DirToEquirectUV(dirR);
                half3 texCol = SAMPLE_TEXTURE2D(_Tex, sampler_Tex, uv).rgb;

                half3 col = texCol * _Tint.rgb * _Exposure;
                half  a   = saturate(_Opacity * _Tint.a);

                return half4(col, a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
