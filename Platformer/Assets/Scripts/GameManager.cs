using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    // Define events
    public event Action<int> onScoreChanged;
    public event Action<int> onHealthChanged;
    public event Action onGameOver;
    
    private int score = 0;
    private int health = 100;
    
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    public void AddScore(int points)
    {
        score += points;
        onScoreChanged?.Invoke(score);
    }
    public int GetScore()
    {
        return score;
    }
    
    public void TakeDamage(int damage)
    {
        health -= damage;
        onHealthChanged?.Invoke(health);
        
        if (health <= 0)
        {
            onGameOver?.Invoke();
        }
    }


    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "GameScene")
        {
            score = 0;
            health = 100;
        }
    }
}

