using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using MaterialKind = VillageMaterials.Kind;

public static partial class VillageGeometry
{
    public const float HalfWidth = 33f;
    public const float SouthLimit = -28.75f;
    public const float NorthLimit = 111f;

    public static void Build(Transform root)
    {
        new Builder(root).Build();
    }

    private sealed partial class Builder
    {
        private readonly Transform root;
        private readonly Dictionary<uint, Surface> surfaces = new Dictionary<uint, Surface>();
        private readonly VillageMaterials materials;
        private readonly Dictionary<uint, Material> sharedMaterials;
        private readonly System.Random random = new System.Random(51390);

        private const uint Grass = 0x849773;
        private const uint Earth = 0x9A8D6C;
        private const uint Gravel = 0xB4A78A;
        private const uint Stone = 0x7D8580;
        private const uint StoneDark = 0x5C6B66;
        private const uint StoneLight = 0xA7A396;
        private const uint Plaster = 0xE1DED1;
        private const uint Timber = 0x594437;
        private const uint Vermilion = 0x783E36;
        private const uint RoofBase = 0x474947;
        private const uint RoofRidge = 0x585953;
        private const uint RoofLining = 0x40372E;
        private const uint Gold = 0xC79956;
        private const uint Water = 0x47635B;
        private const uint Bark = 0x705946;
        private const uint DoorPanel = 0x755246;
        private const uint LatticeWood = 0xA0785A;
        private const uint PaintedBeam = 0x894D45;
        private const uint PaintedBackdrop = 0xB9614E;
        private const uint HillCool = 0x758475;
        private const uint HillDark = 0x657761;
        private const uint HillWarm = 0x898E75;
        private const uint HillMoss = 0x6C7B64;
        private static readonly uint[] RoofTiles = { 0x55554F, 0x62625D, 0x6A6860, 0x4D504D };
        private static readonly uint[] Paving = { 0xA8A795, 0xB3ADA0, 0xA5A193, 0xB9B1A2 };
        private static readonly uint[] Leaves = { 0x3C5039, 0x4D6143, 0x59694A, 0x677456 };
        private static readonly uint[] HousePlaster = { 0xD9D5C7, 0xCBCDBE, 0xDFD9CB, 0xD6D3C0, 0xCCCBBA, 0xD5D2C6, 0xDCD7C5 };

        public Builder(Transform root) : this(root, new VillageMaterials(), new Dictionary<uint, Material>()) { }

        private Builder(Transform root, VillageMaterials materials, Dictionary<uint, Material> sharedMaterials)
        {
            this.root = root;
            this.materials = materials;
            this.sharedMaterials = sharedMaterials;
        }

        public void Build()
        {
            Terrain();
            Courtyards();
            Hall();
            Stage();
            Bridge();

            PlaceHouse("河畔民居", new Vector2(-17f, -.8f), -11f, 5.2f, 4.2f, 3.15f, HousePlaster[0]);
            PlaceHouse("瓦屋", new Vector2(-18f, 7.1f), 37f, 4.2f, 4.1f, 2.9f, HousePlaster[1]);
            PlaceHouse("村舍", new Vector2(-.3f, 17.7f), -62f, 5.3f, 4.5f, 3.0f, HousePlaster[2]);
            PlaceHouse("东巷民居", new Vector2(18f, 2.1f), 24f, 4.8f, 4.2f, 3.15f, HousePlaster[3]);
            PlaceHouse("坡地村舍", new Vector2(19.6f, 15.6f), 57f, 4.5f, 4.6f, 3.05f, HousePlaster[4]);
            PlaceHouse("南岸老屋", new Vector2(-10.2f, -16f), 161f, 4.7f, 3.6f, 2.8f, HousePlaster[5]);
            PlaceHouse("南岸瓦房", new Vector2(11.6f, -17.8f), 196f, 5.1f, 4f, 2.75f, HousePlaster[6]);

            Garden();
            NorthStreet();
            Expansion();
            FlushMeshes();
        }

        private void Terrain()
        {
            const float terrainWidth = HalfWidth * 2f + .4f;
            const float northBank = -4.70f;
            const float northEdge = NorthLimit + .25f;
            const float southEdge = SouthLimit - .15f;
            const float southBank = -9.10f;
            Solid("村北地面", new Vector3(0f, -.24f, (northEdge + northBank) * .5f),
                new Vector3(terrainWidth, .48f, northEdge - northBank), Grass);
            Solid("村南地面", new Vector3(0f, -.24f, (southEdge + southBank) * .5f),
                new Vector3(terrainWidth, .48f, southBank - southEdge), Grass);
            Solid("河床", new Vector3(0f, -1.32f, -7f), new Vector3(terrainWidth, .40f, 4.4f), Earth);

            const float northFieldEnd = NorthLimit + 26f;
            const float southFieldEnd = -60.2f;
            float coreHalfWidth = terrainWidth * .5f;
            Box(new Vector3(0f, -.32f, (northEdge + northFieldEnd) * .5f),
                new Vector3(terrainWidth, .64f, northFieldEnd - northEdge), Grass);
            Box(new Vector3(0f, -.32f, (southEdge + southFieldEnd) * .5f),
                new Vector3(terrainWidth, .64f, southEdge - southFieldEnd), Grass);
            BuildSideTerrain(coreHalfWidth, northBank, southBank, northFieldEnd, southFieldEnd);

            for (int i = 0; i < 68; i++)
            {
                float x = -55.25f + i * 1.65f;
                RiverStone(x, -4.72f, coreHalfWidth);
                RiverStone(x + .27f, -9.32f, coreHalfWidth);
            }

            for (int i = 0; i < 12; i++)
            {
                float x = -48f + i * 8.5f;
                float northZ = Range(NorthLimit + 11f, NorthLimit + 23f);
                uint northColor = i % 2 == 0 ? HillCool : HillDark;
                uint southColor = i % 2 == 0 ? HillWarm : HillMoss;
                Hill(new Vector3(x, -2.6f, northZ), new Vector3(Range(7f, 16f), Range(4f, 10f), Range(5f, 12f)), northColor);
                Hill(new Vector3(x, -3f, -33f - Range(0f, 13f)), new Vector3(Range(7f, 18f), Range(3f, 8f), 9f), southColor);
            }

            float sideCenter = (NorthLimit + SouthLimit) * .5f;
            float sideSpan = NorthLimit - SouthLimit + .5f;
            ColliderBox("西侧边界", new Vector3(-HalfWidth, 1.5f, sideCenter), new Vector3(.44f, 4f, sideSpan));
            ColliderBox("东侧边界", new Vector3(HalfWidth, 1.5f, sideCenter), new Vector3(.44f, 4f, sideSpan));
            ColliderBox("北侧边界", new Vector3(0f, 1.5f, NorthLimit), new Vector3(terrainWidth, 4f, .44f));
            ColliderBox("南侧边界", new Vector3(0f, 1.5f, SouthLimit), new Vector3(terrainWidth, 4f, .44f));

            const float bridgeOpening = 1.63f;
            float guardCenter = (HalfWidth + bridgeOpening) * .5f;
            float guardLength = HalfWidth - bridgeOpening + .22f;
            foreach (float bank in new[] { -4.73f, -9.34f })
            {
                ColliderBox("石砌驳岸", new Vector3(-guardCenter, .45f, bank), new Vector3(guardLength, 1.4f, .18f));
                ColliderBox("石砌驳岸", new Vector3(guardCenter, .45f, bank), new Vector3(guardLength, 1.4f, .18f));
            }
        }

