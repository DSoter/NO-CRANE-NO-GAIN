Shader "Unlit/Background"
{
    Properties
    {
        _ColorBg ("Background Color", Color) = (0.05, 0.1, 0.2, 1)
        _ColorLine ("Line Color", Color) = (0.2, 0.8, 1.0, 1)

        _Frequency ("Frequency", Float) = 8.0
        _Speed ("Speed", Float) = 1.0
        _Amplitude ("Amplitude", Float) = 0.1

        _PixelSize ("Pixel Size", Float) = 64.0
        _WaveCount ("Wave Count", Float) = 3.0
        _LineThickness ("Line Thickness", Float) = 0.01
    }


    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Background" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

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

            float4 _ColorBg;
            float4 _ColorLine;
            float _Frequency;
            float _Speed;
            float _Amplitude;
            float _PixelSize;
            float _WaveCount;
            float _LineThickness;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float time = _Time.y;

                // 🔲 Pixelado
                float2 uv = floor(i.uv * _PixelSize) / _PixelSize;

                float lineMask = 0.0;

                // 🌊 Dibujar múltiples líneas de onda
                for (int j = 0; j < 5; j++)
                {
                    if (j >= _WaveCount) break;

                    float fj = (float)j;

                    float waveY = 0.5 +
                        sin(uv.x * _Frequency * (1.0 + fj * 0.3)
                        + time * _Speed * (1.0 + fj * 0.5)
                        + fj * 2.0)
                        * _Amplitude;

                    // 📏 distancia a la línea
                    float dist = abs(uv.y - waveY);

                    // ✏️ línea fina (sin suavizado)
                    if (dist < _LineThickness)
                        lineMask = 1.0;
                }

                // 🎨 color sólido
                if (lineMask > 0.5)
                    return _ColorLine;
                else
                    return _ColorBg;
            }
            ENDCG
        }
    }
}
