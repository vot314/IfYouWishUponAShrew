using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fades an object's alpha in (0 -> 255) or out (255 -> 0) using DOTween.
/// Works on SpriteRenderer, CanvasGroup, or any UI Graphic (Image, RawImage, TMP_Text...).
/// Attach to the object you want to fade, then call Fade(true) or Fade(false).
/// </summary>
public class FadeObject : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float duration = 1f;
    [SerializeField] private Ease ease = Ease.Linear;
    [SerializeField] private bool useUnscaledTime = false;

    [Tooltip("If true, alpha snaps to 0 (fade in) or 255 (fade out) before tweening. " +
             "If false, it tweens from whatever the current alpha is.")]
    [SerializeField] private bool snapToStartAlpha = true;

    private SpriteRenderer spriteRenderer;
    private CanvasGroup canvasGroup;
    private Graphic graphic;
    private Tween tween;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        canvasGroup = GetComponent<CanvasGroup>();
        graphic = GetComponent<Graphic>();

        if (spriteRenderer == null && canvasGroup == null && graphic == null)
            Debug.LogWarning($"{name}: FadeObject needs a SpriteRenderer, CanvasGroup, or UI Graphic.", this);
    }

    private void OnDestroy() => tween?.Kill();

    /// <summary>
    /// true  = fade from alpha 0 to 255.
    /// false = fade from alpha 255 to 0.
    /// Usable from UnityEvents (buttons, etc.).
    /// </summary>
    public void Fade(bool fadeIn) => FadeWithCallback(fadeIn, null);

    /// <summary>Same as Fade, but invokes onComplete when the fade finishes.</summary>
    public Tween FadeWithCallback(bool fadeIn, TweenCallback onComplete)
    {
        tween?.Kill();

        // Unity stores alpha as 0-1, so 255 in the 0-255 range = 1f here.
        float startAlpha = fadeIn ? 0f : 1f;
        float endAlpha = fadeIn ? 1f : 0f;

        if (snapToStartAlpha)
            SetAlpha(startAlpha);

        tween = DOTween.To(GetAlpha, SetAlpha, endAlpha, duration)
            .SetEase(ease)
            .SetUpdate(useUnscaledTime)
            .SetTarget(this)
            .OnComplete(onComplete);

        return tween;
    }

    private float GetAlpha()
    {
        if (canvasGroup != null) return canvasGroup.alpha;
        if (graphic != null) return graphic.color.a;
        if (spriteRenderer != null) return spriteRenderer.color.a;
        return 0f;
    }

    private void SetAlpha(float a)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = a;
        }
        else if (graphic != null)
        {
            Color c = graphic.color;
            c.a = a;
            graphic.color = c;
        }
        else if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = a;
            spriteRenderer.color = c;
        }
    }
}