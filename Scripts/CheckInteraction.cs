using UnityEngine;
using UnityEngine.Events;

public class CheckInteraction : MonoBehaviour
{
    [SerializeField] private InteractPopupHandler playerScript;
    [SerializeField] private float activationRadius = 2.0f;
    [SerializeField] private DialogueData dialogue;
    [SerializeField] private bool runMethodInstead = false;
    [SerializeField] private UnityEvent onInteract;

    private bool playerNearby = false;
    private bool isOwner = false;
    private bool hasSpoken = false;
    bool NotebookOpen => NotebookHandler.Instance != null && NotebookHandler.Instance.IsOpen;


    void Start()
    {
        DialogueManager.Instance.OnDialogueEnded += OnDialogueEnded;
    }

    void OnDestroy()
    {
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.OnDialogueEnded -= OnDialogueEnded;
    }

    void OnDialogueEnded()
    {
        if (!isOwner) return;

        isOwner = false;

        if (!DialogueManager.Instance.LastDialogue.canTalkAgain)
        {
            hasSpoken = true;
            playerNearby = false;
            playerScript.ToggleIndicator(false);
        }
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;

        if (!playerNearby || DialogueManager.Instance.IsActive() || hasSpoken
            || !PlayerControl.InputEnabled || NotebookOpen) return;

        if (runMethodInstead)
        {
            onInteract.Invoke();
        }
        else
        {
            DialogueManager.Instance.StartDialogue(dialogue);
            isOwner = DialogueManager.Instance.IsActive();
        }
    }

    void FixedUpdate()
    {
        if (playerScript == null) return;

        float distance = Vector2.Distance(transform.position, playerScript.transform.position);

        if (distance <= activationRadius)
        {
            if (!playerNearby && !DialogueManager.Instance.IsActive() && !hasSpoken)
            {
                playerNearby = true;
                playerScript.ToggleIndicator(true);
            }
        }
        else
        {
            if (playerNearby)
            {
                playerNearby = false;
                playerScript.ToggleIndicator(false);
            }
        }
    }
    /// <summary>Change which dialogue this NPC starts next time the player presses E.</summary>
    public void SetDialogue(DialogueData newDialogue) => dialogue = newDialogue;

    public DialogueData Dialogue => dialogue;

    public void LoadDialogue(DialogueData newDialogue)
    {
        if (DialogueManager.Instance.IsActive())
        {
            DialogueManager.Instance.ChainDialogue(newDialogue);
            return;
        }

        DialogueManager.Instance.StartDialogue(newDialogue);
        isOwner = DialogueManager.Instance.IsActive();
    }
    void OnDisable()
    {
        if (playerNearby)
        {
            playerNearby = false;
            playerScript.ToggleIndicator(false);
        }
    }
}