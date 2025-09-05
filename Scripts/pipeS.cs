using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipeS : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject pipePrefab;    // Pipe prefab assign karo
    public float spawnRate = 2f;     // Kitne second baad pipe spawn ho
    public float minY = -1f;         // Minimum height
    public float maxY = 3f;          // Maximum height

    void Start()
    {
        // Pipe har "spawnRate" second baad spawn hogi
        InvokeRepeating("SpawnPipe", 1f, spawnRate);
    }

    void SpawnPipe()
    {
        // Random height choose karo
        float randomY = Random.Range(minY, maxY);

        // Pipe ka spawn position
        Vector3 spawnPos = new Vector3(transform.position.x, randomY, 0f);

        // Nayi pipe bana do
        Instantiate(pipePrefab, spawnPos, Quaternion.identity);
    }
}
