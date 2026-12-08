using System;
using System.Collections.Generic;
using UnityEngine;

public static partial class VillageGeometry
{
    internal static readonly Vector2 TeaFront = new Vector2(8f, 33.19f);
    internal const float TeaYaw = -16f;

    internal static Vector3 TeaPoint(Vector3 local)
    {
        return new Vector3(TeaFront.x, 0f, TeaFront.y) + Quaternion.Euler(0f, TeaYaw, 0f) * local;
    }

    private sealed partial class Builder
    {
        private readonly List<PavingArea> occupiedPaving = new List<PavingArea>();

        private void PaveCurve(string name, float width, params Vector2[] points)
        {
            Vector2[] center = SampleCurve(points);
            const float elevation = .021f;
            var street = new Builder(Child(name).transform, materials, sharedMaterials);
            var choice = new System.Random(LocationSeed(points[0].x, points[0].y, 409));
            var left = new Vector2[center.Length];
            var right = new Vector2[center.Length];
            for (int i = 0; i < center.Length; i++)
            {
                Vector2 tangent = (center[Mathf.Min(i + 1, center.Length - 1)] - center[Mathf.Max(0, i - 1)]).normalized;
                var normal = new Vector2(-tangent.y, tangent.x);
                float spread = width * .5f;
                left[i] = center[i] + normal * (spread + .06f * Mathf.Sin(i * .64f));
                right[i] = center[i] - normal * (spread + .06f * Mathf.Sin(i * .45f + .6f));
            }

            int across = Mathf.Max(2, Mathf.RoundToInt(width / .72f));
            for (int i = 1; i < center.Length; i++)
            {
                ProtectPassage(center[i - 1], center[i], width * .5f + .06f);
                var strip = new[] { left[i - 1], right[i - 1], right[i], left[i] };
                LayFreePaving(street, strip, Gravel, elevation);

                for (int tile = 0; tile < across; tile++)
                {
                    float inset = .013f / width;
                    float offset = (float)tile / across + inset;
                    float end = (float)(tile + 1) / across - inset;
                    float y = elevation + .0159f + .0004f * (float)choice.NextDouble();
                    Vector2 a = Vector2.Lerp(left[i - 1], right[i - 1], offset);
                    Vector2 b = Vector2.Lerp(left[i - 1], right[i - 1], end);
                    Vector2 c = Vector2.Lerp(left[i], right[i], end);
                    Vector2 d = Vector2.Lerp(left[i], right[i], offset);
                    LayFreePaving(street, new[] { Vector2.Lerp(a, d, .035f), Vector2.Lerp(b, c, .035f),
                        Vector2.Lerp(b, c, .963f), Vector2.Lerp(a, d, .963f) }, Paving[choice.Next(Paving.Length)], y);
                }
                HoldPavingArea(strip);
            }
            street.FlushMeshes();
            root.GetComponentInParent<VillageFooting>()?.AddStonePath(center, width);
        }

        private void HoldPavingArea(Vector2[] corners)
        {
            occupiedPaving.Add(new PavingArea(new[] { corners[0], corners[1], corners[2] }));
            occupiedPaving.Add(new PavingArea(new[] { corners[0], corners[2], corners[3] }));
        }

        private void LayFreePaving(Builder batch, Vector2[] corners, uint tint, float elevation)
        {
            var subject = new PavingArea(corners);
            List<Vector2[]> fragments = null;
            foreach (PavingArea prior in occupiedPaving)
            {
                if (!subject.Intersects(prior))
                    continue;
                if (fragments == null)
                    fragments = new List<Vector2[]> { corners };

                var remaining = new List<Vector2[]>();
                foreach (Vector2[] fragment in fragments)
                {
                    if (new PavingArea(fragment).Intersects(prior))
                        SubtractPaving(fragment, prior.Corners, remaining);
                    else
                        remaining.Add(fragment);
                }
                if (remaining.Count == 0)
                    return;
                fragments = remaining;
            }

            if (fragments == null)
                EmitPaving(batch, corners, tint, elevation);
            else
                foreach (Vector2[] fragment in fragments)
                    EmitPaving(batch, fragment, tint, elevation);
        }

        private static void EmitPaving(Builder batch, Vector2[] polygon, uint tint, float elevation)
        {
            if (polygon.Length < 3)
                return;
            Surface surface = batch.Paint(tint);
            Vector3 first = OnStreet(polygon[0], elevation);
            for (int i = 2; i < polygon.Length; i++)
            {
                if (Mathf.Abs(Cross(polygon[i - 1] - polygon[0], polygon[i] - polygon[0])) > .000001f)
                    surface.Triangle(first, OnStreet(polygon[i - 1], elevation), OnStreet(polygon[i], elevation), Vector3.up);
            }
        }

