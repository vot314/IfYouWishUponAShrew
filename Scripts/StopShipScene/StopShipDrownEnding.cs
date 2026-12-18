using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

/// <summary>
/// StopShipScene: while the "thrown overboard" timeline plays, a splash sounds the moment the
/// player hits the water, then the game moves on to tempvictory's "washed ashore" ending
/// (empty island, no shrews or rats).
/// </summary>
public class StopShipDrownEnding : MonoBehaviour
{
    [SerializeField] private PlayableDirector director;
    [Tooltip("Timeline time (seconds) when the player lands in the water.")]
    [SerializeField] private float splashTime = 1.4f;
    [Tooltip("Seconds after the splash before the screen fades out.")]
    [SerializeField] private float leaveAfter = 2.2f;
    [SerializeField] private ParticleSystem splashEffect;
    [SerializeField] private Transform player;
    [SerializeField] private string endingScene = "tempvictory";

    private bool splashed;

    private void Update()
    {
        if (splashed || director == null) return;
        if (director.state != PlayState.Playing || director.time < splashTime) return;

        splashed = true;
        Sfx.Play("splash", 1f);
        if (splashEffect != null && player != null)
            Instantiate(splashEffect, player.position, Quaternion.identity).Play();
        StartCoroutine(Leave());
    }

    private IEnumerator Leave()
    {
        yield return new WaitForSeconds(leaveAfter);
        if (MusicManager.Instance != null) MusicManager.Instance.FadeOut(1f);
        TempVictorySetup.DrownedOnLoad = true;
        ScreenTransition.FadeToScene(endingScene, 3f);
    }
}
