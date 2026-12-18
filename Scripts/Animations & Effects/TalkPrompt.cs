using UnityEngine;
using TMPro;

/// <summary>
/// Puts the gold "talk to me" outline glow on this character while it is active,
/// and (optionally) writes an objective line. Both clear once the given dialogue ends.
/// Add it to an NPC; it does nothing to the NPC's own behaviour.
/// </summary>
public class TalkPrompt : MonoBehaviour
{
    [SerializeField] private DialogueData dialogue;          // finishing this clears the prompt (empty = any dialogue)
    [SerializeField] private Color glowColor = new Color(1f, 0.85f, 0.3f, 1f);
    [SerializeField] private TMP_Text objectiveLabel;         // optional
    [SerializeField] private string objectiveText = "";
    [SerializeField] private GameObject objectivePanel;       // optional: shown while the prompt is up
    [SerializeField] private string objectiveDoneText = "";   // optional: shown after talking (else the panel hides)

    private OutlineGlow glow;
    private bool done;

    private void OnEnable()
    {
        if (done) return;
        var sr = GetComponent<SpriteRenderer>();
        if (glow == null && sr != null) glow = OutlineGlow.Add(sr, glowColor);
        if (glow != null) glow.gameObject.SetActive(true);
        if (objectivePanel != null) objectivePanel.SetActive(true);
        if (objectiveLabel != null && objectiveText.Length > 0) objectiveLabel.text = objectiveText;
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnDialogueEnded -= OnEnded;
            DialogueManager.Instance.OnDialogueEnded += OnEnded;
        }
    }

    private void OnDestroy()
    {
        if (DialogueManager.Instance != null) DialogueManager.Instance.OnDialogueEnded -= OnEnded;
    }

    private void OnEnded()
    {
        if (done || !isActiveAndEnabled) return;
        if (dialogue != null && DialogueManager.Instance.LastDialogue != dialogue) return;
        done = true;
        if (glow != null) Destroy(glow.gameObject);
        if (objectiveLabel != null && objectiveDoneText.Length > 0) objectiveLabel.text = objectiveDoneText;
        else if (objectivePanel != null) objectivePanel.SetActive(false);
    }
}
