Shader "Unlit/SwitchPanoramicURP"
{
    Properties
    {
        _Tint1("Tint Color 1", Color)       = (1,1,1,1)
        _Tint2("Tint Color 2", Color)       = (1,1,1,1)
        [Gamma] _Exposure("Exposure", Range(0,8)) = 1
        // 新增：全域與各自的旋轉
        _RotationBase("Global Rotation (deg)", Range(0,360)) = 0
        _Rotation1("Rotation Tex1 (deg)", Range(0,360))      = 0
        _Rotation2("Rotation Tex2 (deg)", Range(0,360))      = 0

        [NoScaleOffset] _Tex1("Panorama 1", 2D)   = "gray" {}
        [NoScaleOffset] _Tex2("Panorama 2", 2D)   = "gray" {}
        _BlendFactor("Blend Factor", Range(0,1))  = 0.5
        _Opacity("Transparency", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off          // 從球內看可改成 Cull Front
        ZWrite Off
        ZTest LEqual

        Pass
        {
            Name "FORWARD_UNLIT"
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/UnityInstancing.hlsl"

            #define PI         3.14159265
            #define INV_TWO_PI 0.15915494
            #define INV_PI     0.31830988

            TEXTURE2D(_Tex1); SAMPLER(sampler_Tex1);
            TEXTURE2D(_Tex2); SAMPLER(sampler_Tex2);
            float4 _Tint1;
            float4 _Tint2;
            float  _Exposure;
            float  _RotationBase;
            float  _Rotation1;
            float  _Rotation2;
            float  _BlendFactor;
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
                // 在 vertex 僅計算世界方向，不做旋轉
                OUT.dirW = TransformObjectToWorldDir(IN.positionOS.xyz);
                OUT.positionCS = TransformObjectToHClip(IN.positionOS);
                return OUT;
            }

            // 將方向轉 equirect UV 的小工具
            float2 DirToEquirectUV(float3 d)
            {
                d = normalize(d);
                float u = atan2(d.x, d.z) * INV_TWO_PI + 0.5;
                float v = asin(d.y)       * INV_PI     + 0.5;
                // 確保落在 [0,1)
                u = frac(u);
                v = saturate(v);
                return float2(u, v);
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 dir = normalize(IN.dirW);

                // 各自的取樣方向 = 全域基準 + 各自旋轉
                float3 dir1 = RotateY(dir, _RotationBase + _Rotation1);
                float3 dir2 = RotateY(dir, _RotationBase + _Rotation2);

                float2 uv1 = DirToEquirectUV(dir1);
                float2 uv2 = DirToEquirectUV(dir2);

                half3 c1 = SAMPLE_TEXTURE2D(_Tex1, sampler_Tex1, uv1).rgb * _Tint1.rgb;
                half3 c2 = SAMPLE_TEXTURE2D(_Tex2, sampler_Tex2, uv2).rgb * _Tint2.rgb;

                half3 col = lerp(c1, c2, _BlendFactor) * _Exposure;
                return half4(col, saturate(_Opacity));
            }
            ENDHLSL
        }
    }
    Fallback Off
}
