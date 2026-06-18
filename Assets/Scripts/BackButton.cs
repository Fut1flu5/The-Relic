using UnityEngine;

public class BackButton : MonoBehaviour
{
    [SerializeField] private string previousScene;

    public void GoBack()
    {
        FadeManager.Instance.FadeToScene(previousScene);
    }
}
