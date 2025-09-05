using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class gameManager : MonoBehaviour
{
    public GameObject pipe;
   public float spawnRate = 2f;
    public float hieghtOffSet;
    public static gameManager instance;
   public float timer;

    void Awake()
    {
        if (instance == null) { 
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    else{
         Destroy(gameObject); }
    
}
    private void Start()
    {
        SpawnPipw();
    }
    private void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            SpawnPipw();
            timer = 0;
        }
    }
    void SpawnPipw()
    {
        float lowestPoint = transform.position.y - hieghtOffSet;
        float heightestPoint = transform.position.y + hieghtOffSet;

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, heightestPoint), 0), transform.rotation);
    }
}
