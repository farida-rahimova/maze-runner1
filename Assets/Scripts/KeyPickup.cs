using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Notify the GameManager that the player collected the key
            GameManager.Instance.HasKey = true;

            // Destroy the key object
            Destroy(gameObject);
        }
    }
}
