using UnityEngine;
using System;
using System.Collections.Generic;

/**
    Icosphere is another way of generating a sphere. 
    Icosphere is a subset of a geodesic polyhedron (https://en.wikipedia.org/wiki/Geodesic_polyhedron)
    Geodesic polyhedron is a "convex polyhedron made from triangles which approximates a sphere"

    Geodesic polyhedron requires a base polyhedron. Regular icosahedron is the most popular and best approximation
    Regular icosahedron is a polyhedron has 20 equilateral triangles as its faces, 30 edges, and 12 vertices (https://en.wikipedia.org/wiki/Regular_icosahedron)
    Vertices of an icosahedron is genearated using the following: https://math.stackexchange.com/questions/2174594/co-ordinates-of-the-vertices-an-icosahedron-relative-to-its-centroid
*/

// If no MeshFilter exists, add one
// MeshFilter is an object that holds mesh attributes including vertices, triangles, etc.
// MeshRenderer is going to be phong shader
[RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public class IcosphereLowPolyMesh : MonoBehaviour
{
    public int numSubdivisions = 3;

    // https://codemia.io/knowledge-hub/path/how_to_generate_a_subdivided_icosahedron
    // http://docs-hoffmann.de/ikos27042002.pdf
    // https://blog.coredumping.com/subdivision-of-icosahedrons/
    static Mesh Subdivision(Mesh mesh) {
        Mesh newMesh = new Mesh();
        List<Vector3> newVerticesList = new List<Vector3>{};
        List<int> newTrianglesList = new List<int>{};

        for (int i = 0; i < mesh.triangles.Length; i += 3){
            Vector3 v0 = mesh.vertices[mesh.triangles[i]];
            Vector3 v1 = mesh.vertices[mesh.triangles[i+1]];
            Vector3 v2 = mesh.vertices[mesh.triangles[i+2]];


            // Find midpoint of each edge
            // Clockwise
            // Edge 01
            // Edge 12
            // Edge 20

            // Lerp
            Vector3 edge01Center = (v0 + (v1 - v0) * 0.5f).normalized;
            Vector3 edge12Center = (v1 + (v2 - v1) * 0.5f).normalized;
            Vector3 edge20Center = (v2 + (v0 - v2) * 0.5f).normalized;

            //Add the new faces
            int indexStart = newVerticesList.Count;

            newVerticesList.Add(v0);
            newVerticesList.Add(edge01Center);
            newVerticesList.Add(edge20Center);

            newVerticesList.Add(edge01Center);
            newVerticesList.Add(v1);
            newVerticesList.Add(edge12Center);

            newVerticesList.Add(edge20Center);
            newVerticesList.Add(edge01Center);
            newVerticesList.Add(edge12Center);

            newVerticesList.Add(edge20Center);
            newVerticesList.Add(edge12Center);
            newVerticesList.Add(v2);

            for (int j = indexStart; j < indexStart + 12; ++j){
                newTrianglesList.Add(j);
            }
        }

        newMesh.vertices = newVerticesList.ToArray();
        newMesh.triangles = newTrianglesList.ToArray();

        newMesh.RecalculateNormals();
        return newMesh;
    }

    public static Mesh SphereMesh(int numSubdivisions){
        Mesh mesh = new Mesh();

        float goldenRatio  = (1.0f + Mathf.Sqrt(5.0f)) * 0.5f;
        float a = 1.0f;
        float b = 1.0f / goldenRatio;

        // Vertices
        List<Vector3> verticesList = new List<Vector3>{};
        verticesList.Add(new Vector3(0.0f, b, -a));
        verticesList.Add(new Vector3(b, a, 0.0f));
        verticesList.Add(new Vector3(-b, a, 0.0f));
        verticesList.Add(new Vector3(0.0f, b, a));
        verticesList.Add(new Vector3(0.0f, -b, a));
        verticesList.Add(new Vector3(-a, 0.0f, b));
        verticesList.Add(new Vector3(0.0f, -b, -a));
        verticesList.Add(new Vector3(a, 0.0f, -b));
        verticesList.Add(new Vector3(a, 0.0f, b));
        verticesList.Add(new Vector3(-a, 0.0f, -b));
        verticesList.Add(new Vector3(b, -a, 0.0f));
        verticesList.Add(new Vector3(-b, -a, 0.0f));

        for (int i = 0; i < verticesList.Count; ++i){
            verticesList[i] = verticesList[i].normalized;
        }

        // Triangles
        List<int> trianglesList = new List<int>{};
        trianglesList.Add(3 - 1);
        trianglesList.Add(2 - 1);
        trianglesList.Add(1 - 1);

        trianglesList.Add(2 - 1);
        trianglesList.Add(3 - 1);
        trianglesList.Add(4 - 1);

        trianglesList.Add(6 - 1);
        trianglesList.Add(5 - 1);
        trianglesList.Add(4 - 1);

        trianglesList.Add(5 - 1);
        trianglesList.Add(9 - 1);
        trianglesList.Add(4 - 1);

        trianglesList.Add(8 - 1);
        trianglesList.Add(7 - 1);
        trianglesList.Add(1 - 1);

        trianglesList.Add(7 - 1);
        trianglesList.Add(10 - 1);
        trianglesList.Add(1 - 1);

        trianglesList.Add(12 - 1);
        trianglesList.Add(11 - 1);
        trianglesList.Add(5 - 1);

        trianglesList.Add(11 - 1);
        trianglesList.Add(12 - 1);
        trianglesList.Add(7 - 1);

        trianglesList.Add(10 - 1);
        trianglesList.Add(6 - 1);
        trianglesList.Add(3 - 1);

        trianglesList.Add(6 - 1);
        trianglesList.Add(10 - 1);
        trianglesList.Add(12 - 1);

        trianglesList.Add(9 - 1);
        trianglesList.Add(8 - 1);
        trianglesList.Add(2 - 1);

        trianglesList.Add(8 - 1);
        trianglesList.Add(9 - 1);
        trianglesList.Add(11 - 1);

        trianglesList.Add(3 - 1);
        trianglesList.Add(6 - 1);
        trianglesList.Add(4 - 1);

        trianglesList.Add(9 - 1);
        trianglesList.Add(2 - 1);
        trianglesList.Add(4 - 1);

        trianglesList.Add(10 - 1);
        trianglesList.Add(3 - 1);
        trianglesList.Add(1 - 1);

        trianglesList.Add(2 - 1);
        trianglesList.Add(8 - 1);
        trianglesList.Add(1 - 1);

        trianglesList.Add(12 - 1);
        trianglesList.Add(10 - 1);
        trianglesList.Add(7 - 1);

        trianglesList.Add(8 - 1);
        trianglesList.Add(11 - 1);
        trianglesList.Add(7 - 1);

        trianglesList.Add(6 - 1);
        trianglesList.Add(12 - 1);
        trianglesList.Add(5 - 1);

        trianglesList.Add(11 - 1);
        trianglesList.Add(9 - 1);
        trianglesList.Add(5 - 1);

        mesh.vertices = verticesList.ToArray();
        mesh.triangles = trianglesList.ToArray();

        // Calcualte normals
        // https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/mesh/recalculatenormals
        mesh.RecalculateNormals();

        for (int i = 0; i < numSubdivisions; ++i){
            mesh = Subdivision(mesh);
        }

        return mesh;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Mesh mesh = SphereMesh(numSubdivisions);

        // Assign the mesh that was allocated to MeshFilter
        GetComponent<MeshFilter>().mesh = mesh;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
