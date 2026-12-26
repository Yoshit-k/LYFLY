
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject gameplayHUD;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject levelCompletePanel;

    void Start()
    {
        ShowGameplayHUD();

        HidePausePanel();
        HideGameOverPanel();
        HideLevelCompletePanel();
    }

    public void ShowGameplayHUD()
    {
        gameplayHUD.SetActive(true);
    }

    public void HideGameplayHUD()
    {
        gameplayHUD.SetActive(false);
    }

    public void ShowPausePanel()
    {
        pausePanel.SetActive(true);

        if (CursorManager.Instance != null)
            CursorManager.Instance.SetPaused(true);
    }

    public void HidePausePanel()
    {
        pausePanel.SetActive(false);

        if (CursorManager.Instance != null)
            CursorManager.Instance.SetPaused(false);
    }

    public void ShowGameOverPanel()
    {
        HideGameplayHUD();
        gameOverPanel.SetActive(true);

        if (CursorManager.Instance != null)
            CursorManager.Instance.ShowCursor();
    }

    public void HideGameOverPanel()
    {
        gameOverPanel.SetActive(false);
    }

    public void ShowLevelCompletePanel()
    {
        HideGameplayHUD();
        levelCompletePanel.SetActive(true);

        if (CursorManager.Instance != null)
            CursorManager.Instance.ShowCursor();
    }

    public void HideLevelCompletePanel()
    {
        levelCompletePanel.SetActive(false);
    }
}
