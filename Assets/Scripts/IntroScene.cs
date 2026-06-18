using UnityEngine;

using UnityEngine;

public class IntroScene : MonoBehaviour
{
    [SerializeField] private string firstScene;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            FadeManager.Instance.FadeToScene(firstScene);
        }
    }
}
