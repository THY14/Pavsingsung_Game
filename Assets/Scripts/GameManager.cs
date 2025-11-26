using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 
using TMPro; 
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI Images")]
    public Image playerImage;
    public Image computerImage;

    [Header("UI Text")]
    public TMP_Text winnerText;       
    public TMP_Text playerScoreText;   
    public TMP_Text computerScoreText; 

    [Header("Game Over Panels")]
    public GameObject playerGameOverPanel;   
    public GameObject aiGameOverPanel;  

    [Header("Hand Sprites")]
    public Sprite rockSprite;
    public Sprite paperSprite;
    public Sprite scissorSprite;
    public Sprite questionMarkSprite;  

    int playerScore = 0;
    int computerScore = 0;
    bool gameIsOver = false; 
    public void onClicked(GameObject ButtonObject)
    {
        if (gameIsOver) return; 

        string playerChoice = "";
        string computerChoice = "";

        // P1logic
        if (ButtonObject.name.Contains("Rock"))
        {
            playerChoice = "Rock";
            playerImage.sprite = rockSprite;
        }
        else if (ButtonObject.name.Contains("Paper"))
        {
            playerChoice = "Paper";
            playerImage.sprite = paperSprite;
        }
        else if (ButtonObject.name.Contains("Scissor"))
        {
            playerChoice = "Scissor";
            playerImage.sprite = scissorSprite;
        }

        // AI Logic
        int randomNum = Random.Range(0, 3);
        if (randomNum == 0)
        {
            computerChoice = "Rock";
            computerImage.sprite = rockSprite;
        }
        else if (randomNum == 1)
        {
            computerChoice = "Paper";
            computerImage.sprite = paperSprite;
        }
        else
        {
            computerChoice = "Scissor";
            computerImage.sprite = scissorSprite;
        }

        CheckWinner(playerChoice, computerChoice);
    }
    void CheckWinner(string player, string computer)
    {
        if (player == computer)
        {
            winnerText.text = "Draw!";
        }
        else if ((player == "Rock" && computer == "Scissor") ||
                 (player == "Paper" && computer == "Rock") ||
                 (player == "Scissor" && computer == "Paper"))
        {
            winnerText.text = "You Win!";
            playerScore++;
            playerScoreText.text = playerScore.ToString();
        }
        else
        {
            winnerText.text = "AI Wins!";
            computerScore++;
            computerScoreText.text = computerScore.ToString();
        }

        // Check game over
        if (playerScore >= 3)
        {
            ShowGameOver(true);
        }
        else if (computerScore >= 3)
        {
            ShowGameOver(false); 
        }
    }
    void ShowGameOver(bool playerWon)
    {
        gameIsOver = true;
        if (playerGameOverPanel != null) playerGameOverPanel.SetActive(false);
        if (aiGameOverPanel != null) aiGameOverPanel.SetActive(false);
        if (playerWon && playerGameOverPanel != null)
            playerGameOverPanel.SetActive(true);
        else if (!playerWon && aiGameOverPanel != null)
            aiGameOverPanel.SetActive(true);
    }
    public void RestartGame()
    {
        playerScore = 0;
        computerScore = 0;

        playerScoreText.text = "0";
        computerScoreText.text = "0";
        winnerText.text = "Let's GO!";

        gameIsOver = false;
        if (playerGameOverPanel != null) playerGameOverPanel.SetActive(false);
        if (aiGameOverPanel != null) aiGameOverPanel.SetActive(false);

        // Reload scene
        SceneManager.LoadScene("Game_sence");
    }

    // move to start sence
    public void GoToMenu()
    {
        SceneManager.LoadScene("Start_sence");
    }
}
