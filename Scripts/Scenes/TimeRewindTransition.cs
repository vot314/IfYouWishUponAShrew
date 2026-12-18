using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The Wizard Shrew's rewind: the screen washes to a bright magic white with a warp sound,
/// the target scene loads, then the white fades away. Survives the scene change.
/// Usage: TimeRewindTransition.Rewind("Decision1");
/// </summary>
public class TimeRewindTransition : MonoBehaviour
{
    private static TimeRewindTransition instance;
    private Image overlay;

    public static void Rewind(string sceneName, float fadeOut = 1.4f, float fadeIn = 1.2f)
    {
        if (instance != null) return;
        var go = new GameObject("TimeRewindTransition");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<TimeRewindTransition>();
        instance.Build();
        instance.StartCoroutine(instance.Run(sceneName, fadeOut, fadeIn));
    }

    private void Build()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;
        var img = new GameObject("Flash", typeof(RectTransform));
        img.transform.SetParent(transform, false);
        var rt = (RectTransform)img.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        overlay = img.AddComponent<Image>();
        overlay.color = new Color(0.95f, 0.9f, 1f, 0f);
        overlay.raycastTarget = false;
    }

    private IEnumerator Run(string sceneName, float fadeOut, float fadeIn)
    {
        PlayerControl.Lock();
        Time.timeScale = 1f;
        if (MusicManager.Instance != null) MusicManager.Instance.FadeOut(fadeOut);
        Sfx.Play("time_warp", 0.8f);

        yield return Fade(0f, 1f, fadeOut);
        var op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;
        yield return null;
        Sfx.Play("time_arrive", 0.7f);
        yield return Fade(1f, 0f, fadeIn);

        PlayerControl.Unlock();
        instance = null;
        Destroy(gameObject);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        var c = overlay.color;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            c.a = Mathf.Lerp(from, to, t / duration);
            overlay.color = c;
            yield return null;
        }
        c.a = to;
        overlay.color = c;
    }
}
