// FILE: GameManager.cs (ĐÃ THÊM ÂM THANH GAME OVER)
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Scene References")]
    public PlayerController playerController;

    [Header("Debug Menu")]
    public GameObject debugPanel;

    [Header("Difficulty Settings")]
    public float speedMultiplier = 1f;
    public float difficultyIncreaseRate = 0.05f;

    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public GameObject gameOverPanel;

    [Header("Scoring Speed")]
    public float timePerPoint = 0.1f;
    
    private int score;
    private int highScore;
    private float timer;
    private bool isGameOver;
    private const string HighScoreKey = "HighScore";

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        isGameOver = false;
        score = 0;
        timer = 0f;
        speedMultiplier = 1f;
        
        gameOverPanel.SetActive(false);
        debugPanel?.SetActive(false);
        
        Time.timeScale = 1f;

        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        
        UpdateScoreUI();
        UpdateHighScoreUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            if (debugPanel != null)
            {
                bool isDebugActive = !debugPanel.activeSelf;
                debugPanel.SetActive(isDebugActive);
                Time.timeScale = isDebugActive ? 0f : 1f;
            }
        }

        if (isGameOver) return;

        speedMultiplier += difficultyIncreaseRate * Time.deltaTime;
        
        timer += Time.deltaTime;
        if (timer >= timePerPoint)
        {
            score++;
            UpdateScoreUI();
            timer = 0f;
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(1.5f);
        gameOverPanel.SetActive(true);

        // PHÁT ÂM THANH KHI MÀN HÌNH GAME OVER HIỆN RA
        AudioManager.Instance.PlaySFX("GameOver");

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
            UpdateHighScoreUI();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void AddScore(int pointsToAdd)
    {
        if (isGameOver) return;
        score += pointsToAdd;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
    }

    private void UpdateHighScoreUI()
    {
        if (highScoreText != null) highScoreText.text = "High Score: " + highScore;
    }
}