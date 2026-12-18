using System.Collections;
using UnityEngine;

public class IntroCutsceneDelay1 : MonoBehaviour
{
    [SerializeField] private GameObject quoteText;
    [SerializeField] private float delayInSeconds = 1.0f;

    void Start()
    {
        StartCoroutine(RevealQuoteRoutine());
    }

    private IEnumerator RevealQuoteRoutine()
    {
        // Warm up the hidden hierarchy first (a couple of invisible frames)
        if (quoteText.TryGetComponent(out UISequencer fadeIn))
            yield return fadeIn.PrewarmRoutine();

        yield return new WaitForSeconds(delayInSeconds);

        quoteText.SetActive(true);
    }
}