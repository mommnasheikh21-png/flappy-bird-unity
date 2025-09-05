using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipesMovement : MonoBehaviour
{
    [SerializeField] private float speed = 50f;
    [SerializeField] private float pipeDeadzon = 2f;
    private float width;
    void Start()
    {
       // width = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position =  transform.position+ Vector3.left * speed * Time.deltaTime;

        // Agar pipe screen se bahar chala jaye toh usse destroy kar dete hain
        if (transform.position.x < -8f) // Screen se bahar hone par
        {
            Destroy(gameObject);
        }
        if (transform.position.x < -width)
        {
            // Background ko dobara right side pe le jao
            Vector3 newPos = transform.position;
            newPos.x += 2 * width;   // Do background ke width ka offset
            transform.position = newPos;
        }
        if (transform.position.x < pipeDeadzon)
        {
            Destroy(gameObject);
        }
    }
}
