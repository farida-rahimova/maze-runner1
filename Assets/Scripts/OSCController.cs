using UnityEngine;
using extOSC;

public class OSCController : MonoBehaviour
{
    public OSCTransmitter transmitter;
    public Transform player;  // Reference to the player object

    /*void Update()
    {
        // Get the player's position
        Vector3 playerPosition = player.position;

        // Create an OSC message
        var message = new OSCMessage("/playerPosition");

        // Add position data to the message
        message.AddValue(OSCValue.Float(playerPosition.x));
        message.AddValue(OSCValue.Float(playerPosition.y));
        message.AddValue(OSCValue.Float(playerPosition.z));

        // Send the OSC message
        transmitter.Send(message);
    }*/
}
