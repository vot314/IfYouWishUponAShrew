using UnityEngine;

/// <summary>
/// Slowly drifts a background back and forth so a chosen point of it glides
/// under the camera, easing at each end. Moves in whole-pixel steps.
/// Used by the main menu's harbour backdrop.
/// </summary>
public class MenuPan : MonoBehaviour
{
    [Tooltip("Point (in this object's local space) shown at the camera centre at the start.")]
    [SerializeField] private Vector2 from;
    [Tooltip("Point (in this object's local space) shown at the camera centre at the far end.")]
    [SerializeField] private Vector2 to;
    [Tooltip("Seconds to travel one way.")]
    [SerializeField, Min(1f)] private float travelTime = 45f;
    [SerializeField] private float artPixelsPerUnit = 16f;

    private Camera cam;

    private void Awake() => cam = Camera.main;

    private void LateUpdate()
    {
        if (cam == null) return;

        float k = Mathf.PingPong(Time.unscaledTime / travelTime, 1f);
        k = k * k * (3f - 2f * k); // ease in/out at both ends
        Vector2 focus = Vector2.Lerp(from, to, k);

        // Place this object so 'focus' sits under the camera.
        Vector3 s = transform.lossyScale;
        Vector3 target = cam.transform.position - new Vector3(focus.x * s.x, focus.y * s.y, 0f);
        float px = artPixelsPerUnit / Mathf.Max(0.0001f, s.x);
        transform.position = new Vector3(Mathf.Round(target.x * px) / px, Mathf.Round(target.y * px) / px, transform.position.z);
    }
}
