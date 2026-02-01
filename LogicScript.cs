using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class LogicScript : MonoBehaviour
{

    public int playerScore;
    public Text scoreText;
    public GameObject gameOverScreen;
    public GameObject winPanel;


    [ContextMenu("Increase Score")]
    public void addScore(int scoreToAdd)
    {
        playerScore = playerScore + scoreToAdd;
        scoreText.text = playerScore.ToString();

        SoundScript.instance.PlayPipe();


        if (playerScore >= 10)
        {
            WinGame();
        }
    }


    public void WinGame()
    {
  

        Debug.Log("Victory!");
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
        SoundScript.instance.PlayWin();

        Time.timeScale = 0f;
    }

    public void restartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver() {
        gameOverScreen.SetActive(true);

        if (SoundScript.instance != null) {
            SoundScript.instance.PlayLose();
        }
        Time.timeScale = 0f;
    }


    void Start()
    {
        
    }

    void Update()
    {
        
    }

    internal void addScore()
    {
        throw new NotImplementedException();
    }

}
