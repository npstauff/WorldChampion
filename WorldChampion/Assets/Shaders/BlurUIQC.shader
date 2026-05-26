Shader "QFSW/Blur_URP"
{
    Properties
    {
        _Color("Main Color", Color) = (1,1,1,1)
        _OverlayColor("Overlay Color", Color) = (1,1,1,1)
        _MainTex("Tint Color (RGB)", 2D) = "white" {}
        _Radius("Radius", Range(0, 20)) = 1
        _BlurMultiplier("Blur Multiplier", Float) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        // ─── Pass 1: Horizontal Blur ───────────────────────────────────────────
        Pass
        {
            Name "BlurHorizontal"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            // URP exposes the opaque scene texture via this sampler when
            // "Opaque Texture" is enabled in the URP Renderer asset.
            TEXTURE2D(_CameraOpaqueTexture);
            SAMPLER(sampler_CameraOpaqueTexture);
            float4 _CameraOpaqueTexture_TexelSize;

            CBUFFER_START(UnityPerMaterial)
                float  _Radius;
                float  _BlurMultiplier;
                float4 _Color;
                float4 _OverlayColor;
                float4 _MainTex_ST;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float4 color      : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 screenUV    : TEXCOORD0;
                float4 color       : COLOR;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);

                // Compute screen-space UV for the opaque texture sample
                float4 screenPos = ComputeScreenPos(OUT.positionHCS);
                OUT.screenUV = screenPos;
                OUT.color = IN.color;
                return OUT;
            }

            #define BLUR_SAMPLE_H(weight, kx) \
                SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, \
                    float2(uv.x + _CameraOpaqueTexture_TexelSize.x * (kx) * radius, uv.y)) * (weight)

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.screenUV.xy / IN.screenUV.w;
                float radius = _Radius * _BlurMultiplier * IN.color.a;

                half4 sum = 0;
                sum += BLUR_SAMPLE_H(0.05, -4.0);
                sum += BLUR_SAMPLE_H(0.09, -3.0);
                sum += BLUR_SAMPLE_H(0.12, -2.0);
                sum += BLUR_SAMPLE_H(0.15, -1.0);
                sum += BLUR_SAMPLE_H(0.18,  0.0);
                sum += BLUR_SAMPLE_H(0.15, +1.0);
                sum += BLUR_SAMPLE_H(0.12, +2.0);
                sum += BLUR_SAMPLE_H(0.09, +3.0);
                sum += BLUR_SAMPLE_H(0.05, +4.0);

                return sum;
            }
            ENDHLSL
        }

        // ─── Pass 2: Vertical Blur ─────────────────────────────────────────────
        Pass
        {
            Name "BlurVertical"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_CameraOpaqueTexture);
            SAMPLER(sampler_CameraOpaqueTexture);
            float4 _CameraOpaqueTexture_TexelSize;

            CBUFFER_START(UnityPerMaterial)
                float  _Radius;
                float  _BlurMultiplier;
                float4 _Color;
                float4 _OverlayColor;
                float4 _MainTex_ST;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float4 color      : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 screenUV    : TEXCOORD0;
                float4 color       : COLOR;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.screenUV = ComputeScreenPos(OUT.positionHCS);
                OUT.color = IN.color;
                return OUT;
            }

            #define BLUR_SAMPLE_V(weight, ky) \
                SAMPLE_TEXTURE2D(_CameraOpaqueTexture, sampler_CameraOpaqueTexture, \
                    float2(uv.x, uv.y + _CameraOpaqueTexture_TexelSize.y * (ky) * radius)) * (weight)

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.screenUV.xy / IN.screenUV.w;
                float radius = _Radius * _BlurMultiplier * IN.color.a;

                half4 sum = 0;
                sum += BLUR_SAMPLE_V(0.05, -4.0);
                sum += BLUR_SAMPLE_V(0.09, -3.0);
                sum += BLUR_SAMPLE_V(0.12, -2.0);
                sum += BLUR_SAMPLE_V(0.15, -1.0);
                sum += BLUR_SAMPLE_V(0.18,  0.0);
                sum += BLUR_SAMPLE_V(0.15, +1.0);
                sum += BLUR_SAMPLE_V(0.12, +2.0);
                sum += BLUR_SAMPLE_V(0.09, +3.0);
                sum += BLUR_SAMPLE_V(0.05, +4.0);

                return sum;
            }
            ENDHLSL
        }

        // ─── Pass 3: Composite (tint + overlay) ───────────────────────────────
        Pass
        {
            Name "Composite"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_CameraOpaqueTexture);
            SAMPLER(sampler_CameraOpaqueTexture);
            float4 _CameraOpaqueTexture_TexelSize;

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float  _Radius;
                float  _BlurMultiplier;
                float4 _Color;
                float4 _OverlayColor;
                float4 _MainTex_ST;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float4 color      : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 screenUV    : TEXCOORD0;
                float2 uvMain      : TEXCOORD1;
                float4 color       : COLOR;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.screenUV    = ComputeScreenPos(OUT.positionHCS);
                OUT.uvMain      = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color       = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.screenUV.xy / IN.screenUV.w;

                // Fully blurred scene behind the object
                half4 blurredCol = SAMPLE_TEXTURE2D(_CameraOpaqueTexture,
                                                    sampler_CameraOpaqueTexture, uv);

                half4 texCol = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uvMain);
                half4 tint   = texCol * _Color;

                half4 col = blurredCol * tint;
                // Blend with overlay colour
                col = col * (1.0 - _OverlayColor.a) + _OverlayColor * _OverlayColor.a;
                col *= IN.color;
                // Respect texture alpha so transparent regions stay transparent
                col = blurredCol * (1.0 - texCol.a) + col * texCol.a;

                return col;
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}