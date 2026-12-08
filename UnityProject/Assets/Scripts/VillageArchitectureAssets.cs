using System;
using UnityEngine;
using UnityEngine.Rendering;

internal static class VillageArchitectureAssets
{
    private const string ResourcePath = "RuralArchitecture/";
    private static readonly VillageMaterials VillageFinish = new VillageMaterials();
    private static readonly Lazy<Shader> FacadeShader = new Lazy<Shader>(() =>
        Resources.Load<Shader>(ResourcePath + "Detailed/WeatheredFacade"));

    private static readonly Lazy<Part[]> ShopDoor = new Lazy<Part[]>(() => new[]
    {
        Textured("ShopDoor/Wood", 0x9E8B76, .26f),
        Plain("ShopDoor/Paper", 0x827762)
    });

    private static readonly Lazy<Part[]> HallDoor = new Lazy<Part[]>(() => new[]
    {
        Timber("HallDoor/Timber", 0x564237),
        Timber("HallDoor/Lacquer", 0x903A31),
        Plain("HallDoor/Paper", 0x685D4E)
    });

    private static readonly Lazy<Part[]> ShopWindow = new Lazy<Part[]>(() => new[]
    {
        Textured("ShopWindow/Wood", 0x9E8B76, .24f),
        Plain("ShopWindow/Paper", 0x94836C)
    });

    private static readonly Lazy<Part[]> TownWindow = new Lazy<Part[]>(() => new[]
    {
        Textured("TownWindow/Wood", 0xAA9178, .24f),
        Plain("TownWindow/Paper", 0x777767)
    });

    private static readonly Lazy<Part[]> Shutter = new Lazy<Part[]>(() => new[]
    {
        Textured("TownShutter/Wood", 0xB6A287, .24f),
        Textured("TownShutter/Panel", 0xAC9680, .23f)
    });

    private static readonly Lazy<Part[]> HallBracket = new Lazy<Part[]>(() => new[]
    {
        Timber("HallBracket/Timber", 0x604739),
        Timber("HallBracket/Lacquer", 0xA04D3F)
    });

    private static readonly Lazy<Part[]> Lantern = new Lazy<Part[]>(() => new[]
    {
        Textured("SilkLantern/Fittings", 0xAD9481, .25f),
        Plain("SilkLantern/Silk", 0xC3573A, new Color(.27f, .050f, .020f))
    });

    private static readonly Lazy<Part[]> WaterTownRoof = new Lazy<Part[]>(() => new[]
    {
        Textured("WaterTownRoof/Tiles", 0xBAB7AE, .34f),
        Textured("WaterTownRoof/Rafters", 0x9F8F7E, .21f),
        Plaster("WaterTownRoof/Gables"),
        Plain("WaterTownRoof/Ridge", 0x565650)
    });

    private static readonly Lazy<Part[]> DetailedTeaHouse = new Lazy<Part[]>(() => new[]
    {
        Textured("Detailed/TeaHouse/Body", 0xE7DCCE, .29f, weathered: true),
        Textured("Detailed/TeaHouse/Door", 0xD6CAB5, .25f, weathered: true),
        Textured("Detailed/TeaHouse/Goods", 0xD6C7B3, .23f, weathered: true),
        Plain("Detailed/TeaHouse/Silk", 0xC55B38, new Color(.21f, .044f, .014f)),
        Plain("Detailed/TeaHouse/Paper", 0xAB997D, new Color(.061f, .036f, .016f))
    });

    private static readonly Lazy<Part[]>[] DetailedTimberShops =
    {
        new Lazy<Part[]>(() => CreateTimberShop(0xE6D6BF)),
        new Lazy<Part[]>(() => CreateTimberShop(0xD7D9C8)),
        new Lazy<Part[]>(() => CreateTimberShop(0xC9B5A5))
    };

    private static readonly Lazy<Part[]> DetailedCourtyardHouse = new Lazy<Part[]>(() => new[]
    {
        Textured("Detailed/CourtyardHouse/Exterior", 0xCCC4B7, .24f)
    });

    internal static bool TryTeaHouse(Transform root, Vector3 wallFront, float width, float height, float depth)
    {
        // The original veranda projects in front of the enclosed timber wall.
        Vector3 center = wallFront + new Vector3(0f, height * .5f, depth * .290f);
        return Place(root, "完整茶铺", DetailedTeaHouse.Value, center, new Vector3(width, height, depth));
    }

    internal static bool TryTimberShop(Transform root, Vector3 wallFront, float width, float depth, float eave, int variant)
    {
        float totalHeight = eave * 1.379f;
        float totalDepth = depth * 1.19f;
        Vector3 center = wallFront + new Vector3(0f, totalHeight * .5f, totalDepth * .352f);
        return Place(root, "完整木构商铺", DetailedTimberShops[(variant & int.MaxValue) % DetailedTimberShops.Length].Value,
            center, new Vector3(width * 1.045f, totalHeight, totalDepth));
    }

    internal static bool TryCourtyardHouse(Transform root, Vector3 ground, float width, float depth, float height)
    {
        return Place(root, "完整四合院", DetailedCourtyardHouse.Value, ground + Vector3.up * (height * .5f),
            new Vector3(width, height, depth));
    }

    private static Part[] CreateTimberShop(uint bodyTint) => new[]
    {
        Textured("Detailed/TimberShop/Body", bodyTint, .28f, weathered: true),
        Textured("Detailed/TimberShop/Door", bodyTint, .25f, weathered: true),
        Textured("Detailed/TimberShop/Fittings", 0xC9AD8F, .25f),
        Plain("Detailed/TimberShop/Paper", 0x998B72),
        Plain("Detailed/TimberShop/Silk", 0xBC573B, new Color(.18f, .040f, .014f))
    };

