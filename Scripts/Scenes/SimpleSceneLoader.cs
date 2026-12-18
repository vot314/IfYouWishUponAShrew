using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Fades the screen to black over <see cref="fadeDuration"/> seconds, then loads
/// <see cref="nextSceneName"/>. Call <see cref="Begin"/> from a UnityEvent or script.
/// Requires a full-screen Image (or CanvasGroup) assigned to <see cref="fadeImage"/>.
/// </summary>
public class SimpleSceneLoader : MonoBehaviour
{
    [SerializeField] private string nextSceneName;
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 1f;

    private bool started;

    public void Begin()
    {
        if (started) return;
        started = true;
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        // Make sure the overlay is visible and starts transparent
        fadeImage.gameObject.SetActive(true);
        Color c = fadeImage.color;
        c.a = 0f;
        fadeImage.color = c;

        // Fade music out in sync with the screen
        if (MusicManager.Instance != null)
            MusicManager.Instance.FadeOut(fadeDuration);

        // Fade out to black
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            c.a = Mathf.Clamp01(elapsed / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }

        c.a = 1f;
        fadeImage.color = c;

        // Stop music fully before loading the next scene
        if (MusicManager.Instance != null)
            MusicManager.Instance.Stop();

        // Load scene immediately (no artificial delay)
        SceneManager.LoadScene(nextSceneName);
    }
}
