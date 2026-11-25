using UnityEngine;
using UnityEngine.SceneManagement;

public class level_select : Monobehaviour
{
    //Levels need to be seperate scenes for this to work
    //Otherwise I just fucked myself
    //I will need scene names of the different levels
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
