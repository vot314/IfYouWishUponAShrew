using UnityEngine;

[System.Serializable]
public class DialogueChoice
{
    public string label;
    public DialogueData nextDialogue;
}

[System.Serializable]
public class DialogueLine
{
    public string speaker;
    [TextArea(2, 5)]
    public string text;
    public DialogueChoice[] choices;

    [UnityEngine.Tooltip("If greater than 0, this line auto-advances after it finishes typing, " +
        "waiting this many seconds (no E press needed). 0 = wait for the player to press E.")]
    public float autoAdvanceDelay = 0f;

    [UnityEngine.Tooltip("Optional voice blip played once when this line appears.")]
    public UnityEngine.AudioClip voiceBlip;
}

[CreateAssetMenu(fileName = "DialogueData", menuName = "Game/Dialogue")]
public class DialogueData : ScriptableObject
{
    public bool disableMovementWhileActive = true;
    public bool canTalkAgain = true;
    public DialogueLine[] lines;
}