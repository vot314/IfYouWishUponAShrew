using UnityEngine;

/// <summary>
/// Gently rocks and bobs a ship sprite on the waves. Position moves in
/// whole-pixel steps so the pixel art stays crisp.
/// </summary>
public class MenuShipRock : MonoBehaviour
{
    [SerializeField] private float bobHeight = 0.12f;
    [SerializeField] private float bobPeriod = 3.2f;
    [SerializeField] private float rockDegrees = 0f; // rotation blurs pixel art; raise only if wanted
    [SerializeField] private float rockPeriod = 4.6f;
    [SerializeField] private float pixelsPerUnit = 16f;

    private Vector3 home;

    private void Awake() => home = transform.localPosition;

    private void Update()
    {
        float t = Time.unscaledTime;
        float y = Mathf.Sin(t * Mathf.PI * 2f / bobPeriod) * bobHeight;
        float px = pixelsPerUnit / Mathf.Max(0.0001f, transform.parent != null ? transform.parent.lossyScale.y : 1f);
        transform.localPosition = home + new Vector3(0f, Mathf.Round(y * px) / px, 0f);
        transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * Mathf.PI * 2f / rockPeriod) * rockDegrees);
    }
}
