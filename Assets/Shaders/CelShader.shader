Shader "Custom/CelShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Toggle] _UseTexture ("Use Texture Colour (bonus mode)", Float) = 1

        // Light-intensity range for each band (0 = facing away, 1 = facing the light)
        _Threshold1 ("Band 1 starts at", Range(0,1)) = 0.15
        _Threshold2 ("Band 2 starts at", Range(0,1)) = 0.45
        _Threshold3 ("Band 3 starts at", Range(0,1)) = 0.8

        // Bonus mode: darken/lighten the texture colour per band
        _Shade0 ("Band 0 (shadow) multiplier", Range(0,2)) = 0.3
        _Shade1 ("Band 1 multiplier", Range(0,2)) = 0.6
        _Shade2 ("Band 2 multiplier", Range(0,2)) = 1.0
        _Shade3 ("Band 3 (highlight) multiplier", Range(0,2)) = 1.3

        // Basic mode: one flat colour per band
        _BandColor0 ("Band 0 Colour", Color) = (0.1, 0.1, 0.3, 1)
        _BandColor1 ("Band 1 Colour", Color) = (0.3, 0.3, 0.6, 1)
        _BandColor2 ("Band 2 Colour", Color) = (0.6, 0.6, 0.9, 1)
        _BandColor3 ("Band 3 Colour", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }

        Pass
        {
            Tags { "LightMode"="ForwardBase" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float _UseTexture;
            float _Threshold1, _Threshold2, _Threshold3;
            float _Shade0, _Shade1, _Shade2, _Shade3;
            float4 _BandColor0, _BandColor1, _BandColor2, _BandColor3;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                SHADOW_COORDS(2)
            };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                TRANSFER_SHADOW(o);
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                // Continuous light intensity on this pixel (0..1)
                float3 n = normalize(i.worldNormal);
                float3 l = normalize(_WorldSpaceLightPos0.xyz);
                float intensity = saturate(dot(n, l)) * SHADOW_ATTENUATION(i);

                // Map the intensity into one of 4 discrete bands
                float shade;
                float3 flatCol;
                if (intensity < _Threshold1)      { shade = _Shade0; flatCol = _BandColor0.rgb; }
                else if (intensity < _Threshold2) { shade = _Shade1; flatCol = _BandColor1.rgb; }
                else if (intensity < _Threshold3) { shade = _Shade2; flatCol = _BandColor2.rgb; }
                else                              { shade = _Shade3; flatCol = _BandColor3.rgb; }

                // Bonus: take the colour from the texture and darken/lighten it
                float3 texCol = tex2D(_MainTex, i.uv).rgb * _Color.rgb;
                float3 col = (_UseTexture > 0.5) ? texCol * shade : flatCol;

                return float4(col * _LightColor0.rgb, 1);
            }
            ENDCG
        }

        // Lets objects cast shadows
        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
    }
}