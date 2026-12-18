using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Win ending: after the given dialogue, face-down cards appear. Click each to flip it and
/// learn a real-world fact (each one is also saved to the notebook). Once all are flipped,
/// the finish button appears.
/// </summary>
public class FactCards : MonoBehaviour
{
    [System.Serializable]
    public class Card
    {
        public Button button;
        public GameObject back;   // "?" side
        public GameObject front;  // fact side
        public NotebookEntry entry;
        [System.NonSerialized] public bool flipped;
    }

    [SerializeField] private DialogueData afterDialogue;
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private Card[] cards;
    [SerializeField] private GameObject finishButton;
    [SerializeField] private string finishScene = "MainMenu";

    private int flippedCount;

    private void Start()
    {
        if (panel != null) panel.gameObject.SetActive(false);
        if (finishButton != null) finishButton.SetActive(false);
        foreach (var c in cards)
        {
            var card = c;
            if (card.front != null) card.front.SetActive(false);
            if (card.back != null) card.back.SetActive(true);
            if (card.button != null) card.button.onClick.AddListener(() => StartCoroutine(Flip(card)));
        }
        if (DialogueManager.Instance != null) DialogueManager.Instance.OnDialogueEnded += OnEnded;
    }

    private void OnDestroy()
    {
        if (DialogueManager.Instance != null) DialogueManager.Instance.OnDialogueEnded -= OnEnded;
    }

    private void OnEnded()
    {
        if (DialogueManager.Instance.LastDialogue != afterDialogue || panel == null) return;
        if (panel.gameObject.activeSelf) return;
        panel.gameObject.SetActive(true);
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        panel.alpha = 0f;
        for (float t = 0f; t < 0.5f; t += Time.unscaledDeltaTime) { panel.alpha = t / 0.5f; yield return null; }
        panel.alpha = 1f;
    }

    private IEnumerator Flip(Card c)
    {
        if (c.flipped) yield break;
        c.flipped = true;
        Sfx.Play("ui_select", 0.8f);
        Transform t = c.button.transform;
        for (float k = 0f; k < 0.15f; k += Time.unscaledDeltaTime) { t.localScale = new Vector3(1f - k / 0.15f, 1f, 1f); yield return null; }
        if (c.back != null) c.back.SetActive(false);
        if (c.front != null) c.front.SetActive(true);
        for (float k = 0f; k < 0.15f; k += Time.unscaledDeltaTime) { t.localScale = new Vector3(k / 0.15f, 1f, 1f); yield return null; }
        t.localScale = Vector3.one;
        if (NotebookManager.Instance != null && c.entry != null) NotebookManager.Instance.AddEntry(c.entry);
        flippedCount++;
        if (flippedCount >= cards.Length && finishButton != null)
        {
            Sfx.Play("wish_sparkle", 0.7f);
            finishButton.SetActive(true);
        }
    }

    public void Finish()
    {
        SceneManager.LoadScene(finishScene);
    }
}
