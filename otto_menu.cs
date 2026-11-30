using UnityEngine;
using UnityEngine.SceneManagement;

public class otto_menu : MonoBehaviour
{
    //Start
    //Bring to story screen
    //Next button leads to level select
    [SerializeField] private GameObject storyScreen1;
    [SerializeField] private GameObject storyScreen2;

    void Start()
    {
        storyScreen1.SetActive(false);
        storyScreen2.SetActive(false);

    }

    public void StartGame()
    {
        storyScreen1.SetActive(true);
        storyScreen2.SetActive(false);
    }

    public void NextScene()
    {
        storyScreen1.SetActive(false);
        storyScreen2.SetActive(true);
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
