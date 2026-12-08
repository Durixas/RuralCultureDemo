Shader "Rural/Atmospheric Ridge"
{
    Properties
    {
        _MainTex ("Landscape Photograph", 2D) = "white" {}
        _Haze ("Haze", Range(0, 1)) = .6
        _SkyKeyStart ("Sky Key Start", Range(0, 1)) = .72
        _Opacity ("Opacity", Range(0, 1)) = .7
    }

    SubShader
    {
        Tags { "Queue"="Transparent-280" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            ZWrite Off
            ZTest LEqual
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            half _Haze;
            half _SkyKeyStart;
            half _Opacity;

            struct VertexData
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
                float2 coverage : TEXCOORD1;
            };

            struct FragmentData
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 coverage : TEXCOORD1;
            };

            FragmentData vert(VertexData input)
            {
                FragmentData output;
                output.position = UnityObjectToClipPos(input.position);
                output.uv = input.uv;
                output.coverage = input.coverage;
                return output;
            }

            half4 frag(FragmentData input) : SV_Target
            {
                // Keep the tabletop's miniature terrain readable from above.
                clip(.5 - unity_OrthoParams.w);

                half3 photo = tex2D(_MainTex, input.uv).rgb;
                half lightness = dot(photo, half3(.2126, .7152, .0722));
                half skyBand = smoothstep(_SkyKeyStart, _SkyKeyStart + .08, input.uv.y);
                half sky = skyBand * smoothstep(.27, .52, lightness);
                half angular = smoothstep(0, .105, input.coverage.x)
                    * smoothstep(0, .105, 1 - input.coverage.x);
                half vertical = smoothstep(0, .155, input.coverage.y)
                    * smoothstep(0, .12, 1 - input.coverage.y);

                half3 slate = lerp(lightness.xxx, photo, .24) * half3(.85, .96, 1.07);
                half haze = saturate(_Haze + (1 - input.coverage.y) * .12);
                half3 mist = half3(.167, .23, .25);
                half3 color = lerp(slate, mist, haze);
                return half4(color, _Opacity * angular * vertical * (1 - sky));
            }
            ENDCG
        }
    }
    FallBack Off
}
