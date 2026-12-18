using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TutorialTimelineHandler : MonoBehaviour
{
    [Header("Clock")]
    [SerializeField] private GameObject clock;
    [SerializeField] private Sprite[] clockSprites;
    [SerializeField] private int totalTime = 150;
    [SerializeField] private float secondsPerSprite = 30f;

    [Header("Characters")]
    [SerializeField] private GameObject oldman;
    [SerializeField] private GameObject baker;
    [SerializeField] private GameObject ticketMaster;
    [SerializeField] private GameObject captain;
    [SerializeField] private GameObject ticketVendor;

    private SpriteRenderer clockRenderer;

    public float Elapsed { get; private set; }
    public float TimeRemaining => Mathf.Max(0f, totalTime - Elapsed);
    public bool ClockRunning { get; private set; }

    private void Awake()
    {
        clockRenderer = clock.GetComponent<SpriteRenderer>();
    }

    public void BeginTutorialTimeline()
    {
        StartCoroutine(TutorialTimeline());
    }

    private IEnumerator TutorialTimeline()
    {
        yield return new WaitForSeconds(1f);

        // Wait until the player has spoken to the Wizard Shrew (see TutorialStartGate).
        yield return new WaitUntil(() => TutorialStartGate.Open);

        // Start the clock in parallel (no yield return, so we don't wait for it)
        StartCoroutine(RunClock());

        // Everything below is timed against the clock
        yield return WaitUntilElapsed(10f);
        // e.g. oldman does something at 10s

        yield return WaitUntilElapsed(45f);
        // e.g. baker does something at 45s

        yield return WaitUntilElapsed(totalTime);
        // clock finished
    }

    private WaitUntil WaitUntilElapsed(float seconds)
    {
        return new WaitUntil(() => Elapsed >= seconds);
    }

    private IEnumerator RunClock()
    {
        Elapsed = 0f;
        ClockRunning = true;
        int currentIndex = -1;
        UpdateClockSprite(0, ref currentIndex);

        while (Elapsed < totalTime)
        {
            Elapsed = Mathf.Min(totalTime, Elapsed + Time.deltaTime);

            int step = Mathf.FloorToInt(Elapsed / secondsPerSprite);
            UpdateClockSprite(step % clockSprites.Length, ref currentIndex);

            yield return null;
        }

        ClockRunning = false;
    }

    private void UpdateClockSprite(int index, ref int currentIndex)
    {
        if (index == currentIndex) return;
        currentIndex = index;

        if (clockRenderer != null) clockRenderer.sprite = clockSprites[index];
    }
}