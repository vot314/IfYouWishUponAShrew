using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// ModernDay1: when the Wizard Shrew says where he's from, a dreamy vision of his island fades in.
/// The player clicks each shrew to meet them; the conversation waits until all of them are met.
/// The vision fades out on the next line.
/// </summary>
public class WellVision : MonoBehaviour
{
    [SerializeField] private DialogueData dialogue;
    [SerializeField] private int showOnLine = 3;
    [SerializeField] private CanvasGroup vision;
    [SerializeField] private ShrewFriend[] friends;
    [SerializeField] private TMP_Text prompt;
    [SerializeField] private string promptText = "Click the shrews to say hi!";
    [SerializeField] private string doneText = "Press E to continue";

    private bool showing;
    private int met;

    private void Start()
    {
        if (vision != null) { vision.alpha = 0f; vision.gameObject.SetActive(false); }
        foreach (var f in friends) if (f != null) f.OnMet += OnFriendMet;
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnLineChanged += OnLine;
            DialogueManager.Instance.OnDialogueEnded += Hide;
        }
    }

    private void OnDestroy()
    {
        DialogueManager.HoldAdvance = false;
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.OnLineChanged -= OnLine;
            DialogueManager.Instance.OnDialogueEnded -= Hide;
        }
    }

    private void OnLine(string speaker, string text)
    {
        var dm = DialogueManager.Instance;
        if (dm.CurrentDialogue != dialogue) return;
        if (dm.CurrentLineIndex == showOnLine && !showing) Show();
        else if (dm.CurrentLineIndex != showOnLine && showing) Hide();
    }

    private void Show()
    {
        showing = true;
        met = 0;
        foreach (var f in friends) if (f != null && f.Met) met++;
        DialogueManager.HoldAdvance = met < friends.Length;
        if (prompt != null) prompt.text = met < friends.Length ? promptText : doneText;
        vision.gameObject.SetActive(true);
        Sfx.Play("wish_sparkle", 0.7f);
        StopAllCoroutines();
        StartCoroutine(Fade(1f));
    }

    private void Hide()
    {
        DialogueManager.HoldAdvance = false;
        if (!showing) return;
        showing = false;
        StopAllCoroutines();
        if (isActiveAndEnabled) StartCoroutine(Fade(0f));
    }

    private void OnFriendMet(ShrewFriend f)
    {
        met++;
        if (met >= friends.Length)
        {
            DialogueManager.HoldAdvance = false;
            if (prompt != null) prompt.text = doneText;
        }
    }

    private IEnumerator Fade(float to)
    {
        float from = vision.alpha;
        for (float t = 0f; t < 0.6f; t += Time.unscaledDeltaTime)
        {
            vision.alpha = Mathf.Lerp(from, to, t / 0.6f);
            yield return null;
        }
        vision.alpha = to;
        vision.blocksRaycasts = to > 0.5f;
        if (to <= 0f) vision.gameObject.SetActive(false);
    }
}
