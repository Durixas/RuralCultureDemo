using System;
using System.Collections.Generic;
using UnityEngine;

public static partial class VillageFoliage
{
    private readonly struct Grove
    {
        public readonly Vector2 Center;
        public readonly Vector2 Radius;
        public readonly int Count;
        public readonly float AverageHeight;
        public readonly bool HasWillow;

        public Grove(float x, float z, float radiusX, float radiusZ, int count, float averageHeight,
            bool hasWillow = false)
        {
            Center = new Vector2(x, z);
            Radius = new Vector2(radiusX, radiusZ);
            Count = count;
            AverageHeight = averageHeight;
            HasWillow = hasWillow;
        }
    }

    // Leave continuous meadow gaps between groups and keep both curves of the canal open.
    private static readonly Grove[] EastWoodland =
    {
        new Grove(55f, -38f, 10f, 10f, 6, 7.6f),
        new Grove(48f, -16f, 8f, 7f, 4, 7.8f, true),
        new Grove(54f, 21f, 11f, 10f, 6, 8.8f),
        new Grove(55f, 47f, 11f, 10f, 5, 7.7f),
        new Grove(56f, 74f, 12f, 11f, 5, 8.1f),
        new Grove(55f, 100f, 12f, 9.4f, 5, 8.3f),
        new Grove(58f, 123f, 15f, 10f, 5, 9.1f)
    };

    private static readonly Grove[] WestWoodland =
    {
        new Grove(-55f, -38f, 11f, 9.8f, 6, 8.2f),
        new Grove(-49f, .4f, 9.4f, 8.6f, 5, 7.5f, true),
        new Grove(-56f, 29f, 11f, 10f, 5, 8.6f),
        new Grove(-51f, 58f, 11f, 10f, 5, 7.9f),
        new Grove(-54f, 89f, 11f, 10f, 5, 7.7f),
        new Grove(-54f, 119f, 14f, 12f, 5, 8.7f)
    };

    private static readonly Grove[] SouthWoodland =
    {
        new Grove(-17.9f, -58.1f, 11f, 1.35f, 3, 8.7f),
        new Grove(18.6f, -58.2f, 11f, 1.25f, 3, 8.3f)
    };

    public static void BuildOuterWoodland(Transform landscape, Func<Vector2, Vector3?> sampleGround)
    {
        VillageTreeClearance.SetExteriorGroundSampler(sampleGround);
        var occupied = new List<Vector2>();
        foreach (LODGroup tree in landscape.GetComponentsInChildren<LODGroup>())
        {
            Vector3 position = tree.transform.position;
            occupied.Add(new Vector2(position.x, position.z));
        }

        int east = PlantWoodland(landscape, "东坡林地", EastWoodland, 58391, occupied, sampleGround);
        int west = PlantWoodland(landscape, "西坡林地", WestWoodland, 68241, occupied, sampleGround);
        int south = PlantWoodland(landscape, "南坡背阴林地", SouthWoodland, 79129, occupied, sampleGround);
        Debug.Log($"RURAL_OUTER_WOODLAND_READY: {east + west + south} trees ({east} east, {west} west, {south} south).");
    }

    private static int PlantWoodland(Transform landscape, string areaName, Grove[] groves, int seed,
        List<Vector2> occupied, Func<Vector2, Vector3?> sampleGround)
    {
        var woodland = new GameObject(areaName).transform;
        woodland.SetParent(landscape, false);
        var random = new System.Random(seed);
        int placed = 0;
        foreach (Grove grove in groves)
        {
            int groveCount = 0;
            for (int attempt = 0; attempt < grove.Count * 20 && groveCount < grove.Count; attempt++)
            {
                float direction = Range(random, 0f, 2f * Mathf.PI);
                float distance = Mathf.Sqrt((float)random.NextDouble());
                var offset = new Vector2(Mathf.Cos(direction) * grove.Radius.x, Mathf.Sin(direction) * grove.Radius.y);
                Vector2 point = grove.Center + offset * distance;
                float height = grove.AverageHeight * Range(random, .73f, 1.23f);
                float gap = 3f + height * .15f;
                if (!HasTrunkClearance(occupied, point, gap))
                    continue;

                Vector3? ground = sampleGround(point);
                if (!ground.HasValue)
                    continue;

                bool willow = grove.HasWillow && groveCount == 0;
                if (!VillageTreeLibrary.TryPlaceWoodlandTree(woodland, ground.Value, willow ? height * 1.15f : height,
                    random.Next(), willow))
                    continue;

                occupied.Add(point);
                groveCount++;
                placed++;
            }
        }

        return placed;
    }

    private static bool HasTrunkClearance(List<Vector2> occupied, Vector2 point, float gap)
    {
        float minimumSquared = gap * gap;
        foreach (Vector2 other in occupied)
        {
            if ((other - point).sqrMagnitude < minimumSquared)
                return false;
        }

        return true;
    }
}
