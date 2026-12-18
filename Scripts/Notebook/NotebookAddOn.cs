using UnityEngine;

/// <summary>
/// Adds notebook entries in a scene: on Start, or (if a dialogue is set) when that dialogue ends.
/// Safe to drop anywhere: does nothing if there's no NotebookManager, and never adds duplicates.
/// </summary>
public class NotebookAddOn : MonoBehaviour
{
    [SerializeField] private NotebookEntry[] entries;
    [SerializeField] private DialogueData afterDialogue; // empty = add on Start

    private void Start()
    {
        if (afterDialogue == null) { AddAll(); return; }
        if (DialogueManager.Instance != null) DialogueManager.Instance.OnDialogueEnded += OnEnded;
    }

    private void OnDestroy()
    {
        if (DialogueManager.Instance != null) DialogueManager.Instance.OnDialogueEnded -= OnEnded;
    }

    private void OnEnded()
    {
        if (DialogueManager.Instance.LastDialogue == afterDialogue) AddAll();
    }

    private void AddAll()
    {
        if (NotebookManager.Instance == null) return;
        foreach (var e in entries) NotebookManager.Instance.AddEntry(e);
    }
}
