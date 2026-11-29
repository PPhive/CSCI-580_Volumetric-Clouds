using UnityEngine;

[RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public class BubbleCloudParticle : MonoBehaviour
{
    // Use numMeridians and numParallels for UVLowPolyMesh
    [SerializeField]
    int numMeridians = 50;

    [SerializeField]
    int numParallels = 50;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Mesh currMesh = UVLowPolyMesh.SphereMesh(numMeridians, numParallels, 1, -1);

        int sphereCount = Random.Range(10, 20);
        CombineInstance[] instances = new CombineInstance[sphereCount];

        for (int i = 0; i < sphereCount; i++)
        {
            // https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/matrix4x4/trs
            // Set a Quaternion from the specified Euler angles.
            Quaternion rotation = Quaternion.Euler(
                Random.Range(0.0f, 360.0f),
                Random.Range(0.0f, 360.0f),
                Random.Range(0.0f, 360.0f)
            );

            // Set the translation, rotation and scale parameters.
            Vector3 translation = Random.insideUnitSphere;

            // Spread spheres out a bit more
            translation.x *= Random.Range(1.5f, 3.0f);
            translation.z *= Random.Range(1.5f, 3.0f);

            float randomScale = Random.Range(0.5f, 1.5f);
            Vector3 scale =  new Vector3(
                randomScale,
                randomScale,
                randomScale
            );

            Matrix4x4 m = Matrix4x4.TRS(translation, rotation, scale);

            instances[i] = new CombineInstance
            {
                mesh = currMesh,
                transform = m
            };
        }

        Mesh combinedMesh = new Mesh();
        combinedMesh.CombineMeshes(instances);
        

        GetComponent<MeshFilter>().mesh = combinedMesh;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
