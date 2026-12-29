Shader "Hidden/Hallucination"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Intensity ("Effect Intensity", Range(0, 1)) = 0.6
        _WaveStrength ("Wave Strength", Range(0, 0.1)) = 0.02
        _WaveFrequency ("Wave Frequency", Range(1, 50)) = 15
        _ChromaticOffset ("Chromatic Offset", Range(0, 0.05)) = 0.01
        _BlurSize ("Blur Size", Range(0, 0.02)) = 0.004
        _HueSpeed ("Hue Shift Speed", Range(0, 5)) = 1
        _GhostOffset ("Ghost Offset", Range(0, 0.1)) = 0.03
        _ShakeAmount ("Shake Amount", Range(0, 0.02)) = 0.003
    }

    SubShader
    {
        // Full-screen pass: no culling, no depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img      // Unity's built-in screen-quad vertex shader
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Intensity, _WaveStrength, _WaveFrequency, _ChromaticOffset;
            float _BlurSize, _HueSpeed, _GhostOffset, _ShakeAmount;

            // Rotate a colour around the grey axis = hue shift
            float3 hueShift(float3 col, float shift)
            {
                const float3 k = float3(0.57735, 0.57735, 0.57735);
                float c = cos(shift);
                float s = sin(shift);
                return col * c + cross(k, col) * s + k * dot(k, col) * (1 - c);
            }

            // Cheap pseudo-random number
            float hash(float2 p)
            {
                return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453);
            }

            // 3x3 box blur
            float3 blurSample(float2 uv)
            {
                float3 sum = 0;
                for (int x = -1; x <= 1; x++)
                    for (int y = -1; y <= 1; y++)
                        sum += tex2D(_MainTex, uv + float2(x, y) * _BlurSize).rgb;
                return sum / 9.0;
            }

            fixed4 frag (v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                float t = _Time.y;
                float3 original = tex2D(_MainTex, uv).rgb;

                // 1. Jitter / shake (changes 20 times a second)
                float2 step = floor(t * 20).xx;
                float2 shake = (float2(hash(step), hash(step + 1.7)) - 0.5) * _ShakeAmount * 2;

                // 2. Non-uniform wavy distortion, stronger near the edges
                float2 center = uv - 0.5;
                float dist = length(center);
                float2 wave;
                wave.x = sin(uv.y * _WaveFrequency + t * 2.0) * cos(uv.x * _WaveFrequency * 0.5 + t);
                wave.y = cos(uv.x * _WaveFrequency + t * 1.5) * sin(dist * _WaveFrequency - t * 3.0);
                float2 duv = uv + wave * _WaveStrength * (0.5 + dist) + shake;

                // 3. Blur + pulsing chromatic aberration (split R/G/B)
                float2 dir = normalize(center + 1e-5) * _ChromaticOffset * (0.5 + 0.5 * sin(t * 1.3));
                float r = blurSample(duv + dir).r;
                float g = blurSample(duv).g;
                float b = blurSample(duv - dir).b;
                float3 col = float3(r, g, b);

                // 4. Ghosting: a drifting double image
                float2 ghostUV = duv + float2(sin(t * 0.7), cos(t * 0.9)) * _GhostOffset;
                float3 ghost = tex2D(_MainTex, ghostUV).rgb;
                col = lerp(col, max(col, ghost), 0.5);

                // 5. Colour distortion: cycling hue + rainbow ripples
                col = hueShift(col, t * _HueSpeed + dist * 3.0);
                col = saturate(col * 1.2 + 0.1 * sin(float3(0, 2.094, 4.188) + t + dist * 10.0));

                // 6. Pulsing vignette
                float vig = smoothstep(0.8, 0.2, dist * (1 + 0.1 * sin(t * 2.0)));
                col *= lerp(0.6, 1.0, vig);

                // Translucent: blend with the original scene so it's still (barely) visible
                return fixed4(lerp(original, col, _Intensity), 1);
            }
            ENDCG
        }
    }
}