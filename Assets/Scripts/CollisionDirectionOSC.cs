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


