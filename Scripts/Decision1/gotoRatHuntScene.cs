using UnityEngine;
using UnityEngine.SceneManagement;

public class gotoRatHuntScene : MonoBehaviour
{
    public void LoadScene()
    {
        ScreenTransition.FadeToScene("RatHuntScene", 2f);
    }
}
