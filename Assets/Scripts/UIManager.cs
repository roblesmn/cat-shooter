using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.PostProcessing;

public class UIManager : MonoBehaviour
{
    public GameObject[] LifeImages;
    public Image LifeDisplay;
    [SerializeField] private Text ScoreDisplay;
    [SerializeField] private Text ShadowScoreDisplay;
    [SerializeField] private GameObject TitleScreen;
    private int score = 0;
    private int highScore = 0;
    [SerializeField] private Text highScoreDisplay;
    [SerializeField] private Text ShadowHighScoreDisplay;
    private GameManager GM;
    public AudioClip munchSound;




    void Start()
    {
        Debug.Log("UIManager Start() method called."); // Debug log to check if Start() method is invoked
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
        highScore = PlayerPrefs.GetInt("highScore", 0);
        UpdateHighScoreDisplay();

        // Initialize the score text
        ScoreDisplay.text = "Score: " + score;

        // Start coroutine to capitalize score text
        StartCoroutine(CapitalizeScoreText());
    }

    void Update()
    {
        // Ensure high score text remains capitalized
        highScoreDisplay.text = highScoreDisplay.text.ToUpper();
    }

    IEnumerator CapitalizeScoreText()
    {
        while (true)
        {
            // Capitalize the score text
            ScoreDisplay.text = ScoreDisplay.text.ToUpper();
            yield return null;
        }
    }

    public void UpdateLives(int currentLives)
    {
        LifeImages[currentLives].SetActive(false);
    }

    public void UpdateScore()
    {
        score += 5;
        ScoreDisplay.text = "SCORE: " + score;
        ShadowScoreDisplay.text = "SCORE: " + score;
        CheckForHighScore();
    }

    public void CheckForHighScore()
    {
        if (score > highScore)
        {
            highScore = score;
            UpdateHighScoreDisplay();
            PlayerPrefs.SetInt("highScore", highScore);
        }
    }

    public void IncreaseScoreByTwo()
    {
        score += 2;
        AudioSource.PlayClipAtPoint(munchSound, Camera.main.transform.position);
        ScoreDisplay.text = "SCORE: " + score;
        ShadowScoreDisplay.text = "SCORE: " + score;
        CheckForHighScore();
    }

    private void UpdateHighScoreDisplay()
    {
        highScoreDisplay.text = "HIGH SCORE: " + highScore;
        ShadowHighScoreDisplay.text = "HIGH SCORE: " + highScore;
    }



    public void HideTitleScreen()
    {
        TitleScreen.SetActive(false);
        score = 0;
        ScoreDisplay.text = "SCORE: 0";
        highScoreDisplay.text = highScoreDisplay.text.ToUpper();
    }

    public void ShowTitleScreen()
    {
        TitleScreen.SetActive(true);
        foreach (GameObject lifeImage in LifeImages)
        {
            lifeImage.SetActive(true);
        }

      /*  // Check if lives are not equal to 5 before applying the tint
        if (GM != null && GM.lives != 5)
        {
            // Apply the tint here if needed
            // For example:
            // TitleScreen.GetComponent<SpriteRenderer>().color = Color.blue; // Example tint color, replace with your actual implementation
        } */

        if (GM != null)
        {
            GM.gameOver = true;
        }
    }

}