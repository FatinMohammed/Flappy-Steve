using UnityEngine;

public class Coin2Script : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            LogicScript2.instance.AddCoin();
            Destroy(gameObject);
        }
    }
}