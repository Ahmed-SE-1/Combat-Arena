using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject winPanel;
    public GameObject losePanel;
    public bool isGameOver = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Update()
    {
        // Har frame check karein
        if (!isGameOver)
        {
            CheckWinCondition();
        }
    }

    void CheckWinCondition()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject[] monsters = GameObject.FindGameObjectsWithTag("Monster");

        // Agar koi bhi dushman ya monster nahi bacha
        if (enemies.Length == 0 && monsters.Length == 0)
        {
            WinGame();
        }
    }

    public void WinGame()
    {
        isGameOver = true;
        winPanel.SetActive(true);
        FreezeGame();
    }

    public void LoseGame()
    {
        isGameOver = true;
        losePanel.SetActive(true);
        FreezeGame();
    }

    void FreezeGame()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // --- BUTTON FUNCTIONS ---
    public void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}