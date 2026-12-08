using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

public static class VillageTreeLibrary
{
    private const uint Header = 0x46545231;
    private const int MaterialCount = 3;
    private const string AssetPath = "RuralTrees/";
    private static readonly float[] VillageLodHeights = { .19f, .072f, .013f };
    private static readonly float[] WoodlandLodHeights = { .31f, .108f, .014f };

    private static TreeAsset broadleaf;
    private static TreeAsset gnarled;
    private static TreeAsset willow;
    private static bool assetsLoaded;

    private sealed class TreeAsset
    {
        public readonly string Name;
        public readonly Mesh[] Meshes;
        public readonly Material[] Materials;
        public readonly VillageTreeClearance.TreeShape Shape;

        public TreeAsset(string name, Mesh[] meshes, Material[] materials, VillageTreeClearance.TreeShape shape)
        {
            Name = name;
            Meshes = meshes;
            Materials = materials;
            Shape = shape;
        }
    }

    public static bool TryPlace(Transform root, Vector3 ground, float desiredHeight, int seed)
    {
        return TryPlace(root, ground, desiredHeight, seed, true);
    }

    public static bool TryPlace(Transform root, Vector3 ground, float desiredHeight, int seed, bool castShadows)
    {
        EnsureLoaded();
        var random = new System.Random(seed);
        return Place(SelectBroadleaf(ground, random), root, ground, desiredHeight, random, castShadows);
    }

    public static bool TryPlaceWillow(Transform root, Vector3 ground, float desiredHeight, int seed)
    {
        return TryPlaceWillow(root, ground, desiredHeight, seed, true);
    }

    public static bool TryPlaceWillow(Transform root, Vector3 ground, float desiredHeight, int seed, bool castShadows)
    {
        EnsureLoaded();
        return Place(willow, root, ground, desiredHeight, new System.Random(seed), castShadows);
    }

    public static bool TryPlaceWoodlandTree(Transform root, Vector3 ground, float desiredHeight, int seed, bool preferWillow)
    {
        EnsureLoaded();
        var random = new System.Random(seed);
        TreeAsset tree = preferWillow && willow != null ? willow : SelectBroadleaf(ground, random);
        return Place(tree, root, ground, desiredHeight, random, false, WoodlandLodHeights);
    }

    private static TreeAsset SelectBroadleaf(Vector3 ground, System.Random random)
    {
        float waterfrontWeight = ground.z < 0f ? .66f : .38f;
        return random.NextDouble() < waterfrontWeight ? gnarled ?? broadleaf : broadleaf ?? gnarled;
    }

    private static bool Place(TreeAsset asset, Transform root, Vector3 ground, float desiredHeight,
        System.Random random, bool castShadows, float[] lodHeights = null)
    {
        if (asset == null)
            return false;

        var tree = new GameObject(asset.Name);
        tree.transform.SetParent(root, false);
        tree.transform.position = ground;
        tree.transform.localRotation = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f);
        tree.transform.localScale = desiredHeight * new Vector3(
            .84f + .32f * (float)random.NextDouble(),
            .94f + .12f * (float)random.NextDouble(),
            .85f + .31f * (float)random.NextDouble());

        var leafColor = new MaterialPropertyBlock();
        float tint = .87f + .13f * (float)random.NextDouble();
        leafColor.SetColor("_Color", new Color(tint * .91f, tint, tint * .89f));

        var lods = new LOD[3];
        float[] screenHeights = lodHeights ?? VillageLodHeights;
        for (int index = 0; index < lods.Length; index++)
        {
            var level = new GameObject("细节层级 " + index);
            level.transform.SetParent(tree.transform, false);
            level.AddComponent<MeshFilter>().sharedMesh = asset.Meshes[index];
            var renderer = level.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = asset.Materials;
            renderer.SetPropertyBlock(leafColor, MaterialCount - 1);
            renderer.shadowCastingMode = castShadows && index < 2 ? ShadowCastingMode.On : ShadowCastingMode.Off;
            lods[index] = new LOD(screenHeights[index], new Renderer[] { renderer });
        }

