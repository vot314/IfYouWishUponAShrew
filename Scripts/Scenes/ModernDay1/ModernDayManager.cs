using UnityEngine;
using System.Collections;

public class ModernDayManager : MonoBehaviour
{
    [SerializeField] private GameObject lookAroundPrompt;
    [SerializeField] private GameObject openNotebookPrompt;
    [SerializeField] private NotebookHandler notebookHandler;
    [SerializeField] private GameObject wishingWell;

    [SerializeField] private DialogueData lookAroundDialogue;
    [SerializeField] private DialogueData wishingWellDialogue;

    [SerializeField] private GameObject notebook;
    [SerializeField] private GameObject pouch;
    [SerializeField] private GameObject notebookUI;

    [SerializeField] private NotebookEntry entry1, entry2;

    private bool allowWellDialogue = false;

    void Start()
    {
        notebookHandler.Lock();
    }

    public void InteractWithWishingWell()
    {
        if (allowWellDialogue)
            wishingWell.GetComponent<CheckInteraction>().LoadDialogue(wishingWellDialogue);

        else
            wishingWell.GetComponent<CheckInteraction>().LoadDialogue(lookAroundDialogue);
    }
    public void ProgressToStage1()
    {
        lookAroundPrompt.SetActive(true);
        GameManagerMaster.Instance.ProgressStage(1f);
    }

    public void PickedUpNotebookStart()
    {
        lookAroundPrompt.GetComponent<UIFadeIn>().FadeOut();
    }

    public void ProgressToStage2()
    {
        pouch.SetActive(false);
        notebook.SetActive(false);

        if (lookAroundPrompt.activeInHierarchy)
        {
            lookAroundPrompt.GetComponent<UIFadeIn>().FadeOut();
        }

        NotebookManager.Instance.AddEntry(entry1);
        NotebookManager.Instance.AddEntry(entry2);

        PlayerControl.Lock();
        GameManagerMaster.Instance.ProgressStage(2f);
        openNotebookPrompt.SetActive(true);
        StartCoroutine(WaitForTab());
    }

    public void ProgressToStage3()
    {
        notebookHandler.Unlock();
        PlayerControl.Unlock();
        allowWellDialogue = true;
        notebookHandler.CallOpen();
        openNotebookPrompt.GetComponent<UIFadeIn>().FadeOut();
        notebookUI.SetActive(true);
    }
    IEnumerator WaitForTab()
    {
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Tab));

        ProgressToStage3();
    }
}
