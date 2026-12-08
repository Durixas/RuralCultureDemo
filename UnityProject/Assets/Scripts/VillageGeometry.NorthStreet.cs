using UnityEngine;

public static partial class VillageGeometry
{
    private sealed partial class Builder
    {
        private static readonly uint[] JarGlazes = { 0x493A2F, 0x58524A, 0x6F5442, 0x675447 };
        private static readonly Vector2[] MarketBends =
        {
            new Vector2(-27f, 28.1f), new Vector2(-22f, 29.3f), new Vector2(-17f, 30.1f),
            new Vector2(-11f, 28.9f), new Vector2(-6f, 27.55f), new Vector2(0f, 27.15f),
            new Vector2(5.25f, 28.1f), new Vector2(9f, 29.72f), new Vector2(14.9f, 30.3f),
            new Vector2(20.5f, 28.94f), new Vector2(26f, 27.4f)
        };

        private void NorthStreet()
        {
            PaveCurve("石桥至北街的主巷", 2.75f, new Vector2(0f, -3.96f), new Vector2(.05f, -1.1f),
                new Vector2(-.66f, 1.3f), new Vector2(.95f, 4.6f), new Vector2(3.4f, 7f),
                new Vector2(4.55f, 11.6f), new Vector2(4.18f, 15.1f), new Vector2(4.25f, 17.65f),
                new Vector2(5.42f, 22.25f), new Vector2(5.8f, 24.5f), new Vector2(5.25f, 28.1f));
            PaveCurve("北街弯巷", 3.8f, MarketBends);
            PaveCurve("茶铺斜巷", 2.45f, new Vector2(5.25f, 28.1f), new Vector2(6.95f, 30.1f), new Vector2(8.35f, 32.4f));
            PaveCurve("北门巷", 2.5f, new Vector2(5.25f, 28.1f), new Vector2(3.1f, 30.9f),
                new Vector2(2.52f, 35f), new Vector2(2.62f, 41.66f));
            PaveCurve("陶坊后巷", 2.3f, new Vector2(23.3f, 28.15f), new Vector2(24.8f, 32.2f),
                new Vector2(24.5f, 36.3f), new Vector2(22.5f, 40f));
            PaveCurve("盐栈后巷", 2.2f, new Vector2(-26.1f, 28.3f), new Vector2(-27.1f, 33.35f),
                new Vector2(-26.9f, 37.6f), new Vector2(-23f, 39.65f));
            PaveCurve("老街背巷", 1.8f, new Vector2(-23f, 39.65f), new Vector2(-17.2f, 40.1f),
                new Vector2(-9.5f, 39f), new Vector2(.5f, 39.05f), new Vector2(8.7f, 39.85f),
                new Vector2(16f, 40.3f), new Vector2(22.5f, 40f));

            Gateway(5.42f, 22.25f, 3.98f, false);
            Gateway(2.62f, 41.66f, 5.37f, false, wallEnds: true);
            WallRun("北门西围墙", new[]
            {
                new Vector2(-31f, 41.5f), new Vector2(-21f, 42.65f),
                new Vector2(-11f, 42.1f), new Vector2(-.35f, 41.66f)
            }, new[] { 2.12f, 2.15f, 2.15f }, .065f);
            WallRun("北门东围墙", new[]
            {
                new Vector2(5.57f, 41.66f), new Vector2(14.5f, 42.7f),
                new Vector2(23.6f, 42.9f), new Vector2(31.55f, 41.95f)
            }, new[] { 2.28f, 2.22f, 2.17f }, .065f);

            Vector2[] curve = SampleCurve(MarketBends);
            AlongMarket(curve, "北街·盐栈", -23.1f, 3.55f, 4.9f, 5.3f, 4.62f, HousePlaster[1], true);
            AlongMarket(curve, "北街·布行", -17.5f, 3.40f, 4.85f, 4.6f, 5.43f, HousePlaster[2], true);
            AlongMarket(curve, "北街·木作", -11.1f, 3.75f, 4.95f, 5.0f, 3.78f, HousePlaster[4], true);
            AlongMarket(curve, "北街·窄院", -5.92f, 3.35f, 3.74f, 4.58f, 4.84f, HousePlaster[6], false);
            AlongMarket(curve, "北街·纸铺", -.55f, 3.65f, 3.85f, 4.72f, 4.15f, HousePlaster[3], true);
            AlongMarket(curve, "北街·陶坊", 15.0f, 3.55f, 4.55f, 5.18f, 4.50f, HousePlaster[4], true);
            AlongMarket(curve, "北街·杂货铺", 21.3f, 3.75f, 4.05f, 4.92f, 5.1f, HousePlaster[0], true);

            AlongMarket(curve, "前巷·后院", -21.45f, -3.55f, 4.55f, 3.48f, 3.40f, HousePlaster[6], false);
            AlongMarket(curve, "前巷·工棚", -12.6f, -4.23f, 4.95f, 4.02f, 3.62f, HousePlaster[3], false);
            AlongMarket(curve, "前巷·瓦屋", -6.05f, -4.15f, 4.05f, 3.42f, 3.20f, HousePlaster[2], false);
            AlongMarket(curve, "前巷·东货房", 14.85f, -4.40f, 4.75f, 4.6f, 3.80f, HousePlaster[1], false);
            AlongMarket(curve, "前巷·转角院", 21.95f, -4.20f, 4.23f, 3.85f, 4.12f, HousePlaster[5], false);
            PlaceBuilding("茶铺檐廊", TeaFront, TeaYaw, lot => lot.TeaShop());

            PlaceBuilding("盐栈货摊", new Vector2(-24.6f, 25.95f), -12f, lot => lot.MarketShelter(0f, 0f, 3.28f));
            PlaceBuilding("纸铺货摊", new Vector2(-2.3f, 23.8f), 191f, lot => lot.MarketShelter(0f, 0f, 2.72f));
            WorkTable(-22.25f, 31.56f, 1.62f);
            WorkTable(15.4f, 32.22f, 1.34f);
            StoneTrough(1.0f, 24.24f);
            StoneTrough(26.52f, 34.44f);
            PlaceBuilding("陶坊边的车", new Vector2(18.1f, 31.2f), 23f, lot => lot.Cart(0f, 0f));

            Tree(-28.69f, 31.58f, .88f);
            Tree(-29.08f, 37.71f, 1.07f);
            Tree(-23.84f, 20.12f, 1.07f);
            Tree(-11.35f, 19.68f, .86f);
            Tree(28.3f, 24.10f, 1.13f);
            Tree(28.08f, 32.58f, .98f);
            Tree(30.2f, 37.88f, 1.08f);
            Tree(14.6f, 19.46f, .87f);
        }

