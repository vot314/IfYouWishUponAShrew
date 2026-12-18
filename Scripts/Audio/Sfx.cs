using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Game-wide sound effects. Creates itself on launch (no scene setup needed) and loads
/// clips by name from Resources/Sfx. Call Sfx.Play("rat_bonk") from anywhere.
/// It also gives every UI button hover/click sounds and every dialogue box a talking voice,
/// including ones spawned later (like dialogue choice buttons).
/// </summary>
public class Sfx : MonoBehaviour
{
    [Range(0f, 1f)] public static float Volume = 0.8f;

    private static Sfx instance;

    private readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
    private AudioSource[] voices;
    private int nextVoice;
    private float scanTimer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        if (instance != null) return;
        var go = new GameObject("Sfx");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<Sfx>();
    }

    /// <summary>Play a one-shot by name. pitchJitter adds a little random variety (e.g. 0.1 = ±10%).</summary>
    public static void Play(string name, float volume = 1f, float pitch = 1f, float pitchJitter = 0f)
    {
        if (instance == null) return;
        AudioClip clip = instance.Get(name);
        if (clip == null) return;

        AudioSource s = instance.voices[instance.nextVoice];
        instance.nextVoice = (instance.nextVoice + 1) % instance.voices.Length;
        s.pitch = pitch * (1f + Random.Range(-pitchJitter, pitchJitter));
        s.volume = Mathf.Clamp01(volume * Volume);
        s.clip = clip;
        s.Play();
    }

    public static AudioClip Clip(string name) => instance != null ? instance.Get(name) : Resources.Load<AudioClip>("Sfx/" + name);

    private AudioClip Get(string name)
    {
        if (!cache.TryGetValue(name, out AudioClip clip))
        {
            clip = Resources.Load<AudioClip>("Sfx/" + name);
            cache[name] = clip;
            if (clip == null) Debug.LogWarning("Sfx: no clip named '" + name + "' in Resources/Sfx");
        }
        return clip;
    }

    private void Awake()
    {
        voices = new AudioSource[12];
        for (int i = 0; i < voices.Length; i++)
        {
            voices[i] = gameObject.AddComponent<AudioSource>();
            voices[i].playOnAwake = false;
        }
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => scanTimer = 0f;

    private void Update()
    {
        // Cheap periodic scan so buttons and dialogue boxes created later also get sounds.
        scanTimer -= Time.unscaledDeltaTime;
        if (scanTimer > 0f) return;
        scanTimer = 0.5f;

        foreach (Selectable sel in Selectable.allSelectablesArray)
            if (sel != null && sel.GetComponent<UiSfx>() == null)
                sel.gameObject.AddComponent<UiSfx>();

        foreach (DialogueUI ui in FindObjectsOfType<DialogueUI>(true))
            if (ui.GetComponent<DialogueVoice>() == null)
                ui.gameObject.AddComponent<DialogueVoice>();
    }
}
