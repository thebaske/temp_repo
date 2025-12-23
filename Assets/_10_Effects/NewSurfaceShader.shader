Shader "Custom/BestDistanceStrip"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _Glow ("Glow", Float) = 2
        _ScrollSpeed ("Scroll Speed", Float) = 0.5
        _EdgeFade ("Edge Fade", Float) = 2
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent+50"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
        }

        Blend One One
        ZWrite Off
        ZTest LEqual
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float4 _Color;
            float _Glow;
            float _ScrollSpeed;
            float _EdgeFade;

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float v = abs(i.uv.y - 0.5) * 2;
                float edge = saturate(1 - pow(v, _EdgeFade));

                float scroll = frac(i.uv.x + _Time.y * _ScrollSpeed);

                half4 col = _Color * edge * _Glow;
                col.a *= edge;

                return col;
            }
            ENDHLSL
        }
    }
}
