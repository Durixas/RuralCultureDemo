using UnityEngine;
using UnityEngine.Rendering;

public static partial class VillageGeometry
{
    private sealed partial class Builder
    {
        private const float CanalCenter = -7.03f;
        private const float CanalLevel = -.46f;
        private const float CanalHalfWidth = 2.27f;
        private const float OuterTerrainLength = 216f;
        private const int OuterTerrainStations = 160;
        private const int OuterBankRows = 42;

        private static readonly Vector3[] EastTrees =
        {
            new Vector3(5.6f, 4.1f, -15.8f), new Vector3(10.1f, 6.2f, -12.3f),
            new Vector3(18.2f, 6.5f, -16.0f), new Vector3(11.6f, 4.8f, 13.9f),
            new Vector3(21.6f, 5.8f, 21.3f), new Vector3(33.4f, 5.4f, 28.3f)
        };

        private static readonly Vector3[] WestTrees =
        {
            new Vector3(6.2f, 4.9f, 1.3f), new Vector3(12.7f, 6.5f, 2.9f),
            new Vector3(20.1f, 5.3f, 7.3f), new Vector3(10.9f, 4.3f, -22.3f),
            new Vector3(22.4f, 6.2f, -29.5f), new Vector3(31.9f, 5.3f, -36.8f)
        };

        private void BuildSideTerrain(float coreHalfWidth, float northBank, float southBank,
            float northFieldEnd, float southFieldEnd)
        {
            Transform landscape = Child("镇外东西坡地").transform;
            Material meadow = materials.Create(VillageMaterials.Kind.Grass, Grass, "镇外湿草坡");
            Material soil = materials.Create(VillageMaterials.Kind.Earth, Earth, "镇外湿河岸");
            Material canal = materials.Create(VillageMaterials.Kind.Water, Water, "穿镇河水");

            BuildCanal(landscape, canal, coreHalfWidth, northBank, southBank);
            foreach (int side in new[] { -1, 1 })
            {
                bool east = side > 0;
                Transform hillside = new GameObject(east ? "东侧坡地" : "西侧坡地").transform;
                hillside.SetParent(landscape, false);
                BuildOuterBank(hillside, meadow, soil, side, 1, coreHalfWidth, northBank, northFieldEnd);
                BuildOuterBank(hillside, meadow, soil, side, -1, coreHalfWidth, southBank, southFieldEnd);

                Vector3[] trees = east ? EastTrees : WestTrees;
                foreach (Vector3 tree in trees)
                {
                    float bank = tree.z > CanalZ(side, tree.x) ? northBank : southBank;
                    Vector3 position = OuterGroundPoint(side, coreHalfWidth, bank, tree.x, tree.z);
                    VillageTreeLibrary.TryPlace(hillside, position - Vector3.up * .11f, tree.y,
                        LocationSeed(position.x, position.z, 6221));
                }

                DressOuterBanks(hillside, side, coreHalfWidth, northBank, southBank);
            }

            VillageFoliage.BuildOuterWoodland(landscape,
                point => SampleWoodlandGround(point, coreHalfWidth, northBank, southBank, northFieldEnd, southFieldEnd));
        }

        private static Vector3? SampleWoodlandGround(Vector2 point, float coreWidth, float northBank, float southBank,
            float northFieldEnd, float southFieldEnd)
        {
            const float rootInset = .18f;
            float run = Mathf.Abs(point.x) - coreWidth;
            if (run < 0f)
            {
                // The open land beyond the old southern hills is the existing flat field.
                return point.y > southFieldEnd + .28f && point.y < SouthLimit - 3f
                    ? new Vector3(point.x, -rootInset, point.y)
                    : (Vector3?)null;
            }

            int side = point.x > 0f ? 1 : -1;
            float river = CanalZ(side, run);
            int bank = point.y > river ? 1 : -1;
            float innerBankZ = bank > 0 ? northBank : southBank;
            float shore = OuterBankZ(side, bank, run, innerBankZ);
            float waterEdge = river + bank * OuterCanalHalfWidth(side, run);
            float fieldEnd = bank > 0 ? northFieldEnd : southFieldEnd;
            float fieldSpread = Blend(0f, 24f, run) * (4.4f + 2.4f * Mathf.Sin(run * .11f + side));
            if (run > OuterTerrainLength - 2f || bank * (point.y - fieldEnd) > fieldSpread - .4f
                || bank * (point.y - shore) < 2.2f || bank * (point.y - waterEdge) < 2.2f)
                return null;

            return OuterGroundPoint(side, coreWidth, innerBankZ, run, point.y) - Vector3.up * rootInset;
        }

