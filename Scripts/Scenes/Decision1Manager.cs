using System.Collections;
using UnityEngine;

/// <summary>
/// Controls the Decision1 scene sequence:
/// - All elements start invisible (CanvasGroup alpha = 0)
/// - After revealDelay seconds, fades everything in over fadeDuration seconds
/// </summary>
public class Decision1Manager : MonoBehaviour
{
    [SerializeField] private GameObject background;
    [SerializeField] private GameObject questionText;
    [SerializeField] private GameObject buttonContainer;
    [SerializeField] private float revealDelay = 2f;
    [SerializeField] private float fadeDuration = 1f;

    private CanvasGroup backgroundCG;
    private CanvasGroup questionTextCG;
    private CanvasGroup buttonContainerCG;

    void Start()
    {
        backgroundCG     = GetOrAddCanvasGroup(background);
        questionTextCG   = GetOrAddCanvasGroup(questionText);
        buttonContainerCG = GetOrAddCanvasGroup(buttonContainer);

        // Start fully transparent, objects stay active so layout is calculated
        SetAlpha(backgroundCG, 0f);
        SetAlpha(questionTextCG, 0f);
        SetAlpha(buttonContainerCG, 0f, interactable: false);

        StartCoroutine(RevealSequence());
    }

    private IEnumerator RevealSequence()
    {
        yield return new WaitForSeconds(revealDelay);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);

            SetAlpha(backgroundCG, t);
            SetAlpha(questionTextCG, t);
            SetAlpha(buttonContainerCG, t, interactable: t >= 1f);

            yield return null;
        }

        // Ensure fully opaque at the end
        SetAlpha(backgroundCG, 1f);
        SetAlpha(questionTextCG, 1f);
        SetAlpha(buttonContainerCG, 1f, interactable: true);
    }

    private CanvasGroup GetOrAddCanvasGroup(GameObject go)
    {
        if (go == null) return null;
        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        return cg;
    }

    private void SetAlpha(CanvasGroup cg, float alpha, bool interactable = true)
    {
        if (cg == null) return;
        cg.alpha = alpha;
        cg.interactable = interactable;
        cg.blocksRaycasts = interactable;
    }
}
