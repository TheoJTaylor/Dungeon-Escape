using UnityEngine;
using TMPro;
using System.Collections; // I have used this to use the coroutine function.
using UnityEngine.SceneManagement; // I have used this to access the scene manager so that i can load the next level when the player wins the game. I have also used this to get the active scene name so that i can check if the player has won the game.
public class playerMovement : MonoBehaviour
{
    public float speed = 5f; // I have made this a public float so that i can alter it easily in the unity inspector.
    private Rigidbody2D rb; // I have created this variable so i can fix the errors that were happening with movement. Instead of using transform.position i am using rb.position.
    private Vector2 moveVelocity; // This is used to store the players velocity so that the player can move in the direction they are facing.
    private Mele_attack meleAttack; // I have used this variable so that i can accecss the mele attack script.
    private Animator animator; // I have used this variable so that i can access the animator component.
    private bool Alive = true; // This bool was added to check if the player is alive or not.
    private SpriteRenderer spriteRenderer; // I have used this variable so that i can access the sprite renderer component.
    public Sprite gravestone; // I have used this variable so that i can change the sprite when the player dies.
    private pickup Pickup; // I have used this to access the pickup script. This allows me to access the number of gems collected.
    public Collider2D portal; // I have used this to store the portal collider so that i can check if the player has reached the portal.
    private bool hasWon = false; // I have used this to check if the player has won the game.
    private bool isdead = false; // I have used this to check if the player is dead.
    public GameObject winCanvas; // I have used this to display the win screen when the player wins the game.
    private Replay replay; // I have used this to access the replay script.
    private bool onplate = false; // I have used this to check if the player is on the plate.
    private Enemy_movement enemymovement; // I have used this to access the enemy movement script.
    public TextMeshProUGUI instructiontext; // I have used this to display the instructions on the screen.
    public TextMeshProUGUI openingtext; // I have used this to display the opening instructions on the screen.
    public bool Keyused = false; // I have used this to check if the player has used the key.
    public bool helpused = false; // I have used this to check if the player has used the help object.
    public TextMeshProUGUI helptext; // I have used this to display the help text on the screen.
    public GameObject gem4; // I have used this to store the gem game object.
    public GameObject fake_gem4; // I have used this to store the fake gem game object.
    private Timer timer; // I have used this to access the timer script.
    private bool startedmoving = false; // I have used this to say that the player has not started moving.
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // I have used this to get the rigidbody2d component.
        meleAttack = GetComponent<Mele_attack>(); // I have used this to get the mele attack component.
        animator = GetComponent<Animator>(); // I have used this to get the animator component.
        spriteRenderer = GetComponent<SpriteRenderer>(); // I have used this to get the sprite renderer component.
        Pickup = GetComponent<pickup>(); // I have used this to get the pickup component.
        portal.enabled = false; // I have used this to disable the portal collider at the start of the game.
        winCanvas.SetActive(false); // I have set the winCanvas to false so that it is not displayed at the start of the game.
        replay = GetComponent<Replay>(); // I have used this to get the replay component.
        enemymovement = FindObjectOfType<Enemy_movement>(); // I have used this to get the enemy movement component.
        instructiontext.enabled = false; // I have set the instructiontext to false so that it is not displayed at the start of the game.
        openingtext.enabled = true; // I have set the openingtext to true so that it is displayed at the start of the game.
        openingtext.text = "Use the arrow keys or WASD to move. Collect all the gems and reach the portal to win! Avoid the skeleton chasing you and break objects with SPACE."; // I have used this to display the instructions on the screen at the start of the game.
        StartCoroutine(DisplayHelpText()); // I have used this to start the coroutine that displays the help text on the screen.
        timer = FindObjectOfType<Timer>(); // I have used this to get the timer component.
    }

    IEnumerator DisplayHelpText()
    {
        while (true)
        {
            yield return new WaitForSeconds(10f); // I have used this to wait for 2 seconds before disabling the help text.
            helptext.text = "Psst, come over here!"; // I have used this to display the help text on the screen so that the player comes to the helper.
            yield return new WaitForSeconds(2f); // I have used this to wait for 2 seconds before disabling the help text.
            helptext.text = ""; // I have used this to disable the help text on the screen.
        }
    }

    public void Update()
    {
        if (!Alive)
        {
            return;
        } // i have added this if statement to stop the player from moving when they are dead.
        Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")); // I have created this variable so that i can store the players movement.
        
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            move += Vector2.up;
            animator.SetTrigger("Walk");
        } // I have used this if statement to check if the player is pressing the up arrow key or the W key and if they are then the player will move up. The animator will also be triggered to play the walk animation.
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            move += Vector2.down;
            animator.SetTrigger("Walk");
        } // I have used this if statement to check if the player is pressing the down arrow key or the S key and if they are then the player will move down. The animator will also be triggered to play the walk animation.
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            move += Vector2.left;
            animator.SetTrigger("Walk");
            spriteRenderer.flipX = true; // I have used this to flip the sprite when they turn left. This is so that the sprite is facing the correct way and the game looks nicer.
        } // I have used this if statement to check if the player is pressing the left arrow key or the A key and if they are then the player will move left. The animator will also be triggered to play the walk animation.
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            move += Vector2.right;
            animator.SetTrigger("Walk");
            spriteRenderer.flipX = false; // I have used this to stop the sprite from flipping when it turns right. This is so that the sprite is facing the correct way and the game looks nicer.
        } // I have used this if statement to check if the player is pressing the right arrow key or the D key and if they are then the player will move right. The animator will also be triggered to play the walk animation.
        if (move != Vector2.zero)
        {
            moveVelocity = move.normalized * speed; // I have used this to make the player move in the direction they are facing.
            openingtext.enabled = false; // I have used this to disable the opening text when the player starts moving. This is so that the text does not get in the way of the player.
            
        }
        else
        {
            moveVelocity = Vector2.zero;// I have used this if statement to check if the player is not moving and if they are not then the player will stop moving.

        }
        if (Pickup.gemCount == 10)
        {
            portal.enabled = true; // I have used this to enable the portal collider when the player has collected all the gems.
        } // I have used this if statement to check if the player has collected all the gems and if they have then the portal collider will be enabled.
       
       
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveVelocity * Time.fixedDeltaTime); // I have used this to move the player.
    }
    public void PlayerDies()  // I have used this function to make more precise changes to the player when they die.
    {
        // I have used this to check if the player has won the game. If the player has won the game then the player will not die.

        Alive = false; // I have used this to stop the player from moving when they are dead. It links back to previous code.
        isdead = true; // I have used this to check if the player is dead. This is used to stop the death animation from playing when the player is dead.
        moveVelocity = Vector2.zero; // I have used this to stop the player from moving when they are dead.

        animator.SetBool("isIdle", false); // I have used this to stop the player from playing the idle animation when they are dead.
        animator.SetBool("Walk", false); // I have used this to stop the player from walking when they are dead.
        animator.SetTrigger("Death"); // I have used this to play the death animation when the player dies.
        replay.enable_replay(); // I have used this to run the Replay function when the player dies.
        replay.enable_restart();
        enemymovement.enabled = false; // I have used this to disable the enemy movement when the player dies.
        timer.stoptimer(); // I have used this to stop the timer when the player dies.
    
    
    }

    private void OnTriggerEnter2D(Collider2D other) // I have used this to check if the player has collided with another object.
    { 
        Win_condition(other); // I have used this to check if the player has won the game.
        if (other.CompareTag("plate")) 
        {
            onplate = true; // I have used this to say the player is on the plate.
            gem4.SetActive(true); // I have used this to enable the gem4 object when the player is on the plate.
            fake_gem4.SetActive(false); // I have used this to disable the fake gem4 object when the player is on the plate.
        }
        else
        {
            onplate = false; // I have used this to say the player is not on the plate.
            gem4.SetActive(false); // I have used this to disable the gem4 object when the player is not on the plate.
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("door")) // I have used this to check if the player has collided with an unlockable object.
        {
            if (Pickup.haskey) // I have used this to check if the player has the key.
            {
                Rotate(collision.gameObject); // I have used this to destroy the unlockable object when the player has the key.
                instructiontext.enabled = false; // I have used this to disable the instructions on the screen when the player has the key.
            }
            else
            {
                
            }
            if( Keyused) // I have used this to check if the player has used the key.
            {
                instructiontext.enabled = false; // I have used this to disable the instructions on the screen when the player has used the key.
            }
            else
            {
                instructiontext.enabled = true; // I have used this to display the instructions on the screen when the player has not used the key.
                instructiontext.text = "I need a key!"; // I have used this to display the instructions on the screen when the player has not used the key.
            }
        }
        if (collision.collider.CompareTag("chest")) // I have used this to check if the player has collided with an unlockable object.
        {
            if (Pickup.haskey) // I have used this to check if the player has the key.
            {
                Destroy(collision.gameObject); // I have used this to destroy the unlockable object when the player has the key.
                instructiontext.enabled = false; // I have used this to disable the instructions on the screen when the player has the key.
                Keyused = true; // I have used this to set Keyused to true when the player has used the key.
            }
            else
            {
                
            }
        
            if (Keyused) // I have used this to check if the player has used the key.
            {
                instructiontext.enabled = false; // I have used this to disable the instructions on the screen when the player has used the key.
            }
            else
            {
                instructiontext.enabled = true; // I have used this to display the instructions on the screen when the player has not used the key.
                instructiontext.text = "I need a key!"; // I have used this to display the instructions on the screen when the player has not used the key.
            }
            
        }
        if (collision.collider.CompareTag("grave")) // I have used this to check if the player has collided with the grave.
        {
            if (Pickup.hasShovel) // I have used this to check if the player has the shovel and if the player has pressed the space key.
            {
                Destroy(collision.gameObject); // I have used this to destroy the grave when the player has the shovel.
                instructiontext.enabled = false; // I have used this to disable the instructions on the screen when the player has the shovel.
            }
            else
            {
                instructiontext.enabled = true; // I have used this to display the instructions on the screen when the player does not have the shovel.
                instructiontext.text = "I need a shovel!"; // I have used this to display the instructions on the screen when the player does not have the shovel.
            }
            
        }
        if (collision.collider.CompareTag("help")&& helpused == false) // I have used this to check if the player has collided with the help object.
        {
            Pickup.gemCount = Pickup.gemCount +1; // I have used this to increase the gem count when the player collides with the help object.
            helpused = true; // I have used this to set helpused to true when the player collides with the help object.
            helptext.text = "Take this gem!"; // I have used this to display the help text on the screen when the player collides with the help object.
        }
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("door")) // I have used this to check if the player has collided with an unlockable object.
        {
            instructiontext.enabled = false; // I have used this to disable the instructions on the screen when the player is not colliding with the unlockable object.
        }
        if (collision.collider.CompareTag("chest")) // I have used this to check if the player has collided with an unlockable object.
        {
            instructiontext.enabled = false; // I have used this to disable the instructions on the screen when the player is not colliding with the unlockable object.
        }
        if (collision.collider.CompareTag("grave")) // I have used this to check if the player has collided with the grave.
        {
            instructiontext.enabled = false; // I have used this to disable the instructions on the screen when the player is not colliding with the grave.
        }
        if (collision.collider.CompareTag("help")) // I have used this to check if the player has collided with the help object.
        {
            helptext.enabled = false; // I have used this to disable the help text when the player leaves with the help object.
        }
    }
    public void Win_condition(Collider2D other) // I have used this function to check if the player has won the game.
    {
        string ActiveScene = SceneManager.GetActiveScene().name; // I have used this to get the active scene.
        if (Pickup.gemCount == 10 && other.CompareTag("portal")) // I have used this to check if the player has collected all the gems and has reached the portal.
        {
            timer.stoptimer(); // I have used this to stop the timer when the player wins the game.
            if (ActiveScene == "level1")
            {
                Debug.Log("Next Level"); // I have used this to display a message in the console when the player wins.
                moveVelocity = Vector2.zero; // I have used this to stop the player from moving when they win.
                animator.SetBool("isIdle", true); // I have used this to  play the idle animation when the player wins.
                animator.SetBool("Walk", false); // I have used this to stop the player from walking when they win.
                Alive = false; // I have used this to stop the player from moving when they win because simply putting moveVelocity = Vector2.zero; was not enough.
                hasWon = true; // I have used this to state that the player has won the game. This stops the death animation.
                isdead = false; // I have used this to state that the player is not dead. This stops the death animation.
                winCanvas.SetActive(true); // I have used this to display the winCanvas when the player wins the game.
                Pickup.gemCountText.enabled = false; // I have used this to disable the gemCountText when the player wins the game.
                replay.enable_Next_level(); // I have used this to run the Replay function when the player wins the game.
                replay.enable_replay(); // I have used this to run the Replay function when the player wins the game.
                enemymovement.enabled = false; // I have used this to disable the enemy movement when the player wins the game.
            }
        
            else if (ActiveScene == "level2")
            {
                replay.Next_level_button.gameObject.SetActive(false);
                Debug.Log("You Win!"); // I have used this to display a message in the console when the player wins.
                moveVelocity = Vector2.zero; // I have used this to stop the player from moving when they win.
                animator.SetBool("isIdle", true); // I have used this to  play the idle animation when the player wins.
                animator.SetBool("Walk", false); // I have used this to stop the player from walking when they win.
                Alive = false; // I have used this to stop the player from moving when they win because simply putting moveVelocity = Vector2.zero; was not enough.
                hasWon = true; // I have used this to state that the player has won the game. This stops the death animation.
                isdead = false; // I have used this to state that the player is not dead. This stops the death animation.
                winCanvas.SetActive(true); // I have used this to display the winCanvas when the player wins the game.
                Pickup.gemCountText.enabled = false; // I have used this to disable the gemCountText when the player wins the game.
                replay.enable_replay(); // I have used this to run the Replay function when the player wins the game.
                enemymovement.enabled = false; // I have used this to disable the enemy movement when the player wins the game.
                replay.enable_restart(); // I have used this to run the Replay function when the player wins the game.
            }
        }
    }
    public void Rotate(GameObject unlock) // I have used this function to destroy the unlockable object when the player has the key.
    {
        Vector3 cornerpoint = unlock.transform.position + new Vector3(-0.34f, -0.07f, 0); // I have used this to define where I will rotate the object around.
        unlock.transform.RotateAround(cornerpoint, Vector3.forward, 75f); // I have used this to rotate the object 90 degrees around the cornerpoint.
        Pickup.haskey = false; // I have used this to set haskey to false when the player has used the key.
        Keyused = true; // I have used this to set Keyused to true when the player has used the key.
        instructiontext.enabled = false; // I have used this to disable the instructions on the screen when the player has used the key.
    }
}
//5.943148
//-2.792277

//5.640815
//-2.60205
