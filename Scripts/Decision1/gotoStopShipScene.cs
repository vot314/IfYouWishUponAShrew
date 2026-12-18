
using UnityEngine;
using UnityEngine.SceneManagement;

public class gotoShipScene : MonoBehaviour
{
    public void LoadScene()
    {
        ScreenTransition.FadeToScene("StopShipScene", 2f);
    }
}
