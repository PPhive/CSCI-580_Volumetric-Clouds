using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [SerializeField]
    public List<GameObject> methods = new List<GameObject>();
    public List<GameObject> particles = new List<GameObject>();
    GameObject player;

    int i = 0;

    public float resolution;
    public float scale = 2;

    private void Awake()
    {
        instance = this;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 45;//Lmao
    }

    void Start()
    {
        resolution = PerlinNoiseGenerator.instance.texture2D.width * scale;
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            methods[i].SetActive(false);
            i++;
            if (i >= methods.Count) 
            {
                i = 0;
            }
            methods[i].SetActive(true);
        }

        float playerX = player.transform.position.x;
        float playerZ = player.transform.position.z;
        int playerTileX = (int)Mathf.Round((playerX / resolution));
        int playerTileZ = (int)Mathf.Round((playerZ / resolution));
        for (int i = 0; i < particles.Count;) 
        {
            GameObject particle = particles[i];
            if (particle == null)
            {
                particles.RemoveAt(i);
            }
            else 
            {
                /*
                if (Mathf.Abs(playerPosX - particle.transform.position.x) > resolution / 2)
                {
                    int tileX = (int)Mathf.Round(particle.transform.position.x / resolution);
                    particle.transform.position += Vector3.right * (playerPosX - tileX) * resolution;
                }
                if (Mathf.Abs(playerPosZ - particle.transform.position.z) > resolution / 2)
                {
                    int tileZ = (int)Mathf.Round(particle.transform.position.z / resolution);
                    particle.transform.position += Vector3.forward * (playerTileZ - tileZ) * resolution;
                }
                i++; //Only check next if paricle actually exists.
                */

                if (Mathf.Abs(playerX - particle.transform.position.x) > resolution / 2)
                {
                    float diff = playerX - particle.transform.position.x;
                    int sign = (int)Mathf.Sign(diff);
                    particle.transform.position += Vector3.right * ((int)(diff / resolution) + sign) * resolution;
                }
                if (Mathf.Abs(playerZ - particle.transform.position.z) > resolution / 2)
                {
                    float diff = playerZ - particle.transform.position.z;
                    int sign = (int)Mathf.Sign(diff);
                    particle.transform.position += Vector3.forward * ((int)(diff / resolution) + sign) * resolution;
                }
                i++; //Only check next if paricle actually exists.

            }
        }
    }
}
