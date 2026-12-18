using UnityEngine;
using UnityEngine.Playables;

/// <summary>
/// Plays a PlayableDirector when a specific dialogue finishes (i.e. the player
/// presses E to advance past its last line). Used in StopShipScene to start the
/// water timeline right after the "I agree." line closes the confrontation.
/// </summary>
public class PlayTimelineOnDialogueEnd : MonoBehaviour
{
    [SerializeField] private DialogueData triggerDialogue;
    [SerializeField] private PlayableDirector director;
    [Tooltip("Optional: the world-space 'E' interact popup to hide once this dialogue ends.")]
    [SerializeField] private GameObject interactPopup;

    private bool hasPlayed;

    private void OnEnable()
    {
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.OnDialogueEnded += HandleDialogueEnded;
    }

    private void OnDisable()
    {
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.OnDialogueEnded -= HandleDialogueEnded;
    }

    private void HandleDialogueEnded()
    {
        if (hasPlayed) return;

        var dm = DialogueManager.Instance;
        if (dm == null || director == null) return;

        // LastDialogue is set to the dialogue that just finished.
        if (dm.LastDialogue == triggerDialogue)
        {
            hasPlayed = true;
            director.Play();

            // All dialogue is exhausted: hide the 'E' interact popup for good.
            if (interactPopup != null)
                interactPopup.SetActive(false);
        }
    }
}
