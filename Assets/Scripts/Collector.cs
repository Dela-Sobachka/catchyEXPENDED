using UnityEngine;

public class Collector : MonoBehaviour
{
    public int coinValue = 10;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CartSell cart = other.GetComponent<CartSell>();
            if (cart != null)
            {
                cart.AddValue(coinValue);
            }

            Debug.Log("ящик собран! ÷ена: " + coinValue);
            Destroy(gameObject);
        }
    }
}