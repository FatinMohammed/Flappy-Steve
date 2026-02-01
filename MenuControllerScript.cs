using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuControllerScript : MonoBehaviour
{

    public GameObject panelLevels;
    public GameObject panelPlay;
    private int selectedLevelIndex = -1;
    public GameObject shopPanel;

    public void OnLevelSelected(int levelIndex)
    {
        selectedLevelIndex = levelIndex;
        panelLevels.SetActive(false);
        panelPlay.SetActive(true);
    }

    
    public void OnPlayButtonClicked()
    {
        if (selectedLevelIndex >= 0)
        {
            SceneManager.LoadScene(selectedLevelIndex);
        }

    }

    public void OpenShop()
    {
        shopPanel.SetActive(true);
    }

    public void CloseShop() { 
        shopPanel.SetActive(false);
    }
    
    
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
