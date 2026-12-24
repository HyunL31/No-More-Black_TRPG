Shader "UI/BrushRibbon"
{
    Properties
    {
        [PerRendererData] _MainTex ("Tex", 2D) = "white" {}
        _Strands ("붓털 개수", Float) = 14
        _Stretch ("결 끊김 빈도", Float) = 6
        _Dry ("갈라짐", Range(0,1)) = 0.35
        _Ragged ("가장자리 거칠기", Range(0,1)) = 0.3
        _Scroll ("흐르는 속도", Float) = 0.5
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };

            float _Strands, _Stretch, _Dry, _Ragged, _Scroll;

            v2f vert(appdata i)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(i.vertex);
                o.color = i.color;
                o.uv = i.uv;
                return o;
            }

            float hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x),
                            lerp(hash(i + float2(0, 1)), hash(i + float2(1, 1)), f.x), f.y);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float u = i.uv.x, v = i.uv.y;

                float streak = noise(float2(u * _Stretch - _Time.y * _Scroll, v * _Strands));
                float a = smoothstep(_Dry - 0.05, _Dry + 0.05, streak);

                float d = abs(v - 0.5) * 2;
                float edge = 1 - noise(float2(u * 20, step(0.5, v) * 7)) * _Ragged;
                a *= 1 - smoothstep(edge - fwidth(d) * 1.5, edge, d);

                float n = noise(float2(3.7, v * _Strands * 1.7));
                a *= smoothstep(0, 0.03, u - n * _Ragged * 0.3);
                a *= smoothstep(0, 0.03, 1 - u - (1 - n) * _Ragged * 0.15);

                fixed4 col = i.color;
                col.a *= a;
                return col;
            }
            ENDCG
        }
    }
}