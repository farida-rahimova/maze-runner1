using UnityEngine;
using UnityEngine.SceneManagement; // Import SceneManager namespace

public class Portal : MonoBehaviour
{
    private bool isUnlocked = false; // Tracks if the portal is unlocked

    public void Unlock()
    {
        Debug.Log("Portal unlocked!");
        isUnlocked = true;

        // Optional: Add visual effects or sound to show the portal is unlocked
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Something entered the portal's collider: {other.name}");

        if (other.CompareTag("Player")) // Ensure the player interacts with the portal
        {
            Debug.Log("Player detected in portal collider!");

            if (isUnlocked)
            {
                Debug.Log("Player entered the unlocked portal. Restarting the game...");

                // Reload the current scene
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            else
            {
                Debug.Log("Portal is locked. Player cannot proceed.");
            }
        }
        else
        {
            Debug.Log($"Non-player object entered portal collider: {other.name}");
        }
    }
}
