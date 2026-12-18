using UnityEngine;

/// <summary>
/// A pulsing glowing outline around a character (only the edge glows, their colours stay intact).
/// Lives on a child object; copies the parent's sprite every frame so it follows animation and
/// sprite swaps. Uses the Resources/OutlineGlow material (Custom/SpriteOutlineGlow shader).
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class OutlineGlow : MonoBehaviour
{
    [SerializeField] private Color color = new Color(1f, 0.8f, 0.25f, 1f);
    [SerializeField] private float minAlpha = 0.45f;
    [SerializeField] private float maxAlpha = 1f;
    [SerializeField] private float period = 1.2f;

    private SpriteRenderer target;
    private SpriteRenderer sr;

    /// <summary>Adds a glowing outline to the given sprite (returns the outline object).</summary>
    public static OutlineGlow Add(SpriteRenderer target, Color color)
    {
        var go = new GameObject("Outline Glow");
        go.transform.SetParent(target.transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        var glow = go.AddComponent<OutlineGlow>();
        glow.color = color;
        glow.Setup();
        return glow;
    }

    private void Awake() => Setup();

    private void Setup()
    {
        if (sr != null) return;
        sr = GetComponent<SpriteRenderer>();
        target = transform.parent != null ? transform.parent.GetComponent<SpriteRenderer>() : null;
        var mat = Resources.Load<Material>("OutlineGlow");
        if (mat != null) sr.sharedMaterial = mat;
        Sync();
    }

    private void LateUpdate()
    {
        Sync();
        float k = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * Mathf.PI * 2f / period);
        var c = color;
        c.a = Mathf.Lerp(minAlpha, maxAlpha, k);
        sr.color = c;
    }

    private void Sync()
    {
        if (target == null || sr == null) return;
        sr.sprite = target.sprite;
        sr.flipX = target.flipX;
        sr.flipY = target.flipY;
        sr.sortingLayerID = target.sortingLayerID;
        sr.sortingOrder = target.sortingOrder + 1; // above the ground; the shader never covers the character
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
    }
}
