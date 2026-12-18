using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private InventorySlotUI[] slots; // the six slots, in order

    void OnEnable()
    {
        if (InventoryManager.Instance == null) return;
        InventoryManager.Instance.OnInventoryChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= Refresh;

        if (InventoryTooltip.Instance != null)
            InventoryTooltip.Instance.Hide();
    }

    void Refresh()
    {
        var items = InventoryManager.Instance.Items;
        for (int i = 0; i < slots.Length; i++)
            slots[i].SetItem(i < items.Count ? items[i] : null);
    }
}