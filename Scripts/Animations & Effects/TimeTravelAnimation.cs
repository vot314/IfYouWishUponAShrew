using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;
using UnityEngine.Playables;

public class TimeTravelAnimation : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject wizardShrew;      // the wipe is centered on this one

    [Header("Animations (AnimationClips that animate SpriteRenderer.sprite)")]
    [SerializeField] private AnimationClip firstClip;
    [SerializeField] private AnimationClip secondClip;
    [SerializeField] private float disableDelay = 0.1f;   // after the second clip starts

    [Header("Wipe")]
    [SerializeField] private Sprite backgroundSprite;
    [SerializeField] private float wipeDuration = 1f;
    [SerializeField] private Ease wipeEase = Ease.InOutQuad;
    [SerializeField] private Camera cam;                  // defaults to Camera.main
    [SerializeField] private Material backgroundMaterial; // optional, e.g. Sprite-Unlit-Default

    [Header("Sorting")]
    [SerializeField] private string sortingLayerName = "Default";
    [SerializeField] private int animationSortingOrder = 10;
    [SerializeField] private int wipeSortingOrder = 1000;

    [Header("Wizard spell pose (optional)")]
    [Tooltip("If set, the Wizard Shrew raises his wand with this sprite before time travel starts.")]
    [SerializeField] private Sprite wizardSpellSprite;
    [SerializeField] private float spellHoldTime = 0.9f;

    public UnityEvent onWipeComplete;

    private Sprite circleSprite;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    // Call this from a button, trigger, another script, etc.
    public void Play()
    {
        if (MusicManager.Instance != null) MusicManager.Instance.FadeOut(2f);
        Sfx.Play("time_warp", 0.8f);
        StartCoroutine(wizardSpellSprite != null ? SpellThenSequence() : Sequence());
    }

    private IEnumerator SpellThenSequence()
    {
        WizardSpell.Cast(wizardShrew, wizardSpellSprite);
        yield return new WaitForSeconds(spellHoldTime);
        yield return Sequence();
    }

    private IEnumerator Sequence()
    {
        // Cache positions up front
        Vector3 posA = player.transform.position;
        Vector3 posB = wizardShrew.transform.position;

        // 1) First animation on both
        SpawnClip(firstClip, posA);
        SpawnClip(firstClip, posB);
        yield return new WaitForSeconds(firstClip.length);

        // 2) Second animation on both, then disable the originals shortly after it starts
        SpawnClip(secondClip, posA);
        SpawnClip(secondClip, posB);

        yield return new WaitForSeconds(disableDelay);
        player.SetActive(false);
        wizardShrew.SetActive(false);

        yield return new WaitForSeconds(Mathf.Max(0f, secondClip.length - disableDelay));

        // 3) Circle wipe centered on the second object
        CircleWipe(posB);
    }

    // ---------- Animation playback ----------

    private void SpawnClip(AnimationClip clip, Vector3 position)
    {
        var go = new GameObject($"Anim_{clip.name}");
        go.transform.position = position;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = sortingLayerName;
        sr.sortingOrder = animationSortingOrder;

        var animator = go.AddComponent<Animator>();
        AnimationPlayableUtilities.PlayClip(animator, clip, out PlayableGraph graph);

        StartCoroutine(CleanupAfter(go, graph, clip.length));
    }

    private IEnumerator CleanupAfter(GameObject go, PlayableGraph graph, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (graph.IsValid()) graph.Destroy();
        if (go != null) Destroy(go);
    }

    // ---------- Circle wipe ----------

    private void CircleWipe(Vector3 worldCenter)
    {
        ConvertOverlayCanvases();
        // Background that covers the whole screen, visible only OUTSIDE the mask
        var bgGO = new GameObject("WipeBackground");
        var bg = bgGO.AddComponent<SpriteRenderer>();
        bg.sprite = backgroundSprite;
        bg.sortingLayerName = sortingLayerName;
        bg.sortingOrder = wipeSortingOrder;
        bg.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        if (backgroundMaterial != null) bg.sharedMaterial = backgroundMaterial;

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        Vector3 camPos = cam.transform.position;

        bgGO.transform.position = new Vector3(camPos.x, camPos.y, 0f);
        Vector2 spriteSize = backgroundSprite.rect.size / backgroundSprite.pixelsPerUnit;
        bgGO.transform.localScale = new Vector3(2f * halfW / spriteSize.x, 2f * halfH / spriteSize.y, 1f);

        // Circle mask centered on the target
        var maskGO = new GameObject("WipeMask");
        maskGO.transform.position = new Vector3(worldCenter.x, worldCenter.y, 0f);
        var mask = maskGO.AddComponent<SpriteMask>();
        mask.sprite = GetCircleSprite();   // 1 world unit in diameter at scale 1
        mask.alphaCutoff = 0.5f;

        // Start radius: far enough to reach the farthest screen corner
        Vector2 c = maskGO.transform.position;
        float maxDist = 0f;
        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
            {
                Vector2 corner = new Vector2(camPos.x + x * halfW, camPos.y + y * halfH);
                maxDist = Mathf.Max(maxDist, Vector2.Distance(c, corner));
            }

        float startDiameter = maxDist * 2f * 1.05f;
        maskGO.transform.localScale = new Vector3(startDiameter, startDiameter, 1f);

        maskGO.transform.DOScale(0.0001f, wipeDuration)
            .SetEase(wipeEase)
            .OnComplete(() => onWipeComplete?.Invoke());
    }

    // Procedural anti-aliased circle so no extra asset is needed
    private Sprite GetCircleSprite()
    {
        if (circleSprite != null) return circleSprite;

        const int size = 512;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        float r = size * 0.5f;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                byte a = (byte)(Mathf.Clamp01(r - d) * 255f);
                pixels[y * size + x] = new Color32(255, 255, 255, a);
            }
        tex.SetPixels32(pixels);
        tex.Apply();

        // pixelsPerUnit = size, so the sprite is exactly 1 unit across
        circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return circleSprite;
    }
    private void ConvertOverlayCanvases()
    {
        foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 1f;
            canvas.sortingLayerName = "Default";   // must be above "Wipe" in the list... see note below
            canvas.sortingOrder = 0;
        }
    }
}