using System.Collections;
using UnityEngine;
using TMPro;
using TMPEffects.Components;

public class TypewriterText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private TMPWriter writer;
    [SerializeField] private bool autoHide = true;   // new: fade out by itself after typing finishes
    [SerializeField] private float hideDelay = 3f;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private bool playOnEnable = true;

    private CanvasGroup group;
    private Coroutine hideRoutine;

    void Awake()
    {
        if (text == null) text = GetComponent<TextMeshProUGUI>();
        if (writer == null) writer = GetComponent<TMPWriter>();

        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();

        writer.OnFinishWriter.AddListener(OnFinished);
    }

    void OnDestroy()
    {
        if (writer != null) writer.OnFinishWriter.RemoveListener(OnFinished);
    }

    void OnEnable()
    {
        if (playOnEnable) Play();
    }

    public void Play()
    {
        CancelHide();

        group.alpha = 1f;
        gameObject.SetActive(true);
        writer.ResetWriter();
        writer.StartWriter();
    }

    public void Play(string newText)
    {
        text.text = newText;
        Play();
    }

    // new: manually fade out and deactivate. Optional delay in seconds.
    public void FadeOut()
    {
        StartHide(0f);
    }

    public void FadeOut(float delay)
    {
        StartHide(delay);
    }

    void OnFinished(TMPWriter w)
    {
        if (autoHide) StartHide(hideDelay);
    }

    void StartHide(float delay)
    {
        if (!gameObject.activeInHierarchy) return; // coroutines can't run on inactive objects
        CancelHide();
        hideRoutine = StartCoroutine(HideAfterDelay(delay));
    }

    void CancelHide()
    {
        if (hideRoutine != null)
        {
            StopCoroutine(hideRoutine);
            hideRoutine = null;
        }
    }

    IEnumerator HideAfterDelay(float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);

        for (float t = 0f; t < fadeDuration; t += Time.deltaTime)
        {
            group.alpha = 1f - t / fadeDuration;
            yield return null;
        }

        group.alpha = 0f;
        hideRoutine = null;
        gameObject.SetActive(false);
    }
}