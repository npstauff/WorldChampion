Shader "Custom/AttackGlowOverlay"
{
    Properties
    {
        [HDR] _GlowColor("Glow Color", Color) = (1,0.45,0,1)
        _GlowIntensity("Glow Intensity", Float) = 2

        _HeadGlow("Head Glow", Range(0,1)) = 0
        _ArmGlow("Arm Glow", Range(0,1)) = 0
        _LegGlow("Leg Glow", Range(0,1)) = 0

        _ShellOffset("Shell Offset", Range(0,2)) = 0.003
        _RimPower("Rim Power", Range(0.1,8)) = 3
        _RimStrength("Rim Strength", Range(0,4)) = 1
        _FillStrength("Fill Strength", Range(0,2)) = 0.6
        _FillPower("Fill Power", Range(0.1,4)) = 1.2
        _AlphaStrength("Alpha Strength", Range(0,2)) = 0.75

        _NoiseScale("Noise Scale", Float) = 6
        _NoiseScroll("Noise Scroll", Vector) = (0.5, 1, 0, 0)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "Queue"="Transparent"
            "RenderType"="Transparent"
        }

        Pass
        {
            Name "Overlay"
            Tags { "LightMode"="UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _GlowColor;
                float _GlowIntensity;
                float _HeadGlow;
                float _ArmGlow;
                float _LegGlow;
                float _ShellOffset;
                float _RimPower;
                float _RimStrength;
                float _FillStrength;
                float _FillPower;
                float _AlphaStrength;
                float _NoiseScale;
                float4 _NoiseScroll;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                float4 color      : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
                float4 color      : COLOR;
            };

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float noise2d(float2 uv)
            {
                float2 i = floor(uv);
                float2 f = frac(uv);

                float a = hash21(i);
                float b = hash21(i + float2(1,0));
                float c = hash21(i + float2(0,1));
                float d = hash21(i + float2(1,1));

                float2 u = f * f * (3.0 - 2.0 * f);

                return lerp(lerp(a,b,u.x), lerp(c,d,u.x), u.y);
            }

            Varyings vert(Attributes input)
            {
                Varyings output;

                float3 expanded = input.positionOS.xyz + input.normalOS * _ShellOffset;

                VertexPositionInputs posInputs = GetVertexPositionInputs(expanded);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normalize(normInputs.normalWS);
                output.uv = input.uv;
                output.color = input.color;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = normalize(GetWorldSpaceViewDir(input.positionWS));

                float regionMask =
                    input.color.r * _HeadGlow +
                    input.color.g * _ArmGlow +
                    input.color.b * _LegGlow;

                regionMask = saturate(regionMask);

                float fresnel = pow(1.0 - saturate(dot(normalWS, viewDirWS)), _RimPower);
                float rim = fresnel * _RimStrength;

                float fillBase = 1.0 - fresnel;
                float fill = pow(saturate(fillBase), _FillPower) * _FillStrength;

                float2 noiseUV = input.uv * _NoiseScale + _Time.y * _NoiseScroll.xy;
                float n = noise2d(noiseUV);
                float noiseMask = lerp(0.75, 1.0, n);

                float combined = regionMask * (rim + fill);

                float alpha = saturate(combined * _AlphaStrength * noiseMask);
                float3 emission = _GlowColor.rgb * _GlowIntensity * combined * noiseMask;

                return half4(emission, alpha);
            }
            ENDHLSL
        }
    }
}