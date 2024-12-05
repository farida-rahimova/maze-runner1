using UnityEngine;

public class CrystalPickup : MonoBehaviour
{
    public float grabDistance = 2f; // Maximum distance to grab the crystal
    private Transform playerTransform;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        float distance = Vector3.Distance(playerTransform.position, transform.position);

        if (distance <= grabDistance)
        {
            Debug.Log("Press 'E' to grab the crystal!");

            if (Input.GetKeyDown(KeyCode.E))
            {
                GrabCrystal();
            }
        }
    }

    void GrabCrystal()
    {
        Debug.Log("Crystal grabbed!");

        // Notify the GameManager that the crystal is collected
        GameManager.Instance.HasKey = true;

        // Unlock the portal via the GameManager
        GameManager.Instance.UnlockPortal();

        // Destroy the crystal object
        Destroy(gameObject);
    }
}
