using UnityEngine;

public class CloudParticle_Billboard : MonoBehaviour
{
    static readonly int PerlinID = Shader.PropertyToID("_BaseMap");
    static readonly int WorleyID = Shader.PropertyToID("_WorleyMap");

    CloudParticle myParticle;

    [SerializeField]
    GameObject clone;

    void Start()
    {
        Material mat = transform.GetChild(0).GetComponent<Renderer>().sharedMaterial;

        if (mat.GetTexture(PerlinID) == null)
        {
            mat.SetTexture(PerlinID, PerlinNoiseGenerator.instance.texture2D);
        }

        if (mat.GetTexture(WorleyID) == null)
        {
            mat.SetTexture(WorleyID, WorleyNoiseGenerator.instance.texture2D);
        }

        myParticle = GetComponent<CloudParticle>();
        transform.localScale = Vector3.one * myParticle.noiseGap * 50;

        
        if (myParticle.noiseGap > 0.5f)
        {
            GameObject cloneSpawned = Instantiate(clone, transform.parent);
            cloneSpawned.GetComponent<CloudParticle>().noiseGap = myParticle.noiseGap - 0.3f;
            cloneSpawned.transform.position += Vector3.up * myParticle.noiseGap * 50 / 2;
        }
    }
}
