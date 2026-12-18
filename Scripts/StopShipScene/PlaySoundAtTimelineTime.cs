using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

/// <summary>
/// Plays a one-shot sound once the given PlayableDirector's playback time reaches
/// a chosen mark. Used in StopShipScene to fire the splash at 1.5s into TimelineWater.
///
/// Optionally, a set number of seconds after that same mark, it can fade (screen and
/// music) to another scene. Used to leave StopShipScene for Decision1.
/// </summary>
public class PlaySoundAtTimelineTime : MonoBehaviour
{
    [SerializeField] private PlayableDirector director;
    [SerializeField] private AudioClip clip;
    [Tooltip("Timeline time (seconds) at which the clip plays.")]
    [SerializeField] private float playAtTime = 1.5f;

    [Header("Scene transition after the mark")]
    [Tooltip("If set, fades to this scene after the delay below. Leave empty to only play the sound.")]
    [SerializeField] private string nextSceneName = "";
    [Tooltip("Seconds to wait after the mark before starting the fade.")]
    [SerializeField] private float delayAfterMark = 3f;
    [Tooltip("Total seconds for the fade out + fade in.")]
    [SerializeField] private float transitionDuration = 2f;

    private AudioSource source;
    private bool played;
    private bool transitionStarted;

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
    }

    private void Update()
    {
        if (played || director == null || clip == null) return;

        // Only watch while the director is actually playing this timeline.
        if (director.state != PlayState.Playing) return;

        if (director.time >= playAtTime)
        {
            played = true;
            source.PlayOneShot(clip);

            if (!string.IsNullOrEmpty(nextSceneName) && !transitionStarted)
            {
                transitionStarted = true;
                StartCoroutine(TransitionAfterDelay());
            }
        }
    }

    private IEnumerator TransitionAfterDelay()
    {
        yield return new WaitForSeconds(delayAfterMark);

        // Mark that Decision1 is being entered from StopShipScene so it shows the wizard intro.
        Decision1WizardIntro.CameFromStopShip = true;

        // Fade screen and music out, load the next scene, then fade both back in.
        ScreenTransition.FadeToScene(nextSceneName, transitionDuration, fadeMusic: true);
    }
}
