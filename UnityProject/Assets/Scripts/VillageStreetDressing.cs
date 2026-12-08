using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal static class VillageStreetDressing
{
    internal enum CourtProp { Pot, Wicker, Screen }

    private static Prop courtPot;
    private static Prop courtWicker;
    private static Prop courtScreen;

    private sealed class Prop
    {
        private readonly GameObject model;
        private readonly Material material;
        private readonly MeshFilter[] parts;

        internal Prop(string folder, Color color, float smoothness, bool collection = false, bool grass = false)
        {
            string path = (collection ? "RuralSetDressing/" : "RuralStreet/") + folder + "/";
            model = Resources.Load<GameObject>(path + "Model");
            Texture2D baseColor = Resources.Load<Texture2D>(path + (grass ? "GrassAlbedo" : "BaseColor"));
            Shader shader = grass ? Resources.Load<Shader>("RuralSetDressing/Grass/GrassCutout") : Shader.Find("Standard");
            if (model == null || baseColor == null || shader == null)
                return;

            material = new Material(shader) { color = color, name = folder, enableInstancing = true };
            material.SetTexture("_MainTex", baseColor);
            material.SetFloat("_Glossiness", smoothness);
            var ordered = new List<MeshFilter>();
            foreach (MeshFilter candidate in model.GetComponentsInChildren<MeshFilter>(true))
            {
                if (candidate.sharedMesh == null)
                    continue;
                uint triangles = candidate.sharedMesh.GetIndexCount(0) / 3;
                if (!grass || triangles >= 260 && triangles <= 2500)
                    ordered.Add(candidate);
            }
            ordered.Sort((first, second) => System.StringComparer.Ordinal.Compare(first.name, second.name));
            parts = ordered.ToArray();

            Texture2D normal = Resources.Load<Texture2D>(path + "Normal");
            if (normal != null)
            {
                material.SetTexture("_BumpMap", normal);
                material.SetFloat("_BumpScale", .7f);
                material.EnableKeyword("_NORMALMAP");
            }

            Texture2D occlusion = Resources.Load<Texture2D>(path + "Occlusion");
            if (occlusion != null)
            {
                material.SetTexture("_OcclusionMap", occlusion);
                material.SetFloat("_OcclusionStrength", .55f);
            }
        }

        internal void Place(Transform parent, string name, Vector3 floor, float height, float yaw,
            float tint = 1f, int part = -1, bool castShadow = true)
        {
            if (model == null || material == null || part >= 0 && parts.Length == 0)
                return;

            // Some imported FBXs keep their authored Y-up correction on the prefab root.
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f) * model.transform.rotation;
            GameObject item;
            if (part < 0)
            {
                item = Object.Instantiate(model, floor, rotation, parent);
                item.name = name;
            }
            else
            {
                MeshFilter source = parts[part % parts.Length];
                item = new GameObject(name);
                item.transform.SetParent(parent, false);
                item.transform.SetPositionAndRotation(floor, rotation);
                Matrix4x4 authored = model.transform.worldToLocalMatrix * source.transform.localToWorldMatrix;
                var variant = new GameObject(source.name);
                variant.transform.SetParent(item.transform, false);
                variant.transform.localRotation = authored.rotation;
                variant.transform.localScale = authored.lossyScale;
                variant.AddComponent<MeshFilter>().sharedMesh = source.sharedMesh;
                variant.AddComponent<MeshRenderer>().sharedMaterials = new Material[source.sharedMesh.subMeshCount];
            }

            Renderer[] renderers = item.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                Object.Destroy(item);
                return;
            }

            foreach (Renderer renderer in renderers)
            {
                Material[] slots = renderer.sharedMaterials;
                for (int i = 0; i < slots.Length; i++)
                    slots[i] = material;
                renderer.sharedMaterials = slots;
                if (!castShadow)
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                if (!Mathf.Approximately(tint, 1f))
                {
                    Color shade = material.color;
                    var properties = new MaterialPropertyBlock();
                    properties.SetColor("_Color", new Color(shade.r * tint, shade.g * tint, shade.b * tint, shade.a));
                    renderer.SetPropertyBlock(properties);
                }
            }

            Bounds bounds = MergeBounds(renderers);
            item.transform.localScale *= height / Mathf.Max(.001f, bounds.size.y);
            bounds = MergeBounds(renderers);
            item.transform.position += floor - new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        }

        private static Bounds MergeBounds(Renderer[] renderers)
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }
    }

    internal static void Build(Transform village)
    {
        var details = new GameObject("街巷细节").transform;
        details.SetParent(village, false);
        Prop pot = GetCourtProp(CourtProp.Pot);
        var basket = new Prop("Basket", new Color32(163, 149, 122, 255), .29f);

        pot.Place(details, "宗祠陶盆", new Vector3(-13.6f, .043f, 9.05f), .58f, 27f);
        pot.Place(details, "河埠陶罐", new Vector3(-9.8f, 0f, -2.35f), .42f, 116f);
        pot.Place(details, "戏台陶罐", new Vector3(14.5f, .036f, 6.95f), .47f, 16f);
        pot.Place(details, "茶铺外侧陶盆", new Vector3(10.90f, .039f, 30.80f), .53f, 52f);
        basket.Place(details, "门旁竹编筐", new Vector3(-12.97f, .043f, 9.12f), .36f, -31f);
        basket.Place(details, "埠头竹筐", new Vector3(-10.53f, 0f, -2.45f), .29f, 28f);
        basket.Place(details, "茶铺竹筐", new Vector3(11.28f, 0f, 32.33f), .33f, 72f);

        var vase = new Prop("Vase", new Color32(204, 196, 174, 255), .51f, true);
        Prop wicker = GetCourtProp(CourtProp.Wicker);
        Prop screen = GetCourtProp(CourtProp.Screen);
        DressTheShops(details, vase, wicker, basket, pot, screen);
        ScatterByTheWater(details);
    }

    internal static void PlaceCourtProp(Transform parent, CourtProp prop, Vector3 point, float height,
        float yaw, int variant = -1)
    {
        string name = prop switch
        {
            CourtProp.Pot => "铺前陶器",
            CourtProp.Wicker => "作坊编筐",
            _ => "作坊木屏"
        };
        GetCourtProp(prop).Place(parent, name, point, height, yaw, part: variant);
    }

    private static Prop GetCourtProp(CourtProp prop)
    {
        switch (prop)
        {
            case CourtProp.Pot:
                return courtPot ??= new Prop("Pot", new Color32(167, 138, 115, 255), .46f);
            case CourtProp.Wicker:
                return courtWicker ??= new Prop("Wicker", new Color32(182, 167, 137, 255), .24f, true);
            default:
                return courtScreen ??= new Prop("Screen", new Color32(198, 171, 143, 255), .29f, true);
        }
    }

    internal static void PlaceOuterBankDetails(Transform parent, Vector3[] anchors, int side)
    {
        var grass = new Prop("Grass", new Color32(174, 188, 145, 255), .19f, true, true);
        var rock = new Prop("Rock", new Color32(163, 168, 150, 255), .30f, true);
        var random = new System.Random(5136 + side);
        foreach (Vector3 anchor in anchors)
        {
            rock.Place(parent, "镇外苔石", anchor - Vector3.up * .16f, Between(random, .42f, 1.16f),
                Between(random, 0f, 360f), Between(random, .77f, 1.01f), random.Next(96));
            for (int tuft = 0; tuft < 2; tuft++)
            {
                Vector3 ground = anchor + new Vector3(Between(random, -.46f, .46f), -.11f,
                    Between(random, -.22f, .22f));
                grass.Place(parent, "镇外岸草", ground, Between(random, .34f, .75f),
                    Between(random, 0f, 360f), Between(random, .75f, 1.04f), random.Next(96), false);
            }
        }
    }

    private static void DressTheShops(Transform details, Prop vase, Prop wicker, Prop basket, Prop pot, Prop screen)
    {
        var random = new System.Random(73441);
        var choices = new[] { wicker, pot, basket, vase };
        var wallSide = new[]
        {
            new Vector3(-23.38f, 0f, 30.93f), new Vector3(-21.79f, 0f, 31.0f),
            new Vector3(-18.25f, 0f, 31.38f), new Vector3(-15.84f, 0f, 31.42f),
            new Vector3(-12.54f, 0f, 31.32f), new Vector3(-5.19f, 0f, 31.58f),
            new Vector3(-2.02f, 0f, 31.86f), new Vector3(.65f, 0f, 32.06f),
            new Vector3(13.44f, 0f, 31.08f), new Vector3(15.78f, 0f, 31.01f),
            new Vector3(18.41f, 0f, 31.61f), new Vector3(20.65f, 0f, 31.44f)
        };
        for (int i = 0; i < wallSide.Length; i++)
        {
            Vector3 edge = wallSide[i] + new Vector3(Between(random, -.16f, .16f), 0f, Between(random, -.08f, .08f));
            choices[(i + random.Next(3)) % choices.Length].Place(details, "铺前器物", edge,
                Between(random, .27f, .55f), Between(random, -175f, 175f), Between(random, .81f, 1.04f));
        }

        vase.Place(details, "西市摊头花器", new Vector3(-18.88f, .825f, 27.23f), .31f, 38f, .90f);
        wicker.Place(details, "戏台廊下的带盖编筐", new Vector3(14.08f, 0f, 6.07f), .37f, 42f, .86f);
        screen.Place(details, "戏台描金屏风", new Vector3(7.84f, .72f, 11.61f), 1.56f, 166f, .97f, 0);
        screen.Place(details, "北街雕花屏板", new Vector3(-18.74f, 0f, 26.58f), 1.42f, 163f, .90f, 1);
    }

    private static void ScatterByTheWater(Transform details)
    {
        var grass = new Prop("Grass", new Color32(174, 188, 145, 255), .19f, true, true);
        var rock = new Prop("Rock", new Color32(163, 168, 150, 255), .30f, true);
        var random = new System.Random(15147);
        for (int site = 0; site < 23; site++)
        {
            float x = -28.5f + site * 2.58f + Between(random, -.80f, .80f);
            if (Mathf.Abs(x) < 3.3f)
                continue;
            float bank = site % 2 == 0 ? -3.96f : -9.94f;
            for (int i = 0; i < 3; i++)
            {
                Vector3 edge = new Vector3(x + Between(random, -.40f, .40f), -.024f,
                    bank + Between(random, -.28f, .28f));
                grass.Place(details, "汀岸草丛", edge, Between(random, .13f, .34f),
                    Between(random, 0f, 360f), Between(random, .75f, 1.04f), random.Next(96), false);
            }
            if (site % 3 != 1)
                rock.Place(details, "河岸苔石", new Vector3(x + .51f, -.026f, bank), Between(random, .11f, .37f),
                    Between(random, 0f, 360f), Between(random, .79f, 1.01f), random.Next(96));
        }

        var verges = new[]
        {
            new Vector3(-8.5f, 0f, -1.6f), new Vector3(-13.35f, 0f, 3.00f),
            new Vector3(-13.84f, 0f, 8.23f), new Vector3(13.95f, 0f, 1.71f),
            new Vector3(14.88f, 0f, 7.94f), new Vector3(3.33f, 0f, 20.75f),
            new Vector3(7.24f, 0f, 23.44f), new Vector3(3.12f, 0f, 25.15f),
            new Vector3(9.6f, 0f, 25.28f), new Vector3(-21.22f, 0f, 26.13f),
            new Vector3(-14.04f, 0f, 25.67f), new Vector3(-7.35f, 0f, 26.17f),
            new Vector3(16.92f, 0f, 25.82f), new Vector3(23.72f, 0f, 27.16f)
        };
        foreach (Vector3 verge in verges)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector3 floor = verge + new Vector3(Between(random, -.44f, .44f), -.021f, Between(random, -.21f, .21f));
                grass.Place(details, "巷边杂草", floor, Between(random, .13f, .33f), Between(random, 0f, 360f),
                    Between(random, .73f, 1.02f), random.Next(96), false);
            }

            if (random.Next(4) != 0)
                rock.Place(details, "巷边碎石", verge + new Vector3(-.40f, -.028f, .16f),
                    Between(random, .079f, .25f), Between(random, 0f, 360f), Between(random, .76f, 1f), random.Next(96));
        }

        var denseBanks = new[]
        {
            new Vector3(-15.4f, 0f, -3.90f), new Vector3(-11.7f, 0f, -3.92f),
            new Vector3(-8.2f, 0f, -3.95f), new Vector3(7.4f, 0f, -3.92f),
            new Vector3(14.1f, 0f, -3.79f), new Vector3(20.9f, 0f, -3.84f),
            new Vector3(-12.8f, 0f, -10.02f), new Vector3(-6.65f, 0f, -10.06f),
            new Vector3(5.65f, 0f, -10.21f), new Vector3(10.55f, 0f, -10.00f)
        };
        foreach (Vector3 bank in denseBanks)
            PlaceBankPatch(details, grass, rock, random, bank, .87f, .22f, .52f);

        var shopCorners = new[]
        {
            new Vector3(3.26f, 0f, 21.25f), new Vector3(7.72f, 0f, 23.38f),
            new Vector3(4.29f, 0f, 31.48f), new Vector3(11.66f, 0f, 32.74f),
            new Vector3(11.75f, 0f, 30.88f)
        };
        foreach (Vector3 corner in shopCorners)
            PlaceBankPatch(details, grass, rock, random, corner, .24f, .36f, .39f);
    }

    private static void PlaceBankPatch(Transform parent, Prop grass, Prop rock, System.Random random,
        Vector3 anchor, float spreadX, float spreadZ, float height)
    {
        rock.Place(parent, "河岸苔石", anchor + new Vector3(spreadX * .62f, -.048f, .067f),
            height * Between(random, .47f, .82f), Between(random, 0, 360), Between(random, .79f, .96f), random.Next(96));
        for (int i = 0; i < 5; i++)
        {
            Vector3 point = anchor + new Vector3(Between(random, -spreadX, spreadX), -.022f,
                Between(random, -spreadZ, spreadZ));
            grass.Place(parent, "汀岸草丛", point, height * Between(random, .45f, 1.05f),
                Between(random, 0f, 360f), Between(random, .77f, 1.04f), random.Next(96), false);
        }
    }

    private static float Between(System.Random random, float minimum, float maximum)
    {
        return minimum + (maximum - minimum) * (float)random.NextDouble();
    }

}
