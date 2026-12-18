using UnityEngine;
using TMPro;
using Unity.VisualScripting;

[RequireComponent(typeof(TMP_Text))]
public class CountdownTimer : MonoBehaviour
{
    [SerializeField] private float duration = 120f;
    [SerializeField] private GameObject oldman;
    [SerializeField] private CheckInteraction wizardSecondDialogue;
    [SerializeField] private CheckInteraction wizardFirstDialogue;
    [SerializeField] private DialogueTrigger dialogueTrigger;
    [SerializeField] private GameObject ticketmaster;
    [SerializeField] private GameObject captain;
    [SerializeField] private GameObject shipObject;

    private TMP_Text label;
    private float timeLeft;
    private bool finished;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
        timeLeft = duration;
        UpdateLabel();
    }

    private void Update()
    {
        if (finished) return;
        if (!TutorialStartGate.Open) return; // timer waits until the Wizard Shrew has been spoken to

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            finished = true;
            UpdateLabel();
            OnTimerEnd();
            return;
        }

        UpdateLabel();
    }

    private void UpdateLabel()
    {
        label.text = "Board the ship.";
        // label.text = Mathf.CeilToInt(timeLeft).ToString();
    }

    private void OnTimerEnd()
    {
        oldman.SetActive(true);
        label.text = "Talk to the old man."; // he's how you reset the day
        captain.SetActive(false);
        shipObject.SetActive(false);
        wizardSecondDialogue.enabled = true;
        wizardFirstDialogue.enabled = false;
        ticketmaster.SetActive(false);
        dialogueTrigger.TriggerDialogue();
    }
}
