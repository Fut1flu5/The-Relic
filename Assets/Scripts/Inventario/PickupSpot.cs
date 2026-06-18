using UnityEngine;

public class PickupSpot : MonoBehaviour
{
    [SerializeField] private InventoryItem item;

    private void Start()
    {
        if (InventoryManager.Instance.HasItem(item))
            gameObject.SetActive(false);
    }

    private void OnMouseEnter()
    {
        CursorManager.Instance.SetPickupCursor();
    }

    private void OnMouseExit()
    {
        CursorManager.Instance.SetDefaultCursor();
    }

    private void OnMouseDown()
    {
        InventoryManager.Instance.AddItem(item);
        CursorManager.Instance.SetDefaultCursor();
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (CursorManager.Instance != null)
            CursorManager.Instance.SetDefaultCursor();
    }
}