using System.Collections.Generic;
using UnityEngine;

internal sealed class VillageFooting : MonoBehaviour
{
    internal enum Surface { Stone, Earth, Wood }

    private readonly List<Rect> stonePaths = new List<Rect>();
    private readonly List<(Vector2[] Points, float HalfWidthSquared)> curvedPaths =
        new List<(Vector2[], float)>();

    internal void AddStonePath(float x, float z, float width, float length)
    {
        stonePaths.Add(new Rect(x - width * .5f, z - length * .5f, width, length));
    }

    internal void AddStonePath(Vector2[] points, float width)
    {
        curvedPaths.Add((points, width * width * .25f));
    }

    internal Surface At(Vector3 feet)
    {
        if (Physics.Raycast(feet + Vector3.up * .35f, Vector3.down, out RaycastHit hit, .75f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            string floor = hit.collider.name;
            if (floor.Contains("戏台基座"))
                return Surface.Wood;
            if (floor.Contains("石") || floor.Contains("台阶") || floor.Contains("祠堂基座"))
                return Surface.Stone;
        }

        var point = new Vector2(feet.x, feet.z);
        foreach (Rect path in stonePaths)
        {
            if (path.Contains(point))
                return Surface.Stone;
        }

        foreach ((Vector2[] points, float halfWidthSquared) in curvedPaths)
        {
            for (int i = 1; i < points.Length; i++)
            {
                Vector2 run = points[i] - points[i - 1];
                float along = Mathf.Clamp01(Vector2.Dot(point - points[i - 1], run) / run.sqrMagnitude);
                if ((point - points[i - 1] - run * along).sqrMagnitude < halfWidthSquared)
                    return Surface.Stone;
            }
        }

        return Surface.Earth;
    }
}
