using UnityEngine;
using System.Collections.Generic;

// Hull stations run from the transom to the stem. All dimensions in metres.
public static class Cutter
{
    private static readonly Vector2[] Rail = {
        new(-.55f,-1.55f), new(-.84f,-.8f), new(-.88f,.37f), new(-.63f,1.22f),
        new(0,2.1f), new(.63f,1.22f), new(.88f,.37f), new(.84f,-.8f), new(.55f,-1.55f)
    };

    private static Vector3 Point(int i, float scale, float height)
    {
        Vector2 p = Rail[i % Rail.Length] * scale;
        return new Vector3(p.x, height, p.y);
    }

    private sealed class Surface
    {
        private readonly List<Vector3> vertices = new();
        private readonly List<int> indices = new();

        public void Face(Vector3 a, Vector3 b, Vector3 c)
        {
            int n = vertices.Count;
            vertices.AddRange(new[] {a,b,c});
            indices.AddRange(new[] {n,n+1,n+2});
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Face(a,b,c);
            Face(a,c,d);
        }

        public void Attach(Transform parent, string name, Material material)
        {
            GameObject part = new GameObject(name);
            part.transform.SetParent(parent, false);
            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateNormals();
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial = material;
        }
    }

    public static void Build(Transform parent, Material wood, Material deck, Material canvas, Material red)
    {
        var hull = new Surface();
        var top = new Surface();
        var stripe = new Surface();
        for (int i = 0; i < Rail.Length; i++)
        {
            int j = i + 1;
            hull.Quad(Point(i,.55f,-.8f), Point(j,.55f,-.8f), Point(j,1,.25f), Point(i,1,.25f));
            stripe.Quad(Point(i,1,.25f), Point(j,1,.25f), Point(j,1,.36f), Point(i,1,.36f));
            top.Face(Vector3.up*.36f, Point(i,1,.36f), Point(j,1,.36f));
        }
        hull.Attach(parent,"Keel",wood);
        stripe.Attach(parent,"Red gunwale",red);
        top.Attach(parent,"Teak deck",deck);
        var sails = new Surface();
        void Sail(Vector3 a, Vector3 b, Vector3 c, Vector3 belly)
        {
            foreach (var edge in new[] { (a,b), (b,c), (c,a) })
            {
                sails.Face(edge.Item1,edge.Item2,belly);
                sails.Face(edge.Item2,edge.Item1,belly);
            }
        }
        Sail(new(0,3.54f,0), new(0,.92f,0), new(-.85f,.81f,-1.65f), new(.12f,1.7f,-.65f));
        Sail(new(0,3.2f,.15f), new(0,1.08f,.22f), new(0,.57f,2.35f), new(.42f,1.52f,.87f));
        sails.Attach(parent,"Mainsail and jib",canvas);
        var flag = new Surface();
        Vector3 tip = new(.28f,3.72f,-1.16f);
        flag.Face(Vector3.up*3.92f,Vector3.up*3.55f,tip);
        flag.Face(tip,Vector3.up*3.55f,Vector3.up*3.92f);
        flag.Attach(parent,"Pennant",red);
    }
}
