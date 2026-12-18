using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public event System.Action<DialogueData> OnDialogueStarted;
    public event System.Action<string, string> OnLineChanged;
    public event System.Action<DialogueData, int> OnLineEnded;
    public event System.Action OnDialogueEnded;
    public event System.Action OnSkipLine;

    // Optional: while true, E still finishes typing but won't move to the next line
    // (used by interactive moments like the well vision). Off by default.
    public static bool HoldAdvance;

    private DialogueData currentDialogue;
    private DialogueData lastDialogue;

    private bool holdingLock;
    private bool isActive;
    private bool currentLineFinished;
    private bool swappedDuringEvent;

    private int currentLine;
    private int startFrame = -1;
    private int endFrame = -1;

    // Auto-advance timing for the current line (0 = manual, advance on E press).
    private float autoAdvanceTimer;
    private bool autoAdvanceArmed;

    // AudioSource used to play per-line voice blips.
    private UnityEngine.AudioSource voiceSource;

    public DialogueData CurrentDialogue => currentDialogue;
    public DialogueData LastDialogue => lastDialogue;
    public int CurrentLineIndex => currentLine;

    // ---------- Lifecycle ----------

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this); // destroy only this component, not a shared GameObject
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (!isActive) return;

        // Auto-advance: once the current line has finished typing and it is flagged
        // to auto-advance, count down and move on without any E press.
        if (autoAdvanceArmed && currentLineFinished && !CurrentLineHasChoices())
        {
            autoAdvanceTimer -= Time.deltaTime;
            if (autoAdvanceTimer <= 0f)
            {
                autoAdvanceArmed = false;
                Advance();
                return;
            }
        }

        if (Time.frameCount == startFrame) return; // ignore the press that started it
        if (!Input.GetKeyDown(KeyCode.E)) return;
        if (CurrentLineHasChoices()) return;
        if (HoldAdvance && currentLineFinished) return;

        // While a line is set to auto-advance, ignore manual E presses so the
        // scripted timing stays intact.
        if (autoAdvanceArmed) return;

        if (!currentLineFinished) SkipLine();
        else Advance();
    }

    // ---------- Queries ----------

    public bool IsActive() => isActive;
    public bool IsCurrentLineFinished() => currentLineFinished;

    public bool CurrentLineHasChoices()
    {
        if (!isActive) return false;
        DialogueChoice[] choices = currentDialogue.lines[currentLine].choices;
        return choices != null && choices.Length > 0;
    }

    // ---------- Flow control ----------

    public void StartDialogue(DialogueData dialogue)
    {
        if (isActive) return;
        if (Time.frameCount == endFrame) return;

        startFrame = Time.frameCount;
        currentDialogue = dialogue;
        currentLine = 0;
        currentLineFinished = false;
        isActive = true;

        if (dialogue.disableMovementWhileActive)
        {
            PlayerControl.Lock();
            holdingLock = true;
        }

        ShowCurrentLine();
        OnDialogueStarted?.Invoke(currentDialogue);
    }

    public void Advance()
    {
        if (!isActive) return;
        currentLineFinished = false;

        if (LineEndInterrupted()) return;

        currentLine++;
        if (currentLine >= currentDialogue.lines.Length)
        {
            EndDialogue();
            return;
        }
        ShowCurrentLine();
    }

    public void SelectChoice(DialogueData nextDialogue)
    {
        if (!isActive) return;
        if (LineEndInterrupted()) return;

        SwitchTo(nextDialogue);
    }

    // Swap to another dialogue mid-conversation (also usable from DialogueEvents)
    public void ChainDialogue(DialogueData next)
    {
        if (!isActive) return;

        swappedDuringEvent = true;
        SwitchTo(next);
    }

    public void SkipLine()
    {
        if (!isActive) return;
        OnSkipLine?.Invoke();
    }

    public void SetLineFinished(bool value) => currentLineFinished = value;

    public void EndDialogue()
    {
        if (!isActive) return;

        endFrame = Time.frameCount;
        lastDialogue = currentDialogue;
        currentLineFinished = false;
        isActive = false;

        if (holdingLock)
        {
            PlayerControl.Unlock();
            holdingLock = false;
        }

        OnDialogueEnded?.Invoke();
    }

    // ---------- Subscription helpers (used by DialogueUI) ----------

    public void Subscribe(System.Action<string, string> onLineChanged, System.Action onDialogueEnded)
    {
        OnLineChanged += onLineChanged;
        OnDialogueEnded += onDialogueEnded;
    }

    public void Unsubscribe(System.Action<string, string> onLineChanged, System.Action onDialogueEnded)
    {
        OnLineChanged -= onLineChanged;
        OnDialogueEnded -= onDialogueEnded;
    }

    // ---------- Internals ----------

    // Fires OnLineEnded and reports whether a listener chained to another
    // dialogue or ended the conversation, in which case the caller must stop.
    private bool LineEndInterrupted()
    {
        swappedDuringEvent = false;
        OnLineEnded?.Invoke(currentDialogue, currentLine);
        return swappedDuringEvent || !isActive;
    }

    private void SwitchTo(DialogueData next)
    {
        currentLineFinished = false;
        currentDialogue = next;
        currentLine = 0;
        ShowCurrentLine();
    }

    void OnDestroy()
    {
        if (holdingLock)
        {
            PlayerControl.Unlock();
            holdingLock = false;
        }

        if (Instance == this) Instance = null;
    }

    private void ShowCurrentLine()
    {
        DialogueLine line = currentDialogue.lines[currentLine];

        // Arm auto-advance for this line if it has a positive delay.
        // The timer only counts down once the line has finished typing (see Update).
        autoAdvanceArmed = line.autoAdvanceDelay > 0f;
        autoAdvanceTimer = line.autoAdvanceDelay;

        // Play this line's voice blip once, if one is assigned.
        if (line.voiceBlip != null)
        {
            if (voiceSource == null)
            {
                voiceSource = gameObject.AddComponent<UnityEngine.AudioSource>();
                voiceSource.playOnAwake = false;
            }
            voiceSource.PlayOneShot(line.voiceBlip);
        }

        OnLineChanged?.Invoke(line.speaker, line.text);
    }
}