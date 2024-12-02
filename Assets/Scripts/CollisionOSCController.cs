/*using UnityEngine;
using extOSC;

public class CollisionOSCController : MonoBehaviour
{
    public OSCTransmitter transmitter;
    public string oscAddress = "/collision";
    public int collisionID = 1;  // Unique ID for each collision, can be adjusted based on needs

    void OnCollisionEnter(Collision collision)
    {
        // Create an OSC message for the collision
        var message = new OSCMessage(oscAddress);

        // Add a unique ID or some data for the collision
        message.AddValue(OSCValue.Int(collisionID));  // Example of sending a unique ID

        // Send the OSC message
        transmitter.Send(message);

        // Optional: Log the collision message for debugging
        Debug.Log("Collision detected and sent to PureData!");
    }
}*/