using UnityEngine;

//This code takes 
public class CloudParticle : MonoBehaviour
{
    [SerializeField]
    public float noiseGap;

    private void Start()
    {
        GameManager.instance.particles.Add(gameObject);
    }
}
