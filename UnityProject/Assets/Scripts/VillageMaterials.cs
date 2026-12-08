using System.Collections.Generic;
using UnityEngine;

internal sealed class VillageMaterials
{
    internal enum Kind { Plain, Plaster, Timber, Roof, Paving, Masonry, Grass, Earth, Water }

    private sealed class Maps
    {
        internal readonly Texture2D BaseColor;
        internal readonly Texture2D Normal;
        internal readonly Texture2D Surface;
        internal readonly Texture2D Occlusion;

        internal Maps(Kind kind)
        {
            string path = $"RuralRealism/{kind}/";
            BaseColor = Resources.Load<Texture2D>(path + "BaseColor");
            Normal = Resources.Load<Texture2D>(path + "Normal");
            Surface = Resources.Load<Texture2D>(path + "Surface");
            Occlusion = Resources.Load<Texture2D>(path + "Occlusion");
        }
    }

    private readonly Dictionary<Kind, Maps> maps = new Dictionary<Kind, Maps>();
    private readonly Shader shader = Shader.Find("Standard");
    private readonly Shader wetStoneShader = Resources.Load<Shader>("RuralRealism/Weather/WetStone");

    internal static float MetersPerRepeat(Kind kind)
    {
        switch (kind)
        {
            case Kind.Plaster: return 2f;
            case Kind.Timber: return 2f;
            case Kind.Roof: return 1.5f;
            case Kind.Paving: return 1.5f;
            case Kind.Masonry: return 2f;
            case Kind.Grass: return 2.5f;
            case Kind.Earth: return 2.2f;
            case Kind.Water: return 1.5f;
            default: return 1f;
        }
    }

    internal Material Create(Kind kind, uint tint, string label)
    {
        Color tone = new Color32((byte)(tint >> 16), (byte)(tint >> 8), (byte)tint, 255);
        if (kind == Kind.Water)
        {
            Shader waterShader = Resources.Load<Shader>("RuralRealism/CanalWater");
            if (waterShader != null)
                return new Material(waterShader) { color = tone, name = label };
        }

        bool wetStone = wetStoneShader != null && wetStoneShader.isSupported
            && (kind == Kind.Paving || kind == Kind.Masonry);
        var material = new Material(wetStone ? wetStoneShader : shader) { color = tone, name = label };
        material.SetFloat("_Glossiness", kind == Kind.Water ? .87f : .20f);
        if (kind == Kind.Plain)
        {
            if (tint == 0xCE6B45)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", new Color(.42f, .145f, .035f));
            }
            return material;
        }

        if (wetStone)
        {
            material.SetFloat("_Wetness", kind == Kind.Paving ? .86f : .60f);
            material.SetFloat("_Pooling", kind == Kind.Paving ? .92f : .11f);
        }

        if (!maps.TryGetValue(kind, out Maps textures))
        {
            textures = new Maps(kind);
            maps.Add(kind, textures);
        }

        if (textures.BaseColor != null)
        {
            material.SetTexture("_MainTex", textures.BaseColor);
            material.color = Color.Lerp(Color.white, tone, TintStrength(kind));
        }

        if (textures.Normal != null)
        {
            material.SetTexture("_BumpMap", textures.Normal);
            material.SetFloat("_BumpScale", NormalStrength(kind));
            if (!wetStone)
                material.EnableKeyword("_NORMALMAP");
        }

        if (textures.Surface != null)
        {
            material.SetTexture("_MetallicGlossMap", textures.Surface);
            material.SetFloat("_GlossMapScale", kind == Kind.Roof ? .94f : .76f);
            if (!wetStone)
                material.EnableKeyword("_METALLICGLOSSMAP");
        }

        if (textures.Occlusion != null)
        {
            material.SetTexture("_OcclusionMap", textures.Occlusion);
            material.SetFloat("_OcclusionStrength", .38f);
        }

        return material;
    }

    private static float TintStrength(Kind kind)
    {
        switch (kind)
        {
            case Kind.Timber: return .53f;
            case Kind.Roof: return .47f;
            case Kind.Grass: return .36f;
            case Kind.Masonry: return .26f;
            default: return .22f;
        }
    }

    private static float NormalStrength(Kind kind)
    {
        switch (kind)
        {
            case Kind.Plaster: return .35f;
            case Kind.Timber: return .53f;
            case Kind.Roof: return .52f;
            case Kind.Paving: return .75f;
            case Kind.Masonry: return .78f;
            case Kind.Grass: return .53f;
            case Kind.Water: return .30f;
            default: return .6f;
        }
    }
}
