using UnityEngine;

public class BasketCatcher : MonoBehaviour
{
    // Runs when something enters the basket collider
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Flag"))
        {
            GameManager.instance.AddScore(1);
            Destroy(other.gameObject);
        }
    }
}
