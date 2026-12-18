
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RatGameManager : MonoBehaviour
{
    [Header("Heart Sprites")]
    [SerializeField] private Sprite heart_1;
    [SerializeField] private Sprite heart_0;

    [Header("Heart GameObjects (Left to Right)")]
    [SerializeField] private SpriteRenderer[] hearts = new SpriteRenderer[3];

    [Header("Score Bar")]
    [SerializeField] private Image scoreBarImage;
    [SerializeField] private Sprite[] scoreBarSprites = new Sprite[7];

    [Header("Rats Caught Counter")]
    [SerializeField] private TMP_Text ratsCaughtText;

    [Header("Good Rats Hit Counter (optional)")]
    [SerializeField] private TMP_Text goodRatsHitText;

    [Header("Instructions")]
    [SerializeField] private GameObject instructionsPanel;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Time Up")]
    [SerializeField] private GameObject timeUpPanel;

    [Header("Win")]
    [SerializeField] private GameObject winPanel;

    private int goodRatClicks = 0;
    private int badRatsCaught = 0;

    private bool gameOver = false;
    private bool gameStarted = false;

    private static bool hasPlayedBefore = false;

    public bool IsGameActive
    {
        get { return gameStarted && !gameOver; }
    }

    private void Awake()
    {
        gameStarted = hasPlayedBefore;

        if (gameStarted)
        {
            Time.timeScale = 1f;
        }
        else
        {
            Time.timeScale = 0f;
        }
    }

    private void Start()
    {
        // Restore all three hearts.
        foreach (SpriteRenderer heart in hearts)
        {
            heart.sprite = heart_1;
        }

        // Reset score bar.
        scoreBarImage.sprite = scoreBarSprites[0];

        // Reset rats caught counter.
        ratsCaughtText.text = "0/15";
        if (goodRatsHitText != null) goodRatsHitText.text = "0/3";

        // Hide all ending panels.
        gameOverPanel.SetActive(false);
        timeUpPanel.SetActive(false);
        winPanel.SetActive(false);

        // Show instructions only on the first visit.
        instructionsPanel.SetActive(!hasPlayedBefore);
    }

    public void StartGame()
    {
        if (gameOver || gameStarted)
        {
            return;
        }

        hasPlayedBefore = true;
        gameStarted = true;

        instructionsPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void RegisterBadRatCaught()
    {
        if (!IsGameActive)
        {
            return;
        }

        badRatsCaught++;

        // Update score bar.
        int index = Mathf.RoundToInt((badRatsCaught / 15f) * 6);
        index = Mathf.Clamp(index, 0, 6);

        scoreBarImage.sprite = scoreBarSprites[index];

        // Update counter.
        ratsCaughtText.text = badRatsCaught + "/15";

        Debug.Log("Bad rats caught: " + badRatsCaught);

        // Check whether the player has won.
        if (badRatsCaught >= 15)
        {
            TriggerWin();

            Debug.Log("YOU WON! You saved 5 shrews of Christmas Island!");
        }
    }

    public bool RegisterGoodRatClick()
    {
        if (!IsGameActive)
        {
            return true;
        }

        goodRatClicks++;

        Debug.Log("Good rats clicked: " + goodRatClicks);
        if (goodRatsHitText != null) goodRatsHitText.text = Mathf.Min(goodRatClicks, 3) + "/3";

        // Change hearts from right to left.
        int heartIndex = hearts.Length - goodRatClicks;
        hearts[heartIndex].sprite = heart_0;

        // Check whether all three hearts are exhausted.
        if (goodRatClicks >= 3)
        {
            TriggerGameOver();

            Debug.Log("GAME OVER! You clicked 3 good rats!");

            return true;
        }

        return false;
    }

    public void TriggerGameOver()
    {
        if (gameOver)
        {
            return;
        }

        gameOver = true;

        Sfx.Play("game_lose", 0.8f);

        gameOverPanel.SetActive(true);

        FreezeGame();
    }

    public void TimeUp()
    {
        if (gameOver || badRatsCaught >= 15)
        {
            return;
        }

        gameOver = true;

        Sfx.Play("game_lose", 0.8f);

        timeUpPanel.SetActive(true);

        Debug.Log("TIME UP! You did not catch 15 rats.");

        FreezeGame();
    }

    public void TriggerWin()
    {
        if (gameOver)
        {
            return;
        }

        gameOver = true;

        Sfx.Play("game_win", 0.8f);

        winPanel.SetActive(true);

        FreezeGame();
    }

    public void FreezeGame()
    {
        gameStarted = false;
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ContinueToShipArrivalCutscene()
    {
        // Resume normal time before loading the next scene.
        Time.timeScale = 1f;

        // Winning the rat hunt leads to tempvictory with the Rats group hidden.
        // The flag is read by TempVictorySetup in the loaded scene's Awake.
        TempVictorySetup.HideRatsOnLoad = true;

        // Fade out to black, load the scene, then fade back in (2 seconds total).
        ScreenTransition.FadeToScene("tempvictory", 2f);
    }
}
