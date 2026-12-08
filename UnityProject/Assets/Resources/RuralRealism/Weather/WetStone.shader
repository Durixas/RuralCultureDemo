Shader "Rural/Wet Stone"
{
    Properties
    {
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _MainTex ("Albedo", 2D) = "white" {}
        _BumpMap ("Normal", 2D) = "bump" {}
        _BumpScale ("Normal Scale", Range(0, 2)) = .75
        _MetallicGlossMap ("Surface", 2D) = "black" {}
        _OcclusionMap ("Occlusion", 2D) = "white" {}
        _OcclusionStrength ("Occlusion Strength", Range(0, 1)) = .42
        _Glossiness ("Base Smoothness", Range(0, 1)) = .2
        _GlossMapScale ("Smoothness Scale", Range(0, 1)) = .76
        _Wetness ("Wetness", Range(0, 1)) = .68
        _Pooling ("Pooling", Range(0, 1)) = .9
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 250

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        #include "UnityStandardUtils.cginc"

        sampler2D _MainTex;
        sampler2D _BumpMap;
        sampler2D _MetallicGlossMap;
        sampler2D _OcclusionMap;
        half4 _Color;
        half _BumpScale;
        half _OcclusionStrength;
        half _Glossiness;
        half _GlossMapScale;
        half _Wetness;
        half _Pooling;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
            float3 worldNormal;
            INTERNAL_DATA
        };

        float CornerNoise(float2 coordinate)
        {
            return frac(sin(dot(coordinate, float2(127.1, 311.7))) * 43758.5453);
        }

        float BroadNoise(float2 coordinate)
        {
            float2 cell = floor(coordinate);
            float2 blend = frac(coordinate);
            blend = blend * blend * (3 - 2 * blend);
            float nearSide = lerp(CornerNoise(cell), CornerNoise(cell + float2(1, 0)), blend.x);
            float farSide = lerp(CornerNoise(cell + float2(0, 1)), CornerNoise(cell + 1), blend.x);
            return lerp(nearSide, farSide, blend.y);
        }

        half PoolAt(float2 world, float2 center, float2 right, float2 radius)
        {
            float2 offset = world - center;
            float extent = max(radius.x, radius.y);
            if (dot(offset, offset) > extent * extent * 1.35)
                return 0;

            float2 positionXZ = float2(dot(offset, right), dot(offset, float2(-right.y, right.x))) / radius;
            float scallop = (BroadNoise(world * 5.6) - .5) * .31;
            return 1 - smoothstep(.32, 1.03, dot(positionXZ, positionXZ) + scallop);
        }

        half LanePools(float2 world)
        {
            half result = PoolAt(world, float2(-8, 5.9), float2(.974, -.225), float2(1.4, .525));
            result = max(result, PoolAt(world, float2(-11.1, 7.8), float2(.914, .407), float2(.9, .415)));
            result = max(result, PoolAt(world, float2(10.8, 4.8), float2(.996, -.087), float2(1.3, .52)));
            result = max(result, PoolAt(world, float2(8.4, 2.1), float2(.891, .454), float2(.7, .36)));
            result = max(result, PoolAt(world, float2(.66, 6), float2(.990, .139), float2(.5, 1)));
            result = max(result, PoolAt(world, float2(-.71, -3.12), float2(.985, -.174), float2(.475, .64)));
            result = max(result, PoolAt(world, float2(5.62, 24.55), float2(.996, -.087), float2(.43, .875)));
            result = max(result, PoolAt(world, float2(7.55, 29), float2(.978, .208), float2(.74, .44)));
            return max(result, PoolAt(world, float2(6.7, 30.7), float2(.891, -.454), float2(.775, .43)));
        }

        void surf(Input input, inout SurfaceOutputStandard result)
        {
            half3 albedo = tex2D(_MainTex, input.uv_MainTex).rgb * _Color.rgb;
            half surface = tex2D(_MetallicGlossMap, input.uv_MainTex).a;
            half ao = tex2D(_OcclusionMap, input.uv_MainTex).g;
            half3 normal = UnpackScaleNormal(tex2D(_BumpMap, input.uv_MainTex), _BumpScale);

            // A water film collects on horizontal slabs and leaves patchy gloss on the walls.
            half upward = saturate((WorldNormalVector(input, float3(0, 0, 1)).y - .45) * 2);
            float2 world = input.worldPos.xz;
            half variation = BroadNoise(world * float2(.61, .83)) * .68 + BroadNoise(world * 1.67) * .32;
            half pool = smoothstep(.43, .67, variation) * upward * _Pooling;
            // Rain pools share the stone surface and can't expose a floating reflector at their edges.
            if (_Pooling > .5 && upward > .01 && input.worldPos.y < .16)
                pool = max(pool, LanePools(world) * upward * .87);
            half damp = saturate(_Wetness * (.56 + variation * .32) + pool * .15);
            half drySmoothness = max(_Glossiness * .48, surface * _GlossMapScale);

            result.Albedo = albedo * lerp(1, .57, damp);
            result.Normal = normalize(lerp(normal, half3(0, 0, 1), pool * .66));
            result.Metallic = 0;
            result.Smoothness = lerp(lerp(drySmoothness, .65, damp), .89, pool * .80);
            result.Occlusion = lerp(1, ao, _OcclusionStrength);
            result.Alpha = 1;
        }
        ENDCG
    }

    Fallback "Standard"
}
