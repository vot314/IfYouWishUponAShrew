using UnityEngine;
using TMPro;

/// <summary>
/// Tutorial: the clock doesn't start until the player has talked to the Wizard Shrew.
/// A glow pulses around him until then and the objective reads "Talk to the Wizard Shrew."
/// Only the first visit is gated: after a time rewind the clock starts straight away.
/// Scenes without this component are never gated (Open defaults to true).
/// </summary>
public class TutorialStartGate : MonoBehaviour
{
    public static bool Open { get; private set; } = true;
    private static bool talkedOnce;

    [SerializeField] private DialogueData wizardDialogue;
    [SerializeField] private GameObject glow;
    [SerializeField] private TMP_Text objectiveLabel;
    [SerializeField] private string objectiveText = "Talk to the Wizard Shrew.";

    // A fresh playthrough (back at the title or the modern day) gates the tutorial again.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Hook()
    {
        talkedOnce = false;
        Open = true;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += (scene, mode) =>
        {
            if (scene.name == "MainMenu" || scene.name == "ModernDay1") talkedOnce = false;
        };
    }

    private void Awake()
    {
        Open = talkedOnce;
        if (glow != null) glow.SetActive(!Open);
    }

    private void Start()
    {
        if (!Open && objectiveLabel != null) objectiveLabel.text = objectiveText;
        if (DialogueManager.Instance != null) DialogueManager.Instance.OnDialogueEnded += OnEnded;
    }

    private void OnDestroy()
    {
        if (DialogueManager.Instance != null) DialogueManager.Instance.OnDialogueEnded -= OnEnded;
        Open = true; // never leave other scenes gated
    }

    private void OnEnded()
    {
        if (Open || DialogueManager.Instance.LastDialogue != wizardDialogue) return;
        talkedOnce = true;
        Open = true;
        if (glow != null) glow.SetActive(false);
    }
}
