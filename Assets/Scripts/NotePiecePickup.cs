using UnityEngine;

public class NotePiecePickup : MonoBehaviour
{
    [SerializeField] private InventoryItem pieceItem;
    [SerializeField] private InventoryItem otherPieceItem;
    [SerializeField] private InventoryItem completeNoteItem;

    private void Start()
    {
        if (InventoryManager.Instance.HasItem(pieceItem) || InventoryManager.Instance.HasItem(completeNoteItem))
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
        InventoryManager.Instance.AddItem(pieceItem);

        if (InventoryManager.Instance.HasItem(otherPieceItem))
        {
            InventoryManager.Instance.AddItem(completeNoteItem);
            MessageManager.Instance.ShowMessage("Has unido los dos fragmentos de la nota.");
        }
        else
        {
            MessageManager.Instance.ShowMessage("Has encontrado un fragmento de una nota.");
        }

        CursorManager.Instance.SetDefaultCursor();
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (CursorManager.Instance != null)
            CursorManager.Instance.SetDefaultCursor();
    }
}
