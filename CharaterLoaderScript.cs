using UnityEngine;

public class CharacterLoaderScript : MonoBehaviour
{
    public Sprite[] characterSkins;

    void Start()
    {
        int id = PlayerPrefs.GetInt("SelectedCharacter", 0);

        if (characterSkins.Length > 0 && id < characterSkins.Length)
        {
            GetComponent<SpriteRenderer>().sprite = characterSkins[id];
        }
        else
        {
            Debug.Log("No sprites assigned or index out of range.");
        }
    }
}