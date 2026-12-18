using UnityEngine;
using UnityEngine.SceneManagement;

public class gotoConsequenceScene : MonoBehaviour
{
    public void LoadScene()
    {
        // Entering tempvictory via the "Nah I'm good" choice: the Shrews group
        // should be hidden on arrival. The flag is read by TempVictorySetup in
        // the loaded scene's Awake, before anything renders.
        TempVictorySetup.HideShrewsOnLoad = true;
        ScreenTransition.FadeToScene("tempvictory", 2f);
    }
}
