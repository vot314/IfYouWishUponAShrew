using System.Collections;
using UnityEngine;

public class IntroCutsceneDelay3 : MonoBehaviour
{
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private float delayInSeconds = 1.0f;

    void Start()
    {
        StartCoroutine(DelayTimer());
    }

    private IEnumerator DelayTimer()
    {

        yield return new WaitForSeconds(delayInSeconds);

        MusicManager.Instance.FadeIn(audioClip, 1f, false);
    }
}