        private void RiverStone(float x, float z, float coreHalfWidth)
        {
            if (Mathf.Abs(x) < 1.7f)
                return;

            uint coping = Pick(Paving);
            if (Mathf.Abs(x) > coreHalfWidth + .15f)
                return;

            Box(new Vector3(x, -.31f, z), new Vector3(1.63f, .65f, .43f), StoneDark);
            Box(new Vector3(x, .13f, z), new Vector3(1.58f, .24f, .50f), coping);
        }

        private void Courtyards()
        {
            Pave(-9f, 5.8f, 10.3f, 6.5f);
            Pave(10f, 4.3f, 8.5f, 6.1f);
            PaveCurve("宗祠前横巷", 2.2f, new Vector2(-15f, 3.45f), new Vector2(-8.8f, 4.1f),
                new Vector2(-4.2f, 2.8f), new Vector2(.4f, 3.45f), new Vector2(5.7f, 3.9f), new Vector2(13.5f, 4.45f));
            PaveCurve("南岸巷", 2.5f, new Vector2(0f, -10.35f), new Vector2(.12f, -13f),
                new Vector2(-2.15f, -16.2f), new Vector2(-2.9f, -20.2f), new Vector2(-.8f, -24.2f));
            PaveCurve("南岸滨河支巷", 1.65f, new Vector2(-17.3f, -13.2f), new Vector2(-10f, -12.1f),
                new Vector2(-5.1f, -13.15f), new Vector2(.1f, -12.9f), new Vector2(6.2f, -12.7f), new Vector2(17.2f, -14.85f));
            PaveCurve("北岸滨河巷", 1.65f, new Vector2(-22.9f, -2.9f), new Vector2(-15.6f, -3.35f),
                new Vector2(-8.7f, -2.95f), new Vector2(-2.9f, -3.65f), new Vector2(1.9f, -3.35f),
                new Vector2(8.3f, -2.6f), new Vector2(13.5f, -3.15f), new Vector2(23.2f, -2.8f));
            ProtectPassage(new Vector2(-19.67f, 4.88f), new Vector2(-15f, 3.45f), .60f);
            ProtectPassage(new Vector2(17.06f, 13.95f), new Vector2(13.50f, 4.45f), .60f);
        }

        private void Pave(float x, float z, float width, float length, float heightOffset = 0f)
        {
            root.GetComponent<VillageFooting>()?.AddStonePath(x, z, width, length);
            Vector2[] court = PavingRectangle(x, z, width, length);
            LayFreePaving(this, court, Gravel, .021f + heightOffset);
            int across = Mathf.Max(2, Mathf.RoundToInt(width / .8f));
            int along = Mathf.Max(2, Mathf.RoundToInt(length / .65f));
            float dx = width / across;
            float dz = length / along;

            for (int row = 0; row < along; row++)
            {
                for (int column = 0; column < across; column++)
                {
                    float px = x - width * .5f + (column + .5f) * dx;
                    float pz = z - length * .5f + (row + .5f) * dz;
                    LayFreePaving(this, PavingRectangle(px, pz, dx - .027f, dz - .037f),
                        Pick(Paving), .0355f + heightOffset);
                }
            }
            HoldPavingArea(court);
        }

        private static Vector2[] PavingRectangle(float x, float z, float width, float length)
        {
            float left = x - width * .5f;
            float right = x + width * .5f;
            float near = z - length * .5f;
            float far = z + length * .5f;
            return new[] { new Vector2(left, near), new Vector2(left, far), new Vector2(right, far), new Vector2(right, near) };
        }

        private void Hall()
        {
            const float x = -9f;
            const float z = 13f;
            const float front = 9.69f;
            ProtectFootprint(x, z, 12.1f, 7.7f, 7.45f);
            ProtectDoorway(x, front, 2.7f, 5.60f);
            Solid("祠堂基座", new Vector3(x, .25f, z), new Vector3(11.0f, .50f, 7.25f), Stone);
            Solid("祠堂", new Vector3(x, 2.32f, z + .35f), new Vector3(9.70f, 3.65f, 5.45f), Plaster);
            Box(new Vector3(x, .61f, z), new Vector3(10.8f, .18f, 7.34f), StoneLight);
            Stairs(x, 9.42f, 5.40f, 4, .138f, .27f);
            Box(new Vector3(x, 3.86f, front), new Vector3(10.35f, .33f, .44f), Timber);
            Box(new Vector3(x, 3.57f, front - .11f), new Vector3(10.05f, .115f, .16f), Gold);

            foreach (float offset in new[] { -4.55f, -1.62f, 1.62f, 4.55f })
            {
                float px = x + offset;
                Box(new Vector3(px, 2.2f, front), new Vector3(.29f, 3.22f, .36f), Vermilion);
                Box(new Vector3(px, .72f, front), new Vector3(.47f, .24f, .52f), StoneDark);
                if (VillageArchitectureAssets.TryBracket(root, new Vector3(px, 3.48f, front - .02f),
                    new Vector3(.88f, .55f, .74f)))
                    continue;
                for (int j = 0; j < 3; j++)
                    Box(new Vector3(px, 3.31f + j * .16f, front - .02f), new Vector3(.48f + j * .19f, .14f, .53f + j * .20f), Timber);
            }

            const float wallFace = 10.60f;
            Door(x, wallFace, 1.83f, 2.45f, true);
            Lattice(x - 2.66f, 2.47f, wallFace, 1.52f, 1.15f);
            Lattice(x + 2.66f, 2.47f, wallFace, 1.52f, 1.15f);
            Plaque(x, 3.31f, front - .25f, 2.35f, .43f);
            Lantern(x - 3.66f, 3.53f, front - .49f);
            Lantern(x + 3.66f, 3.53f, front - .49f);

            Roof(x, z, 11.45f, 7.50f, 3.95f, 2.0f, true);
            Roof(x, z + .30f, 8.40f, 5.50f, 5.20f, 1.60f, true);
            Drum(x - 3.3f, 8.15f);
            Drum(x + 3.3f, 8.15f);
        }

