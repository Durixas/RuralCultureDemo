Shader "Rural/Drizzle"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct Input
            {
                float4 seed : POSITION;
                float2 corner : TEXCOORD0;
            };

            struct Streak
            {
                float4 position : SV_POSITION;
                float2 corner : TEXCOORD0;
                float alpha : TEXCOORD1;
            };

            Streak vert(Input input)
            {
                float fall = frac(input.seed.y - _Time.y * lerp(.54, .78, input.seed.z));
                float depth = lerp(3.25, 29.5, input.seed.z);
                float height = lerp(.12, .32, input.seed.x);
                float3 drop = float3((input.seed.x - .5) * 25 + fall * .72, (fall - .50) * 15.0, depth);
                drop.xy += float2((input.corner.x - .5) * .021 + input.corner.y * .028, input.corner.y * height);

                Streak output;
                output.position = UnityObjectToClipPos(float4(drop, 1));
                output.corner = input.corner;
                float edge = saturate(fall * 8) * saturate((1 - fall) * 8);
                output.alpha = (1 - unity_OrthoParams.w) * edge * lerp(.34, .15, input.seed.z);
                return output;
            }

            fixed4 frag(Streak input) : SV_Target
            {
                float width = 1.0 - abs(input.corner.x * 2.0 - 1.0);
                float tail = saturate(input.corner.y * 3) * saturate((1 - input.corner.y) * 2);
                return fixed4(.64, .73, .75, input.alpha * width * tail);
            }
            ENDCG
        }
    }
}
