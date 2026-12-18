using DG.Tweening;
using DG.Tweening.Core;
using UnityEngine;

/// <summary>
/// When the object is enabled it fades in while sliding into its resting position from a
/// given direction, using a sine ease. Call FadeOut() to play the exact same animation in reverse.
///
/// Works in two modes, chosen automatically:
///  - UI mode: the object has a RectTransform under a Canvas. Moves anchoredPosition, fades with a CanvasGroup.
///  - World mode: anything else (e.g. SpriteRenderers). Moves localPosition, fades every SpriteRenderer
///    on this object and its children. Distance/speed are then in world units.
/// </summary>
[DisallowMultipleComponent]
public class UIFadeIn : MonoBehaviour
{
    [Header("Motion")]
    [Tooltip("Direction the object starts from, in degrees, measured counter-clockwise from the +X axis.\n" +
             "0 = from the right, 90 = from above, 180 = from the left, 270 = from below.")]
    [SerializeField] private float angle = 270f;

    [Tooltip("How far the object starts from its resting position.\n" +
             "UI mode: UI units (e.g. 150). World mode: world units (e.g. 1).")]
    [SerializeField] private float distance = 25f;

    [Tooltip("Speed in units per second. Duration = distance / speed.")]
    [SerializeField] private float speed = 40f;

    [Header("Easing")]
    [Tooltip("How sharp the curve is. 1 = plain sine ease-out. Higher = faster initial rush with a longer, softer settle. " +
             "Below 1 = more gradual / linear-feeling.")]
    [Min(0.1f)]
    [SerializeField] private float strength = 1f;

    /// <summary>How long the animation takes, in seconds.</summary>
    public float Duration => speed > 0f ? distance / speed : 0f;

    // UI mode
    private bool isUI;
    private RectTransform rect;
    private CanvasGroup group;

    // World mode
    private SpriteRenderer[] sprites;
    private Color[] baseColors;

    private Vector3 restPosition;
    private Vector3 startPosition;
    private Tween tween;
    private bool disableAfterFadeOut; // NEW

    // Cached delegates so enabling the object doesn't allocate
    private EaseFunction easeFunction;
    private DOGetter<float> getter;
    private DOSetter<float> setter;
    private TweenCallback rewindCallback; // NEW

    private void Awake()
    {
        // UI mode only if this is a RectTransform that actually lives under a Canvas
        rect = transform as RectTransform;
        isUI = rect != null && GetComponentInParent<Canvas>(true) != null;

        if (isUI)
        {
            group = GetComponent<CanvasGroup>();
            if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        }
        else
        {
            sprites = GetComponentsInChildren<SpriteRenderer>(true);
            baseColors = new Color[sprites.Length];
        }

        easeFunction = EaseCurve;
        getter = () => 0f;
        setter = Apply;
        rewindCallback = OnFadeOutFinished; // NEW
    }

    private void OnEnable()
    {
        if (isUI)
        {
            restPosition = rect.anchoredPosition;
        }
        else
        {
            restPosition = transform.localPosition;
            for (int i = 0; i < sprites.Length; i++)
                baseColors[i] = sprites[i].color;
        }

        float rad = angle * Mathf.Deg2Rad;
        startPosition = restPosition + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * distance;

        disableAfterFadeOut = false; // NEW

        float duration = Duration;
        if (duration <= 0f) return;

        Apply(0f); // start state

        // A single tween drives both position and alpha
        tween = DOTween.To(getter, setter, 1f, duration)
            .SetEase(easeFunction)
            .SetRecyclable(true)
            .SetAutoKill(false)       // NEW: keep the tween alive so it can be played backwards
            .OnRewind(rewindCallback) // NEW: fires when a backwards play reaches the start
            .SetLink(gameObject);
    }

    // NEW
    /// <summary>
    /// Plays the fade-in exactly in reverse (works mid-animation too).
    /// </summary>
    /// <param name="deactivateWhenDone">Disable the GameObject once the fade out finishes.</param>
    public void FadeOut(bool deactivateWhenDone = true)
    {
        disableAfterFadeOut = deactivateWhenDone;

        if (tween != null && tween.IsActive())
            tween.PlayBackwards();
        else if (deactivateWhenDone)
            gameObject.SetActive(false); // nothing was animating (duration 0)
    }

    // NEW
    private void OnFadeOutFinished()
    {
        if (disableAfterFadeOut) gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (tween != null && tween.IsActive()) tween.Kill();
        tween = null;

        // Restore resting state so re-enabling starts clean
        if (isUI)
        {
            if (rect != null && group != null)
            {
                rect.anchoredPosition = restPosition;
                group.alpha = 1f;
            }
        }
        else
        {
            transform.localPosition = restPosition;
            for (int i = 0; i < sprites.Length; i++)
                if (sprites[i] != null) sprites[i].color = baseColors[i];
        }
    }

    // t: 0 = start (offset + transparent), 1 = rest (original opacity)
    private void Apply(float t)
    {
        Vector3 pos = Vector3.LerpUnclamped(startPosition, restPosition, t);

        if (isUI)
        {
            rect.anchoredPosition = pos; // Vector3 -> Vector2 (drops z)
            group.alpha = t;
        }
        else
        {
            transform.localPosition = pos;
            for (int i = 0; i < sprites.Length; i++)
            {
                Color c = baseColors[i];
                c.a *= t; // scale from the sprite's own alpha
                sprites[i].color = c;
            }
        }
    }

    /// <summary>
    /// Sine ease-out with adjustable sharpness.
    /// strength = 1 gives a standard OutSine; larger values front-load the motion.
    /// </summary>
    private float EaseCurve(float time, float duration, float overshootOrAmplitude, float period)
    {
        float t = duration > 0f ? Mathf.Clamp01(time / duration) : 1f;
        float sine = Mathf.Sin(t * Mathf.PI * 0.5f);
        return 1f - Mathf.Pow(1f - sine, strength);
    }
}