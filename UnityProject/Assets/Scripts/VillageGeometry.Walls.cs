using UnityEngine;

public static partial class VillageGeometry
{
    private sealed partial class Builder
    {
        private const float WallBaseHeight = .715f;
        private const float WallGround = -.018f;
        private const float WallBaseHalfWidth = .305f;
        private const float WallBodyHalfWidth = .25f;
        private const float WallCopingHalfWidth = .40f;
        private const float WallCopingBottom = -.04f;
        private const float WallCopingTop = .13f;
        private const float WallCopingOverhang = .075f;

        private void BoundaryWall(string label, float x, float z, float length, float height)
        {
            WallRun(label, new[] { new Vector2(x - length * .5f, z), new Vector2(x + length * .5f, z) },
                new[] { height });
        }

        private void WallRun(string label, Vector2[] path, float[] spans, float endOverlap = 0f)
        {
            var wall = new Builder(Child(label).transform, materials, sharedMaterials);
            wall.BuildWallRun(path, spans, endOverlap);
            wall.FlushMeshes();
        }

        private void BuildWallRun(Vector2[] path, float[] heights, float endOverlap)
        {
            int count = heights.Length;
            var directions = new Vector2[count];
            for (int i = 0; i < count; i++)
                directions[i] = (path[i + 1] - path[i]).normalized;

            var sections = new WallSection[count + 1];
            sections[0] = new WallSection(path[0] - directions[0] * endOverlap, WallSide(directions[0]), heights[0]);
            sections[count] = new WallSection(path[count] + directions[count - 1] * endOverlap,
                WallSide(directions[count - 1]), heights[count - 1]);
            for (int i = 1; i < count; i++)
            {
                Vector2 previous = directions[i - 1];
                Vector2 next = directions[i];
                // Both spans use the same offset line intersection on each side of the corner.
                Vector2 miter = (WallSide(previous) + WallSide(next)) / (1f + Vector2.Dot(previous, next));
                sections[i] = new WallSection(path[i], miter, (heights[i - 1] + heights[i]) * .5f);
            }

            Surface baseStone = Paint(StoneDark);
            Surface plaster = Paint(Plaster);
            Surface coping = Paint(RoofRidge);
            Vector2 ground = Vector2.one * WallGround;
            Vector2 ledge = Vector2.one * WallBaseHeight;
            for (int i = 0; i < count; i++)
            {
                WallSection from = sections[i];
                WallSection to = sections[i + 1];
                Vector2 normal = WallSide(directions[i]);
                Vector2 top = new Vector2(from.Height, to.Height);
                Vector2 bodyTop = top + Vector2.one * WallCopingBottom;

                WallSides(baseStone, from, to, normal, WallBaseHalfWidth, ground, ledge);
                WallShelf(baseStone, from, to, -WallBaseHalfWidth, WallBaseHalfWidth, ground, Vector3.down);
                WallLedges(baseStone, from, to, WallBodyHalfWidth, WallBaseHalfWidth, ledge, Vector3.up);
                WallSides(plaster, from, to, normal, WallBodyHalfWidth, ledge, bodyTop);
                WallCoping(coping, from, to, normal);
                WallLedges(coping, from, to, WallBodyHalfWidth, WallCopingHalfWidth, bodyTop, Vector3.down);

                WallCollisionAndPiers(path[i], path[i + 1], directions[i], heights[i], from, to, endOverlap);
            }

            WallEnd(sections[0], -directions[0], true, baseStone, plaster, coping);
            WallEnd(sections[count], directions[count - 1], false, baseStone, plaster, coping);
        }

        private void WallCollisionAndPiers(Vector2 start, Vector2 end, Vector2 direction, float height,
            WallSection from, WallSection to, float overlap)
        {
            float length = Vector2.Distance(start, end);
            Vector2 center = (start + end) * .5f;
            float yaw = -Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            ProtectFootprint(center.x, center.y, length + 2f * (overlap + WallCopingOverhang),
                WallCopingHalfWidth * 2f, Mathf.Max(from.Height, to.Height) + WallCopingTop, yaw);
            GameObject collision = Child("北街·围墙");
            collision.transform.SetLocalPositionAndRotation(new Vector3(center.x, height * .5f, center.y), rotation);
            collision.AddComponent<BoxCollider>().size = new Vector3(length + 2f * overlap, height, 2f * WallBodyHalfWidth);

            int piers = Mathf.FloorToInt((length + 2f * overlap) / 3.3f);
            Vector2 side = WallSide(direction);
            for (int i = 0; i < piers; i++)
            {
                float distance = 1.65f + i * 3.3f - overlap;
                Vector2 pier = start + direction * distance;
                float pierTop = Mathf.Lerp(from.Height, to.Height, distance / length) + WallCopingBottom - .012f;
                const float inner = WallBodyHalfWidth - .012f;
                const float outer = .365f;
                const float bottom = -.025f;
                var size = new Vector3(.24f, pierTop - bottom, outer - inner);
                Vector2 offset = side * ((inner + outer) * .5f);
                Box(new Vector3(pier.x + offset.x, (bottom + pierTop) * .5f, pier.y + offset.y), size, Stone, rotation);
                Box(new Vector3(pier.x - offset.x, (bottom + pierTop) * .5f, pier.y - offset.y), size, Stone, rotation);
            }
        }

