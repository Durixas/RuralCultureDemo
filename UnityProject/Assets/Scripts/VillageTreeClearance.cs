using System;
using System.Collections.Generic;
using UnityEngine;

public static class VillageTreeClearance
{
    private const float BuildingGap = .18f;
    private const float WalkingGap = .18f;
    private const float Headroom = 2.15f;
    private static readonly List<TrackedTree> Trees = new List<TrackedTree>();
    private static readonly List<PlanarBox> Buildings = new List<PlanarBox>();
    private static readonly List<Route> Routes = new List<Route>();
    private static Func<Vector2, Vector3?> sampleExteriorGround;

    public readonly struct Move
    {
        public readonly Transform Tree;
        public readonly Vector3 OriginalPosition;
        public readonly Vector3 FinalPosition;

        internal Move(Transform tree, Vector3 original, Vector3 final)
        {
            Tree = tree;
            OriginalPosition = original;
            FinalPosition = final;
        }
    }

    public sealed class ClearanceReport
    {
        public int TrackedTrees { get; }
        public int CheckedTrees { get; }
        public int BuildingCount { get; }
        public int RouteCount { get; }
        public IReadOnlyList<Move> Moves { get; }
        public IReadOnlyList<Transform> Conflicts { get; }

        internal ClearanceReport(int trackedTrees, int checkedTrees, int buildingCount, int routeCount,
            List<Move> moves, IReadOnlyList<Transform> conflicts)
        {
            TrackedTrees = trackedTrees;
            CheckedTrees = checkedTrees;
            BuildingCount = buildingCount;
            RouteCount = routeCount;
            Moves = moves.AsReadOnly();
            Conflicts = conflicts;
        }
    }

    // Measure the imported tree in height bands so a crown above a roof is free to overhang it.
    internal sealed class TreeShape
    {
        private const int BandCount = 24;
        private readonly Bounds[] bands = new Bounds[BandCount];
        private readonly bool[] used = new bool[BandCount];
        private Bounds baseBounds;
        private bool hasBase;

        internal Vector3 TrunkCenter => hasBase ? baseBounds.center : Vector3.zero;
        internal Vector3 TrunkExtents => hasBase ? baseBounds.extents : new Vector3(.025f, 0f, .025f);

        internal IEnumerable<Bounds> Bands
        {
            get
            {
                for (int band = 0; band < BandCount; band++)
                    if (used[band])
                        yield return bands[band];
            }
        }

        internal void Include(List<Vector3> vertices, int[][] sections)
        {
            for (int section = 0; section < sections.Length; section++)
            {
                int[] indices = sections[section];
                for (int index = 0; index < indices.Length; index += 3)
                {
                    Vector3 a = vertices[indices[index]];
                    Vector3 b = vertices[indices[index + 1]];
                    Vector3 c = vertices[indices[index + 2]];
                    Vector3 minimum = Vector3.Min(a, Vector3.Min(b, c));
                    Vector3 maximum = Vector3.Max(a, Vector3.Max(b, c));
                    if (section == 0 && minimum.y <= .13f)
                        Expand(ref baseBounds, ref hasBase, minimum, maximum);

                    int low = Mathf.Clamp(Mathf.FloorToInt(minimum.y * BandCount), 0, BandCount - 1);
                    int high = Mathf.Clamp(Mathf.FloorToInt(maximum.y * BandCount), 0, BandCount - 1);
                    for (int band = low; band <= high; band++)
                    {
                        Vector3 start = minimum;
                        Vector3 end = maximum;
                        if (band > low)
                            start.y = (float)band / BandCount;
                        if (band < high)
                            end.y = (float)(band + 1) / BandCount;
                        Expand(ref bands[band], ref used[band], start, end);
                    }
                }
            }
        }

        private static void Expand(ref Bounds bounds, ref bool exists, Vector3 minimum, Vector3 maximum)
        {
            if (!exists)
            {
                bounds.SetMinMax(minimum, maximum);
                exists = true;
                return;
            }

            bounds.SetMinMax(Vector3.Min(bounds.min, minimum), Vector3.Max(bounds.max, maximum));
        }
    }

    private sealed class TrackedTree
    {
        internal readonly Transform Transform;
        internal readonly Vector3 OriginalGround;
        internal readonly bool OnVillageGround;
        internal readonly List<Transform> Collisions = new List<Transform>();
        internal readonly List<PlanarBox> Geometry = new List<PlanarBox>();
        internal readonly Vector2 TrunkOffset;
        internal readonly Vector2 CanopyExtent;
        internal float TrunkRadius;

