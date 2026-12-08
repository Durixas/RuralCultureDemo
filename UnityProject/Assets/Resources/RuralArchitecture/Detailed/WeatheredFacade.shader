Shader "Rural/Weathered Facade"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _MainTex ("Original Color", 2D) = "white" {}
        _BumpMap ("Original Normal", 2D) = "bump" {}
        _BumpScale ("Normal Strength", Range(0,2)) = .6
        _Patina ("Weathered Plaster", 2D) = "gray" {}
        _PatinaNormal ("Weathered Plaster Normal", 2D) = "bump" {}
        _TimberWear ("Aged Timber", 2D) = "gray" {}
        _TileWear ("Weathered Clay Tiles", 2D) = "gray" {}
        _Glossiness ("Smoothness", Range(0,1)) = .25
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 250

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows addshadow
        #pragma target 3.0
        #include "UnityStandardUtils.cginc"

        sampler2D _MainTex, _BumpMap, _Patina, _PatinaNormal, _TimberWear, _TileWear;
        fixed4 _Color;
        half _BumpScale, _Glossiness;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
            float3 worldNormal;
            INTERNAL_DATA
        };

        half LuminanceOfSample(half3 sampleColor)
        {
            #ifndef UNITY_COLORSPACE_GAMMA
                sampleColor = LinearToGammaSpace(sampleColor);
            #endif
            return dot(sampleColor, half3(.299,.587,.114));
        }

        half PatinaSample(float3 position, half3 normal)
        {
            half3 blend = pow(abs(normal), 4);
            blend /= max(.001, blend.x + blend.y + blend.z);
            half3 a = tex2D(_Patina, position.zy).rgb;
            half3 b = tex2D(_Patina, position.xz).rgb;
            half3 c = tex2D(_Patina, position.xy).rgb;
            return LuminanceOfSample(a * blend.x + b * blend.y + c * blend.z);
        }

        void surf(Input input, inout SurfaceOutputStandard output)
        {
            half3 authored = tex2D(_MainTex, input.uv_MainTex).rgb;
            #ifndef UNITY_COLORSPACE_GAMMA
                authored = LinearToGammaSpace(authored);
            #endif

            half lightness = dot(authored, half3(.299,.587,.114));
            half glaze = smoothstep(.035, .145, authored.g - authored.r)
                * smoothstep(-.035, .04, authored.g - authored.b);
            half red = smoothstep(.09, .195, authored.r - authored.g);
            half plaster = smoothstep(.58, .87, lightness) * (1 - max(glaze, red));

            half3 color = lerp(authored, lightness.xxx, .23) * lerp(.80, .91, plaster);
            color = lerp(color, half3(.37,.405,.382) * (.53 + lightness * .49), glaze);
            color = lerp(color, color * .61 + half3(.075,.023,.016), red * .73);

            half3 normal = normalize(WorldNormalVector(input, half3(0,0,1)));
            half fine = PatinaSample(input.worldPos * .60, normal);
            half stain = PatinaSample(input.worldPos * .21 + 2.4, normal);
            half roof = saturate(glaze + smoothstep(.27, .68, normal.y) * smoothstep(2.37, 3.16, input.worldPos.y));
            float2 wallUv = abs(normal.z) > abs(normal.x) ? input.worldPos.xy : input.worldPos.zy;
            half timber = LuminanceOfSample(tex2D(_TimberWear, wallUv * .82).rgb);
            half tile = LuminanceOfSample(tex2D(_TileWear, input.worldPos.xz * .68).rgb);
            half damp = (1 - smoothstep(.16, 1.5, input.worldPos.y + (stain - .52) * 1.56)) * (.44 + .56 * plaster);
            half contrast = lerp(.40, 1.25, max(glaze * .60, plaster));
            color *= saturate(.97 + (fine - .59) * contrast);
            color *= 1 - smoothstep(.02, .37, .71 - stain) * plaster * .26;
            color *= lerp(.87 + (timber - .44) * .38 * (1 - plaster), .82 + tile * .34, roof);
            color = lerp(color, color * half3(.57,.64,.58), damp * .62);

            #ifndef UNITY_COLORSPACE_GAMMA
                color = GammaToLinearSpace(color);
            #endif
            output.Albedo = color * _Color.rgb;
            half3 materialNormal = UnpackScaleNormal(tex2D(_BumpMap, input.uv_MainTex), _BumpScale);
            half2 damage = UnpackScaleNormal(tex2D(_PatinaNormal, wallUv * .60), plaster * (1 - roof) * .53).xy;
            half3 relief = abs(normal.z) > abs(normal.x) ? half3(damage.x, damage.y, 0) : half3(0, damage.y, damage.x);
            half3 tangent = WorldNormalVector(input, half3(1,0,0));
            half3 bitangent = WorldNormalVector(input, half3(0,1,0));
            output.Normal = normalize(materialNormal + half3(dot(relief, tangent), dot(relief, bitangent), 0));
            output.Metallic = 0;
            output.Smoothness = _Glossiness * (.80 + damp * .50);
            output.Occlusion = 1 - damp * .14;
            output.Alpha = 1;
        }
        ENDCG
    }
    Fallback "Standard"
}
