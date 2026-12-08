Shader "Rural/Map Player Marker"
{
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Opaque" }
        Pass
        {
            ZTest Always
            ZWrite Off
            Cull Off

            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            struct OverlayVertex
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
            };

            struct OverlayPixel
            {
                float4 position : SV_POSITION;
                fixed4 color : COLOR0;
            };

            OverlayPixel Vert(OverlayVertex input)
            {
                OverlayPixel output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                return output;
            }

            fixed4 Frag(OverlayPixel input) : SV_Target
            {
                return input.color;
            }
            ENDCG
        }
    }
}
