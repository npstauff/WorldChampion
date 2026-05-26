Shader "Custom/WhiteFlash"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Flash_Alpha ("Flash Alpha", Range(0, 1)) = 0
        _Flash_Threshold ("Flash Threshold", Range(0, 1)) = 0.1
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Flash_Alpha;
            float _Flash_Threshold;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float alpha = _Flash_Alpha >= _Flash_Threshold ? 1 : 0;
                return fixed4(1, 1, 1, alpha);
            }
            ENDCG
        }
    }
}