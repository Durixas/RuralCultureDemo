using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class RuralCultureDemo
{
    private Material villageSky;
    private Material rainMaterial;
    private Mesh rainMesh;
    private Material plaqueTextMaterial;

    private void SetOutdoorLighting()
    {
        var sun = new GameObject("雨天空光").AddComponent<Light>();
        sun.transform.SetParent(transform);
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(33f, -58f, 0f);
        sun.intensity = .57f;
        sun.color = new Color32(208, 223, 231, 255);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = .58f;
        sun.shadowBias = .035f;
        sun.shadowNormalBias = .3f;
        RenderSettings.sun = sun;

        Texture2D skyTexture = Resources.Load<Texture2D>("RuralRealism/Weather/Sky");
        if (skyTexture != null)
        {
            villageSky = new Material(Shader.Find("Skybox/Panoramic")) { name = "实拍阴云" };
            villageSky.SetTexture("_MainTex", skyTexture);
            villageSky.SetFloat("_Exposure", .66f);
            villageSky.SetColor("_Tint", new Color32(117, 130, 132, 255));
        }
        else
        {
            villageSky = new Material(Shader.Find("Skybox/Procedural")) { name = "阴云天空" };
            villageSky.SetFloat("_SunDisk", 0f);
            villageSky.SetFloat("_Exposure", .65f);
            villageSky.SetFloat("_AtmosphereThickness", .86f);
            villageSky.SetColor("_SkyTint", new Color32(137, 154, 162, 255));
            villageSky.SetColor("_GroundColor", new Color32(104, 118, 121, 255));
        }

        RenderSettings.skybox = villageSky;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color32(153, 171, 181, 255);
        RenderSettings.ambientEquatorColor = new Color32(112, 128, 133, 255);
        RenderSettings.ambientGroundColor = new Color32(78, 87, 87, 255);
        RenderSettings.reflectionIntensity = .83f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .023f;
        RenderSettings.fogColor = new Color32(112, 130, 133, 255);

        AddLanternGlow(new Vector3(-5.34f, 3.25f, 9.00f), 1.8f);
        AddLanternGlow(new Vector3(7.3f, 3.17f, 7.00f), 1.75f);
        AddLanternGlow(VillageGeometry.TeaPoint(new Vector3(1.7f, 2.68f, -.29f)), 2.1f);

        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            return;

        QualitySettings.realtimeReflectionProbes = true;
        var reflection = new GameObject("水岸环境反射").AddComponent<ReflectionProbe>();
        reflection.transform.SetParent(transform);
        reflection.transform.position = new Vector3(0f, 2.5f, -7f);
        reflection.mode = ReflectionProbeMode.Realtime;
        reflection.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
        reflection.timeSlicingMode = ReflectionProbeTimeSlicingMode.IndividualFaces;
        reflection.clearFlags = ReflectionProbeClearFlags.Skybox;
        reflection.resolution = 128;
        reflection.center = new Vector3(0f, 3f, 14f);
        reflection.size = new Vector3(78f, 30f, 92f);
        reflection.nearClipPlane = .3f;
        reflection.farClipPlane = 140f;
        reflection.cullingMask &= ~(1 << 31);
        reflection.RenderProbe();
        CreateDrizzle();
    }

    private void AddLanternGlow(Vector3 position, float intensity)
    {
        var lantern = new GameObject("灯笼暖光").AddComponent<Light>();
        lantern.transform.SetParent(transform, false);
        lantern.transform.localPosition = position;
        lantern.type = LightType.Point;
        lantern.range = 5.4f;
        lantern.color = new Color32(255, 165, 91, 255);
        lantern.intensity = intensity;
        lantern.shadows = LightShadows.None;
    }

    private void CreateDrizzle()
    {
        Shader shader = Resources.Load<Shader>("RuralRealism/Weather/Drizzle");
        if (shader == null)
            return;

        const int drops = 480;
        var seeds = new Vector3[drops * 4];
        var corners = new Vector2[drops * 4];
        var triangles = new int[drops * 6];
        var random = new System.Random(1419);

        for (int drop = 0; drop < drops; drop++)
        {
            var seed = new Vector3((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble());
            int first = drop * 4;
            for (int i = 0; i < 4; i++)
                seeds[first + i] = seed;

            corners[first] = new Vector2(0f, 0f);
            corners[first + 1] = new Vector2(1f, 0f);
            corners[first + 2] = new Vector2(1f, 1f);
            corners[first + 3] = new Vector2(0f, 1f);

            int index = drop * 6;
            triangles[index] = first;
            triangles[index + 1] = first + 1;
            triangles[index + 2] = first + 2;
            triangles[index + 3] = first;
            triangles[index + 4] = first + 2;
            triangles[index + 5] = first + 3;
        }

        rainMesh = new Mesh { name = "细雨雨线", vertices = seeds, uv = corners, triangles = triangles };
        rainMesh.bounds = new Bounds(new Vector3(0f, 0f, 16f), new Vector3(29f, 21f, 31f));
        rainMesh.UploadMeshData(true);

        var drizzle = new GameObject("街巷细雨");
        drizzle.layer = 31;
        drizzle.transform.SetParent(sceneCamera.transform, false);
        drizzle.AddComponent<MeshFilter>().sharedMesh = rainMesh;
        MeshRenderer rainRenderer = drizzle.AddComponent<MeshRenderer>();
        rainRenderer.shadowCastingMode = ShadowCastingMode.Off;
        rainRenderer.receiveShadows = false;
        rainMaterial = new Material(shader);
        rainRenderer.sharedMaterial = rainMaterial;
    }

    private void ReleaseOutdoorLighting()
    {
        if (villageSky != null)
        {
            if (RenderSettings.skybox == villageSky)
                RenderSettings.skybox = null;
            Destroy(villageSky);
        }
        if (rainMaterial != null)
            Destroy(rainMaterial);
        if (rainMesh != null)
            Destroy(rainMesh);
        if (plaqueTextMaterial != null)
        {
            Font.textureRebuilt -= UpdatePlaqueAtlas;
            Destroy(plaqueTextMaterial);
        }
    }

    private void CreateVillageSigns(Transform village)
    {
        if (brushFont == null)
            return;

        Shader shader = Resources.Load<Shader>("RuralTypography/VillagePlaqueText");
        if (shader == null)
            return;

        plaqueTextMaterial = new Material(shader) { name = "场景牌匾字" };
        Font.textureRebuilt += UpdatePlaqueAtlas;
        UpdatePlaqueAtlas(brushFont);

        AddPlaqueText(village, "溪桥宗祠", new Vector3(-9f, 3.31f, 9.365f));
        AddPlaqueText(village, "溪桥戏台", new Vector3(10f, 3.23f, 7.125f));
        bool completeTeaHouse = village.Find("茶铺檐廊/外部构件·完整茶铺") != null;
        var teaLabel = completeTeaHouse ? new Vector3(0f, 2.94f, -1.541f) : new Vector3(0f, 3.04f, -.176f);
        AddPlaqueText(village, "北街茶铺", VillageGeometry.TeaPoint(teaLabel), VillageGeometry.TeaYaw);
        AddPlaqueText(village, "石井院", new Vector3(0f, 2.78f, 56.215f));
        AddPlaqueText(village, "水碓坊", VillageGeometry.MillPlaque);
        AddPlaqueText(village, "晒谷场", new Vector3(1.28f, 3.08f, 89.235f));
        AddPlaqueText(village, "竹编作坊", VillageGeometry.BambooPlaque);
    }

    private void UpdatePlaqueAtlas(Font font)
    {
        if (font == brushFont)
            plaqueTextMaterial.mainTexture = font.material.mainTexture;
    }

    private void AddPlaqueText(Transform village, string title, Vector3 position, float yaw = 0f)
    {
        brushFont.RequestCharactersInTexture(title, 96);
        var sign = new GameObject(title).AddComponent<TextMesh>();
        sign.transform.SetParent(village, false);
        sign.transform.localPosition = position;
        sign.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        sign.anchor = TextAnchor.MiddleCenter;
        sign.alignment = TextAlignment.Center;
        sign.font = brushFont;
        sign.fontSize = 96;
        sign.characterSize = .1f;
        sign.color = new Color32(214, 180, 113, 255);
        sign.text = title;

        MeshRenderer face = sign.GetComponent<MeshRenderer>();
        face.sharedMaterial = plaqueTextMaterial;
        face.shadowCastingMode = ShadowCastingMode.Off;
        face.receiveShadows = false;
        Vector3 size = face.localBounds.size;
        float scale = Mathf.Min(1.90f / Mathf.Max(.01f, size.x), .21f / Mathf.Max(.01f, size.y));
        sign.transform.localScale = Vector3.one * scale;
    }
}
