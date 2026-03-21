using UnityEngine;
//using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    

    public float moveSpeed = 5f;
    public float jumpForce = 12f;
    
    private Rigidbody2D rb;
    private bool isGrounded = false;

    //private int score = 0;
    //private int health = 100;

    //public TextMeshProUGUI healthText;
    //public TextMeshProUGUI scoreText;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //UpdateUI();
    }
    
    void Update()
    {
        // Horizontal movement
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        
        // Jumping
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            AudioManager.Instance.PlaySoundEffect(AudioManager.Instance.jumpSound);
        }


    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

    }
    
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            GameManager.Instance.TakeDamage(10);
        }
    }

    /*
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            score += 10;
            Destroy(other.gameObject);
            UpdateUI();
        }
    }
    
    void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Health: " + health);
        UpdateUI();
        
        if (health <= 0)
        {
            Debug.Log("Player died!");
            GameOver();
        }
    }
    */


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            GameManager.Instance.AddScore(10);
            CoinPoolManager.Instance.ReturnCoin(collision.gameObject);
        }
        
    }

    /*
    void UpdateUI()
    {
        healthText.text = "" + health;
        scoreText.text = "" + score;
    }
    */
    void GameOver()
    {
        CoinPoolManager.Instance.ResetAllCoins();
        //PlayerPrefs.SetInt("FinalScore", score);
        SceneManager.LoadScene("GameOver");
    }


}
