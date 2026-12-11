using UnityEngine;
using UnityEngine.UI;

public class Coin : MonoBehaviour
{
    public Text counterText;

    private static int coinCount = 0;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            coinCount++;

            if (counterText != null)
            {
                counterText.text = "Coins: " + coinCount;
            }

            Destroy(gameObject);
        }
    }
}
