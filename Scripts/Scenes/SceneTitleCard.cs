using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A chapter card between scenes: fade to black, show a title and subtitle, load the next
/// scene behind it, then fade in. The look lives on the prefab Resources/SceneTitleCard.
/// Usage: SceneTitleCard.Go("ShipScene", "Aboard the SS Hindustan", "Bound for Christmas Island");
/// </summary>
public class SceneTitleCard : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text subtitle;

    private static bool running;

    public static void Go(string sceneName, string titleText, string subtitleText, float hold = 2.6f)
    {
        if (running) return;
        var prefab = Resources.Load<SceneTitleCard>("SceneTitleCard");
        if (prefab == null) { ScreenTransition.FadeToScene(sceneName, 2f); return; }
        running = true;
        var card = Instantiate(prefab);
        DontDestroyOnLoad(card.gameObject);
        card.StartCoroutine(card.Run(sceneName, titleText, subtitleText, hold));
    }

    private IEnumerator Run(string sceneName, string titleText, string subtitleText, float hold)
    {
        PlayerControl.Lock();
        title.text = titleText;
        subtitle.text = subtitleText;
        title.alpha = 0f;
        subtitle.alpha = 0f;

        yield return FadeGroup(0f, 1f, 1f);

        // Load behind the card while the words appear.
        var op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;
        yield return FadeText(title, 0f, 1f, 0.8f);
        yield return new WaitForSecondsRealtime(0.3f);
        yield return FadeText(subtitle, 0f, 1f, 0.8f);
        yield return new WaitForSecondsRealtime(hold);

        op.allowSceneActivation = true;
        while (!op.isDone) yield return null;
        yield return null;

        yield return FadeGroup(1f, 0f, 1.2f);
        PlayerControl.Unlock();
        running = false;
        Destroy(gameObject);
    }

    private IEnumerator FadeGroup(float from, float to, float d)
    {
        for (float t = 0; t < d; t += Time.unscaledDeltaTime) { group.alpha = Mathf.Lerp(from, to, t / d); yield return null; }
        group.alpha = to;
    }

    private static IEnumerator FadeText(TMP_Text text, float from, float to, float d)
    {
        for (float t = 0; t < d; t += Time.unscaledDeltaTime) { text.alpha = Mathf.Lerp(from, to, t / d); yield return null; }
        text.alpha = to;
    }
}
