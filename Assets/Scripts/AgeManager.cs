
using UnityEngine;
using TMPro;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class AgeManager : MonoBehaviour
{
    [Header("Age Settings")]
    public int startingAge = 7;
    public int maximumAge = 70;
    public float unitsPerAge = 25f;

    [Header("Scene Transition")]
    public string nextSceneName;
    public SceneTransition sceneTransition;

    [Header("Final Level Settings")]
    public bool isFinalLevel = false;
    public UnityEvent onFinalAgeReached;
    public GameObject finalBackdrop;
    public string mainMenuSceneName = "MainMenu";

    [Header("References")]
    public Transform player;
    public TextMeshProUGUI ageText;

    private float startingY;
    private float highestY;
    private int currentAge;

    private bool transitionStarted = false;

    void Start()
    {
        Time.timeScale = 1f;

        startingY = player.position.y;
        highestY = startingY;

        currentAge = startingAge;

        if (finalBackdrop != null)
            finalBackdrop.SetActive(false);

        UpdateAgeDisplay();
    }

    void Update()
    {
        if (transitionStarted)
            return;

        if (player.position.y > highestY)
        {
            highestY = player.position.y;

            int newAge = startingAge +
                Mathf.FloorToInt((highestY - startingY) / unitsPerAge);

            newAge = Mathf.Clamp(newAge, startingAge, maximumAge);

            if (newAge > currentAge)
            {
                currentAge = newAge;
                UpdateAgeDisplay();

                Debug.Log("Player Age: " + currentAge);

                if (currentAge >= maximumAge)
                {
                    transitionStarted = true;

                    if (isFinalLevel)
                    {
                        PauseGameAndShowFinalScreen();
                    }
                    else if (sceneTransition != null)
                    {
                        sceneTransition.LoadSceneWithFade(nextSceneName);
                    }
                    else
                    {
                        Debug.LogError("Scene Transition is not assigned!");
                    }
                }
            }
        }
    }

    void UpdateAgeDisplay()
    {
        ageText.text = "Age: " + currentAge;
    }

    public void PauseGameAndShowFinalScreen()
    {
        Time.timeScale = 0f;

        if (finalBackdrop != null)
            finalBackdrop.SetActive(true);

        onFinalAgeReached?.Invoke();
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
