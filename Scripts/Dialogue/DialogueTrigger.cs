
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private DialogueData dialogue;

    public void TriggerDialogue()
    {
        DialogueManager.Instance.StartDialogue(dialogue);
    }
    // added - 23/11/2026
    public void ChainDialogue()
    {
        DialogueManager.Instance.ChainDialogue(dialogue);
    }
}
