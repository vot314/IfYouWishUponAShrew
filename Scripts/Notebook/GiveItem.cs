using UnityEngine;

public class GiveItem : MonoBehaviour
{
    [SerializeField] private InventoryItem item;

    public void Give() => InventoryManager.Instance.AddItem(item);
    public void Take() => InventoryManager.Instance.RemoveItem(item);
}