using UnityEngine;

public static partial class VillageGeometry
{
    internal static readonly Vector3 MillPlaque = new Vector3(-12.55f, 2.81f, 69.245f);
    internal static readonly Vector3 BambooPlaque = new Vector3(13f, 2.82f, 98.035f);

    private sealed partial class Builder
    {
        private void Expansion()
        {
            PaveCurve("上镇石街", 4.10f,
                new Vector2(2.62f, 40.1f), new Vector2(2.62f, 42.5f), new Vector2(4.6f, 45f),
                new Vector2(6.85f, 49f), new Vector2(6.7f, 53.6f), new Vector2(4.95f, 57.5f),
                new Vector2(1.35f, 61.8f), new Vector2(-2.6f, 65.5f), new Vector2(-6.95f, 71.6f),
                new Vector2(-8f, 77.5f), new Vector2(-5.75f, 84f), new Vector2(-2.4f, 89.6f),
                new Vector2(2.45f, 95.4f), new Vector2(4.85f, 100.8f), new Vector2(4.7f, 104.8f));

            PaveCurve("东巷环路", 3.40f,
                new Vector2(1.35f, 61.8f), new Vector2(9.7f, 64.9f), new Vector2(14.5f, 70.4f),
                new Vector2(16.4f, 78.1f), new Vector2(15.2f, 85f), new Vector2(12.4f, 91.8f),
                new Vector2(8.7f, 95.8f), new Vector2(2.45f, 95.4f));

            PaveCurve("水碓坊岔路", 3.05f,
                new Vector2(-2.6f, 65.5f), new Vector2(-7.3f, 63.55f),
                new Vector2(-11.5f, 64.1f), new Vector2(-17.5f, 64.4f));
            PaveCurve("石井院入口", 2.50f,
                new Vector2(6.7f, 53.6f), new Vector2(3.8f, 52.4f), new Vector2(1.4f, 52.5f));
            PaveCurve("竹编坊门前石径", 2.55f,
                new Vector2(12.4f, 91.8f), new Vector2(10.4f, 94.15f), new Vector2(12.6f, 96.3f));

            ExpansionHouses();
            ExpansionWell();
            ExpansionMill();
            ExpansionHarvest();
            ExpansionBamboo();

            Gateway(4.7f, 107.30f, 4.9f, true, wallEnds: true);
            BoundaryWall("山门西围墙", -14.65f, 107.30f, 33.45f, 2.28f);
            BoundaryWall("山门东围墙", 19.7f, 107.30f, 25.10f, 2.15f);
            ExpansionPlantings();
        }

