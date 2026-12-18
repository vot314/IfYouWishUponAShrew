using UnityEngine;

/// <summary>
/// Pixel-art idle bob: the NPC snaps up by a whole number of sprite pixels, holds,
/// then snaps back down, like a two-frame idle animation. No smooth floating.
///
/// The step size is worked out from the sprite's Pixels Per Unit and the object's
/// scale, so one step is always exactly one of the sprite's own pixels.
///
/// The bob is applied on top of wherever the NPC currently is, so it works with
/// scripts that move the NPC (e.g. NpcSlideMove): if something else moves the
/// transform, that new spot becomes the bob's resting position.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public class NpcBob : MonoBehaviour
{
    [Tooltip("How many sprite pixels the NPC jumps up by.")]
    [SerializeField, Min(1)] private int pixels = 1;

    [Tooltip("Seconds spent on each frame (down, then up).")]
    [SerializeField, Min(0.05f)] private float frameTime = 0.5f;

    [Tooltip("Give each NPC a random start so they don't all hop in sync.")]
    [SerializeField] private bool randomizeStart = true;

    private SpriteRenderer spriteRenderer;
    private Vector3 basePosition;
    private Vector3 lastWrittenPosition;
    private float timeOffset;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        basePosition = transform.position;
        lastWrittenPosition = basePosition;
        timeOffset = randomizeStart ? Random.value * frameTime * 2f : 0f;
    }

    private void OnDisable()
    {
        // Put the NPC back on its resting spot, unless something else moved it.
        if (transform.position == lastWrittenPosition)
            transform.position = basePosition;
    }

    private void LateUpdate()
    {
        Vector3 current = transform.position;

        // Another script moved the NPC since our last frame: follow it.
        if (current != lastWrittenPosition)
            basePosition = current;

        bool up = Mathf.FloorToInt((Time.time + timeOffset) / frameTime) % 2 == 1;
        Vector3 target = up ? basePosition + Vector3.up * (PixelSize() * pixels) : basePosition;

        transform.position = target;
        lastWrittenPosition = target;
    }

    /// <summary>World-space height of one of this sprite's pixels.</summary>
    private float PixelSize()
    {
        Sprite sprite = spriteRenderer != null ? spriteRenderer.sprite : null;
        float ppu = sprite != null ? sprite.pixelsPerUnit : 100f;
        return Mathf.Abs(transform.lossyScale.y) / ppu;
    }
}
