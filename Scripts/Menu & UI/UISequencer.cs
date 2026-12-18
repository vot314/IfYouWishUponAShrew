using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Attach to the parent. When the parent is enabled, every direct child is
/// deactivated, then re-activated one at a time. Each child's own
/// UIFadeSlideIn script performs the actual animation on enable.
/// </summary>
public class UISequencer : MonoBehaviour
{
    [Tooltip("Delay before the first child appears.")]
    [SerializeField] private float initialDelay = 0f;

    [Tooltip("Delay between one child starting and the next one starting.")]
    [SerializeField] private float delayBetweenChildren = 0.15f;

    [Tooltip("If true, wait for the previous child's animation to finish (plus the delay above) before starting the next.")]
    [SerializeField] private bool waitForPreviousToFinish = false;

    [Tooltip("Pre-generate all TextMeshPro meshes/glyphs in the children when this component wakes up, " +
             "so the first reveal doesn't hitch. If the parent starts disabled, call Prewarm() yourself at load time.")]
    [SerializeField] private bool prewarmOnAwake = true;

    private void Awake()
    {
        if (prewarmOnAwake) Prewarm();
    }

    /// <summary>
    /// Pays the one-time costs up front (DOTween init, TMP glyph/atlas/mesh generation).
    /// Safe to call from anywhere, including while this object is disabled.
    /// </summary>
    public void Prewarm()
    {
        // DOTween lazily initializes on its first tween, which can cause a hitch.
        DOTween.Init();

        // TMP generates glyphs and meshes the first time text is shown.
        // Forcing it now (even for inactive objects) moves that work out of the reveal.
        foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
            text.ForceMeshUpdate(ignoreActiveState: true, forceTextReparsing: true);

        Canvas.ForceUpdateCanvases();
    }

    /// <summary>
    /// Heavier warm-up: briefly enables the whole hierarchy at alpha 0 so it actually goes
    /// through canvas batching, rendering, shader/material setup and DOTween, then disables it again.
    /// Start this from a MonoBehaviour that stays active:  StartCoroutine(target.PrewarmRoutine());
    /// Intended for a parent that starts disabled (does nothing if it's already active).
    /// </summary>
    public IEnumerator PrewarmRoutine(int frames = 2)
    {
        Prewarm();

        if (gameObject.activeSelf) yield break;

        CanvasGroup cg = GetComponent<CanvasGroup>();
        bool addedGroup = cg == null;
        if (addedGroup) cg = gameObject.AddComponent<CanvasGroup>();

        float previousAlpha = cg.alpha;
        cg.alpha = 0f; // invisible, but still rendered/batched

        gameObject.SetActive(true);
        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(true);

        for (int i = 0; i < frames; i++)
            yield return null;

        gameObject.SetActive(false);
        cg.alpha = previousAlpha;
        if (addedGroup) Destroy(cg);
    }

    private void OnEnable()
    {
        StartCoroutine(Run());
    }

    // Coroutines stop automatically when this object is disabled.

    private IEnumerator Run()
    {
        int count = transform.childCount;

        // Hide everything first
        for (int i = 0; i < count; i++)
            transform.GetChild(i).gameObject.SetActive(false);

        if (initialDelay > 0f)
            yield return new WaitForSeconds(initialDelay);

        // Reveal one by one
        for (int i = 0; i < count; i++)
        {
            GameObject child = transform.GetChild(i).gameObject;
            child.SetActive(true);

            float wait = delayBetweenChildren;
            if (waitForPreviousToFinish && child.TryGetComponent(out UIFadeIn anim))
                wait += anim.Duration;

            if (wait > 0f && i < count - 1)
                yield return new WaitForSeconds(wait);
        }
    }
}