        private void ExpansionHouses()
        {
            // The shop doors follow the changing street tangent around each bend.
            PlaceMarketHouse("上街·柴铺", new Vector2(10.6f, 46.7f), 106f,
                4.25f, 4.52f, 4.75f, HousePlaster[2], true, LocationSeed(10.6f, 46.2f, 337));
            PlaceMarketHouse("上街·小院", new Vector2(.90f, 46.2f), -58f,
                4.65f, 4.12f, 4.38f, HousePlaster[6], false);
            PlaceMarketHouse("上街·米铺", new Vector2(10.32f, 52.02f), 93f,
                4.82f, 4.39f, 5.19f, HousePlaster[1], true);
            PlaceMarketHouse("上街·旧瓦屋", new Vector2(-6.50f, 49.50f), -61f,
                4.38f, 4.34f, 3.57f, HousePlaster[4], false);
            PlaceMarketHouse("上街·杂货房", new Vector2(9.25f, 57.81f), 61f,
                4.85f, 5.28f, 4.35f, HousePlaster[3], true);
            PlaceMarketHouse("井院·西偏屋", new Vector2(-4.86f, 57.24f), -72f,
                4.47f, 4.16f, 4.05f, HousePlaster[0], false);

            PlaceMarketHouse("东巷·老纸铺", new Vector2(9.73f, 70.28f), -63f,
                4.15f, 4.32f, 4.56f, HousePlaster[5], true);
            PlaceMarketHouse("东巷·油坊", new Vector2(19.1f, 69.62f), 121f,
                4.68f, 4.68f, 4.09f, HousePlaster[1], true);
            PlaceMarketHouse("东巷·裁缝铺", new Vector2(20.73f, 76.41f), 101f,
                5.07f, 4.35f, 5.35f, HousePlaster[6], true);
            PlaceMarketHouse("东巷·矮屋", new Vector2(11.84f, 76.58f), -95f,
                4.16f, 4.17f, 3.69f, HousePlaster[4], false);
            PlaceMarketHouse("东巷·匠人家", new Vector2(19.42f, 83.84f), 75f,
                4.52f, 4.66f, 4.25f, HousePlaster[2], false);
            PlaceMarketHouse("东巷·石坊", new Vector2(10.83f, 82.52f), -78f,
                3.83f, 3.10f, 3.95f, HousePlaster[3], true);
            PlaceMarketHouse("东巷·坡下宅", new Vector2(17.41f, 90.31f), 60f,
                4.71f, 4.71f, 4.61f, HousePlaster[5], false);

            PlaceMarketHouse("碓坊·邻宅", new Vector2(-2.82f, 72.18f), 54f,
                4.12f, 4.27f, 4.01f, HousePlaster[3], false);
            PlaceMarketHouse("西巷·木料铺", new Vector2(-11.81f, 77.98f), -88f,
                4.37f, 4.16f, 4.72f, HousePlaster[5], true);
            PlaceMarketHouse("西巷·灰缸宅", new Vector2(-10.94f, 83.92f), -72f,
                4.83f, 4.24f, 3.93f, HousePlaster[1], false);
            PlaceMarketHouse("晒场·西仓", new Vector2(-7.14f, 90.14f), -54f,
                4.89f, 4.21f, 4.34f, HousePlaster[0], false);
            PlaceMarketHouse("山门·左厢", new Vector2(.28f, 100.37f), -80f,
                4.52f, 4.62f, 4.46f, HousePlaster[2], false);
            PlaceMarketHouse("山门·东厢", new Vector2(9.78f, 105.35f), 92f,
                3.18f, 3.45f, 4.07f, HousePlaster[6], false);

            PlaceHouse("坡脚·石基屋", new Vector2(-19.49f, 76.28f), 49f, 4.92f, 4.32f, 3.90f, HousePlaster[4]);
            PlaceHouse("坡脚·瓦房", new Vector2(-18.82f, 85.99f), 36f, 4.58f, 3.95f, 3.61f, HousePlaster[6]);
            PlaceHouse("东坡·临田宅", new Vector2(26.42f, 80.61f), 115f, 5.04f, 4.78f, 3.37f, HousePlaster[2]);
            PlaceHouse("东坡·仓院", new Vector2(26.02f, 93.48f), 69f, 5.05f, 4.62f, 3.83f, HousePlaster[1]);
            PlaceHouse("北坡·老宅", new Vector2(-9.68f, 101.23f), -26f, 5.13f, 4.33f, 3.48f, HousePlaster[5]);
            PlaceBuilding("西坡·瓦顶合院", new Vector2(-19.95f, 94.25f), 23f, lot =>
            {
                if (VillageArchitectureAssets.TryCourtyardHouse(lot.root, Vector3.zero, 8.50f, 8.50f, 3.12f))
                {
                    lot.ProtectFootprint(0f, 0f, 8.50f, 8.50f, 3.12f);
                    lot.ColliderBox("合院·围合屋翼", new Vector3(0f, 1.44f, 0f), new Vector3(8.35f, 2.88f, 8.35f));
                }
            });

            // Field paths connect the outlying doors around their neighboring buildings.
            ProtectPassage(new Vector2(-5.86f, 49.15f), new Vector2(1.40f, 52.50f), .60f);
            ProtectPassage(new Vector2(-4.17f, 57.01f), new Vector2(.77f, 62.37f), .60f);
            ProtectAccessPath(.60f, new Vector2(-21.87f, 89.74f), new Vector2(-22.78f, 85.42f),
                new Vector2(-23.73f, 75.92f), new Vector2(-19.93f, 72.12f),
                new Vector2(-11.57f, 72.50f), new Vector2(-7.97f, 75.98f));
            ProtectAccessPath(.60f, new Vector2(-20.41f, 83.80f), new Vector2(-22.55f, 82.15f),
                new Vector2(-23.73f, 75.92f));
            ProtectPassage(new Vector2(-21.91f, 74.18f), new Vector2(-19.93f, 72.12f), .60f);
            ProtectAccessPath(.60f, new Vector2(23.59f, 81.93f), new Vector2(21.45f, 80.82f),
                new Vector2(16.25f, 80.70f));
            ProtectAccessPath(.60f, new Vector2(23.18f, 92.39f), new Vector2(20.54f, 95.69f),
                new Vector2(13.28f, 96.02f));
            ProtectPassage(new Vector2(-8.41f, 98.63f), new Vector2(-.69f, 91.66f), .60f);
        }

