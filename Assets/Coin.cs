
using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool collected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!collected &&
            other.GetComponent<PlayerController>() != null)
        {
            collected = true;

            GameManager.Instance.CollectCoin();

            Destroy(gameObject);
        }
    }
}

