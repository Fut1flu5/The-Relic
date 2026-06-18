using UnityEngine;
using UnityEngine.SceneManagement;

public class Spot : MonoBehaviour
{
    [SerializeField] private string targetScene;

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
        CursorManager.Instance.SetDefaultCursor();
        FadeManager.Instance.FadeToScene(targetScene);
    }

    private void OnDisable()
    {
        if (CursorManager.Instance != null)
            CursorManager.Instance.SetDefaultCursor();
    }
}


