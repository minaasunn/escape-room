using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float timeLimit = 300f;
    public TextMeshPro timerDisplay;

    [Header("Lose Screen")]
    public Transform loseRoomSpawnPoint;
    public Transform playerTransform;
    public string loseText = "Time's Up!";
    public float fadeDuration = 3f;

    [Header("Reset Settings")]
    public Transform startSpawnPoint;

    private float timeRemaining;
    private bool timerRunning = true;

    void Start()
    {
        timeRemaining = timeLimit;
    }

    void Update()
    {
        if (!timerRunning) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            timerRunning = false;
            StartCoroutine(ShowLoseScreen());
        }

        UpdateTimerDisplay();
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        timerDisplay.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    IEnumerator ShowLoseScreen()
    {
        yield return StartCoroutine(FadeScreen.instance.FadeToBlack());

        if (playerTransform != null)
        {
            Vector3 cameraOffset = Camera.main.transform.position - playerTransform.position;
            cameraOffset.y = 0;
            playerTransform.position = loseRoomSpawnPoint.position - cameraOffset;
        }

        timerDisplay.text = loseText;

        yield return StartCoroutine(FadeScreen.instance.FadeFromBlack());
    }

    public void StopTimer()
    {
        timerRunning = false;
    }

    public void ResetGame()
    {
        StartCoroutine(ResetFade());
    }

    IEnumerator ResetFade()
    {
        yield return StartCoroutine(FadeScreen.instance.FadeToBlack());
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}