using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] private PlayableDirector fadeOutDirector;
    [SerializeField] private GameObject fadeToBlack;
    [SerializeField] private GameObject mainScreenPanel;
    [SerializeField] private string nextSceneName = "testscene1";
    [SerializeField] private float panelDissolveSeconds = 0.75f;
    [SerializeField] private float delayAfterDissolve = 0.25f;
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
        // Dissolve the main screen panel first
        yield return DissolvePanel();

        // Short pause between the dissolve and the fade
        yield return new WaitForSecondsRealtime(delayAfterDissolve);

        fadeToBlack.SetActive(true);
        yield return null; // let the Animator/CanvasGroup initialize

        fadeOutDirector.Play();
        MusicManager.Instance.FadeOut(3f);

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

    private IEnumerator DissolvePanel()
    {
        if (mainScreenPanel == null) yield break;

        // Use an existing CanvasGroup, or add one so alpha can be animated
        CanvasGroup group = mainScreenPanel.GetComponent<CanvasGroup>();
        if (group == null) group = mainScreenPanel.AddComponent<CanvasGroup>();

        // Stop the panel from being clicked while it dissolves
        group.interactable = false;
        group.blocksRaycasts = false;

        float startAlpha = group.alpha;
        float elapsed = 0f;

        while (elapsed < panelDissolveSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / panelDissolveSeconds);
            yield return null;
        }

        group.alpha = 0f;
        mainScreenPanel.SetActive(false);
    }
}