        private void ExpansionWell()
        {
            const float x = 0f;
            const float z = 54.2f;
            ProtectFootprint(x, z, 3.70f, 2.37f, 3.95f);
            ProtectPassage(new Vector2(1.4f, 52.5f), new Vector2(-2.65f, 52.75f), 1.0f);
            ProtectPassage(new Vector2(1.4f, 52.5f), new Vector2(1.85f, 55.25f), .82f);
            Pave(-.52f, 54.81f, 8.0f, 4.73f, .021f);
            BoundaryWall("石井院·围墙", -.37f, 56.57f, 6.40f, 3.01f);
            Plaque(x, 2.78f, 56.29f, 2.07f, .39f);

            const int stones = 14;
            const float top = .82f;
            for (int i = 0; i < stones; i++)
            {
                float first = i * Mathf.PI * 2f / stones;
                float last = (i + 1) * Mathf.PI * 2f / stones;
                Vector3 start = new Vector3(Mathf.Cos(first), 0f, Mathf.Sin(first));
                Vector3 end = new Vector3(Mathf.Cos(last), 0f, Mathf.Sin(last));
                Vector3 center = new Vector3(x, top, z);
                Vector3 a = center + start * .98f;
                Vector3 b = center + end * .98f;
                Vector3 c = center + end * .58f;
                Vector3 d = center + start * .58f;
                uint stone = i % 3 == 0 ? StoneLight : Stone;
                Vector3 drop = Vector3.down * .73f;
                Paint(stone).Quad(a, b, c, d, Vector3.up);
                Paint(StoneDark).Quad(a + drop, b + drop, b, a, start + end);
                Paint(StoneDark).Quad(d + drop, c + drop, c, d, -start - end);
                Paint(Water).Triangle(new Vector3(x, .20f, z),
                    d + Vector3.down * .62f, c + Vector3.down * .62f, Vector3.up);
            }
            ColliderBox("石井院·井栏", new Vector3(x, .44f, z), new Vector3(1.73f, .88f, 1.73f));

            foreach (float side in new[] { -1f, 1f })
            {
                float postX = x + side * 1.26f;
                Solid("石井院·井亭柱", new Vector3(postX, 1.50f, z), new Vector3(.19f, 2.86f, .21f), Timber);
                Box(new Vector3(postX, .20f, z), new Vector3(.36f, .34f, .41f), StoneLight);
                Beam(new Vector3(postX, 2.45f, z), new Vector3(postX - side * .39f, 2.83f, z), .10f, .11f, Timber);
            }
            Box(new Vector3(x, 2.81f, z), new Vector3(2.91f, .18f, .22f), Timber);
            Beam(new Vector3(-1.25f, 1.80f, z), new Vector3(1.38f, 1.80f, z), .115f, .116f, DoorPanel);
            Beam(new Vector3(x, 1.80f, z), new Vector3(x, 1.15f, z), .023f, .023f, LatticeWood);
            Box(new Vector3(1.47f, 1.75f, z - .16f), new Vector3(.10f, .11f, .42f), Timber);
            EarthenJar(x + 1.71f, .09f, z + .59f, .22f, .38f);
            Roof(x, z, 3.33f, 2.20f, 2.94f, .58f, false);
            WorkTable(-2.35f, 55.52f, 1.03f);
            VillageStreetDressing.PlaceCourtProp(root, VillageStreetDressing.CourtProp.Pot,
                new Vector3(-2.34f, .825f, 55.52f), .31f, 26f);
        }

