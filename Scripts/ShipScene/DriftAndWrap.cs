using UnityEngine;

/// <summary>
/// Drifts slowly in one direction and wraps around inside a band, e.g. soft
/// cloud shadows passing over the deck. Moves in whole-pixel steps.
/// </summary>
public class DriftAndWrap : MonoBehaviour
{
    [SerializeField] private Vector2 velocity = new Vector2(0.35f, 0.05f);
    [Tooltip("World-space x range to wrap within.")]
    [SerializeField] private Vector2 xRange = new Vector2(-20f, 12f);
    [SerializeField] private float pixelsPerUnit = 16f;

    private Vector2 exact;

    private void Awake() => exact = transform.position;

    private void Update()
    {
        exact += velocity * Time.deltaTime;
        if (exact.x > xRange.y) exact.x = xRange.x;
        if (exact.x < xRange.x) exact.x = xRange.y;

        transform.position = new Vector3(
            Mathf.Round(exact.x * pixelsPerUnit) / pixelsPerUnit,
            Mathf.Round(exact.y * pixelsPerUnit) / pixelsPerUnit,
            transform.position.z);
    }
}
