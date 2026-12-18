using System.Collections;
using UnityEngine;

/// <summary>
/// Slides this object's local position from a start point to an end point over a
/// fixed duration using smooth ease-in/ease-out, mirroring the eased motion of the
/// player's intro Timeline.
///
/// The slide triggers automatically when the given dialogue reaches the given line
/// (so the NPC moves the moment its line appears). It can also be fired manually
/// via Move() from a UnityEvent if preferred.
/// </summary>
public class NpcSlideMove : MonoBehaviour
{
    [Header("Movement (local space)")]
    [SerializeField] private Vector2 startLocalPosition;
    [SerializeField] private Vector2 endLocalPosition;
    [Tooltip("Seconds the slide takes.")]
    [SerializeField] private float duration = 1.5f;

    [Header("Trigger")]
    [Tooltip("Move when this dialogue reaches the line below. Leave empty to only use Move().")]
    [SerializeField] private DialogueData triggerDialogue;
    [Tooltip("Zero-based line index within the dialogue that triggers the slide.")]
    [SerializeField] private int triggerLineIndex;

    private bool moving;
    private bool hasMoved;

    private void OnEnable()
    {
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.OnLineChanged += HandleLineChanged;
    }

    private void OnDisable()
    {
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.OnLineChanged -= HandleLineChanged;
    }

    private void HandleLineChanged(string speaker, string text)
    {
        if (triggerDialogue == null) return;
        var dm = DialogueManager.Instance;
        if (dm == null) return;

        if (dm.CurrentDialogue == triggerDialogue && dm.CurrentLineIndex == triggerLineIndex)
            Move();
    }

    public void Move()
    {
        if (moving || hasMoved) return;
        hasMoved = true;
        StartCoroutine(SlideRoutine());
    }

    private IEnumerator SlideRoutine()
    {
        moving = true;

        float z = transform.localPosition.z;
        Vector3 start = new Vector3(startLocalPosition.x, startLocalPosition.y, z);
        Vector3 end = new Vector3(endLocalPosition.x, endLocalPosition.y, z);
        transform.localPosition = start;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            // Smoothstep ease-in/ease-out, like the Timeline's eased keys.
            float eased = k * k * (3f - 2f * k);
            transform.localPosition = Vector3.Lerp(start, end, eased);
            yield return null;
        }

        transform.localPosition = end;
        moving = false;
    }
}
