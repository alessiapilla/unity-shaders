Shader "Custom/GradientMap"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _GradientTex ("Gradient Ramp (set by script)", 2D) = "white" {}
        _Weights ("Intensity weights (R, G, B)", Vector) = (0.299, 0.587, 0.114, 0)
        _Blend ("Blend (0 = original, 1 = mapped)", Range(0, 1)) = 1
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
            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _GradientTex;
            float4 _Weights;
            float _Blend;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
            };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                float3 src = tex2D(_MainTex, i.uv).rgb;

                // 1. Colour -> greyscale intensity, using a weight for each of R, G, B
                //    (for a greyscale texture R = G = B, so this just gives the grey value)
                float intensity = saturate(dot(src, _Weights.rgb));

                // 2. Use the intensity as the x coordinate into the gradient strip
                float3 mapped = tex2D(_GradientTex, float2(intensity, 0.5)).rgb;

                float3 col = lerp(src, mapped, _Blend);

                // 3. Simple lighting so the objects still look 3D
                float ndl = saturate(dot(normalize(i.worldNormal), normalize(_WorldSpaceLightPos0.xyz)));
                col *= (0.35 + 0.65 * ndl) * _LightColor0.rgb;

                return float4(col, 1);
            }
            ENDCG
        }

        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
    }
}