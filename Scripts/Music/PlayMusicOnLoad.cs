using UnityEngine;

public class PlayMusicOnLoad : MonoBehaviour
{
    [SerializeField] private AudioClip musicFile;
    [SerializeField] private float fadeInDurationSeconds = 2f;

    private void Start()
    {
        MusicManager.Instance.FadeIn(musicFile, fadeInDurationSeconds);
    }
}