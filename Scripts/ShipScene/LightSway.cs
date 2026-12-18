using UnityEngine;

/// <summary>
/// Slowly slides an object left and right in whole-pixel steps, like light
/// shifting as the ship rocks on the waves. Put it on light shafts and glows.
/// </summary>
public class LightSway : MonoBehaviour
{
    [Tooltip("How far it drifts each way, in pixels (at Pixels Per Unit below).")]
    [SerializeField] private int pixels = 2;
    [SerializeField] private float pixelsPerUnit = 16f;
    [Tooltip("Seconds for one full rock back and forth.")]
    [SerializeField] private float period = 6f;
    [Tooltip("Offset in seconds so separate lights don't move in lockstep.")]
    [SerializeField] private float timeOffset;

    private Vector3 home;

    private void Awake() => home = transform.localPosition;

    private void LateUpdate()
    {
        float s = Mathf.Sin((Time.time + timeOffset) / period * Mathf.PI * 2f);
        float step = Mathf.Round(s * pixels) / pixelsPerUnit;
        transform.localPosition = home + new Vector3(step, 0f, 0f);
    }
}
