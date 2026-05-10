using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text coinCountText;

    [Header("Win Screen")]
    [SerializeField] private GameObject winScreen;
    [SerializeField] private TMP_Text winScoreText;   // Win panel içindeki skor yazısı
    [SerializeField] private TMP_Text winCoinsText;   // Win panel içindeki coin yazısı
    [SerializeField] private TMP_Text winTimeText;    // Win panel içindeki süre yazısı

    [Header("Game Over Screen")]
    [SerializeField] private GameObject gameOverScreen;

    [Header("HUD Extras")]
    [SerializeField] private GameObject crosshair;

    [Header("Settings")]
    [SerializeField] private float gameDuration = 120f;

    private int score;
    private int totalCoins;
    private int collectedCoins;
    private float timeRemaining;
    private bool isGameActive;

    // Öldürülen düşmanların kayıtı
    private List<string> killedEnemies = new List<string>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        totalCoins     = GameObject.FindGameObjectsWithTag("Coin").Length;
        collectedCoins = 0;
        score          = 0;
        timeRemaining  = gameDuration;
        isGameActive   = true;
        


        winScreen.SetActive(false);
        gameOverScreen.SetActive(false);

        RefreshUI();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBGM();
    }

    private void Update()
    {
        Debug.Log("Bulunan coin sayısı: " + collectedCoins);
        if (!isGameActive) return;

        timeRemaining -= Time.deltaTime;
        timerText.text = "Time: " + Mathf.CeilToInt(timeRemaining);

        if (timeRemaining <= 0f)
            TriggerGameOver();
    }

    public void RegisterCollect(int points)
    {
        score += points;
        collectedCoins++;

        scoreText.text = "Score: " + score;

        if (coinCountText != null)
            coinCountText.text = "Coins: " + collectedCoins + " / " + totalCoins;

        // Tüm coinler toplandıysa WIN
        if (collectedCoins >= totalCoins && totalCoins > 0)
            TriggerWin();
    }

    public void RegisterKill(string enemyName)
    {
        killedEnemies.Add(enemyName);
        score += 10;
        scoreText.text = "Score: " + score;
        Debug.Log($"Killed: {enemyName} | Total kills: {killedEnemies.Count}");
    }

    public int GetKillCount() => killedEnemies.Count;

    public List<string> GetKilledEnemies() => new List<string>(killedEnemies);

    public void UpdateHealthUI(int hp)
    {
        healthText.text = "HP: " + hp;
    }

    public void TriggerWin()
    {
        if (!isGameActive) return;
        EndGame();

        // Win ekranındaki detayları doldur
        int timeBonus = Mathf.Max(0, Mathf.FloorToInt(timeRemaining)) * 2; // saniye başı 2 puan bonus
        int finalScore = score + timeBonus;

        if (winScoreText != null)
            winScoreText.text = "Score: " + finalScore;

        if (winCoinsText != null)
            winCoinsText.text = "Coins: " + collectedCoins + " / " + totalCoins + "  |  Kills: " + killedEnemies.Count;

        if (winTimeText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            winTimeText.text = string.Format("Time Left: {0:00}:{1:00}  (+{2} bonus pts)", minutes, seconds, timeBonus);
        }

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayWinSFX();

        winScreen.SetActive(true);
    }

    public void TriggerGameOver()
    {
        if (!isGameActive) return;
        EndGame();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOverSFX();

        gameOverScreen.SetActive(true);
    }

    private void EndGame()
    {
        isGameActive = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (crosshair != null) crosshair.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked; // fareyi tekrar kilitle
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void RefreshUI()
    {
        scoreText.text = "Score: 0";
        timerText.text = "Time: " + Mathf.CeilToInt(gameDuration);
        healthText.text = "HP: 4";

        if (coinCountText != null)
            coinCountText.text = "Coins: 0 / " + totalCoins;
    }
}