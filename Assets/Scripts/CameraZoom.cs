
using UnityEngine;
using System.Collections;

public class CameraZoom : MonoBehaviour
{
    public float targetZoom = 3f;
    public float zoomDuration = 2f;

    private Camera cam;
    private bool zoomStarted = false;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    public void ZoomIn()
    {
        if (!zoomStarted)
        {
            zoomStarted = true;
            StartCoroutine(ZoomCoroutine());
        }
    }

    IEnumerator ZoomCoroutine()
    {
        float startZoom = cam.orthographicSize;
        float timer = 0f;

        while (timer < zoomDuration)
        {
            timer += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(timer / zoomDuration);

            cam.orthographicSize = Mathf.Lerp(
                startZoom,
                targetZoom,
                progress
            );

            yield return null;
        }

        cam.orthographicSize = targetZoom;

        Debug.Log("Camera zoom completed!");
    }
}