        private void AlongMarket(Vector2[] curve, string label, float streetX, float setback, float width, float depth,
            float eave, uint wall, bool shopFront)
        {
            int sample = 1;
            while (sample < curve.Length - 1 && curve[sample].x < streetX)
                sample++;

            Vector2 start = curve[sample - 1];
            Vector2 end = curve[sample];
            Vector2 tangent = (end - start).normalized;
            Vector2 side = new Vector2(-tangent.y, tangent.x);
            Vector2 frontage = Vector2.Lerp(start, end, Mathf.InverseLerp(start.x, end.x, streetX)) + side * setback;
            float yaw = -Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;
            PlaceMarketHouse(label, frontage, setback < 0f ? yaw + 180f : yaw, width, depth, eave, wall, shopFront);
        }

        private void MarketHouse(string label, float x, float front, float width, float depth, float eave,
            uint wall, bool shopFront, int? seed = null)
        {
            int location = seed ?? LocationSeed(x, front, 337);
            bool featuredShop = label == "北街·盐栈" || label == "北街·布行" || label == "北街·陶坊" ||
                                label == "北街·杂货铺" || label == "上街·米铺";
            if (featuredShop && VillageArchitectureAssets.TryTimberShop(root, new Vector3(x, 0f, front),
                    width, depth, eave, location))
            {
                float assetDepth = depth * 1.19f;
                ProtectFootprint(x, front + assetDepth * .352f, width * 1.045f, assetDepth, eave * 1.379f);
                ProtectDoorway(x, front, 1.15f, 4.15f);
                ColliderBox(label, new Vector3(x, eave * .5f, front + depth * .5f), new Vector3(width * .96f, eave, depth));
                return;
            }

            var choice = new System.Random(location);
            uint frameTone = choice.Next(4) == 0 ? DoorPanel : Timber;
            int latticeStyle = 1 + choice.Next(3);
            int shutters = choice.Next(3);
            float canopyDepth = .71f + (float)choice.NextDouble() * .44f;
            float center = front + depth * .5f;
            Solid(label, new Vector3(x, eave * .5f - .06f, center), new Vector3(width, eave - .12f, depth), wall);
            Box(new Vector3(x, .23f, center), new Vector3(width + .12f, .45f, depth + .18f), StoneDark);
            Box(new Vector3(x, 2.43f, front - .065f), new Vector3(width + .22f, .21f, .22f), frameTone);
            Box(new Vector3(x, eave - .15f, front - .06f), new Vector3(width + .33f, .24f, .23f), frameTone);

            float doorWidth = Mathf.Clamp(width * (.23f + (float)choice.NextDouble() * .07f), 1.0f, 1.58f);
            float doorX = label == "北街茶铺" ? x : x + ((float)choice.NextDouble() - .5f) * width * .08f;
            ProtectDoorway(doorX, front, doorWidth * .5f + .35f, 4.15f);
            Door(doorX, front - .07f, doorWidth, 1.82f + (float)choice.NextDouble() * .17f, false, 1 + choice.Next(3));
            Box(new Vector3(doorX, .105f, front - .24f), new Vector3(doorWidth + .26f, .20f, .54f), StoneLight);

            foreach (float side in new[] { -1f, 1f })
            {
                float cornerX = x + side * width * .465f;
                Box(new Vector3(cornerX, eave * .5f + .12f, front - .074f),
                    new Vector3(.15f, eave - .25f, .15f), frameTone);
                Box(new Vector3(cornerX, .49f, front - .078f), new Vector3(.21f, .34f, .19f), StoneLight);

                float storefrontX = x + side * width * .282f;
                float clearance = (Mathf.Abs(storefrontX - doorX) - doorWidth * .5f - .10f) * 2f;
                if (shopFront)
                {
                    // Shutters include a frame outside the window width.
                    float windowWidth = Mathf.Min(width * .207f, clearance - .19f);
                    if (windowWidth >= .29f)
                        ShopShutters(storefrontX, front - .10f, windowWidth, shutters);
                }
                else if (clearance >= .29f)
                {
                    Lattice(storefrontX, 1.70f, front - .058f, Mathf.Min(width * .188f, clearance), .80f, latticeStyle);
                }

                float exteriorX = x + side * width * .5f;
                Box(new Vector3(exteriorX, 2.42f, center), new Vector3(.18f, .16f, depth + .05f), Timber);
                Box(new Vector3(exteriorX, eave * .5f, front + depth - .19f),
                    new Vector3(.16f, eave - .28f, .18f), Timber);
                if (eave > 4.3f)
                {
                    SideWindow(exteriorX, 3.38f, front + depth * .58f, side);
                    SideWindow(exteriorX, 3.38f, front + depth * .30f, side);
                }
            }

            if (eave > 4.05f)
            {
                float upperY = Mathf.Min(3.38f, eave - .74f);
                int count = choice.Next(3) == 0 ? 2 : 3;
                for (int i = 0; i < count; i++)
                {
                    float position = x + (i - (count - 1) * .5f) * width * .267f;
                    Lattice(position, upperY, front - .061f, width * .158f, .65f, latticeStyle);
                }
            }

            if (shopFront)
            {
                float canopyWidth = width + .29f + (float)choice.NextDouble() * .36f;
                float canopyEave = 2.39f + (float)choice.NextDouble() * .15f;
                float canopyRise = .27f + (float)choice.NextDouble() * .17f;
                ProtectFootprint(x, front + .10f - canopyDepth * .5f, canopyWidth + .15f,
                    canopyDepth + .15f, canopyEave + canopyRise + .14f);
                LeanTo(x, front + .1f, canopyWidth, canopyDepth, canopyEave, canopyRise);
                float signSide = choice.Next(2) == 0 ? -1f : 1f;
                if (choice.Next(3) != 0)
                    Box(new Vector3(x + signSide * width * .31f, 2.21f, front - canopyDepth * .67f),
                        new Vector3(.43f + (float)choice.NextDouble() * .22f, .26f, .10f), frameTone);
            }

            float roofWidth = width + .59f + (float)choice.NextDouble() * .22f;
            float roofDepth = depth + 1.02f;
            float rise = Mathf.Clamp(width * (.21f + (float)choice.NextDouble() * .06f), .88f, 1.43f);
            bool ornate = eave > 4.60f;
            ProtectFootprint(x, center, roofWidth + (ornate ? .65f : .45f), roofDepth + .15f,
                eave + rise + (ornate ? .64f : .43f));
            HouseRoof(x, center, new Vector2(width, depth), roofWidth, roofDepth, eave, rise, wall, ornate);
        }

