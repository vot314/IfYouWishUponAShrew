
using UnityEngine;
using UnityEngine.Video;

public class CutsceneAudioManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public AudioSource audioSource;

    public AudioClip footstep_1;
    public AudioClip footstep_2;
    public AudioClip footstep_3;
    public AudioClip gasp;
    public AudioClip rat;

    private bool[] soundPlayed = new bool[5];

    void Update()
    {
        if (videoPlayer == null || !videoPlayer.isPlaying)
            return;

        double time = videoPlayer.time;

        // Footstep 1 - 00:00
        if (!soundPlayed[0] && time >= 0)
        {
            audioSource.PlayOneShot(footstep_1);
            soundPlayed[0] = true;
        }

        // Footstep 2 - 00:00.5
        if (!soundPlayed[1] && time >= 0.5)
        {
            audioSource.PlayOneShot(footstep_2);
            soundPlayed[1] = true;
        }

        // Footstep 3 - 00:02
        if (!soundPlayed[2] && time >= 2)
        {
            audioSource.PlayOneShot(footstep_3);
            soundPlayed[2] = true;
        }

        // Gasp - 00:04
        if (!soundPlayed[3] && time >= 5)
        {
            audioSource.PlayOneShot(gasp);
            soundPlayed[3] = true;
        }

        // Rat - 00:05
        if (!soundPlayed[4] && time >= 6)
        {
            audioSource.PlayOneShot(rat);
            soundPlayed[4] = true;
        }
    }
}
