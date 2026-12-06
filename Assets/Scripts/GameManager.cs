using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int totalCoins = 0;
    public int lives = 3;
    public bool isPlaying = false;

    [Header("UI Элементы")]
    public Text coinsText;
    public Text livesText;
    public GameObject startPanel;
    public GameObject gameOverPanel;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 0f;
        startPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        UpdateUI();
    }

    public void StartGame()
    {
        isPlaying = true;
        startPanel.SetActive(false);
        Time.timeScale = 1f;
        ResetGame();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddCoins(int amount)
    {
        totalCoins += amount;
        UpdateUI();
    }

    public void LoseLife(int amount)
    {
        if (!isPlaying) return;

        lives -= amount;
        if (lives < 0) lives = 0;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    public void AddLife(int amount)
    {
        lives += amount;
        UpdateUI();
    }

    void GameOver()
    {
        isPlaying = false;
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
    }

    void UpdateUI()
    {
        if (coinsText != null) coinsText.text = "Монеты: " + totalCoins;
        if (livesText != null) livesText.text = "Жизни: " + lives;
    }

    void ResetGame()
    {
        totalCoins = 0;
        lives = 3;
        UpdateUI();
    }
}