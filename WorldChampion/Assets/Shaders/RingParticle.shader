Shader "Custom/ParticleRingCustomData_Simple"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _BaseRadius ("Base Radius", Range(0,1)) = 0.32
        _RadiusGrowth ("Radius Growth", Range(0,1)) = 0.06
        _Thickness ("Thickness", Range(0.001,1)) = 0.12
        _InnerCutoffGrowth ("Inner Cutoff Growth", Range(0,1)) = 0.14
        _InnerFade ("Inner Fade", Range(0.0001,1)) = 0.02
        _OuterFade ("Outer Fade", Range(0.0001,1)) = 0.02
        _CollapseStart ("Collapse Start", Range(0,1)) = 0.45
        _CollapseEnd ("Collapse End", Range(0,1)) = 1.0
        _SegmentCount ("Segment Count", Range(3, 32)) = 8
        _SegmentVariance ("Segment Variance", Range(0,1)) = 0.6
        _SegmentFadeSharpness ("Segment Fade Sharpness", Range(0.01,1)) = 0.15
    }
    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
            "PreviewType"="Plane"
        }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Lighting Off
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _Tint;
            float _BaseRadius;
            float _RadiusGrowth;
            float _Thickness;
            float _InnerCutoffGrowth;
            float _InnerFade;
            float _OuterFade;
            float _CollapseStart;
            float _CollapseEnd;
            float _SegmentCount;
            float _SegmentVariance;
            float _SegmentFadeSharpness;

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color  : COLOR;
                float3 uvLife : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos    : SV_POSITION;
                float4 color  : COLOR;
                float2 uv     : TEXCOORD0;
                float  life   : TEXCOORD1;
                float2 quadXY : TEXCOORD2;
            };

            float hash11(float n)
            {
                return frac(sin(n * 127.1 + 311.7) * 43758.5453);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos    = UnityObjectToClipPos(v.vertex);
                o.color  = v.color;
                o.life   = saturate(v.uvLife.x);
                o.uv     = v.uvLife.yz;
                o.quadXY = v.vertex.xy;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float life      = saturate(i.life);
                float collapseT = smoothstep(_CollapseStart, _CollapseEnd, life);

                float2 fw       = fwidth(i.quadXY);
                float quadSize  = max(fw.x, fw.y);
                float2 uvDw     = fwidth(i.uv);
                float uvSize    = max(uvDw.x, uvDw.y);
                float scale     = uvSize / max(quadSize, 1e-5);

                float2 centered = i.uv - 0.5;
                float dist      = length(centered) * scale * 2.0;

                float radius        = _BaseRadius + (_RadiusGrowth * life);
                float halfThickness = _Thickness * 0.5;
                float inner         = radius - halfThickness;
                float outer         = radius + halfThickness;
                float innerCutoff   = inner + (_InnerCutoffGrowth * collapseT);

                float innerMask = smoothstep(innerCutoff, innerCutoff + _InnerFade, dist);
                float outerMask = 1.0 - smoothstep(outer - _OuterFade, outer, dist);
                float ring      = saturate(innerMask * outerMask);

                float angle  = atan2(centered.y, centered.x);
                float angleN = angle / (2.0 * UNITY_PI) + 0.5;

                float segF   = angleN * _SegmentCount;
                float segIdx = floor(segF);

                float segBias      = hash11(segIdx) * _SegmentVariance;
                float segThreshold = 1.0 - segBias;
                float segDeath     = smoothstep(segThreshold, segThreshold + _SegmentFadeSharpness, collapseT);
                float segAlpha     = 1.0 - segDeath;

                float segBlend  = frac(segF);
                float edgeSoft  = 0.15;
                float blendMask = smoothstep(0.0, edgeSoft, segBlend)
                                * smoothstep(1.0, 1.0 - edgeSoft, segBlend);

                float nextIdx       = segIdx + 1.0;
                float nextBias      = hash11(nextIdx) * _SegmentVariance;
                float nextThreshold = 1.0 - nextBias;
                float nextDeath     = smoothstep(nextThreshold, nextThreshold + _SegmentFadeSharpness, collapseT);
                float nextAlpha     = 1.0 - nextDeath;

                segAlpha = lerp(segAlpha, lerp(segAlpha, nextAlpha, blendMask), 0.5);

                ring *= segAlpha;

                fixed4 tex = tex2D(_MainTex, i.uv);
                fixed4 col = tex * i.color * _Tint;
                col.a *= ring;
                return col;
            }
            ENDCG
        }
    }
}