    internal static bool TryDoor(Transform root, Vector3 center, float width, float height, bool ceremonial, int pattern)
    {
        if (ceremonial)
            return Place(root, "四扇格门", HallDoor.Value, center + Vector3.back * .133f,
                new Vector3(width * 1.30f, height, .21f));
        if (pattern == 2)
            return Place(root, "木板门", Shutter.Value, center + Vector3.back * .099f,
                new Vector3(width, height, .174f));
        return Place(root, "双扇木格门", ShopDoor.Value, center + Vector3.back * .104f,
            new Vector3(width, height, .17f));
    }

    internal static bool TryWindow(Transform root, Vector3 center, float width, float height, int pattern, float yaw = 0f)
    {
        Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
        bool dense = pattern == 0 || pattern == 3;
        return Place(root, dense ? "木雕窗格" : "水乡格窗", dense ? ShopWindow.Value : TownWindow.Value,
            center + rotation * Vector3.back * .097f, new Vector3(width, height, .17f), yaw);
    }

    internal static bool TryShutter(Transform root, Vector3 center, float width, int pattern)
    {
        return pattern == 2
            ? TryWindow(root, center, width + .14f, 1.47f, 1)
            : Place(root, "板窗", Shutter.Value, center + Vector3.back * .09f, new Vector3(width + .14f, 1.53f, .18f));
    }

    internal static bool TryBracket(Transform root, Vector3 center, Vector3 size)
    {
        return Place(root, "木构斗拱", HallBracket.Value, center, size);
    }

    internal static bool TryLantern(Transform root, Vector3 hanger)
    {
        return Place(root, "挂式灯笼", Lantern.Value, hanger + Vector3.down * .206f, new Vector3(.44f, .74f, .43f));
    }

    internal static bool TryRoof(Transform root, Vector3 eave, float width, float depth, float rise)
    {
        float height = rise + .22f;
        return Place(root, "小青瓦屋面", WaterTownRoof.Value, eave + Vector3.up * (height * .5f - .07f),
            new Vector3(width, height, depth));
    }

    private static bool Place(Transform root, string label, Part[] parts, Vector3 center, Vector3 size, float yaw = 0f)
    {
        foreach (Part part in parts)
        {
            if (part.Mesh == null)
                return false;
        }

        var item = new GameObject("外部构件·" + label);
        item.transform.SetParent(root, false);
        item.transform.SetLocalPositionAndRotation(center, Quaternion.Euler(0f, yaw, 0f));
        item.transform.localScale = size;

        foreach (Part part in parts)
        {
            var meshObject = new GameObject(part.Name);
            meshObject.transform.SetParent(item.transform, false);
            meshObject.AddComponent<MeshFilter>().sharedMesh = part.Mesh;
            var renderer = meshObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = part.Material;
            renderer.shadowCastingMode = part.Name == "Paper" ? ShadowCastingMode.Off : ShadowCastingMode.On;
        }
        return true;
    }

    private static Part Textured(string name, uint tint, float glossiness, bool weathered = false)
    {
        var material = CreateMaterial(name, tint);
        if (weathered && FacadeShader.Value != null && FacadeShader.Value.isSupported)
        {
            material.shader = FacadeShader.Value;
            material.SetTexture("_Patina", Resources.Load<Texture2D>("RuralRealism/Plaster/BaseColor"));
            material.SetTexture("_PatinaNormal", Resources.Load<Texture2D>("RuralRealism/Plaster/Normal"));
            material.SetTexture("_TimberWear", Resources.Load<Texture2D>("RuralRealism/Timber/BaseColor"));
            material.SetTexture("_TileWear", Resources.Load<Texture2D>("RuralRealism/Roof/BaseColor"));
        }
        material.SetFloat("_Glossiness", glossiness);
        material.SetTexture("_MainTex", Resources.Load<Texture2D>(ResourcePath + name + "Color"));
        Texture2D normal = Resources.Load<Texture2D>(ResourcePath + name + "Normal");
        if (normal != null)
        {
            material.SetTexture("_BumpMap", normal);
            material.SetFloat("_BumpScale", .60f);
            material.EnableKeyword("_NORMALMAP");
        }
        Texture2D occlusion = Resources.Load<Texture2D>(ResourcePath + name + "Occlusion");
        if (occlusion != null)
        {
            material.SetTexture("_OcclusionMap", occlusion);
            material.SetFloat("_OcclusionStrength", .72f);
        }
        return new Part(name, material);
    }

    private static Part Plain(string name, uint tint, Color emission = default)
    {
        var material = CreateMaterial(name, tint);
        if (emission != default)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
        }
        return new Part(name, material);
    }

    private static Material CreateMaterial(string name, uint tint)
    {
        Material material = VillageFinish.Create(VillageMaterials.Kind.Plain, tint, name);
        material.enableInstancing = true;
        return material;
    }

    private static Part Timber(string name, uint tint) =>
        new Part(name, VillageFinish.Create(VillageMaterials.Kind.Timber, tint, name));

    private static Part Plaster(string name) =>
        new Part(name, VillageFinish.Create(VillageMaterials.Kind.Plaster, 0xD0C9BB, name));

    private sealed class Part
    {
        internal readonly string Name;
        internal readonly Material Material;
        internal readonly Mesh Mesh;

        internal Part(string name, Material material)
        {
            Name = name.Substring(name.LastIndexOf('/') + 1);
            Material = material;
            GameObject model = Resources.Load<GameObject>(ResourcePath + name);
            if (model != null)
                Mesh = model.GetComponentInChildren<MeshFilter>(true)?.sharedMesh;
        }
    }
}
