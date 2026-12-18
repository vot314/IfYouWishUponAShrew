using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private SceneTransition sceneTransition;

    [Header("UI Panels")]
    public GameObject mainScreenPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;
    public GameObject creditsPanel2;


    public void PlayGame()
    {
        sceneTransition.Begin();
    }

    public void OpenSettings()
    {
        mainScreenPanel.SetActive(false);
        settingsPanel.SetActive(true);
        creditsPanel.SetActive(false);
        creditsPanel2.SetActive(false);
    }

    public void OpenCredits()
    {
        mainScreenPanel.SetActive(false);
        settingsPanel.SetActive(false);
        creditsPanel.SetActive(true);
        creditsPanel2.SetActive(false);
    }
    public void OpenCredits2()
    {
        mainScreenPanel.SetActive(false);
        settingsPanel.SetActive(false);
        creditsPanel.SetActive(false);
        creditsPanel2.SetActive(true);
    }

    public void BackToMain()
    {
        mainScreenPanel.SetActive(true);
        settingsPanel.SetActive(false);
        creditsPanel.SetActive(false);
        creditsPanel2.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Game terminated");
        Application.Quit();
    }
}