        private static void BuildOuterBank(Transform parent, Material meadow, Material soil, int side, int bank,
            float coreWidth, float innerBankZ, float fieldEndZ)
        {
            int stride = OuterBankRows + 1;
            var vertices = new Vector3[(OuterTerrainStations + 1) * stride];
            var triangles = new int[OuterTerrainStations * OuterBankRows * 6];
            int nextTriangle = 0;

            for (int station = 0; station <= OuterTerrainStations; station++)
            {
                float run = OuterTerrainLength * station / OuterTerrainStations;
                float shore = OuterBankZ(side, bank, run, innerBankZ);
                float fieldSpread = Blend(0f, 24f, run) * (4.4f + 2.4f * Mathf.Sin(run * .11f + side));
                float end = fieldEndZ + bank * fieldSpread;
                for (int row = 0; row <= OuterBankRows; row++)
                {
                    float fraction = (float)row / OuterBankRows;
                    float z = Mathf.Lerp(shore, end, .53f * fraction + .47f * fraction * fraction);
                    int index = station * stride + row;
                    vertices[index] = OuterGroundPoint(side, coreWidth, innerBankZ, run, z);
                    if (station > 0 && row > 0)
                        WriteLandscapeQuad(triangles, ref nextTriangle,
                            index - stride - 1, index - stride, index - 1, index, side * bank > 0);
                }
            }

            string bankName = bank > 0 ? "北岸" : "南岸";
            CreateLandscapeMesh(parent, bankName + "起伏草坡", vertices, triangles, meadow, VillageMaterials.Kind.Grass);
            BuildSubmergedBankEdge(parent, bankName, soil, vertices, stride, side * bank < 0);
        }

        private static void BuildSubmergedBankEdge(Transform parent, string name, Material soil, Vector3[] bank,
            int stride, bool forward)
        {
            var vertices = new Vector3[(OuterTerrainStations + 1) * 2];
            var triangles = new int[OuterTerrainStations * 6];
            int nextTriangle = 0;
            for (int station = 0; station <= OuterTerrainStations; station++)
            {
                Vector3 shore = bank[station * stride];
                int index = station * 2;
                vertices[index] = shore;
                vertices[index + 1] = new Vector3(shore.x, Mathf.Min(shore.y - .06f, CanalLevel - .20f), shore.z);
                if (station > 0)
                    WriteLandscapeQuad(triangles, ref nextTriangle, index - 2, index - 1, index, index + 1, forward);
            }
            CreateLandscapeMesh(parent, name + "水线土层", vertices, triangles, soil, VillageMaterials.Kind.Earth);
        }

        private static void BuildCanal(Transform parent, Material material, float coreWidth, float northBank, float southBank)
        {
            int lastStation = 2 * OuterTerrainStations + 1;
            var vertices = new Vector3[2 * (lastStation + 1)];
            var triangles = new int[6 * lastStation];
            int nextTriangle = 0;
            for (int station = 0; station <= lastStation; station++)
            {
                int signedStep = station <= OuterTerrainStations
                    ? station - OuterTerrainStations
                    : station - OuterTerrainStations - 1;
                int side = station <= OuterTerrainStations ? -1 : 1;
                float run = OuterTerrainLength * Mathf.Abs(signedStep) / OuterTerrainStations;
                float x = side * (coreWidth + run);
                float center = CanalZ(side, run);
                float halfWidth = OuterCanalHalfWidth(side, run);
                int index = station * 2;
                float southShore = Mathf.Min(center - halfWidth, OuterBankZ(side, -1, run, southBank) - .16f);
                float northShore = Mathf.Max(center + halfWidth, OuterBankZ(side, 1, run, northBank) + .16f);
                vertices[index] = new Vector3(x, CanalLevel, southShore);
                vertices[index + 1] = new Vector3(x, CanalLevel, northShore);
                if (station > 0)
                    WriteLandscapeQuad(triangles, ref nextTriangle, index - 2, index - 1, index, index + 1, true);
            }

            CreateLandscapeMesh(parent, "两端回弯的河道", vertices, triangles, material, VillageMaterials.Kind.Water);
        }

        private static void WriteLandscapeQuad(int[] indices, ref int offset, int a, int b, int c, int d, bool forward)
        {
            indices[offset++] = a;
            indices[offset++] = forward ? b : c;
            indices[offset++] = forward ? c : b;
            indices[offset++] = b;
            indices[offset++] = forward ? d : c;
            indices[offset++] = forward ? c : d;
        }

