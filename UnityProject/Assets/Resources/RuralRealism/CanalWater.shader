Shader "Rural/Canal Water"
{
    Properties
    {
        _Color ("Water Color", Color) = (0.19, 0.28, 0.24, 1)
        _Smoothness ("Smoothness", Range(0, 1)) = 0.83
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        fixed4 _Color;
        half _Smoothness;

        struct Input
        {
            float3 worldPos;
        };

        float2 RainRipple(float2 position, float time)
        {
            float2 rippleGrid = position * 1.45;
            float2 cell = floor(rippleGrid);
            float phaseSeed = frac(sin(dot(cell, float2(23.1, 97.7))) * 12431.37);
            float phase = frac(time * .81 + phaseSeed);
            float2 offset = (frac(float2(phaseSeed * 16.3, phaseSeed * 29.7)) - .5) * .31;
            float2 radial = frac(rippleGrid) - .5 - offset;
            float radius = length(radial);
            float edgeFade = 1 - smoothstep(.28, .49, length(frac(rippleGrid) - .5));
            float wave = radius - phase * .43;
            float crest = cos(wave * 82) * exp2(-39 * abs(wave));
            return radial * (crest * (1 - phase) * edgeFade * .11 / max(.055, radius));
        }

        void surf(Input input, inout SurfaceOutputStandard output)
        {
            float2 position = input.worldPos.xz;
            float time = _Time.y;
            float broadRipple = dot(position, float2(3.4, 9.0)) - time * 1.25;
            float fineRipple = dot(position, float2(-11.6, 16.7)) + time * 1.85;
            float flow = dot(position, float2(1.3, -2.9)) + time * 0.67;
            broadRipple += 0.8 * sin(flow * 0.61);
            fineRipple += 0.6 * cos(flow);
            float2 tilt = float2(0.034, 0.056) * cos(broadRipple)
                        + float2(-0.028, 0.041) * cos(fineRipple)
                        + float2(0.019, -0.027) * cos(flow)
                        + RainRipple(position, time);

            output.Albedo = _Color.rgb * (0.98 + 0.025 * sin(flow));
            output.Normal = normalize(float3(tilt, 1.0));
            output.Smoothness = _Smoothness;
            output.Alpha = 1.0;
        }
        ENDCG
    }

    Fallback "Standard"
}