        private void TeaShop()
        {
            const float x = 0f;
            const float front = 0f;
            ProtectDoorway(x, front, 1.47f, 4.45f);
            if (VillageArchitectureAssets.TryTeaHouse(root, new Vector3(x, 0f, front), 6.40f, 7.02f, 6.85f))
            {
                ProtectFootprint(x, front + 6.85f * .290f, 6.40f, 6.85f, 7.02f);
                ColliderBox("茶铺·主体", new Vector3(x, 2.6f, front + 2.57f), new Vector3(5.84f, 5.2f, 5.14f));
                ColliderBox("茶铺·前廊", new Vector3(x, .17f, -.61f), new Vector3(6.08f, .34f, 1.38f));
                ColliderBox("茶铺·踏步", new Vector3(x, .085f, -1.36f), new Vector3(2.90f, .17f, .31f));
                Plaque(x, 2.94f, -1.46f, 2.16f, .36f);
                return;
            }

            MarketHouse("北街茶铺", x, front, 6.04f, 5.37f, 5.35f, HousePlaster[5], false,
                LocationSeed(TeaFront.x, TeaFront.y, 337));

            Solid("茶铺·门前石台", new Vector3(x, .125f, -.66f), new Vector3(6.27f, .25f, 1.38f), Stone);
            Solid("茶铺·踏步", new Vector3(x, .067f, -1.44f), new Vector3(3.28f, .134f, .49f), StoneLight);
            ProtectFootprint(x, front - .625f, 6.82f, 1.68f, 3.64f);
            LeanTo(x, front + .15f, 6.67f, 1.55f, 2.94f, .55f);
            Plaque(x, 3.04f, -.10f, 2.2f, .37f);

            foreach (float side in new[] { -1f, 1f })
            {
                float postX = x + side * 2.86f;
                Solid("茶铺·廊柱", new Vector3(postX, 1.58f, -1.16f), new Vector3(.21f, 2.65f, .23f), Timber);
                Box(new Vector3(postX, .33f, -1.16f), new Vector3(.35f, .20f, .34f), StoneDark);
                Beam(new Vector3(postX, 2.57f, -1.14f), new Vector3(postX - side * .40f, 2.89f, -1.15f), .09f, .12f, Timber);
                Lantern(x + side * 2.20f, 2.79f, -1.15f);
            }

            Box(new Vector3(x, 2.92f, -1.19f), new Vector3(5.98f, .18f, .18f), Timber);
            WorkTable(2.20f, -.63f, .87f);
            EarthenJar(-2.32f, .29f, -.64f, .29f, .61f);
            EarthenJar(-1.81f, .29f, -.54f, .20f, .43f);
        }

