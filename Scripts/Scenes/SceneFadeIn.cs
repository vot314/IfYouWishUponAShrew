using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fades from black to transparent when the scene loads.
/// Automatically creates a full-screen fade overlay. No manual setup needed.
/// Place this component on any GameObject in the scene (or a dedicated empty GameObject).
/// </summary>
public class SceneFadeIn : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 0.5f;

    private Image fadeImage;

    void Start()
    {
        CreateFadeOverlay();
        StartCoroutine(FadeIn());
    }

    private void CreateFadeOverlay()
    {
        // Find or create a Canvas
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGO = new GameObject("FadeInCanvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999; // render on top of everything
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        // Create the fade overlay Image
        GameObject overlay = new GameObject("FadeInOverlay");
        overlay.transform.SetParent(canvas.transform, false);

        RectTransform rt = overlay.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.SetAsLastSibling(); // render on top of other UI

        fadeImage = overlay.AddComponent<Image>();
        fadeImage.color = Color.black;
        fadeImage.raycastTarget = false;
    }

    private IEnumerator FadeIn()
    {
        Color c = fadeImage.color;
        c.a = 1f;
        fadeImage.color = c;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            c.a = Mathf.Clamp01(1f - (elapsed / fadeDuration));
            fadeImage.color = c;
            yield return null;
        }

        c.a = 0f;
        fadeImage.color = c;
        Destroy(fadeImage.gameObject);
    }
}
