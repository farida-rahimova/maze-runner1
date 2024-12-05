using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Singleton instance
    public bool HasKey = false;         // Tracks if the player has collected the crystal

    private Portal portal;              // Reference to the portal object

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keep GameManager across scenes
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate GameManager instances
        }
    }

    public void UnlockPortal()
    {
        // Attempt to locate the portal dynamically if it's not already assigned
        if (portal == null)
        {
            portal = FindObjectOfType<Portal>();
        }

        if (portal != null)
        {
            portal.Unlock(); // Call the Unlock method on the Portal script
            Debug.Log("Portal unlocked by GameManager!");
        }
        else
        {
            Debug.LogError("Portal reference is missing in GameManager! Ensure a portal is present in the scene.");
        }
    }
}
