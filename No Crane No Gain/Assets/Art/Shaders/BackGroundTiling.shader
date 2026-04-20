Shader "Unlit/BackGroundTiling"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (1,1,1,1)
        _Tiling ("Tiling", Float) = 0.3 
        _Speed ("Speed", Float) = 0.5
        _Direction ("Direction (XY)", Vector) = (1, 1, 0, 0)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _Color;
            float _Tiling;
            float _Speed;
            float4 _Direction;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 worldUV : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                float4 worldPos = mul(unity_ObjectToWorld, v.vertex);

                o.vertex = UnityObjectToClipPos(v.vertex);

                // Usamos posición en mundo → NO se deforma al escalar
                o.worldUV = worldPos.xy * _Tiling;

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 dir = normalize(_Direction.xy);

                float offset = _Time.y * _Speed;
                float2 scroll = dir * offset;

                float2 uv = i.worldUV + scroll;

                // Repetición
                uv = frac(uv);

                fixed4 tex = tex2D(_MainTex, uv);

                // Aplicar color dinámico
                return tex * _Color;
            }
            ENDCG
        }
    }
}
