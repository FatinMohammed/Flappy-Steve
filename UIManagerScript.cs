using UnityEngine;
using UnityEngine.UI;

public class UIManagerScript : MonoBehaviour
{

    public Text coinsText;

    void Start()
    {
        
    }

    void Update()
    {
        coinsText.text = "Coins: " + LogicScript.coins;
    }
}