        internal TrackedTree(Transform transform, TreeShape shape, bool onVillageGround)
        {
            Transform = transform;
            OriginalGround = transform.position;
            OnVillageGround = onVillageGround;
            Vector2 right = Planar(transform.right);
            Vector2 forward = Planar(transform.forward);
            Vector3 scale = transform.lossyScale;
            foreach (Bounds band in shape.Bands)
            {
                Vector3 center = transform.TransformVector(band.center);
                Vector3 extent = Vector3.Scale(band.extents, scale);
                var box = new PlanarBox(Planar(center), right, forward,
                    new Vector2(extent.x, extent.z), center.y - extent.y, center.y + extent.y);
                Geometry.Add(box);
                Vector2 reach = new Vector2(Mathf.Abs(box.Center.x), Mathf.Abs(box.Center.y)) + box.AxisExtent;
                CanopyExtent = Vector2.Max(CanopyExtent, reach);
            }

            TrunkOffset = Planar(transform.TransformVector(shape.TrunkCenter));
            Vector3 stem = Vector3.Scale(shape.TrunkExtents, scale);
            TrunkRadius = Mathf.Max(.12f, new Vector2(stem.x, stem.z).magnitude);
        }

        internal void IncludeCollider(Transform collision)
        {
            Vector3 center;
            float radius;
            if (collision.TryGetComponent(out BoxCollider box))
            {
                center = collision.TransformPoint(box.center);
                radius = Planar(Vector3.Scale(box.size * .5f, collision.lossyScale)).magnitude;
            }
            else if (collision.TryGetComponent(out CapsuleCollider capsule))
            {
                center = collision.TransformPoint(capsule.center);
                radius = capsule.radius * Mathf.Max(collision.lossyScale.x, collision.lossyScale.z);
            }
            else
            {
                return;
            }

            Vector2 offset = Planar(center - OriginalGround) - TrunkOffset;
            TrunkRadius = Mathf.Max(TrunkRadius, offset.magnitude + radius);
        }
    }

    private readonly struct PlanarBox
    {
        internal readonly Vector2 Center;
        internal readonly Vector2 Right;
        internal readonly Vector2 Forward;
        internal readonly Vector2 HalfSize;
        internal readonly Vector2 AxisExtent;
        internal readonly float Lowest;
        internal readonly float Highest;

        internal PlanarBox(Vector2 center, Vector2 right, Vector2 forward, Vector2 halfSize,
            float lowest, float highest)
        {
            Center = center;
            Right = right;
            Forward = forward;
            HalfSize = halfSize;
            AxisExtent = new Vector2(Mathf.Abs(right.x) * halfSize.x + Mathf.Abs(forward.x) * halfSize.y,
                Mathf.Abs(right.y) * halfSize.x + Mathf.Abs(forward.y) * halfSize.y);
            Lowest = lowest;
            Highest = highest;
        }

        internal float ProjectedRadius(Vector2 axis)
        {
            return HalfSize.x * Mathf.Abs(Vector2.Dot(Right, axis)) + HalfSize.y * Mathf.Abs(Vector2.Dot(Forward, axis));
        }
    }

    private readonly struct Route
    {
        private readonly Vector2 start;
        private readonly Vector2 end;
        private readonly Vector2 along;
        private readonly float lengthSquared;
        private readonly float halfWidth;
        private readonly float groundHeight;

        internal Route(Vector3 start, Vector3 end, float halfWidth)
        {
            this.start = Planar(start);
            this.end = Planar(end);
            along = this.end - this.start;
            lengthSquared = along.sqrMagnitude;
            this.halfWidth = halfWidth;
            groundHeight = Mathf.Max(start.y, end.y);
        }

        internal bool Overlaps(Vector2 point, float radius)
        {
            float clearance = halfWidth + radius + WalkingGap;
            if (!WithinRange(point, Vector2.one * clearance))
                return false;

            float fraction = lengthSquared > .0001f
                ? Mathf.Clamp01(Vector2.Dot(point - start, along) / lengthSquared)
                : 0f;
            return (point - (start + along * fraction)).sqrMagnitude < clearance * clearance;
        }

        internal bool HasLowBranches(TrackedTree tree, Vector2 position, float groundY)
        {
            // Keep a clear central passage and retain the natural overhead canopy at the edges of wider paths.
            float corridor = Mathf.Min(halfWidth, .47f) + .1f;
            if (!WithinRange(position, tree.CanopyExtent + Vector2.one * corridor))
                return false;

            foreach (PlanarBox band in tree.Geometry)
            {
                if (band.Lowest + groundY > groundHeight + Headroom)
                    break;
                if (band.Highest + groundY < groundHeight + .28f)
                    continue;

                Vector2 center = position + band.Center;
                if (!WithinRange(center, band.AxisExtent + Vector2.one * corridor))
                    continue;

                Vector2 from = start - center;
                float begin = 0f;
                float finish = 1f;
                if (ClipSegment(Vector2.Dot(from, band.Right), Vector2.Dot(along, band.Right),
                        band.HalfSize.x + corridor, ref begin, ref finish)
                    && ClipSegment(Vector2.Dot(from, band.Forward), Vector2.Dot(along, band.Forward),
                        band.HalfSize.y + corridor, ref begin, ref finish))
                    return true;
            }

            return false;
        }

        private bool WithinRange(Vector2 point, Vector2 reach)
        {
            return point.x >= Mathf.Min(start.x, end.x) - reach.x && point.x <= Mathf.Max(start.x, end.x) + reach.x
                && point.y >= Mathf.Min(start.y, end.y) - reach.y && point.y <= Mathf.Max(start.y, end.y) + reach.y;
        }

        private static bool ClipSegment(float start, float step, float limit, ref float first, ref float last)
        {
            if (Mathf.Abs(step) < .00001f)
                return Mathf.Abs(start) <= limit;

            float low = (-limit - start) / step;
            float high = (limit - start) / step;
            first = Mathf.Max(first, Mathf.Min(low, high));
            last = Mathf.Min(last, Mathf.Max(low, high));
            return first <= last;
        }
    }

