using UnityEngine;

/// <summary>
/// A soft glow that pulses behind something the player should notice (e.g. "talk to me first").
/// Put it on a SpriteRenderer using the glow sprite; scale and alpha breathe in and out.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class InteractGlow : MonoBehaviour
{
    [SerializeField] private float minAlpha = 0.35f;
    [SerializeField] private float maxAlpha = 0.85f;
    [SerializeField] private float period = 1.4f;
    [SerializeField] private float scaleSwing = 0.12f;

    private SpriteRenderer sr;
    private Vector3 baseScale;
    private Color baseColor;

    public void SetPulse(float min, float max, float scale)
    {
        minAlpha = min; maxAlpha = max; scaleSwing = scale;
    }

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        baseColor = sr.color;
    }

    private void Update()
    {
        float k = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * Mathf.PI * 2f / period);
        var c = baseColor;
        c.a = Mathf.Lerp(minAlpha, maxAlpha, k);
        sr.color = c;
        transform.localScale = baseScale * (1f + scaleSwing * (k - 0.5f));
    }
}
