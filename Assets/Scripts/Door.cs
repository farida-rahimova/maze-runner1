using UnityEngine;

public class Door : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && GameManager.Instance.HasKey)
        {
            // Open the door (you can play a sound or animation here if you like)
            Destroy(gameObject); // Remove the door to allow passage
        }
    }
}
