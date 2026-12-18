using UnityEngine;

/// <summary>
/// Keeps a full-screen sprite (e.g. a vignette) sized to exactly cover the
/// orthographic view of the camera it is parented to.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class FitToCameraView : MonoBehaviour
{
    [SerializeField] private float overscan = 1.02f;

    private SpriteRenderer sr;
    private Camera cam;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        cam = GetComponentInParent<Camera>();
        if (cam == null) cam = Camera.main;
    }

    private void LateUpdate()
    {
        if (cam == null || sr.sprite == null) return;

        float h = cam.orthographicSize * 2f * overscan;
        float w = h * cam.aspect;
        Vector2 size = sr.sprite.bounds.size;
        Vector3 parentScale = transform.parent != null ? transform.parent.lossyScale : Vector3.one;

        transform.localScale = new Vector3(w / size.x / parentScale.x, h / size.y / parentScale.y, 1f);
        transform.localPosition = new Vector3(0f, 0f, 1f);
        transform.localRotation = Quaternion.identity;
    }
}
