using System.Collections;
using UnityEngine;

/// <summary>
/// Pixel-art idle life for small critters (rats, shrews...).
///
/// Every movement snaps to the sprite's own pixel grid, so it reads like hand-made
/// sprite frames rather than smooth tweening. Each critter mixes small behaviours
/// at random: breathing, sniffing, looking around, little hops and the odd short
/// scurry left or right along the ground. Turning around mirrors the sprite
/// (and its tilt, if it was placed rotated).
///
/// Moods:
///  - Ambient:  relaxed, does a bit of everything, may scurry a short way.
///  - Tense:    stays put, quick breathing and sudden lunges (e.g. rats closing in).
///  - Cowering: stays put, trembles in bursts (e.g. cornered shrews).
///  - Swimming: bobs on the water and paddles gently.
///
/// Assumes the sprite art faces right when flipX is off.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public class CritterIdle : MonoBehaviour
{
    public enum Mood { Ambient, Tense, Cowering, Swimming }

    [SerializeField] private Mood mood = Mood.Ambient;

    [Header("Scurrying (Ambient only)")]
    [Tooltip("Lets this critter dash a short way left or right.")]
    [SerializeField] private bool canScurry = true;
    [Tooltip("How far from its starting spot it may scurry, in world units.")]
    [SerializeField, Min(0f)] private float scurryRange = 0.8f;
    [Tooltip("Scurry speed, in world units per second.")]
    [SerializeField, Min(0.1f)] private float scurrySpeed = 3f;

    [Header("Breathing")]
    [Tooltip("Seconds per breath half (in, then out). Tense and cowering critters breathe faster.")]
    [SerializeField, Min(0.1f)] private float breathTime = 0.7f;

    private SpriteRenderer sr;
    private Vector3 homePosition;
    private Vector3 baseScale;
    private bool baseFlip;
    private float baseAngle;
    private bool mirrored;      // turned around relative to how it was placed

    // Current pose, in sprite pixels (applied every frame in LateUpdate).
    private float along;        // world units left/right of home (snapped when applied)
    private int nudgeX;         // pixels along local right (forward if facing right)
    private int nudgeY;         // pixels along local up (hops)
    private int worldBobY;      // pixels along world up (swimming)
    private bool breathIn;      // squashed by one pixel

    private Coroutine brain;
    private float nextBreathFlip;

    // Lets other scripts (cutscenes, NPC movers) move the critter: any move we didn't
    // make ourselves shifts its home spot instead of being undone.
    private Vector3 lastWrittenPosition;
    private bool hasWritten;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        homePosition = transform.position;
        baseScale = transform.localScale;
        baseFlip = sr.flipX;
        baseAngle = transform.localEulerAngles.z;
    }

    private void OnEnable()
    {
        nextBreathFlip = Time.time + Random.Range(0f, breathTime);
        brain = StartCoroutine(Brain());
    }

    private void OnDisable()
    {
        if (brain != null) StopCoroutine(brain);
        // Leave the critter exactly as it was placed in the scene.
        along = 0f; nudgeX = nudgeY = worldBobY = 0; breathIn = false;
        transform.position = homePosition;
        transform.localScale = baseScale;
        SetMirrored(false);
        hasWritten = false;
    }

    // ---------------- Pose ----------------

    private float PixelX => Mathf.Abs(transform.lossyScale.x) / Ppu;
    private float PixelY => Mathf.Abs(transform.lossyScale.y) / Ppu;
    private float Ppu => sr.sprite != null ? sr.sprite.pixelsPerUnit : 100f;
    private int Facing => sr.flipX ? -1 : 1; // +1 = facing local right

    private void LateUpdate()
    {
        if (sr.sprite == null) return;

        if (hasWritten && transform.position != lastWrittenPosition)
            homePosition += transform.position - lastWrittenPosition;

        float breathHalf = mood == Mood.Ambient || mood == Mood.Swimming ? breathTime
                         : breathTime * 0.45f;
        if (Time.time >= nextBreathFlip)
        {
            breathIn = !breathIn;
            nextBreathFlip = Time.time + breathHalf * Random.Range(0.85f, 1.15f);
        }

        float px = PixelX, py = PixelY;
        float snappedAlong = Mathf.Round(along / px) * px;

        Vector3 pos = homePosition
                    + Vector3.right * snappedAlong
                    + transform.right * (nudgeX * px * Facing)
                    + transform.up * (nudgeY * py)
                    + Vector3.up * (worldBobY * py);

        // Breathing: squash by exactly one sprite pixel, keeping the feet planted.
        Vector3 scale = baseScale;
        if (breathIn && mood != Mood.Swimming)
        {
            float heightPx = sr.sprite.rect.height;
            scale.y = baseScale.y * (heightPx - 1f) / heightPx;
            pos -= transform.up * (py * 0.5f);
        }

        transform.position = pos;
        transform.localScale = scale;
        lastWrittenPosition = pos;
        hasWritten = true;
    }

    // ---------------- Behaviour ----------------

    private IEnumerator Brain()
    {
        // Stagger so a group never starts in lockstep.
        yield return new WaitForSeconds(Random.Range(0f, 1.2f));

        while (true)
        {
            switch (mood)
            {
                case Mood.Ambient:  yield return AmbientStep();  break;
                case Mood.Tense:    yield return TenseStep();    break;
                case Mood.Cowering: yield return CowerStep();    break;
                case Mood.Swimming: yield return SwimStep();     break;
            }
        }
    }

    private IEnumerator AmbientStep()
    {
        float roll = Random.value;
        if (roll < 0.30f)       yield return new WaitForSeconds(Random.Range(1.2f, 3.5f)); // just breathe
        else if (roll < 0.55f)  yield return Sniff(Random.Range(2, 5));
        else if (roll < 0.70f)  yield return LookAround();
        else if (roll < 0.80f)  yield return Hop(2);
        else if (canScurry && scurryRange > 0f) yield return Scurry();
        else                    yield return Sniff(2);

        yield return new WaitForSeconds(Random.Range(0.3f, 1.2f));
    }

    private IEnumerator TenseStep()
    {
        float roll = Random.value;
        if (roll < 0.45f)       yield return new WaitForSeconds(Random.Range(0.6f, 1.8f));
        else if (roll < 0.75f)  yield return Lunge();
        else                    yield return Sniff(Random.Range(3, 6), fast: true);
    }

    private IEnumerator CowerStep()
    {
        yield return Tremble(Random.Range(0.4f, 0.9f));
        yield return new WaitForSeconds(Random.Range(0.4f, 1.4f));
        if (Random.value < 0.25f) yield return LookAround(quick: true);
    }

    private IEnumerator SwimStep()
    {
        // Two-frame bob on the water, with a paddle nudge on the way up.
        worldBobY = 1; nudgeX = 1;
        yield return new WaitForSeconds(0.45f);
        worldBobY = 0; nudgeX = 0;
        yield return new WaitForSeconds(0.45f);
        if (Random.value < 0.15f) yield return LookAround(quick: true);
    }

    // ---------------- Actions ----------------

    private IEnumerator Sniff(int sniffs, bool fast = false)
    {
        float hold = fast ? 0.06f : 0.09f;
        float gap = fast ? 0.07f : 0.12f;
        for (int i = 0; i < sniffs; i++)
        {
            nudgeX = 1;
            yield return new WaitForSeconds(hold);
            nudgeX = 0;
            yield return new WaitForSeconds(gap);
        }
    }

    private IEnumerator LookAround(bool quick = false)
    {
        SetMirrored(!mirrored);
        yield return new WaitForSeconds(quick ? Random.Range(0.25f, 0.5f) : Random.Range(0.6f, 1.6f));
        // Usually turn back; sometimes keep the new heading.
        if (Random.value < 0.6f) SetMirrored(!mirrored);
    }

    private IEnumerator Hop(int height)
    {
        for (int h = 1; h <= height; h++) { nudgeY = h; yield return new WaitForSeconds(0.05f); }
        yield return new WaitForSeconds(0.06f);
        for (int h = height - 1; h >= 0; h--) { nudgeY = h; yield return new WaitForSeconds(0.05f); }
    }

    private IEnumerator Lunge()
    {
        nudgeX = 2;
        yield return new WaitForSeconds(0.08f);
        nudgeX = 1;
        yield return new WaitForSeconds(0.25f);
        nudgeX = 0;
    }

    private IEnumerator Tremble(float duration)
    {
        float end = Time.time + duration;
        int side = 1;
        while (Time.time < end)
        {
            nudgeX = side;
            side = -side;
            yield return new WaitForSeconds(Random.Range(0.04f, 0.07f));
        }
        nudgeX = 0;
    }

    private IEnumerator Scurry()
    {
        // Pick a new spot along the facing axis, at least a little way off.
        float target = along;
        for (int tries = 0; tries < 6 && Mathf.Abs(target - along) < scurryRange * 0.4f; tries++)
            target = Random.Range(-scurryRange, scurryRange);
        if (!StaysOnScreen(target)) yield break;

        // Face the way we're going.
        float dir = Mathf.Sign(target - along);
        float placedFacingX = Mathf.Cos(baseAngle * Mathf.Deg2Rad) * (baseFlip ? -1f : 1f);
        SetMirrored(Mathf.Sign(placedFacingX) != dir);

        // Little pause, then dash with a two-frame step hop.
        yield return Sniff(1, fast: true);
        float stepTimer = 0f;
        while (!Mathf.Approximately(along, target))
        {
            along = Mathf.MoveTowards(along, target, scurrySpeed * Time.deltaTime);
            stepTimer += Time.deltaTime;
            nudgeY = (int)(stepTimer / 0.07f) % 2;
            yield return null;
        }
        nudgeY = 0;
    }

    /// <summary>
    /// Turn the critter around relative to how it was placed. Flips the sprite and
    /// mirrors any tilt, so a rat angled up-right ends up angled up-left.
    /// </summary>
    private void SetMirrored(bool value)
    {
        mirrored = value;
        if (sr != null) sr.flipX = baseFlip ^ value;
        Vector3 e = transform.localEulerAngles;
        e.z = value ? -baseAngle : baseAngle;
        transform.localEulerAngles = e;
    }

    private bool StaysOnScreen(float alongTarget)
    {
        Camera cam = Camera.main;
        if (cam == null || !cam.orthographic) return true;

        Vector3 p = homePosition + Vector3.right * alongTarget;
        Vector3 half = sr.bounds.extents;
        float h = cam.orthographicSize, w = h * cam.aspect;
        Vector3 c = cam.transform.position;
        return p.x - half.x > c.x - w && p.x + half.x < c.x + w
            && p.y - half.y > c.y - h && p.y + half.y < c.y + h;
    }
}
