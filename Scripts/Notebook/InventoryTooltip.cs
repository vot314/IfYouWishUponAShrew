using UnityEngine;
using TMPro;

[RequireComponent(typeof(CanvasGroup))]
public class InventoryTooltip : MonoBehaviour
{
    public static InventoryTooltip Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private float titleGap = 4f;
    [SerializeField] private Vector2 offset = new Vector2(16f, -16f);
    [SerializeField] private float maxTextWidth = 250f;
    [SerializeField] private float padding = 10f;

    private RectTransform rect;
    private CanvasGroup group;
    private bool visible;

    void Awake()
    {
        Instance = this;
        rect = (RectTransform)transform;
        group = GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;

        rect.pivot = new Vector2(0f, 1f);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);

        foreach (TextMeshProUGUI t in new[] { titleText, bodyText })
        {
            t.margin = Vector4.zero;
            t.alignment = TextAlignmentOptions.TopLeft;
            t.textWrappingMode = TextWrappingModes.Normal; // replaces enableWordWrapping
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
        }

        Hide();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Show(InventoryItem item)
    {
        titleText.text = item.itemName;
        bodyText.text = item.description;

        float innerW = maxTextWidth - padding * 2f;
        Vector2 t = titleText.GetPreferredValues(item.itemName, innerW, 0f);
        Vector2 b = bodyText.GetPreferredValues(item.description, innerW, 0f);

        SetTop(titleText.rectTransform, padding, t.y);
        SetTop(bodyText.rectTransform, padding + t.y + titleGap, b.y);

        float width = Mathf.Min(Mathf.Max(t.x, b.x), innerW) + padding * 2f + 1f;
        float height = padding * 2f + t.y + titleGap + b.y;
        rect.sizeDelta = new Vector2(width, height);

        visible = true;
        group.alpha = 1f;
        Follow();
    }

    // top-stretch rect placed 'top' pixels below the panel's top edge
    void SetTop(RectTransform rt, float top, float height)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(padding, -(top + height));
        rt.offsetMax = new Vector2(-padding, -top);
    }

    public void Hide()
    {
        visible = false;
        group.alpha = 0f;
    }

    void Update()
    {
        if (visible) Follow();
    }

    void Follow()
    {
        Vector2 pos = (Vector2)Input.mousePosition + offset;
        Vector2 size = rect.rect.size * rect.lossyScale;

        pos.x = Mathf.Min(pos.x, Screen.width - size.x);
        pos.y = Mathf.Max(pos.y, size.y);

        rect.position = pos;
    }
}