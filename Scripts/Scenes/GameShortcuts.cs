using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Always-on shortcuts, available from any scene:
///  - Hold SPACE during the intro (main menu, intro cutscene, modern day) to skip
///    straight to the first playable level.
///  - Hold R (the restart key, set on the prefab) anywhere to go back to the very beginning (main menu), with all
///    progress reset as if the game had just started.
///
/// Both need a short hold so they can't be triggered by accident; a small prompt
/// with a fill bar shows while the key is held.
///
/// Spawned automatically at startup from Resources/GameShortcuts (so the font and
/// settings can be edited on that prefab). No need to put it in any scene.
/// </summary>
public class GameShortcuts : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] private string titleScene = "MainMenu";
    [SerializeField] private string firstGameplayScene = "Tutorial";
    [Tooltip("Scenes counted as 'intro' where the skip shortcut works.")]
    [SerializeField] private string[] introScenes = { "MainMenu", "IntroCutscene", "ModernDay1" };
    [Tooltip("Game stage to set when skipping (matches what finishing ModernDay1 sets).")]
    [SerializeField] private float stageAfterIntro = 2f;

    [Header("Keys")]
    [SerializeField] private KeyCode skipKey = KeyCode.Space;
    [SerializeField] private KeyCode restartKey = KeyCode.Escape;
    [SerializeField, Min(0.1f)] private float holdTime = 1.2f;

    [Header("Look")]
    [SerializeField] private Font font;
    [SerializeField] private int fontSize = 28;
    [SerializeField] private float fadeTime = 0.5f;

    private static GameShortcuts instance;

    private CanvasGroup promptGroup;
    private Text promptText;
    private RectTransform fillBar;
    private Image fadeOverlay;

    private float skipHeld, restartHeld;
    private bool busy;
    private float hintUntil;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Spawn()
    {
        if (instance != null) return;
        var prefab = Resources.Load<GameShortcuts>("GameShortcuts");
        instance = prefab != null ? Instantiate(prefab) : new GameObject().AddComponent<GameShortcuts>();
        instance.name = "GameShortcuts";
        DontDestroyOnLoad(instance.gameObject);
    }

    private void Awake()
    {
        BuildUI();
        SceneManager.sceneLoaded += OnSceneLoaded;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Briefly remind the player they can skip when an intro scene starts.
        hintUntil = IsIntro(scene.name) ? Time.unscaledTime + 4f : 0f;
    }

    private bool IsIntro(string sceneName) => System.Array.IndexOf(introScenes, sceneName) >= 0;

    private static string KeyLabel(KeyCode key) => key == KeyCode.Escape ? "ESC" : key.ToString().ToUpper();

    // ---------------- Input ----------------

    private void Update()
    {
        if (busy) return;

        string scene = SceneManager.GetActiveScene().name;
        bool canSkip = IsIntro(scene) && Application.CanStreamedLevelBeLoaded(firstGameplayScene);
        bool canRestart = scene != titleScene;

        restartHeld = canRestart && Input.GetKey(restartKey) ? restartHeld + Time.unscaledDeltaTime : 0f;
        skipHeld = canSkip && restartHeld == 0f && Input.GetKey(skipKey) ? skipHeld + Time.unscaledDeltaTime : 0f;

        if (restartHeld > 0f)
            ShowPrompt("Hold " + KeyLabel(restartKey) + ": back to title", restartHeld / holdTime);
        else if (skipHeld > 0f)
            ShowPrompt("Hold SPACE: skip intro", skipHeld / holdTime);
        else if (canSkip && Time.unscaledTime < hintUntil)
            ShowPrompt("Hold SPACE to skip intro", 0f, 0.6f);
        else
            HidePrompt();

        if (restartHeld >= holdTime) StartCoroutine(GoTo(titleScene, resetProgress: true));
        else if (skipHeld >= holdTime) StartCoroutine(GoTo(firstGameplayScene, resetProgress: false));
    }

    // ---------------- Scene change ----------------

    private IEnumerator GoTo(string sceneName, bool resetProgress)
    {
        busy = true;
        restartHeld = skipHeld = 0f;
        HidePrompt(instant: true);

        yield return Fade(0f, 1f);

        if (resetProgress) ResetPersistentState();
        PlayerControl.Reset();
        Time.timeScale = 1f;

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;
        yield return null; // let the new scene's managers wake up

        if (!resetProgress && GameManagerMaster.Instance != null)
            GameManagerMaster.Instance.ProgressStage(stageAfterIntro);

        yield return Fade(1f, 0f);
        busy = false;
    }

    /// <summary>
    /// Throws away everything that survives scene loads, so the title scene builds
    /// fresh managers exactly like a new launch.
    /// </summary>
    private static void ResetPersistentState()
    {
        if (GameManagerMaster.Instance != null) GameManagerMaster.Instance.SetStage(0f);

        DestroyAll<GameManagerMaster>();
        DestroyAll<MusicManager>();
        DestroyAll<DialogueManager>();
        DestroyAll<NotebookManager>();
        DestroyAll<InventoryManager>();
        DestroyAll<ScreenTransition>();
    }

    private static void DestroyAll<T>() where T : Component
    {
        foreach (var c in FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Destroy(c.gameObject);
    }

    private IEnumerator Fade(float from, float to)
    {
        for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            SetFade(Mathf.Lerp(from, to, t / fadeTime));
            yield return null;
        }
        SetFade(to);
    }

    private void SetFade(float a)
    {
        fadeOverlay.color = new Color(0f, 0f, 0f, a);
        fadeOverlay.enabled = a > 0f;
    }

    // ---------------- UI ----------------

    private void ShowPrompt(string text, float progress, float alpha = 1f)
    {
        promptText.text = text;
        promptGroup.alpha = Mathf.MoveTowards(promptGroup.alpha, alpha, Time.unscaledDeltaTime * 6f);
        fillBar.anchorMax = new Vector2(Mathf.Clamp01(progress), 1f);
    }

    private void HidePrompt(bool instant = false)
    {
        promptGroup.alpha = instant ? 0f : Mathf.MoveTowards(promptGroup.alpha, 0f, Time.unscaledDeltaTime * 4f);
    }

    private void BuildUI()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue - 1;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Full-screen fade.
        fadeOverlay = NewImage("Fade", transform, new Color(0f, 0f, 0f, 0f));
        Stretch(fadeOverlay.rectTransform);
        fadeOverlay.enabled = false;

        // Prompt box in the bottom-right corner.
        var box = NewImage("Prompt", transform, new Color(0.08f, 0.06f, 0.05f, 0.8f));
        var boxRt = box.rectTransform;
        boxRt.anchorMin = boxRt.anchorMax = boxRt.pivot = new Vector2(1f, 0f);
        boxRt.anchoredPosition = new Vector2(-32f, 32f);
        boxRt.sizeDelta = new Vector2(440f, 64f);
        promptGroup = box.gameObject.AddComponent<CanvasGroup>();
        promptGroup.alpha = 0f;
        promptGroup.blocksRaycasts = false;
        promptGroup.interactable = false;

        var textGo = new GameObject("Text", typeof(RectTransform));
        textGo.transform.SetParent(box.transform, false);
        promptText = textGo.AddComponent<Text>();
        promptText.font = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        promptText.fontSize = fontSize;
        promptText.alignment = TextAnchor.MiddleCenter;
        promptText.color = new Color(1f, 0.95f, 0.85f);
        promptText.raycastTarget = false;
        var trt = promptText.rectTransform;
        Stretch(trt);
        trt.offsetMax = new Vector2(0f, 0f);
        trt.offsetMin = new Vector2(0f, 8f);

        // Fill bar along the bottom of the box.
        var track = NewImage("BarTrack", box.transform, new Color(1f, 1f, 1f, 0.15f));
        var trackRt = track.rectTransform;
        trackRt.anchorMin = new Vector2(0f, 0f);
        trackRt.anchorMax = new Vector2(1f, 0f);
        trackRt.pivot = new Vector2(0.5f, 0f);
        trackRt.offsetMin = new Vector2(12f, 8f);
        trackRt.offsetMax = new Vector2(-12f, 14f);

        var fill = NewImage("BarFill", track.transform, new Color(1f, 0.8f, 0.35f, 1f));
        fillBar = fill.rectTransform;
        fillBar.anchorMin = Vector2.zero;
        fillBar.anchorMax = new Vector2(0f, 1f);
        fillBar.offsetMin = fillBar.offsetMax = Vector2.zero;
    }

    private static Image NewImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}
