using UnityEngine;
using Leap;  // Ensure the Leap namespace is included

public class HandGestureController : MonoBehaviour
{
    private Controller leapController;  // The Leap Motion controller
    public Transform player;  // Reference to the player Transform (from PlayerController)
    public float moveSpeed = 5f;  // Player movement speed
    public float rotationSpeed = 200f;  // Player rotation speed

void Start()
    {
        // Initialize the Leap Motion controller
        leapController = new Controller();
    }

    void Update()
    {
        // Get the current frame from the Leap Motion controller
        Frame frame = leapController.Frame();

        // Check if there are hands detected in the frame
        if (frame.Hands.Count > 0)
        {
            Hand firstHand = frame.Hands[0];

            // Create a Unity Vector3 from the Leap Motion hand direction (x, y, z)
            Vector3 handDirectionUnity = new Vector3(firstHand.Direction.x, firstHand.Direction.y, firstHand.Direction.z);

            // Left/Right movement based on hand direction (x-axis)
            if (handDirectionUnity.x < -0.3f)  // Threshold for left movement
            {
                player.Rotate(0, -rotationSpeed * Time.deltaTime, 0);  // Rotate left
            }
            else if (handDirectionUnity.x > 0.3f)  // Threshold for right movement
            {
                player.Rotate(0, rotationSpeed * Time.deltaTime, 0);  // Rotate right
            }

            // Forward movement based on hand direction (z-axis)
            if (handDirectionUnity.z > 0.3f)  // Threshold for forward movement
            {
                Vector3 forwardMove = player.forward * moveSpeed * Time.deltaTime;
                player.position += forwardMove;  // Move the player forward
            }
        }
    }

<<<<<<< HEAD
using UnityEngine;
using Leap;

public class HandGestureController : MonoBehaviour
{
    private Controller leapController; // Leap Motion controller
    public Transform player; // Reference to player Transform

    // Movement parameters
    public float maxSpeed = 5f; // Max walk speed
    public float sprintSpeed = 8f; // Max sprint speed
    public float baseRotationSpeed = 75f; // Base rotation speed
    public Vector3 neutralPosition = new Vector3(0, 0.3f, 0.15f); // Adjusted neutral hand position (z closer to user)
    public float neutralZoneRadius = 0.08f; // Reduced neutral zone by 10%
    public float rotationThreshold = 0.1f; // Reduced rotation threshold
    public float jumpThreshold = 0.125f; // Lowered jump threshold
    public float jumpForce = 300f; // Force applied for jumping
    public float grabThreshold = 0.8f; // Grab strength threshold for grabbing

    private bool isJumping = false; // Track jumping state

    void Start()
    {
        leapController = new Controller(); // Initialize Leap Motion controller
    }

    void Update()
    {
        // Get the current frame from the Leap Motion controller
        Frame frame = leapController.Frame();

        // Ensure there is at least one hand detected
        if (frame.Hands.Count > 0)
        {
            Hand firstHand = frame.Hands[0];

            // Calculate hand position relative to the neutral position
            Vector3 handRelativePosition = new Vector3(
                firstHand.PalmPosition.x - neutralPosition.x,
                firstHand.PalmPosition.y - neutralPosition.y,
                firstHand.PalmPosition.z - neutralPosition.z
            );

            // Debugging: Display hand-relative position
            Debug.Log($"Hand Position: {handRelativePosition}");

            // Adjust neutral zone for forward/backward movement (z-axis)
            float forwardBackwardSpeed = 0f;
            if (Mathf.Abs(handRelativePosition.z) > neutralZoneRadius)
            {
                forwardBackwardSpeed = Mathf.Clamp(
                    (handRelativePosition.z - Mathf.Sign(handRelativePosition.z) * neutralZoneRadius) / (1 - neutralZoneRadius),
                    -1f, 1f
                ) * (handRelativePosition.z > 0 ? maxSpeed : -maxSpeed);
            }

            // Apply sprint scaling
            if (Mathf.Abs(forwardBackwardSpeed) > maxSpeed * 0.8f)
            {
                forwardBackwardSpeed = Mathf.Clamp(forwardBackwardSpeed, -sprintSpeed, sprintSpeed);
            }

            // Calculate dynamic rotation speed based on x-axis movement intensity
            float rotationSpeed = baseRotationSpeed * Mathf.Clamp(Mathf.Abs(handRelativePosition.x) / (1 - rotationThreshold), 1f, 2f);

            // Calculate rotation (x-axis)
            float rotation = 0f;
            if (Mathf.Abs(handRelativePosition.x) > rotationThreshold)
            {
                rotation = Mathf.Sign(handRelativePosition.x) * rotationSpeed * Time.deltaTime;
            }

            // Apply movement and rotation
            player.position += player.forward * forwardBackwardSpeed * Time.deltaTime;
            player.Rotate(0, rotation, 0);

            // Jump detection (y-axis)
            if (!isJumping && handRelativePosition.y > jumpThreshold)
            {
                isJumping = true;
                Debug.Log("Jump detected!");
                Rigidbody rb = player.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.AddForce(Vector3.up * jumpForce); // Apply upward force for jump
                }
            }
            else if (isJumping && handRelativePosition.y <= jumpThreshold)
            {
                isJumping = false;
                Debug.Log("Landed!");
            }

            // Grab detection
            if (firstHand.GrabStrength > grabThreshold)
            {
                Debug.Log("Grab detected!");
                // Add grab logic
            }
        }
        else
        {
            Debug.Log("No hands detected.");
        }
    }
}
=======

}
>>>>>>> e850568d844a653ee103ae9c7fba47c53736bee2
