using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject connectMenu;

    private void Start()
    {
        mainMenu.SetActive(true);
        connectMenu.SetActive(false);
    }

    public void Play()
    {
        mainMenu.SetActive(false);
        connectMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