        var group = tree.AddComponent<LODGroup>();
        group.SetLODs(lods);
        group.RecalculateBounds();
        VillageTreeClearance.Track(tree.transform, asset.Shape);
        return true;
    }

    private static void EnsureLoaded()
    {
        if (assetsLoaded)
            return;

        assetsLoaded = true;
        Shader canopyShader = Resources.Load<Shader>(AssetPath + "TreeLeaves");
        if (canopyShader != null && canopyShader.isSupported)
        {
            broadleaf = LoadTree("Broadleaf", "林间阔叶树", canopyShader);
            gnarled = LoadTree("Gnarled", "河岸虬枝树", canopyShader);
        }
        else
        {
            Debug.LogWarning("Imported tree canopy shader is unavailable.");
        }

        Shader willowShader = Resources.Load<Shader>(AssetPath + "Willow/Leaves");
        if (willowShader != null && willowShader.isSupported)
            willow = LoadTree("Willow", "河岸垂柳", willowShader, false);
        else
            Debug.LogWarning("Imported willow canopy shader is unavailable.");

        if (broadleaf != null && gnarled != null)
            Debug.Log("RURAL_IMPORTED_TREES_READY: two authored tree models, three geometry LODs each.");
        if (willow != null)
            Debug.Log("RURAL_IMPORTED_WILLOW_READY: complete weeping willow, three authored-geometry LODs.");
    }

    private static TreeAsset LoadTree(string id, string name, Shader canopyShader, bool usesAlphaMask = true)
    {
        string folder = AssetPath + id + "/";
        string woodFolder = usesAlphaMask ? folder : AssetPath + "Broadleaf/";
        string leafFolder = usesAlphaMask ? folder : AssetPath + "Gnarled/";
        TextAsset file = Resources.Load<TextAsset>(folder + "Mesh");
        Texture2D leaves = Resources.Load<Texture2D>(leafFolder + "LeafColor");
        Texture2D mask = usesAlphaMask ? Resources.Load<Texture2D>(leafFolder + "LeafMask") : null;
        if (file == null || leaves == null || (usesAlphaMask && mask == null))
        {
            Debug.LogWarning("Missing imported tree resource: " + id);
            return null;
        }

        var meshes = new Mesh[3];
        var shape = new VillageTreeClearance.TreeShape();
        using (var reader = new BinaryReader(new MemoryStream(file.bytes, false)))
        {
            if (reader.ReadUInt32() != Header || reader.ReadInt32() != meshes.Length)
            {
                Debug.LogWarning("Unsupported imported tree geometry: " + id);
                return null;
            }

            for (int i = 0; i < meshes.Length; i++)
                meshes[i] = ReadMesh(reader, name + " · " + i, shape);
        }

        var leafMaterial = new Material(canopyShader) { name = name + "的叶片", mainTexture = leaves };
        if (usesAlphaMask)
        {
            leafMaterial.SetTexture("_LeafMask", mask);
            leafMaterial.SetFloat("_Cutoff", .32f);
        }
        var materials = new[] { Bark(woodFolder, "Trunk"), Bark(woodFolder, "Branch"), leafMaterial };
        return new TreeAsset(name, meshes, materials, shape);
    }

    private static Material Bark(string folder, string surface)
    {
        var material = new Material(Shader.Find("Standard"))
        {
            name = surface,
            color = new Color(.83f, .85f, .82f),
            mainTexture = Resources.Load<Texture2D>(folder + surface + "Color")
        };
        Texture2D normal = Resources.Load<Texture2D>(folder + surface + "Normal");
        if (normal != null)
        {
            material.SetTexture("_BumpMap", normal);
            material.SetFloat("_BumpScale", .6f);
            material.EnableKeyword("_NORMALMAP");
        }
        material.SetFloat("_Glossiness", .36f);
        return material;
    }

    private static Mesh ReadMesh(BinaryReader reader, string name, VillageTreeClearance.TreeShape shape)
    {
        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var coordinates = new List<Vector2>();
        var sections = new int[MaterialCount][];
        for (int material = 0; material < sections.Length; material++)
        {
            int count = reader.ReadInt32();
            int indexCount = reader.ReadInt32();
            int firstVertex = vertices.Count;
            for (int i = 0; i < count; i++)
            {
                vertices.Add(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));
                normals.Add(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));
                coordinates.Add(new Vector2(reader.ReadSingle(), reader.ReadSingle()));
            }

            var triangles = new int[indexCount];
            for (int i = 0; i < triangles.Length; i++)
                triangles[i] = firstVertex + reader.ReadInt32();
            sections[material] = triangles;
        }

        shape.Include(vertices, sections);
        var mesh = new Mesh { name = name };
        if (vertices.Count > 65535)
            mesh.indexFormat = IndexFormat.UInt32;
        mesh.subMeshCount = sections.Length;
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, coordinates);
        for (int material = 0; material < sections.Length; material++)
            mesh.SetTriangles(sections[material], material, false);
        mesh.RecalculateBounds();
        mesh.RecalculateTangents();
        mesh.UploadMeshData(true);
        return mesh;
    }
}
