using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Image slotPrefab;
    [SerializeField] private Transform slotContainer;

    private void Start()
    {
        InventoryManager.Instance.RegisterUI(this);
    }

    public void AddItem(InventoryItem item)
    {
        Image slot = Instantiate(slotPrefab, slotContainer);
        slot.sprite = item.icon;
        slot.preserveAspect = true;
    }

    public void Refresh(List<InventoryItem> items)
    {
        foreach (Transform child in slotContainer)
            Destroy(child.gameObject);

        foreach (InventoryItem item in items)
            AddItem(item);
    }
}