    public static void Reset()
    {
        Trees.Clear();
        Buildings.Clear();
        Routes.Clear();
        sampleExteriorGround = null;
    }

    public static void ProtectBuilding(Vector3 center, Vector2 footprint, float yawDegrees, float roofHeight = 4.5f)
    {
        Quaternion rotation = Quaternion.Euler(0f, yawDegrees, 0f);
        Buildings.Add(new PlanarBox(Planar(center), Planar(rotation * Vector3.right), Planar(rotation * Vector3.forward),
            footprint * .5f + Vector2.one * BuildingGap, center.y - BuildingGap, center.y + roofHeight + BuildingGap));
    }

    public static void ProtectRoute(Vector3 start, Vector3 end, float halfWidth)
    {
        Routes.Add(new Route(start, end, halfWidth));
    }

    internal static void SetExteriorGroundSampler(Func<Vector2, Vector3?> sampler)
    {
        sampleExteriorGround = sampler;
    }

    internal static void Track(Transform tree, TreeShape shape)
    {
        Vector3 ground = tree.position;
        bool villageGround = Mathf.Abs(ground.x) <= VillageGeometry.HalfWidth
            && ground.z >= VillageGeometry.SouthLimit && ground.z <= VillageGeometry.NorthLimit;
        Trees.Add(new TrackedTree(tree, shape, villageGround));
    }

    public static bool AttachCollision(Vector3 originalGround, Transform collision)
    {
        for (int index = Trees.Count - 1; index >= 0; index--)
        {
            TrackedTree tree = Trees[index];
            if ((tree.OriginalGround - originalGround).sqrMagnitude > .0025f)
                continue;
            tree.IncludeCollider(collision);
            if (!collision.IsChildOf(tree.Transform) && !tree.Collisions.Contains(collision))
                tree.Collisions.Add(collision);
            return true;
        }

        return false;
    }

    public static ClearanceReport Resolve(Transform root)
    {
        var moves = new List<Move>();
        int tracked = 0;
        int checkedTrees = 0;
        foreach (TrackedTree tree in Trees)
        {
            if (tree.Transform == null || !tree.Transform.IsChildOf(root))
                continue;
            tracked++;
            if (!tree.OnVillageGround)
                continue;
            checkedTrees++;

            Vector3 original = tree.Transform.position;
            if (Conflicts(tree, original) && FindClearGround(tree, original, out Vector3 clearance))
            {
                Vector3 displacement = clearance - original;
                tree.Transform.position = clearance;
                foreach (Transform collision in tree.Collisions)
                    if (collision != null)
                        collision.position += displacement;
                moves.Add(new Move(tree.Transform, original, clearance));
            }
        }

        IReadOnlyList<Transform> conflicts = Validate(root);
        Debug.Log($"RURAL_TREE_CLEARANCE: {tracked} tracked, {checkedTrees} village trees, {moves.Count} moved, " +
            $"{Buildings.Count} building envelopes, {Routes.Count} route segments, {conflicts.Count} remaining overlaps.");
        foreach (Transform conflict in conflicts)
            Debug.LogWarning($"Tree clearance unresolved at {conflict.position} ({conflict.name}).");
        return new ClearanceReport(tracked, checkedTrees, Buildings.Count, Routes.Count, moves, conflicts);
    }

