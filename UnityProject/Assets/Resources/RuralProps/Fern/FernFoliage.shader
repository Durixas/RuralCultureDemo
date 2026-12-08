Shader "Rural/Fern Foliage"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _MainTex ("Albedo and leaf coverage", 2D) = "white" {}
        _BumpMap ("Normal", 2D) = "bump" {}
        _Cutoff ("Leaf coverage cutoff", Range(0,1)) = .43
    }

    SubShader
    {
        Tags { "Queue" = "AlphaTest" "RenderType" = "TransparentCutout" }
        LOD 200
        Cull Off

        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Standard fullforwardshadows alphatest:_Cutoff addshadow

        sampler2D _MainTex;
        sampler2D _BumpMap;
        fixed4 _Color;

        struct Input
        {
            float2 uv_MainTex;
            float facing : VFACE;
        };

        void surf(Input input, inout SurfaceOutputStandard output)
        {
            fixed4 leaf = tex2D(_MainTex, input.uv_MainTex) * _Color;
            output.Albedo = leaf.rgb;
            output.Normal = UnpackNormal(tex2D(_BumpMap, input.uv_MainTex));
            output.Normal.z *= input.facing < 0 ? -1 : 1;
            output.Smoothness = .18;
            output.Alpha = leaf.a;
        }
        ENDCG
    }

    FallBack "Transparent/Cutout/Diffuse"
}
