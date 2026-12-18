using UnityEngine;

public class CameraPriorityTimer : MonoBehaviour
{
    [SerializeField] private float introDuration = 3.0f;

    void Start()
    {
        Invoke(nameof(EndIntro), introDuration);
    }

    void EndIntro()
    {
        gameObject.SetActive(false);
    }
}
