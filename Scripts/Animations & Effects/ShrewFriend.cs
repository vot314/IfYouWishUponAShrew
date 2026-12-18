using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// A named shrew the player can click to say hi: it hops, squeaks and shows its name tag.
/// Works on a UI Image (needs an EventSystem) or on a world sprite (needs a Collider2D).
/// </summary>
public class ShrewFriend : MonoBehaviour, IPointerClickHandler
{
    public string shrewName = "Pip";
    [SerializeField] private GameObject nameTag;        // shown after the first click (or always, if showTagFromStart)
    [SerializeField] private bool showTagFromStart = false;
    [SerializeField] private float hopHeight = 0.25f;    // world units (sprites) or pixels x 100 (UI)

    public bool Met { get; private set; }
    public event System.Action<ShrewFriend> OnMet;

    private bool hopping;

    private void Start()
    {
        if (nameTag != null) nameTag.SetActive(showTagFromStart);
    }

    // Keep the name tag readable when the shrew is mirrored (turning around flips its scale).
    private void LateUpdate()
    {
        if (nameTag == null) return;
        Vector3 s = nameTag.transform.localScale;
        float want = Mathf.Abs(s.x) * (transform.lossyScale.x < 0f ? -1f : 1f);
        if (!Mathf.Approximately(s.x, want)) nameTag.transform.localScale = new Vector3(want, s.y, s.z);
    }

    public void OnPointerClick(PointerEventData eventData) => SayHi();

    private void OnMouseDown()
    {
        if (GetComponent<RectTransform>() == null) SayHi();
    }

    public void SayHi()
    {
        Sfx.Play("rat_squeak", 0.6f, 1.6f, 0.15f);
        if (!hopping) StartCoroutine(Hop());
        if (nameTag != null) nameTag.SetActive(true);
        if (!Met)
        {
            Met = true;
            OnMet?.Invoke(this);
        }
    }

    private IEnumerator Hop()
    {
        hopping = true;
        bool ui = GetComponent<RectTransform>() != null;
        float h = ui ? hopHeight * 100f : hopHeight;
        Vector3 start = transform.localPosition;
        for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
        {
            float y = Mathf.Sin(t / 0.3f * Mathf.PI) * h;
            transform.localPosition = start + new Vector3(0f, y, 0f);
            yield return null;
        }
        transform.localPosition = start;
        hopping = false;
    }
}
