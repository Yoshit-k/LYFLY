
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("References")]
    public UIManager uiManager;
    public GameOverAudio gameOverAudio;

    private bool isPaused = false;
    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (isGameOver)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isGameOver)
            return;

        isPaused = true;
        Time.timeScale = 0f;

        uiManager.ShowPausePanel();
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        uiManager.HidePausePanel();
    }

    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        isPaused = false;

        Time.timeScale = 0f;

        uiManager.HidePausePanel();
        uiManager.ShowGameOverPanel();

        if (gameOverAudio != null)
        {
            gameOverAudio.PlayGameOverMusic();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
}
