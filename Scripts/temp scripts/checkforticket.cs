using UnityEngine;
using UnityEngine.SceneManagement;

public class checkforticket : MonoBehaviour 
{
    [SerializeField] private string nextSceneName;
    [Tooltip("Total time for fade out + load + fade in.")]
    [SerializeField] private float transitionDuration = 2f;
    [SerializeField] private CheckInteraction checkInteraction;
    [SerializeField] private DialogueData ticketAccepted;
    [SerializeField] private DialogueData ticketRejected;

    public void CheckForTicket()
    {
        if (GameManagerMaster.Instance.pickedUpTicket)
        {
            checkInteraction.LoadDialogue(ticketAccepted);
        }
        else
        {
            checkInteraction.LoadDialogue(ticketRejected);
        }
    }

    public void LoadNextScene()
    {
        // Fade the Tutorial music out with the screen, so it doesn't follow us onto the ship.
        if (MusicManager.Instance != null)
            MusicManager.Instance.FadeOut(transitionDuration * 0.5f);

        // Chapter card so it's clear we've boarded and set sail.
        if (nextSceneName == "ShipScene")
            SceneTitleCard.Go(nextSceneName, "Aboard the SS Hindustan", "Weeks later, on the Indian Ocean, 1899");
        else
            ScreenTransition.FadeToScene(nextSceneName, transitionDuration);
    }
}
