using System.Collections;
using UnityEngine;

public class ModernDayCutsceneHandler : MonoBehaviour
{
    [SerializeField] private GameObject WASDIcon;
    [SerializeField] private ModernDayManager modernDayManager;
    private bool playerInputDetected = false;
    void Start()
    {
        PlayerControl.Reset(); // clear any stale lock count carried over from a previous scene
        StartCoroutine(ModernDayCutscene());
        PlayerControl.Lock();
    }

    IEnumerator ModernDayCutscene()
    {
        yield return new WaitForSeconds(8f);
        WASDIcon.SetActive(true);
        yield return new WaitForSeconds(2f);

        yield return new WaitUntil(() => !playerInputDetected && (
            Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) ||
            Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) ||
            Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow) ||
            Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)
        ));
        // why does it take so much just to detect key press wtf
        PlayerControl.Unlock();
        playerInputDetected = true;
        yield return new WaitForSeconds(0.25f);
        WASDIcon.GetComponent<UIFadeIn>().FadeOut();
        yield return new WaitForSeconds(1f);
        modernDayManager.ProgressToStage1();
    }
}