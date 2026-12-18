using UnityEngine;

public class GameManagerMaster : MonoBehaviour 
{
    public static GameManagerMaster Instance { get; private set; }
    public static float gameStage { get; private set; }

    public bool completedTutorial = false;

    public bool pickedUpTicket = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetStage(float stage)
    {
        gameStage = stage;
        Debug.Log($"Game stage set to: {stage}");
    }

    public void ProgressStage(float stage)
    {
        if (gameStage < stage)
        {
            gameStage = stage;
            Debug.Log($"Game stage progressed to: {stage}");
        }
    }
}