        private void ShopShutters(float x, float front, float width, int pattern)
        {
            if (VillageArchitectureAssets.TryShutter(root, new Vector3(x, 1.37f, front), width, pattern))
                return;
            Box(new Vector3(x, 1.37f, front), new Vector3(width + .19f, 1.60f, .19f), Timber);
            Box(new Vector3(x, 1.42f, front - .105f), new Vector3(width, 1.41f, .062f), DoorPanel);
            int slats = pattern == 1 ? 7 : pattern == 2 ? 3 : 5;
            for (int i = 0; i < slats; i++)
                Box(new Vector3(x + ((i + .5f) / slats - .5f) * width * .87f, 1.42f, front - .151f),
                    new Vector3(.037f, 1.41f, .047f), Timber);
            Box(new Vector3(x, 1.01f, front - .172f), new Vector3(width + .12f, .10f, .13f), LatticeWood);
            if (pattern == 2)
                Box(new Vector3(x, 1.78f, front - .172f), new Vector3(width + .06f, .076f, .10f), LatticeWood);
        }

        private void SideWindow(float x, float y, float z, float side)
        {
            if (VillageArchitectureAssets.TryWindow(root, new Vector3(x + side * .06f, y, z), .95f, .71f, 1, -side * 90f))
            {
                Box(new Vector3(x + side * .17f, y - .35f, z), new Vector3(.25f, .10f, 1.03f), StoneDark);
                return;
            }
            Box(new Vector3(x + side * .05f, y, z), new Vector3(.18f, .71f, .95f), Timber);
            Box(new Vector3(x + side * .154f, y, z), new Vector3(.055f, .49f, .72f), 0x354342);
            for (int i = -2; i <= 2; i++)
                Box(new Vector3(x + side * .19f, y, z + i * .145f), new Vector3(.068f, .57f, .050f), LatticeWood);
            Box(new Vector3(x + side * .20f, y - .35f, z), new Vector3(.31f, .10f, 1.03f), StoneDark);
        }

