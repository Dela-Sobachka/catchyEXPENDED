using UnityEngine;

public class Shield : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AddLife(1);

            CartSell cart = other.GetComponent<CartSell>();
            if (cart != null)
            {
                cart.ActivateShield(5f);
            }

            Destroy(gameObject);
        }
    }
}