        private void Stage()
        {
            const float x = 10f;
            const float z = 10f;
            ProtectFootprint(x, z, 9.05f, 6.65f, 6.31f);
            ProtectDoorway(x, 7.44f, 1.70f, 3.15f);
            Solid("戏台基座", new Vector3(x, .36f, z), new Vector3(7.55f, .72f, 5.65f), Stone);
            Box(new Vector3(x, .78f, z), new Vector3(7.72f, .14f, 5.77f), Timber);
            Stairs(x, 7.15f, 3.40f, 5, .145f, .24f);
            Solid("戏台背墙", new Vector3(x, 2.35f, 12.38f), new Vector3(7.25f, 3.22f, .28f), Plaster);
            Box(new Vector3(x, 2.32f, 12.205f), new Vector3(5.9f, 2.8f, .06f), PaintedBackdrop);
            Box(new Vector3(x, 3.75f, 12.165f), new Vector3(6.05f, .25f, .09f), Gold);
            Box(new Vector3(x, 1.62f, 12.156f), new Vector3(1.86f, 1.55f, .07f), 0x765041);
            Box(new Vector3(x, 2.83f, 12.152f), new Vector3(2.11f, .92f, .07f), 0x9B634B);

            for (int i = 0; i < 11; i++)
                Box(new Vector3(x - 2.76f + i * .55f, 2.35f, 12.11f), new Vector3(.052f, 2.52f, .05f), PaintedBeam);

            foreach (float side in new[] { -1f, 1f })
            {
                float edge = x + side * 3.37f;
                Solid("戏台立柱", new Vector3(edge, 2.28f, 7.44f), new Vector3(.34f, 3.29f, .37f), Vermilion);
                Box(new Vector3(edge, .92f, 7.44f), new Vector3(.50f, .24f, .51f), StoneDark);
                Box(new Vector3(edge, 2.24f, 12.14f), new Vector3(.31f, 3.18f, .38f), Timber);
                Box(new Vector3(edge, 3.71f, z), new Vector3(.32f, .27f, 5.48f), Timber);
                VillageArchitectureAssets.TryBracket(root, new Vector3(edge, 3.61f, 7.44f), new Vector3(.87f, .49f, .71f));
                Box(new Vector3(x + side * 2.42f, 2.86f, 7.95f), new Vector3(.41f, 1.43f, .08f), 0xA75543);
                Lantern(x + side * 2.7f, 3.44f, 7.22f);
            }

            Box(new Vector3(x, 3.63f, 7.39f), new Vector3(7.52f, .32f, .34f), Timber);
            Plaque(x, 3.23f, 7.20f, 2.28f, .42f);
            Roof(x, z, 8.37f, 6.43f, 3.91f, 1.75f, true);
        }

        private void House(string label, float x, float z, float width, float depth, float height, uint wall, int seed)
        {
            var choice = new System.Random(seed);
            uint trim = choice.Next(3) == 0 ? DoorPanel : Timber;
            Solid(label, new Vector3(x, (height - .12f) * .5f, z), new Vector3(width, height - .12f, depth), wall);
            Box(new Vector3(x, .16f, z), new Vector3(width + .12f, .31f, depth + .12f), Stone);
            float front = z - depth * .5f - .055f;
            Box(new Vector3(x, height - .12f, front), new Vector3(width + .26f, .22f, .17f), trim);

            float doorX = x + ((float)choice.NextDouble() - .5f) * .35f;
            float doorWidth = .93f + (float)choice.NextDouble() * .22f;
            Door(doorX, front, doorWidth, 1.63f + (float)choice.NextDouble() * .20f, false, 1 + choice.Next(3));
            float windowY = 1.57f + (float)choice.NextDouble() * .28f;
            int lattice = 1 + choice.Next(3);
            Lattice(x - width * .29f, windowY, front, width * .18f, .67f, lattice);
            if (choice.Next(4) != 0)
                Lattice(x + width * .29f, windowY + .04f, front, width * .17f, .74f, lattice);

            Box(new Vector3(doorX, .13f, front - .26f), new Vector3(doorWidth + .38f, .24f, .54f), StoneLight);
            if (choice.Next(3) == 0)
                LeanTo(doorX, front + .15f, doorWidth + 1.19f, .72f, 2.33f, .24f);
            float roofWidth = width + .72f + (float)choice.NextDouble() * .29f;
            float roofDepth = depth + 1.1f;
            float rise = height * (.35f + (float)choice.NextDouble() * .10f);
            ProtectFootprint(x, z, roofWidth + .38f, roofDepth + .15f, height + rise + .43f);
            ProtectDoorway(doorX, front, doorWidth * .5f + .32f, 4.2f);
            HouseRoof(x, z, new Vector2(width, depth), roofWidth, roofDepth, height, rise, wall);
        }

