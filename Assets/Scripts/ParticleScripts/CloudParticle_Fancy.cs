using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.UIElements;


[RequireComponent(typeof(Renderer))]
public class CloudParticle_Fancy : MonoBehaviour
{
    GameObject player;

    // Cache the shader property ID
    static readonly int DensityTexID = Shader.PropertyToID("_DensityTexture");
    static readonly int ClusterTopTexID = Shader.PropertyToID("_ClusterTopTexture");
    static readonly int ClusterBotTexID = Shader.PropertyToID("_ClusterBotTexture");

    Renderer rend;

    void Start()
    {
        player = GameObject.Find("Player");
        rend = GetComponent<Renderer>();

        WorleyNoiseGenerator gen = WorleyNoiseGenerator.instance;
        PerlinNoiseGenerator genPerlin = PerlinNoiseGenerator.instance;

        if (gen == null || gen.texture3D == null)
        {
            Debug.LogWarning("CloudParticle_Fancy: no WorleyNoiseGenerator");
            return;
        }
        if (genPerlin == null || gen.texture3D == null)
        {
            Debug.LogWarning("CloudParticle_Fancy: no PerlinNoiseGenerator");
            return;
        }


        // Because the shader samples far outside 0-1 so the texture must repeat instead of clamping at its edges
        gen.texture3D.wrapMode = TextureWrapMode.Repeat;
        genPerlin.texture2D.wrapMode = TextureWrapMode.Repeat;

        // rend.material makes a private copy of the material for this object so the original shared RaymarchCloud.mat asset on disk would not be modify


        // use one big container for Fancy cuz original pocket method would result in blocky effect
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        rend.GetPropertyBlock(block);
        block.SetTexture(DensityTexID, gen.texture3D);
        block.SetTexture(ClusterTopTexID, genPerlin.texture2D);
        block.SetTexture(ClusterBotTexID, genPerlin.texture2DBot);

        rend.SetPropertyBlock(block);
    }

    private void Update()
    {
        if (player != null) 
        {
            Vector3 Goto = player.transform.position;
            transform.position = new Vector3(Goto.x,transform.position.y , Goto.z);
        }
    }
}
