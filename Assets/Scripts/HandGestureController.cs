/*using UnityEngine;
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
}
*/

using UnityEngine;
using Leap;  // Ensure the Leap namespace is included

public class HandGestureController : MonoBehaviour
{
    private Controller leapController;  // The Leap Motion controller
    public Transform player;  // Reference to the player Transform
    public float maxMoveSpeed = 10f;  // Maximum movement speed
    public float rotationSpeed = 200f;  // Player rotation speed
    public float neutralZone = 0.2f;  // Threshold for no forward/backward movement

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

            // Forward and backward movement (z-axis)
            float forwardBackwardSpeed = 0f;
            if (handDirectionUnity.z > neutralZone)  // Forward movement
            {
                forwardBackwardSpeed = Mathf.Lerp(0, maxMoveSpeed, (handDirectionUnity.z - neutralZone) / (1 - neutralZone));
            }
            else if (handDirectionUnity.z < -neutralZone)  // Backward movement
            {
                forwardBackwardSpeed = Mathf.Lerp(0, -maxMoveSpeed, (-handDirectionUnity.z - neutralZone) / (1 - neutralZone));
            }

            // Apply forward/backward movement
            if (forwardBackwardSpeed != 0)
            {
                player.position += player.forward * forwardBackwardSpeed * Time.deltaTime;
            }

            // Left/Right rotation based on hand direction (x-axis)
            if (handDirectionUnity.x < -neutralZone)  // Rotate left
            {
                player.Rotate(0, -rotationSpeed * Time.deltaTime, 0);
            }
            else if (handDirectionUnity.x > neutralZone)  // Rotate right
            {
                player.Rotate(0, rotationSpeed * Time.deltaTime, 0);
            }
        }
    }
}

