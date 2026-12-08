using System.Collections.Generic;
using UnityEngine;

public static partial class VillageFoliage
{
    private const string FernPath = "RuralProps/Fern/";
    private const string CanopyPath = "RuralProps/Canopy/";
    private static Material canopyMaterial;

    private static readonly Rect[] LeafRegions =
    {
        AtlasRect(130, 98, 104, 235), AtlasRect(536, 73, 96, 267),
        AtlasRect(438, 402, 115, 247), AtlasRect(619, 392, 95, 211),
        AtlasRect(236, 652, 107, 291), AtlasRect(381, 712, 113, 242),
        AtlasRect(559, 697, 97, 213)
    };

    // The centers stay outside the walkable stone paths and the bridge entrances.
    private static readonly Vector2[] FernSites =
    {
        new Vector2(-25.1f, -4.13f), new Vector2(-21.4f, -4.23f), new Vector2(-18f, -4.14f),
        new Vector2(-15.3f, -4.15f), new Vector2(-10.9f, -4.18f), new Vector2(-8.2f, -4.26f),
        new Vector2(-5.1f, -4.15f), new Vector2(-2.75f, -4.13f), new Vector2(2.72f, -4.12f),
        new Vector2(5.55f, -4.24f), new Vector2(9.3f, -4.24f), new Vector2(13.4f, -4.13f),
        new Vector2(17.1f, -4.18f), new Vector2(20.5f, -4.15f), new Vector2(25f, -4.17f),
        new Vector2(-22.7f, -10.7f), new Vector2(-16.4f, -10.1f), new Vector2(-12.7f, -10.1f),
        new Vector2(-7.1f, -9.9f), new Vector2(-3.1f, -9.98f), new Vector2(3.28f, -10.1f),
        new Vector2(8.1f, -10.17f), new Vector2(14f, -10.2f), new Vector2(20.1f, -10f),
        new Vector2(26f, -10.1f), new Vector2(-14.8f, 8.7f), new Vector2(-14.8f, 10.8f),
        new Vector2(-3.21f, 9.5f), new Vector2(-3.15f, 12.05f), new Vector2(4.7f, 7.7f),
        new Vector2(15.1f, 9.1f), new Vector2(15.4f, 11.3f), new Vector2(-20.5f, 2f),
        new Vector2(16.4f, -0.7f), new Vector2(-13.1f, -14.85f), new Vector2(14.58f, -16.2f)
    };

    private static readonly Vector3[] OldTownWillows =
    {
        new Vector3(-23.4f, -2.75f, 11.3f), new Vector3(10.9f, -2.4f, 9.5f),
        new Vector3(20.3f, -11.95f, 10.9f), new Vector3(-15.7f, -11.45f, 9.3f),
        new Vector3(-28.2f, 15.3f, 12.4f), new Vector3(27.9f, 14.17f, 11.2f)
    };

    private static readonly Vector2[] OldTownGroveSites =
    {
        new Vector2(-26.6f, 1.3f), new Vector2(-30.2f, 5.8f), new Vector2(-27.3f, 10.6f),
        new Vector2(26.7f, 2.36f), new Vector2(29.1f, 7.04f), new Vector2(27.4f, 9.6f),
        new Vector2(30.1f, -18.2f), new Vector2(-28.8f, -17.6f), new Vector2(30.4f, 19.4f),
        new Vector2(-30.3f, 20.1f), new Vector2(-31.7f, -13.4f), new Vector2(31.9f, -2.6f)
    };

