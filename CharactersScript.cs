using UnityEngine;
using UnityEngine.SceneManagement;

public class CharactersScript : MonoBehaviour
{
    public GameObject[] characters;
    private int selectedCharacter = 0;

    void Start()
    {
        for (int i = 0; i < characters.Length; i++)
            characters[i].SetActive(i == 0); 
    }

    public void NextCharacter()
    {
        characters[selectedCharacter].SetActive(false);
        selectedCharacter = (selectedCharacter + 1) % characters.Length;
        characters[selectedCharacter].SetActive(true);
    }

    public void PreviousCharacter()
    {
        characters[selectedCharacter].SetActive(false);
        selectedCharacter--;
        if (selectedCharacter < 0)
            selectedCharacter += characters.Length;
        characters[selectedCharacter].SetActive(true);
    }

    public void StartGame()
    {
        PlayerPrefs.SetInt("SelectedCharacter", selectedCharacter);
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainMenu"); 
    }
}
