using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    private readonly List<InventoryItem> items = new();
    private InventoryUI inventoryUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RegisterUI(InventoryUI ui)
    {
        inventoryUI = ui;
        inventoryUI.Refresh(items);
    }

    public void AddItem(InventoryItem item)
    {
        if (item == null || items.Contains(item))
            return;

        items.Add(item);
        inventoryUI?.AddItem(item);

        Debug.Log("Objeto añadido: " + item.itemName);
    }

    public bool HasItem(InventoryItem item)
    {
        return item != null && items.Contains(item);
    }
}