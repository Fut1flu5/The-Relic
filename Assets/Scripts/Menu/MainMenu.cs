using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string firstScene;
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject optionsPanel;

    public void OpenOptions()
    {
        mainPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }   

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void PlayGame()
    {
        FadeManager.Instance.FadeToScene(firstScene);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
