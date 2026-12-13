using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText; // I have used this to create a timer text so that the player can see their time.
    public float time = 0f; // I have used this to represent how much time the player has taken.
    public bool isRunning = true; // I have used this to start the time when the game starts.
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isRunning)
        {
            time += Time.deltaTime; // I have used this to increase the time by the amount of time that has passed since the last frame.
            int minutes = Mathf.FloorToInt(time / 60); // I have used this to get the number of minutes.
            int seconds = Mathf.FloorToInt(time % 60); // I have used this to get the number of seconds.
            timerText.text = $"Time:{minutes:00}:{seconds:00}"; // I have used this to format the time as minutes and seconds.
        }
    }

    public void starttimer()
    {
        isRunning = true; // I have used this to start the time.
    }

    public void stoptimer()
    {
        isRunning = false; // I have used this to stop the time.
    }

    public void resetTime()
    {
        time = 0f; // I have used this to reset the time to 0.
        timerText.text = "00:00"; // I have used this to reset the timer text to 0.
    }
    
}
