using System.Collections;
using UnityEngine;

/// <summary>
/// Starts a conversation automatically a moment after the scene opens (once nothing else is
/// being said), so important story lines can't be skipped by never talking to someone.
/// </summary>
public class StartDialogueOnArrive : MonoBehaviour
{
    [SerializeField] private DialogueData dialogue;
    [SerializeField] private float delay = 2f;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(delay);
        var dm = DialogueManager.Instance;
        if (dm == null || dialogue == null) yield break;
        while (dm.IsActive()) yield return null;
        yield return null;
        dm.StartDialogue(dialogue);
    }
}
