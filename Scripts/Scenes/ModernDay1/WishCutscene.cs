using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class WishCutscene : MonoBehaviour
{
    [SerializeField] private float delay = 4.0f;

    [SerializeField] private ParticleSystem sparkleParticle;
    [SerializeField] private GameObject wizardShrew;
    [SerializeField] private ParticleSystem smokeParticle;
    [SerializeField] private GameObject smokePosition;

    [SerializeField] private TimeTravelAnimation timeTravelAnimation;
    [SerializeField] private string nextSceneName;

    public void StartWishCutscene()
    {
        StartCoroutine(ExecuteAfterDelay(delay));
    }

    IEnumerator ExecuteAfterDelay(float delayInSeconds)
    {
        sparkleParticle.Play();
        Sfx.Play("wish_sparkle", 0.8f);

        yield return new WaitForSeconds(delayInSeconds);

        ParticleSystem smoke = Instantiate(smokeParticle, smokePosition.transform.position, Quaternion.identity);
        Sfx.Play("magic_poof", 0.8f);

        yield return new WaitForSeconds(0.15f);

        wizardShrew.SetActive(true);
        sparkleParticle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    public void LoadNextScene()
    {
        StartCoroutine(SceneTransitionDelay(3f));
        MusicManager.Instance.FadeOut(3f);
    }

    IEnumerator SceneTransitionDelay(float delayInSeconds)
    {
        yield return new WaitForSeconds(delayInSeconds);

        SceneManager.LoadScene(nextSceneName);
    }
}
