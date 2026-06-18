using UnityEngine;

public class RequiredItemSpot : MonoBehaviour
{
    [SerializeField] private InventoryItem requiredItem;
    [SerializeField] private string targetScene;
    [SerializeField] private string lockedMessage = "Necesito una llave.";

    private void OnMouseEnter()
    {
        CursorManager.Instance.SetInteractCursor();
    }

    private void OnMouseExit()
    {
        CursorManager.Instance.SetDefaultCursor();
    }

    private void OnMouseDown()
    {
        if (InventoryManager.Instance.HasItem(requiredItem))
        {
            CursorManager.Instance.SetDefaultCursor();
            FadeManager.Instance.FadeToScene(targetScene);
            return;
        }
        MessageManager.Instance.ShowMessage(lockedMessage);
    }

    private void OnDisable()
    {
        if (CursorManager.Instance != null)
            CursorManager.Instance.SetDefaultCursor();
    }
}
