
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance;

    private bool cursorVisible = true;
    private bool isPaused = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ShowCursor();
    }

    void Update()
    {
        if (isPaused)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            cursorVisible = !cursorVisible;

            if (cursorVisible)
                ShowCursor();
            else
                HideCursor();
        }
    }

    public void ShowCursor()
    {
        cursorVisible = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void HideCursor()
    {
        cursorVisible = false;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;

        if (paused)
            ShowCursor();
        else
            HideCursor();
    }

    void OnDisable()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
