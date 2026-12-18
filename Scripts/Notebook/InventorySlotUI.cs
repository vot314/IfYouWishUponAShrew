using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image icon; // child image showing the item
    [SerializeField] private float iconPadding = 8f;

    private InventoryItem item;
    private bool hovered;

    void Awake()
    {
        RectTransform r = icon.rectTransform;
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.pivot = new Vector2(0.5f, 0.5f);
        r.offsetMin = new Vector2(iconPadding, iconPadding);   // left, bottom
        r.offsetMax = new Vector2(-iconPadding, -iconPadding); // right, top
        r.localScale = Vector3.one;

        icon.type = Image.Type.Simple;
        icon.preserveAspect = true;
        icon.raycastTarget = false;
    }

    public void SetItem(InventoryItem newItem)
    {
        item = newItem;
        icon.enabled = item != null;
        if (item != null) icon.sprite = item.icon;

        // an item added/removed while hovering should update or hide the tooltip
        if (hovered) UpdateTooltip();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovered = true;
        UpdateTooltip();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovered = false;
        if (InventoryTooltip.Instance != null) InventoryTooltip.Instance.Hide();
    }

    void UpdateTooltip()
    {
        if (InventoryTooltip.Instance == null) return;

        if (item != null) InventoryTooltip.Instance.Show(item);
        else InventoryTooltip.Instance.Hide();
    }

    void OnDisable()
    {
        hovered = false; // closing the notebook while hovering must not leave a stale state
    }
}