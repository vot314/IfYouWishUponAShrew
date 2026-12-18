using System.Collections;
using UnityEngine;

public class EnableAfterDelay : MonoBehaviour
{
    [SerializeField] private GameObject gameObject;
    [SerializeField] private float delay;
    void Start()
    {
        StartCoroutine(ExecuteAfterDelay(delay));
    }

    IEnumerator ExecuteAfterDelay(float delayInSeconds)
    {
        yield return new WaitForSeconds(delayInSeconds);
        gameObject.SetActive(true);
    }
}