        private void Bridge()
        {
            const float center = -7f;
            const float length = 7.05f;
            const float halfWidth = 1.48f;
            const int pieces = 22;
            ProtectPassage(new Vector2(0f, center - length * .5f), new Vector2(0f, center + length * .5f), halfWidth);
            var walkable = new Surface();

            for (int i = 0; i < pieces; i++)
            {
                float z0 = center - length * .5f + length * i / pieces;
                float z1 = center - length * .5f + length * (i + 1) / pieces;
                float h0 = BridgeHeight(z0, center, length);
                float h1 = BridgeHeight(z1, center, length);
                Vector3 a = new Vector3(-halfWidth, h0, z0);
                Vector3 b = new Vector3(-halfWidth, h1, z1);
                Vector3 c = new Vector3(halfWidth, h1, z1);
                Vector3 d = new Vector3(halfWidth, h0, z0);
                walkable.Quad(a, b, c, d, Vector3.up);

                for (int j = 0; j < 4; j++)
                {
                    float left = -halfWidth + j * .74f;
                    float right = left + .74f;
                    Paint(Pick(Paving)).Quad(new Vector3(left, h0, z0), new Vector3(left, h1, z1),
                        new Vector3(right, h1, z1), new Vector3(right, h0, z0), Vector3.up);
                }

                foreach (float side in new[] { -1f, 1f })
                {
                    float x = side * halfWidth;
                    BridgeFace(x, z0, z1, h0, h1, center, i);
                    Beam(new Vector3(x, h0 + .42f, z0), new Vector3(x, h1 + .42f, z1), .105f, .10f, StoneLight);

                    if (i % 3 == 0)
                    {
                        Box(new Vector3(x, h0 + .24f, z0), new Vector3(.18f, .50f, .18f), Stone);
                        Box(new Vector3(x, h0 + .51f, z0), new Vector3(.23f, .095f, .23f), StoneLight);
                    }
                }

                float lower0 = BridgeArchUnderside(z0, center);
                float lower1 = BridgeArchUnderside(z1, center);
                Paint(StoneDark).Quad(new Vector3(-halfWidth, lower0, z0), new Vector3(-halfWidth, lower1, z1),
                    new Vector3(halfWidth, lower1, z1), new Vector3(halfWidth, lower0, z0), Vector3.down);
            }

            GameObject slope = Child("石拱桥路面");
            slope.AddComponent<MeshCollider>().sharedMesh = walkable.ToMesh("石拱桥碰撞网格");
            ColliderBox("桥侧护栏", new Vector3(-halfWidth, .76f, center), new Vector3(.18f, 1.35f, 6.97f));
            ColliderBox("桥侧护栏", new Vector3(halfWidth, .76f, center), new Vector3(.18f, 1.35f, 6.97f));
            Box(new Vector3(0f, -.22f, -4.42f), new Vector3(3.04f, .40f, .49f), StoneDark);
            Box(new Vector3(0f, -.22f, -9.62f), new Vector3(3.04f, .40f, .49f), StoneDark);
        }

        private static float BridgeHeight(float z, float center, float length)
        {
            float halfWave = Mathf.Clamp01((z - center) / length + .5f);
            return .015f + .84f * Mathf.Sin(halfWave * Mathf.PI);
        }

        private void BridgeFace(float x, float z0, float z1, float deck0, float deck1, float center, int course)
        {
            Vector3 outward = Vector3.right * Mathf.Sign(x);
            float lower0 = BridgeArchUnderside(z0, center);
            float lower1 = BridgeArchUnderside(z1, center);
            float upper0 = Mathf.Min(deck0 - .05f, lower0 + .17f);
            float upper1 = Mathf.Min(deck1 - .05f, lower1 + .17f);

            Paint(Stone).Quad(new Vector3(x, lower0, z0), new Vector3(x, lower1, z1),
                new Vector3(x, deck1, z1), new Vector3(x, deck0, z0), outward);

            // Projects slightly from the spandrel, like a course of cut arch stones.
            x += outward.x * .023f;
            Paint(course % 3 == 0 ? StoneLight : StoneDark).Quad(
                new Vector3(x, lower0 - .015f, z0), new Vector3(x, lower1 - .015f, z1),
                new Vector3(x, upper1, z1), new Vector3(x, upper0, z0), outward);
        }

        private static float BridgeArchUnderside(float z, float center)
        {
            float span = (z - center) / 2.34f;
            return -.52f + 1.13f * Mathf.Sqrt(Mathf.Max(0f, 1f - span * span));
        }

        // The wall cap meets the normalized rafter profile of the imported water-town roof.
        private static readonly Vector2[] RafterProfile =
        {
            new Vector2(0f, .34375f), new Vector2(.083291f, .203667f), new Vector2(.185993f, .006189f),
            new Vector2(.288696f, -.173940f), new Vector2(.391398f, -.332614f), new Vector2(.494100f, -.458333f)
        };

        private void HouseRoof(float x, float z, Vector2 footprint, float width, float depth, float eave, float rise,
            uint wallTint, bool ornament = false)
        {
            if (!Roof(x, z, width, depth, eave, rise, ornament))
                return;

            float baseY = eave - .12f;
            float span = footprint.y * .5f / depth;
            float height = rise + .22f;
            float originY = eave + height * .5f - .062f;
            var plaster = Paint(wallTint);

            for (int i = 1; i < RafterProfile.Length; i++)
            {
                Vector2 inside = RafterProfile[i - 1];
                Vector2 outside = RafterProfile[i];
                float edge = Mathf.Min(outside.x, span);
                float y0 = originY + inside.y * height;
                float y1 = originY + Mathf.Lerp(inside.y, outside.y, Mathf.InverseLerp(inside.x, outside.x, edge)) * height;
                foreach (int side in new[] { -1, 1 })
                {
                    float wallX = x + side * footprint.x * .5f;
                    foreach (int roofHalf in new[] { -1, 1 })
                    {
                        float z0 = z + roofHalf * inside.x * depth;
                        float z1 = z + roofHalf * edge * depth;
                        plaster.Quad(new Vector3(wallX, baseY, z0), new Vector3(wallX, y0, z0),
                            new Vector3(wallX, y1, z1), new Vector3(wallX, baseY, z1), Vector3.right * side);
                    }
                }

                if (edge >= span)
                {
                    float left = x - footprint.x * .5f;
                    float right = x + footprint.x * .5f;
                    foreach (int face in new[] { -1, 1 })
                    {
                        float wallZ = z + face * footprint.y * .5f;
                        plaster.Quad(new Vector3(left, baseY, wallZ), new Vector3(left, y1, wallZ),
                            new Vector3(right, y1, wallZ), new Vector3(right, baseY, wallZ), Vector3.forward * face);
                    }
                    break;
                }
            }
        }