    public static int Build(Transform root)
    {
        BuildGroves(root);

        GameObject model = Resources.Load<GameObject>(FernPath + "Fern");
        Texture2D albedo = Resources.Load<Texture2D>(FernPath + "FernAlbedo");
        Shader shader = Resources.Load<Shader>(FernPath + "FernFoliage");
        if (model == null || albedo == null || shader == null)
        {
            Debug.LogWarning("Fern model, atlas or shader could not be loaded.");
            return 0;
        }

        MeshFilter[] variants = model.GetComponentsInChildren<MeshFilter>(true);
        if (variants.Length == 0)
        {
            Debug.LogWarning("No fern meshes were found in the imported model.");
            return 0;
        }

        var material = new Material(shader)
        {
            name = "林下蕨类",
            mainTexture = albedo,
            color = new Color(.86f, .90f, .82f),
            enableInstancing = true
        };
        Texture2D normal = Resources.Load<Texture2D>(FernPath + "FernNormal");
        if (normal != null)
            material.SetTexture("_BumpMap", normal);

        var parent = new GameObject("野生蕨类");
        parent.transform.SetParent(root, false);
        var random = new System.Random(9642);
        int count = 0;

        for (int index = 0; index < FernSites.Length; index++)
        {
            MeshFilter variant = variants[random.Next(variants.Length)];
            Mesh mesh = variant.sharedMesh;
            if (mesh == null)
                continue;

            // Remove the original display-grid translation and preserve the imported axes and scale.
            Vector3 originalScale = variant.transform.lossyScale;
            Quaternion orientation = variant.transform.rotation;
            Bounds extents = OrientedBounds(mesh.bounds, orientation, originalScale);
            if (extents.size.y <= .001f)
                continue;

            float desiredHeight = Mathf.Lerp(.27f, .55f, (float)random.NextDouble());
            float scale = desiredHeight / extents.size.y;
            Quaternion yaw = Quaternion.Euler(0, (float)random.NextDouble() * 360f, 0);
            Vector2 site = FernSites[index];
            var ground = new Vector3(site.x, .003f, site.y);
            var origin = new Vector3(extents.center.x, extents.min.y, extents.center.z);

            var fern = new GameObject("蕨丛 " + (index + 1));
            fern.transform.SetParent(parent.transform, false);
            fern.transform.localPosition = ground - yaw * (origin * scale);
            fern.transform.localRotation = yaw * orientation;
            fern.transform.localScale = originalScale * scale;
            fern.AddComponent<MeshFilter>().sharedMesh = mesh;
            fern.AddComponent<MeshRenderer>().sharedMaterial = material;
            count++;
        }

        return count;
    }

    private static void BuildGroves(Transform root)
    {
        var riverside = new GameObject("老镇河岸柳树").transform;
        riverside.SetParent(root, false);
        var margins = new GameObject("外缘林带").transform;
        margins.SetParent(root, false);

        int willowCount = 0;
        int otherTreeCount = 0;
        for (int index = 0; index < OldTownWillows.Length; index++)
        {
            Vector3 site = OldTownWillows[index];
            var ground = new Vector3(site.x, 0, site.y);
            if (!VillageTreeLibrary.TryPlaceWillow(riverside, ground, site.z, 6229 + index))
                continue;

            willowCount++;
            var trunk = new GameObject("柳树树干碰撞体");
            trunk.transform.SetParent(riverside, false);
            trunk.transform.position = ground;
            var collider = trunk.AddComponent<CapsuleCollider>();
            collider.center = Vector3.up * 1.35f;
            collider.height = 2.7f;
            collider.radius = site.z * .043f;
            VillageTreeClearance.AttachCollision(ground, trunk.transform);
        }

        var random = new System.Random(7183);
        foreach (Vector2 site in OldTownGroveSites)
        {
            if (VillageTreeLibrary.TryPlace(margins, new Vector3(site.x, 0f, site.y),
                Range(random, 6.2f, 9f), random.Next(), false))
                otherTreeCount++;
        }

        for (int side = -1; side <= 1; side += 2)
        {
            for (int index = 0; index < 11; index++)
            {
                float z = 46f + index * 5.95f + Range(random, -1.3f, 1.3f);
                if (side == -1 && z > 64f && z < 72f)
                    continue;

                var ground = new Vector3(side * Range(random, 28.4f, 31.3f), 0f, z);
                if (side == 1 && index == 8)
                    ground = new Vector3(32.3f, 0f, 95.2f); // Leave room for the east granary eaves.
                if ((side == -1 && index == 5) || (side == 1 && index == 8))
                {
                    if (VillageTreeLibrary.TryPlaceWillow(margins, ground, Range(random, 9.8f, 11.9f), random.Next(), false))
                        willowCount++;
                }
                else if (VillageTreeLibrary.TryPlace(margins, ground, Range(random, 6.4f, 9.5f), random.Next(), false))
                {
                    otherTreeCount++;
                }
            }
        }

        Debug.Log($"RURAL_EXTRA_GROVES_READY: {willowCount + otherTreeCount} additional trees, {willowCount} weeping willows.");
    }

