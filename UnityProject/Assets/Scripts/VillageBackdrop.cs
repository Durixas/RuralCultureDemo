using UnityEngine;
using UnityEngine.Rendering;

public static class VillageBackdrop
{
    private const string ResourcePath = "RuralBackdrop/";

    public static void Build(Transform village)
    {
        Shader shader = Resources.Load<Shader>(ResourcePath + "AtmosphericRidge");
        Texture2D panorama = Resources.Load<Texture2D>(ResourcePath + "GuilinPanorama");
        Texture2D foothills = Resources.Load<Texture2D>(ResourcePath + "Guilin");
        Texture2D cliffs = Resources.Load<Texture2D>(ResourcePath + "Zhangjiajie");
        if (shader == null || panorama == null)
            return;

        var landscape = new GameObject("镇外山景").transform;
        landscape.SetParent(village, false);
        landscape.localPosition = new Vector3(0f, 0f, 29f);

        // Overlapping arcs surround the walkable area, while their opacities fade at the joins.
        AddRidge(landscape, shader, panorama, "远山·北岭", -102f, 112f, 145f, -12f, 51f,
            new Vector4(.026f, .14f, .883f, .995f), .55f, .73f, .63f, 2721);
        AddRidge(landscape, shader, panorama, "远山·南岭", 89f, 280f, 137f, -10f, 39f,
            new Vector4(.83f, .10f, .04f, .99f), .58f, .73f, .68f, 2722);

        if (cliffs != null)
            AddRidge(landscape, shader, cliffs, "渐远石壁", -51f, -7f, 135f, -13f, 45f,
                new Vector4(.075f, .225f, .91f, .994f), .61f, .86f, .68f, 2730);

        if (foothills != null)
        {
            AddRidge(landscape, shader, foothills, "近山·西麓", -147f, -47f, 125f, -10f, 23f,
                new Vector4(.06f, .45f, .873f, .94f), .49f, .58f, .63f, 2741);
            AddRidge(landscape, shader, foothills, "近山·东麓", 82f, 162f, 128f, -8f, 20f,
                new Vector4(.92f, .46f, .16f, .94f), .54f, .58f, .58f, 2742);
        }
    }

    private static void AddRidge(Transform landscape, Shader shader, Texture2D photo, string label,
        float start, float end, float radius, float bottom, float top, Vector4 crop,
        float haze, float keyStart, float opacity, int queue)
    {
        int sections = Mathf.CeilToInt((end - start) / 3.0f);
        var points = new Vector3[(sections + 1) * 2];
        var photoUv = new Vector2[points.Length];
        var maskUv = new Vector2[points.Length];
        var faces = new int[sections * 6];

        for (int section = 0; section <= sections; section++)
        {
            float t = section / (float)sections;
            float heading = Mathf.Lerp(start, end, t) * Mathf.Deg2Rad;
            float distance = radius + Mathf.Sin(heading * 3.3f) * 2.1f;
            float x = Mathf.Sin(heading) * distance;
            float z = Mathf.Cos(heading) * distance;
            float slope = Mathf.Sin(heading * 2.2f) * 1.8f;
            int lower = 2 * section;
            points[lower] = new Vector3(x, bottom + slope, z);
            points[lower + 1] = new Vector3(x, top + slope, z);
            float u = Mathf.Lerp(crop.x, crop.z, t);
            photoUv[lower] = new Vector2(u, crop.y);
            photoUv[lower + 1] = new Vector2(u, crop.w);
            maskUv[lower] = new Vector2(t, 0f);
            maskUv[lower + 1] = new Vector2(t, 1f);

            if (section == sections)
                continue;

            int face = section * 6;
            faces[face] = lower;
            faces[face + 1] = lower + 1;
            faces[face + 2] = lower + 2;
            faces[face + 3] = lower + 2;
            faces[face + 4] = lower + 1;
            faces[face + 5] = lower + 3;
        }

        var mesh = new Mesh { name = label, vertices = points, uv = photoUv, uv2 = maskUv, triangles = faces };
        mesh.RecalculateBounds();
        mesh.UploadMeshData(true);

        var material = new Material(shader) { name = label, mainTexture = photo, renderQueue = queue };
        material.SetFloat("_Haze", haze);
        material.SetFloat("_SkyKeyStart", keyStart);
        material.SetFloat("_Opacity", opacity);

        var ridge = new GameObject(label);
        ridge.transform.SetParent(landscape, false);
        ridge.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = ridge.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = LightProbeUsage.Off;
        renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
    }
}
