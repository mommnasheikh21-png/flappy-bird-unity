using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class birdScript : MonoBehaviour
{
    public float jump = 5f;   // Bird ki jump force
    private Rigidbody2D rb;
    private scoreManager scoreManager;
    [SerializeField] private float birdDeadZone =-15;
    public float lowerBound = -5f;  
    public float upperBound = 5f;

    public GameObject gameOverPanel;

    void Start()
    {
        // Sirf Bird ka Rigidbody2D lo, Ground ka nahi
        rb = GetComponent<Rigidbody2D>();
        scoreManager = FindObjectOfType<scoreManager>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Bird ki velocity zero karke jump karwate hain
            rb.velocity = Vector2.zero;
            rb.AddForce(Vector2.up * jump, ForceMode2D.Impulse);
        }
        if (transform.position.y <birdDeadZone)
        {
            Destroy(gameObject);
        }
        if (transform.position.y < lowerBound || transform.position.y > upperBound)
        {
            GameOver();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PipeGap"))
        {
            scoreManager.AddScore(1); // ✅ Score +1
           // Destroy(other.gameObject); // Coin destroy

        }
        if (other.gameObject.tag == "PipeGap")
        {

            Debug.Log("update");
        }
        if (other.gameObject.CompareTag("pipe")) // Agar trigger collider hai
        {
            GameOver();
        }

    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("pipe")) // Pipes ko "Pipe" tag do
        {
            GameOver();
        }

    }
    void GameOver()
    {
        // Bird ko disable karna optional
        gameObject.SetActive(false);

        // Game Over Panel show karna
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Game wapas normal ho
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Scene reload hogi
    }

}
    