        private void LeanTo(float x, float back, float width, float depth, float eave, float rise)
        {
            float front = back - depth;
            float left = x - width * .5f;
            float right = x + width * .5f;
            Vector3 a = new Vector3(left, eave, front);
            Vector3 b = new Vector3(left, eave + rise, back);
            Vector3 c = new Vector3(right, eave + rise, back);
            Vector3 d = new Vector3(right, eave, front);
            Paint(RoofBase).Quad(a, b, c, d, Vector3.up);
            Vector3 thickness = Vector3.down * .052f;
            Paint(RoofLining).Quad(a + thickness, b + thickness, c + thickness, d + thickness, Vector3.down, b - a);

            int channels = Mathf.RoundToInt(width / .30f);
            for (int i = 0; i < channels; i++)
            {
                float fraction = (i + .5f) / channels;
                Beam(Vector3.Lerp(a, d, fraction) + Vector3.up * .034f,
                    Vector3.Lerp(b, c, fraction) + Vector3.up * .032f, .113f, .074f, Pick(RoofTiles));
            }
            Beam(a + thickness, d + thickness, .13f, .135f, RoofRidge);
            Beam(a + thickness, b + thickness, .11f, .10f, RoofRidge);
            Beam(d + thickness, c + thickness, .11f, .10f, RoofRidge);
        }

        private void Gateway(float x, float z, float width, bool closed, bool wallEnds = false)
        {
            ProtectFootprint(x, z, width + 1.80f, 2.49f, 4.62f);
            foreach (float side in new[] { -1f, 1f })
            {
                float post = x + width * .5f * side;
                Solid("老街门·立柱", new Vector3(post, 1.49f, z), new Vector3(.32f, 2.90f, .35f), Timber);
                Box(new Vector3(post, .26f, z), new Vector3(.60f, .49f, wallEnds ? .52f : .62f), StoneDark);
                Box(new Vector3(post, 2.87f, z), new Vector3(.62f, .20f, .59f), Timber);
                Beam(new Vector3(post, 2.33f, z), new Vector3(post - side * .59f, 2.93f, z), .13f, .17f, Timber);
                Lantern(x + width * side * .22f, 2.98f, z - .24f);
            }

            Box(new Vector3(x, 3.09f, z), new Vector3(width + .44f, .23f, .40f), Timber);
            Roof(x, z, width + 1.13f, 2.31f, 3.24f, .91f, true);
            if (!closed)
                return;
            Solid("北街·尽端门板", new Vector3(x, 1.46f, z + .08f), new Vector3(width - .34f, 2.91f, .18f), DoorPanel);
            for (int i = -5; i <= 5; i++)
                Box(new Vector3(x + i * (width - .38f) * .083f, 1.44f, z - .029f),
                    new Vector3(.042f, 2.80f, .043f), Timber);
        }

