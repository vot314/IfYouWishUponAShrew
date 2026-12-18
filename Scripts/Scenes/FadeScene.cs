using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class FadeScene : MonoBehaviour
{
    [SerializeField] private PlayableDirector fadeOutDirector;
    [SerializeField] private GameObject fadeToBlack;
    [SerializeField] private string nextSceneName = "testscene1";
    [SerializeField] private float blackHoldSeconds = 2f;

    private bool started;

    public void Begin()
    {
        if (started) return;
        started = true;
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        fadeToBlack.SetActive(true);
        yield return null; // let the Animator/CanvasGroup initialize

        fadeOutDirector.Play();

        // Wait for the fade to finish (screen is now fully black)
        yield return new WaitForSecondsRealtime((float)fadeOutDirector.duration);

        // Start loading only now, while the screen is black
        AsyncOperation op = SceneManager.LoadSceneAsync(nextSceneName);
        op.allowSceneActivation = false;

        // Hold black for X seconds and until loading is ready
        float t = 0f;
        while (t < blackHoldSeconds || op.progress < 0.9f)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        op.allowSceneActivation = true;
    }
}