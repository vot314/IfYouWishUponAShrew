using UnityEngine;

/// <summary>
/// Makes a RectTransform bob up and down sinusoidally.
/// Attach to any UI element (or any object with a RectTransform).
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class ItemBob : MonoBehaviour
{
    [Tooltip("How far (in pixels/units) it moves up and down from its resting position.")]
    [SerializeField] private float amplitude = 10f;

    [Tooltip("How many full bobs per second.")]
    [SerializeField] private float frequency = 1f;

    [Tooltip("Offsets each item's phase randomly so multiple items don't bob in sync.")]
    [SerializeField] private bool randomizePhase = true;

    [Tooltip("Use unscaled time so it keeps bobbing when Time.timeScale = 0 (e.g. paused).")]
    [SerializeField] private bool useUnscaledTime = false;

    private RectTransform rect;
    private Vector2 startPos;
    private float phase;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        // Capture the resting position each time it's enabled,
        // so it bobs around wherever it was placed.
        startPos = rect.anchoredPosition;
        phase = randomizePhase ? Random.value * Mathf.PI * 2f : 0f;
    }

    private void OnDisable()
    {
        // Snap back to rest so it doesn't get stuck mid-bob.
        rect.anchoredPosition = startPos;
    }

    private void Update()
    {
        float t = useUnscaledTime ? Time.unscaledTime : Time.time;
        float offset = Mathf.Sin(t * frequency * Mathf.PI * 2f + phase) * amplitude;
        rect.anchoredPosition = startPos + new Vector2(0f, offset);
    }
}