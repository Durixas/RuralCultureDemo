using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class RuralCultureDemo
{
    private const float MapArrowSize = 47f;
    private Vector3 mapPlayerFeet;
    private Vector3 mapPlayerForward;
    private MeshRenderer mapPlayerMarker;

    private void CreateMapPlayerMarker()
    {
        Shader shader = Resources.Load<Shader>("RuralProps/MapPlayerMarker");
        if (shader == null || !shader.isSupported)
            return;

        var marker = new GameObject("沙盘玩家箭头");
        marker.transform.SetParent(transform, false);
        var mesh = new Mesh { name = "脚点与朝向箭头" };
        var points = new[]
        {
            new Vector3(0f, 0f, .50f), new Vector3(.36f, 0f, -.34f),
            new Vector3(0f, 0f, -.135f), new Vector3(-.36f, 0f, -.34f),
            new Vector3(0f, 0f, .365f), new Vector3(.25f, 0f, -.228f),
            new Vector3(0f, 0f, -.082f), new Vector3(-.25f, 0f, -.228f)
        };
        Color32 edge = new Color32(255, 248, 227, 255);
        Color32 inside = new Color32(207, 63, 28, 255);
        mesh.vertices = points;
        mesh.colors32 = new[] { edge, edge, edge, edge, inside, inside, inside, inside };
        mesh.triangles = new[]
        {
            0, 1, 5, 0, 5, 4, 1, 2, 6, 1, 6, 5,
            2, 3, 7, 2, 7, 6, 3, 0, 4, 3, 4, 7, 4, 5, 6, 4, 6, 7
        };
        mesh.UploadMeshData(true);
        marker.AddComponent<MeshFilter>().sharedMesh = mesh;

        mapPlayerMarker = marker.AddComponent<MeshRenderer>();
        mapPlayerMarker.sharedMaterial = new Material(shader) { name = "沙盘箭头描边" };
        mapPlayerMarker.shadowCastingMode = ShadowCastingMode.Off;
        mapPlayerMarker.receiveShadows = false;
        mapPlayerMarker.lightProbeUsage = LightProbeUsage.Off;
        mapPlayerMarker.reflectionProbeUsage = ReflectionProbeUsage.Off;
        mapPlayerMarker.enabled = false;
    }

    private void RememberMapPlayerPose()
    {
        mapPlayerFeet = player.transform.position;
        mapPlayerForward = Vector3.ProjectOnPlane(sceneCamera.transform.forward, Vector3.up).normalized;
    }

    private void UpdateMapPlayerMarker()
    {
        if (mapPlayerMarker == null)
            return;

        mapPlayerMarker.enabled = currentView == View.Map && TryGetVisibleMapPlayer(out _);
        if (mapPlayerMarker.enabled)
        {
            Transform marker = mapPlayerMarker.transform;
            marker.SetPositionAndRotation(mapPlayerFeet, Quaternion.LookRotation(mapPlayerForward, Vector3.up));
            marker.localScale = Vector3.one * (2f * mapZoom * MapArrowSize / CanvasHeight);
        }
    }

    private bool TryGetVisibleMapPlayer(out Vector2 marker)
    {
        marker = default;
        if (!hasWalkPosition || mapPlayerForward.sqrMagnitude < .5f)
            return false;

        Vector3 projected = sceneCamera.WorldToViewportPoint(mapPlayerFeet);
        marker = new Vector2(projected.x * CanvasWidth, (1f - projected.y) * CanvasHeight);
        var bounds = new Rect(marker.x - 32f, marker.y - 26f, 64f, 67f);
        return projected.z > 0f && bounds.xMin >= 10f && bounds.xMax <= CanvasWidth - 10f
            && bounds.yMin > 86f && bounds.yMax < CanvasHeight - 68f && !bounds.Overlaps(MapPanel());
    }

    private void ReleaseMapPlayerMarker()
    {
        if (mapPlayerMarker == null)
            return;

        Destroy(mapPlayerMarker.sharedMaterial);
        Destroy(mapPlayerMarker.GetComponent<MeshFilter>().sharedMesh);
    }
}