        private void ExpansionMill()
        {
            const float front = 69.42f;
            MarketHouse("水碓坊·碓房", -14.20f, front, 6.34f, 5.33f, 5.04f, HousePlaster[4], false);
            ProtectFootprint(-14.26f, front - .93f, 5.65f, 2.18f, 4.04f);
            ProtectFootprint(-14f, 67.25f, 2.95f, .69f, 3.14f);
            ProtectPassage(new Vector2(-11.5f, 64.1f), new Vector2(-14.60f, 65.9f), 1.10f);
            LeanTo(-14.26f, front + .08f, 5.5f, 2.02f, 3.25f, .63f);
            Plaque(MillPlaque.x, MillPlaque.y, MillPlaque.z + .075f, 1.84f, .38f);

            Vector2[] race =
            {
                new(-30.0f, 70.18f), new(-26.10f, 69.92f), new(-21.5f, 69.07f),
                new(-18.38f, 68.88f), new(-15.15f, 67.41f), new(-11.30f, 67.17f)
            };
            MillRace(race);

            // The rim, paddles and axle are physically connected to the covered drive shaft.
            const float z = 67.25f;
            const int spokes = 16;
            const float radius = 1.38f;
            Vector3 center = new Vector3(-14f, 1.68f, z);
            for (int i = 0; i < spokes; i++)
            {
                float first = i * Mathf.PI * 2f / spokes;
                float last = (i + 1) * Mathf.PI * 2f / spokes;
                Vector3 firstRim = new Vector3(Mathf.Cos(first), Mathf.Sin(first), 0f) * radius;
                Vector3 lastRim = new Vector3(Mathf.Cos(last), Mathf.Sin(last), 0f) * radius;
                foreach (float rim in new[] { -.20f, .20f })
                {
                    Vector3 offset = Vector3.forward * rim;
                    Beam(center + offset + firstRim, center + offset + lastRim, .14f, .15f, Timber);
                    if (i % 2 == 0)
                        Beam(center + offset, center + offset + firstRim * .96f, .10f, .105f, DoorPanel);
                }
                Vector3 paddle = center + (firstRim + lastRim) * .47f;
                Box(paddle, new Vector3(.24f, .065f, .52f), DoorPanel,
                    Quaternion.Euler(0f, 0f, (first + last) * .5f * Mathf.Rad2Deg));
            }

            Beam(center - Vector3.forward * .44f, center + Vector3.forward * 2.30f, .26f, .26f, Timber);
            Orb(center - Vector3.forward * .239f, new Vector3(.27f, .29f, .13f), DoorPanel, 10, 5);
            Solid("水碓坊·轴承架", new Vector3(-14f, .84f, 68.31f), new Vector3(.26f, 1.58f, .27f), Timber);
            ColliderBox("水碓坊·轮架", new Vector3(-14f, 1.40f, z), new Vector3(2.78f, 2.80f, .60f));

            WorkTable(-17.14f, 65.89f, 1.53f);
            VillageStreetDressing.PlaceCourtProp(root, VillageStreetDressing.CourtProp.Pot,
                new Vector3(-16.77f, .825f, 65.99f), .35f, 154f);
            VillageStreetDressing.PlaceCourtProp(root, VillageStreetDressing.CourtProp.Wicker,
                new Vector3(-16.08f, .018f, 65.77f), .44f, 106f);
        }

        private void MillRace(Vector2[] points)
        {
            const float inner = .525f;
            const float outer = .75f;
            const float waterY = .092f;
            const float wallY = .29f;
            var offsets = new Vector2[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 before = i == 0 ? points[1] - points[0] : points[i] - points[i - 1];
                Vector2 after = i == points.Length - 1 ? before : points[i + 1] - points[i];
                Vector2 previousNormal = new Vector2(-before.y, before.x).normalized;
                Vector2 nextNormal = new Vector2(-after.y, after.x).normalized;
                Vector2 join = (previousNormal + nextNormal).normalized;
                offsets[i] = join / Mathf.Max(.7f, Vector2.Dot(join, nextNormal));
            }

            Vector3 Edge(int index, float distance, float y)
            {
                Vector2 point = points[index] + offsets[index] * distance;
                return new Vector3(point.x, y, point.y);
            }

            // Adjacent strips share their end vertices instead of overlapping water or wall boxes.
            for (int i = 1; i < points.Length; i++)
            {
                int previous = i - 1;
                ProtectPassage(points[previous], points[i], outer + .05f);
                Paint(Water).Quad(Edge(previous, -inner, waterY), Edge(i, -inner, waterY),
                    Edge(i, inner, waterY), Edge(previous, inner, waterY), Vector3.up);

                Vector2 cross = (offsets[previous] + offsets[i]).normalized;
                foreach (float side in new[] { -1f, 1f })
                {
                    float inside = inner * side;
                    float outside = outer * side;
                    Vector3 outward = new Vector3(cross.x * side, 0f, cross.y * side);
                    Paint(StoneDark).Quad(Edge(previous, inside, wallY), Edge(i, inside, wallY),
                        Edge(i, outside, wallY), Edge(previous, outside, wallY), Vector3.up);
                    Paint(StoneDark).Quad(Edge(previous, outside, 0f), Edge(i, outside, 0f),
                        Edge(i, outside, wallY), Edge(previous, outside, wallY), outward);
                    Paint(StoneDark).Quad(Edge(previous, inside, 0f), Edge(i, inside, 0f),
                        Edge(i, inside, wallY), Edge(previous, inside, wallY), -outward);
                }
            }

            int last = points.Length - 1;
            foreach (int end in new[] { 0, last })
            {
                Vector2 delta = end == 0 ? points[0] - points[1] : points[last] - points[last - 1];
                Vector3 facing = new Vector3(delta.x, 0f, delta.y);
                Vector3 sill = new Vector3(points[end].x, wallY * .37f, points[end].y);
                Box(sill, new Vector3(outer * 2f, wallY * .74f, .23f), Stone, Quaternion.LookRotation(facing));
            }
        }

