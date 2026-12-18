using UnityEngine;
using UnityEngine.SceneManagement;

public class GivePlayerTicket : MonoBehaviour
{
    private string sceneName = "Tutorial";

    public void giveTicket()
    {
        GameManagerMaster.Instance.pickedUpTicket = true;
        DialogueUI.ForgetChoice("Present Ticket"); // un-grey it now that we have the ticket
    }

    public void restartTheScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
