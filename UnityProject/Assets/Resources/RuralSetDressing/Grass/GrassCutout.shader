Shader "Rural/Scanned Grass"
{
    Properties
    {
        _MainTex ("Color with leaf alpha", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _BumpMap ("Normal map", 2D) = "bump" {}
        _BumpScale ("Normal strength", Range(0, 2)) = .7
        _OcclusionMap ("Occlusion", 2D) = "white" {}
        _OcclusionStrength ("Occlusion strength", Range(0, 1)) = .55
        _Glossiness ("Smoothness", Range(0, 1)) = .19
        _Cutoff ("Leaf alpha threshold", Range(0, 1)) = .34
    }

    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Cull Off
        AlphaToMask On

        CGPROGRAM
        #pragma surface surf Standard alphatest:_Cutoff fullforwardshadows
        #pragma target 3.0
        #include "UnityStandardUtils.cginc"

        sampler2D _MainTex, _BumpMap, _OcclusionMap;
        fixed4 _Color;
        half _Glossiness, _BumpScale, _OcclusionStrength;

        struct Input
        {
            float2 uv_MainTex;
        };

        void surf(Input IN, inout SurfaceOutputStandard output)
        {
            fixed4 texel = tex2D(_MainTex, IN.uv_MainTex);
            output.Albedo = texel.rgb * _Color.rgb;
            output.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale);
            output.Occlusion = lerp(1, tex2D(_OcclusionMap, IN.uv_MainTex).g, _OcclusionStrength);
            output.Smoothness = _Glossiness;
            output.Emission = output.Albedo * .065;
            output.Alpha = texel.a;
        }
        ENDCG
    }
    Fallback "Transparent/Cutout/Diffuse"
}
