
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    public CanvasGroup fadePanel;
    public float fadeDuration = 1f;
    public bool fadeInOnStart = false;

    private bool isTransitioning = false;

    IEnumerator Start()
    {
        if (fadeInOnStart)
        {
            fadePanel.alpha = 1f;
            yield return Fade(1f, 0f);
        }
        else
        {
            fadePanel.alpha = 0f;
        }
    }

    public void LoadSceneWithFade(string sceneName)
    {
        if (!isTransitioning)
            StartCoroutine(FadeAndLoad(sceneName));
    }

    IEnumerator FadeAndLoad(string sceneName)
    {
        isTransitioning = true;

        yield return Fade(0f, 1f);

        SceneManager.LoadScene(sceneName);
    }

    IEnumerator Fade(float startAlpha, float targetAlpha)
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            fadePanel.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                timer / fadeDuration
            );

            yield return null;
        }

        fadePanel.alpha = targetAlpha;
    }
}
