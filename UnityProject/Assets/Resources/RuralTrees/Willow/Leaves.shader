Shader "Rural/Weeping Willow Leaves"
{
    Properties
    {
        _Color ("Willow Leaf Tone", Color) = (1,1,1,1)
        _MainTex ("Leaf Surface Color", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
        Cull Off
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard addshadow
        #pragma target 3.0

        sampler2D _MainTex;
        half4 _Color;

        struct Input
        {
            float2 uv_MainTex;
            float face : VFACE;
        };

        void surf(Input input, inout SurfaceOutputStandard output)
        {
            half3 scannedLeaf = tex2D(_MainTex, input.uv_MainTex).rgb;
            output.Albedo = (scannedLeaf * .94 + half3(.031, .062, .022)) * _Color.rgb;
            output.Normal = half3(0, 0, input.face > 0 ? 1 : -1);
            output.Emission = output.Albedo * .13;
            output.Smoothness = .47;
            output.Alpha = 1;
        }
        ENDCG
    }
    FallBack Off
}
