using UnityEngine;

/// <summary>
/// ShipScene: Mr. Moneybags only gives his real conversation (the one that leads to
/// inspecting the rats) once the player has finished talking to both the captain and
/// the miner. Until then he sends the player to whoever they still need to see.
/// Works by swapping the dialogue on his CheckInteraction; nothing else is changed.
/// </summary>
public class ShipTalkGate : MonoBehaviour
{
    [Header("NPCs")]
    [SerializeField] private CheckInteraction moneybags;
    [SerializeField] private CheckInteraction captain;
    [SerializeField] private CheckInteraction miner;

    [Header("Mr. Moneybags lines")]
    [Tooltip("His real conversation, unlocked once both are done.")]
    [SerializeField] private DialogueData moneybagsUnlocked;
    [SerializeField] private DialogueData needBoth;
    [SerializeField] private DialogueData needCaptain;
    [SerializeField] private DialogueData needMiner;

    private DialogueData captainDialogue;
    private DialogueData minerDialogue;
    private DialogueData started;
    private bool captainDone;
    private bool minerDone;

    private void Start()
    {
        if (moneybags == null) return;
        if (moneybagsUnlocked == null) moneybagsUnlocked = moneybags.Dialogue;
        captainDialogue = captain != null ? captain.Dialogue : null;
        minerDialogue = miner != null ? miner.Dialogue : null;

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueStarted += OnStarted;
            DialogueManager.Instance.OnDialogueEnded += OnEnded;
        }
        Refresh();
    }

    private void OnDestroy()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueStarted -= OnStarted;
            DialogueManager.Instance.OnDialogueEnded -= OnEnded;
        }
    }

    // Optional extra condition for counting a talk as done (used by the optional
    // Assets/Minigames add-on). When nothing sets it, talking is enough, as before.
    public static System.Func<DialogueData, bool> CountsAsDone;

    /// <summary>Marks the captain's or miner's part as done (e.g. after winning a minigame).</summary>
    public void MarkDone(DialogueData talk)
    {
        if (talk != null && talk == captainDialogue) captainDone = true;
        if (talk != null && talk == minerDialogue) minerDone = true;
        Refresh();
    }

    public bool CaptainDone => captainDone;
    public bool MinerDone => minerDone;

    private void OnStarted(DialogueData data) => started = data;

    private void OnEnded()
    {
        if (started == null) return;
        bool counts = CountsAsDone == null || CountsAsDone(started);
        if (started == captainDialogue && counts) captainDone = true;
        if (started == minerDialogue && counts) minerDone = true;
        started = null;
        Refresh();
    }

    private void Refresh()
    {
        DialogueData next;
        if (captainDone && minerDone) next = moneybagsUnlocked;
        else if (!captainDone && !minerDone) next = needBoth;
        else if (!captainDone) next = needCaptain;
        else next = needMiner;

        if (next != null) moneybags.SetDialogue(next);
    }
}