        private void MarketShelter(float x, float z, float width)
        {
            ProtectFootprint(x, z, width + .15f, 2.00f, 2.80f);
            LeanTo(x, z + .92f, width, 1.82f, 2.35f, .28f);
            foreach (float side in new[] { -1f, 1f })
            {
                float px = x + side * (width * .5f - .16f);
                Solid("街棚·立柱", new Vector3(px, 1.16f, z - .72f), new Vector3(.126f, 2.32f, .136f), Timber);
                Solid("街棚·立柱", new Vector3(px, 1.31f, z + .76f), new Vector3(.128f, 2.62f, .136f), Timber);
                Box(new Vector3(px, .075f, z - .72f), new Vector3(.24f, .15f, .27f), StoneDark);
            }
            WorkTable(x - .02f, z + .17f, width * .73f);
            for (int i = -1; i <= 1; i++)
                EarthenJar(x + i * width * .22f, .82f, z + .18f, Range(.12f, .22f), Range(.24f, .47f));
        }

        private void WorkTable(float x, float z, float width)
        {
            Solid("街巷·旧木案", new Vector3(x, .76f, z), new Vector3(width, .13f, .61f), Timber);
            foreach (float side in new[] { -1f, 1f })
            {
                float leg = x + side * (width * .5f - .13f);
                Box(new Vector3(leg, .34f, z - .20f), new Vector3(.10f, .68f, .107f), Timber);
                Box(new Vector3(leg, .34f, z + .20f), new Vector3(.10f, .68f, .107f), Timber);
                Box(new Vector3(leg, .27f, z), new Vector3(.074f, .073f, .44f), Timber);
            }
        }

        private void EarthenJar(float x, float baseY, float z, float radius, float height)
        {
            uint clay = Pick(JarGlazes);
            Orb(new Vector3(x, baseY + height * .41f, z), new Vector3(radius, height * .41f, radius), clay, 11, 7);
            Orb(new Vector3(x, baseY + height * .81f, z), new Vector3(radius * .65f, height * .20f, radius * .65f), clay, 10, 5);
            Box(new Vector3(x, baseY + height * .96f, z), new Vector3(radius * 1.09f, .04f, radius * 1.09f), Timber);
        }

        private void StoneTrough(float x, float z)
        {
            const float span = 1.32f;
            Solid("老街·石槽", new Vector3(x, .22f, z), new Vector3(span, .44f, .66f), StoneDark);
            Box(new Vector3(x, .41f, z), new Vector3(span - .15f, .10f, .50f), Water);
            foreach (float side in new[] { -1f, 1f })
            {
                Box(new Vector3(x, .51f, z + side * .265f), new Vector3(span + .07f, .17f, .15f), StoneLight);
                Box(new Vector3(x + side * .60f, .51f, z), new Vector3(.15f, .17f, .49f), Stone);
            }
        }

        private void Cart(float x, float z)
        {
            Box(new Vector3(x, .62f, z), new Vector3(.95f, .12f, 1.30f), Timber);
            ColliderBox("街巷·手推车", new Vector3(x, .42f, z), new Vector3(1.15f, .84f, 1.35f));
            foreach (float side in new[] { -1f, 1f })
            {
                float wheel = x + side * .48f;
                Box(new Vector3(wheel, .83f, z), new Vector3(.08f, .37f, 1.35f), DoorPanel);
                Beam(new Vector3(wheel, .65f, z - .23f), new Vector3(wheel + side * .13f, .78f, z - 1.42f), .08f, .09f, Timber);
                for (int spoke = 0; spoke < 8; spoke++)
                {
                    float angle = Mathf.PI * .25f * spoke;
                    Vector3 center = new Vector3(wheel + side * .13f, .34f, z + .11f);
                    Vector3 edge = center + new Vector3(0f, Mathf.Sin(angle) * .32f, Mathf.Cos(angle) * .32f);
                    float next = angle + Mathf.PI * .25f;
                    Vector3 adjacent = center + new Vector3(0f, Mathf.Sin(next) * .32f, Mathf.Cos(next) * .32f);
                    Beam(center, edge, .044f, .045f, Timber);
                    Beam(edge, adjacent, .066f, .058f, RoofLining);
                }
            }
        }
    }
}
