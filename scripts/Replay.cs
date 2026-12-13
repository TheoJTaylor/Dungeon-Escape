using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Replay : MonoBehaviour
{
    public Button Replay_button; // I have used this to create a replay button so that the player can replay the game.
    public Button Next_level_button; // I have used this to create a next level button so that the player can go to the next level when the player clicks the button.
    public Button Restart_button; // I have used this to create a restart button so that the player can restart the game when the player clicks the button.
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Replay_button.gameObject.SetActive(false); // I have used this to disable the replay button at the start of the game.
        Replay_button.onClick.AddListener(replay); // I have used this to add a listener to the replay button so that the replay function is called when the button is clicked.
        Next_level_button.gameObject.SetActive(false); // I have used this to disable the next level button at the start of the game.
        Next_level_button.onClick.AddListener(next); // I have used this to add a listener to the next level button so that the replay function is called when the button is clicked.
        Restart_button.gameObject.SetActive(false); // I have used this to disable the restart button at the start of the game.
        Restart_button.onClick.AddListener(restart); // I have used this to add a listener to the restart button so that the replay function is called when the button is clicked.
    }

    // Update is called once per frame
    void Update()
    {
  
    }
    public void enable_replay()
    {
       Replay_button.gameObject.SetActive(true); // I have used this to enable the replay button when the player dies. 
    }
    public void replay()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // I have used this to reload the current scene when the player clicks the replay button.
    }
    public void enable_Next_level()
    {
        Next_level_button.gameObject.SetActive(true); // I have used this to enable the next level button when the player dies. 
    }
    public void next()
    {
        SceneManager.LoadScene("level2"); // I have used this to load the next scene when the player clicks the next level button.
    }
    public void enable_restart()
    {
        Restart_button.gameObject.SetActive(true); // I have used this to enable the restart button when the player dies. 
    }
    public void restart()
    {
        SceneManager.LoadScene("level1"); // I have used this to load the first scene when the player clicks the restart button.
    }
}
