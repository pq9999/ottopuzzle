using UnityEngine;
using UnityEngine.SceneManagement;

public class otto_menu: Monobehaviour
{
    //Start
    //Bring to story screen
    //Next button leads to level select
    [SerializeField] private GameObject storyScreen;
    void Start()
    {
        storyScreen.SetActive(false);
    }

    public void StartGame()
    {
        storyScreen.SetActive(true);
    }

    //This one to actually load the level select
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    //Quit
    public void QuitGame()
    {
        Application.Quit();
    }
}