    public static IReadOnlyList<Transform> Validate(Transform root)
    {
        var conflicts = new List<Transform>();
        foreach (TrackedTree tree in Trees)
        {
            if (tree.Transform != null && tree.OnVillageGround && tree.Transform.IsChildOf(root)
                && Conflicts(tree, tree.Transform.position))
                conflicts.Add(tree.Transform);
        }
        return conflicts.AsReadOnly();
    }

    private static bool FindClearGround(TrackedTree tree, Vector3 original, out Vector3 result)
    {
        if (SearchGround(tree, original, 40, false, out result))
            return true;

        return sampleExteriorGround != null && SearchGround(tree, original, 26, true, out result);
    }

    private static bool SearchGround(TrackedTree tree, Vector3 original, int rings, bool exterior, out Vector3 result)
    {
        const float pitch = .55f;
        float initialPhase = (Mathf.Abs(original.x * .41f + original.z * .27f) % 1f) * Mathf.PI * 2f;
        for (int ring = 1; ring <= rings; ring++)
        {
            float distance = ring * pitch;
            int candidates = Mathf.CeilToInt(distance * 10f);
            float phase = initialPhase + ring * 2.399963f;
            for (int index = 0; index < candidates; index++)
            {
                float angle = phase + index * 2f * Mathf.PI / candidates;
                Vector3 candidate = original + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;
                if (exterior)
                {
                    if (Mathf.Abs(candidate.x) < VillageGeometry.HalfWidth + .8f)
                        continue;
                    Vector3? sampled = sampleExteriorGround(Planar(candidate));
                    if (!sampled.HasValue)
                        continue;
                    candidate = sampled.Value;
                }
                else if (!IsSameBankGround(original, candidate))
                {
                    continue;
                }

                if (Conflicts(tree, candidate) || Occupied(tree, candidate))
                    continue;
                result = candidate;
                return true;
            }
        }

        result = original;
        return false;
    }

    private static bool IsSameBankGround(Vector3 original, Vector3 candidate)
    {
        if (Mathf.Abs(candidate.x) > VillageGeometry.HalfWidth - .65f
            || candidate.z < VillageGeometry.SouthLimit + .65f || candidate.z > VillageGeometry.NorthLimit - .65f)
            return false;

        // The central canal divides the initial village. Keep a relocated tree on its original bank.
        return original.z < -7f ? candidate.z <= -9.66f : candidate.z >= -4.27f;
    }

    private static bool Occupied(TrackedTree tree, Vector3 ground)
    {
        Vector2 trunk = Planar(ground) + tree.TrunkOffset;
        foreach (TrackedTree other in Trees)
        {
            if (other == tree || other.Transform == null)
                continue;
            float separation = Mathf.Max(1.55f, tree.TrunkRadius + other.TrunkRadius + .38f);
            Vector2 difference = Planar(other.Transform.position) + other.TrunkOffset - trunk;
            if (difference.sqrMagnitude < separation * separation)
                return true;
        }

        return false;
    }

    private static bool Conflicts(TrackedTree tree, Vector3 ground)
    {
        Vector2 position = Planar(ground);
        Vector2 trunk = position + tree.TrunkOffset;
        foreach (Route route in Routes)
            if (route.Overlaps(trunk, tree.TrunkRadius) || route.HasLowBranches(tree, position, ground.y))
                return true;

        foreach (PlanarBox building in Buildings)
        {
            if (Mathf.Abs(position.x - building.Center.x) > building.AxisExtent.x + tree.CanopyExtent.x
                || Mathf.Abs(position.y - building.Center.y) > building.AxisExtent.y + tree.CanopyExtent.y)
                continue;
            foreach (PlanarBox part in tree.Geometry)
            {
                if (part.Lowest + ground.y <= building.Highest && part.Highest + ground.y >= building.Lowest
                    && BoxesOverlap(part, position, building))
                    return true;
            }
        }

        return false;
    }

    private static bool BoxesOverlap(PlanarBox tree, Vector2 offset, PlanarBox building)
    {
        Vector2 difference = building.Center - (tree.Center + offset);
        if (Mathf.Abs(difference.x) > tree.AxisExtent.x + building.AxisExtent.x
            || Mathf.Abs(difference.y) > tree.AxisExtent.y + building.AxisExtent.y)
            return false;

        return !Separates(tree.Right, tree, building, difference) && !Separates(tree.Forward, tree, building, difference)
            && !Separates(building.Right, tree, building, difference) && !Separates(building.Forward, tree, building, difference);
    }

    private static bool Separates(Vector2 axis, PlanarBox first, PlanarBox second, Vector2 difference)
    {
        return Mathf.Abs(Vector2.Dot(difference, axis)) > first.ProjectedRadius(axis) + second.ProjectedRadius(axis);
    }

    private static Vector2 Planar(Vector3 point) => new Vector2(point.x, point.z);
}