        private static void CreateLandscapeMesh(Transform parent, string label, Vector3[] vertices,
            int[] triangles, Material material, VillageMaterials.Kind kind)
        {
            float repeat = VillageMaterials.MetersPerRepeat(kind);
            var uv = new Vector2[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
                uv[i] = new Vector2(vertices[i].x, kind == VillageMaterials.Kind.Earth ? vertices[i].y : vertices[i].z) / repeat;

            var mesh = new Mesh { name = label, vertices = vertices, uv = uv, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            mesh.UploadMeshData(true);

            var model = new GameObject(label);
            model.transform.SetParent(parent, false);
            model.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = model.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            if (kind == VillageMaterials.Kind.Water)
                renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        private static float Blend(float start, float end, float value)
        {
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, value));
        }

        private static float CanalZ(int side, float run)
        {
            if (side > 0)
                return CanalCenter + Blend(1.8f, 27f, run) * (15.5f - Mathf.Clamp(run - 28f, 0f, 64f) * .49f)
                    - 5f * Blend(92f, 160f, run);

            return CanalCenter - Blend(1.1f, 26f, run) * (13.8f + 2.2f * Mathf.Sin(run * .10f))
                + Mathf.Clamp(run - 32f, 0f, 118f) * .19f;
        }

        private static float OuterCanalHalfWidth(int side, float run)
        {
            return CanalHalfWidth + Blend(2f, 15f, run) * (.16f + .42f * Mathf.Sin(.22f * run + side));
        }

        private static float OuterBankZ(int side, int bank, float run, float innerBankZ)
        {
            float naturalShore = CanalZ(side, run) + bank * (OuterCanalHalfWidth(side, run) - .32f);
            return Mathf.Lerp(innerBankZ, naturalShore, Blend(0f, 4.4f, run));
        }

        private static Vector3 OuterGroundPoint(int side, float coreWidth, float innerBankZ, float run, float z)
        {
            int bank = innerBankZ > CanalCenter ? 1 : -1;
            float aboveShore = bank * (z - OuterBankZ(side, bank, run, innerBankZ));
            float blendToFields = Blend(0f, 8.6f, run);
            float h = side > 0
                ? HillBump(run, z, 17f, -13f, 13f, 13f, 8.7f)
                    + HillBump(run, z, 27f, 22f, 18f, 14f, 7.1f)
                    + HillBump(run, z, 20f, 48f, 20f, 19f, 5.7f)
                    + HillBump(run, z, 22f, 84f, 17f, 25f, 7.5f)
                    + HillBump(run, z, 25f, 116f, 22f, 19f, 9.3f)
                    + HillBump(run, z, 33f, -38f, 19f, 14f, 5.2f)
                : HillBump(run, z, 16f, -.5f, 13f, 13f, 8.0f)
                    + HillBump(run, z, 26f, -28f, 19f, 14f, 6.9f)
                    + HillBump(run, z, 26f, 30f, 19f, 19f, 6.7f)
                    + HillBump(run, z, 18f, 66f, 14f, 19f, 6.8f)
                    + HillBump(run, z, 27f, 104f, 19f, 23f, 10.2f)
                    + HillBump(run, z, 33f, -49f, 18f, 15f, 4.0f);

            float x = side * (coreWidth + run);
            float terrainNoise = 1.35f * (Mathf.PerlinNoise(x * .12f + 40f, z * .11f + 31f) - .5f)
                + .32f * (Mathf.PerlinNoise(x * .42f + 53f, z * .31f + 26f) - .5f);
            float shoreShelf = .30f * Blend(1.1f, 2.9f, aboveShore);
            float hillFoot = Blend(0f, 6.7f, aboveShore);
            float height = blendToFields * (-.54f + shoreShelf + hillFoot * (.37f + h + terrainNoise));
            return new Vector3(x, height, z);
        }

        private static float HillBump(float run, float z, float centerRun, float centerZ,
            float runRadius, float zRadius, float height)
        {
            float dx = (run - centerRun) / runRadius;
            float dz = (z - centerZ) / zRadius;
            return height * Mathf.Exp(-(dx * dx + dz * dz));
        }

        private static void DressOuterBanks(Transform hillside, int side, float coreWidth, float northBank, float southBank)
        {
            var anchors = new Vector3[10];
            for (int spot = 0; spot < anchors.Length; spot++)
            {
                float run = 1.7f + spot * 2.15f;
                int bank = (spot + side) % 3 == 0 ? 1 : -1;
                float innerBank = bank > 0 ? northBank : southBank;
                float distanceFromShore = 1.1f + .52f * (spot % 3);
                float z = OuterBankZ(side, bank, run, innerBank) + bank * distanceFromShore;
                anchors[spot] = OuterGroundPoint(side, coreWidth, innerBank, run, z);
            }
            VillageStreetDressing.PlaceOuterBankDetails(hillside, anchors, side);
        }
    }
}
