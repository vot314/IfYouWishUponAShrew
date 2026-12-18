using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialCutsceneHandler : MonoBehaviour
{
    [SerializeField] private GameObject fadePanel;
    [SerializeField] private GameObject text1;
    [SerializeField] private GameObject text2;
    [SerializeField] private GameObject text3;
    [SerializeField] private string nextSceneName = "Tutorial";
    
    private void Start()
    {
        StartCoroutine(TutorialCutscene());
    }

    private IEnumerator TutorialCutscene()
    {
        fadePanel.GetComponent<FadeObject>().Fade(true);

        yield return new WaitForSeconds(4f);

        text1.SetActive(true);

        yield return new WaitForSeconds(4f);

        text2.SetActive(true);

        yield return new WaitForSeconds(9f);

        text3.SetActive(true);

        yield return new WaitForSeconds(10f);

        text1.GetComponent<TypewriterText>().FadeOut();
        text2.GetComponent<TypewriterText>().FadeOut();
        text3.GetComponent<TypewriterText>().FadeOut();

        yield return new WaitForSeconds(4f);

        fadePanel.GetComponent<FadeObject>().Fade(false);

        yield return new WaitForSeconds(4f);

        SceneManager.LoadScene(nextSceneName);
    }
}
