using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    List<GameObject> gameObjects = new List<GameObject>();

    int i = 0;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            gameObjects[i].SetActive(false);
            i++;
            if (i >= gameObjects.Count) 
            {
                i = 0;
            }
            gameObjects[i].SetActive(true);
        }
    }
}
