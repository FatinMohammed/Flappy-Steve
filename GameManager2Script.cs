using UnityEngine;
using UnityEngine.UI;

public class GameManager2Script : MonoBehaviour
{
    public static GameManager2Script instance;

    public int pipesToWin = 20;

    [Header("Pipe System")]
    public int pipesPassed = 0;
    public int pipesToWinSilver = 10;
    public int pipesToWinGold = 20;



    [Header("Win Panel")]
    public GameObject winPanel;



    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        
    }

    public void Update()
    {
        
    }

    public void PipePassed()
    {
        pipesPassed++;
        Debug.Log("Pipes Passed: " + pipesPassed);

      

        if (pipesPassed >= pipesToWin)
        {
            WinGame();
        }
    }

    public void WinGame()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);
            Time.timeScale = 0f;
        }

        if (SoundScript.instance != null)
            SoundScript.instance.PlayWin();

        Debug.Log("You Won!");

        LogicScript2.instance.EndGame();
    }

   

}