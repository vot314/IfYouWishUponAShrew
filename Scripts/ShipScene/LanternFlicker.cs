using UnityEngine;

/// <summary>
/// Pixel-style candle flicker for a light glow sprite: steps between a few
/// brightness/size levels at irregular intervals instead of smoothly pulsing.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class LanternFlicker : MonoBehaviour
{
    [SerializeField] private float[] brightness = { 0.8f, 0.9f, 1f, 1f };
    [SerializeField] private float[] sizes = { 0.97f, 1f, 1f, 1.03f };
    [SerializeField] private Vector2 stepTime = new Vector2(0.07f, 0.22f);

    private SpriteRenderer sr;
    private Color baseColor;
    private Vector3 baseScale;
    private float next;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
        baseScale = transform.localScale;
    }

    private void Update()
    {
        if (Time.time < next) return;
        next = Time.time + Random.Range(stepTime.x, stepTime.y);

        Color c = baseColor;
        c.a = baseColor.a * brightness[Random.Range(0, brightness.Length)];
        sr.color = c;
        transform.localScale = baseScale * sizes[Random.Range(0, sizes.Length)];
    }
}
