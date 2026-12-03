using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;

    public int bossScore = 500;
    public GameObject boss;
    public Transform bossSpawnPoint;
    public EnemySpawner enemySpawner;

    public GameObject bossWarning;
    public GameObject bossUI;

    public Slider bossHealthBar;

    public GameObject gameOverPanel;
    public GameObject winPanel;

    public TextMeshProUGUI gameOverScore;
    public TextMeshProUGUI winScore;

    private bool bossStarted = false;
    private bool gameEnded = false;

    void Start()
    {
        Time.timeScale = 1f;

        score = 0;
        scoreText.text = "Score: " + score;

        bossWarning.SetActive(false);
        bossUI.SetActive(false);
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
    }

    public void AddScore(int amount)
    {
        if (gameEnded) return;

        score += amount;
        scoreText.text = "Score: " + score;

        if (score >= bossScore && !bossStarted)
        {
            StartCoroutine(StartBoss());
        }
    }

    IEnumerator StartBoss()
    {
        bossStarted = true;
        enemySpawner.StopSpawning();

        yield return StartCoroutine(BlinkWarning());

        bossUI.SetActive(true);
        Instantiate(boss, bossSpawnPoint.position, Quaternion.identity);
    }

    IEnumerator BlinkWarning()
    {
        for (int i = 0; i < 5; i++)
        {
            bossWarning.SetActive(true);
            yield return new WaitForSeconds(0.3f);

            bossWarning.SetActive(false);
            yield return new WaitForSeconds(0.3f);
        }
    }

    public void UpdateBossHealth(int currentHealth, int maxHealth)
    {
        bossHealthBar.maxValue = maxHealth;
        bossHealthBar.value = currentHealth;
    }

    public void PlayerDied()
    {
        if (gameEnded) return;

        gameEnded = true;
        gameOverScore.text = "Final Score: " + score;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void BossDefeated()
    {
        if (gameEnded) return;

        gameEnded = true;
        bossUI.SetActive(false);
        winScore.text = "Final Score: " + score;
        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
