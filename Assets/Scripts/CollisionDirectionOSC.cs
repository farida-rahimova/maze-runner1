/*using UnityEngine;
using extOSC;

public class CollisionDirectionOSC : MonoBehaviour
{
    public OSCTransmitter transmitter;  // OSC Transmitter component for sending data
    public string oscAddress = "/collision";  // OSC address to send collision data
    public Transform playerTransform;  // Reference to the player's transform

    private bool isCollidingWithWall = false;  // Tracks if the player is currently colliding with a wall

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Ensure we only process collisions with objects tagged as "Wall"
        if (hit.gameObject.CompareTag("Wall") && !isCollidingWithWall)
        {
            isCollidingWithWall = true;  // Mark as colliding to avoid repeated hits

            // Get the player's forward direction
            Vector3 playerForward = playerTransform.forward.normalized;

            // Calculate the azimuth angle (0°-360°) relative to the player's forward direction
            float azimuthAngle = Mathf.Atan2(playerForward.z, playerForward.x) * Mathf.Rad2Deg;

            // Ensure azimuth is in the range [0, 360]
            if (azimuthAngle < 0) azimuthAngle += 360;

            // Create an OSC message
            var message = new OSCMessage(oscAddress);

            // Add data to the message
            message.AddValue(OSCValue.Float(azimuthAngle));  // Direction (azimuth angle)

            // Send the OSC message
            transmitter.Send(message);

            Debug.Log($"Wall hit detected! Azimuth angle sent: {azimuthAngle}°");
        }
    }

    void Update()
    {
        // Reset the collision state if the player is no longer colliding with a wall
        if (isCollidingWithWall && !Physics.CheckSphere(transform.position, 0.5f, LayerMask.GetMask("Wall")))
        {
            isCollidingWithWall = false;
        }
    }
}
*/

/*using UnityEngine;
using extOSC;

public class CollisionDirectionOSC : MonoBehaviour
{
    public OSCTransmitter transmitter;  // OSC Transmitter component for sending data
    public Transform playerTransform;  // Reference to the player's transform

    private bool isCollidingWithWall = false;  // Tracks if the player is currently colliding with a wall

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Ensure we only process collisions with objects tagged as "Wall"
        if (hit.gameObject.CompareTag("Wall") && !isCollidingWithWall)
        {
            isCollidingWithWall = true;  // Mark as colliding to avoid repeated hits

            // Get the player's forward direction
            Vector3 playerForward = playerTransform.forward.normalized;

            // Calculate the azimuth angle (0°-360°) relative to the player's forward direction
            float azimuthAngle = Mathf.Atan2(playerForward.z, playerForward.x) * Mathf.Rad2Deg;

            // Ensure azimuth is in the range [0, 360]
            if (azimuthAngle < 0) azimuthAngle += 360;

            // Create an OSC message with the ADM address
            var message = new OSCMessage("/NF/adm/obj/n/azim");

            // Add the azimuth angle to the message
            message.AddValue(OSCValue.Float(azimuthAngle));

            // Send the OSC message
            transmitter.Send(message);

            Debug.Log($"ADM azimuth sent: {azimuthAngle}°");
        }
    }

    void Update()
    {
        // Reset the collision state if the player is no longer colliding with a wall
        if (isCollidingWithWall && !Physics.CheckSphere(transform.position, 0.5f, LayerMask.GetMask("Wall")))
        {
            isCollidingWithWall = false;
        }
    }
}
*/

/*using UnityEngine;
using extOSC;

public class CollisionDirectionOSC : MonoBehaviour
{
    public OSCTransmitter transmitter;  // OSC Transmitter component for sending data
    public Transform playerTransform;  // Reference to the player's transform

    private bool isCollidingWithWall = false;  // Tracks if the player is currently colliding with a wall

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Ensure we only process collisions with objects tagged as "Wall"
        if (hit.gameObject.CompareTag("Wall") && !isCollidingWithWall)
        {
            isCollidingWithWall = true;  // Mark as colliding to avoid repeated hits

            // Get the player's forward direction
            Vector3 playerForward = playerTransform.forward.normalized;

            // Calculate the azimuth angle (0°-360°) relative to the player's forward direction
            float azimuthAngle = Mathf.Atan2(playerForward.z, playerForward.x) * Mathf.Rad2Deg;

            // Ensure azimuth is in the range [-180°, 180°]
            if (azimuthAngle > 180) azimuthAngle -= 360;

            // Map azimuth angle to a channel (1-12)
            int channel = MapAzimuthToChannel(azimuthAngle);

            // Create an OSC message
            var message = new OSCMessage("/NF/playWallHit/channel");

            // Add the channel number to the message
            message.AddValue(OSCValue.Int(channel));

            // Send the OSC message
            transmitter.Send(message);

            Debug.Log($"Wall hit detected! Channel {channel} triggered.");
        }
    }

    void Update()
    {
        // Reset the collision state if the player is no longer colliding with a wall
        if (isCollidingWithWall && !Physics.CheckSphere(transform.position, 0.5f, LayerMask.GetMask("Wall")))
        {
            isCollidingWithWall = false;
        }
    }

    private int MapAzimuthToChannel(float azimuth)
    {
        // Map azimuth angle (-180° to 180°) to 12 channels
        float sectorSize = 360f / 12;  // Each channel covers 30 degrees
        int channel = Mathf.FloorToInt((azimuth + 180) / sectorSize) + 1;
        return Mathf.Clamp(channel, 1, 12);  // Ensure channel is in the range 1-12
    }
}
*/

