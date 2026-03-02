using System.Collections;
using UnityEngine;

public class RotateDoor : MonoBehaviour
{
    public Vector3 targetRotation = new Vector3(0, -90, 0);
    public float rotateDuration = 0.5f;
    public Transform pivotPoint;
    public GameTimer gameTimer;

    private bool hasRotated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key") && !hasRotated)
        {
            StartCoroutine(RotateTo());
        }
    }

    IEnumerator RotateTo()
    {
        hasRotated = true;
        Quaternion startRot = pivotPoint.rotation;
        Quaternion endRot = startRot * Quaternion.Euler(targetRotation);
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime / rotateDuration;
            pivotPoint.rotation = Quaternion.Lerp(startRot, endRot, t);
            yield return null;
        }

        pivotPoint.rotation = endRot;

        if (gameTimer != null)
        {
            gameTimer.StopTimer();
            gameTimer.timerDisplay.gameObject.SetActive(false);
        }
    }
}