        private bool Roof(float x, float z, float width, float depth, float eave, float rise, bool ornament)
        {
            const int eaveSegments = 14;
            var sections = new[] { 0f, .20f, .44f, .69f, 1f };
            int channels = Mathf.RoundToInt(width / (ornament ? .26f : .28f));
            if (!ornament && VillageArchitectureAssets.TryRoof(root, new Vector3(x, eave, z), width, depth, rise))
            {
                // Keep the shared seed at the same position for the following buildings and tree placements.
                for (int i = 0; i < 2 * (sections.Length - 1) * channels; i++)
                    random.Next(RoofTiles.Length);
                return true;
            }
            Vector3 liningDrop = Vector3.down * .035f;

            foreach (float side in new[] { -1f, 1f })
            {
                for (int i = 0; i < sections.Length - 1; i++)
                {
                    float t0 = sections[i];
                    float t1 = sections[i + 1];
                    Vector3 a = RoofPoint(x, z, eave, rise, width, depth, -.5f, t0, side);
                    Vector3 b = RoofPoint(x, z, eave, rise, width, depth, -.5f, t1, side);
                    Vector3 c = RoofPoint(x, z, eave, rise, width, depth, .5f, t1, side);
                    Vector3 d = RoofPoint(x, z, eave, rise, width, depth, .5f, t0, side);

                    // Follow the curled eaves on both faces so the roof base stays below the tile channels.
                    for (int panel = 0; panel < eaveSegments; panel++)
                    {
                        float u0 = panel / (float)eaveSegments - .5f;
                        float u1 = (panel + 1) / (float)eaveSegments - .5f;
                        Vector3 topA = RoofPoint(x, z, eave, rise, width, depth, u0, t0, side);
                        Vector3 topB = RoofPoint(x, z, eave, rise, width, depth, u0, t1, side);
                        Vector3 topC = RoofPoint(x, z, eave, rise, width, depth, u1, t1, side);
                        Vector3 topD = RoofPoint(x, z, eave, rise, width, depth, u1, t0, side);
                        Paint(RoofBase).Quad(topA, topB, topC, topD, Vector3.up);
                        Paint(RoofLining).Quad(topA + liningDrop, topB + liningDrop, topC + liningDrop, topD + liningDrop,
                            Vector3.down, topB - topA);
                    }

                    Paint(RoofRidge).Quad(a, b, b + liningDrop, a + liningDrop, Vector3.left);
                    Paint(RoofRidge).Quad(d, c, c + liningDrop, d + liningDrop, Vector3.right);

                    for (int channel = 0; channel < channels; channel++)
                    {
                        float offset = (channel + .5f) / channels - .5f;
                        Vector3 endA = RoofPoint(x, z, eave, rise, width, depth, offset, t0, side);
                        Vector3 endB = RoofPoint(x, z, eave, rise, width, depth, offset, t1, side);
                        RoofTileChannel(endA, endB, width / channels * .46f, Pick(RoofTiles), i == 0);
                    }

                    Vector3 center = new Vector3(x, eave - .27f, z);
                    Paint(RoofRidge).Triangle(a, b, new Vector3(a.x, center.y, center.z), Vector3.left);
                    Paint(RoofRidge).Triangle(d, c, new Vector3(d.x, center.y, center.z), Vector3.right);
                }

                for (int i = 0; i < eaveSegments; i++)
                {
                    float u0 = i / (float)eaveSegments - .5f;
                    float u1 = (i + 1) / (float)eaveSegments - .5f;
                    Vector3 a = RoofPoint(x, z, eave, rise, width, depth, u0, 0f, side);
                    Vector3 b = RoofPoint(x, z, eave, rise, width, depth, u1, 0f, side);
                    Beam(a, b, .14f, .18f, RoofRidge, .009f);
                }
            }

            float ridgeline = eave + rise + .07f;
            Box(new Vector3(x, ridgeline, z), new Vector3(width * .99f, .19f, .28f), RoofRidge);

            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 end = new Vector3(x + side * width * .47f, ridgeline, z);
                Vector3 tip = end + new Vector3(side * .32f, ornament ? .31f : .16f, 0f);
                Beam(end, tip, .19f, .20f, RoofRidge, .10f);
                if (ornament)
                    Orb(tip + Vector3.up * .055f, new Vector3(.125f, .15f, .10f), RoofRidge, 6, 3);
            }
            return false;
        }

        private void RoofTileChannel(Vector3 start, Vector3 end, float width, uint tint, bool eaveCap)
        {
            // Segments use the exact same cross section at their shared seam.
            Vector3 across = Vector3.right * (width * .5f);
            Vector3 height = Vector3.up * .076f;
            Surface tile = Paint(tint);
            tile.Quad(start - across + height, end - across + height,
                end + across + height, start + across + height, Vector3.up);
            tile.Quad(start - across, end - across, end - across + height, start - across + height, Vector3.left);
            tile.Quad(start + across, end + across, end + across + height, start + across + height, Vector3.right);
            if (eaveCap)
                tile.Quad(start - across, start + across, start + across + height,
                    start - across + height, start - end);
        }

        private static Vector3 RoofPoint(float x, float z, float eave, float rise, float width, float depth, float offset, float t, float side)
        {
            float curled = Mathf.Pow(Mathf.Abs(2f * offset), 5f) * (1f - t) * .27f;
            return new Vector3(x + width * offset, eave + rise * (t * t * .75f + t * .25f) + curled, z + side * depth * .5f * (1f - t));
        }

        private void Stairs(float x, float front, float width, int count, float rise, float depth)
        {
            for (int i = 0; i < count; i++)
            {
                float height = (i + 1) * rise;
                Vector3 position = new Vector3(x, height * .5f, front - depth * (count - 1 - i));
                Solid("石阶", position, new Vector3(width - .10f * i, height, depth + .065f), i % 2 == 0 ? StoneLight : Stone);
            }
        }

