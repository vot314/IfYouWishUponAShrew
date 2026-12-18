using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    [SerializeField] private string sceneName;

    public void LoadNextScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
