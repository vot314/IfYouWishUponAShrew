using UnityEngine;

public static class PlayerControl
{
    private static int lockCount = 0;

    public static bool InputEnabled => lockCount == 0;

    public static void Lock() => lockCount++;
    public static void Unlock() => lockCount = Mathf.Max(0, lockCount - 1);
    public static void Reset() => lockCount = 0;
}

public class PlayerMovement2D : MonoBehaviour
{
    /// <summary>The sprites used for one facing direction.</summary>
    [System.Serializable]
    public class DirectionVisuals
    {
        [Tooltip("Shown when standing still (or when movement is locked) while facing this way.")]
        public Sprite idle;

        [Tooltip("Frames of the walk cycle, played in order and looped while moving this way.")]
        public Sprite[] walkFrames;
    }

    public float moveSpeed = 5f;

    [Header("Animation")]
    [Tooltip("Leave empty to use the SpriteRenderer on this object.")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float walkFramesPerSecond = 8f;

    [SerializeField] private DirectionVisuals up;
    [SerializeField] private DirectionVisuals down;
    [SerializeField] private DirectionVisuals left;
    [SerializeField] private DirectionVisuals right;

    private Rigidbody2D rb;
    private Vector2 movement;

    private DirectionVisuals facing;   // the direction the player last moved in (starts facing down)
    private float walkTimer;
    private bool wasWalking;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        facing = down;
        ShowIdle();
    }

    void Update()
    {
        // Raw input, or nothing at all while movement is locked
        Vector2 input = PlayerControl.InputEnabled
            ? new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"))
            : Vector2.zero;

        movement = input.normalized;

        UpdateAnimation(input);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * moveSpeed;
    }

    private void UpdateAnimation(Vector2 input)
    {
        bool walking = input != Vector2.zero;

        if (!walking)
        {
            wasWalking = false;
            ShowIdle();
            return;
        }

        // Up/down wins over left/right when two adjacent directions are held
        DirectionVisuals direction;
        if (input.y > 0f) direction = up;
        else if (input.y < 0f) direction = down;
        else if (input.x > 0f) direction = right;
        else direction = left;

        // Restart the walk cycle when starting to walk or turning
        if (!wasWalking || direction != facing)
            walkTimer = 0f;

        facing = direction;
        wasWalking = true;

        Sprite[] frames = facing.walkFrames;
        if (frames == null || frames.Length == 0)
        {
            ShowIdle(); // no walk frames assigned for this direction
            return;
        }

        walkTimer += Time.deltaTime;
        int frame = (int)(walkTimer * walkFramesPerSecond) % frames.Length;
        SetSprite(frames[frame]);
    }

    private void ShowIdle()
    {
        if (facing != null) SetSprite(facing.idle);
    }

    private void SetSprite(Sprite sprite)
    {
        if (spriteRenderer != null && sprite != null)
            spriteRenderer.sprite = sprite;
    }
}