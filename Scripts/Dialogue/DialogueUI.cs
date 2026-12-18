using UnityEngine;
using TMPro;
using TMPEffects.Components;
using System.Collections.Generic;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject speakerNamePlate;
    [SerializeField] private TextMeshProUGUI speakerNameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private GameObject continuePrompt;
    [SerializeField] private TMPWriter writer;

    [Header("Choices")]
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private GameObject choiceButtonPrefab;
    [SerializeField] private Transform choiceButtonContainer;

    private List<GameObject> activeChoiceButtons = new List<GameObject>();

    // Choices the player has already picked this session (greyed out, still clickable).
    private static readonly HashSet<string> usedChoices = new HashSet<string>();
    private static readonly Color UsedChoiceColor = new Color(0.55f, 0.55f, 0.55f, 1f);

    // Original nameplate colours, restored for speakers without a colour of their own.
    private Color defaultNameColor = Color.white;
    private Color defaultPlateColor = Color.white;
    private UnityEngine.UI.Image plateImage;

    void Start()
    {
        dialoguePanel.SetActive(false);
        choicePanel.SetActive(false);
        if (speakerNameText != null) defaultNameColor = speakerNameText.color;
        if (speakerNamePlate != null) plateImage = speakerNamePlate.GetComponent<UnityEngine.UI.Image>();
        if (plateImage != null) defaultPlateColor = plateImage.color;
        DialogueManager.Instance.Subscribe(ShowLine, HidePanel);
        DialogueManager.Instance.OnSkipLine += SkipTypewriter;
        writer.OnFinishWriter.AddListener((TMPWriter w) => DialogueManager.Instance.SetLineFinished(true));
    }

    void OnDestroy()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.Unsubscribe(ShowLine, HidePanel);
            DialogueManager.Instance.OnSkipLine -= SkipTypewriter;
        }
    }

    void ShowLine(string speaker, string line)
    {
        ClearChoices();
        choicePanel.SetActive(false);
        continuePrompt.SetActive(true);
        dialoguePanel.SetActive(true);

        if (speaker == "")
        {
            speakerNamePlate.SetActive(false);
            dialogueText.text = $"<color=#AAAAAA><i>{line}</i></color>";
            dialogueText.rectTransform.offsetMax = new Vector2(dialogueText.rectTransform.offsetMax.x, -35f);
        }
        else
        {
            speakerNamePlate.SetActive(true);
            dialogueText.text = line;
            dialogueText.rectTransform.offsetMax = new Vector2(dialogueText.rectTransform.offsetMax.x, -70f);
        }

        speakerNameText.text = speaker;
        ApplySpeakerColors(speaker);
        DialogueManager.Instance.SetLineFinished(false);
        writer.ResetWriter();
        writer.StartWriter();

        // if this line has choices, show them once the typewriter finishes
        if (DialogueManager.Instance.CurrentLineHasChoices())
        {
            writer.OnFinishWriter.AddListener(ShowChoicesOnFinish);
            continuePrompt.SetActive(false);
        }
    }

    void ShowChoicesOnFinish(TMPWriter w)
    {
        writer.OnFinishWriter.RemoveListener(ShowChoicesOnFinish);
        ShowChoices();
    }

    void ShowChoices()
    {
        choicePanel.SetActive(true);
        ClearChoices();

        DialogueChoice[] choices = DialogueManager.Instance.CurrentDialogue.lines[DialogueManager.Instance.CurrentLineIndex].choices;

        foreach (DialogueChoice choice in choices)
        {
            GameObject button = Instantiate(choiceButtonPrefab, choiceButtonContainer);
            var label = button.GetComponentInChildren<TextMeshProUGUI>();
            label.text = choice.label;
            if (usedChoices.Contains(ChoiceKey(choice)))
                label.color = UsedChoiceColor; // already picked: greyed, but still selectable

            DialogueChoice captured = choice;
            button.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
            {
                SelectChoice(captured);
            });

            activeChoiceButtons.Add(button);
        }
    }

    void SelectChoice(DialogueChoice choice)
    {
        usedChoices.Add(ChoiceKey(choice));
        ClearChoices();
        choicePanel.SetActive(false);
        DialogueManager.Instance.SelectChoice(choice.nextDialogue);
    }

    // Lets a choice go back to white (e.g. "Present Ticket" once the player actually has the ticket).
    public static void ForgetChoice(string label)
    {
        usedChoices.RemoveWhere(k => k.EndsWith("|" + label));
    }

    static string ChoiceKey(DialogueChoice choice)
    {
        var dm = DialogueManager.Instance;
        string dialogue = dm != null && dm.CurrentDialogue != null ? dm.CurrentDialogue.name : "";
        int line = dm != null ? dm.CurrentLineIndex : 0;
        return dialogue + "|" + line + "|" + choice.label;
    }

    // Each character gets their own nameplate colour so it's clear at a glance who's talking.
    void ApplySpeakerColors(string speaker)
    {
        Color nameColor;
        if (speakerNameText != null)
            speakerNameText.color = SpeakerColors.TryGet(speaker, out nameColor) ? nameColor : defaultNameColor;

        if (plateImage != null)
        {
            Color plate;
            plateImage.color = SpeakerColors.TryGetPlate(speaker, out plate) ? plate : defaultPlateColor;
        }
    }

    void ClearChoices()
    {
        foreach (GameObject button in activeChoiceButtons)
            Destroy(button);
        activeChoiceButtons.Clear();
    }

    void SkipTypewriter()
    {
        writer.SkipWriter();
    }

    void HidePanel()
    {
        dialoguePanel.SetActive(false);
        choicePanel.SetActive(false);
        ClearChoices();
    }
}