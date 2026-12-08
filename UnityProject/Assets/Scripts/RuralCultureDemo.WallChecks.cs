using System.Collections.Generic;
using UnityEngine;

public sealed partial class RuralCultureDemo
{
    private bool CheckFreestandingWalls()
    {
        string[] walls = { "石井院·围墙", "北门西围墙", "北门东围墙", "山门西围墙", "山门东围墙" };
        int[] expectedColliders = { 1, 3, 3, 1, 1 };
        int totalFaces = 0;
        for (int index = 0; index < walls.Length; index++)
        {
            Transform wall = transform.Find("古村场景/" + walls[index]);
            if (wall == null || wall.GetComponentsInChildren<BoxCollider>().Length != expectedColliders[index])
            {
                Debug.LogError($"Free-standing wall or its collision sections are missing: {walls[index]}.");
                return false;
            }

            var faces = new List<WallTriangle>();
            foreach (MeshFilter part in wall.GetComponentsInChildren<MeshFilter>())
            {
                Mesh mesh = part.sharedMesh;
                if (mesh == null || !mesh.isReadable || part.GetComponent<MeshRenderer>() == null)
                    continue;

                Vector3[] vertices = mesh.vertices;
                int[] indices = mesh.triangles;
                for (int i = 0; i < indices.Length; i += 3)
                {
                    var face = new WallTriangle(part.transform.TransformPoint(vertices[indices[i]]),
                        part.transform.TransformPoint(vertices[indices[i + 1]]),
                        part.transform.TransformPoint(vertices[indices[i + 2]]));
                    if (face.HasArea)
                        faces.Add(face);
                }
            }

            if (faces.Count < 12)
            {
                Debug.LogError($"Free-standing wall has no readable exterior: {walls[index]}.");
                return false;
            }

            for (int i = 0; i < faces.Count; i++)
            for (int j = i + 1; j < faces.Count; j++)
            {
                if (!faces[i].OverlapsCoplanar(faces[j]))
                    continue;
                Debug.LogError($"Coplanar wall faces overlap at {walls[index]} near {faces[i].Center}.");
                return false;
            }
            totalFaces += faces.Count;
        }
        if (!WallClearsAdjacentBuilding("北门东围墙", "上街·柴铺"))
        {
            Debug.LogError("The wall behind the tea shop intersects the adjacent timber shop.");
            return false;
        }
        Debug.Log($"RURAL_FREESTANDING_WALLS_PASS: {walls.Length} wall shells, {totalFaces} rendered triangles, no coplanar area overlaps.");
        return true;
    }

    private bool WallClearsAdjacentBuilding(string wallName, string buildingName)
    {
        Transform wall = transform.Find("古村场景/" + wallName);
        Transform building = transform.Find("古村场景/" + buildingName);
        if (wall == null || building == null)
            return false;

        BoxCollider[] sections = wall.GetComponentsInChildren<BoxCollider>();
        BoxCollider[] rooms = building.GetComponentsInChildren<BoxCollider>();
        if (sections.Length == 0 || rooms.Length == 0)
            return false;

        foreach (BoxCollider section in sections)
        foreach (BoxCollider room in rooms)
        {
            if (Physics.ComputePenetration(section, section.transform.position, section.transform.rotation,
                room, room.transform.position, room.transform.rotation, out _, out float depth) && depth > .002f)
                return false;
        }
        return true;
    }

    private readonly struct WallTriangle
    {
        private const float SurfaceTolerance = .0006f;
        private readonly Vector3 a, b, c, normal;
        internal bool HasArea => normal.sqrMagnitude > .5f;
        internal Vector3 Center => (a + b + c) / 3f;

        internal WallTriangle(Vector3 a, Vector3 b, Vector3 c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            normal = Vector3.Cross(b - a, c - a).normalized;
        }

        internal bool OverlapsCoplanar(WallTriangle other)
        {
            if (Vector3.Dot(normal, other.normal) < .99999f || !OnPlane(other.a) || !OnPlane(other.b) || !OnPlane(other.c))
                return false;

            Vector3 u = (b - a).normalized;
            Vector3 v = Vector3.Cross(normal, u);
            var first = (a: Vector2.zero, b: Project(b - a, u, v), c: Project(c - a, u, v));
            var second = (a: Project(other.a - a, u, v), b: Project(other.b - a, u, v), c: Project(other.c - a, u, v));
            return OverlapsOnEdges(first, second) && OverlapsOnEdges(second, first);
        }

        private bool OnPlane(Vector3 point) => Mathf.Abs(Vector3.Dot(normal, point - a)) <= SurfaceTolerance;

        private static Vector2 Project(Vector3 delta, Vector3 u, Vector3 v)
        {
            return new Vector2(Vector3.Dot(delta, u), Vector3.Dot(delta, v));
        }

        private static bool OverlapsOnEdges((Vector2 a, Vector2 b, Vector2 c) first, (Vector2 a, Vector2 b, Vector2 c) second)
        {
            return OverlapsOnAxis(first, second, first.b - first.a)
                && OverlapsOnAxis(first, second, first.c - first.b)
                && OverlapsOnAxis(first, second, first.a - first.c);
        }

        private static bool OverlapsOnAxis((Vector2 a, Vector2 b, Vector2 c) first,
            (Vector2 a, Vector2 b, Vector2 c) second, Vector2 edge)
        {
            var axis = new Vector2(-edge.y, edge.x).normalized;
            float a = Vector2.Dot(first.a, axis);
            float b = Vector2.Dot(first.b, axis);
            float c = Vector2.Dot(first.c, axis);
            float x = Vector2.Dot(second.a, axis);
            float y = Vector2.Dot(second.b, axis);
            float z = Vector2.Dot(second.c, axis);
            float lower = Mathf.Max(Mathf.Min(a, Mathf.Min(b, c)), Mathf.Min(x, Mathf.Min(y, z)));
            float upper = Mathf.Min(Mathf.Max(a, Mathf.Max(b, c)), Mathf.Max(x, Mathf.Max(y, z)));
            return upper - lower > SurfaceTolerance;
        }
    }
}
