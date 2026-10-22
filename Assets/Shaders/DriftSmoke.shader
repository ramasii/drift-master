Shader "DriftMaster/DriftSmoke"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _NoiseScale ("Noise Scale", Float) = 4.0
        _NoiseSpeed ("Noise Speed", Float) = 1.0
        _Distortion ("Distortion", Float) = 0.3
        _Softness ("Softness", Float) = 2.0
        _AlphaMultiplier ("Alpha Multiplier", Float) = 1.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "DriftSmokeUnlit"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _NoiseScale;
                float _NoiseSpeed;
                float _Distortion;
                float _Softness;
                float _AlphaMultiplier;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            float Hash21(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453123);
            }

            float ValueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);

                float a = Hash21(i);
                float b = Hash21(i + float2(1.0, 0.0));
                float c = Hash21(i + float2(0.0, 1.0));
                float d = Hash21(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float Fbm(float2 p)
            {
                float v = 0.0;
                float a = 0.5;
                for (int i = 0; i < 5; i++)
                {
                    v += a * ValueNoise(p);
                    p *= 2.0;
                    a *= 0.5;
                }
                return v;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 centered = IN.uv - 0.5;
                float radial = saturate(1.0 - length(centered) * 2.0);
                radial = pow(radial, max(_Softness, 0.001));

                float t = _Time.y * _NoiseSpeed;
                float2 noiseUV = IN.uv * _NoiseScale;
                float n1 = ValueNoise(noiseUV + t);
                float2 distortedUV = IN.uv + (n1 - 0.5) * _Distortion;
                float smoke = Fbm(distortedUV * _NoiseScale + t);

                float alpha = radial * smoke * IN.color.a * _BaseColor.a * _AlphaMultiplier;
                alpha = saturate(alpha);

                float3 color = _BaseColor.rgb * IN.color.rgb * (0.75 + 0.25 * smoke);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Unlit"
}
