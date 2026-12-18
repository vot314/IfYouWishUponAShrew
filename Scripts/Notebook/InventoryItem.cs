using UnityEngine;

[CreateAssetMenu(fileName = "InventoryItem", menuName = "Game/Inventory Item")]
public class InventoryItem : ScriptableObject
{
    public Sprite icon;
    public string itemName;
    [TextArea(2, 6)] public string description;
}