        private void ExpansionHarvest()
        {
            ProtectFootprint(1.28f, 88.72f, 5.96f, 2.68f, 3.92f);
            ProtectPassage(new Vector2(-4.3f, 83.8f), new Vector2(.79f, 85.78f), 1.02f);
            ProtectPassage(new Vector2(.79f, 85.78f), new Vector2(1.28f, 87.87f), 1.02f);
            Pave(.19f, 85.68f, 10.14f, 7.33f, .018f);
            PlaceMarketHouse("晒谷场·谷仓", new Vector2(6.04f, 87.69f), 31f,
                4.02f, 3.79f, 4.52f, HousePlaster[2], false);

            // A modest covered rack gives the demonstration a place to store grains in the rain.
            LeanTo(1.28f, 89.99f, 5.81f, 2.54f, 3.05f, .73f);
            foreach (float side in new[] { -1f, 1f })
            {
                float postX = 1.28f + side * 2.63f;
                Solid("晒谷场·谷棚柱", new Vector3(postX, 1.51f, 87.64f), new Vector3(.17f, 2.97f, .17f), Timber);
                Solid("晒谷场·谷棚柱", new Vector3(postX, 1.82f, 89.72f), new Vector3(.19f, 3.57f, .19f), Timber);
                Beam(new Vector3(postX, 2.60f, 87.65f), new Vector3(postX - side * .52f, 2.98f, 87.65f), .09f, .11f, Timber);
            }
            Box(new Vector3(1.28f, 3.14f, 89.39f), new Vector3(3.15f, .20f, .14f), Timber);
            Plaque(1.28f, 3.08f, 89.31f, 2.31f, .43f);

            GrainMat(-.53f, 84.94f, -.09f);
            GrainMat(1.57f, 85.35f, .06f);
            GrainMat(3.44f, 85.92f, -.04f);
            WorkTable(1.50f, 88.68f, 3.37f);
            for (int i = 0; i < 4; i++)
                VillageStreetDressing.PlaceCourtProp(root, VillageStreetDressing.CourtProp.Wicker,
                    new Vector3(.22f + i * .82f, .825f, 88.71f), .29f + (i % 2) * .08f, 18f + i * 38f);
            Cart(4.04f, 86.97f);
        }

        private void GrainMat(float x, float z, float shift)
        {
            Box(new Vector3(x, .084f, z), new Vector3(1.68f, .035f, 1.05f), LatticeWood,
                Quaternion.Euler(0f, shift * 85f, 0f));
            Box(new Vector3(x, .106f, z), new Vector3(1.56f, .02f, .92f), 0xA89462,
                Quaternion.Euler(0f, shift * 85f, 0f));
            for (int i = 0; i < 36; i++)
            {
                Vector3 kernel = new Vector3(x + Range(-.72f, .72f), .120f, z + Range(-.40f, .40f));
                Box(kernel, new Vector3(Range(.018f, .043f), .014f, Range(.019f, .04f)),
                    i % 4 == 0 ? 0xC1AC7Cu : 0xA78D54u);
            }
        }

