// using UnityEngine;
// using extOSC;

// public class CrystalPickup : MonoBehaviour
// {
//     public float grabDistance = 2f; // Maximum distance to grab the crystal
//     public OSCTransmitter transmitter; // Reference to the extOSC transmitter
//     public int channel = 4; // OSC channel for the crystal pickup sound
//     private Transform playerTransform;
//     private HandGestureController handGestureController;

//     void Start()
//     {
//         GameObject player = GameObject.FindGameObjectWithTag("Player");
//         if (player != null)
//         {
//             playerTransform = player.transform;
//             handGestureController = player.GetComponent<HandGestureController>();
//         }
//     }

//     void Update()
//     {
//         if (playerTransform == null || handGestureController == null) return;

//         float distance = Vector3.Distance(playerTransform.position, transform.position);

//         if (distance <= grabDistance)
//         {
//             Debug.Log("Press 'E' or make a fist to grab the crystal!");

//             if (Input.GetKeyDown(KeyCode.E) || handGestureController.IsGrabbing())
//             {
//                 GrabCrystal();
//             }
//         }
//     }

//     void GrabCrystal()
//     {
//         Debug.Log("Crystal grabbed!");

//         // Send OSC message for crystal pickup
//         if (transmitter != null)
//         {
//             var message = new OSCMessage("/NF/play/crystal");
//             message.AddValue(OSCValue.Int(4)); // Send the channel number
//             transmitter.Send(message);
//             Debug.Log($"OSC message sent: /NF/play/crystalPickupSound, Channel: {channel}");

//             var message2 = new OSCMessage("/adm/obj/4/dist");
//             message2.AddValue(OSCValue.Float(0f));
//             transmitter.Send(message2);
//         }
//         else
//         {
//             Debug.LogError("OSCTransmitter is not assigned in CrystalPickup!");
//         }

//         // Notify the GameManager that the crystal is collected
//         if (GameManager.Instance != null)
//         {
//             GameManager.Instance.HasKey = true; // Mark the crystal as collected
//             GameManager.Instance.UnlockPortal(); // Unlock the portal
//         }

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

        // Automatically assign the OSCManager's transmitter if not already set
        if (transmitter == null)
        {
            OSCTransmitter oscManagerTransmitter = FindObjectOfType<OSCTransmitter>();
            if (oscManagerTransmitter != null)
            {
                transmitter = oscManagerTransmitter;
                Debug.Log("OSCManager transmitter assigned to CrystalPickup.");
            }
            else
            {
                Debug.LogError("No OSCTransmitter found in the scene. Please add an OSCManager.");
            }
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
            message.AddValue(OSCValue.Int(4)); // Send the channel number
            transmitter.Send(message);
            Debug.Log($"OSC message sent: /NF/play/crystalPickupSound, Channel: {channel}");

            var message2 = new OSCMessage("/adm/obj/4/dist");
            message2.AddValue(OSCValue.Float(0f));
            transmitter.Send(message2);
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
