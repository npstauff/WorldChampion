Shader "UI/URPShineSweepPro"
{
    Properties
    {
        [PerRendererData]_MainTex ("Texture", 2D) = "white" {}

        _ShineColor ("Shine Color", Color) = (1,1,1,1)
        _Width ("Shine Width", Range(0.01, 0.5)) = 0.18
        _Speed ("Speed", Float) = 1
        _Angle ("Angle", Range(-180,180)) = 45
        _Delay ("Delay Between Sweeps", Float) = 2
        _Intensity ("Shine Intensity", Range(0,3)) = 1
        _EdgeFade ("Edge Fade", Range(0.001,0.5)) = 0.08
        _SweepFade ("Sweep Fade", Range(0.01,0.5)) = 0.15

        _WarpStrength ("Warp Strength", Range(0, 0.08)) = 0.015
        _WarpWidth ("Warp Width", Range(0.01, 0.5)) = 0.18
        _BubbleHighlight ("Bubble Highlight", Range(0, 2)) = 0.6
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
            "CanUseSpriteAtlas"="True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float4 _ShineColor;
            float _Width;
            float _Speed;
            float _Angle;
            float _Delay;
            float _Intensity;
            float _EdgeFade;
            float _SweepFade;

            float _WarpStrength;
            float _WarpWidth;
            float _BubbleHighlight;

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

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS);
                OUT.uv = IN.uv;
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;

                // Sweep timing
                float cycleLength = 1.0 + _Delay;
                float cycleTime = frac((_Time.y * _Speed) / cycleLength) * cycleLength;

                float shine = 0.0;
                float bubbleMask = 0.0;
                float2 warpOffset = float2(0.0, 0.0);

                // Build sweep and warp from unwarped UVs
                if (cycleTime < 1.0)
                {
                    float t = cycleTime;

                    float2 centeredUV = uv - 0.5;
                    float angleRad = radians(_Angle);
                    float2 dir = normalize(float2(cos(angleRad), sin(angleRad)));

                    // Perpendicular direction, used to "inflate" around the band
                    float2 perp = float2(-dir.y, dir.x);

                    // Position along sweep direction
                    float diag = dot(centeredUV, dir) + 0.5;

                    // Main shine band
                    shine = smoothstep(t - _Width, t, diag) -
                            smoothstep(t, t + _Width, diag);

                    // Lifetime fade
                    float lifeFade =
                        smoothstep(0.0, _SweepFade, t) *
                        (1.0 - smoothstep(1.0 - _SweepFade, 1.0, t));

                    shine *= lifeFade;

                    // Wider soft mask for the "bubble" area around the shine
                    bubbleMask = smoothstep(t - _WarpWidth, t, diag) -
                                 smoothstep(t, t + _WarpWidth, diag);

                    bubbleMask *= lifeFade;

                    // Bell-shaped center emphasis so the bulge is strongest at the middle of the band
                    float centerDist = abs(diag - t) / max(_WarpWidth, 0.0001);
                    float bubbleProfile = saturate(1.0 - centerDist * centerDist);

                    // Push UVs outward on both sides of the band
                    float side = dot(centeredUV, perp);
                    float signedPush = sign(side);

                    // More bulge near the middle, less near the button edges
                    float rectEdgeMask =
                        smoothstep(0.0, _EdgeFade, uv.x) *
                        smoothstep(0.0, _EdgeFade, uv.y) *
                        smoothstep(0.0, _EdgeFade, 1.0 - uv.x) *
                        smoothstep(0.0, _EdgeFade, 1.0 - uv.y);

                    float warpAmount = _WarpStrength * bubbleMask * bubbleProfile * rectEdgeMask;

                    warpOffset = perp * signedPush * warpAmount;
                }

                // Sample the button texture with warped UVs
                float2 warpedUV = uv + warpOffset;
                half4 baseCol = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, warpedUV) * IN.color;

                if (baseCol.a <= 0.001)
                    discard;

                // Fade sweep near the button edges so it does not show a harsh box boundary
                float edge =
                    smoothstep(0.0, _EdgeFade, uv.x) *
                    smoothstep(0.0, _EdgeFade, uv.y) *
                    smoothstep(0.0, _EdgeFade, 1.0 - uv.x) *
                    smoothstep(0.0, _EdgeFade, 1.0 - uv.y);

                shine *= edge;
                bubbleMask *= edge;

                // Respect texture alpha
                shine *= baseCol.a;
                bubbleMask *= baseCol.a;

                // Main shine
                baseCol.rgb += _ShineColor.rgb * shine * _Intensity;

                // Soft surrounding bubble highlight
                baseCol.rgb += _ShineColor.rgb * bubbleMask * _BubbleHighlight * _Intensity * 0.5;

                return baseCol;
            }

            ENDHLSL
        }
    }
}