        private static void SubtractPaving(Vector2[] subject, Vector2[] clip, List<Vector2[]> remaining)
        {
            float winding = Mathf.Sign(Cross(clip[1] - clip[0], clip[2] - clip[0]));
            Vector2[] inside = subject;
            for (int edge = 0; edge < clip.Length && inside.Length >= 3; edge++)
            {
                Vector2 start = clip[edge];
                Vector2 line = clip[(edge + 1) % clip.Length] - start;
                var remainder = new List<Vector2>();
                var outside = new List<Vector2>();
                Vector2 previous = inside[inside.Length - 1];
                float previousSide = winding * Cross(line, previous - start);
                foreach (Vector2 current in inside)
                {
                    float currentSide = winding * Cross(line, current - start);
                    if ((previousSide >= 0f) != (currentSide >= 0f))
                    {
                        Vector2 join = Vector2.Lerp(previous, current, previousSide / (previousSide - currentSide));
                        remainder.Add(join);
                        outside.Add(join);
                    }
                    (currentSide >= 0f ? remainder : outside).Add(current);
                    previous = current;
                    previousSide = currentSide;
                }
                if (outside.Count >= 3)
                    remaining.Add(outside.ToArray());
                inside = remainder.ToArray();
            }
        }

        private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        private readonly struct PavingArea
        {
            internal readonly Vector2[] Corners;
            private readonly Vector2 minimum;
            private readonly Vector2 maximum;

            internal PavingArea(Vector2[] corners)
            {
                Corners = corners;
                minimum = maximum = corners[0];
                foreach (Vector2 corner in corners)
                {
                    minimum = Vector2.Min(minimum, corner);
                    maximum = Vector2.Max(maximum, corner);
                }
            }

            internal bool Intersects(PavingArea other)
            {
                const float limit = .00001f;
                return maximum.x > other.minimum.x + limit && minimum.x < other.maximum.x - limit &&
                       maximum.y > other.minimum.y + limit && minimum.y < other.maximum.y - limit;
            }
        }

        private static Vector2[] SampleCurve(Vector2[] points)
        {
            var curve = new List<Vector2> { points[0] };
            for (int i = 0; i < points.Length - 1; i++)
            {
                Vector2 start = points[i];
                Vector2 end = points[i + 1];
                Vector2 previous = i > 0 ? points[i - 1] : 2f * start - end;
                Vector2 next = i + 2 < points.Length ? points[i + 2] : 2f * end - start;
                int steps = Mathf.Max(2, Mathf.CeilToInt(Vector2.Distance(start, end) / .64f));
                for (int step = 1; step <= steps; step++)
                {
                    float t = step / (float)steps;
                    curve.Add(.5f * (2f * start + (end - previous) * t +
                        (2f * previous - 5f * start + 4f * end - next) * (t * t) +
                        (-previous + 3f * start - 3f * end + next) * (t * t * t)));
                }
            }
            return curve.ToArray();
        }

        private static Vector3 OnStreet(Vector2 position, float elevation)
        {
            return new Vector3(position.x, elevation, position.y);
        }

        private void PlaceBuilding(string label, Vector2 anchor, float yaw, Action<Builder> build)
        {
            Transform lot = Child(label).transform;
            lot.SetLocalPositionAndRotation(OnStreet(anchor, 0f), Quaternion.Euler(0f, yaw, 0f));
            var building = new Builder(lot, materials, sharedMaterials);
            build(building);
            building.FlushMeshes();
        }

        private void PlaceHouse(string label, Vector2 center, float yaw, float width, float depth, float height, uint wall)
        {
            int seed = LocationSeed(center.x, center.y, 131);
            PlaceBuilding(label, center, yaw, lot => lot.House("民居墙体", 0f, 0f, width, depth, height, wall, seed));
        }

        private void PlaceMarketHouse(string label, Vector2 frontage, float yaw, float width, float depth, float eave,
            uint wall, bool shopFront, int? seed = null)
        {
            int location = seed ?? LocationSeed(frontage.x, frontage.y, 337);
            PlaceBuilding(label, frontage, yaw,
                lot => lot.MarketHouse(label, 0f, 0f, width, depth, eave, wall, shopFront, location));
        }
    }
}
