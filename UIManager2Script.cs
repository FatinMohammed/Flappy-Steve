using UnityEngine;
using UnityEngine.UI;

public class UIManager2Script : MonoBehaviour
{

    public Text coinsText;

    void Start()
    {

    }

    void Update()
    {
        coinsText.text = "Coins: " + LogicScript2.coins;
    }
}
