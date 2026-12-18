using System.Collections;
using UnityEngine;

public class IntroCutsceneDelay2: MonoBehaviour
{
    [SerializeField] private FadeScene fadeScene;
    [SerializeField] private float delayInSeconds = 1.0f;

    void Start()
    {
        StartCoroutine(DelayTimer());
    }

    private IEnumerator DelayTimer()
    {

        yield return new WaitForSeconds(delayInSeconds);

        fadeScene.Begin();
    }
}