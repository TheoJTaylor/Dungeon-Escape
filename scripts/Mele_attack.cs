using UnityEngine;
using TMPro;
public class Mele_attack : MonoBehaviour
{
    public Transform player;
    public float attack_range = 2.0f; // I have stored this as a public variable so i can change it in the inspector.
    
    public GameObject gameOverCanvas; // I have used the gameOverCanvas so that i can display the game over screen easily.
    private playerMovement playermovement; // I have used this to access the playerMovement script. This is important because i can use the PlayerDies function in the playerMovement script.
    private pickup Pickup; // I have used this to access the pickup script. This allows me to disable the gemCountText in the pickup script.
    public GameObject gem4; // I have used this to store the gem game object.
    public bool onplate = false; // I have used this to check if the enemy is on the plate.
    private bool playerdead = false; // I have used this to store whether the player has died or not in order to control animations.
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created.
    void Start()
    {
       gameOverCanvas.SetActive(false); // I have set the gameOverCanvas to false so that it is not displayed at the start of the game.
       playermovement = player.GetComponent<playerMovement>(); // I have used this to access the playerMovement script.
       Pickup = player.GetComponent<pickup>(); // I have used this to access the pickup script.
       
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(transform.position, player.position) <= attack_range)
        {
            PlayerDies();
        } // I have used this to check if the player is within the attack range of the enemy. If the player is within the attack range, the PlayerDies function is called.
    }
    void OnTriggerEnter(Collider other)
    {
          if (other.CompareTag("plate")) 
        {
            onplate = true; // I have used this to say the enemy is on the plate.
            gem4.SetActive(true); // I have used this to enable the gem4 object when the player is on the plate.
        }
        else
        {
            onplate = false; // I have used this to say the enemy is not on the plate.
            gem4.SetActive(false); // I have used this to disable the gem4 object when the player is not on the plate.
        }

    }
    void PlayerDies()
    {
        
        Debug.Log("Game Over!"); // I have used this to display a message in the console when the player dies.
        gameOverCanvas.SetActive(true); // I have used this to display the gameOverCanvas when the player dies.
        playermovement.PlayerDies(); // I have used this to call the PlayerDies function in the playerMovement script. This allows me to stop certain parts of the playerMovement script.I did this because i had a bug where some parts of the script were not running because they were in the playerMovement script. I fixed this by calling the PlayerDies function in the playerMovement script.
        playerdead = true; // I have used this to state that the player has died and play the animation.
        if (Pickup != null && Pickup.gemCountText != null)
        {
            Pickup.gemCountText.enabled = false;
        } // I have used this to disable the gemCountText in the pickup script when the player dies.
    }
}
