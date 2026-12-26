
using UnityEngine;
using System.Collections;

public class GameEndingManager : MonoBehaviour
{
    [Header("Grim Reaper")]
    public GameObject grimReaperPrefab;
    public Transform grimReaperSpawnPoint;

    [Header("Camera")]
    public CameraZoom cameraZoom;

    [Header("Player Ending Animation")]
    public Animator playerAnimator;
    public float waitAfterZoom = 1f;

    private bool endingStarted = false;

    public void StartEnding()
    {
        if (endingStarted)
            return;

        endingStarted = true;
        StartCoroutine(EndingSequence());
    }

    IEnumerator EndingSequence()
    {
        Instantiate(
            grimReaperPrefab,
            grimReaperSpawnPoint.position,
            Quaternion.identity
        );

        Debug.Log("Grim Reaper appeared!");

        yield return new WaitForSeconds(2f);

        cameraZoom.ZoomIn();

        // Wait for the camera zoom to finish
        yield return new WaitForSeconds(
            cameraZoom.zoomDuration + waitAfterZoom
        );

        // Play player's ending animation
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("Ending");
        }

        Debug.Log("Player ending animation started!");
    }
}
