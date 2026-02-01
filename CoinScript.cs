using UnityEngine;

public class CoinScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LogicScript.instance.AddCoin();
            Destroy(gameObject);
        }
    }
}