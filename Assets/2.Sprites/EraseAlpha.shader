Shader "Custom/EraseAlpha"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BrushCenter ("Brush Center", Vector) = (0,0,0,0)
        _BrushRadius ("Brush Radius", Float) = 0.1
        _BrushStrength ("Brush Strength", Float) = 0.2
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" }
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _BrushCenter;   // xy = UV, z ignored
            float  _BrushRadius;
            float  _BrushStrength;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float4 col = tex2D(_MainTex, i.uv);

                float dist = distance(i.uv, _BrushCenter.xy);

                // blur falloff (0–1)
                float falloff = saturate(1.0 - (dist / _BrushRadius));

                // reduce alpha
                col.a -= falloff * _BrushStrength;

                col.a = max(col.a, 0.0);

                return col;
            }

            ENDCG
        }
    }
}