        private void Door(float x, float z, float width, float height, bool ceremonial, int pattern = 0)
        {
            float baseY = ceremonial ? .62f : .31f;
            if (VillageArchitectureAssets.TryDoor(root, new Vector3(x, baseY + height * .5f, z), width, height, ceremonial, pattern))
                return;
            Box(new Vector3(x, baseY + height * .5f, z - .04f), new Vector3(width, height, .13f), Timber);
            Box(new Vector3(x, baseY + height * .5f, z - .118f), new Vector3(width - .17f, height - .21f, .053f), ceremonial ? Vermilion : DoorPanel);
            Box(new Vector3(x, baseY + height * .5f, z - .152f), new Vector3(.037f, height - .12f, .026f), Timber);
            if (pattern == 1)
            {
                for (int i = -2; i <= 2; i++)
                    Box(new Vector3(x + i * width * .137f, baseY + height * .5f, z - .149f),
                        new Vector3(.018f, height * .86f, .022f), RoofLining);
            }
            else if (pattern == 2 || pattern == 3)
            {
                uint carpentry = pattern == 2 ? Timber : LatticeWood;
                foreach (float panel in new[] { .27f, .74f })
                    Box(new Vector3(x, baseY + height * panel, z - .153f),
                        new Vector3(width * .79f, .074f, .035f), carpentry);
            }
            Box(new Vector3(x - .13f, baseY + height * .48f, z - .164f), new Vector3(.065f, .086f, .03f), Gold);
            Box(new Vector3(x + .13f, baseY + height * .48f, z - .164f), new Vector3(.065f, .086f, .03f), Gold);
        }

        private void Lattice(float x, float y, float z, float width, float height, int pattern = 0)
        {
            if (VillageArchitectureAssets.TryWindow(root, new Vector3(x, y, z), width, height, pattern))
                return;
            Box(new Vector3(x, y, z - .055f), new Vector3(width, height, .12f), Timber);
            Box(new Vector3(x, y, z - .122f), new Vector3(width * .80f, height * .78f, .024f), 0x354342);

            int columns = pattern == 1 ? 3 : pattern == 2 ? 6 : 5;
            for (int i = 0; i < columns; i++)
                Box(new Vector3(x + ((i + .5f) / columns - .5f) * width * .65f, y, z - .145f),
                    new Vector3(.043f, height * .83f, .037f), LatticeWood);

            int rows = pattern == 3 ? 4 : pattern == 1 ? 2 : 3;
            for (int i = 0; i < rows; i++)
                Box(new Vector3(x, y + ((i + .5f) / rows - .5f) * height * .72f, z - .148f),
                    new Vector3(width * .82f, .044f, .035f), LatticeWood);
        }

        private void Plaque(float x, float y, float z, float width, float height)
        {
            Box(new Vector3(x, y, z), new Vector3(width, height, .10f), Timber);
            Box(new Vector3(x, y, z - .058f), new Vector3(width - .15f, height - .12f, .025f), 0x455B54);
            Box(new Vector3(x, y + height * .38f, z - .075f), new Vector3(width - .12f, .026f, .025f), Gold);
            Box(new Vector3(x, y - height * .38f, z - .075f), new Vector3(width - .12f, .026f, .025f), Gold);
        }

        private void Lantern(float x, float y, float z)
        {
            Beam(new Vector3(x, y + .27f, z), new Vector3(x, y - .02f, z), .036f, .039f, Timber);
            if (VillageArchitectureAssets.TryLantern(root, new Vector3(x, y, z)))
                return;
            Orb(new Vector3(x, y - .22f, z), new Vector3(.215f, .245f, .215f), 0xCE6B45, 9, 5);
            Box(new Vector3(x, y - .02f, z), new Vector3(.22f, .061f, .22f), Gold);
            Box(new Vector3(x, y - .415f, z), new Vector3(.22f, .055f, .22f), Gold);
            Box(new Vector3(x, y - .51f, z), new Vector3(.048f, .18f, .048f), 0xA43C2A);
        }

        private void Drum(float x, float z)
        {
            Box(new Vector3(x, .244f, z), new Vector3(.56f, .49f, .56f), Stone);
            Orb(new Vector3(x, .44f, z), new Vector3(.42f, .28f, .28f), StoneLight, 9, 4);
            Box(new Vector3(x, .083f, z), new Vector3(.81f, .16f, .76f), StoneDark);
        }

        private void Garden()
        {
            Tree(-14.1f, 2.1f, 1.18f);
            Tree(-5.3f, 15.4f, .79f);
            Tree(-13.9f, 17.9f, 1.05f);
            Tree(4.2f, 12.6f, 1.17f);
            Tree(14.9f, 6.4f, .91f);
            Tree(13.7f, -1.2f, 1.03f);
            Tree(-5.7f, -12.9f, 1.12f);
            Tree(5.4f, -11.0f, .94f);
            Tree(6.4f, -17.9f, 1.03f);

            for (int i = 0; i < 12; i++)
            {
                float x = -25f + i * 4.44f + Range(-.6f, .6f);
                Tree(x, -23f + Range(-3f, 3f), Range(.65f, 1.22f));
            }

            for (int i = 0; i < 30; i++)
            {
                float x = Range(-27f, 27f);
                if (Mathf.Abs(x) > 2.8f)
                {
                    float z = i % 2 == 0 ? -4.45f : -9.64f;
                    Reed(x, z);
                }
            }

            for (int i = 0; i < 7; i++)
            {
                float x = 20.6f + (i % 2) * 1.9f;
                float z = 4.5f + i * 1.13f;
                Box(new Vector3(x, .10f, z), new Vector3(1.58f, .20f, 1.08f), Earth);
                for (int j = 0; j < 6; j++)
                {
                    float px = x - .63f + j * .25f;
                    Orb(new Vector3(px, .25f, z + .23f), new Vector3(.17f, .13f, .17f), Pick(Leaves), 6, 3);
                    Orb(new Vector3(px + .05f, .25f, z - .23f), new Vector3(.18f, .12f, .16f), Pick(Leaves), 6, 3);
                }
            }
        }

