Shader "Rural/Canopy Foliage"
{
    Properties
    {
        _MainTex ("Albedo and leaf coverage", 2D) = "white" {}
        _Cutoff ("Leaf coverage cutoff", Range(0,1)) = .4
    }

    SubShader
    {
        Tags { "Queue" = "AlphaTest" "RenderType" = "TransparentCutout" }
        LOD 125
        Cull Off

        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Lambert alphatest:_Cutoff addshadow

        sampler2D _MainTex;

        struct Input
        {
            float2 uv_MainTex;
            fixed4 color : COLOR;
            float facing : VFACE;
        };

        void surf(Input input, inout SurfaceOutput output)
        {
            fixed4 leaf = tex2D(_MainTex, input.uv_MainTex);
            output.Albedo = leaf.rgb * input.color.rgb;
            output.Normal = float3(0, 0, input.facing < 0 ? -1 : 1);
            output.Emission = output.Albedo * .09;
            output.Alpha = leaf.a;
        }
        ENDCG
    }

    FallBack "Transparent/Cutout/Diffuse"
}
