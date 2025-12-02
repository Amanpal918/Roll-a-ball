using UnityEngine;
using TMPro;

public class GameController : MonoBehaviour
{
    [Header("Ui Objects")]
    public TextMeshProUGUI CountText;
    public TextMeshProUGUI TimerText;
    public GameObject ResultPanel;
    public TextMeshProUGUI MessageText;
    public TextMeshProUGUI HighScoreText;
    public TextMeshProUGUI FinalScoreText;

[Header("Game Settings")]
    public PlayerController playerScript;   // To track score
    public float totalTime = 40f;
    public int totalPickups = 12;           // HOW MANY CUBES ARE IN YOUR LEVEL? CHANGE THIS!

    private float timeLeft;
    private bool isGameActive = true;
    void Start()
    {
        timeLeft = totalTime;

        ResultPanel.SetActive(false);

    }

    void Update()
    {
        if (isGameActive)
        {
            timeLeft -= Time.deltaTime;
            TimerText.text = "Time: "+Mathf.RoundToInt(timeLeft).ToString();

            // 2. Update Score Display
            CountText.text = "Count: " + playerScript.count.ToString();

            // 3. CHECK FOR LOSS (Time Ran Out)
            if (timeLeft <= 0)
            {
                EndGame(false); // false means "You Lost"
            }

            // 4. CHECK FOR WIN (Collected all items)
            // Note: Make sure 'count' in PlayerController is PUBLIC
            if (playerScript.count >= totalPickups)
            {
                EndGame(true); // true means "You Won"
            }
        }
    }

    void EndGame(bool didWin)
    {
        isGameActive = false;
        timeLeft = 0;

        // A. Set the message
        if (didWin)
        {
            MessageText.text = "YOU WIN!";
            MessageText.color = Color.green; // Optional: Make text green
        }
        else
        {
            MessageText.text = "TIME UP!";
            MessageText.color = Color.red; // Optional: Make text red
        }

        // B. Handle High Score
        int currentScore = playerScript.count;
        int highestScore = PlayerPrefs.GetInt("HighScore", 0);

        if (currentScore > highestScore)
        {
            highestScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highestScore);
        }

        // C. Update Panel Info
        FinalScoreText.text = "Your Score: " + currentScore;
        HighScoreText.text = "Best Score: " + highestScore;

        // D. Show Panel
        ResultPanel.SetActive(true);
    }
}
        