        private static Vector2 WallSide(Vector2 direction)
        {
            return new Vector2(-direction.y, direction.x);
        }

        private static void WallSides(Surface surface, WallSection from, WallSection to, Vector2 normal,
            float halfWidth, Vector2 bottom, Vector2 top)
        {
            var outward = new Vector3(normal.x, 0f, normal.y);
            surface.Quad(from.Point(halfWidth, bottom.x), to.Point(halfWidth, bottom.y),
                to.Point(halfWidth, top.y), from.Point(halfWidth, top.x), outward);
            surface.Quad(from.Point(-halfWidth, bottom.x), to.Point(-halfWidth, bottom.y),
                to.Point(-halfWidth, top.y), from.Point(-halfWidth, top.x), -outward);
        }

        private static void WallShelf(Surface surface, WallSection from, WallSection to, float inner, float outer,
            Vector2 height, Vector3 normal)
        {
            surface.Quad(from.Point(inner, height.x), from.Point(outer, height.x),
                to.Point(outer, height.y), to.Point(inner, height.y), normal);
        }

        private static void WallLedges(Surface surface, WallSection from, WallSection to, float inner, float outer,
            Vector2 height, Vector3 normal)
        {
            WallShelf(surface, from, to, inner, outer, height, normal);
            WallShelf(surface, from, to, -inner, -outer, height, normal);
        }

        private static void WallCoping(Surface surface, WallSection from, WallSection to, Vector2 normal)
        {
            Vector2 heights = new Vector2(from.Height, to.Height);
            Vector2 top = heights + Vector2.one * WallCopingTop;
            Vector2 bottom = heights + Vector2.one * WallCopingBottom;
            WallSides(surface, from, to, normal, WallCopingHalfWidth, bottom, top);
            WallShelf(surface, from, to, -WallCopingHalfWidth, WallCopingHalfWidth, top, Vector3.up);
        }

        private static void WallEnd(WallSection section, Vector2 direction, bool start,
            Surface baseStone, Surface plaster, Surface coping)
        {
            var outward = new Vector3(direction.x, 0f, direction.y);
            float bodyTop = section.Height + WallCopingBottom;
            WallCap(baseStone, section, WallBaseHalfWidth, WallGround, WallBaseHeight, outward);
            WallCap(plaster, section, WallBodyHalfWidth, WallBaseHeight, bodyTop, outward);

            WallSection edge = section.Extend(direction * WallCopingOverhang);
            Vector2 normal = WallSide(start ? -direction : direction);
            WallCoping(coping, section, edge, normal);
            WallShelf(coping, section, edge, -WallCopingHalfWidth, WallCopingHalfWidth, Vector2.one * bodyTop, Vector3.down);
            WallCap(coping, edge, WallCopingHalfWidth, bodyTop, section.Height + WallCopingTop, outward);
        }

        private static void WallCap(Surface surface, WallSection section, float halfWidth, float bottom, float top,
            Vector3 normal)
        {
            surface.Quad(section.Point(-halfWidth, bottom), section.Point(halfWidth, bottom),
                section.Point(halfWidth, top), section.Point(-halfWidth, top), normal);
        }

        private readonly struct WallSection
        {
            private readonly Vector2 center;
            private readonly Vector2 offset;
            internal readonly float Height;

            internal WallSection(Vector2 center, Vector2 offset, float height)
            {
                this.center = center;
                this.offset = offset;
                Height = height;
            }

            internal Vector3 Point(float width, float height)
            {
                Vector2 point = center + offset * width;
                return new Vector3(point.x, height, point.y);
            }

            internal WallSection Extend(Vector2 distance)
            {
                return new WallSection(center + distance, offset, Height);
            }
        }
    }
}