        private void ExpansionBamboo()
        {
            const float x = 13f;
            const float front = 98.21f;
            MarketHouse("竹编作坊", x, front, 6.65f, 5.12f, 5.05f, HousePlaster[5], false);
            ProtectFootprint(x, 97.375f, 7.23f, 1.94f, 3.75f);
            Pave(x, 96.84f, 6.74f, 2.23f, .031f);
            LeanTo(x, 98.27f, 7.08f, 1.79f, 3.08f, .52f);
            Plaque(BambooPlaque.x, BambooPlaque.y, BambooPlaque.z + .075f, 2.26f, .40f);

            foreach (float side in new[] { -1f, 1f })
            {
                float post = x + side * 2.92f;
                Solid("竹编作坊·门廊柱", new Vector3(post, 1.55f, 96.68f), new Vector3(.19f, 3.07f, .22f), Timber);
                Box(new Vector3(post, .21f, 96.68f), new Vector3(.36f, .37f, .38f), StoneDark);
                Lantern(x + side * 2.26f, 2.99f, 96.77f);
            }

            WorkTable(13.53f, 97.33f, 3.38f);
            VillageStreetDressing.PlaceCourtProp(root, VillageStreetDressing.CourtProp.Wicker,
                new Vector3(12.37f, .825f, 97.42f), .38f, 26f);
            VillageStreetDressing.PlaceCourtProp(root, VillageStreetDressing.CourtProp.Wicker,
                new Vector3(14.18f, .825f, 97.48f), .28f, 37f);
            VillageStreetDressing.PlaceCourtProp(root, VillageStreetDressing.CourtProp.Wicker,
                new Vector3(15.06f, .08f, 96.93f), .52f, 78f);
            VillageStreetDressing.PlaceCourtProp(root, VillageStreetDressing.CourtProp.Screen,
                new Vector3(15.29f, .06f, 97.63f), 1.51f, -8f, 1);

            // Low bevel poles and cross-lashings cluster beside the working bench.
            for (int i = 0; i < 12; i++)
            {
                Vector3 bottom = new Vector3(10.37f + i * .065f, .075f, 97.60f + (i % 2) * .11f);
                Vector3 top = bottom + new Vector3(-.29f - i * .024f, 1.68f + i * .065f, .38f);
                uint cane = i % 3 == 0 ? 0x746A41u : 0x526044u;
                Beam(bottom, top, .037f, .040f, cane);
                Box(Vector3.Lerp(bottom, top, .62f), new Vector3(.054f, .026f, .055f), 0x888154);
            }
            Beam(new Vector3(10.17f, .67f, 97.81f), new Vector3(11.14f, .67f, 97.78f), .044f, .052f, LatticeWood);
        }

        private void ExpansionPlantings()
        {
            ExpansionWillow(1.1f, 58.72f, 8.4f, 65138);
            ExpansionWillow(-23.8f, 70.2f, 9.1f, 65144);
            ExpansionWillow(-5.44f, 87.72f, 8.1f, 65153);
            ExpansionWillow(21.02f, 90.32f, 8.75f, 65160);

            Tree(-15.91f, 47.09f, 1.54f);
            Tree(-18.61f, 52.34f, 1.23f);
            Tree(17.43f, 49.41f, 1.51f);
            Tree(22.37f, 58.08f, 1.44f);
            Tree(26.50f, 72.06f, 1.41f);
            Tree(-24.4f, 78.46f, 1.49f);
            Tree(-21.92f, 88.49f, 1.19f);
            Tree(26.27f, 87.80f, 1.29f);
            Tree(17.8f, 103.50f, 1.39f);
            Tree(-14.0f, 104.08f, 1.36f);

            VillageStreetDressing.PlaceOuterBankDetails(root, new[]
            {
                new Vector3(-24.9f, 0f, 70.34f), new Vector3(-18.3f, 0f, 67.97f),
                new Vector3(-12.13f, 0f, 68.21f), new Vector3(-3.65f, 0f, 54.54f),
                new Vector3(18.5f, 0f, 64.3f), new Vector3(4.15f, 0f, 104.9f),
                new Vector3(-.52f, 0f, 102.47f), new Vector3(16.8f, 0f, 103.8f)
            }, 71);
        }

        private void ExpansionWillow(float x, float z, float height, int seed)
        {
            Vector3 ground = new Vector3(x, 0f, z);
            if (VillageTreeLibrary.TryPlaceWillow(root, ground, height, seed))
            {
                Transform trunk = ColliderBox("上镇·垂柳树干", ground + Vector3.up * 1.10f, new Vector3(.57f, 2.2f, .57f));
                VillageTreeClearance.AttachCollision(root.TransformPoint(ground), trunk);
            }
            else
                Tree(x, z, height / 4f);
        }
    }
}