        private void Tree(float x, float z, float scale)
        {
            Vector3 origin = new Vector3(x, 0f, z);
            Transform trunk = ColliderBox("树干", origin + Vector3.up * scale, new Vector3(.39f, 2f, .39f) * scale);
            if (VillageTreeLibrary.TryPlace(root, origin, 4.55f * scale, LocationSeed(x, z, 593)))
            {
                VillageTreeClearance.AttachCollision(root.TransformPoint(origin), trunk);
                return;
            }

            Vector3 top = origin + new Vector3(.15f, 2.64f, .03f) * scale;
            Beam(origin + Vector3.up * .04f, top, .17f * scale, .20f * scale, Bark);
            bool hasDetailedCrown = VillageFoliage.TryBuildTreeCrown(root, origin, 3.7f * scale,
                1.55f * scale, (int)(x * 731f + z * 997f));

            for (int i = 0; i < 4; i++)
            {
                float theta = i * (Mathf.PI * .5f) + Range(-.42f, .42f);
                Vector3 crown = top + new Vector3(Mathf.Cos(theta) * .78f, Range(.28f, .77f), Mathf.Sin(theta) * .79f) * scale;
                Beam(origin + Vector3.up * 1.40f * scale, crown, .105f * scale, .11f * scale, Bark);
                if (!hasDetailedCrown)
                    Orb(crown, new Vector3(Range(.92f, 1.27f), Range(.63f, .81f), Range(.79f, 1.21f)) * scale, Leaves[i], 12, 7);
            }

            if (!hasDetailedCrown)
                Orb(top + new Vector3(0f, 1.02f * scale, 0f), new Vector3(.96f, .78f, .91f) * scale, Leaves[2], 12, 7);
        }

        private static int LocationSeed(float x, float z, int salt)
        {
            unchecked
            {
                return (Mathf.RoundToInt(x * 100f) * 73856093) ^
                    (Mathf.RoundToInt(z * 100f) * 19349663) ^ (salt * 83492791);
            }
        }

        private void Reed(float x, float z)
        {
            for (int i = 0; i < 5; i++)
            {
                Vector3 lower = new Vector3(x + i * .062f, -.1f, z + Range(-.20f, .20f));
                Vector3 upper = lower + new Vector3(Range(-.17f, .17f), Range(.31f, .80f), Range(-.17f, .17f));
                Beam(lower, upper, .022f, .035f, Pick(Leaves));
            }
        }

        private void Hill(Vector3 center, Vector3 size, uint tint)
        {
            Orb(center, size, tint, 23, 11);
        }

        private void Orb(Vector3 center, Vector3 radius, uint tint, int slices, int rings)
        {
            Surface surface = Paint(tint);
            var vertices = new Vector3[rings + 1, slices];
            Vector3 inverseSquaredRadius = new Vector3(1f / (radius.x * radius.x),
                1f / (radius.y * radius.y), 1f / (radius.z * radius.z));

            for (int row = 0; row <= rings; row++)
            {
                float elevation = Mathf.PI * row / rings;
                float ring = Mathf.Sin(elevation);
                for (int i = 0; i < slices; i++)
                {
                    float azimuth = i * 2f * Mathf.PI / slices;
                    float shape = row == 0 || row == rings ? 1f : Range(.93f, 1.08f);
                    vertices[row, i] = center + shape * new Vector3(radius.x * Mathf.Cos(azimuth) * ring,
                        radius.y * Mathf.Cos(elevation), radius.z * Mathf.Sin(azimuth) * ring);
                }
            }

            for (int row = 0; row < rings; row++)
            {
                for (int i = 0; i < slices; i++)
                {
                    int next = (i + 1) % slices;
                    Vector3 a = vertices[row, i];
                    Vector3 b = vertices[row + 1, i];
                    Vector3 c = vertices[row + 1, next];
                    Vector3 d = vertices[row, next];
                    Vector3 outward = (a + b + c + d) * .25f - center;
                    if (row != rings - 1)
                        surface.SmoothTriangle(a, b, c, outward, center, inverseSquaredRadius);
                    if (row != 0)
                        surface.SmoothTriangle(a, c, d, outward, center, inverseSquaredRadius);
                }
            }
        }

        private void Beam(Vector3 a, Vector3 b, float width, float depth, uint tint, float extra = 0f)
        {
            Vector3 direction = b - a;
            if (direction.sqrMagnitude < .000001f)
                return;

            Vector3 up = Mathf.Abs(direction.normalized.y) > .98f ? Vector3.forward : Vector3.up;
            Box((a + b) * .5f, new Vector3(width, depth, direction.magnitude + extra), tint, Quaternion.LookRotation(direction, up));
        }

        private void Solid(string name, Vector3 center, Vector3 size, uint tint)
        {
            Box(center, size, tint);
            ColliderBox(name, center, size);
        }

        private Transform ColliderBox(string name, Vector3 center, Vector3 size)
        {
            GameObject obj = Child(name);
            obj.transform.localPosition = center;
            obj.AddComponent<BoxCollider>().size = size;
            return obj.transform;
        }

        private void Box(Vector3 center, Vector3 size, uint tint)
        {
            Box(center, size, tint, Quaternion.identity);
        }

        private void Box(Vector3 center, Vector3 size, uint tint, Quaternion rotation)
        {
            Vector3 x = rotation * Vector3.right * (size.x * .5f);
            Vector3 y = rotation * Vector3.up * (size.y * .5f);
            Vector3 z = rotation * Vector3.forward * (size.z * .5f);
            Surface surface = Paint(tint);
            Vector3 grain = surface.Kind == MaterialKind.Timber ? LongestAxis(size, x, y, z) : Vector3.zero;
            surface.Quad(center + x - y - z, center + x + y - z, center + x + y + z, center + x - y + z, x, grain);
            surface.Quad(center - x - y + z, center - x + y + z, center - x + y - z, center - x - y - z, -x, grain);
            surface.Quad(center - x + y - z, center - x + y + z, center + x + y + z, center + x + y - z, y, grain);
            surface.Quad(center - x - y + z, center - x - y - z, center + x - y - z, center + x - y + z, -y, grain);
            surface.Quad(center + x - y + z, center + x + y + z, center - x + y + z, center - x - y + z, z, grain);
            surface.Quad(center - x - y - z, center - x + y - z, center + x + y - z, center + x - y - z, -z, grain);
        }

        private static Vector3 LongestAxis(Vector3 size, Vector3 x, Vector3 y, Vector3 z)
        {
            if (size.y >= size.x && size.y >= size.z)
                return y.normalized;
            return size.x >= size.z ? x.normalized : z.normalized;
        }

        private Surface Paint(uint tint)
        {
            if (!surfaces.TryGetValue(tint, out Surface surface))
            {
                surface = new Surface(KindForTint(tint));
                surfaces.Add(tint, surface);
            }

            return surface;
        }

