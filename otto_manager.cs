using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class otto_manager : Monobehaviour 
{

    //Controls his death 
    //the game over and win stuff
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private GameObject gameWinScreen;
    
    void Start()
    {
        gameOverScreen.SetActive(false);
        gameWinScreen.SetActive(false);
    }

    public void TriggerGameOver()
    {
        gameOverScreen.SetActive(true);

        Time.timeScale = 0f;
    }

    public void TriggerGameWin()
    {
        gameWinScreen.SetActive(true);

        Time.timeScale = 0f;

    private void Update()
    {
        // Reload scene if the player presses the R key.
        //Keyboard.current.rKey.wasPressedThisFrame returns a boolean, a true or false value.
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            //reload the current scene, effectively giving the player another chance to play.
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
   
    //Triggers his death (at least should idk)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Damage")
        {
            Object.FindAnyObjectByType<otto_manager>().TriggerGameOver();
        }
    }

        private void //(win condition here)
    {
        if (collision.gameObject.tag == "player")
        {
            Object.FindAnyObjectByType<game_manager>().TriggerGameWin();
        }
    }

    //to load next level
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

}
