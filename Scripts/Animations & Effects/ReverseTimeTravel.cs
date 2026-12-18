using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class ReverseTimeTravel : MonoBehaviour
{
    [Header("Wipe")]
    [SerializeField] private Sprite backgroundSprite;
    [SerializeField] private Transform centerTarget;        // e.g. objectB; if empty, centers on the camera
    [SerializeField] private float holdDuration = 0.25f;    // time fully covered before revealing
    [SerializeField] private float revealDuration = 1f;
    [SerializeField] private Ease revealEase = Ease.InOutQuad;
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private Camera cam;                    // defaults to Camera.main
    [SerializeField] private Material backgroundMaterial;   // optional, e.g. Sprite-Unlit-Default

    [Header("Sorting (match the first script)")]
    [SerializeField] private string wipeSortingLayerName = "Wipe";
    [SerializeField] private int wipeSortingOrder = 1000;
    [SerializeField] private string canvasSortingLayerName = "Default";

    [SerializeField] private bool convertOverlayCanvases = true;

    public UnityEvent onRevealComplete;

    private struct CanvasState
    {
        public Canvas canvas;
        public RenderMode mode;
        public Camera worldCamera;
        public float planeDistance;
        public int sortingLayerID;
        public int sortingOrder;
    }

    private readonly List<CanvasState> savedCanvases = new List<CanvasState>();
    private GameObject bgGO;
    private GameObject maskGO;
    private Sprite circleSprite;
    private Sequence sequence;

    private void Start()
    {
        if (cam == null) cam = Camera.main;
        if (playOnStart) Play();
    }

    public void Play()
    {
        Cleanup(restoreCanvases: true);

        Sfx.Play("time_arrive", 0.7f);

        if (convertOverlayCanvases) ConvertOverlayCanvases();

        // Background covers the screen, visible only OUTSIDE the mask
        bgGO = new GameObject("WipeBackground");
        var bg = bgGO.AddComponent<SpriteRenderer>();
        bg.sprite = backgroundSprite;
        bg.sortingLayerName = wipeSortingLayerName;
        bg.sortingOrder = wipeSortingOrder;
        bg.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        if (backgroundMaterial != null) bg.sharedMaterial = backgroundMaterial;

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        Vector3 camPos = cam.transform.position;

        bgGO.transform.position = new Vector3(camPos.x, camPos.y, 0f);
        Vector2 spriteSize = backgroundSprite.rect.size / backgroundSprite.pixelsPerUnit;
        bgGO.transform.localScale = new Vector3(2f * halfW / spriteSize.x, 2f * halfH / spriteSize.y, 1f);

        // Circle mask, starting at (almost) zero size = screen fully covered
        Vector3 center = centerTarget != null ? centerTarget.position : camPos;
        maskGO = new GameObject("WipeMask");
        maskGO.transform.position = new Vector3(center.x, center.y, 0f);
        var mask = maskGO.AddComponent<SpriteMask>();
        mask.sprite = GetCircleSprite();
        mask.alphaCutoff = 0.5f;

        // Final diameter: large enough to reach the farthest screen corner
        Vector2 c = maskGO.transform.position;
        float maxDist = 0f;
        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
            {
                Vector2 corner = new Vector2(camPos.x + x * halfW, camPos.y + y * halfH);
                maxDist = Mathf.Max(maxDist, Vector2.Distance(c, corner));
            }
        float endDiameter = maxDist * 2f * 1.05f;

        maskGO.transform.localScale = new Vector3(0.0001f, 0.0001f, 1f);

        sequence = DOTween.Sequence();
        sequence.AppendInterval(holdDuration);
        sequence.Append(maskGO.transform.DOScale(endDiameter, revealDuration).SetEase(revealEase));
        sequence.OnComplete(() =>
        {
            Cleanup(restoreCanvases: true);
            onRevealComplete?.Invoke();
        });
    }

    // ---------- Canvases ----------

    private void ConvertOverlayCanvases()
    {
        savedCanvases.Clear();
        foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;

            savedCanvases.Add(new CanvasState
            {
                canvas = canvas,
                mode = canvas.renderMode,
                worldCamera = canvas.worldCamera,
                planeDistance = canvas.planeDistance,
                sortingLayerID = canvas.sortingLayerID,
                sortingOrder = canvas.sortingOrder
            });

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 1f;
            canvas.sortingLayerName = canvasSortingLayerName;
            canvas.sortingOrder = 0;
        }
    }

    private void RestoreCanvases()
    {
        foreach (var s in savedCanvases)
        {
            if (s.canvas == null) continue;
            s.canvas.renderMode = s.mode;
            s.canvas.worldCamera = s.worldCamera;
            s.canvas.planeDistance = s.planeDistance;
            s.canvas.sortingLayerID = s.sortingLayerID;
            s.canvas.sortingOrder = s.sortingOrder;
        }
        savedCanvases.Clear();
    }

    // ---------- Cleanup ----------

    private void Cleanup(bool restoreCanvases)
    {
        sequence?.Kill();
        sequence = null;

        if (bgGO != null) Destroy(bgGO);
        if (maskGO != null) Destroy(maskGO);
        bgGO = null;
        maskGO = null;

        if (restoreCanvases) RestoreCanvases();
    }

    private void OnDestroy()
    {
        Cleanup(restoreCanvases: false);

        if (circleSprite != null)
        {
            Destroy(circleSprite.texture);
            Destroy(circleSprite);
            circleSprite = null;
        }
    }

    // ---------- Procedural circle ----------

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

        circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return circleSprite;
    }
}