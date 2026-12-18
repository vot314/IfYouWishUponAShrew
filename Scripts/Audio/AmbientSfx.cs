using System.Collections;
using UnityEngine;

/// <summary>
/// Background ambience for a scene: an optional looping bed (waves) plus random
/// one-shots (gull calls, ship creaks) every so often. Delete the object to remove it.
/// </summary>
public class AmbientSfx : MonoBehaviour
{
    [Header("Loop")]
    [SerializeField] private string loopClip = "waves_loop";
    [Range(0f, 1f)] [SerializeField] private float loopVolume = 0.25f;

    [Header("Random one-shots")]
    [SerializeField] private string[] oneShots = { "gull_1", "gull_2" };
    [SerializeField] private Vector2 interval = new Vector2(6f, 14f);
    [Range(0f, 1f)] [SerializeField] private float oneShotVolume = 0.35f;
    [SerializeField] private float pitchJitter = 0.08f;

    private AudioSource loop;

    private void Start()
    {
        if (!string.IsNullOrEmpty(loopClip))
        {
            AudioClip clip = Sfx.Clip(loopClip);
            if (clip != null)
            {
                loop = gameObject.AddComponent<AudioSource>();
                loop.clip = clip;
                loop.loop = true;
                loop.volume = 0f;
                loop.Play();
                StartCoroutine(FadeLoopIn());
            }
        }

        if (oneShots != null && oneShots.Length > 0)
            StartCoroutine(OneShots());
    }

    private IEnumerator FadeLoopIn()
    {
        for (float t = 0f; t < 2f; t += Time.unscaledDeltaTime)
        {
            loop.volume = loopVolume * Sfx.Volume * (t / 2f);
            yield return null;
        }
        loop.volume = loopVolume * Sfx.Volume;
    }

    private IEnumerator OneShots()
    {
        yield return new WaitForSeconds(Random.Range(1f, interval.x));
        while (true)
        {
            Sfx.Play(oneShots[Random.Range(0, oneShots.Length)], oneShotVolume, 1f, pitchJitter);
            yield return new WaitForSeconds(Random.Range(interval.x, interval.y));
        }
    }
}
