using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public const int MaxItems = 6;

    private readonly List<InventoryItem> items = new List<InventoryItem>();
    public IReadOnlyList<InventoryItem> Items => items;

    public event System.Action OnInventoryChanged;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddItem(InventoryItem item)
    {
        if (item == null || items.Contains(item)) return; // no duplicates
        if (items.Count >= MaxItems)
        {
            Debug.LogWarning("Inventory full, couldn't add " + item.itemName);
            return;
        }
        items.Add(item);
        OnInventoryChanged?.Invoke();
    }

    public void RemoveItem(InventoryItem item)
    {
        // List.Remove shifts later items forward, so there are never gaps
        if (items.Remove(item))
            OnInventoryChanged?.Invoke();
    }

    public bool HasItem(InventoryItem item) => items.Contains(item);

    public void Clear()
    {
        items.Clear();
        OnInventoryChanged?.Invoke();
    }
}