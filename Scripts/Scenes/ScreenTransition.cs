using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Fades the screen to black, loads a scene, then fades back in, all within a fixed total time.
/// The overlay survives the scene change (DontDestroyOnLoad), so one object drives both halves.
/// Usage: ScreenTransition.FadeToScene("ShipScene", 2f);
/// </summary>
public class ScreenTransition : MonoBehaviour
{
    private static ScreenTransition instance;

    private Image overlay;

    private bool fadeMusic;

    /// <param name="totalDuration">Fade-out + fade-in budget, in seconds. Split evenly between the two.</param>
    /// <param name="fadeMusic">If true, also fades the current music out during the fade-out and
    /// fades the same track back in on arrival.</param>
    public static void FadeToScene(string sceneName, float totalDuration = 2f, bool fadeMusic = false)
    {
        if (instance != null) return; // a transition is already running

        GameObject go = new GameObject("ScreenTransition");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<ScreenTransition>();
        instance.fadeMusic = fadeMusic;
        instance.BuildOverlay();
        // Split the budget evenly: half for fading out, half for fading in on arrival.
        float half = totalDuration * 0.5f;
        instance.StartCoroutine(instance.Run(sceneName, half, half));
    }

    private void BuildOverlay()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue; // above every other canvas

        GameObject imageGO = new GameObject("FadeOverlay");
        imageGO.transform.SetParent(transform, false);

        RectTransform rt = imageGO.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        overlay = imageGO.AddComponent<Image>();
        overlay.color = new Color(0f, 0f, 0f, 0f);
        overlay.raycastTarget = false;
    }

    private IEnumerator Run(string sceneName, float fadeOutTime, float fadeInTime)
    {
        // Freeze player input for the whole transition (released at the end).
        PlayerControl.Lock();

        // Remember the track playing now so we can bring it back after the load.
        AudioClip musicClip = null;
        if (fadeMusic && MusicManager.Instance != null)
        {
            musicClip = MusicManager.Instance.CurrentClip;
            MusicManager.Instance.FadeOut(fadeOutTime);
        }

        // Fade to black
        yield return Fade(0f, 1f, fadeOutTime);

        // Load while the screen is black
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;
        yield return null; // let the new scene run its first frame

        // Fade the same music back in alongside the screen fade-in.
        if (fadeMusic && musicClip != null && MusicManager.Instance != null)
            MusicManager.Instance.FadeIn(musicClip, fadeInTime);

        // Always fade in over a fixed duration so arrival is smooth regardless of load time
        yield return Fade(1f, 0f, fadeInTime);

        PlayerControl.Unlock();
        instance = null;
        Destroy(gameObject);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        Color c = overlay.color;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(from, to, Mathf.Clamp01(t / duration));
            overlay.color = c;
            yield return null;
        }
        c.a = to;
        overlay.color = c;
    }
}
