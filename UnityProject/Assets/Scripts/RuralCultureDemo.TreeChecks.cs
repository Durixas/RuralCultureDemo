using UnityEngine;

public sealed partial class RuralCultureDemo
{
    private bool CheckTreeClearance()
    {
        Transform village = transform.Find("古村场景");
        var conflicts = VillageTreeClearance.Validate(village);
        Vector3 hallTree = new Vector3(-5.3f, 0f, 15.4f);
        Vector3 laneTree = new Vector3(4.2f, 0f, 12.6f);
        Vector3 eastHouseTree = new Vector3(21.02f, 0f, 90.32f);
        bool hallTreeMoved = false;
        bool laneTreeMoved = false;
        bool eastHouseTreeMoved = false;
        foreach (var move in treeClearance.Moves)
        {
            bool displaced = PlanarDistanceSquared(move.OriginalPosition, move.FinalPosition) > .20f;
            hallTreeMoved |= displaced && PlanarDistanceSquared(move.OriginalPosition, hallTree) < .001f;
            laneTreeMoved |= displaced && PlanarDistanceSquared(move.OriginalPosition, laneTree) < .001f;
            eastHouseTreeMoved |= displaced && PlanarDistanceSquared(move.OriginalPosition, eastHouseTree) < .001f;
        }

        bool oldTrunksCleared = !HasTrunkColliderAt(hallTree) && !HasTrunkColliderAt(laneTree) && !HasTrunkColliderAt(eastHouseTree);
        Vector3 start = laneTree + Vector3.back * 2f;
        bool laneClear = CanWalkPlantingRoute(start, start + Vector3.forward * 4.2f);
        bool granaryRouteClear = CanWalkPlantingRoute(new Vector3(23.18f, 0f, 92.39f),
            new Vector3(20.54f, 0f, 95.69f), new Vector3(13.28f, 0f, 96.02f));

        bool passed = conflicts.Count == 0 && treeClearance.Conflicts.Count == 0
            && hallTreeMoved && laneTreeMoved && eastHouseTreeMoved && oldTrunksCleared && laneClear && granaryRouteClear;
        if (passed)
        {
            Debug.Log($"RURAL_TREE_CLEARANCE_PASS: {treeClearance.CheckedTrees} trees checked against " +
                $"{treeClearance.BuildingCount} building zones and {treeClearance.RouteCount} route segments; " +
                $"{treeClearance.Moves.Count} trees relocated with their trunk colliders; " +
                "the player crossed the formerly blocked lane and the granary approach at walking speed.");
        }
        else
        {
            Debug.LogError($"RURAL_TREE_CLEARANCE_FAIL: {conflicts.Count} overlaps after planting, " +
                $"{treeClearance.Conflicts.Count} trees without clear positions, hall tree moved {hallTreeMoved}, " +
                $"lane tree moved {laneTreeMoved}, east house willow moved {eastHouseTreeMoved}, old stems clear {oldTrunksCleared}, " +
                $"main lane clear {laneClear}, granary approach clear {granaryRouteClear}.");
        }
        return passed;
    }

    private bool CanWalkPlantingRoute(params Vector3[] points)
    {
        const float timeStep = .025f;
        ResetPlayerPosition(points[0]);
        for (int index = 1; index < points.Length; index++)
        {
            Vector3 segment = points[index] - points[index - 1];
            int steps = Mathf.CeilToInt(segment.magnitude / (WalkSpeed * timeStep));
            Vector3 direction = segment / (steps * WalkSpeed * timeStep);
            for (int step = 0; step < steps; step++)
                MovePlayer(direction, timeStep);

            if (!player.isGrounded || PlanarDistanceSquared(player.transform.position, points[index]) >= .0225f)
            {
                Debug.LogError($"RURAL_TREE_ROUTE_BLOCKED: reached {player.transform.position}, expected {points[index]}.");
                return false;
            }
        }

        return true;
    }

    private static bool HasTrunkColliderAt(Vector3 ground)
    {
        Collider[] colliders = Physics.OverlapCapsule(ground + Vector3.up * .25f, ground + Vector3.up * 1.45f,
            .13f, Physics.AllLayers, QueryTriggerInteraction.Ignore);
        foreach (Collider collider in colliders)
            if (collider.name.Contains("树干"))
                return true;
        return false;
    }
}
