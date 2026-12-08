using UnityEngine;

public static partial class VillageGeometry
{
    private sealed partial class Builder
    {
        private void ProtectFootprint(float x, float z, float width, float depth, float top, float yaw = 0f)
        {
            VillageTreeClearance.ProtectBuilding(root.TransformPoint(new Vector3(x, 0f, z)),
                new Vector2(width, depth), root.eulerAngles.y + yaw, top);
        }

        private void ProtectPassage(Vector2 from, Vector2 to, float halfWidth)
        {
            VillageTreeClearance.ProtectRoute(root.TransformPoint(OnStreet(from, 0f)),
                root.TransformPoint(OnStreet(to, 0f)), halfWidth);
        }

        private void ProtectDoorway(float x, float front, float halfWidth, float reach)
        {
            ProtectPassage(new Vector2(x, front), new Vector2(x, front - reach), halfWidth);
        }

        private void ProtectAccessPath(float halfWidth, params Vector2[] points)
        {
            for (int i = 1; i < points.Length; i++)
                ProtectPassage(points[i - 1], points[i], halfWidth);
        }
    }
}
