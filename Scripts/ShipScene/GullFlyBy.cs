using System.Collections;
using UnityEngine;

/// <summary>
/// Every so often a seagull flaps across the camera's view, with its shadow
/// gliding over the deck below it. Wing flapping is handled by a SpriteFlipbook
/// on the gull; the shadow is a child object.
/// </summary>
public class GullFlyBy : MonoBehaviour
{
    [SerializeField] private Vector2 waitBetween = new Vector2(8f, 18f);
    [SerializeField] private Vector2 speed = new Vector2(2.5f, 3.5f);
    [SerializeField] private Transform shadow;
    [SerializeField] private Vector2 shadowOffset = new Vector2(-0.4f, -1.6f);
    [SerializeField] private float pixelsPerUnit = 16f;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        SetVisible(false);
    }

    private void OnEnable() => StartCoroutine(Loop());

    private IEnumerator Loop()
    {
        yield return new WaitForSeconds(Random.Range(2f, 5f));
        while (true)
        {
            yield return Fly();
            yield return new WaitForSeconds(Random.Range(waitBetween.x, waitBetween.y));
        }
    }

    private IEnumerator Fly()
    {
        Camera cam = Camera.main;
        if (cam == null) yield break;

        float h = cam.orthographicSize, w = h * cam.aspect;
        Vector3 c = cam.transform.position;
        bool leftToRight = Random.value < 0.5f;
        float y0 = c.y + Random.Range(-h * 0.4f, h * 0.7f);
        float y1 = y0 + Random.Range(-1.5f, 1.5f);
        float x0 = c.x + (leftToRight ? -w - 1.5f : w + 1.5f);
        float x1 = c.x + (leftToRight ? w + 1.5f : -w - 1.5f);
        float v = Random.Range(speed.x, speed.y);
        float duration = Mathf.Abs(x1 - x0) / v;

        sr.flipX = !leftToRight;
        SetVisible(true);
        if (Random.value < 0.7f)
            Sfx.Play(Random.value < 0.5f ? "gull_1" : "gull_2", 0.35f, 1f, 0.1f);
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            Vector3 p = new Vector3(Mathf.Lerp(x0, x1, k), Mathf.Lerp(y0, y1, k) + Mathf.Sin(k * 9f) * 0.15f, 0f);
            transform.position = Snap(p);
            if (shadow != null) shadow.position = Snap(p + (Vector3)shadowOffset);
            yield return null;
        }
        SetVisible(false);
    }

    private Vector3 Snap(Vector3 p) =>
        new Vector3(Mathf.Round(p.x * pixelsPerUnit) / pixelsPerUnit, Mathf.Round(p.y * pixelsPerUnit) / pixelsPerUnit, p.z);

    private void SetVisible(bool on)
    {
        if (sr != null) sr.enabled = on;
        if (shadow != null) shadow.gameObject.SetActive(on);
    }
}
