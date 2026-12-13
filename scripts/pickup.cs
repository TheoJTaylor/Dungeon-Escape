using UnityEngine;
using TMPro;
public class pickup : MonoBehaviour
{
    public int gemCount = 0; // I have used this to store the number of gems collected by the player. I removed the static data type so that i could access it in the playermovement script.
    public TextMeshProUGUI gemCountText; // I have used this to display the gem count on the screen.
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool haskey = false; // I have used this to store whether the player has the key or not. I have set it to false at the start of the game.
    public bool hasShovel = false; // I have used this to store whether the player has the shovel or not. I have set it to false at the start of the game.
    void Start()
    {
        gemCountText.enabled = true; // I have used this to enable the gemCountText at the start of the game. I have done this because i dont want the text gettingh in the way during development.
        UpdateGemCountText(); // I have used this to run the UpdateGemCountText function at the start of the game.

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.G))
        {
            gemCount = 10; // I have used this to test the win condition. This will set the gem count to 10.
        }
        UpdateGemCountText(); // I have used this to run the UpdateGemCountText function every frame. This will update the gem count text every frame.
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("gems"))
        {
            Destroy(other.gameObject);
            gemCount += 1;
            UpdateGemCountText(); // I have used this to run the UpdateGemCountText function when the player picks up a gem.
        }

        if (other.CompareTag("Key"))
        {
            Destroy(other.gameObject); // I have used this to destroy the key when the player picks it up.
            haskey = true; // I have used this to set haskey to true when the player picks up the key.
        }

        if (other.CompareTag("shovel"))
        {
            Destroy(other.gameObject); // I have used this to destroy the key when the player picks it up.
            hasShovel = true; // I have used this to set haskey to true when the player picks up the key.
        }
    }

    void UpdateGemCountText()
    { 
        gemCountText.text = "Gems: " + gemCount + "/10";  // I have used this because i wanted the number of gems collected to be displayed on the screen
    }
}
