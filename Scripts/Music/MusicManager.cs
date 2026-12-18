using System.Collections;
using DG.Tweening.Core.Easing;
using UnityEngine;
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Range(0f, 1f)] public float volume = 1f;

    [Tooltip("How long the old track takes to fade out when Play() interrupts it.")]
    public float playFadeOutTime = 0.5f;

    /// <summary>The clip currently playing on the active source, or null.</summary>
    public AudioClip CurrentClip => _src[_active] != null ? _src[_active].clip : null;

    private readonly AudioSource[] _src = new AudioSource[2];
    private readonly Coroutine[] _fade = new Coroutine[2];
    private readonly bool[] _leaving = new bool[2];
    private const float FadeCurve = 3f;
    private int _active;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < 2; i++)
        {
            _src[i] = gameObject.AddComponent<AudioSource>();
            _src[i].playOnAwake = false;
            _src[i].volume = 0f;
        }
    }

    // ---------------- Public API ----------------

    /// <summary>Play at full volume right away. A current track fades out.</summary>
    public void Play(AudioClip clip, bool loop = true)
    {
        if (IsCurrent(clip)) return;
        StartTrack(clip, loop, oldFadeOut: playFadeOutTime, newFadeIn: 0f);
    }

    /// <summary>Fade a track in. If another is playing, crossfade to the new one.</summary>
    public void FadeIn(AudioClip clip, float duration, bool loop = true)
    {
        if (IsCurrent(clip)) return;
        StartTrack(clip, loop, oldFadeOut: duration, newFadeIn: duration);
    }

    /// <summary>Fade the current track out, then stop it.</summary>
    public void FadeOut(float duration)
    {
        if (_src[_active].isPlaying)
            Fade(_active, 0f, duration, leaving: true);
    }

    /// <summary>Immediately stop all music.</summary>
    public void Stop()
    {
        for (int i = 0; i < 2; i++)
        {
            CancelFade(i);
            _src[i].Stop();
            _src[i].volume = 0f;
            _leaving[i] = false;
        }
    }

    // ---------------- Internals ----------------

    private bool IsCurrent(AudioClip clip)
    {
        var s = _src[_active];
        return s.isPlaying && s.clip == clip && !_leaving[_active];
    }

    private void StartTrack(AudioClip clip, bool loop, float oldFadeOut, float newFadeIn)
    {
        int old = _active;
        int next = 1 - old;

        // Fade out whatever is currently playing.
        if (_src[old].isPlaying && !_leaving[old])
            Fade(old, 0f, oldFadeOut, leaving: true);

        // Reclaim the other source (cuts it off if it was still fading out).
        CancelFade(next);
        _src[next].Stop();
        _leaving[next] = false;

        _active = next;
        var s = _src[next];
        s.clip = clip;
        s.loop = loop;
        s.volume = newFadeIn > 0f ? 0f : volume;
        s.Play();

        if (newFadeIn > 0f)
            Fade(next, volume, newFadeIn, leaving: false);
    }

    private void Fade(int i, float target, float duration, bool leaving)
    {
        CancelFade(i);
        _leaving[i] = leaving;

        if (duration <= 0f) { Finish(i, target); return; }
        _fade[i] = StartCoroutine(FadeRoutine(i, target, duration));
    }

    private IEnumerator FadeRoutine(int i, float target, float duration)
    {
        float start = _src[i].volume; // start from current volume -> smooth if interrupted
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            float p = Mathf.Lerp(Mathf.Pow(start, 1f / FadeCurve), Mathf.Pow(target, 1f / FadeCurve), k);
            _src[i].volume = Mathf.Pow(p, FadeCurve);
            yield return null;
        }
        Finish(i, target);
    }

    private void Finish(int i, float target)
    {
        _src[i].volume = target;
        if (_leaving[i]) _src[i].Stop();
        _leaving[i] = false;
        _fade[i] = null;
    }

    private void CancelFade(int i)
    {
        if (_fade[i] != null) StopCoroutine(_fade[i]);
        _fade[i] = null;
    }
}