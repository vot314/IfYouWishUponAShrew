using UnityEngine;

/// <summary>Loops a SpriteRenderer through a few frames at a fixed rate (foam, wings...).</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFlipbook : MonoBehaviour
{
    public Sprite[] frames;
    [Min(0.01f)] public float frameTime = 0.4f;
    [Tooltip("Start on a random frame so copies don't animate in sync.")]
    public bool randomStart = true;

    private SpriteRenderer sr;
    private float offset;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        offset = randomStart ? Random.value * frameTime * 8f : 0f;
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0) return;
        int i = (int)((Time.time + offset) / frameTime) % frames.Length;
        sr.sprite = frames[i];
    }
}