// using UnityEngine;
// using extOSC;

// public class DirectionalSound : MonoBehaviour
// {
//     public OSCTransmitter transmitter;  // OSC Transmitter for OSC messages
//     public Transform playerTransform;  // Reference to the player's transform
//     private bool isColliding = false;  // Tracks if the player is colliding

//     void OnControllerColliderHit(ControllerColliderHit hit)
//     {
//         // Ensure we process only wall collisions
//         if (hit.gameObject.CompareTag("Wall") && !isColliding)
//         {
//             isColliding = true;

//             // Calculate the azimuth based on collision direction
//             Vector3 collisionDirection = (hit.point - playerTransform.position).normalized;
//             float azimuth = Mathf.Atan2(collisionDirection.z, collisionDirection.x) * Mathf.Rad2Deg;

//             // Normalize azimuth to range [-180, 180]
//             if (azimuth > 180) azimuth -= 360;
//             //azimuth = azimuth * (-1);

//             // Send OSC message with channel and azimuth
//             var message = new OSCMessage("/NF/play/wallHitSound");
//             message.AddValue(OSCValue.Int(1));  // Channel 1 for wall hit
//             //message.AddValue(OSCValue.Float(azimuth));  // Azimuth angle
//             transmitter.Send(message);

//             var message2 = new OSCMessage("/adm/obj/1/azim");
//             message2.AddValue(OSCValue.Float(azimuth));  // Azimuth angle
//             transmitter.Send(message2);

//             Debug.Log($"Wall hit detected: Channel 1, Azimuth: {azimuth}°");
//         }
//     }

//     void Update()
//     {
//         // Reset collision flag if the player moves away
//         if (isColliding && !Physics.CheckSphere(transform.position, 0.5f, LayerMask.GetMask("Wall")))
//         {
//             isColliding = false;
//         }
//     }
// }


using UnityEngine;
using extOSC;
using System.Collections;

public class DirectionalSound : MonoBehaviour
{
    public OSCTransmitter transmitter;  // OSC Transmitter for OSC messages
    public Transform playerTransform;  // Reference to the player's transform
    private bool isColliding = false;  // Tracks if the player is colliding
    private bool cooldownActive = false; // Tracks if cooldown is active
    public float collisionCooldown = 0.5f; // Delay between collisions

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Ensure we process only wall collisions and no cooldown is active
        if (hit.gameObject.CompareTag("Wall") && !isColliding && !cooldownActive)
        {
            isColliding = true;

            // Calculate the azimuth based on collision direction relative to the player's current orientation
            Vector3 collisionDirection = (hit.point - playerTransform.position).normalized;
            Vector3 localDirection = playerTransform.InverseTransformDirection(collisionDirection); // Transform to local space
            float azimuth = Mathf.Atan2(localDirection.x, localDirection.z) * Mathf.Rad2Deg;

            // Normalize azimuth to range [-180, 180]
            if (azimuth > 180) azimuth -= 360;
            else if (azimuth < -180) azimuth += 360;
            azimuth = azimuth * -1;

            // Send OSC message with channel and azimuth
            if (transmitter != null)
            {
                var message = new OSCMessage("/NF/play/wallHitSound");
                message.AddValue(OSCValue.Int(1));  // Channel 1 for wall hit
                transmitter.Send(message);

                var message2 = new OSCMessage("/adm/obj/1/azim");
                message2.AddValue(OSCValue.Float(azimuth));  // Azimuth angle
                transmitter.Send(message2);

                Debug.Log($"Wall hit detected: Channel 1, Azimuth: {azimuth}°");
            }
            else
            {
                Debug.LogError("OSCTransmitter is not assigned!");
            }

            // Start the cooldown coroutine
            StartCoroutine(CollisionCooldown());
        }
    }

    void Update()
    {
        // Reset collision flag if the player moves away
        if (isColliding && !Physics.CheckSphere(transform.position, 0.5f, LayerMask.GetMask("Wall")))
        {
            isColliding = false;
        }
    }

    private IEnumerator CollisionCooldown()
    {
        cooldownActive = true;  // Set cooldown flag
        yield return new WaitForSeconds(collisionCooldown);  // Wait for the cooldown duration
        cooldownActive = false; // Reset cooldown flag
    }
}


