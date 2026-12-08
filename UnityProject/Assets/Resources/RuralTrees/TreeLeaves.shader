Shader "Rural/Imported Tree Leaves"
{
    Properties
    {
        _Color ("Foliage Tone", Color) = (1,1,1,1)
        _MainTex ("Scanned Leaf Color", 2D) = "white" {}
        _LeafMask ("Scanned Leaf Mask", 2D) = "white" {}
        _Cutoff ("Leaf Edge", Range(0,1)) = 0.32
    }

    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Cull Off
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows alphatest:_Cutoff addshadow
        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _LeafMask;
        half4 _Color;

        struct Input
        {
            float2 uv_MainTex;
        };

        void surf(Input input, inout SurfaceOutputStandard output)
        {
            half4 atlas = tex2D(_MainTex, input.uv_MainTex);
            output.Albedo = atlas.rgb * _Color.rgb;
            output.Emission = output.Albedo * .065;
            output.Smoothness = .34;
            output.Alpha = tex2D(_LeafMask, input.uv_MainTex).r;
        }
        ENDCG
    }
    FallBack Off
}