    public static bool TryBuildTreeCrown(Transform root, Vector3 origin, float height, float radius, int seed)
    {
        if (canopyMaterial == null)
        {
            Texture2D atlas = Resources.Load<Texture2D>(CanopyPath + "CanopyAlbedo");
            Shader shader = Resources.Load<Shader>(CanopyPath + "CanopyFoliage");
            if (atlas == null || shader == null || !shader.isSupported)
                return false;

            canopyMaterial = new Material(shader) { name = "实拍阔叶", mainTexture = atlas };
        }

        const int boughCount = 9;
        int leavesPerBough = Mathf.Clamp(Mathf.RoundToInt(height * 27f), 64, 119);
        int leafCount = boughCount * leavesPerBough;
        var vertices = new List<Vector3>(leafCount * 4);
        var colors = new List<Color32>(leafCount * 4);
        var uvs = new List<Vector2>(leafCount * 4);
        var indices = new List<int>(leafCount * 6);
        var random = new System.Random(seed);
        float rotation = Range(random, 0f, Mathf.PI * 2f);

        // Arrange small leaf cards into irregular boughs and leave openings between them.
        for (int bough = 0; bough < boughCount; bough++)
        {
            bool upper = bough >= 6;
            float angle = rotation + bough * 2.399963f + Range(random, -.22f, .22f);
            Vector3 radial = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            float reach = radius * (upper ? Range(random, .08f, .38f) : Range(random, .49f, .69f));
            float level = height * (upper ? Range(random, .83f, .90f) : Range(random, .64f, .81f));
            Vector3 center = radial * reach + Vector3.up * level;
            float width = radius * Range(random, .40f, .47f);
            float thickness = height * (upper ? .105f : .137f);

            for (int leaf = 0; leaf < leavesPerBough; leaf++)
            {
                Vector3 offset = PointInUnitSphere(random);
                Vector3 position = center + Vector3.Scale(offset, new Vector3(width, thickness, width));
                float heading = Range(random, 0f, Mathf.PI * 2f);
                Vector3 along = new Vector3(Mathf.Cos(heading), Range(random, -.83f, .83f), Mathf.Sin(heading)).normalized;
                Vector3 across = Quaternion.AngleAxis(Range(random, -70f, 70f), along) * Vector3.Cross(Vector3.up, along).normalized;
                Rect region = LeafRegions[random.Next(LeafRegions.Length)];
                float length = Mathf.Clamp(height * Range(random, .063f, .106f), .17f, .43f);
                Vector3 stem = along * (length * .5f);
                Vector3 edge = across * (length * region.width / region.height * .5f);
                float sunlight = Mathf.Lerp(.73f, 1f, Mathf.Clamp01(position.y / height));
                byte tint = (byte)Mathf.Clamp(255f * sunlight * Range(random, .75f, 1.06f), 0f, 255f);
                int first = vertices.Count;

                vertices.Add(position - stem - edge);
                vertices.Add(position - stem + edge);
                vertices.Add(position + stem + edge);
                vertices.Add(position + stem - edge);
                uvs.Add(new Vector2(region.xMin, region.yMin));
                uvs.Add(new Vector2(region.xMax, region.yMin));
                uvs.Add(new Vector2(region.xMax, region.yMax));
                uvs.Add(new Vector2(region.xMin, region.yMax));
                for (int corner = 0; corner < 4; corner++)
                    colors.Add(new Color32(tint, tint, tint, 255));
                indices.Add(first);
                indices.Add(first + 1);
                indices.Add(first + 2);
                indices.Add(first);
                indices.Add(first + 2);
                indices.Add(first + 3);
            }
        }

        var mesh = new Mesh { name = "阔叶树冠" };
        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(indices, 0);
        mesh.RecalculateNormals();
        mesh.UploadMeshData(true);
        var crown = new GameObject("阔叶树冠");
        crown.transform.SetParent(root, false);
        crown.transform.localPosition = origin;
        crown.AddComponent<MeshFilter>().sharedMesh = mesh;
        crown.AddComponent<MeshRenderer>().sharedMaterial = canopyMaterial;
        return true;
    }

    private static Rect AtlasRect(int left, int top, int width, int height)
    {
        const float size = 1024f;
        return new Rect(left / size, 1f - (top + height) / size, width / size, height / size);
    }

    private static float Range(System.Random random, float low, float high)
    {
        return Mathf.Lerp(low, high, (float)random.NextDouble());
    }

    private static Vector3 PointInUnitSphere(System.Random random)
    {
        Vector3 point;
        do
        {
            point = new Vector3(Range(random, -1f, 1f), Range(random, -1f, 1f), Range(random, -1f, 1f));
        } while (point.sqrMagnitude > 1f);
        return point;
    }

    private static Bounds OrientedBounds(Bounds mesh, Quaternion orientation, Vector3 scale)
    {
        Matrix4x4 transform = Matrix4x4.TRS(Vector3.zero, orientation, scale);
        var bounds = new Bounds(transform.MultiplyPoint3x4(mesh.min), Vector3.zero);
        for (int corner = 1; corner < 8; corner++)
        {
            Vector3 point = new Vector3(
                (corner & 1) == 0 ? mesh.min.x : mesh.max.x,
                (corner & 2) == 0 ? mesh.min.y : mesh.max.y,
                (corner & 4) == 0 ? mesh.min.z : mesh.max.z);
            bounds.Encapsulate(transform.MultiplyPoint3x4(point));
        }
        return bounds;
    }
}