        private static MaterialKind KindForTint(uint tint)
        {
            if (tint == Plaster || Array.IndexOf(HousePlaster, tint) >= 0)
                return MaterialKind.Plaster;
            if (tint == Timber || tint == Vermilion || tint == Bark || tint == DoorPanel || tint == LatticeWood ||
                tint == PaintedBeam || tint == PaintedBackdrop || tint == RoofLining)
                return MaterialKind.Timber;
            if (tint == RoofBase || tint == RoofRidge || Array.IndexOf(RoofTiles, tint) >= 0)
                return MaterialKind.Roof;
            if (tint == Stone || tint == StoneDark || tint == StoneLight)
                return MaterialKind.Masonry;
            if (Array.IndexOf(Paving, tint) >= 0)
                return MaterialKind.Paving;
            if (tint == Grass || tint == HillCool || tint == HillDark || tint == HillWarm || tint == HillMoss)
                return MaterialKind.Grass;
            if (tint == Earth || tint == Gravel)
                return MaterialKind.Earth;
            return tint == Water ? MaterialKind.Water : MaterialKind.Plain;
        }

        private GameObject Child(string name)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(root, false);
            obj.isStatic = true;
            return obj;
        }

        private void FlushMeshes()
        {
            foreach (KeyValuePair<uint, Surface> entry in surfaces)
            {
                uint tint = entry.Key;
                string label = $"Village #{tint:X6}";
                GameObject obj = Child(label);
                obj.AddComponent<MeshFilter>().sharedMesh = entry.Value.ToMesh(label);
                MeshRenderer renderer = obj.AddComponent<MeshRenderer>();
                if (!sharedMaterials.TryGetValue(tint, out Material material))
                {
                    material = materials.Create(entry.Value.Kind, tint, label);
                    sharedMaterials.Add(tint, material);
                }
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = tint == Water ? ShadowCastingMode.Off : ShadowCastingMode.On;
            }
        }

        private uint Pick(uint[] colors)
        {
            return colors[random.Next(colors.Length)];
        }

        private float Range(float minimum, float maximum)
        {
            return minimum + (float)random.NextDouble() * (maximum - minimum);
        }
    }

    private sealed class Surface
    {
        public readonly MaterialKind Kind;
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Vector3> normals = new List<Vector3>();
        private readonly List<Vector2> uv = new List<Vector2>();
        private readonly List<int> indices = new List<int>();
        private readonly float repeatsPerMeter;

        public Surface(MaterialKind kind = MaterialKind.Plain)
        {
            Kind = kind;
            repeatsPerMeter = 1f / VillageMaterials.MetersPerRepeat(kind);
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward, Vector3 grain = default)
        {
            int start = vertices.Count;
            Vector3 normal = FaceNormal(a, b, c, outward, out bool forward);
            TextureAxes(normal, grain, out Vector3 uAxis, out Vector3 vAxis);
            Vertex(a, normal, uAxis, vAxis);
            Vertex(b, normal, uAxis, vAxis);
            Vertex(c, normal, uAxis, vAxis);
            Vertex(d, normal, uAxis, vAxis);
            Face(start, start + 1, start + 2, forward);
            Face(start, start + 2, start + 3, forward);
        }

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, Vector3 outward)
        {
            int start = vertices.Count;
            Vector3 normal = FaceNormal(a, b, c, outward, out bool forward);
            TextureAxes(normal, Vector3.zero, out Vector3 uAxis, out Vector3 vAxis);
            Vertex(a, normal, uAxis, vAxis);
            Vertex(b, normal, uAxis, vAxis);
            Vertex(c, normal, uAxis, vAxis);
            Face(start, start + 1, start + 2, forward);
        }

        public void SmoothTriangle(Vector3 a, Vector3 b, Vector3 c, Vector3 outward, Vector3 center,
            Vector3 inverseSquaredRadius)
        {
            int start = vertices.Count;
            Vector3 normal = FaceNormal(a, b, c, outward, out bool forward);
            TextureAxes(normal, Vector3.zero, out Vector3 uAxis, out Vector3 vAxis);
            Vertex(a, Vector3.Scale(a - center, inverseSquaredRadius).normalized, uAxis, vAxis);
            Vertex(b, Vector3.Scale(b - center, inverseSquaredRadius).normalized, uAxis, vAxis);
            Vertex(c, Vector3.Scale(c - center, inverseSquaredRadius).normalized, uAxis, vAxis);
            Face(start, start + 1, start + 2, forward);
        }

        private static Vector3 FaceNormal(Vector3 a, Vector3 b, Vector3 c, Vector3 outward, out bool forward)
        {
            Vector3 cross = Vector3.Cross(b - a, c - a);
            forward = Vector3.Dot(cross, outward) >= 0f;
            float magnitude = cross.magnitude;
            if (magnitude <= .0000001f)
                return outward.normalized;
            return cross * ((forward ? 1f : -1f) / magnitude);
        }

        private static void TextureAxes(Vector3 normal, Vector3 grain, out Vector3 uAxis, out Vector3 vAxis)
        {
            Vector3 along = Vector3.ProjectOnPlane(grain, normal);
            if (along.sqrMagnitude > .025f)
            {
                vAxis = along.normalized;
                uAxis = Vector3.Cross(vAxis, normal).normalized;
                return;
            }

            // Project onto the dominant face plane so coplanar pieces share a metre-scale pattern.
            float x = Mathf.Abs(normal.x);
            float y = Mathf.Abs(normal.y);
            float z = Mathf.Abs(normal.z);
            if (y >= x && y >= z)
            {
                uAxis = Vector3.right;
                vAxis = Vector3.forward;
                return;
            }

            uAxis = z >= x ? Vector3.right : Vector3.forward;
            vAxis = Vector3.up;
        }

        private void Vertex(Vector3 position, Vector3 normal, Vector3 uAxis, Vector3 vAxis)
        {
            vertices.Add(position);
            normals.Add(normal);
            uv.Add(new Vector2(Vector3.Dot(position, uAxis), Vector3.Dot(position, vAxis)) * repeatsPerMeter);
        }

        private void Face(int a, int b, int c, bool forward)
        {
            indices.Add(a);
            indices.Add(forward ? b : c);
            indices.Add(forward ? c : b);
        }

        public Mesh ToMesh(string name)
        {
            var mesh = new Mesh { name = name, indexFormat = vertices.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(indices, 0);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uv);
            if (Kind != MaterialKind.Plain)
                mesh.RecalculateTangents();
            return mesh;
        }
    }
}
