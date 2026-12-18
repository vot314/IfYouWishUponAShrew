
using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField] private float startingTime = 60f;

    [Header("UI Reference")]
    [SerializeField] private TMP_Text timerText;

    [Header("Game Manager")]
    [SerializeField] private RatGameManager gameManager;

    private float remainingTime;
    private bool timerRunning = true;

    private void Start()
    {
        remainingTime = startingTime;
        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (!timerRunning)
        {
            return;
        }

        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            remainingTime = Mathf.Max(remainingTime, 0);

            UpdateTimerDisplay();
        }

        if (remainingTime <= 0)
        {
            timerRunning = false;
            timerText.text = "0:00";

            Debug.Log("TIME'S UP!");

            gameManager.TimeUp();
        }
    }

    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);

        timerText.text = string.Format("{0}:{1:00}", minutes, seconds);
    }
}
