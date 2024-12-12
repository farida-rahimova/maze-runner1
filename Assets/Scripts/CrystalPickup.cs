// using UnityEngine;


// public class CrystalPickup : MonoBehaviour
// {
//     public float grabDistance = 2f; // Maximum distance to grab the crystal
//     private Transform playerTransform;

//     void Start()
//     {
//         GameObject player = GameObject.FindGameObjectWithTag("Player");
//         if (player != null)
//         {
//             playerTransform = player.transform;
//         }
//     }

//     void Update()
//     {
//         if (playerTransform == null) return;

//         float distance = Vector3.Distance(playerTransform.position, transform.position);

//         if (distance <= grabDistance)
//         {
//             Debug.Log("Press 'E' or make a fist to grab the crystal!");

//             if (Input.GetKeyDown(KeyCode.E))
//             {
//                 GrabCrystal();
//             }
//         }
//     }

//     void GrabCrystal()
//     {
//         Debug.Log("Crystal grabbed!");

//         // Notify the GameManager that the crystal is collected
//         GameManager.Instance.HasKey = true;

//         // Unlock the portal via the GameManager
//         GameManager.Instance.UnlockPortal();

//         // Destroy the crystal object
//         Destroy(gameObject);
//     }
// }


// using UnityEngine;

// public class CrystalPickup : MonoBehaviour
// {
//     public float grabDistance = 2f; // Maximum distance to grab the crystal
//     private Transform playerTransform;
//     private HandGestureController handGestureController;

//     void Start()
//     {
//         GameObject player = GameObject.FindGameObjectWithTag("Player");
//         if (player != null)
//         {
//             playerTransform = player.transform;
//             handGestureController = player.GetComponent<HandGestureController>();

//             if (handGestureController == null)
//             {
//                 Debug.LogError("HandGestureController not found on the player!");
//             }
//         }
//     }

//     void Update()
//     {
//         if (playerTransform == null) return;

//         float distance = Vector3.Distance(playerTransform.position, transform.position);

//         if (distance <= grabDistance)
//         {
//             Debug.Log("Press 'E' or make a fist to grab the crystal!");

//             // Check for 'E' key or grab gesture
//             if (Input.GetKeyDown(KeyCode.E) || (handGestureController != null && handGestureController.IsGrabbing()))
//             {
//                 GrabCrystal();
//             }
//         }
//     }

//     void GrabCrystal()
//     {
//         Debug.Log("Crystal grabbed!");

//         // Notify the GameManager that the crystal is collected
//         GameManager.Instance.HasKey = true;

//         // Unlock the portal via the GameManager
//         GameManager.Instance.UnlockPortal();

//         // Destroy the crystal object
//         Destroy(gameObject);
//     }
// }



using UnityEngine;
using extOSC;

public class CrystalPickup : MonoBehaviour
{
    public float grabDistance = 2f; // Maximum distance to grab the crystal
    public OSCTransmitter transmitter; // Reference to the extOSC transmitter
    public int channel = 2; // OSC channel for the crystal pickup sound
    private Transform playerTransform;
    private HandGestureController handGestureController;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            handGestureController = player.GetComponent<HandGestureController>();
        }
    }

    void Update()
    {
        if (playerTransform == null || handGestureController == null) return;

        float distance = Vector3.Distance(playerTransform.position, transform.position);

        if (distance <= grabDistance)
        {
            Debug.Log("Press 'E' or make a fist to grab the crystal!");

            if (Input.GetKeyDown(KeyCode.E) || handGestureController.IsGrabbing())
            {
                GrabCrystal();
            }
        }
    }

    void GrabCrystal()
    {
        Debug.Log("Crystal grabbed!");

        // Send OSC message for crystal pickup
        if (transmitter != null)
        {
            var message = new OSCMessage("/NF/play/crystal");
            message.AddValue(OSCValue.Int(5)); // Send the channel number
            transmitter.Send(message);
            Debug.Log($"OSC message sent: /NF/play/crystalPickupSound, Channel: {channel}");
        }
        else
        {
            Debug.LogError("OSCTransmitter is not assigned in CrystalPickup!");
        }

        // Notify the GameManager that the crystal is collected
        if (GameManager.Instance != null)
        {
            GameManager.Instance.HasKey = true; // Mark the crystal as collected
            GameManager.Instance.UnlockPortal(); // Unlock the portal
        }

        // Destroy the crystal object
        Destroy(gameObject);
    }
}
