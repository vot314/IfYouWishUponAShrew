using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// tempvictory: after a bad ending (rats took over, or washed ashore) the Wizard Shrew offers
/// to rewind time to the decision. Picking "Rewind time" in his dialogue (which leads to
/// rewindDialogue) or pressing the Rewind button afterwards plays his spell and takes the
/// player back to the decision screen.
/// </summary>
public class EndingRewind : MonoBehaviour
{
    [SerializeField] private GameObject wizard;
    [SerializeField] private Sprite spellSprite;
    [Tooltip("Endings that offer a rewind. When one of these (or notYetDialogue) finishes, the button appears.")]
    [SerializeField] private DialogueData[] offerDialogues;
    [SerializeField] private DialogueData notYetDialogue;
    [SerializeField] private DialogueData rewindDialogue;
    [SerializeField] private Button rewindButton;
    [SerializeField] private string decisionScene = "Decision1";
    [SerializeField] private float spellHoldTime = 1.2f;

    private bool rewinding;

    private void Start()
    {
        if (rewindButton != null)
        {
            rewindButton.gameObject.SetActive(false);
            rewindButton.onClick.AddListener(AskToRewind);
        }
        if (DialogueManager.Instance != null) DialogueManager.Instance.OnDialogueEnded += OnEnded;
    }

    private void OnDestroy()
    {
        if (DialogueManager.Instance != null) DialogueManager.Instance.OnDialogueEnded -= OnEnded;
    }

    private void OnEnded()
    {
        var last = DialogueManager.Instance.LastDialogue;
        if (last == null) return;

        if (last == rewindDialogue) { StartCoroutine(DoRewind()); return; }

        bool offer = last == notYetDialogue;
        if (offerDialogues != null) foreach (var d in offerDialogues) if (d == last) offer = true;
        if (offer && rewindButton != null && !rewinding) rewindButton.gameObject.SetActive(true);
    }

    public void AskToRewind()
    {
        if (rewinding || DialogueManager.Instance == null || DialogueManager.Instance.IsActive()) return;
        if (rewindButton != null) rewindButton.gameObject.SetActive(false);
        DialogueManager.Instance.StartDialogue(rewindDialogue);
    }

    private IEnumerator DoRewind()
    {
        if (rewinding) yield break;
        rewinding = true;
        if (rewindButton != null) rewindButton.gameObject.SetActive(false);
        PlayerControl.Lock();

        if (wizard != null && !wizard.activeSelf) wizard.SetActive(true);
        WizardSpell.Cast(wizard, spellSprite);
        yield return new WaitForSeconds(spellHoldTime);

        PlayerControl.Unlock();
        TimeRewindTransition.Rewind(decisionScene);
    }
}
