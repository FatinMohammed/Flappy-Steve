using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopManagerScript : MonoBehaviour
{


    public void SelectCharacter(int CharacterID)
    {
        PlayerPrefs.SetInt("SelectedCharacter", CharacterID);
        PlayerPrefs.Save();
        Debug.Log("Character Selected: " + CharacterID);

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
