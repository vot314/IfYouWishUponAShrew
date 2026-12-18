using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class DialogueStartEntry
{
    public DialogueData dialogue;
    public bool firstTimeOnly = true;
    public UnityEvent onStart;

    [System.NonSerialized] public bool hasFired;
}

[System.Serializable]
public class DialogueEventEntry
{
    public DialogueData dialogue;
    public int lineIndex;
    public UnityEvent onLineEnd;
}

public class DialogueEvents : MonoBehaviour
{
    [SerializeField] private DialogueEventEntry[] entries;
    [SerializeField] private DialogueStartEntry[] startEntries;

    void Start()
    {
        DialogueManager.Instance.OnLineEnded += HandleLineEnded;
        DialogueManager.Instance.OnDialogueStarted += HandleDialogueStarted;
    }

    void OnDestroy()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnLineEnded -= HandleLineEnded;
            DialogueManager.Instance.OnDialogueStarted -= HandleDialogueStarted;
        }
    }

    void HandleDialogueStarted(DialogueData data)
    {
        foreach (DialogueStartEntry entry in startEntries)
        {
            if (entry.dialogue != data) continue;
            if (entry.firstTimeOnly && entry.hasFired) continue;

            entry.hasFired = true;
            entry.onStart?.Invoke();
        }
    }

    void HandleLineEnded(DialogueData data, int index)
    {
        foreach (DialogueEventEntry entry in entries)
        {
            if (entry.dialogue == data && entry.lineIndex == index)
                entry.onLineEnd?.Invoke();
        }
    }
}