using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    
    public static GameManager instance;

    [Header("References")]
    public Text scoreText;
    public Text livesText;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public RectTransform gameOverText;
    public RectTransform restartButton;
    public GameObject pauseButton;
    public GameObject swipeManager;
    public GameObject spawnManager;

    [Header("Game Settings")]
    public int maxLives = 3;

    [Header("Animation Settings")]
    public float textSlideSpeed = 100f;
    public float textSlideRange = 150f;
    public float buttonRotateSpeed = 180f;

    public int lives;
    public int score;
    private bool isPaused = false;
    private bool gameOver = false;

    private Vector2 goOriginalPos;
    private float bombLifeLossCooldown = 0.2f;
    private float lastBombLifeLossTime = -999f;

    public RectTransform finalScoreText;
    private Vector2 finalScoreOriginalPos;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        lives = maxLives;
        score = 0;
        UpdateScoreText();
        UpdateLivesText();
        if (pausePanel)
        {
            pausePanel.SetActive(false);
        }
        if (gameOverPanel)
        {
            gameOverPanel.SetActive(false);
        }
        goOriginalPos = gameOverText.anchoredPosition;
        finalScoreOriginalPos = finalScoreText.anchoredPosition;
    }

    void Update()
    {
        if (gameOver)
        {
            AnimateGameOverUI();
        }
    }

    public void AddScore(int amount)
    {
        if (gameOver)
        {
            return;
        }
        score += amount;
        AchievementManager.instance.CheckAchievements();
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }

    public void LoseLife()
    {
        if (gameOver)
        {
            return;
        }
        if (Time.time < lastBombLifeLossTime + bombLifeLossCooldown)
        {
            return;
        }
        lastBombLifeLossTime = Time.time;
        lives -= 1;
        UpdateLivesText();
        if (lives <= 0)
        {
            TriggerGameOver();
        }
    }

    void UpdateLivesText()
    {
        if (livesText)
        {
            livesText.text = "Lives: " + lives.ToString();
        }
    }

    public void PauseButton()
    {
        isPaused = !isPaused;
        if (!isPaused)
        {
            Time.timeScale = 0f;
            pausePanel.SetActive(true);
            pauseButton.SetActive(false);
            swipeManager.SetActive(false);
        }
    }

    public void ResumeButton()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            Time.timeScale = 1f;
            pausePanel.SetActive(false);
            pauseButton.SetActive(true);
            swipeManager.SetActive(true);
        }
    }

    void TriggerGameOver()
    {
        gameOver = true;
        AudioManager.instance?.PlayGameOverSound();
        if (gameOverPanel)
        {
            gameOverPanel.SetActive(true);
            pauseButton.SetActive(false);
            swipeManager.SetActive(false);
            spawnManager.SetActive(false);
            scoreText.enabled = false;
            livesText.enabled = false;
        }
        GooglePlayGamesManager.instance.AddScoreToLeaderboard();
        AdsManager.Instance.interstitialAds.ShowInterstitialAd();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void AnimateGameOverUI()
    {
        if (gameOverText)
        {
            float x = Mathf.Sin(Time.time * textSlideSpeed * 0.01f) * textSlideRange;
            gameOverText.anchoredPosition = goOriginalPos + new Vector2 (x, 0);
        }
        if (finalScoreText)
        {
            float x2 = Mathf.Sin((Time.time + 0.8f) + textSlideSpeed * 0.01f) * (textSlideRange * 0.8f);
            finalScoreText.anchoredPosition = finalScoreOriginalPos + new Vector2(x2, 0);
            Text t = finalScoreText.GetComponent<Text>();
            if (t)
            {
                t.text = "Score: " + score.ToString();
            }
        }
        if (restartButton)
        {
            restartButton.Rotate(Vector3.forward * buttonRotateSpeed * Time.unscaledDeltaTime);
        }
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
